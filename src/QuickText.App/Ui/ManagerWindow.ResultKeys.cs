using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private sealed record ResultKey(string Key, string Action);
    private sealed record ResultKeyGroup(string Title, ResultKey[] Keys);
    private bool _returnToList;
    private (int Anchor, int End, HashSet<Snippet> Initial)? _keyRange;

    private void ExtendResultSelection(int delta)
    {
        var list = ShortcutRows;
        int current = list.SelectedIndex;
        int next = current + delta;
        if (current < 0 || next < 0 || next >= list.Items.Count) return;

        // Moving back over an existing check must not erase a pick made before Shift.
        var range = _keyRange is { } prior && prior.End == current
            ? prior : (Anchor: current, End: current, Initial: new HashSet<Snippet>(_globalPicks));
        _globalPicks.Clear();
        _globalPicks.UnionWith(range.Initial);
        for (int i = Math.Min(range.Anchor, next); i <= Math.Max(range.Anchor, next); i++)
            _globalPicks.Add(((ShortcutRow)list.Items[i]).Item);
        list.Items.Refresh();
        list.SelectedIndex = next;
        UpdateGlobalSelection();
        _keyRange = (range.Anchor, next, range.Initial);
    }

    private void UpdateResultHints()
    {
        bool picked = _globalPicks.Count > 0;
        ResultHintKey.Text = picked ? "Ctrl+M" : Grouped ? "Ctrl+↑↓" : "↑↓";
        ResultHintAction.Text = L(picked ? "Manager.MoveTo" : Grouped ? "Search.Hint.SwitchCat" : "Search.Hint.Nav");
        PickHintKey.Text = picked ? "Esc" : "Ctrl+Enter";
        PickHintAction.Text = L(picked ? "Manager.Unselect" : "Manager.PickResult");
        GlobalAll.ToolTip = $"{GlobalAllLabel.Text}  ·  Ctrl+Shift+A";
        GlobalStar.ToolTip = $"{GlobalStarLabel.Text}  ·  Ctrl+Shift+D";
        GlobalMove.ToolTip = $"{L("Manager.MoveTo")}  ·  Ctrl+M";
        GlobalClear.ToolTip = $"{L("Manager.Unselect")}  ·  Esc";
    }

    private void OnResultKeys(object sender, RoutedEventArgs e) => ToggleResultKeys(false);

    private void ToggleResultKeys(bool fromList)
    {
        if (ResultKeysPane.Visibility == Visibility.Visible)
        {
            CloseResultKeys();
            if (_returnToList && ShortcutRows.SelectedItem != null) FocusResult();
            else ShortcutQuery.Focus();
            return;
        }
        _returnToList = fromList;
        ResultKeyGroups.ItemsSource = new ResultKeyGroup[]
        {
            new(L("Search.Find"), [
                new("↑ / ↓", L("Search.Hint.Nav")),
                new("Ctrl+Enter", L("Manager.PickResult")),
                new("Enter", L("Manager.LocateResult")),
                new("Ctrl+Space", L("Trash.Preview")),
                new("F2", L("Ctx.Edit")),
                new("Ctrl+F", L("Manager.FindShortcut"))]),
            new(L("Manager.GroupByCategory"), [
                new("Ctrl+Shift+G", L("Manager.GroupByCategory")),
                new("Ctrl+↑ / ↓", L("Search.Hint.SwitchCat")),
                new("Ctrl+G", L("Manager.FindCategory"))]),
            new(L("Manager.BatchActions"), [
                new("Ctrl+Shift+A", GlobalAllLabel.Text),
                new("Ctrl+Shift+D", L("Search.ToggleFavorite")),
                new("Ctrl+M", L("Manager.MoveTo")),
                new("Esc", L("Manager.Unselect"))]),
            new(L("Manager.ResultList"), [
                new("F6", L("Search.Find") + " ⇄ " + L("Manager.ResultList")),
                new("Space", L("Manager.PickResult")),
                new("Shift+↑ / ↓", L("Manager.PickRange")),
                new("Ctrl+A", GlobalAllLabel.Text),
                new("Del", L("Manager.Delete")),
                new("Ctrl+Z", L(_moveUndo != null ? "Manager.UndoMove" : "Manager.UndoDelete"))])
        };
        ResultBrowser.Visibility = Visibility.Collapsed;
        ResultKeysPane.Visibility = Visibility.Visible;
        ResultKeysScroll.ScrollToTop();
        ResultKeysScroll.Focus();
    }

    private void CloseResultKeys()
    {
        if (ResultKeysPane.Visibility != Visibility.Visible) return;
        ResultKeysPane.Visibility = Visibility.Collapsed;
        ResultBrowser.Visibility = Visibility.Visible;
    }

    private void FocusResult()
    {
        if (ShortcutRows.SelectedItem is not ShortcutRow row) return;
        ShortcutRows.ScrollIntoView(row);
        // Grouped lists create their containers after scrolling. Keep keyboard focus
        // on the selected row when the batch bar changes the viewport.
        ShortcutRows.Focus();
        Dispatcher.InvokeAsync(() =>
        {
            if (!ShortcutRows.IsKeyboardFocusWithin || !ReferenceEquals(ShortcutRows.SelectedItem, row)) return;
            ShortcutRows.ScrollIntoView(row);
            if (ShortcutRows.ItemContainerGenerator.ContainerFromItem(row) is ListBoxItem item)
                item.Focus();
        }, DispatcherPriority.Background);
    }

    private bool RouteResultKey(KeyEventArgs e)
    {
        if (_shortcutTab != GlobalTab || !ShortcutPane.IsVisible) return false;
        var mods = Keyboard.Modifiers;
        if (ResultKeysPane.IsVisible)
        {
            if (mods == ModifierKeys.None && e.Key is Key.F1 or Key.Escape)
            {
                if (!e.IsRepeat) ToggleResultKeys(false);
                return true;
            }
            if (mods == ModifierKeys.Control && (e.Key == Key.F || e.Key == Key.G && Grouped)) CloseResultKeys();
            if (ResultKeysPane.IsKeyboardFocusWithin && (e.Key == Key.F2 || mods == ModifierKeys.Control && e.Key is Key.Space or Key.D))
                return true;
            return false;
        }
        // Leave native button and checkbox keys, IME input and the editor alone.
        if (!ResultBrowser.IsVisible) return false;
        if (e.OriginalSource is not DependencyObject source || !ResultBrowser.IsAncestorOf(source)) return false;
        bool inList = source == ShortcutRows || source is ListBoxItem && ShortcutRows.IsAncestorOf(source);
        if (source != ShortcutQuery && !inList && e.Key is not (Key.F1 or Key.F6)) return false;
        return HandleResultKey(e.Key, mods, inList, e.IsRepeat);
    }

    internal bool HandleResultKey(Key key, ModifierKeys mods, bool inList, bool repeat = false)
    {
        if (_shortcutTab != GlobalTab || !ResultBrowser.IsVisible) return false;
        const ModifierKeys ctrl = ModifierKeys.Control, batch = ctrl | ModifierKeys.Shift;
        var row = ShortcutRows.SelectedItem as ShortcutRow;
        if (inList && mods == ModifierKeys.Shift && key is Key.Up or Key.Down)
        {
            ExtendResultSelection(key == Key.Up ? -1 : 1);
            FocusResult();
            return true;
        }
        if (key is not (Key.LeftShift or Key.RightShift)) _keyRange = null;
        if (mods == ModifierKeys.None && key == Key.F1)
        {
            if (!repeat) ToggleResultKeys(inList);
            return true;
        }
        if (mods == ModifierKeys.None && key == Key.F6)
        {
            if (!repeat)
            {
                if (inList) ShortcutQuery.Focus();
                else FocusResult();
            }
            return true;
        }
        if (mods == batch && key == Key.G)
        {
            if (!repeat) ToggleGrouping();
        }
        else if (mods == ctrl && key is Key.Up or Key.Down && Grouped && _resultGroups.Count > 0)
        {
            int current = row?.Group == null ? -1 : _resultGroups.IndexOf(row.Group);
            int next = current < 0 ? (key == Key.Down ? 0 : _resultGroups.Count - 1)
                : current + (key == Key.Up ? -1 : 1);
            if (next >= 0 && next < _resultGroups.Count) JumpToGroup(_resultGroups[next]);
        }
        else if (row != null && (key == Key.Enter && mods == ctrl ||
                 inList && key == Key.Space && mods == ModifierKeys.None))
        {
            if (!repeat)
            {
                row.Picked = !row.Picked;
                ShortcutRows.Items.Refresh();
            }
        }
        else if (key == Key.A && (mods == batch || inList && mods == ctrl))
        {
            if (!repeat && GlobalAll.IsEnabled) OnGlobalPick(GlobalAll, new RoutedEventArgs());
        }
        else if (_globalPicks.Count == 0) return false;
        else if (mods == ModifierKeys.None && key == Key.Escape && _resultView == ResultView.Closed)
        {
            if (!repeat) OnGlobalPick(GlobalClear, new RoutedEventArgs());
        }
        else if (mods == batch && key == Key.D)
        {
            if (!repeat) OnGlobalStar(GlobalStar, new RoutedEventArgs());
        }
        else if (mods == ctrl && key == Key.M)
        {
            if (!repeat) OnMoveResult(GlobalMove, new RoutedEventArgs());
            return true;
        }
        else if (inList && mods == ModifierKeys.None && key == Key.Delete)
        {
            if (!repeat) OnDeleteResults(GlobalDelete, new RoutedEventArgs());
            return true;
        }
        else return false;

        if (inList) FocusResult();
        else if (ShortcutRows.SelectedItem is { } selected) ShortcutRows.ScrollIntoView(selected);
        return true;
    }

    internal void ShotsResultKeys(bool sheet)
    {
        ShotsGrouped(SnippetSort.UseCount);
        if (sheet) ToggleResultKeys(false);
        else
        {
            HandleResultKey(Key.Enter, ModifierKeys.Control, false);
            HandleResultKey(Key.Down, ModifierKeys.Control, false);
            HandleResultKey(Key.Enter, ModifierKeys.Control, false);
        }
    }
}
