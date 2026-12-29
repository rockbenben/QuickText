using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private sealed record MovedBatch(Category Target, List<SnippetPosition> Rows);
    private MovedBatch? _moveUndo;

    private void ShowMoveUndo(Category target, List<SnippetPosition> rows)
    {
        _moveUndo = new(target, rows);
        var groups = rows.GroupBy(r => r.Cat).ToList();
        MoveSummary.Text = MoveMessage.Text = string.Format(L("Manager.Moved"), rows.Count, target.Name);
        MoveOrigins.Text = rows.Count == 1 ? $"{rows[0].Cat.Name}  /  {SnippetLabel(rows[0].Snippet)}"
            : string.Join("  ·  ", groups.Select(g => $"{g.Key.Name} ({g.Count()})"));
        UndoMoveButton.ToolTip = $"{MoveSummary.Text}\n{MoveOrigins.Text}";
        AutomationProperties.SetHelpText(UndoMoveButton, (string)UndoMoveButton.ToolTip);
        DeletionBar.Visibility = Visibility.Collapsed;
        MoveUndoBar.Visibility = Visibility.Visible;
    }

    private void OnMoveDetails(object sender, RoutedEventArgs e)
    {
        if (_moveUndo is not { } batch) return;
        bool expand = MoveDetails.Visibility != Visibility.Visible;
        MoveDetailsButton.Content = expand ? "\uE70D" : "\uE76C";
        MoveDetails.Visibility = expand ? Visibility.Visible : Visibility.Collapsed;
        if (!expand) return;
        MoveDetails.Text = string.Join("\n\n", batch.Rows.GroupBy(r => r.Cat).Select(g =>
            $"{g.Key.Name} ({g.Count()})  →  {batch.Target.Name}\n" +
            string.Join("\n", g.Select(r => $"  {r.Index + 1}.  {SnippetLabel(r.Snippet)}"))));
        MoveDetails.ScrollToHome();
    }

    private void OnDismissMove(object sender, RoutedEventArgs e) => ClearMoveUndo();

    private void ClearMoveUndo()
    {
        if (_moveUndo == null) return;
        _moveUndo = null;
        MoveUndoBar.Visibility = MoveDetails.Visibility = Visibility.Collapsed;
        MoveDetails.Clear();
        MoveDetailsButton.Content = "\uE76C";
        UpdateDeletionBar();
    }

    private void OnUndoMove(object sender, RoutedEventArgs e) => UndoMove();

    private void UndoMove()
    {
        if (_moveUndo is not { } batch || !TryLeaveEditor() || !EnsureFreshForWrite()
            || !ReferenceEquals(_moveUndo, batch)) return;

        // A failed cleanup can leave a durable original and a dirty destination.
        // Retry that write first and never reinsert groups already restored.
        var target = batch.Target;
        if (_dirty.Contains(target) && !PersistCategory(target))
        {
            AlertSaveFailed();
            return;
        }
        var pending = target.Snippets.ToHashSet();
        var indices = batch.Rows.ToDictionary(r => r.Snippet, r => r.Index);
        bool complete = true;
        foreach (var group in batch.Rows.Where(r => pending.Contains(r.Snippet)).GroupBy(r => r.Cat))
        {
            var snippets = group.Select(r => r.Snippet).ToList();
            if (!MoveSnippets(target, group.Key, snippets, indices) || _dirty.Contains(target))
            {
                complete = false;
                break;
            }
        }
        if (!ReferenceEquals(_moveUndo, batch)) return;
        Categories.Items.Refresh();
        RefreshSnippets(_editing);
        if (Snippets.Items.Count == 0) FillEditor(null);
        RefreshShortcuts();
        if (!complete) return;

        ClearMoveUndo();
        var names = batch.Rows.Select(r => r.Cat.Name).Distinct();
        ShowMoveNotice(string.Format(L("Trash.Restored"), batch.Rows.Count) + "  ·  " +
            string.Join(" / ", names), completed: true);
        if (_shortcutTab == GlobalTab && ShortcutRows.Items.Cast<ShortcutRow>()
            .FirstOrDefault(r => r.Item == batch.Rows[0].Snippet) is { } restored)
        {
            ShortcutRows.SelectedItem = restored;
            ShortcutRows.ScrollIntoView(restored);
        }
    }

    internal void ShotsMoveUndo(bool expanded)
    {
        var rows = SampleDeletion();
        var target = new Category { Name = "客户沟通", Color = "#E9AA45", Snippets = rows.Select(r => r.Snippet).ToList() };
        _cats.Add(target);
        ShowLibraryTab(GlobalTab);
        ShortcutQuery.Text = "回复";
        ShowMoveUndo(target, rows);
        if (expanded) OnMoveDetails(this, new RoutedEventArgs());
    }
}
