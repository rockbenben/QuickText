using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    public static readonly DependencyProperty FavoriteIdsProperty = DependencyProperty.Register(
        nameof(FavoriteIds), typeof(HashSet<string>), typeof(ManagerWindow));

    public HashSet<string> FavoriteIds
    {
        get => (HashSet<string>)GetValue(FavoriteIdsProperty);
        private set => SetValue(FavoriteIdsProperty, value);
    }

    private sealed record ShortcutRow(Category Category, Snippet Item, string Details, ManagerWindow? Owner = null)
    {
        public bool Picked
        {
            get => Owner?._globalPicks.Contains(Item) == true;
            set
            {
                if (Owner == null) return;
                if (value) Owner._globalPicks.Add(Item);
                else Owner._globalPicks.Remove(Item);
                bool reveal = value && Owner._globalPicks.Count == 1;
                Owner.UpdateGlobalSelection();
                if (reveal) Owner.Dispatcher.InvokeAsync(() =>
                {
                    if (Picked && Owner.ShortcutRows.Items.Contains(this))
                        Owner.ShortcutRows.ScrollIntoView(this);
                }, System.Windows.Threading.DispatcherPriority.Background);
            }
        }
        public Visibility MoveVisibility => Owner != null ? Visibility.Visible : Visibility.Collapsed;
        public string Id => Item.Id;
        public string Title => SnippetLabel(Item);
        public string RowHint => Owner == null ? Details : $"{Details}\n{L("Manager.DragResult")}";
        public ResultGroup? Group { get; init; }
        public string DetailIcon => Group == null ? "\uE8B7" : Owner?.SortMode switch
        {
            SnippetSort.Modified => "\uE70F",
            SnippetSort.UseCount => "\uE9D9",
            _ => "\uE823"
        };
        public string Name => Group == null ? $"{Title} · {Details}" : $"{Title} · {Category.Name} · {Details}";
    }

    private Button? _shortcutTab;
    private readonly HashSet<Snippet> _globalPicks = [];
    private string _globalQuery = "";
    private List<ShortcutRow> _shortcuts = [];

    // Use the outer height so changing padding does not retrigger the breakpoint.
    private void OnWorkspaceSizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool compact = e.NewSize.Height < 375;
        UpdateResultOrder(compact);
        Grid.SetRow(FilterStrip, compact ? 0 : 1);
        Grid.SetColumn(FilterStrip, compact ? 1 : 0);
        FilterStrip.Margin = compact ? new Thickness(2, 0, 0, 0) : new Thickness(0, 0, 0, 7);
        GlobalLabel.Visibility = FilterSummary.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        GlobalTab.Padding = AdvancedButton.Padding = compact ? new Thickness(5, 1, 5, 1) : new Thickness(7, 4, 7, 4);
        bool shortScreen = e.NewSize.Height < 330;
        Sidebar.Margin = shortScreen ? new Thickness(14, 1, 12, 1) : new Thickness(14, 10, 12, 8);
        LibraryTabs.Margin = shortScreen ? new Thickness() : new Thickness(0, 0, 0, 7);
        foreach (Button tab in LibraryTabs.Children)
            tab.Padding = new Thickness(3, shortScreen ? 1 : 5, 3, shortScreen ? 1 : 5);
    }

    private void RefreshShortcuts()
    {
        var state = AppState.Current;
        UpdateStats();
        FavoriteIds = state.Usage.FavoriteIds.ToHashSet();
        var recent = state.Recents(9);
        RecentCount.Text = recent.Count.ToString();
        FavoritesCount.Text = (state.Favorites().Count + _uncommittedSnippets.Count(FavoriteIds.Contains)).ToString();
        if (_shortcutTab == GlobalTab)
        {
            _shortcuts = _cats.SelectMany(c => c.Snippets.Select(sn => new ShortcutRow(c, sn, c.Name, this))).ToList();
            FilterShortcuts();
        }
        else if (_shortcutTab != null)
            LoadShortcuts(_shortcutTab == RecentTab ? recent.Select(sn => sn.Id).ToArray() : state.Usage.FavoriteIds);
    }

    private void OnLibraryTab(object sender, RoutedEventArgs e) => ShowLibraryTab((Button)sender);

    private void ShowLibraryTab(Button tab)
    {
        CloseAdvanced();
        CloseGroupFinder();
        CloseResultKeys();
        SetResultView(ResultView.Closed);
        bool browse = tab != LibraryTab;
        if (_shortcutTab == GlobalTab) _globalQuery = ShortcutQuery.Text;
        if (_shortcutTab == GlobalTab || tab == GlobalTab)
        {
            _shortcutTab = null;
            ShortcutQuery.Text = tab == GlobalTab ? _globalQuery : "";
        }
        if (tab != GlobalTab)
        {
            _globalPicks.Clear();
            GlobalActions.Visibility = Visibility.Collapsed;
        }
        ResultHints.Visibility = GlobalHeader.Visibility = tab == GlobalTab ? Visibility.Visible : Visibility.Collapsed;
        _shortcutTab = browse ? tab : null;
        UpdateResultOrder(GlobalLabel.Visibility == Visibility.Collapsed);
        UpdateFilterStrip();
        foreach (var button in new[] { LibraryTab, RecentTab, FavoritesTab, GlobalTab })
            button.Tag = button == tab ? "active" : null;
        LibraryPane.Visibility = browse ? Visibility.Collapsed : Visibility.Visible;
        ShortcutPane.Visibility = browse ? Visibility.Visible : Visibility.Collapsed;
        if (browse)
        {
            RefreshShortcuts();
            ShortcutQuery.Focus();
            ShortcutQuery.SelectAll();
        }
        else
        {
            ShortcutQuery.Clear();
            _shortcuts = [];
            ShortcutRows.ItemsSource = null;
            if (SelectedSnippet is { } snippet) Snippets.ScrollIntoView(snippet);
        }
    }

    private void OnShortcutQuery(object sender, TextChangedEventArgs e)
    {
        if (_shortcutTab != null) FilterShortcuts();
    }

    private void OnClearShortcut(object sender, RoutedEventArgs e)
    {
        ShortcutQuery.Clear();
        ShortcutQuery.Focus();
    }

    // Resolve the manager's editable rows once per list change, not once per keystroke.
    private void LoadShortcuts(IReadOnlyList<string> ids)
    {
        var wanted = ids.ToHashSet();
        var rows = new Dictionary<string, ShortcutRow>();
        foreach (var category in _cats)
        foreach (var sn in category.Snippets)
        {
            if (!wanted.Contains(sn.Id)) continue;
            var detail = UsageText(sn.Id);
            rows[sn.Id] = new(category, sn, $"{category.Name} · {detail}");
        }

        _shortcuts = ids.Where(rows.ContainsKey).Select(id => rows[id]).ToList();
        FilterShortcuts();
    }

    private void FilterShortcuts(Category? jump = null, bool keepOffset = false)
    {
        var query = ShortcutQuery.Text.Trim();
        ShortcutPlaceholder.Visibility = ShortcutQuery.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        int index = ShortcutRows.SelectedIndex;
        var current = ShortcutRows.SelectedItem as ShortcutRow;
        var filter = CurrentCriteria;
        var now = DateTimeOffset.Now;
        var results = query.Length == 0 && filter == default ? _shortcuts : _shortcuts.Where(row =>
            MatchesCriteria(row.Item, filter, now) && MatchesShortcut(row, query)).ToList();
        results = OrderResults(results);
        // A save rebuilds the rows. Keep the same viewport when the edited item
        // stayed in place, but follow the new position after a re-sort.
        var scroll = _resultView != ResultView.Closed && !Grouped && current?.Group == null && index >= 0 && index < results.Count &&
            results[index].Id == current?.Id
            ? TreeSearch.FindAncestor<ScrollViewer>(ShortcutRows.ItemContainerGenerator.ContainerFromIndex(index))
            : null;
        var offset = scroll?.VerticalOffset;
        if (Grouped)
        {
            var view = new ListCollectionView(results);
            // Explicit group names keep empty headings in the view without adding
            // fake snippets to keyboard navigation, preview or batch commands.
            var grouping = new PropertyGroupDescription(nameof(ShortcutRow.Group));
            if (_resultGroups.Any(g => g.Folded))
                foreach (var group in _resultGroups) grouping.GroupNames.Add(group);
            view.GroupDescriptions.Add(grouping);
            ShortcutRows.ItemsSource = view;
        }
        else ShortcutRows.ItemsSource = results;
        UpdateGroupTools();
        if (_shortcutTab == GlobalTab)
        {
            if (_globalPicks.Count > 0) _globalPicks.IntersectWith(results.Select(r => r.Item));
            UpdateGlobalSelection();
        }
        if (results.Count != 0)
        {
            ShortcutRows.SelectedItem = results.FirstOrDefault(r => r.Category == jump)
                ?? results.FirstOrDefault(r => r.Id == current?.Id)
                ?? results[Math.Clamp(index, 0, results.Count - 1)];
            if (scroll != null) scroll.ScrollToVerticalOffset(offset.GetValueOrDefault());
            else if (!keepOffset) ShortcutRows.ScrollIntoView(ShortcutRows.SelectedItem);
        }
        if (_resultView == ResultView.Edit || results.Count == 0) UpdateResultView();
        ShortcutEmpty.Visibility = results.Count == 0 && _resultGroups.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ShortcutEmpty.Text = filter != default ? L("Manager.FilterMiss") : query.Length > 0 ? string.Format(L("Search.NoMatch"), query)
            : _shortcutTab == GlobalTab ? L("Search.Empty.Title") : L(_shortcutTab == RecentTab ? "Search.NoRecents" : "Manager.NoFavorites");
    }

    private List<ShortcutRow> GlobalSelection() =>
        ShortcutRows.Items.Cast<ShortcutRow>().Where(row => row.Picked).ToList();

    private void UpdateGlobalSelection()
    {
        _keyRange = null;
        var rows = ShortcutRows.Items.Cast<ShortcutRow>();
        if (ShortcutRows.Items.Groups is { } groups)
            foreach (CollectionViewGroup group in groups)
                if (group.Name is ResultGroup header)
                    header.Update(group.Items.Cast<ShortcutRow>().Count(row => row.Picked));
        var selected = GlobalSelection();
        bool picking = selected.Count > 0;
        var sources = Grouped && !picking ? _resultGroups.Select(g => g.Category).ToList()
            : (picking ? selected : rows).Select(r => r.Category).Distinct().ToList();
        int matches = Grouped ? _resultGroups.Sum(g => g.Total) : ShortcutRows.Items.Count;
        GlobalAllLabel.Text = L(matches > ShortcutRows.Items.Count ? "Manager.SelectExpanded" : "Manager.SelectAll");
        var count = picking ? string.Format(L("Trash.Selected"), selected.Count)
                            : string.Format(L("Search.Count.Hits"), matches);
        GlobalSummary.Text = $"{count}  ·  {L("Manager.Categories")} {sources.Count}";
        GlobalSummary.ToolTip = string.Join(Environment.NewLine, sources.Select(c => c.Name));
        var delete = string.Format(L("Manager.DeleteSelected"), selected.Count);
        GlobalDelete.ToolTip = $"{delete}  ·  Del";
        System.Windows.Automation.AutomationProperties.SetName(GlobalDelete, delete);
        GlobalAll.IsEnabled = selected.Count < ShortcutRows.Items.Count;
        GlobalClear.Visibility = GlobalActions.Visibility = picking ? Visibility.Visible : Visibility.Collapsed;
        bool remove = picking && selected.All(row => FavoriteIds.Contains(row.Id));
        GlobalStarIcon.Text = remove ? "\uE735" : "\uE734";
        GlobalStarLabel.Text = L(remove ? "Ctx.Unfavorite" : "Ctx.Favorite");
        UpdateResultHints();
    }

    private void OnGlobalPick(object sender, RoutedEventArgs e)
    {
        if (sender == GlobalAll || sender == GlobalClear)
        {
            _globalPicks.Clear();
            if (sender == GlobalAll)
                _globalPicks.UnionWith(ShortcutRows.Items.Cast<ShortcutRow>().Select(r => r.Item));
            ShortcutRows.Items.Refresh();
        }
        UpdateGlobalSelection();
    }

    private void OnGlobalStar(object sender, RoutedEventArgs e)
    {
        var selected = GlobalSelection();
        var state = AppState.Current;
        bool remove = selected.All(row => state.IsFavorite(row.Id));
        foreach (var row in selected)
            if (state.IsFavorite(row.Id) == remove) state.ToggleFavorite(row.Id);
        FavoritesChanged();
    }

    internal void ShotsGlobal(bool batch = false)
    {
        if (_cats.Count >= 2)
        {
            _cats[0].Snippets.Add(new Snippet { Name = "稍后回复", Abbr = "hf", Body = "已收到消息，我会在今天下班前回复。" });
            _cats[1].Snippets.Add(new Snippet { Name = "确认交付时间", Body = "谢谢你的确认。\n请在周五前回复预计交付时间。" });
        }
        ShowLibraryTab(GlobalTab);
        ShortcutQuery.Text = "回复";
        if (batch) OnGlobalPick(GlobalAll, new RoutedEventArgs());
    }

    internal void ShotsShortcuts(bool favorites)
    {
        ShowLibraryTab(favorites ? FavoritesTab : RecentTab);
        var ids = _cats.SelectMany(c => c.Snippets).Take(5).Select(s => s.Id).ToArray();
        var stars = ids.Where((_, i) => i % 2 == 0).ToArray();
        FavoriteIds = stars.ToHashSet();
        FavoritesCount.Text = stars.Length.ToString();
        RecentCount.Text = ids.Length.ToString();
        var shown = (favorites ? stars : ids).ToHashSet();
        _shortcuts = [];
        foreach (var category in _cats)
        foreach (var snippet in category.Snippets.Where(sn => shown.Contains(sn.Id)))
        {
            var detail = string.Format(L("Manager.UsageStat"), 25 - Array.IndexOf(ids, snippet.Id) * 4, "12/26 10:30");
            _shortcuts.Add(new(category, snippet, $"{category.Name} · {detail}"));
            if (snippet == _editing) UsageStat.Text = detail;
        }
        FilterShortcuts();
    }

    private void OnFavorite(object sender, RoutedEventArgs e)
    {
        var item = ((Button)sender).DataContext;
        var id = item is ShortcutRow row ? row.Id : ((Snippet)item).Id;
        ToggleFavorite(id);
    }

    private void ToggleFavorite(string id)
    {
        AppState.Current.ToggleFavorite(id);
        FavoritesChanged();
    }

    private void OnEditResult(object sender, RoutedEventArgs e) =>
        OpenShortcut((ShortcutRow)((Button)sender).DataContext, quick: true);

    private void OnResultMenuOpening(object sender, ContextMenuEventArgs e)
    {
        var container = e.OriginalSource is DependencyObject source
            ? ItemsControl.ContainerFromElement(ShortcutRows, source) as ListBoxItem : null;
        var target = container?.DataContext ?? (e.CursorLeft == -1 ? ShortcutRows.SelectedItem : null);
        if (!PopulateResultMenu(target)) e.Handled = true;
    }

    internal bool PopulateResultMenu(object? target)
    {
        var menu = ShortcutRows.ContextMenu!;
        menu.Items.Clear();
        if (_shortcutTab != GlobalTab || target is not ShortcutRow row || !ShortcutRows.Items.Contains(row))
            return false;

        // Capture the clicked row independently of checked rows and the active editor.
        menu.FlowDirection = FlowDirection;
        var caption = $"{row.Category.Name}  ·  {row.Title}";
        menu.Items.Add(new MenuItem
        {
            Header = caption, HeaderTemplate = (DataTemplate)FindResource("CategoryMenuHeader"),
            Style = (Style)FindResource("DarkMenuItem"), IsEnabled = false, Opacity = 1,
            Foreground = (Brush)FindResource("Brush.TextMuted"), FontSize = 12
        });
        var preview = WithGlyph(L("Trash.Preview"), "\uE890", (Brush)FindResource("Brush.Accent"));
        preview.InputGestureText = "Ctrl+Space";
        preview.Click += (_, _) => PreviewResult(row);
        menu.Items.Add(preview);
        var edit = WithGlyph(L("Ctx.Edit"), "\uE70F");
        edit.InputGestureText = "F2";
        edit.Click += (_, _) => OpenShortcut(row, quick: true);
        menu.Items.Add(edit);
        var locate = WithGlyph(L("Manager.LocateResult"), "\uE8B7");
        locate.InputGestureText = "Enter";
        locate.Click += (_, _) => OpenShortcut(row);
        menu.Items.Add(locate);
        menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        bool favorite = AppState.Current.IsFavorite(row.Id);
        var star = WithGlyph(L(favorite ? "Ctx.Unfavorite" : "Ctx.Favorite"), favorite ? "\uE735" : "\uE734",
            (Brush)FindResource("Brush.Star"));
        star.Click += (_, _) => ToggleFavorite(row.Id);
        menu.Items.Add(star);
        var move = WithGlyph(L("Manager.MoveTo"), "\uE8DE");
        AddDestinations(move, [row]);
        menu.Items.Add(move);
        return true;
    }

    internal ContextMenu? ShotsResultMenu()
    {
        ShotsGlobal();
        return PopulateResultMenu(ShortcutRows.Items.Cast<ShortcutRow>().FirstOrDefault()) ? ShortcutRows.ContextMenu : null;
    }

    private void OnOpenShortcut(object sender, RoutedEventArgs e) => OpenShortcut((ShortcutRow)((Button)sender).DataContext);

    private void OpenShortcut(ShortcutRow row, bool quick = false)
    {
        if (_editing != row.Item && !TryLeaveEditor()) return;
        if (!_cats.Contains(row.Category) || !row.Category.Snippets.Contains(row.Item)) return;
        if (!quick) ShowLibraryTab(LibraryTab);
        CategoryQuery.Clear();
        RevealThroughFilters(row.Item);
        Categories.SelectedItem = row.Category;
        if (_editing != row.Item) RefreshSnippets(row.Item);
        else if (Snippets.SelectedItems.Count > 1) KeepOnlyPrimary();
        Categories.ScrollIntoView(row.Category);
        Snippets.ScrollIntoView(row.Item);
        if (quick)
        {
            if (_editing != row.Item || _shortcutTab != GlobalTab) return;
            SetResultView(ResultView.Edit);
            var current = ShortcutRows.Items.Cast<ShortcutRow>().FirstOrDefault(r => r.Item == row.Item);
            if (current != null)
            {
                ShortcutRows.SelectedItem = current;
                ShortcutRows.ScrollIntoView(current);
            }
            SnippetName.Focus();
            SnippetName.SelectAll();
        }
        else Snippets.Focus();
    }

    private void OnShortcutKey(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None || e.OriginalSource is Button) return;
        if (e.Key == Key.Enter && ShortcutRows.SelectedItem is ShortcutRow row) OpenShortcut(row);
        else if (sender == ShortcutQuery && e.Key is Key.Up or Key.Down && ShortcutRows.Items.Count > 0)
        {
            ShortcutRows.SelectedIndex = Math.Clamp(ShortcutRows.SelectedIndex + (e.Key == Key.Up ? -1 : 1), 0, ShortcutRows.Items.Count - 1);
            ShortcutRows.ScrollIntoView(ShortcutRows.SelectedItem);
        }
        else return;
        e.Handled = true;
    }

    internal bool HandleLibraryKey(Key key, ModifierKeys modifiers)
    {
        if (Grouped && !AdvancedPane.IsVisible && HandleGroupKey(key, modifiers)) return true;
        if (_shortcutTab == GlobalTab && !AdvancedPane.IsVisible &&
            (ShortcutPane.IsKeyboardFocusWithin || _resultView == ResultView.Preview) &&
            ShortcutRows.SelectedItem is ShortcutRow row)
        {
            if (key == Key.Space && modifiers == ModifierKeys.Control)
            {
                if (_resultView == ResultView.Preview) OnBackToResults(this, new RoutedEventArgs());
                else PreviewResult(row);
                return true;
            }
            if (key == Key.F2 && modifiers == ModifierKeys.None)
            {
                OpenShortcut(row, quick: true);
                return true;
            }
        }
        if (_resultView == ResultView.Preview && modifiers == ModifierKeys.Control && key == Key.D)
            return true; // The hidden editor may belong to a different snippet.
        if (modifiers == ModifierKeys.Control && key is Key.D1 or Key.D2 or Key.D3)
            ShowLibraryTab(key == Key.D1 ? RecentTab : key == Key.D2 ? FavoritesTab : GlobalTab);
        else if (modifiers == ModifierKeys.None && key == Key.Escape && _shortcutTab != null)
        {
            if (_resultView != ResultView.Closed) OnBackToResults(this, new RoutedEventArgs());
            else if (ShortcutQuery.Text.Length > 0) ShortcutQuery.Clear();
            else { ShowLibraryTab(LibraryTab); Snippets.Focus(); }
        }
        else return false;
        return true;
    }
}
