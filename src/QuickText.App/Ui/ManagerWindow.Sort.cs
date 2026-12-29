using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public enum SnippetSort { DefaultOrder, UseCount, LastUsed, Modified }

public partial class ManagerWindow
{
    public static readonly DependencyProperty SortModeProperty = DependencyProperty.Register(
        nameof(SortMode), typeof(SnippetSort), typeof(ManagerWindow));

    public SnippetSort SortMode
    {
        get => (SnippetSort)GetValue(SortModeProperty);
        private set => SetValue(SortModeProperty, value);
    }

    private bool _ascending;
    private bool ManualOrder => SortMode == SnippetSort.DefaultOrder;
    private bool CanReorder => ManualOrder && !HasFilter && !_filterDebounce.IsEnabled && !_filterRefreshPending;

    private IEnumerable<T> SortRows<T>(IEnumerable<T> rows, Func<T, Snippet> snippet)
    {
        // LINQ's stable ordering preserves the source order on ties. Missing dates
        // stay last even when looking for the oldest actual use.
        var mode = SortMode;
        if (mode == SnippetSort.DefaultOrder) return rows;
        long Key(T row)
        {
            var sn = snippet(row);
            return mode switch
            {
                SnippetSort.UseCount => UseCount(sn.Id),
                SnippetSort.LastUsed => LastUsed(sn.Id)?.UtcTicks ?? (_ascending ? long.MaxValue : long.MinValue),
                _ => sn.UpdatedAt.UtcTicks
            };
        }
        return _ascending ? rows.OrderBy(Key) : rows.OrderByDescending(Key);
    }

    private int UseCount(string id) => _sampleStats?.GetValueOrDefault(id).Count ?? AppState.Current.Usage.CountOf(id);
    private DateTimeOffset? LastUsed(string id) => _sampleStats == null
        ? AppState.Current.Usage.LastUsedOf(id) : _sampleStats.GetValueOrDefault(id).Last;

    internal string RowMetric(Snippet sn) => SortMode switch
    {
        SnippetSort.UseCount => $"{L("Manager.UseCount")} · {UseCount(sn.Id)}",
        SnippetSort.LastUsed => LastUsed(sn.Id) is { } last ? last.ToLocalTime().ToString("yyyy-MM-dd HH:mm") : L("Manager.NeverUsed"),
        SnippetSort.Modified => sn.UpdatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
        _ => ""
    };

    private void UpdateStats()
    {
        UsageStat.Text = _editing == null ? "" : UsageText(_editing.Id);
        ModifiedStat.Text = _editing == null ? "" : $"{L("Manager.Modified")} · {_editing.UpdatedAt.ToLocalTime():yyyy-MM-dd HH:mm}";
    }

    private bool _groupResults;
    private bool Grouped => _shortcutTab == GlobalTab && _groupResults;

    private sealed class ResultGroup(Category category, int total, bool folded) : INotifyPropertyChanged
    {
        public Category Category => category;
        public int Total => total;
        public bool Folded => folded;
        public string Name => $"{category.Name} · {CountText}";
        public string FoldName => $"{L(folded ? "Manager.UnfoldGroup" : "Manager.FoldGroup")} · {Name}";
        public string Chevron => folded ? "\uE76C" : "\uE70D";
        public Visibility PickVisibility => folded ? Visibility.Collapsed : Visibility.Visible;
        private int _selected;
        public string CountText => _selected == 0 ? $"{total}" : $"{_selected}/{total}";
        public string Action => L(_selected == total ? "Manager.Unselect" : "Manager.SelectAll");
        public string ActionName => $"{Action} · {category.Name} · {CountText}";
        public event PropertyChangedEventHandler? PropertyChanged;

        public void Update(int selected)
        {
            if (selected == _selected) return;
            _selected = selected;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }

    private List<ShortcutRow> OrderResults(List<ShortcutRow> rows)
    {
        _resultGroups.Clear();
        if (!Grouped)
            return ManualOrder ? rows : SortRows(rows, r => r.Item)
                .Select(r => r with { Details = $"{r.Category.Name} · {RowMetric(r.Item)}" }).ToList();

        // Group before sorting so a metric change never reshuffles the category headings.
        var ordered = new List<ShortcutRow>(rows.Count);
        foreach (var group in rows.GroupBy(r => r.Category))
        {
            var header = new ResultGroup(group.Key, group.Count(), _folded.Contains(group.Key));
            _resultGroups.Add(header);
            if (header.Folded) continue;
            foreach (var row in SortRows(group, r => r.Item))
                ordered.Add(row with { Group = header, Details = ManualOrder ? UsageText(row.Id) : RowMetric(row.Item) });
        }
        return ordered;
    }

    private void OnPickGroup(object sender, RoutedEventArgs e)
    {
        if (!Grouped || sender is not Button { DataContext: CollectionViewGroup group }) return;
        var rows = group.Items.Cast<ShortcutRow>().ToList();
        var items = rows.Select(r => r.Item);
        if (rows.All(r => r.Picked)) _globalPicks.ExceptWith(items);
        else _globalPicks.UnionWith(items);
        ShortcutRows.Items.Refresh();
        UpdateGlobalSelection();
    }

    private void OnGroupResults(object sender, RoutedEventArgs e) => ToggleGrouping();

    private void ToggleGrouping()
    {
        _groupResults = !_groupResults;
        GroupResults.Tag = _groupResults ? "active" : null;
        FilterShortcuts();
    }

    private void OnResultSort(object sender, RoutedEventArgs e)
    {
        var mode = sender == OrderByUses ? SnippetSort.UseCount : SnippetSort.Modified;
        SetSort(mode, SortMode == mode && !_ascending);
    }

    private void UpdateResultOrder(bool compact) =>
        GlobalOrder.Visibility = !compact && _shortcutTab == GlobalTab ? Visibility.Visible : Visibility.Collapsed;

    private void OnSortMenu(object sender, RoutedEventArgs e)
    {
        var menu = BuildSortMenu();
        menu.PlacementTarget = (Button)sender;
        menu.Placement = PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    internal ContextMenu BuildSortMenu()
    {
        var menu = new ContextMenu { Style = (Style)FindResource("DarkContextMenu"), FlowDirection = FlowDirection };
        void Add(string label, string glyph, bool active, Action choose)
        {
            var item = new MenuItem
            {
                Header = label, Style = (Style)FindResource("DarkMenuItem"), IsChecked = active,
                Icon = new TextBlock
                {
                    Text = active ? "\uE73E" : glyph, FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    Foreground = (Brush)FindResource(active ? "Brush.Accent" : "Brush.TextMuted")
                }
            };
            item.Click += (_, _) => choose();
            menu.Items.Add(item);
        }
        if (_shortcutTab == GlobalTab)
        {
            Add(L("Manager.GroupByCategory"), "\uE8B7", Grouped, ToggleGrouping);
            menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        }
        foreach (var mode in Enum.GetValues<SnippetSort>())
        {
            var glyph = mode switch
            {
                SnippetSort.UseCount => "\uE9D9", SnippetSort.LastUsed => "\uE823",
                SnippetSort.Modified => "\uE70F", _ => "\uE8FD"
            };
            Add(L("Manager." + mode), glyph, mode == SortMode, () => SetSort(mode, mode == SortMode && _ascending));
        }
        if (!ManualOrder)
        {
            menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
            Add(L("Manager.Descending"), "\uE74B", !_ascending, () => SetSort(SortMode, false));
            Add(L("Manager.Ascending"), "\uE74A", _ascending, () => SetSort(SortMode, true));
        }
        return menu;
    }

    private void UpdateSortButtons()
    {
        SortLabel.Text = ManualOrder ? L("Manager.Sort") : L("Manager." + SortMode);
        SortIcon.Text = ManualOrder ? "\uE8CB" : _ascending ? "\uE74A" : "\uE74B";
        var label = ManualOrder ? L("Manager.DefaultOrder") : L(_ascending ? "Manager.Ascending" : "Manager.Descending");
        void UpdateOrder(Button button, TextBlock arrow, SnippetSort mode)
        {
            bool active = SortMode == mode;
            button.Tag = active ? "active" : null;
            arrow.Text = active ? SortIcon.Text : "";
            AutomationProperties.SetName(button, L("Manager." + mode) + (active ? $" · {label}" : ""));
        }
        UpdateOrder(OrderByUses, UsesArrow, SnippetSort.UseCount);
        UpdateOrder(OrderByModified, ModifiedArrow, SnippetSort.Modified);
        foreach (var button in new[] { SortButton, ShortcutSort })
            AutomationProperties.SetName(button, $"{SortLabel.Text} · {label}");
    }

    private void SetSort(SnippetSort mode, bool ascending)
    {
        _ascending = ascending;
        SortMode = mode;
        UpdateSortButtons();
        ApplyFilter();
        if (_shortcutTab != null) FilterShortcuts();
    }

    // A save prompt can run inside SelectionChanged. Wait for the new editor to
    // settle before repositioning a modified row or refreshing usage on activation.
    private void QueueSortedRefresh()
    {
        if (ManualOrder && _categoryFilter == default) return;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (IsVisible && (!ManualOrder || _categoryFilter != default) && !HasOpenOwnedWindow() && _editing == SelectedSnippet
                && !_filterDebounce.IsEnabled && !_filterRefreshPending) ApplyFilter();
        }));
    }

    private Dictionary<string, (int Count, DateTimeOffset? Last)>? _sampleStats;

    internal void ShotsGrouped(SnippetSort mode)
    {
        _sampleStats = new();
        int i = 0;
        var now = DateTimeOffset.Now;
        foreach (var sn in _cats.SelectMany(c => c.Snippets))
        {
            _sampleStats[sn.Id] = (12 + i * 13 % 31, now.AddHours(-i));
            sn.UpdatedAt = now.AddDays(-i++).AddMinutes(-i * 12);
        }
        ShowLibraryTab(GlobalTab);
        ToggleGrouping();
        SetSort(mode, false);
        ShortcutRows.SelectedIndex = 0;
        ShortcutRows.ScrollIntoView(ShortcutRows.SelectedItem);
    }

    internal void ShotsSort(SnippetSort mode)
    {
        if (SelectedCategory is not { } category) return;
        _sampleStats = new();
        var now = DateTimeOffset.Now;
        int index = 0;
        foreach (var sn in category.Snippets)
        {
            _sampleStats[sn.Id] = index switch { 0 => (12, now.AddDays(-2)), 1 => (36, now.AddHours(-1)), _ => (0, null) };
            sn.UpdatedAt = now.AddDays(-7 + index++);
        }
        RecentCount.Text = _sampleStats.Values.Count(x => x.Count > 0).ToString();
        Snippets.SelectedItem = mode == SnippetSort.Modified ? category.Snippets.LastOrDefault() : category.Snippets.ElementAtOrDefault(1);
        SetSort(mode, false);
        UpdateStats();
    }
}

public sealed class SnippetMetricConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type type, object parameter, CultureInfo culture) =>
        values is [Snippet sn, ManagerWindow manager, SnippetSort] ? manager.RowMetric(sn) : "";

    public object[] ConvertBack(object value, Type[] types, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
