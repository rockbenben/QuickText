using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private List<Snippet> OrderedSelection()
    {
        var selected = SelectedSnippets().ToHashSet();
        return Snippets.Items.Cast<Snippet>().Where(selected.Contains).ToList();
    }

    private void OnKeepPrimary(object sender, RoutedEventArgs e) => KeepOnlyPrimary();

    private void KeepOnlyPrimary()
    {
        if (SelectedSnippet is not { } keep) return;
        // Clearing the secondary rows must not prompt about the primary draft.
        _revertingSelection = true;
        try
        {
            Snippets.UnselectAll();
            Snippets.SelectedItem = keep;
            Snippets.ScrollIntoView(keep);
        }
        finally { _revertingSelection = false; }
    }

    private void UpdateBatchBar(int count, string move, string delete)
    {
        bool multiple = count > 1;
        BatchBar.Visibility = multiple ? Visibility.Visible : Visibility.Collapsed;
        MoveButton.Visibility = DeleteButton.Visibility = multiple ? Visibility.Collapsed : Visibility.Visible;
        if (!multiple)
        {
            if (SelectionReview.Visibility == Visibility.Visible) SetReview(false);
            return;
        }

        BatchCount.Text = string.Format(L("Trash.Selected"), $"{count}/{Snippets.Items.Count}");
        SetBatchLabel(BatchMove, move);
        SetBatchLabel(BatchDelete, delete);
        UpdateReviewLabel();
        if (SelectionReview.Visibility == Visibility.Visible) SelectionReview.ItemsSource = OrderedSelection();
    }

    private static void SetBatchLabel(Button button, string text)
    {
        button.ToolTip = text;
        AutomationProperties.SetName(button, text);
    }

    private void UpdateReviewLabel()
    {
        bool open = SelectionReview.Visibility == Visibility.Visible;
        ReviewArrow.Text = open ? "\uE70E" : "\uE70D";
        SetBatchLabel(ReviewButton, $"{BatchCount.Text} · {L(open ? "Ctx.Edit" : "Manager.Review")}");
    }

    private void OnReviewSelection(object sender, RoutedEventArgs e) =>
        SetReview(SelectionReview.Visibility != Visibility.Visible);

    private void SetReview(bool open)
    {
        SelectionReview.ItemsSource = open ? OrderedSelection() : null;
        SelectionReview.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        EditorScroll.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
        UpdateReviewLabel();
    }

    private void OnRemoveSelection(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Snippet snippet } && Snippets.SelectedItems.Count > 1)
            Snippets.SelectedItems.Remove(snippet);
    }

    private static string SnippetLabel(Snippet snippet)
    {
        var name = string.IsNullOrWhiteSpace(snippet.Name) ? L("Manager.NewSnippetName") : snippet.Name.ReplaceLineEndings(" ");
        return string.IsNullOrWhiteSpace(snippet.Abbr) ? name : $"{name}  ({snippet.Abbr})";
    }

    internal static string BatchDeleteMessage(string category, IReadOnlyList<Snippet> rows)
    {
        var names = rows.Take(6).Select(sn => "• " + SnippetLabel(sn));
        return string.Format(L("Manager.BatchConfirm"), rows.Count, category) + "\n\n"
            + string.Join("\n", names) + (rows.Count > 6 ? $"\n… +{rows.Count - 6}" : "");
    }
}
