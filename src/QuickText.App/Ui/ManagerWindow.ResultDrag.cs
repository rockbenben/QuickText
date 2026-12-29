using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private sealed record ResultDestination(Category Category, int Count)
    {
        public string Change => Count == 0 ? "—" : $"{Category.Snippets.Count}  →  {Category.Snippets.Count + Count}";
        public string Name => $"{Category.Name}  {Change}";
    }

    private List<ShortcutRow>? _dragResults;
    private Category? _resultDrop;

    private void OnResultPressed(object sender, MouseButtonEventArgs e) => _dragStart = e.GetPosition(null);

    private void OnResultMove(object sender, MouseEventArgs e)
    {
        var button = (Button)sender;
        if (!button.IsMouseCaptured || e.LeftButton != MouseButtonState.Pressed || _shortcutTab != GlobalTab) return;
        var point = e.GetPosition(null);
        if (Math.Abs(point.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(point.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance) return;

        // Cancel the button click before entering the native drag loop, even if the drop is cancelled.
        button.ReleaseMouseCapture();
        e.Handled = true;
        if (!BeginResultDrag(button.DataContext)) return;
        Category? target = null;
        try
        {
            if (DragDrop.DoDragDrop(ShortcutRows, new DataObject("QuickText.ResultSelection", "move"),
                    DragDropEffects.Move) == DragDropEffects.Move)
                target = _resultDrop;
        }
        finally
        {
            // Leave the drag loop before showing any pending-edit or save dialogs.
            EndResultDrag(target);
        }
    }

    internal bool BeginResultDrag(object? source)
    {
        if (source is not ShortcutRow row || _shortcutTab != GlobalTab || !ShortcutRows.Items.Contains(row)
            || IsStale || AppState.Current.IsLibraryBusy || _cats.Count < 2) return false;
        ClearMoveNotice();
        _dragResults = row.Picked ? GlobalSelection() : [row];
        var counts = _dragResults.GroupBy(r => r.Category).ToDictionary(g => g.Key, g => g.Count());
        ResultTargets.ItemsSource = _cats.Select(c => new ResultDestination(c,
            _dragResults.Count - counts.GetValueOrDefault(c))).ToList();
        ResultDropSource.Text = _dragResults.Count == 1 ? $"{row.Category.Name}  ·  {row.Title}"
            : $"{string.Format(L("Trash.Selected"), _dragResults.Count)}  ·  {string.Join(" · ", counts.Keys.Select(c => c.Name))}";
        ResultDropMessage.Text = L("Manager.DragResult");
        ResultDropPanel.Visibility = Visibility.Visible;
        ResultTargets.ScrollIntoView(ResultTargets.Items[0]);
        _resultDrop = null;
        _nextScroll = 0;
        return true;
    }

    private void OnResultDragLeave(object sender, DragEventArgs e)
    {
        if (_dragResults != null) PreviewResultDrop(null);
    }

    private void OnResultDragOver(object sender, DragEventArgs e)
    {
        if (_dragResults == null) return;
        var row = FindAncestor<ListBoxItem>(e.OriginalSource as DependencyObject);
        var y = e.GetPosition(ResultTargets).Y;
        if (row != null && Environment.TickCount64 >= _nextScroll &&
            (y < 16 || y > ResultTargets.ActualHeight - 16) &&
            FindAncestor<ScrollViewer>(row) is { ScrollableHeight: > 0 } scroll)
        {
            if (y < 16) scroll.LineUp(); else scroll.LineDown();
            _nextScroll = Environment.TickCount64 + 220;
        }
        e.Effects = PreviewResultDrop(row?.DataContext) != null ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnResultDrop(object sender, DragEventArgs e)
    {
        if (_dragResults == null) return;
        var row = FindAncestor<ListBoxItem>(e.OriginalSource as DependencyObject);
        _resultDrop = PreviewResultDrop(row?.DataContext);
        e.Effects = _resultDrop != null ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    internal Category? PreviewResultDrop(object? item)
    {
        var target = !IsStale && _dragResults != null && item is ResultDestination { Count: > 0 } destination
            ? destination : null;
        if (!ReferenceEquals(ResultTargets.SelectedItem, target))
        {
            ResultTargets.SelectedItem = target;
            ResultDropMessage.Text = target == null ? L("Manager.DragResult")
                : string.Format(L("Manager.DropIn"), target.Count, target.Category.Name);
        }
        return target?.Category;
    }

    internal bool EndResultDrag(Category? target)
    {
        var rows = _dragResults;
        _dragResults = null;
        _resultDrop = null;
        ResultDropPanel.Visibility = Visibility.Collapsed;
        ResultTargets.ItemsSource = null;
        return rows != null && target != null && !IsStale && _shortcutTab == GlobalTab
            && rows.Any(r => r.Category != target) && MoveTo(target, rows);
    }

    internal void ShotsResultDrop(bool multiple)
    {
        _cats.Add(new Category { Name = "客户沟通", Color = "#E9AA45" });
        _cats.Add(new Category { Name = "项目资料", Color = "#6D99E8" });
        if (multiple) ShotsResultKeys(false);
        else ShotsGrouped(SnippetSort.UseCount);
        if (!BeginResultDrag(ShortcutRows.SelectedItem)) return;
        PreviewResultDrop(ResultTargets.Items[_cats.Count - 2]);
    }
}
