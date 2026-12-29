using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private sealed record CategoryMatch(Category Category, bool IsCurrent)
    {
        public string Name => Category.Name;
    }

    private ContextMenu? _categoryMenu;

    // Filtering the actual Categories.ItemsSource would deselect the source category,
    // prompt about its draft and lose the selection intended for a move.
    private void OnCategoryQueryChanged(object sender, TextChangedEventArgs e)
    {
        var query = CategoryQuery.Text.Trim();
        bool searching = query.Length != 0;
        CategoryPlaceholder.Visibility = CategoryQuery.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        ClearCategoryQuery.Visibility = CategoryQuery.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        Categories.Visibility = searching ? Visibility.Collapsed : Visibility.Visible;
        CategoryMatches.Visibility = searching ? Visibility.Visible : Visibility.Collapsed;
        CategoryMatches.ItemsSource = searching
            ? _cats.Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(c => new CategoryMatch(c, c == SelectedCategory)).ToList()
            : null;
        CategoryMatchCount.Text = searching ? $"{CategoryMatches.Items.Count}/{_cats.Count}" : "";
        if (CategoryMatches.Items.Count > 0)
        {
            CategoryMatches.SelectedIndex = 0;
            CategoryMatches.ScrollIntoView(CategoryMatches.SelectedItem);
        }
        CategoryEmpty.Visibility = searching && CategoryMatches.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        CategoryEmpty.Text = string.Format(L("Search.NoMatch"), query);
        UpdateOrganization();
        if (!searching && SelectedCategory is { } current) Categories.ScrollIntoView(current);
    }

    private void OnClearCategoryQuery(object sender, RoutedEventArgs e)
    {
        CategoryQuery.Clear();
        CategoryQuery.Focus();
    }

    private void OnCategoryQueryKey(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None || (e.Key != Key.Escape && Keyboard.FocusedElement is Button)) return;
        e.Handled = HandleCategoryKey(e.Key);
    }

    internal bool HandleCategoryKey(Key key)
    {
        if (key == Key.Escape && CategoryQuery.Text.Length > 0)
        {
            CategoryQuery.Clear();
            CategoryQuery.Focus();
            return true;
        }
        if (CategoryMatches.Items.Count == 0) return false;
        if (key is Key.Up or Key.Down)
        {
            int next = CategoryMatches.SelectedIndex + (key == Key.Up ? -1 : 1);
            CategoryMatches.SelectedIndex = Math.Clamp(next, 0, CategoryMatches.Items.Count - 1);
            CategoryMatches.ScrollIntoView(CategoryMatches.SelectedItem);
            return true;
        }
        if (key != Key.Enter || CategoryMatches.SelectedItem is not CategoryMatch match) return false;
        OpenMatch(match);
        return true;
    }

    private void OnCategoryMatchClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source || FindAncestor<Button>(source) != null) return;
        if (FindAncestor<ListBoxItem>(source)?.DataContext is CategoryMatch match) OpenMatch(match);
    }

    private void OpenMatch(CategoryMatch match)
    {
        if (!_cats.Contains(match.Category)) return;
        Categories.SelectedItem = match.Category;
        if (SelectedCategory != match.Category) return; // cancelled or failed to save
        CategoryQuery.Clear();
        Categories.ScrollIntoView(match.Category);
        Categories.Focus();
    }

    private void OnMoveToMatch(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: CategoryMatch match } || !MoveButton.IsEnabled
            || !CategoryMatches.Items.Contains(match) || !_cats.Contains(match.Category)) return;
        MoveSelectedTo(match.Category);
    }

    private void OnCategoryActions(object sender, RoutedEventArgs e)
    {
        if (BuildCategoryMenu() is not { } menu) return;
        menu.PlacementTarget = CategoryActions;
        menu.Placement = PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    private void OnCategoryMenuOpening(object sender, ContextMenuEventArgs e)
    {
        // A cancelled selection change must never offer actions for the previous row.
        if (e.CursorLeft >= 0 && (e.OriginalSource is not DependencyObject source
            || FindAncestor<ListBoxItem>(source)?.DataContext is not Category row || row != SelectedCategory))
        {
            e.Handled = true;
            return;
        }
        if (BuildCategoryMenu(Categories.ContextMenu) == null) e.Handled = true;
    }

    internal ContextMenu? BuildCategoryMenu(ContextMenu? existing = null)
    {
        if (SelectedCategory is not { } category) return null;
        var menu = existing ?? new ContextMenu { Style = (Style)FindResource("DarkContextMenu") };
        menu.FlowDirection = FlowDirection;
        menu.Items.Clear();
        _categoryMenu = menu;
        var style = (Style)FindResource("DarkMenuItem");
        MenuItem ActionItem(string label, string glyph, RoutedEventHandler handler)
        {
            var action = new MenuItem
            {
                Header = L(label), Style = style,
                Icon = new TextBlock { Text = glyph, FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    Foreground = (Brush)FindResource("Brush.TextMuted"), FontSize = 14 }
            };
            action.Click += (s, e) => { if (category == SelectedCategory) handler(s, e); };
            menu.Items.Add(action);
            return action;
        }

        menu.Items.Add(new MenuItem { Header = category.Name, HeaderTemplate = (DataTemplate)FindResource("CategoryMenuHeader"),
            Style = style, IsEnabled = false, ToolTip = category.Name });
        ActionItem("Manager.RenameCategory", "\uE70F", OnRenameCategory);
        var colors = new MenuItem { Header = L("Manager.Color"), Style = style,
            Icon = new TextBlock { Text = "\uE790", FontFamily = new FontFamily("Segoe MDL2 Assets") } };
        menu.Items.Add(colors);
        foreach (var (key, hex) in CategoryColors)
        {
            bool current = string.Equals(category.Color ?? "", hex, StringComparison.OrdinalIgnoreCase);
            var item = new MenuItem
            {
                Style = style, Tag = hex, Header = L("Manager.Color." + key) + (current ? "  ✓" : ""),
                Icon = new System.Windows.Shapes.Ellipse
                {
                    Width = 11, Height = 11, Stroke = (Brush)FindResource("Brush.InputBorder"),
                    Fill = hex == "" ? Brushes.Transparent : (Brush)new BrushConverter().ConvertFromString(hex)!
                }
            };
            item.Click += (s, e) => { if (category == SelectedCategory) OnCategoryColor(s, e); };
            colors.Items.Add(item);
        }
        ActionItem("Manager.CategoryUp", "\uE74A", (_, e) => OnOrderCategory(CategoryUp, e)).IsEnabled = CategoryUp.IsEnabled;
        ActionItem("Manager.CategoryDown", "\uE74B", (_, e) => OnOrderCategory(CategoryDown, e)).IsEnabled = CategoryDown.IsEnabled;
        menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        ActionItem("Manager.Delete", "\uE74D", OnDeleteCategory);
        return menu;
    }

    private static readonly (string Key, string Hex)[] CategoryColors =
    [
        ("None", ""), ("Teal", "#3DC2A0"), ("Blue", "#5B9BD5"), ("Purple", "#A98CE8"),
        ("Orange", "#FF8A5B"), ("Yellow", "#E8C264"), ("Pink", "#E87AA8")
    ];
}
