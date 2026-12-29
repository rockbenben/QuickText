using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickText.Core.Localization;
using QuickText.Core.Models;
using QuickText.Core.Search;

namespace QuickText.App.Ui;

public partial class SearchPanel
{
    public static readonly RoutedCommand FavoriteCommand = new();
    public static readonly DependencyProperty FavoriteIdsProperty = DependencyProperty.Register(
        nameof(FavoriteIds), typeof(HashSet<string>), typeof(SearchPanel));

    public HashSet<string>? FavoriteIds
    {
        get => (HashSet<string>?)GetValue(FavoriteIdsProperty);
        private set => SetValue(FavoriteIdsProperty, value);
    }

    private List<Snippet> _recent = [], _favorites = [];

    private void UpdateShortcuts() => SetShortcuts(AppState.Current.Recents(9), AppState.Current.Favorites());

    private void SetShortcuts(List<Snippet> recent, List<Snippet> favorites)
    {
        _recent = recent;
        _favorites = favorites;
        RecentsCount.Text = recent.Count.ToString();
        FavoritesCount.Text = favorites.Count.ToString();
        FavoriteIds = favorites.Select(s => s.Id).ToHashSet();
    }

    private void RecordPanelUse(string id)
    {
        AppState.Current.RecordUse(id);
        if (!IsPinned || !Browsing || !IsVisible) return;
        UpdateShortcuts();
        if (QuickRail.SelectedIndex == 0) PopulateBrowseList(id);
    }

    private void ToggleFavorite(SearchHit hit)
    {
        var previous = BrowseList.SelectedItem as SearchHit;
        AppState.Current.ToggleFavorite(hit.Snippet.Id);
        SetShortcuts(_recent, AppState.Current.Favorites());
        if (Browsing && QuickRail.SelectedIndex == 1)
            PopulateBrowseList(previous?.Snippet.Id, BrowseList.SelectedIndex);
    }

    // The two pinned entries and the scrollable category list share one arrow-key order.
    private int GroupIndex => QuickRail.SelectedIndex >= 0 ? QuickRail.SelectedIndex : CategoryRail.SelectedIndex + 2;

    private int InitialGroup()
    {
        string key = AppState.Current.LastCategory;
        if (key == "@recents" && _recent.Count > 0) return 0;
        if (key == "@favorites" && _favorites.Count > 0) return 1;
        for (int i = 0; i < CategoryRail.Items.Count; i++)
            if (CategoryRail.Items[i] is Category c && key == "category:" + c.Name) return i + 2;
        return _recent.Count > 0 ? 0 : _favorites.Count > 0 ? 1 : 2;
    }

    private void SelectGroup(int index)
    {
        if (index < 0 || index >= CategoryRail.Items.Count + 2) return;
        var rail = index < 2 ? QuickRail : CategoryRail;
        int local = index < 2 ? index : index - 2;
        if (rail.SelectedIndex == local) PopulateBrowseList();
        else rail.SelectedIndex = local;
        rail.ScrollIntoView(rail.SelectedItem);
    }

    private void OnCategoryChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count == 0) return;
        (sender == QuickRail ? CategoryRail : QuickRail).SelectedIndex = -1;
        AppState.Current.LastCategory = QuickRail.SelectedIndex switch
        {
            0 => "@recents",
            1 => "@favorites",
            _ => "category:" + ((Category)CategoryRail.SelectedItem).Name
        };
        PopulateBrowseList();
        if (IsActive && Mouse.LeftButton == MouseButtonState.Pressed) Query.Focus();
    }

    private void PopulateBrowseList(string? keepId = null, int fallback = 0)
    {
        var state = AppState.Current;
        var loc = LocalizationService.Instance;
        int shortcut = QuickRail.SelectedIndex;
        var snippets = shortcut switch
        {
            0 => _recent,
            1 => _favorites,
            _ => ((Category)CategoryRail.SelectedItem).Snippets
        };
        var hits = snippets.Select(s => new SearchHit(s, shortcut >= 0 ? state.CategoryOf(s.Id) : "", 0)).ToList();
        BrowseList.ItemsSource = hits;
        CountText.Text = hits.Count == 0 ? "" : string.Format(loc["Search.Count.Browse"], hits.Count);
        SetHints(hasRows: hits.Count > 0, canCreate: false);
        if (hits.Count == 0)
        {
            if (shortcut >= 0)
            {
                ShowEmpty(loc[shortcut == 0 ? "Search.Recents" : "Search.Favorites"],
                    loc[shortcut == 0 ? "Search.NoRecents" : "Search.NoFavorites"]);
                CreateButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                ShowEmpty(loc["Search.Empty.Title"], "");
                CreateButton.Content = loc["Search.Empty.Action"];
                CreateButton.Visibility = Visibility.Visible;
            }
            return;
        }
        EmptyState.Visibility = Visibility.Collapsed;
        int index = keepId == null ? -1 : hits.FindIndex(h => h.Snippet.Id == keepId);
        BrowseList.SelectedIndex = index >= 0 ? index : Math.Clamp(fallback, 0, hits.Count - 1);
        KeepSelectionVisible(BrowseList);
    }

    private void OnRailSizeChanged(object sender, SizeChangedEventArgs e) => UpdateBrowseMargins();

    // Keep both shortcuts and categories reachable even when a long preview is open.
    private void UpdateBrowseMargins()
    {
        double inset = Browsing ? RailHost.ActualWidth + 8 : 0;
        EmptyState.Margin = new Thickness(20 + inset, 16, 20, 16);
        PreviewPane.Margin = new Thickness(12 + inset, 0, 12, 10);
    }

    internal void ShotsGroup(int index, bool empty = false)
    {
        ShotsFill("");
        var snippets = AppState.Current.Categories.SelectMany(c => c.Snippets).ToList();
        SetShortcuts(empty ? [] : snippets.Take(4).Reverse().ToList(),
            empty ? [] : snippets.Where((_, i) => i % 2 == 0).ToList());
        SelectGroup(index);
    }
}
