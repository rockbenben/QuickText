using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using QuickText.Core.Localization;
using QuickText.Core.Snippets;

namespace QuickText.App.Ui;

public partial class EditorTools : UserControl
{
    private IBodyEditorSurface _surface = null!;
    private IReadOnlyList<TokenSpan> _tokens = Array.Empty<TokenSpan>();
    private readonly List<int> _matches = new();
    private int _anchor;
    private int _index;

    public EditorTools()
    {
        InitializeComponent();
        SizeChanged += (_, _) => FindCaption.Visibility = InsertCaption.Visibility =
            ActualWidth >= 450 ? Visibility.Visible : Visibility.Collapsed;
    }

    internal void Attach(IBodyEditorSurface surface)
    {
        _surface = surface;
        Refresh(_tokens);
    }

    internal void Refresh(IReadOnlyList<TokenSpan> tokens)
    {
        _tokens = tokens;
        Insert.Visibility = _surface.UseVariables ? Visibility.Visible : Visibility.Collapsed;
        NextToken.Visibility = tokens.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        // Never reselect a match as the user types into the document.
        if (Bar.Visibility == Visibility.Visible) CloseFind();
    }

    private void OnInsert(object sender, RoutedEventArgs e) => CreateInsertMenu().IsOpen = true;

    internal ContextMenu CreateInsertMenu()
    {
        var menu = new ContextMenu
        {
            Style = (Style)FindResource("DarkContextMenu"), FlowDirection = FlowDirection,
            PlacementTarget = Insert, Placement = PlacementMode.Bottom
        };
        void Add(string token, string glyph, int nameLength = 0)
        {
            var icon = new TextBlock { Text = glyph, FontSize = 14, FontFamily = new System.Windows.Media.FontFamily("Segoe MDL2 Assets") };
            icon.SetResourceReference(ForegroundProperty, nameLength > 0 ? "Brush.AbbrText" : "Brush.TextMuted");
            var item = new MenuItem { Header = token, Icon = icon, Style = (Style)FindResource("DarkMenuItem") };
            item.Click += (_, _) => InsertToken(token, nameLength);
            menu.Items.Add(item);
        }

        var loc = LocalizationService.Instance;
        string name = loc["Manager.Name"];
        bool chinese = loc.Culture.Name is "zh-Hans" or "zh-CN" or "zh-SG" or "zh";
        Add("{" + name + "}", "\uE70F", name.Length);
        Add("{" + name + "|A|B}", "\uE8FD", name.Length);
        menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        Add(chinese ? "{剪贴板}" : "{clipboard}", "\uE77F");
        Add(chinese ? "{日期}" : "{date}", "\uE787");
        Add(chinese ? "{时间}" : "{time}", "\uE823");
        Add(chinese ? "{光标}" : "{cursor}", "\uE7C9");
        Add("{uuid}", "\uE8AB");
        return menu;
    }

    private void InsertToken(string token, int nameLength)
    {
        int start = _surface.SelectionStart;
        _surface.FocusEditor();
        _surface.ReplaceSelection(token);
        if (nameLength > 0) _surface.SelectRange(start + 1, nameLength);
    }

    private void OnNextToken(object sender, RoutedEventArgs e)
    {
        if (_tokens.Count == 0) return;
        int end = _surface.SelectionStart + _surface.SelectionLength;
        var next = _tokens[0];
        foreach (var token in _tokens)
            if (token.Start >= end) { next = token; break; }
        _surface.FocusEditor();
        _surface.SelectRange(next.Start, next.Length);
    }

    internal bool HandleKey(Key key, ModifierKeys modifiers, bool expanded)
    {
        if (key == Key.F && (modifiers == (ModifierKeys.Control | ModifierKeys.Shift)
            || (expanded && modifiers == ModifierKeys.Control)))
            ShowFind();
        else if (Bar.Visibility != Visibility.Visible) return false;
        else if (key == Key.Escape) ReturnToEditor();
        else if (key == Key.F3) Move(modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1);
        else return false;
        return true;
    }

    internal void ShowFind()
    {
        string query = Query.Text;
        _anchor = _surface.SelectionStart;
        Actions.Visibility = Visibility.Collapsed;
        Bar.Visibility = Visibility.Visible;
        if (_surface.SelectionLength is > 0 and <= 128)
        {
            string selected = _surface.Text.Substring(_anchor, _surface.SelectionLength);
            if (!selected.Contains('\n') && !selected.Contains('\r')) query = selected;
        }
        if (query == Query.Text) Search();
        else Query.Text = query;
        Query.Focus();
        Query.SelectAll();
    }

    private void Search()
    {
        _matches.Clear();
        string query = Query.Text;
        if (query.Length > 0)
        {
            string body = _surface.Text;
            int offset = 0;
            while ((offset = body.IndexOf(query, offset, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                _matches.Add(offset);
                offset += query.Length;
            }
        }
        _index = _matches.BinarySearch(_anchor);
        if (_index < 0) _index = ~_index;
        Previous.IsEnabled = Next.IsEnabled = _matches.Count > 0;
        if (_matches.Count > 0) Move(0);
        else
        {
            Count.Text = query.Length == 0 ? "" : "0 / 0";
            if (query.Length > 0) _surface.SelectRange(_anchor, 0);
        }
    }

    private void Move(int delta)
    {
        if (_matches.Count == 0) return;
        _index = (_index + delta + _matches.Count) % _matches.Count;
        Count.Text = $"{_index + 1} / {_matches.Count}";
        _surface.SelectRange(_matches[_index], Query.Text.Length);
    }

    private void CloseFind()
    {
        Bar.Visibility = Visibility.Collapsed;
        Actions.Visibility = Visibility.Visible;
        _matches.Clear();
    }

    private void OnQueryKey(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || (Keyboard.Modifiers & ~ModifierKeys.Shift) != 0) return;
        Move(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1);
        e.Handled = true;
    }

    private void OnQueryChanged(object sender, TextChangedEventArgs e) => Search();
    private void OnFind(object sender, RoutedEventArgs e) => ShowFind();
    private void OnPrevious(object sender, RoutedEventArgs e) => Move(-1);
    private void OnNext(object sender, RoutedEventArgs e) => Move(1);
    private void OnClose(object sender, RoutedEventArgs e) => ReturnToEditor();

    private void ReturnToEditor()
    {
        CloseFind();
        _surface.FocusEditor();
    }
}
