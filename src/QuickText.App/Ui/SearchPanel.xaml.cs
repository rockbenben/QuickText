using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using QuickText.App;
using QuickText.App.Interop;
using QuickText.Core.Localization;
using QuickText.Core.Models;
using QuickText.Core.Search;
using QuickText.Core.Snippets;

namespace QuickText.App.Ui;

public partial class SearchPanel : Window
{
    private IntPtr _target;
    private int _queryRevision;
    private bool _composing;
    private (string Text, string? Scope, int DataVersion)? _displayedQuery;
    private bool IsPinned => PinButton.IsChecked == true;

    // Current query, bound by result rows to highlight matches (search mode only).
    public static readonly DependencyProperty HighlightQueryProperty =
        DependencyProperty.Register(nameof(HighlightQuery), typeof(string), typeof(SearchPanel), new PropertyMetadata(""));

    public string HighlightQuery
    {
        get => (string)GetValue(HighlightQueryProperty);
        set => SetValue(HighlightQueryProperty, value);
    }

    /// <summary>Trim the category and abbreviation chips so the name has room on narrow rows.</summary>
    public static readonly DependencyProperty NarrowModeProperty =
        DependencyProperty.Register(nameof(NarrowMode), typeof(bool), typeof(SearchPanel), new PropertyMetadata(false));

    public bool NarrowMode
    {
        get => (bool)GetValue(NarrowModeProperty);
        set => SetValue(NarrowModeProperty, value);
    }

    private const double NarrowWidth = 560;

    // Foreground-change hook: the reliable auto-hide. Window.Deactivated alone misses cross-monitor
    // focus changes and never fires if the panel showed without truly activating (both reported), so
    // we also watch the system foreground and hide when it moves to another process's window.
    private IntPtr _fgHook;
    private NativeMethods.WinEventProc? _fgProc;   // kept alive to avoid GC of the delegate

    /// <summary>
    /// True while a summon's foreground handoff is still in flight. A tap-hook summon carries no
    /// WM_HOTKEY foreground grant, so Windows can hand the foreground straight back to the app we
    /// came from a few ms after our SetForegroundWindow — and the auto-hide below read that bounce
    /// as "the user left us" and hid a panel that had just opened. That is the panel flashing on the
    /// first summon after switching apps, and only the first: the flash itself made us the foreground
    /// process, so the NEXT summon was already granted and stuck.
    /// <para>While it's set, foreground changes are not the user's doing and must be ignored;
    /// App.BringToFront clears it when the handoff is over, and re-checks then.</para>
    /// </summary>
    private bool _settling;
    private int _summonId;   // bumped per summon, so a previous summon's guard can't disarm this one

    public SearchPanel()
    {
        InitializeComponent();
        SyncScopePicker();
        CommandBindings.Add(new CommandBinding(FavoriteCommand, (_, e) =>
        {
            if (e.Parameter is not SearchHit hit || !ResultsAreCurrent) return;
            ToggleFavorite(hit);
            if (IsActive) Query.Focus();
        }));
        WindowTheming.ApplyFlowDirection(this);   // mirror for a right-to-left UI language (Arabic)
        ApplyMenuFlow();
        // This panel is a process-lifetime singleton (only Show/Hide'd, never rebuilt), so unlike
        // the other windows its ctor-time mirroring would freeze — re-apply on a live language
        // switch so an RTL⇄LTR change flips the layout, not just the (bound) text. Both this
        // window and the service live for the whole process, so the subscription can't leak.
        Core.Localization.LocalizationService.Instance.PropertyChanged +=
            (_, _) => Dispatcher.Invoke(() => { WindowTheming.ApplyFlowDirection(this); ApplyMenuFlow(); SyncScopePicker(); UpdateOutputAction(); });
        TextCompositionManager.AddPreviewTextInputStartHandler(Query, (_, e) =>
        {
            if (e.TextComposition.AutoComplete == TextCompositionAutoComplete.On) return;
            _composing = true;
            ++_queryRevision;
        });
        Query.AddHandler(TextCompositionManager.PreviewTextInputEvent,
            new TextCompositionEventHandler(EndComposition), handledEventsToo: true);
        Query.LostKeyboardFocus += EndComposition;
        SizeChanged += (_, _) => { NarrowMode = ActualWidth < NarrowWidth; CapPreview(); };
        // Hook only while the panel is on screen; hiding (or the process exit) tears it down.
        Results.SizeChanged += OnViewportChanged;
        BrowseList.SizeChanged += OnViewportChanged;
        _feedbackTimer.Tick += (_, _) => ClearOutputFeedback();
        IsVisibleChanged += (_, _) =>
        {
            if (IsVisible) HookForeground();
            else { ShortcutButton.IsChecked = false; ClearOutputFeedback(); UnhookForeground(); }
        };
    }

    /// <summary>The row menu is a popup — it does not inherit the window's mirrored layout, so an
    /// Arabic panel showed an LTR skeleton with RTL text. Follow the window explicitly.</summary>
    private void ApplyMenuFlow() =>
        ((ContextMenu)Resources["RowMenu"]).FlowDirection = FlowDirection;

    /// <summary>--smoke only: seed one browse row so the shared <c>SnippetRowTemplate</c> actually
    /// inflates when the panel is laid out, letting the CI smoke pass catch a broken row template
    /// (which otherwise only fails at first real render).</summary>
    /// <summary>--shots only: populate from the real library so the design audit sees real rows.</summary>
    internal void ShotsFill(string query) { Query.Text = query; Refresh(); }

    /// <summary>--shots only: render the pinned (连发) state so the glyph/colour switch has a fixture.</summary>
    internal void ShotsPin() => PinButton.IsChecked = true;

    /// <summary>--shots probe: click the preview strip (collapse/expand toggle).</summary>
    internal void ShotsPreviewToggle() => OnPreviewToggle(
        PreviewHeader, new MouseButtonEventArgs(InputManager.Current.PrimaryMouseDevice, 0, MouseButton.Left));

    /// <summary>--shots probe: fire the Ctrl+Space binding itself; returns whether it was
    /// consumed, so the sidecar can witness "the chord works", not just "the pane moved".</summary>
    internal bool ShotsPreviewKeyToggle() => TryTogglePreviewKey(Key.Space, ModifierKeys.Control);

    /// <summary>--shots probe: move the selection to the FIRST row (a different snippet) —
    /// witness for the auto-fold rule when combined with ShotsPreviewToggle beforehand.</summary>
    internal void ShotsPreviewReselectFirst() => Results.SelectedIndex = 0;

    /// <summary>--shots probe: back to the last (long-body) row — with ReselectFirst between,
    /// the pane must be VISIBLE again but FOLDED, proving the fold followed the selection.</summary>
    internal void ShotsPreviewReselectLast() => Results.SelectedIndex = Results.Items.Count - 1;

    /// <summary>--shots probe: a full list (the 404-DIP cap wants 12+ rows) with the LONG one
    /// selected, so the reported squeeze — preview grows, results list above it shrinks — reproduces
    /// at the work-area heights the harness simulates.</summary>
    internal void ShotsPreviewLong()
    {
        BrowseView.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Visible;
        var sn = new Core.Models.Snippet
        {
            Name = "长文书信",
            Body = string.Join("\n", System.Linq.Enumerable.Range(1, 40).Select(i =>
                $"第{i}行 —— 这一行用来把预览面板撑到它的封顶高度，正文越长显示得越多。"))
        };
        var hits = System.Linq.Enumerable.Range(1, 11)
            .Select(i => new SearchHit(new Core.Models.Snippet { Name = $"条目{i}", Body = $"短正文 {i}" }, "测试", 0))
            .Append(new SearchHit(sn, "测试", 0))
            .ToList();
        Results.ItemsSource = hits;
        Results.SelectedIndex = hits.Count - 1;
        Results.ScrollIntoView(hits[^1]);
    }

    /// <summary>--shots probe: the same 12-row list but the selected row is short, so no preview
    /// shows — the baseline the squeeze is measured against.</summary>
    internal void ShotsPreviewBaseline()
    {
        BrowseView.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Visible;
        var hits = System.Linq.Enumerable.Range(1, 12)
            .Select(i => new SearchHit(new Core.Models.Snippet { Name = $"条目{i}", Body = $"短正文 {i}" }, "测试", 0))
            .ToList();
        Results.ItemsSource = hits;
        Results.SelectedIndex = hits.Count - 1;
        Results.ScrollIntoView(hits[^1]);
    }

    internal string SizesForShots()
    {
        var list = ActiveList;
        list.Measure(new Size(Math.Max(1, list.ActualWidth), double.PositiveInfinity));
        return $"window={ActualHeight:0} list={Results.ActualHeight:0} preview={PreviewPane.ActualHeight:0} " +
               $"scroll={PreviewScroll.ActualHeight:0} cap={PreviewScroll.MaxHeight:0} maxH={MaxHeight:0} " +
               $"want={list.DesiredSize.Height:0}";
    }

    /// <summary>--shots probe: the remembered-size (manual) mode a resized panel actually runs in.</summary>
    internal void EnterManualModeForShots(double width, double height)
    {
        EnterManualMode();
        Width = width;
        Height = height;
    }

    /// <summary>--shots only: the first-run empty library screen (no snippets at all) — the real
    /// ShowBrowse takes the same branch when the store is empty, this just skips the store check.</summary>
    internal void ShotsEmpty()
    {
        var loc = LocalizationService.Instance;
        BrowseView.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Collapsed;
        HintCat.Visibility = Visibility.Collapsed;
        ShowEmpty(loc["Search.Empty.Title"], loc["Search.Empty.Sub"]);
        CreateButton.Content = loc["Search.Empty.Action"];
        CreateButton.Visibility = Visibility.Visible;
        CountText.Text = "";
        SetHints(hasRows: false, canCreate: false);   // nothing saved yet: Enter does nothing
    }

    /// <summary>--shots only: browse rows with one selected, and the row context menu it right-clicks up.</summary>
    internal ContextMenu? ShotsRowMenu()
    {
        ShotsFill("");
        if (BrowseList.Items.Count > 0) BrowseList.SelectedIndex = 0;
        return BrowseList.ContextMenu;
    }

    internal void SmokeFill()
    {
        var s = new Core.Models.Snippet { Name = "smoke", Body = "smoke" };
        BrowseList.ItemsSource = new[] { new SearchHit(s, "", 0) };
    }

    private void HookForeground()
    {
        if (App.InSmoke || _fgHook != IntPtr.Zero) return;
        _fgProc = OnForegroundChanged;
        _fgHook = NativeMethods.SetWinEventHook(
            NativeMethods.EVENT_SYSTEM_FOREGROUND, NativeMethods.EVENT_SYSTEM_FOREGROUND,
            IntPtr.Zero, _fgProc, 0, 0, NativeMethods.WINEVENT_OUTOFCONTEXT);
    }

    private void UnhookForeground()
    {
        if (_fgHook != IntPtr.Zero) { NativeMethods.UnhookWinEvent(_fgHook); _fgHook = IntPtr.Zero; }
        _fgProc = null;
    }

    private void OnForegroundChanged(IntPtr hook, uint ev, IntPtr hwnd, int idObj, int idChild, uint thread, uint time)
    {
        if (_settling || hook != _fgHook) return;
        // Out-of-context events are queued. A previous foreground window may already
        // have handed focus back to the panel by the time its notification arrives.
        HideIfForeignForeground(NativeMethods.GetForegroundWindow());
    }

    /// <summary>Hide unless <paramref name="hwnd"/> is one of OUR windows (the panel, its context
    /// menu, the {变量} dialog) — those share our process. Any window in ANOTHER process holding the
    /// foreground means the user left us. Process-based, so it works no matter which monitor the
    /// new window is on.</summary>
    private void HideIfForeignForeground(IntPtr hwnd)
    {
        if (IsPinned || hwnd == IntPtr.Zero) return;
        NativeMethods.GetWindowThreadProcessId(hwnd, out uint pid);
        if (pid != 0 && pid != (uint)Environment.ProcessId) Hide();
    }

    /// <param name="captureTarget">False when the panel is opened BY a launch of the exe rather than
    /// from a window the user was working in: there is no meaningful paste destination then, so the
    /// send falls back to the clipboard instead of typing into the launcher's window.</param>
    public void ShowForCurrentForeground(bool captureTarget = true)
    {
        _target = captureTarget ? NativeMethods.GetForegroundWindow() : IntPtr.Zero;
        HasPasteTarget = _target != IntPtr.Zero;
        ClearOutputFeedback();
        _scope = null;
        Query.Text = "";
        Refresh();
        PositionAndSize();
        // Show can dispatch activation events before it returns, including on a reused HWND.
        int summon = ++_summonId;
        _settling = true;
        Show();
        // Grab the foreground reliably even when summoned via the tap hook (which, unlike a
        // RegisterHotKey WM_HOTKEY, gets no foreground grant from Windows). Without this the
        // panel shows but never becomes active, so it never fires Deactivated to auto-hide.
        // BringToFront, not a lone StealForeground: without the grant Windows completes — and can
        // undo — the handoff asynchronously, so the assertion has to be verified and repeated. It
        // also uses StealForeground (attach to the current foreground's thread), NOT
        // ForceForeground(self), which no-ops on our own thread and stays lock-refused.
        App.BringToFront(this, () =>
        {
            // Hiding stops the guard, so a re-summon within one tick can leave the OLD guard to
            // fire here — its verdict is about a handoff that no longer matters.
            if (summon != _summonId) return;
            _settling = false;
            // Bounces were suppressed while settling and are never re-delivered, so ask once, now,
            // where the foreground actually ended up: if the user really did leave, hide.
            HideIfForeignForeground(NativeMethods.GetForegroundWindow());
        });
        Activate();
        Query.Focus();
    }

    // Compact auto-height until the user resizes; then a fixed remembered size.
    private void EnterManualMode()
    {
        SizeToContent = SizeToContent.Manual;
        RailHost.MaxHeight = BrowseList.MaxHeight = Results.MaxHeight = double.PositiveInfinity;
    }

    private void EnterAutoMode()
    {
        SizeToContent = SizeToContent.Height;
        // BodyRow stays star in both modes — see the XAML comment. A star row measures to its
        // content under SizeToContent, so auto-height still works; it only changes where the
        // slack goes once MinHeight kicks in.
        RailHost.MaxHeight = BrowseList.MaxHeight = Results.MaxHeight = 404;
    }

    private void PositionAndSize()
    {
        var s = AppState.Current.Settings;

        if (s.PanelW >= MinWidth && s.PanelH >= MinHeight)
        {
            EnterManualMode();
            Width = s.PanelW;
            Height = s.PanelH;
        }
        else
        {
            EnterAutoMode();
            Width = 680;
        }
        // Estimated height for clamping before layout has run (auto mode).
        double estH = s.PanelH >= MinHeight ? s.PanelH : 520;

        switch (s.PanelPlacement)
        {
            case "fixed":
                bool remembered = s.PanelX != 0 || s.PanelY != 0;
                // Clamp a remembered position against ITS OWN monitor, not the primary:
                // SystemParameters.WorkArea covers the primary only, so on a desktop that extends
                // to the left of it (negative X) this dragged the panel off the monitor the user
                // parked it on and pinned it to the primary's left edge.
                var wa = remembered
                    ? WindowTheming.MonitorWorkAreaDipAt(s.PanelX, s.PanelY)
                    : SystemParameters.WorkArea;
                if (remembered)
                {
                    Left = Math.Max(wa.Left, Math.Min(s.PanelX, wa.Right - 120));
                    Top = Math.Max(wa.Top, Math.Min(s.PanelY, wa.Bottom - 120));
                }
                else PlaceTopCenter(wa);
                break;

            case "caret":
                if (TryPlaceAtCaret(estH)) break;
                PlaceTopCenter(WorkAreaOf(_target));   // no caret info → active window's monitor
                break;

            default:   // "window": the monitor the active window is on
                PlaceTopCenter(WorkAreaOf(_target));
                break;
        }
        var area = WindowTheming.MonitorWorkAreaDipAt(Left, Top);
        MinHeight = Math.Min(340, area.Height);
        MaxHeight = area.Height;
        if (SizeToContent == SizeToContent.Manual) Height = Math.Min(Height, area.Height);
        double height = SizeToContent == SizeToContent.Manual ? Height : Math.Min(estH, MaxHeight);
        Top = Math.Max(area.Top, Math.Min(Top, area.Bottom - height));
    }

    /// <summary>The preview OVERLAYS the list's bottom (XAML: it lives inside BodyRow) instead of
    /// taking a row — a row of its own is what squeezed the list (measured: 117 DIP stolen on a
    /// 574 work area; a remembered 704x515 panel ran the pane to 150 with the list collapsed to
    /// 197). Reading a long body is an occasional act, picking is the constant one, so the
    /// overlay defaults to COLLAPSED: a single strip with context and length. A click on the strip expands the full pane over the list's bottom;
    /// selecting another snippet folds it back. While shown, ApplyListPadding reserves bottom
    /// space equal to the overlay's footprint so the pane never sits on top of the last rows —
    /// and ScrollIntoView uses that viewport for free. The expanded height budgets by the
    /// window (21%, 60..150) capped at 45% of the list's own area; below the 60-DIP minimum the
    /// pane hides entirely.</summary>
    private const double PreviewPaneOverhead = 11;   // pane border (1) + top padding (10)
    private const double PreviewHeaderHeight = 36;  // header and gap
    private const double PreviewPaneMarginV = 10;    // pane bottom margin, inside the body row
    private const double PreviewScrollGap = 8;       // breathing room between last row and pane

    /// <summary>Expanded state of the overlay; folded back to the strip whenever a DIFFERENT
    /// snippet is selected, so the last read never keeps pressing on the list for the next pick.</summary>
    private bool _previewExpanded;
    private SearchHit? _previewHit;
    private bool _collapsing;   // a fold animation is mid-flight; its end owns PreviewScroll's hide

    private void CapPreview()
    {
        double avail = SizeToContent == SizeToContent.Manual
            ? ActualHeight
            : double.IsPositiveInfinity(MaxHeight) ? SystemParameters.WorkArea.Height : MaxHeight;
        double cap = Math.Clamp(avail * 0.21, 60, 150);
        if (ActiveList.ActualHeight > 0)
            cap = Math.Min(cap, ActiveList.ActualHeight * 0.45);
        PreviewScroll.MaxHeight = Math.Max(0, cap);
        ApplyPreviewSpace();
    }

    /// <summary>One arbiter of the overlay's presentation: whether it shows at all (content +
    /// room), whether it is unfolded, and the padding the lists owe it.</summary>
    private void ApplyPreviewSpace()
    {
        UpdateBrowseMargins();
        PreviewPane.Visibility = _previewWanted && PreviewScroll.MaxHeight >= 60
            ? Visibility.Visible : Visibility.Collapsed;
        var exp = _previewExpanded;
        PreviewChevron.Text = exp ? "\uE70D" : "\uE70E";
        PreviewPages.Visibility = exp && _pageStarts.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        PreviewInfo.Text = exp || _previewStats.Length == 0 ? "Ctrl+Space" : _previewStats;
        PreviewInfo.FlowDirection = Core.BidiText.IsRightToLeft(PreviewInfo.Text)
            ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        PreviewSummary.Text = exp ? _previewHit?.Snippet.Name : _previewExcerpt;
        PreviewSummary.FlowDirection = Core.BidiText.IsRightToLeft(PreviewSummary.Text ?? "")
            ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        if (!_collapsing) PreviewScroll.Visibility = exp ? Visibility.Visible : Visibility.Collapsed;
        ApplyListPadding(PreviewPane.Visibility == Visibility.Visible);
    }

    private void OnClearQuery(object sender, RoutedEventArgs e)
    {
        Query.Clear();
        Query.Focus();
        Refresh();
    }

    private void OnPreviewToggle(object sender, RoutedEventArgs e) => TogglePreview();

    /// <summary>Ctrl+Space folds/expands the preview without moving focus from the search box.
    /// Plain Space stays with the query text (multi-word searches need it), which is why it is
    /// a chord. Split out as a pure
    /// decision so the --shots fixture can fire the exact binding the switch guards on.</summary>
    private bool TryTogglePreviewKey(Key key, ModifierKeys mods)
    {
        if (key != Key.Space || (mods & ModifierKeys.Control) == 0
            || PreviewPane.Visibility != Visibility.Visible) return false;
        TogglePreview();
        return true;
    }

    /// <summary>Click and Ctrl+Space meet here. The fold/unfold grows or shrinks the scroll's
    /// Height for 90ms — Height, never MaxHeight, which is the 60-DIP veto's input and must not
    /// pass through mid-animation values. Headless runs and "show animations off" both jump.</summary>
    private void TogglePreview()
    {
        _previewExpanded = !_previewExpanded;
        bool animate = !App.InSmoke && SystemParameters.ClientAreaAnimation;
        if (_previewExpanded)
        {
            _collapsing = false;
            ApplyPreviewSpace();
            if (!animate) RevealMatch();
            if (animate)
            {
                var grow = new DoubleAnimation(0, PreviewScroll.MaxHeight, TimeSpan.FromMilliseconds(90))
                { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
                grow.Completed += (_, _) => { PreviewScroll.ClearValue(FrameworkElement.HeightProperty); RevealMatch(); };
                PreviewScroll.BeginAnimation(FrameworkElement.HeightProperty, grow);
            }
        }
        else if (animate)
        {
            _collapsing = true;
            ApplyPreviewSpace();   // chevron/handle flip instantly; the body still animates out
            var shrink = new DoubleAnimation(PreviewScroll.ActualHeight, 0, TimeSpan.FromMilliseconds(90))
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
            shrink.Completed += (_, _) => { _collapsing = false; PreviewScroll.BeginAnimation(FrameworkElement.HeightProperty, null); ApplyPreviewSpace(); };
            PreviewScroll.BeginAnimation(FrameworkElement.HeightProperty, shrink);
        }
        else ApplyPreviewSpace();
    }

    /// <summary>Bottom padding sized from the overlay's footprint — the strip's header when
    /// collapsed, the collapse handle plus the unfolded body when expanded — from the budget,
    /// not arranged heights, which are stale on the pass that changes them.</summary>
    private void ApplyListPadding(bool paneVisible)
    {
        double pad = paneVisible
            ? PreviewPaneOverhead
              + PreviewHeaderHeight + (_previewExpanded ? PreviewScroll.MaxHeight : 0)
              + PreviewPaneMarginV + PreviewScrollGap
            : 0;
        if (pad > ActiveList.Padding.Bottom) KeepSelectionVisible(ActiveList);
        Results.Padding = new Thickness(0, 0, 0, pad);
        BrowseList.Padding = new Thickness(0, 0, 0, pad);
    }

    private void OnViewportChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.HeightChanged && sender == ActiveList)
            KeepSelectionVisible(ActiveList);
    }

    // A short monitor can constrain the list after the first ScrollIntoView. Wait
    // for the new viewport, and ignore work queued for a previous selection.
    private void KeepSelectionVisible(ListBox list)
    {
        if (list.SelectedItem is not SearchHit hit) return;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (!list.IsVisible || !ReferenceEquals(list.SelectedItem, hit)) return;
            if (list.ItemContainerGenerator.ContainerFromItem(hit) is ListBoxItem row)
                row.BringIntoView();
            else list.ScrollIntoView(hit);
        }));
    }

    private void PlaceTopCenter(Rect wa)
    {
        Left = wa.Left + (wa.Width - Width) / 2;
        Top = wa.Top + wa.Height * 0.16;
    }

    /// <summary>Monitor handle hosting the given window; the null handle (→ primary) if unknown.</summary>
    private static IntPtr MonitorOf(IntPtr hwnd) =>
        hwnd != IntPtr.Zero ? NativeMethods.MonitorFromWindow(hwnd, NativeMethods.MONITOR_DEFAULTTONEAREST) : IntPtr.Zero;

    /// <summary>Work area (in DIPs) of the monitor hosting the given window; primary if unknown.</summary>
    private static Rect WorkAreaOf(IntPtr hwnd) => WindowTheming.MonitorWorkAreaDip(MonitorOf(hwnd));

    /// <summary>Place the panel just below the target window's text caret. False if the app exposes no caret.</summary>
    private bool TryPlaceAtCaret(double estHeight)
    {
        if (_target == IntPtr.Zero) return false;
        uint tid = NativeMethods.GetWindowThreadProcessId(_target, out _);
        var gti = new NativeMethods.GUITHREADINFO { cbSize = System.Runtime.InteropServices.Marshal.SizeOf<NativeMethods.GUITHREADINFO>() };
        if (!NativeMethods.GetGUIThreadInfo(tid, ref gti) || gti.hwndCaret == IntPtr.Zero) return false;

        var pt = new NativeMethods.POINT { X = gti.rcCaret.Left, Y = gti.rcCaret.Bottom };
        if (!NativeMethods.ClientToScreen(gti.hwndCaret, ref pt)) return false;

        // The caret rect is raw Win32 px from the TARGET window's process — convert it with that
        // window's OWN monitor DPI (not a global factor), the same monitor the work-area clamp
        // below already uses, so a caret on a non-primary monitor at a different scale still lands
        // at the right DIP position.
        var monitor = MonitorOf(_target);
        double k = WindowTheming.PxToDipFactor(monitor);
        var wa = WindowTheming.MonitorWorkAreaDip(monitor);
        double left = Math.Max(wa.Left, Math.Min(pt.X * k, wa.Right - Width));
        double top = pt.Y * k + 8;
        if (top + estHeight > wa.Bottom)   // no room below → open above the caret
            top = Math.Max(wa.Top, gti.rcCaret.Top * k + (pt.Y - gti.rcCaret.Bottom) * k - estHeight - 8);
        Left = left;
        Top = Math.Max(wa.Top, Math.Min(top, wa.Bottom - 120));
        return true;
    }

    private void SaveBounds()
    {
        if (WindowState != WindowState.Normal) return;
        var s = AppState.Current.Settings;
        bool manual = SizeToContent == SizeToContent.Manual;
        double w = manual ? Width : s.PanelW;
        double h = manual ? Height : s.PanelH;
        // Skip the settings write when nothing actually moved or resized.
        if (s.PanelX == Left && s.PanelY == Top && s.PanelW == w && s.PanelH == h) return;
        s.PanelX = Left;
        s.PanelY = Top;
        s.PanelW = w;
        s.PanelH = h;
        try { AppState.Current.SettingsStore.Save(s); } catch { }
    }

    private void OnResizeDrag(object sender, DragDeltaEventArgs e)
    {
        if (SizeToContent != SizeToContent.Manual)
        {
            Width = ActualWidth;
            Height = ActualHeight;
            EnterManualMode();
        }
        if (FlowDirection == FlowDirection.RightToLeft)
        {
            // RTL mirrors the grip to the bottom-LEFT corner and inverts the horizontal delta, so
            // the panel must resize from its LEFT edge: track the (negated) delta for width AND
            // shift Left by the same amount, keeping the right edge anchored under the grip.
            double newWidth = Math.Max(MinWidth, Width - e.HorizontalChange);
            Left -= newWidth - Width;
            Width = newWidth;
        }
        else
        {
            Width = Math.Max(MinWidth, Width + e.HorizontalChange);
        }
        Height = Math.Max(MinHeight, Height + e.VerticalChange);
    }

    private void EndComposition(object sender, RoutedEventArgs e)
    {
        if (!_composing) return;
        _composing = false;
        // The TextBox may apply the commit (or restore the cancelled text) after this event.
        QueueRefresh();
    }

    private void OnQueryChanged(object sender, TextChangedEventArgs e)
    {
        if (!_composing) QueueRefresh();
    }

    private async void QueueRefresh()
    {
        int revision = ++_queryRevision;
        // Leave two 60 Hz frames for a burst. A shortcut can consume it synchronously;
        // an older continuation must never reset the resulting selection.
        await System.Threading.Tasks.Task.Delay(32).ConfigureAwait(false);
        _ = Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (revision == _queryRevision && !_composing && !ResultsAreCurrent) Refresh();
        }));
    }

    private bool Browsing => BrowseView.Visibility == Visibility.Visible;
    private bool ResultsAreCurrent => _displayedQuery == (Query.Text, _scope, AppState.Current.DataVersion);

    // A chosen category stays active when the user clears just the keywords.
    private bool Refresh()
    {
        ++_queryRevision;
        if (_composing) return false;
        SyncScopePicker();
        if (_scope == null && string.IsNullOrWhiteSpace(Query.Text)) ShowBrowse();
        else
        {
            // Keep the keyboard hook thread responsive. Build completion retries this query.
            if (!AppState.Current.Search.IsBuilt) return false;
            ShowSearch();
        }
        _displayedQuery = (Query.Text, _scope, AppState.Current.DataVersion);
        return true;
    }

    /// <summary>Retry a typed query deferred during indexing. Browsing reads AppState.Categories
    /// directly and keeps its current selection.</summary>
    internal void RefreshAfterIndexBuild()
    {
        if ((_scope != null || !string.IsNullOrWhiteSpace(Query.Text)) && !ResultsAreCurrent) Refresh();
    }

    private void ShowBrowse()
    {
        var loc = LocalizationService.Instance;
        HighlightQuery = "";
        Results.ItemsSource = null;
        var cats = AppState.Current.Categories;
        if (!cats.Any(c => c.Snippets.Count != 0))
        {
            BrowseView.Visibility = Visibility.Collapsed;
            Results.Visibility = Visibility.Collapsed;
            HintCat.Visibility = Visibility.Collapsed;
            ShowEmpty(loc["Search.Empty.Title"], loc["Search.Empty.Sub"]);
            // The first-run screen used to send the user to the tray menu while its own header
            // carried the + button; give the empty state the CTA the no-match state already had
            // Same CreateNew the + button runs — empty query lands the default name.
            CreateButton.Content = loc["Search.Empty.Action"];
            CreateButton.Visibility = Visibility.Visible;
            CountText.Text = "";
            SetHints(hasRows: false, canCreate: false);   // nothing saved yet: Enter does nothing
            return;
        }

        EmptyState.Visibility = Visibility.Collapsed;
        Results.Visibility = Visibility.Collapsed;
        BrowseView.Visibility = Visibility.Visible;
        HintCat.Visibility = Visibility.Visible;

        UpdateShortcuts();
        CategoryRail.ItemsSource = cats;
        SelectGroup(InitialGroup());
    }

    private void OnSnippetSelectionChanged(object sender, SelectionChangedEventArgs e) => UpdatePreview();

    // Leave room for the output label and category rail on narrow panels.
    private const int SubtitleVisibleWidth = 38;

    /// <summary>Does the preview pane show the user anything the row doesn't already?</summary>
    private static bool PreviewAddsAnything(string body) =>
        body.IndexOfAny(new[] { '\r', '\n' }) >= 0
        || Core.SnippetNaming.DisplayWidth(body.Trim()) > SubtitleVisibleWidth;

    /// <summary>Does the current selection give the pane something to show? Space itself is
    /// CapPreview's arithmetic — the pane can have content and still be refused room, because
    /// showing it would take that room from the list. Every path that changes the demand
    /// (selection, view switch, resize) ends in CapPreview, not just the resize: a manual panel
    /// never changes size when the selection grows the list demand, and a cap computed against
    /// the old demand is exactly the squeeze that reached the user (measured: the manual
    /// window's one SizeChanged fired while the browse list was still empty, so the later
    /// selection never re-priced the space).</summary>
    private bool _previewWanted;

    private int _previewImageGen;

    private async void UpdatePreview()
    {
        // Whether the pane gets space at all is CapPreview/ApplyPreviewSpace's arithmetic; this
        // only decides whether the selection has anything to show.
        int gen = ++_previewImageGen;
        _pageStarts.Clear();
        _previewStats = _previewExcerpt = "";
        ViewPicture.Visibility = Visibility.Collapsed;
        PreviewScroll.ScrollToTop();
        PreviewImage.Source = null;
        PreviewImage.Visibility = Visibility.Collapsed;
        PreviewText.Visibility = Visibility.Collapsed;

        if (ActiveList.SelectedItem is not SearchHit hit)
        {
            _previewWanted = false;
            _previewHit = null;
            CapPreview();
            return;
        }
        // A new selection starts folded: reading the previous body must not keep pressing the
        // list while the user picks the next one.
        if (!ReferenceEquals(_previewHit?.Snippet, hit.Snippet)) _previewExpanded = false;
        _previewHit = hit;
        var sn = hit.Snippet;
        UpdateOutputAction();
        if (sn.IsImage)
        {
            // Decode off the UI thread; a OneDrive placeholder can take seconds to materialize.
            _previewWanted = false;
            CapPreview();
            var image = await ImageLoader.LoadAsync(sn.ImagePath, 960);
            if (gen != _previewImageGen || !ReferenceEquals(_previewHit?.Snippet, sn)) return;
            _previewWanted = true;
            if (image != null)
            {
                SetPicture(image);
            }
            else
            {
                Highlight.SetStart(PreviewText, -1);
                Highlight.SetText(PreviewText, _previewExcerpt = LocalizationService.Instance["Image.Error"]);
                PreviewText.Visibility = Visibility.Visible;
            }
        }
        else if (!string.IsNullOrEmpty(sn.Body) && PreviewAddsAnything(sn.Body))
        {
            _previewExcerpt = BodyLineConverter.Excerpt(hit, HighlightQuery, continuation: true);
            _previewStats = string.Format(LocalizationService.Instance["Manager.BodyStats"],
                BodyStatus.LogicalLineCount(sn.Body), BodyStatus.CharCount(sn.Body));
            PreparePages(hit);
            PreviewText.Visibility = Visibility.Visible;
            _previewWanted = true;
        }
        else
        {
            _previewWanted = false;
        }
        CapPreview();
    }

    /// <summary>Only a known category scopes the query. Preserve literal @-text for both search
    /// and snippet creation when the token is an email address or a handle.</summary>
    private static (string? Category, string Keywords) ParseQuery(string raw)
    {
        var q = raw.TrimStart();
        if (!q.StartsWith('@') || q.Length < 2) return (null, raw);
        int sp = q.AsSpan().IndexOfAny(' ', '\t', '　');
        var category = sp < 0 ? q[1..] : q[1..sp];
        if (!AppState.Current.Search.HasCategory(category)) return (null, raw);
        return (category, sp < 0 ? "" : q[(sp + 1)..]);
    }

    private void ShowSearch()
    {
        FavoriteIds ??= AppState.Current.Usage.FavoriteIds.ToHashSet();
        var loc = LocalizationService.Instance;
        BrowseView.Visibility = Visibility.Collapsed;
        HintCat.Visibility = Visibility.Collapsed;

        var (category, keywords) = CurrentQuery();
        HighlightQuery = keywords;

        var hits = AppState.Current.Search.Search(keywords, category: category, exactCategory: _scope != null);
        Results.ItemsSource = hits;
        CountText.Text = hits.Count == 0 ? "" : string.Format(loc["Search.Count.Hits"], hits.Count);

        SetHints(hasRows: hits.Count > 0, canCreate: true);   // Enter creates when nothing matched
        if (hits.Count > 0)
        {
            Results.SelectedIndex = 0;
            Results.Visibility = Visibility.Visible;
            EmptyState.Visibility = Visibility.Collapsed;
        }
        else
        {
            Results.Visibility = Visibility.Collapsed;
            ShowNoMatches(category, keywords);
        }
    }

    /// <summary>
    /// Point the footer legend at what the keys actually do right now. With no rows there is nothing
    /// to select; in search mode Enter creates instead of sending, while an empty category has no
    /// create hint — advertising "选择 / 发送" over an empty list promises things that don't happen.
    /// </summary>
    private void SetHints(bool hasRows, bool canCreate)
    {
        int count = hasRows ? ActiveList.Items.Count : 0;
        QuickRange.Text = count > 1 ? $"Alt+1–{Math.Min(count, 9)}" : "Alt+1";
        if (hasRows) UpdateOutputAction();
        HintNav.Visibility = count > 1 ? Visibility.Visible : Visibility.Collapsed;
        HintSend.Visibility = HintQuick.Visibility =
            hasRows ? Visibility.Visible : Visibility.Collapsed;
        HintCreate.Visibility = !hasRows && canCreate ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ShowEmpty(string title, string sub)
    {
        UpdateBrowseMargins();
        EmptyIcon.Visibility = SearchAllButton.Visibility = Visibility.Collapsed;
        EmptyState.Visibility = Visibility.Visible;
        _previewWanted = false;
        CapPreview();   // through the arbiter, so the lists lose the padding they reserved
        CreateButton.Visibility = Visibility.Collapsed;
        EmptyText.Text = title;
        EmptySub.Text = sub;
    }

    private void OnCreateFromQuery(object sender, RoutedEventArgs e) => CreateNew();

    private void OnNewSnippet(object sender, RoutedEventArgs e) => CreateNew();

    /// <summary>
    /// Create a snippet and jump to the Manager to finish it. The typed text becomes the snippet's
    /// BODY (you searched for content that isn't saved yet — this saves it), with a listable name
    /// derived from its first line. A "@category …" scope is parsed the same way the search is, so
    /// the "@category" prefix doesn't end up in the body; when it names a real category exactly the
    /// snippet is homed there, and in browse mode it lands in the selected real category.
    /// </summary>
    private void CreateNew()
    {
        var (scoped, keywords) = CurrentQuery();
        string text = keywords.Trim();
        var catHint = scoped != null ? Destination(scoped) :
            Browsing && text.Length == 0 ? (CategoryRail.SelectedItem as Category)?.Name : null;
        Hide();

        // First-line name (surrogate-safe, capped); empty text leaves it blank so the Manager falls
        // back to "New snippet". Shared with the clipboard-capture path so the two can't drift.
        var name = Core.SnippetNaming.FromFirstLine(text);

        // Create the snippet directly in the single Manager's in-memory model — NOT a disk write
        // behind an open editor that its next whole-category save would clobber. Persists with the
        // Manager's other edits on save/close.
        App.ShowSingleton(() => new ManagerWindow()).AddSnippet(name, text, catHint);
    }

    /// <summary>Open the Manager focused on the selected snippet.</summary>
    /// <summary>
    /// Open a full window from the panel, then dismiss the panel — in that order.
    /// <para>Hiding first left the screen blank for however long the window took to construct
    /// (the first ManagerWindow of a session is the slow one), so the click read as "nothing
    /// happened". It also handed the foreground to whatever sat BEHIND the panel before the new
    /// window existed to claim it, which is how the window ended up buried.</para>
    /// <para>Opening first costs a brief moment where the topmost panel still covers the new
    /// window — which reads as the panel dissolving into it, and is honest feedback that the click
    /// registered.</para>
    /// </summary>
    private T OpenThenDismiss<T>(Func<T> create) where T : Window
    {
        var w = App.ShowSingleton(create);
        Hide();
        App.BringToFront(w);   // Hide() re-shuffles the foreground; re-assert after it, not before
        return w;
    }

    private void EditSelected()
    {
        if (ActiveList.SelectedItem is not SearchHit hit) return;
        OpenThenDismiss(() => new ManagerWindow()).SelectSnippet(hit.Snippet.Id);
    }

    // Panel toolbar shortcuts to the full windows — open the one, then dismiss the launcher.
    private void OnOpenManager(object sender, RoutedEventArgs e) => OpenThenDismiss(() => new ManagerWindow());
    private void OnOpenSettings(object sender, RoutedEventArgs e) => OpenThenDismiss(() => new SettingsWindow());

    private ListBox ActiveList => Browsing ? BrowseList : Results;

    // Handle navigation at the window level so keys work regardless of focus.
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        if (HandleShortcut(key, Keyboard.Modifiers)) e.Handled = true;
        base.OnPreviewKeyDown(e);
    }

    internal bool HandleShortcut(Key key, ModifierKeys modifiers)
    {
        // The candidate list owns Enter, digits, arrows and Escape until the IME commits.
        if (_composing || ScopePicker.IsDropDownOpen) return false;
        if (key == Key.P && modifiers == ModifierKeys.Control)
        {
            PinButton.IsChecked = !IsPinned;
            if (IsActive) Query.Focus();
            return true;
        }
        if (key == Key.F1 && modifiers == ModifierKeys.None)
        {
            ShortcutButton.IsChecked = ShortcutButton.IsChecked != true;
            return true;
        }
        if (key == Key.F && modifiers == ModifierKeys.Control)
        {
            Query.Focus();
            Query.SelectAll();
            return true;
        }
        if (key == Key.Down && modifiers == ModifierKeys.Alt && ScopePicker.IsEnabled)
        {
            ScopePicker.Focus();
            ScopePicker.IsDropDownOpen = true;
            return true;
        }
        if (ScopePicker.IsKeyboardFocusWithin) return false;
        // Enter belongs to the focused action, rather than sending a snippet behind it.
        if (key == Key.Enter && Keyboard.FocusedElement is ButtonBase) return false;

        if (_previewExpanded && PreviewScroll.IsVisible && modifiers == ModifierKeys.None && key is Key.PageDown or Key.PageUp)
        {
            bool down = key == Key.PageDown;
            if (down && PreviewScroll.VerticalOffset < PreviewScroll.ScrollableHeight) PreviewScroll.PageDown();
            else if (!down && PreviewScroll.VerticalOffset > 0) PreviewScroll.PageUp();
            else if (_pageStarts.Count > 1) ShowPage(_page + (down ? 1 : -1), !down);
            return true;
        }
        bool quickSend = (modifiers & ModifierKeys.Alt) != 0 && key >= Key.D1 && key <= Key.D9;
        bool groupShortcut = modifiers == ModifierKeys.Control && key is Key.D1 or Key.D2;
        bool targetsRow = quickSend || groupShortcut || key is Key.Enter or Key.Down or Key.Up or Key.Left or Key.Right
            || ((modifiers & ModifierKeys.Control) != 0 && key is Key.D or Key.E);
        // A shortcut can arrive before the debounce tick or after a library reload. Keep a
        // user's selection when the rows are current, and never act on a previous query's row.
        if (targetsRow && !ResultsAreCurrent && !Refresh())
            return key is not (Key.Left or Key.Right);
        if (quickSend)
        {
            QuickSend(key - Key.D1);
            return true;
        }

        switch (key)
        {
            case Key.Down: Move(ActiveList, 1); return true;
            case Key.Up: Move(ActiveList, -1); return true;
            case Key.Left when Browsing: SelectGroup(GroupIndex - 1); return true;
            case Key.Right when Browsing: SelectGroup(GroupIndex + 1); return true;
            case Key.D1 or Key.D2 when Browsing && groupShortcut:
                SelectGroup(key == Key.D1 ? 0 : 1); return true;
            case Key.Enter:
                if (!Browsing && Results.Items.Count == 0 && (_scope != null || Query.Text.Trim().Length > 0)) CreateNew();
                else Output();
                return true;
            case Key.Escape: Hide(); return true;
            case Key.Space when TryTogglePreviewKey(key, modifiers):
                return true;
            case Key.D when (modifiers & ModifierKeys.Control) != 0:
                ToggleFavoriteSelected(); return true;
            case Key.N when (modifiers & ModifierKeys.Control) != 0:
                CreateNew(); return true;
            case Key.E when (modifiers & ModifierKeys.Control) != 0:
                EditSelected(); return true;
        }
        return false;
    }

    private void ToggleFavoriteSelected()
    {
        if (ActiveList.SelectedItem is SearchHit hit) ToggleFavorite(hit);
    }

    private void QuickSend(int index)
    {
        if (index < 0 || index >= ActiveList.Items.Count) return;
        ActiveList.SelectedIndex = index;
        Output();
    }

    private void OnResultsDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || AppState.Current.Settings.ClickToSend || !ResultsAreCurrent) return;
        if (sender != ActiveList || e.OriginalSource is not DependencyObject source
            || FindAncestor<Button>(source) != null
            || ItemsControl.ContainerFromElement(ActiveList, source) is not ListBoxItem row) return;

        row.IsSelected = true;
        e.Handled = true;
        Output();
    }

    // ---------- row context menu ----------
    private void OnRowMenuOpened(object sender, RoutedEventArgs e)
    {
        var menu = (ContextMenu)sender;
        var favorite = menu.Items.OfType<MenuItem>().Single(item => item.Tag is "Favorite");
        bool saved = ActiveList.SelectedItem is SearchHit hit && AppState.Current.IsFavorite(hit.Snippet.Id);
        favorite.Header = LocalizationService.Instance[saved ? "Ctx.Unfavorite" : "Ctx.Favorite"];
        if (favorite.Icon is TextBlock star) star.Text = saved ? "\uE735" : "\uE734";
    }

    private void OnRowRightClick(object sender, MouseButtonEventArgs e)
    {
        // Right-click doesn't select in a ListBox by default — select the row under the cursor.
        if (sender is ListBox lb && e.OriginalSource is DependencyObject d
            && FindAncestor<ListBoxItem>(d) is { } item)
            lb.SelectedItem = item.DataContext;
    }

    private async void OnCtxCopy(object sender, RoutedEventArgs e)
    {
        if (ActiveList.SelectedItem is not SearchHit hit) return;
        var sn = hit.Snippet;
        int summon = _summonId;
        int request = ++_feedbackRequest;
        int revision = _queryRevision;
        if (sn.IsImage)
        {
            var b = await ImageLoader.LoadAsync(sn.ImagePath);
            if (b == null || !CanFinishImageOutput(summon)) return;
            if (!ReportOutput(PasteEngine.CopyImage(b))) return;
        }
        else
        {
            var resolved = BodyResolver.Resolve(sn.Body, sn.UseVariables);
            if (resolved == null) return;   // cancelled — copy nothing, keep the panel open
            if (!ReportOutput(PasteEngine.CopyText(resolved.Text))) return;
        }
        RecordPanelUse(sn.Id);
        if (summon != _summonId || request != _feedbackRequest) return;
        if (!IsPinned) Hide();
        else
        {
            ShowOutputFeedback("Search.Copied");
            if (revision == _queryRevision && !_composing && IsActive)
            {
                Query.Focus();
                Query.SelectAll();
            }
        }
    }

    private void OnCtxFavorite(object sender, RoutedEventArgs e) => ToggleFavoriteSelected();

    private void OnCtxEdit(object sender, RoutedEventArgs e) => EditSelected();

    private void OnListClick(object sender, MouseButtonEventArgs e)
    {
        if (!AppState.Current.Settings.ClickToSend || !ResultsAreCurrent) return;
        if (e.OriginalSource is DependencyObject src && FindAncestor<Button>(src) == null && FindAncestor<ListBoxItem>(src) != null)
            Output();
    }

    private static T? FindAncestor<T>(DependencyObject? d) where T : DependencyObject =>
        TreeSearch.FindAncestor<T>(d);

    private static void Move(ListBox list, int delta)
    {
        if (list.Items.Count == 0) return;
        int i = Math.Clamp(list.SelectedIndex + delta, 0, list.Items.Count - 1);
        list.SelectedIndex = i;
        list.ScrollIntoView(list.SelectedItem);
    }

    // The singleton can already be visible again for a different target when image decoding
    // finishes. Visibility alone cannot distinguish the abandoned request from the new panel.
    internal bool CanFinishImageOutput(int summon) => summon == _summonId && IsVisible;

    private bool _sending;

    private bool ReportOutput(bool success, string? successMessage = null)
    {
        if (PasteEngine.ReportOutput(success, successMessage)) return true;
        // Output hides before variable prompts and foreground handoff. A failed copy must
        // bring back the same results so the user can retry without summoning and searching again.
        if (!IsVisible) Show();
        ShowOutputFeedback("Msg.OutputFailed", warning: true);
        Query.Focus();
        return false;
    }

    private async void Output()
    {
        if (_sending) return;
        if (ActiveList.SelectedItem is not SearchHit hit) return;
        var sn = hit.Snippet;
        _sending = true;
        int request = ++_feedbackRequest;
        int revision = _queryRevision;
        var target = _target;
        int summon = _summonId;
        try
        {
            string? text = null;
            int caret = 0;
            bool hasCursor = false;
            BitmapSource? image = null;
            if (sn.IsImage)
            {
                image = await ImageLoader.LoadAsync(sn.ImagePath);
                if (image == null || !CanFinishImageOutput(summon)) return;
                if (!IsPinned) Hide();
            }
            else
            {
                if (!IsPinned) Hide();   // hide before a modal variable prompt would sit behind Topmost
                var resolved = BodyResolver.Resolve(sn.Body, sn.UseVariables);
                if (resolved == null)
                {
                    // Cancelling the prompt must return the user to the results they were
                    // looking at, not leave them in the target app with the panel gone.
                    if (!IsPinned)
                    {
                        Show();
                        App.BringToFront(this);
                    }
                    Query.Focus();
                    return;
                }
                text = resolved.Text;
                caret = resolved.CaretFromEnd;
                hasCursor = resolved.HasCursor;
            }

            var settings = AppState.Current.Settings;
            var pinned = IsPinned;

            // Per-snippet output override beats the global settings ("" = follow global). No paste target
            // (the panel was opened BY launching the app, so the "previous window" is just whatever the
            // user double-clicked from — typically an Explorer window) degrades to copy: pasting there
            // types into the file list or, worse, into an open rename box.
            var mode = sn.OutputMode ?? "";
            var output = OutputPolicy.Resolve(mode, settings.CopyToClipboardOnly, settings.AutoSend, hasCursor);
            bool noTarget = target == IntPtr.Zero;
            bool copyOnly = output.CopyOnly || noTarget;
            // Explain the implicit fallback, but keep explicit copies quiet outside the panel.
            bool explainCopy = noTarget && mode != "copy"
                               && !(mode.Length == 0 && settings.CopyToClipboardOnly);

            void ReturnToPanel()
            {
                if (pinned && request == _feedbackRequest && revision == _queryRevision)
                    _ = ReactivatePinnedAsync(summon);
            }

            void FeedbackForRequest(string key, bool warning = false)
            {
                if (summon == _summonId && request == _feedbackRequest && IsPinned && IsVisible)
                    ShowOutputFeedback(key, warning);
            }

            if (copyOnly)
            {
                // Just put it on the clipboard; the user pastes it themselves.
                _ = Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (summon != _summonId) return;
                    bool copied = image != null
                        ? PasteEngine.CopyImage(image)
                        : text != null && PasteEngine.CopyText(text);
                    if (!ReportOutput(copied)) return;
                    RecordPanelUse(sn.Id);
                    FeedbackForRequest("Search.Copied");
                    if (explainCopy && copied)
                        (Application.Current as App)?.Notify(
                            LocalizationService.Instance["Msg.NoTarget"], warning: true);
                    ReturnToPanel();
                }), DispatcherPriority.Background);
                return;
            }

            NativeMethods.ForceForeground(target);
            var restore = settings.RestoreClipboard;
            // A {光标} token means "keep typing here" — never auto-Enter, even when the marker is
            // trailing (caret 0). PasteEngine can't tell that case apart, so decide it here.
            var autoSend = output.AutoSend;

            void CopyInstead()
            {
                if (summon != _summonId) return;
                bool copied = image != null ? PasteEngine.CopyImage(image) : text != null && PasteEngine.CopyText(text);
                if (!ReportOutput(copied, "Msg.TargetLost")) return;
                FeedbackForRequest("Search.Copied", warning: true);
                RecordPanelUse(sn.Id);
                ReturnToPanel();
            }

            void EnterCompleted(bool pressed)
            {
                if (summon != _summonId || request != _feedbackRequest) return;
                if (!pressed && !IsVisible)
                    (Application.Current as App)?.Notify(LocalizationService.Instance["Search.EnterSkipped"], warning: true);
                else FeedbackForRequest(pressed ? "Search.EnterPressed" : "Search.EnterSkipped", !pressed);
            }

            ForegroundTarget.WhenForeground(target, () =>
            {
                if (summon != _summonId) return;
                bool pasted = image != null
                    ? PasteEngine.PasteImage(image, autoSend, restoreClipboard: restore, target: target, enterCompleted: EnterCompleted)
                    : text != null && PasteEngine.Paste(text, restore, autoSend, caret, target, EnterCompleted);
                if (!pasted) { CopyInstead(); return; }
                if (!autoSend) FeedbackForRequest("Search.Pasted");
                RecordPanelUse(sn.Id);
                ReturnToPanel();
            }, CopyInstead);
        }
        finally { _sending = false; }
    }

    internal async Task ReactivatePinnedAsync(int summon)
    {
        int request = _feedbackRequest, revision = _queryRevision;
        // Let the paste and optional Enter reach their target. A newer search, scope,
        // output or IME composition owns the input field once the user moves on.
        await Task.Delay(160);
        if (summon != _summonId || !IsPinned || !IsVisible || _composing || ScopePicker.IsDropDownOpen
            || request != _feedbackRequest || revision != _queryRevision) return;
        if (!IsActive && !App.InSmoke)
        {
            NativeMethods.StealForeground(new System.Windows.Interop.WindowInteropHelper(this).Handle);
            Activate();
        }
        if (IsActive) Query.Focus();
        Query.SelectAll();
    }

    private void OnDeactivated(object? sender, EventArgs e)
    {
        if (App.InSmoke) return;   // --smoke exercises the panel off-screen; never persist its bounds
        SaveBounds();
        // Same guard as the foreground hook: a summon that hasn't landed yet deactivates us
        // spuriously, and hiding on it is the flash.
        // Opening our modal image viewer deactivates its owner. The foreign-process guard stays active.
        if (!IsPinned && !_settling && !OwnedWindows.OfType<ImageViewer>().Any()) Hide();
    }

    private void OnToolToggle(object sender, RoutedEventArgs e)
    {
        if (IsActive) Query.Focus();
    }

    private void OnInputDrag(object sender, MouseButtonEventArgs e)
    {
        // Drag the borderless panel by its input row (but not when clicking into the search box).
        if (e.ButtonState != MouseButtonState.Pressed || e.OriginalSource is not DependencyObject source
            || FindAncestor<TextBox>(source) != null || FindAncestor<ComboBox>(source) != null
            || FindAncestor<ButtonBase>(source) != null) return;
        try { DragMove(); } catch { /* not draggable right now */ }
    }
}
