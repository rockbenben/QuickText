using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private (string Id, string Name)? _copySource;
    private string _suggestedName = "";

    internal bool HandleCreationKey(Key key, ModifierKeys modifiers)
    {
        if (modifiers == ModifierKeys.Control && key == Key.N)
            OnAddSnippet(this, new RoutedEventArgs());
        else if (modifiers == ModifierKeys.Control && key == Key.D && DuplicateButton.IsEnabled)
            OnDuplicateSnippet(this, new RoutedEventArgs());
        else if (modifiers == ModifierKeys.None && key == Key.F2 && RenameSnippet.IsEnabled)
            FocusNameField();
        else return false;
        return true;
    }

    private void OnRenameSnippet(object sender, RoutedEventArgs e) => FocusNameField();

    private string NextName(string name, string? exceptId = null)
    {
        var stem = string.IsNullOrWhiteSpace(name) ? L("Manager.NewSnippetName") : name.Trim();
        // Only flatten a numbered copy when the corresponding base name exists.
        var names = _cats.SelectMany(c => c.Snippets).Where(s => s.Id != exceptId)
            .Select(s => s.Name.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int suffix = stem.LastIndexOf(" (", StringComparison.Ordinal);
        if (suffix > 0 && stem.EndsWith(')') && int.TryParse(stem[(suffix + 2)..^1], out int n)
            && n >= 2 && names.Contains(stem[..suffix])) stem = stem[..suffix];
        for (int i = 2; ; i++)
        {
            var candidate = $"{stem} ({i})";
            if (!names.Contains(candidate)) return candidate;
        }
    }

    private void UpdateNameHint()
    {
        NameHint.Visibility = Visibility.Collapsed;
        if (_editing == null) return;
        var name = SnippetName.Text.Trim();
        var match = name.Length == 0 ? null : _cats.FirstOrDefault(c => c.Snippets.Any(sn =>
            sn != _editing && string.Equals(sn.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)));
        if (match != null)
        {
            _suggestedName = NextName(name, _editing.Id);
            SuggestedName.Text = string.Format(L("Manager.UseName"), _suggestedName);
            NameHintIcon.Text = "\uE7BA";
            NameHintText.Text = string.Format(L("Manager.SameName"), match.Name);
        }
        else if (_uncommittedSnippets.Contains(_editing.Id))
        {
            bool copy = _copySource?.Id == _editing.Id;
            NameHintIcon.Text = copy ? "\uE8C8" : "\uE710";
            NameHintText.Text = copy ? string.Format(L("Manager.CopiedFrom"), _copySource?.Name)
                : string.Format(L("Manager.NewIn"), _editingCategory?.Name);
        }
        else return;
        UseName.Visibility = match == null ? Visibility.Collapsed : Visibility.Visible;
        NameHint.Visibility = Visibility.Visible;
    }

    private void OnUseName(object sender, RoutedEventArgs e)
    {
        SnippetName.Text = _suggestedName;
        FocusNameField();
    }
}
