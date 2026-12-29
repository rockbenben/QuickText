using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private enum Kind { Any, Plain, Image, Variables, Code }
    private enum Star { Any, Favorite, Other }
    private enum Use { Any, Used, Never, Week, Inactive }
    private readonly record struct Criteria(Kind Type, Star Favorite, Use Usage);
    private Criteria _categoryFilter, _favoritesFilter, _recentFilter, _globalFilter, _appliedCriteria;
    private Criteria CurrentCriteria => _shortcutTab == null ? _categoryFilter :
        _shortcutTab == GlobalTab ? _globalFilter : _shortcutTab == FavoritesTab ? _favoritesFilter : _recentFilter;
    private bool HasFilter => _categoryFilter != default || _filter.Length > 0;

    private bool MatchesCriteria(Snippet sn, Criteria filter, DateTimeOffset now)
    {
        bool type = filter.Type switch
        {
            Kind.Plain => !sn.IsImage && !sn.UseVariables && string.IsNullOrEmpty(sn.CodeFormat),
            Kind.Image => sn.IsImage,
            Kind.Variables => !sn.IsImage && sn.UseVariables,
            Kind.Code => !sn.IsImage && !string.IsNullOrEmpty(sn.CodeFormat),
            _ => true
        };
        if (!type || (filter.Favorite != Star.Any && FavoriteIds.Contains(sn.Id) != (filter.Favorite == Star.Favorite)))
            return false;
        return filter.Usage switch
        {
            Use.Used => UseCount(sn.Id) > 0,
            Use.Never => UseCount(sn.Id) == 0,
            Use.Week => LastUsed(sn.Id) >= now.AddDays(-7),
            Use.Inactive => LastUsed(sn.Id) <= now.AddDays(-30),
            _ => true
        };
    }

    private bool MatchesKeyword(Snippet sn)
    {
        if (_filter.Length == 0) return true;
        var field = (SearchField)FilterField.SelectedIndex;
        bool Matches(string value) => value.Contains(_filter, StringComparison.OrdinalIgnoreCase);
        return (field is SearchField.All or SearchField.Name && Matches(sn.Name))
            || (field is SearchField.All or SearchField.Body && Matches(sn.Body))
            || (field is SearchField.All or SearchField.Abbr && Matches(sn.Abbr));
    }

    private static bool MatchesShortcut(ShortcutRow row, string query)
    {
        bool Matches(string value) => value.Contains(query, StringComparison.OrdinalIgnoreCase);
        return query.Length == 0 || Matches(row.Category.Name) || Matches(row.Item.Name)
            || Matches(row.Item.Abbr) || Matches(row.Item.Body);
    }

    private void InitAdvanced()
    {
        void Add(WrapPanel group, TextBlock label, params string[] keys)
        {
            foreach (var key in keys)
            {
                var option = new RadioButton
                {
                    Style = (Style)FindResource("ChipToggle"), Content = L(key),
                    GroupName = group.Name, Margin = new Thickness(0, 0, 5, 6)
                };
                AutomationProperties.SetName(option, $"{label.Text} · {option.Content}");
                option.Checked += (_, _) => PreviewCriteria();
                group.Children.Add(option);
            }
        }
        Add(KindChoices, KindLabel, "Manager.Any", "Manager.CodeFormat.PlainText", "Manager.ImageSection", "Manager.Variables", "Manager.Code");
        Add(StarChoices, StarLabel, "Manager.Any", "Search.Favorites", "Manager.NotFavorite");
        Add(UsageChoices, UsageLabel, "Manager.Any", "Manager.Used", "Manager.NeverUsed", "Manager.UsedWeek", "Manager.Inactive");
        UpdateFilterStrip();
    }

    private void UpdateFilterStrip()
    {
        var filter = CurrentCriteria;
        static string Label(WrapPanel group, int index) => (string)((RadioButton)group.Children[index]).Content;
        var labels = new[] { Label(KindChoices, (int)filter.Type), Label(StarChoices, (int)filter.Favorite),
            Label(UsageChoices, (int)filter.Usage) }.Where(text => text != L("Manager.Any"));
        FilterSummary.Text = filter == default ? L("Manager.Advanced") : string.Join(" · ", labels);
        AdvancedButton.ToolTip = $"{FilterSummary.Text}  ·  Ctrl+Shift+L";
        AutomationProperties.SetHelpText(AdvancedButton, FilterSummary.Text);
        ResetFilters.Visibility = filter == default ? Visibility.Collapsed : Visibility.Visible;
        AdvancedButton.SetResourceReference(BackgroundProperty, filter == default ? "Brush.ButtonBg" : "Brush.RowSelected");
    }

    private bool _loadingChoices;
    private void SetChoices(Criteria filter)
    {
        _loadingChoices = true;
        try
        {
            ((RadioButton)KindChoices.Children[(int)filter.Type]).IsChecked = true;
            ((RadioButton)StarChoices.Children[(int)filter.Favorite]).IsChecked = true;
            ((RadioButton)UsageChoices.Children[(int)filter.Usage]).IsChecked = true;
        }
        finally { _loadingChoices = false; }
        PreviewCriteria();
    }

    private Criteria Choices()
    {
        static int Selected(WrapPanel group) => group.Children.Cast<RadioButton>().TakeWhile(b => b.IsChecked != true).Count();
        return new((Kind)Selected(KindChoices), (Star)Selected(StarChoices), (Use)Selected(UsageChoices));
    }

    private void PreviewCriteria()
    {
        if (_loadingChoices || AdvancedPane.Visibility != Visibility.Visible) return;
        var filter = Choices();
        var query = ShortcutQuery.Text.Trim();
        var now = DateTimeOffset.Now;
        int count = _shortcutTab == null
            ? SelectedCategory?.Snippets.Count(sn => MatchesCriteria(sn, filter, now) && MatchesKeyword(sn)) ?? 0
            : _shortcuts.Count(row => MatchesCriteria(row.Item, filter, now) && MatchesShortcut(row, query));
        MatchCount.Text = string.Format(L("Manager.ShowMatches"), count);
        ClearChoices.IsEnabled = filter != default;
        FilterHint.Visibility = count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnAdvanced(object sender, RoutedEventArgs e)
    {
        CloseResultKeys();
        if (_filterDebounce.IsEnabled) ApplyFilter();
        var scope = _shortcutTab == null ? SelectedCategory?.Name ?? L("Manager.Categories")
            : _shortcutTab == GlobalTab ? L("Search.AllCategories") : L(_shortcutTab == RecentTab ? "Search.Recents" : "Search.Favorites");
        var query = _shortcutTab == null ? _filter : ShortcutQuery.Text.Trim();
        FilterScope.Text = query.Length == 0 ? scope : $"{scope} · {query}";
        StarLabel.Visibility = StarChoices.Visibility = _shortcutTab == FavoritesTab ? Visibility.Collapsed : Visibility.Visible;
        FilterStrip.Visibility = Visibility.Collapsed;
        LibraryPane.Visibility = ShortcutPane.Visibility = Visibility.Collapsed;
        AdvancedPane.Visibility = Visibility.Visible;
        SetChoices(CurrentCriteria);
        ChoicesScroll.ScrollToTop();
        if (IsActive) KindChoices.Children[(int)CurrentCriteria.Type].Focus();
    }

    private void CloseAdvanced()
    {
        if (AdvancedPane.Visibility != Visibility.Visible) return;
        AdvancedPane.Visibility = Visibility.Collapsed;
        FilterStrip.Visibility = Visibility.Visible;
        LibraryPane.Visibility = _shortcutTab == null ? Visibility.Visible : Visibility.Collapsed;
        ShortcutPane.Visibility = _shortcutTab != null ? Visibility.Visible : Visibility.Collapsed;
        if (IsActive) AdvancedButton.Focus();
    }

    private void OnCancelAdvanced(object sender, RoutedEventArgs e) => CloseAdvanced();
    private void OnClearChoices(object sender, RoutedEventArgs e) => SetChoices(default);
    private void OnResetFilters(object sender, RoutedEventArgs e) => SetCriteria(default);
    private void OnApplyChoices(object sender, RoutedEventArgs e) => SetCriteria(Choices());

    private void SetCriteria(Criteria filter)
    {
        CloseAdvanced();
        if (_shortcutTab == null)
        {
            _categoryFilter = filter;
            ApplyFilter();
        }
        else
        {
            if (_shortcutTab == FavoritesTab) _favoritesFilter = filter;
            else if (_shortcutTab == GlobalTab) _globalFilter = filter;
            else _recentFilter = filter;
            FilterShortcuts();
        }
        UpdateFilterStrip();
    }

    private void RevealThroughFilters(Snippet sn)
    {
        if (!MatchesKeyword(sn)) FilterBox.Clear();
        if (!MatchesCriteria(sn, _categoryFilter, DateTimeOffset.Now))
        {
            _categoryFilter = default;
            UpdateFilterStrip();
        }
    }

    private void FavoritesChanged()
    {
        RefreshShortcuts();
        if (_categoryFilter.Favorite != Star.Any) ApplyFilter();
    }

    internal void ShotsAdvanced(bool open, bool empty = false)
    {
        if (SelectedCategory is not { } category || category.Snippets.Count < 2) return;
        var sample = category.Snippets[1];
        sample.UseVariables = true;
        FavoriteIds = [sample.Id];
        FavoritesCount.Text = "1";
        OnAdvanced(this, new RoutedEventArgs());
        SetChoices(new(Kind.Variables, Star.Favorite, empty ? Use.Used : Use.Never));
        if (!open) OnApplyChoices(this, new RoutedEventArgs());
    }
}
