using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    // Exclude the active row so typing never needs to rescan the library.
    private readonly Dictionary<string, (Category Category, Snippet Snippet)> _taken = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _conflicts = new(StringComparer.OrdinalIgnoreCase);
    private string _suggestion = "";
    private ContextMenu? _conflictMenu;

    private void OnAbbrChanged(object sender, TextChangedEventArgs e) => UpdateAbbrConflictHint(reindex: false);

    private string DraftAbbr => Abbr.Text == _baseline?.Abbr ? Abbr.Text : Abbr.Text.Trim();

    private void UpdateAbbrConflictHint(bool reindex = true)
    {
        if (_fillingEditor) return;
        var abbr = _editing == null ? "" : DraftAbbr;
        if (reindex)
        {
            _taken.Clear();
            _conflicts.Clear();
            foreach (var category in _cats)
                foreach (var row in category.Snippets)
                    if (row != _editing && row.Abbr.Length != 0 && !_taken.TryAdd(row.Abbr, (category, row)))
                        _conflicts.Add(row.Abbr);
        }

        string? other = _taken.TryGetValue(abbr, out var match) ? $"{match.Category.Name} / {match.Snippet.Name}" : null;
        int count = _conflicts.Count + (other != null && !_conflicts.Contains(abbr) ? 1 : 0);
        ConflictList.Visibility = count == 0 ? Visibility.Collapsed : Visibility.Visible;
        ConflictCount.Text = count.ToString();
        var label = $"{L("Manager.AbbrConflicts")} · {count}";
        ConflictList.ToolTip = label;
        AutomationProperties.SetName(ConflictList, label);

        var settings = AppState.Current.Settings;
        bool preview = _editing != null && other == null &&
            (Abbr.IsKeyboardFocusWithin || Abbr.Text != _baseline?.Abbr || (!settings.AbbrEnabled && abbr.Length > 0));
        TriggerPreview.Visibility = preview ? Visibility.Visible : Visibility.Collapsed;
        TriggerText.Text = settings.AbbrPrefix + (abbr.Length == 0 ? "qm" : abbr);
        TriggerText.ToolTip = TriggerText.Text;
        TriggerHint.Text = !settings.AbbrEnabled ? L("Manager.AbbrPaused")
            : abbr.Length == 0 ? L("Manager.AbbrEmpty") : L("Settings.AbbrExpandHint");

        ConflictPanel.Visibility = AbbrConflict.Visibility = other == null ? Visibility.Collapsed : Visibility.Visible;
        AbbrConflict.Text = other == null ? "" : string.Format(L("Manager.AbbrConflict"), other);
        if (other == null) { _suggestion = ""; return; }

        int suffix = 2;
        do { _suggestion = abbr + suffix++; } while (_taken.ContainsKey(_suggestion));
        SuggestionLabel.Text = string.Format(L("Manager.UseAbbr"), settings.AbbrPrefix + _suggestion);
        UseSuggestion.ToolTip = SuggestionLabel.Text;
        AutomationProperties.SetName(UseSuggestion, SuggestionLabel.Text);
    }

    private void OnClearAbbr(object sender, RoutedEventArgs e)
    {
        Abbr.Clear();
        Abbr.Focus();
    }

    private void OnUseSuggestion(object sender, RoutedEventArgs e)
    {
        if (_suggestion.Length == 0) return;
        Abbr.Text = _suggestion;
        Abbr.Focus();
        Abbr.SelectAll();
    }

    private void OnBrowseConflicts(object sender, RoutedEventArgs e)
    {
        _conflictMenu = BuildConflictMenu();
        _conflictMenu.PlacementTarget = (Button)sender;
        _conflictMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
        _conflictMenu.IsOpen = _conflictMenu.HasItems;
    }

    internal ContextMenu BuildConflictMenu()
    {
        var menu = new ContextMenu { Style = (Style)FindResource("DarkContextMenu"), FlowDirection = FlowDirection };
        var draft = DraftAbbr;
        bool draftConflict = _taken.ContainsKey(draft);
        var rows = from category in _cats
                   from snippet in category.Snippets
                   let key = snippet == _editing ? draft : snippet.Abbr
                   where _conflicts.Contains(key) || (draftConflict && key.Equals(draft, StringComparison.OrdinalIgnoreCase))
                   select (category, snippet, key);
        foreach (var group in rows.GroupBy(x => x.key, StringComparer.OrdinalIgnoreCase)
                     .OrderByDescending(g => g.Key.Equals(draft, StringComparison.OrdinalIgnoreCase)))
        {
            if (menu.HasItems) menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
            foreach (var (category, snippet, key) in group)
            {
                var name = snippet == _editing ? SnippetName.Text : snippet.Name;
                var path = $"{category.Name} / {name}";
                var trigger = AbbrPrefixText.Text + key;
                var display = new System.Globalization.StringInfo(trigger);
                var item = new MenuItem
                {
                    Header = path, ToolTip = $"{path} · {trigger}",
                    InputGestureText = display.LengthInTextElements > 22
                        ? display.SubstringByTextElements(0, 21) + "…" : trigger,
                    HeaderTemplate = (DataTemplate)FindResource("CategoryMenuHeader"),
                    Style = (Style)FindResource("DarkMenuItem")
                };
                if (snippet == _editing)
                    item.Icon = new TextBlock { Text = "\uE73E", FontFamily = new System.Windows.Media.FontFamily("Segoe MDL2 Assets"),
                        Foreground = (System.Windows.Media.Brush)FindResource("Brush.Accent") };
                AutomationProperties.SetName(item, $"{path} · {trigger}");
                item.Click += (_, _) => EditAbbreviation(category, snippet);
                menu.Items.Add(item);
            }
        }
        return menu;
    }

    private void EditAbbreviation(Category category, Snippet snippet)
    {
        if (snippet != _editing)
        {
            if (!TryLeaveEditor() || !_cats.Contains(category) || !category.Snippets.Contains(snippet)) return;
            // A category filter can hide the destination. Cancel its queued reset before selecting.
            if (HasFilter)
            {
                FilterBox.Clear();
                RevealThroughFilters(snippet);
                ApplyFilter();
            }
            Categories.SelectedItem = category;
            Categories.ScrollIntoView(category);
            Snippets.SelectedItem = snippet;
            Snippets.ScrollIntoView(snippet);
        }
        if (_editing != snippet) return;
        Abbr.BringIntoView();
        Abbr.Focus();
        Abbr.SelectAll();
    }
}
