using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private readonly DispatcherTimer _moveTimer = new() { Interval = TimeSpan.FromSeconds(2.5) };
    private bool _deferSelection;
    private Category? _dragSource;
    private int[] _dragIndices = [];
    private long _nextScroll;

    private void ReleaseSnippetMouse()
    {
        if (_deferSelection) Snippets.ReleaseMouseCapture();
        _deferSelection = false;
    }

    private void OnListReleased(object sender, MouseButtonEventArgs e)
    {
        if (_deferSelection && _dragItem is Snippet sn)
        {
            ReleaseSnippetMouse();
            if (SelectedSnippet == sn) KeepOnlyPrimary();
            else Snippets.SelectedItem = sn;
            if (SelectedSnippet != null && Snippets.ItemContainerGenerator.ContainerFromItem(SelectedSnippet) is ListBoxItem row)
                row.Focus();
            e.Handled = true;
        }
        _dragItem = null;
    }

    internal bool BeginSnippetDrag()
    {
        if (!MoveButton.IsEnabled || SelectedCategory is not { } source || IsStale) return false;
        ClearMoveNotice();
        _dragSource = source;
        // Resolve once per gesture. Pointer movement must not scan long bodies or the whole list.
        var selected = Snippets.SelectedItems.Cast<Snippet>().ToHashSet();
        _dragIndices = source.Snippets.Select((s, i) => selected.Contains(s) ? i : -1).Where(i => i >= 0).ToArray();
        _nextScroll = 0;
        return true;
    }

    internal void EndSnippetDrag()
    {
        _dragSource = null;
        _dragIndices = [];
        HideDropMarks();
        if (!_moveTimer.IsEnabled) ClearMoveNotice();
    }

    private void HideDropMarks()
    {
        InsertionMark.Visibility = CategoryTarget.Visibility = Visibility.Collapsed;
    }

    private void ClearMoveNotice()
    {
        _moveTimer.Stop();
        MoveNotice.Visibility = Visibility.Collapsed;
        EditorIdentity.Visibility = Visibility.Visible;
    }

    private void ShowMoveNotice(string text, bool completed = false)
    {
        _moveTimer.Stop();
        MoveMessage.Text = text;
        MoveSymbol.Text = completed ? "\uE73E" : "\uE8DE";
        EditorIdentity.Visibility = Visibility.Collapsed;
        MoveNotice.Visibility = Visibility.Visible;
        if (completed) _moveTimer.Start();
    }

    private void OnSnippetDragLeave(object sender, DragEventArgs e)
    {
        if (_dragSource == null) return;
        HideDropMarks();
        ClearMoveNotice();
    }

    private void OnSnippetDragOver(object sender, DragEventArgs e)
    {
        if (_dragSource == null) return;
        var list = (ListBox)sender;
        var point = e.GetPosition(list);
        var row = FindAncestor<ListBoxItem>(e.OriginalSource as DependencyObject);
        if (row != null && (list != Snippets || CanReorder) && Environment.TickCount64 >= _nextScroll
            && FindAncestor<ScrollViewer>(row) is { ScrollableHeight: > 0 } scroll)
        {
            if (point.Y < 12 || point.Y > list.ActualHeight - 12)
            {
                if (point.Y < 12) scroll.LineUp(); else scroll.LineDown();
                _nextScroll = Environment.TickCount64 + 220;
            }
        }
        e.Effects = PreviewSnippetDrop(list, row, point.Y) != null ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnSnippetDrop(object sender, DragEventArgs e)
    {
        if (_dragSource == null) return;
        e.Handled = true;
        var list = (ListBox)sender;
        var row = FindAncestor<ListBoxItem>(e.OriginalSource as DependencyObject);
        var target = PreviewSnippetDrop(list, row, e.GetPosition(list).Y);
        e.Effects = target != null && CommitSnippetDrop(target.Value) ? DragDropEffects.Move : DragDropEffects.None;
    }

    internal readonly record struct SnippetDrop(Category Category, int Index);

    // A null target is not a drop. In particular a scrollbar or an empty gap between
    // virtualized rows must never be interpreted as "append to the entire library".
    internal SnippetDrop? PreviewSnippetDrop(ListBox list, ListBoxItem? row, double y)
    {
        HideDropMarks();
        ClearMoveNotice();
        if (_dragSource == null || _dragSource != SelectedCategory || _dragIndices.Length == 0 || IsStale) return null;
        if (list != Snippets)
        {
            var category = row?.DataContext switch
            {
                Category c => c,
                CategoryMatch hit => hit.Category,
                _ => null
            };
            if (category == null || category == _dragSource) return null;
            var origin = row!.TranslatePoint(new Point(), CategoryOverlay);
            Canvas.SetLeft(CategoryTarget, origin.X);
            Canvas.SetTop(CategoryTarget, origin.Y);
            CategoryTarget.Width = row.ActualWidth;
            CategoryTarget.Height = row.ActualHeight;
            CategoryTarget.Visibility = Visibility.Visible;
            ShowMoveNotice(string.Format(L("Manager.DropIn"), _dragIndices.Length, category.Name));
            return new(category, -1);
        }

        if (!CanReorder)
        {
            ShowMoveNotice(L(ManualOrder ? "Manager.ClearToSort" : "Manager.ManualHint"));
            return null;
        }
        int last = list.Items.Count - 1;
        if (last < 0) return null;
        bool blank = row == null;
        row ??= list.ItemContainerGenerator.ContainerFromIndex(last) as ListBoxItem;
        if (row == null) return null;
        int index = list.ItemContainerGenerator.IndexFromContainer(row);
        double top = row.TranslatePoint(new Point(), list).Y;
        if (index < 0 || (blank && y < top + row.ActualHeight)) return null;
        bool below = y >= top + row.ActualHeight / 2;
        int gap = index + (below ? 1 : 0);
        // Gap is measured before removal. Only selected rows above it shift that gap.
        int before = Array.BinarySearch(_dragIndices, gap);
        int insert = gap - (before < 0 ? ~before : before);
        if (insert == _dragIndices[0] && _dragIndices[^1] - insert + 1 == _dragIndices.Length) return null;
        double edge = below ? top + row.ActualHeight : top;
        if (edge < -1 || edge > list.ActualHeight + 1) return null;
        Canvas.SetTop(InsertionMark, Math.Clamp(edge - 4, 0, Math.Max(0, list.ActualHeight - 8)));
        Canvas.SetLeft(InsertionMark, 2);
        InsertionMark.Width = Math.Max(0, row.ActualWidth - 4);
        InsertionMark.Visibility = Visibility.Visible;
        ShowMoveNotice(string.Format(L("Manager.InsertAt"), _dragIndices.Length, insert + 1));
        return new(_dragSource, insert);
    }

    internal bool CommitSnippetDrop(SnippetDrop target)
    {
        HideDropMarks();
        ClearMoveNotice();
        if (_dragSource == null || SelectedCategory != _dragSource || _dragIndices.Length == 0
            || !MoveButton.IsEnabled || !EnsureFreshForWrite()) return false;
        var selected = SelectedSnippets().ToHashSet();
        if (selected.Count != _dragIndices.Length || _dragIndices.Any(i => i >= _dragSource.Snippets.Count
            || !selected.Contains(_dragSource.Snippets[i]))) return false;
        if (target.Category != _dragSource)
        {
            if (!_cats.Contains(target.Category)) return false;
            return MoveSelectedTo(target.Category);
        }
        if (target.Index < 0 || !CanReorder || target.Index > _dragSource.Snippets.Count - selected.Count) return false;
        ReorderSelection(_dragSource, target.Index);
        return true;
    }

    private void ReorderSelection(Category category, int index)
    {
        var selection = SelectedSnippets().ToHashSet();
        var rows = category.Snippets.Where(selection.Contains).ToList();
        category.Snippets.RemoveAll(selection.Contains);
        category.Snippets.InsertRange(index, rows);
        _dirty.Add(category);
        // The primary snippet hasn't changed. Preserve its draft and the other selected rows.
        ApplyFilter();
        ShowMoveNotice(string.Format(L("Manager.Reordered"), rows.Count, index + 1), completed: true);
    }

    internal void ShotsDrag(bool move)
    {
        if (move) ShotsSelectionMenu(multiple: true);
        UpdateLayout();
        var list = move ? Categories : Snippets;
        if (list.ItemContainerGenerator.ContainerFromIndex(1) is not ListBoxItem row || !BeginSnippetDrag()) return;
        PreviewSnippetDrop(list, row, row.TranslatePoint(new Point(0, row.ActualHeight * .75), list).Y);
    }
}
