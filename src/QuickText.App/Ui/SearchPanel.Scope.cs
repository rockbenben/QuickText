using System.Windows;
using System.Windows.Controls;
using QuickText.Core.Localization;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class SearchPanel
{
    // A picker choice is exact. An @prefix typed in the query keeps the existing
    // prefix/substring search and can describe several different categories.
    private sealed record ScopeChoice(string Label, string? Category = null, bool Typed = false);
    private string? _scope;
    private bool _syncingScope;
    private IReadOnlyList<Category>? _scopeCategories;
    private string? _typedScope, _allLabel, _shownScope;

    private (string? Category, string Keywords) CurrentQuery() =>
        _scope == null ? ParseQuery(Query.Text) : (_scope, Query.Text);

    private static string? Destination(string? category) => category == null ? null :
        AppState.Current.Categories.FirstOrDefault(c => string.Equals(c.Name, category, StringComparison.OrdinalIgnoreCase))?.Name;

    private void SyncScopePicker()
    {
        var cats = AppState.Current.Categories;
        var all = LocalizationService.Instance["Search.AllCategories"];
        if (!ReferenceEquals(cats, _scopeCategories) && _scope != null && !cats.Any(c => c.Name == _scope))
            _scope = null;
        string? typed = _scope == null ? ParseQuery(Query.Text).Category : null;
        bool rebuild = !ReferenceEquals(cats, _scopeCategories) || typed != _typedScope || all != _allLabel;
        if (!rebuild && _scope == _shownScope) return;
        _shownScope = _scope;
        _syncingScope = true;
        try
        {
            if (rebuild)
            {
                _scopeCategories = cats;
                _typedScope = typed;
                _allLabel = all;
                var choices = new List<ScopeChoice> { new(all) };
                if (typed != null) choices.Add(new("@" + typed, Typed: true));
                choices.AddRange(cats.Select(c => new ScopeChoice(c.Name, c.Name)));
                ScopePicker.ItemsSource = choices;
                ScopePicker.IsEnabled = cats.Count > 0;
            }
            var current = ScopePicker.Items.Cast<ScopeChoice>().First(c =>
                typed != null ? c.Typed : c.Category == _scope);
            ScopePicker.SelectedItem = current;
            ScopePicker.ToolTip = $"{current.Label}  ·  Alt+↓";
        }
        finally { _syncingScope = false; }
    }

    private void OnScopeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (_syncingScope || ScopePicker.SelectedItem is not ScopeChoice { Typed: false } choice) return;
        ChangeScope(choice.Category);
    }

    private void OnScopeClosed(object sender, EventArgs e)
    {
        if (IsActive) Query.Focus();
    }

    private void OnSearchAll(object sender, RoutedEventArgs e) => ChangeScope(null);

    private void ChangeScope(string? category)
    {
        var keywords = CurrentQuery().Keywords;
        _scope = category;
        if (Query.Text != keywords) Query.Text = keywords;
        Query.CaretIndex = Query.Text.Length;
        Refresh();
        if (!ScopePicker.IsDropDownOpen && IsActive) Query.Focus();
    }

    private void ShowNoMatches(string? category, string keywords)
    {
        var loc = LocalizationService.Instance;
        var text = keywords.Trim();
        string preview = FirstLineConverter.FirstLine(text);
        string? home = Destination(category);
        string title = text.Length == 0 ? loc["Search.Empty.Title"]
            : string.Format(loc["Search.NoMatch"], Core.SnippetNaming.Ellipsize(preview, 40));
        string hint = home != null
            ? string.Format(loc["Search.CreateIn"], Core.SnippetNaming.Ellipsize(home, 32))
            : category != null ? loc["Search.ChooseCategory"] : loc["Search.NoMatch.Sub"];
        ShowEmpty(title, hint);
        EmptyIcon.Visibility = Visibility.Visible;
        CreateButton.Content = text.Length == 0 ? loc["Search.Empty.Action"] :
            string.Format(loc["Search.CreateNew"], Core.SnippetNaming.Ellipsize(preview, 24));
        CreateButton.Visibility = Visibility.Visible;
        SearchAllButton.Visibility = category == null ? Visibility.Collapsed : Visibility.Visible;
    }

    internal void ShotsScope(string text)
    {
        ShotsFill(text);
        if (ScopePicker.Items.Count > 1) ScopePicker.SelectedIndex = 1;
    }
}
