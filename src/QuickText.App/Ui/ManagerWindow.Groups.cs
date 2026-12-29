using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow
{
    private readonly HashSet<Category> _folded = [];
    private readonly List<ResultGroup> _resultGroups = [];

    private void UpdateGroupTools()
    {
        bool available = Grouped && _resultGroups.Count > 0;
        GroupTools.Visibility = available ? Visibility.Visible : Visibility.Collapsed;
        if (!available) CloseGroupFinder();
        bool expand = available && _resultGroups.All(g => g.Folded);
        FoldAllLabel.Text = L(expand ? "Manager.UnfoldAll" : "Manager.FoldAll");
        FoldAllIcon.Text = expand ? "\uE70D" : "\uE70E";
        if (GroupPicker.Visibility == Visibility.Visible) FilterGroups();
    }

    private void OnFoldGroup(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: CollectionViewGroup { Name: ResultGroup group } } button) return;
        var scroll = TreeSearch.FindAncestor<ScrollViewer>(button);
        double offset = scroll?.VerticalOffset ?? 0;
        if (!_folded.Add(group.Category)) _folded.Remove(group.Category);
        FilterShortcuts(keepOffset: true);
        scroll?.ScrollToVerticalOffset(offset);
    }

    private void OnFoldAll(object sender, RoutedEventArgs e)
    {
        CloseGroupFinder();
        bool expand = _resultGroups.All(g => g.Folded);
        foreach (var group in _resultGroups)
        {
            if (expand) _folded.Remove(group.Category);
            else _folded.Add(group.Category);
        }
        FilterShortcuts();
    }

    private void OnFindGroup(object sender, RoutedEventArgs e)
    {
        if (GroupPicker.Visibility == Visibility.Visible)
        {
            CloseGroupFinder();
            ShortcutQuery.Focus();
            return;
        }
        ResultBrowser.Visibility = Visibility.Collapsed;
        GroupPicker.Visibility = Visibility.Visible;
        FilterGroups();
        GroupQuery.Focus();
    }

    private void CloseGroupFinder()
    {
        if (GroupPicker.Visibility != Visibility.Visible) return;
        GroupPicker.Visibility = Visibility.Collapsed;
        GroupQuery.Clear();
        GroupList.ItemsSource = null;
        ResultBrowser.Visibility = Visibility.Visible;
    }

    private void OnGroupQuery(object sender, TextChangedEventArgs e) => FilterGroups();

    private void FilterGroups()
    {
        if (GroupPicker.Visibility != Visibility.Visible) return;
        var query = GroupQuery.Text.Trim();
        GroupHint.Visibility = GroupQuery.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        var current = (GroupList.SelectedItem as ResultGroup)?.Category;
        var groups = _resultGroups.Where(g => g.Category.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        GroupTotal.Text = $"{L("Manager.Categories")}  {groups.Count}/{_resultGroups.Count}";
        GroupList.ItemsSource = groups;
        GroupMiss.Text = groups.Count == 0 ? string.Format(L("Search.NoMatch"), query) : "";
        if (groups.Count == 0) return;
        GroupList.SelectedItem = groups.FirstOrDefault(g => g.Category == current) ?? groups[0];
        GroupList.ScrollIntoView(GroupList.SelectedItem);
    }

    private void OnJumpGroup(object sender, RoutedEventArgs e) => JumpToGroup((ResultGroup)((Button)sender).DataContext);

    private void JumpToGroup(ResultGroup group)
    {
        CloseGroupFinder();
        _folded.Remove(group.Category);
        FilterShortcuts(jump: group.Category);
        ShortcutQuery.Focus();
    }

    private bool HandleGroupKey(Key key, ModifierKeys modifiers)
    {
        if (key == Key.G && modifiers == ModifierKeys.Control && _resultGroups.Count > 0)
        {
            OnFindGroup(this, new RoutedEventArgs());
            return true;
        }
        if (GroupPicker.Visibility != Visibility.Visible) return false;
        if (GroupPicker.IsKeyboardFocusWithin &&
            (key == Key.F2 || modifiers == ModifierKeys.Control && key is Key.Space or Key.D)) return true;
        if (modifiers != ModifierKeys.None) return false;
        if (key == Key.Escape)
        {
            CloseGroupFinder();
            ShortcutQuery.Focus();
            return true;
        }
        if (!GroupPicker.IsKeyboardFocusWithin || Keyboard.FocusedElement is Button) return false;
        if (key == Key.Enter && GroupList.SelectedItem is ResultGroup group) JumpToGroup(group);
        else if (key is Key.Up or Key.Down && GroupList.Items.Count > 0)
        {
            GroupList.SelectedIndex = Math.Clamp(GroupList.SelectedIndex + (key == Key.Up ? -1 : 1), 0, GroupList.Items.Count - 1);
            GroupList.ScrollIntoView(GroupList.SelectedItem);
        }
        else return false;
        return true;
    }

    internal void ShotsGroups(bool find)
    {
        foreach (var name in new[] { "客户跟进", "工作周报", "产品反馈", "技术支持", "会议记录" })
            _cats.Add(new Category { Name = name, Snippets = [new Snippet { Name = name + " · 回复" }] });
        ShotsGrouped(SnippetSort.UseCount);
        foreach (var group in _resultGroups.Where((_, i) => i != 1)) _folded.Add(group.Category);
        FilterShortcuts();
        if (find) OnFindGroup(this, new RoutedEventArgs());
    }
}
