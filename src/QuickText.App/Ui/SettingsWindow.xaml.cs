using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using QuickText.App;
using QuickText.App.Interop;
using QuickText.Core.Localization;

namespace QuickText.App.Ui;

public partial class SettingsWindow : Window
{
    private sealed record LangItem(string Code, string Name);

    // Single source of truth for the shipped UI languages (culture code + native display name).
    private static readonly LangItem[] Languages =
    {
        new("zh-Hans", "简体中文"), new("en", "English"), new("zh-Hant", "繁體中文"),
        new("ja", "日本語"), new("ko", "한국어"), new("es", "Español"),
        new("pt", "Português"), new("hi", "हिन्दी"), new("id", "Bahasa Indonesia"),
        new("vi", "Tiếng Việt"), new("th", "ไทย"), new("fr", "Français"),
        new("de", "Deutsch"), new("it", "Italiano"), new("ru", "Русский"),
        new("ar", "العربية"), new("tr", "Türkçe"), new("bn", "বাংলা"),
    };

    // Accepted Settings.Language values: the 18 codes plus "" (follow the OS). Derived from the
    // list above so the picker and this guard can't drift apart.
    private static readonly HashSet<string> KnownLanguages =
        Languages.Select(l => l.Code).Append("").ToHashSet();

    // Picker items: follow-system (localized) first, then the languages by native name.
    private static LangItem[] LanguageChoices() =>
        Languages.Prepend(new LangItem("", LocalizationService.Instance["Settings.FollowSystem"])).ToArray();

    private bool _saving;
    private readonly Func<Interop.Autostart.State?> _readStartup;
    private readonly Func<bool, bool, bool, Task<StartupResult>> _changeStartup;
    private int _startupReadVersion;
    private bool _closeApproved;
    private bool _closePromptOpen;
    private FormState? _savedForm;

    private sealed record FormState(
        string Hotkey, string CaptureHotkey, string SummonMode, string SummonTapKey,
        bool TapDouble, string DataFolder, string Language, string AbbrBlacklist, string AbbrPrefix,
        bool AbbrEnabled, bool RestoreClipboard, string Output, bool ClickToSend,
        string Placement, string Theme, bool Autostart, bool AutostartElevated, bool CheckUpdates);

    private FormState CurrentForm() => new(
        _hotkey.Trim(), _captureHotkey.Trim(), Choice(SummonModePanel), _summonTapKey,
        SummonTapDouble.IsChecked == true, DataFolder.Text.Trim(), (LangCombo.SelectedValue as string) ?? "",
        AbbrBlacklist.Text.Trim(), AbbrPrefixBox.Text.Trim(), AbbrEnabled.IsChecked == true,
        RestoreClipboard.IsChecked == true, Choice(OutputPanel), ClickToSend.IsChecked == true,
        Choice(PlacementPanel), Choice(ThemePanel), Autostart.IsChecked == true,
        AutostartElevated.IsChecked == true, CheckUpdates.IsChecked == true);

    private static string L(string key) => LocalizationService.Instance[key];

    private string _hotkey = "";
    private string _captureHotkey = "";
    private string _summonTapKey = "";
    private bool _capturingTap;
    private Border? _capBox;   // which hotkey box is currently capturing (null = none)
    private static string Choice(Panel panel) =>
        (string)panel.Children.OfType<RadioButton>().Single(rb => rb.IsChecked == true).Tag;

    private static void SelectChoice(Panel panel, string value) =>
        panel.Children.OfType<RadioButton>().Single(rb => Equals(rb.Tag, value)).IsChecked = true;

    public SettingsWindow() : this(App.InSmoke ? () => null : Interop.Autostart.TryReadState,
        Interop.Autostart.ApplyAsync) { }

    internal SettingsWindow(Func<Interop.Autostart.State?> readStartup,
        Func<bool, bool, bool, Task<StartupResult>> changeStartup)
    {
        _readStartup = readStartup;
        _changeStartup = changeStartup;
        InitializeComponent();
        // A screen reader's Invoke action starts the same capture as clicking the box.
        HotkeyBox.InvokeRequested += (_, _) => BeginCapture(HotkeyBox);
        SummonTapBox.InvokeRequested += (_, _) => StartTapCapture();
        CaptureBox.InvokeRequested += (_, _) => BeginCapture(CaptureBox);
        WindowTheming.UseDarkChrome(this);
        WindowTheming.ApplyFlowDirection(this);
        WindowTheming.PlaceOnActiveMonitor(this);   // shared with Manager: on the user's monitor, capped, on-screen

        var s = AppState.Current.Settings;
        ResetHotkey.ToolTip = Core.Settings.AppSettings.DefaultHotkey;
        _hotkey = s.Hotkey;
        HotkeyText.Text = HotkeyDisplay(_hotkey);
        _captureHotkey = s.CaptureHotkey;
        ShowCaptureHotkey();
        _summonTapKey = s.SummonTapKey;
        SummonTapText.Text = Core.Interop.ModifierTapKeys.VkOf(_summonTapKey) == null ? L("Settings.SetHotkey") : TapDisplay(_summonTapKey);
        SummonTapDouble.IsChecked = s.SummonTapDouble;
        SelectChoice(SummonModePanel, s.SummonMode == "tap" ? "tap" : "hotkey");
        DataFolder.Text = s.DataFolder;
        DataFolderPlaceholder.Text = Core.AppPaths.DefaultDataFolder;
        DataFolder.TextChanged += (_, _) => UpdateActivePath();
        LangCombo.ItemsSource = LanguageChoices();
        LangCombo.SelectedValue = KnownLanguages.Contains(s.Language) ? s.Language : "";   // "" selects "follow system"
        AbbrBlacklist.Text = s.AbbrBlacklist;
        void PreviewPrefix() => PrefixExample.Text = AbbrPrefixBox.Text.Trim() + "qm";
        AbbrPrefixBox.Text = s.AbbrPrefix;
        PreviewPrefix();
        AbbrPrefixBox.TextChanged += (_, _) => PreviewPrefix();
        AbbrEnabled.IsChecked = s.AbbrEnabled;
        RestoreClipboard.IsChecked = s.RestoreClipboard;
        ClickToSend.IsChecked = s.ClickToSend;
        ShowStartupState(null);
        CheckUpdates.IsChecked = s.CheckUpdates;
        // The marker controls the next launch. Data paths stay pinned for this session.
        PortableMode.IsChecked = Core.AppPaths.IsPortableAt(Core.AppPaths.ExeDir);
        VersionText.Text = LocalizationService.Instance["App.Name"] + " v" +
            (System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0");
        Title = $"{LocalizationService.Instance["App.Name"]} - {LocalizationService.Instance["Tray.Settings"]}";

        SelectChoice(OutputPanel, s.CopyToClipboardOnly ? "clip" : s.AutoSend ? "paste-enter" : "paste");
        SelectChoice(PlacementPanel, s.PanelPlacement is "caret" or "fixed" ? s.PanelPlacement : "window");
        SelectChoice(ThemePanel, s.Theme is ThemeService.Light or ThemeService.FollowSystem ? s.Theme : ThemeService.Dark);

        // Suspend the summon triggers while this window is open so pressing the current hotkey
        // (or tap key) reaches the capture boxes instead of firing the panel; the ref-counted
        // resume re-arms them once the last Settings window closes (OnSave re-arms via the same
        // path, held off until this window's close decrements the count). Suspend/resume are
        // strictly paired via _suspended: we resume iff THIS window actually suspended, so a
        // window constructed-but-never-shown (no OnSourceInitialized) can neither strand the
        // count nor spuriously decrement it.
        Closed += (_, _) =>
        {
            ++_startupReadVersion;
            if (_suspended) (Application.Current as App)?.ResumeSummonTriggers();
        };
        Closing += OnClosing;
        _savedForm = CurrentForm();
        Loaded += (_, _) => CheckAssignments();
        if (!App.InSmoke) _ = RefreshStartupStateAsync();
    }

    /// <summary>A settings change is not applied until Save (except the live theme preview), so a
    /// bare X must not silently discard it. Keep the Manager's Save/Don't-save/Cancel choice;
    /// discarding also reverts the preview so the UI matches the persisted theme.</summary>
    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (_backupBusy) { e.Cancel = true; return; }
        if (App.InSmoke || _saving || _closeApproved || _savedForm == null) return;
        if (CurrentForm() == _savedForm) return;

        // Always abort this close and ask afterwards. Prompting (or starting the async save)
        // inside Closing leaves the window in its closing state: a Cancel cannot be undone
        // cleanly and a save that calls Close() later throws "window is closing".
        e.Cancel = true;
        if (_closePromptOpen) return;
        _closePromptOpen = true;
        Dispatcher.BeginInvoke(new Action(AskToClose));
    }

    private void AskToClose()
    {
        _closePromptOpen = false;
        if (!IsVisible) return;

        bool? choice = AppDialog.ConfirmSaveDiscard(this, L("App.Name"), L("Manager.UnsavedConfirm"),
            L("Manager.Save"), L("Manager.DontSave"), L("Dialog.Cancel"));
        if (choice == null) return;
        if (choice == true) { OnSave(this, new RoutedEventArgs()); return; }
        ThemeService.Apply(AppState.Current.Settings.Theme);   // discard the live preview
        _closeApproved = true;
        Close();
    }

    private bool _suspended;   // this window incremented the summon-trigger ref-count

    protected override void OnSourceInitialized(System.EventArgs e)
    {
        base.OnSourceInitialized(e);
        // Show can coerce the preferred height against the conservative XAML fallback before
        // the monitor cap is known. Restore it after the shared placement handler sets that cap.
        if (!App.InSmoke) Height = Math.Min(620, MaxHeight);
        // Sizing/placement (cap to the work area so the docked Save button stays on-screen; the
        // card area scrolls instead) is handled by WindowTheming.PlaceOnActiveMonitor.
        (Application.Current as App)?.SuspendSummonTriggers();
        _suspended = true;
    }

    private static string HotkeyDisplay(string h) => string.IsNullOrWhiteSpace(h) ? "—" : h;

    /// <summary>Called by the tray pause toggle so an already-open window can't save a stale value back.</summary>
    public void SyncAbbrEnabled(bool on) => AbbrEnabled.IsChecked = on;

    internal async Task RefreshStartupStateAsync()
    {
        if (_saving) return;
        int version = ++_startupReadVersion;
        bool preserveDraft = HasStartupDraft;
        ShowStartupState(null, preserveDraft);
        StartupRefresh.IsEnabled = false;
        var status = await Task.Run(_readStartup);
        if (version != _startupReadVersion) return;
        ShowStartupState(status, preserveDraft);
        StartupRefresh.IsEnabled = true;
    }

    private bool HasStartupDraft
    {
        get
        {
            bool enabled = Autostart.IsChecked == true;
            bool elevated = enabled && AutostartElevated.IsChecked == true;
            return _savedForm is { } baseline &&
                (enabled != baseline.Autostart || elevated != baseline.AutostartElevated);
        }
    }

    internal void ShowStartupState(Interop.Autostart.State? status, bool preserveDraft = false)
    {
        if (!preserveDraft)
        {
            Autostart.IsChecked = status?.Enabled == true;
            AutostartElevated.IsChecked = status?.Elevated == true;
        }
        Autostart.IsEnabled = status is not null;
        StartupRepair.Visibility = status is { NeedsRepair: true } ? Visibility.Visible : Visibility.Collapsed;
        StartupRefresh.Visibility = status is null ? Visibility.Visible : Visibility.Collapsed;
        // Keep the last confirmed baseline while a draft is waiting for a successful readback.
        if (_savedForm is { } previous && (status is not null || !preserveDraft))
            _savedForm = previous with { Autostart = status?.Enabled == true, AutostartElevated = status?.Elevated == true };
        StartupRepair.IsEnabled = CanRepairStartup();
        SaveButton.IsEnabled = !_backupBusy && (Autostart.IsEnabled || !HasStartupDraft);
    }

    private async void OnRefreshStartup(object sender, RoutedEventArgs e)
    {
        if (StartupRefresh.IsEnabled && StartupRefresh.Visibility == Visibility.Visible)
            await RefreshStartupStateAsync();
    }

    // Repair reapplies the existing system mode. Save applies changes to the form.
    private bool CanRepairStartup() => !_saving && Autostart.IsEnabled &&
        StartupRepair.Visibility == Visibility.Visible && _savedForm is { Autostart: true } observed &&
        Autostart.IsChecked == true && (AutostartElevated.IsChecked == true) == observed.AutostartElevated;

    private void OnStartupSelectionChanged(object sender, RoutedEventArgs e)
    {
        if (StartupRepair is not null) StartupRepair.IsEnabled = CanRepairStartup();
    }

    private async void OnRepairStartup(object sender, RoutedEventArgs e)
    {
        if (!CanRepairStartup()) return;
        _saving = true;
        StartupRepair.IsEnabled = Autostart.IsEnabled = StartupRefresh.IsEnabled = SaveButton.IsEnabled = false;
        try
        {
            var result = await _changeStartup(true, AutostartElevated.IsChecked == true, true);
            if (result.Outcome is StartupOutcome.Failed or StartupOutcome.Uncertain)
            {
                if (result.Detail is { } detail) QuickText.Core.Log.Error("repair startup", new IOException(detail));
                AppDialog.Alert(this, L("App.Name"), L("Settings.AutostartFailed"));
            }
        }
        finally
        {
            _saving = false;
            StartupRefresh.IsEnabled = SaveButton.IsEnabled = true;
            StartupRepair.IsEnabled = CanRepairStartup();
        }
        await RefreshStartupStateAsync();
    }

    // Only a user click on the parent clears the nested choice. Reading Windows state fills both.
    private void OnAutostartChecked(object sender, RoutedEventArgs e)
    {
        if (Autostart.IsChecked != true) AutostartElevated.IsChecked = false;
    }

    /// <summary>Applied on click, not on Save: a theme is judged by looking at it, and every window
    /// repaints live. Save persists it; discarding changes restores the saved theme.</summary>
    private void OnThemeChecked(object sender, RoutedEventArgs e) =>
        ThemeService.Apply(Choice(ThemePanel));

    private void OnSummonModeChecked(object sender, RoutedEventArgs e)
    {
        bool tap = Choice(SummonModePanel) == "tap";
        HotkeyModePanel.Visibility = tap ? Visibility.Collapsed : Visibility.Visible;
        TapModePanel.Visibility = tap ? Visibility.Visible : Visibility.Collapsed;
        if (IsLoaded) CheckAssignments();
    }

    // ---------- hotkey capture (shared by the summon and capture boxes) ----------
    private (TextBlock Text, Action<string> Set) Target(Border box) =>
        box == HotkeyBox
            ? (HotkeyText, v => _hotkey = v)
            : (CaptureText, v => _captureHotkey = v);

    private void OnHotkeyBoxClick(object sender, MouseButtonEventArgs e)
    {
        BeginCapture(HotkeyBox);
        e.Handled = true;
    }

    internal void ShotsTap()
    {
        _summonTapKey = "RCtrl";
        SummonTapText.Text = TapDisplay(_summonTapKey);
        SelectChoice(SummonModePanel, "tap");
    }

    internal void ShotsCapturing(bool conflict = false)
    {
        ShotsComboMode();
        BeginCapture(CaptureBox);
        if (conflict) RecordShortcut(CaptureBox, _hotkey);
    }

    /// <summary>--shots only: keyboard focus lands where Tab would leave it, so the focus visual
    /// (or its absence) is on film — the one interaction state no static shot used to show.</summary>
    internal void ShotsFocusSave() => Keyboard.Focus(SaveButton);
    internal void ShotsFocusChip()
    {
        OutputTab.IsSelected = true;
        UpdateLayout();
        Keyboard.Focus((RadioButton)OutputPanel.Children[0]);
    }
    internal void ShotsFocusBox()
    {
        DataTab.IsSelected = true;
        UpdateLayout();
        Keyboard.Focus(DataFolder);
    }

    /// <summary>Keep the shortcut fixtures independent of the configured summon mode.</summary>
    internal void ShotsComboMode() =>
        ((System.Windows.Controls.RadioButton)SummonModePanel.Children[0]).IsChecked = true;

    /// <summary>--shots only: the elevated-autostart option in its ENABLED state. It is gated on the
    /// "start with Windows" checkbox, which is off on this machine, so without this no shot would
    /// show the enabled row at all.</summary>
    internal void ShotsElevatedAutostart()
    {
        GeneralTab.IsSelected = true;
        UpdateLayout();
        Autostart.IsEnabled = true;
        Autostart.IsChecked = true;      // reveals the sub-row and its hint, and enables both
        AutostartElevated.IsChecked = true;
        // The group is the last thing in the body, so in the longer languages it falls below the
        // fold at every height the matrix uses — without this the row and its wrapping hint get
        // filmed in the machine's language only. Scrolling to the hint leaves the checkbox above
        // it on screen as well.
        AutostartElevatedHint.BringIntoView();
    }

    internal void ShotsSection(int index)
    {
        SettingsTabs.SelectedIndex = index;
        if (DataTab.IsSelected)
        {
            ShowBackups([new LocalBackup(@"C:\QuickText\backups\qt-20261225-093000.zip", new DateTime(2026, 12, 25, 9, 30, 0), 387072)]);
            DataFolderPlaceholder.Text = @"C:\QuickText\Library";
        }
        UpdateLayout();
    }

    private void OnCaptureBoxClick(object sender, MouseButtonEventArgs e)
    {
        BeginCapture(CaptureBox);
        e.Handled = true;
    }

    private void ShowCaptureHotkey()
    {
        bool empty = string.IsNullOrWhiteSpace(_captureHotkey);
        CaptureText.Text = empty ? L("Settings.SetHotkey") : _captureHotkey;
        CaptureText.SetResourceReference(ForegroundProperty, empty ? "Brush.AbbrText" : "Brush.TextPrimary");
        ClearCaptureButton.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnClearCapture(object sender, RoutedEventArgs e)
    {
        EndCapture();
        _captureHotkey = "";
        ShowCaptureHotkey();
        CheckAssignments();
        CaptureBox.Focus();
    }

    private void BeginCapture(Border box)
    {
        EndCapture();
        ShortcutNotice.Visibility = Visibility.Collapsed;
        _capBox = box;
        Keyboard.Focus(box);
        Target(box).Text.Text = LocalizationService.Instance["Settings.HotkeyPrompt"];
        box.BorderBrush = (Brush)FindResource("Brush.Accent");
    }

    private void EndCapture()
    {
        if (_capBox is not { } box) return;
        if (box == CaptureBox) ShowCaptureHotkey();
        else HotkeyText.Text = HotkeyDisplay(_hotkey);
        box.SetResourceReference(Border.BorderBrushProperty, "Brush.InputBorder");
        _capBox = null;
    }

    private void OnHotkeyLostFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_capBox != null && ReferenceEquals(sender, _capBox)) EndCapture();
    }

    private void OnHotkeyKeyDown(object sender, KeyEventArgs e)
    {
        if (_capBox is null)
        {
            // Enter/Space on a focused-but-idle box = clicking it. The box is a custom focusable
            // Border, not a Button, so without this focus lands on it but no key starts capture.
            if (e.Key is Key.Enter or Key.Space && sender is Border idleBox) { BeginCapture(idleBox); e.Handled = true; }
            return;
        }
        if (!ReferenceEquals(sender, _capBox)) return;
        e.Handled = true;
        var box = _capBox;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.Escape) { EndCapture(); CheckAssignments(); return; }
        if (key is Key.Delete or Key.Back)
        {
            // The capture hotkey is optional — clearing it disables the feature. The SUMMON box is
            // the only keyboard entry in hotkey mode, so clearing it would silently lock the user
            // out; Delete there falls back to the default instead of empty.
            RecordShortcut(box, box == HotkeyBox ? Core.Settings.AppSettings.DefaultHotkey : "");
            return;
        }
        if (IsModifier(key)) { ShowModifiers(box); return; }
        var combo = BuildCombo(key, KeyToken(key), Keyboard.Modifiers, WinDown);
        if (combo == null)
        {
            WarnShortcut(box, KeyToken(key) == null ? string.Format(L("Msg.HotkeyInvalid"), key) : L("Settings.HotkeyHint"));
            return;
        }
        RecordShortcut(box, combo);
    }

    /// <summary>Maps the WPF key event onto the Core combo builder (which is what the unit test
    /// drives). The Win flag comes from the caller's GetKeyState poll, not Keyboard.Modifiers.</summary>
    internal static string? BuildCombo(Key key, string? token, ModifierKeys mods, bool winDown)
        => Core.Interop.HotkeyDefinition.BuildCombo(
            token,
            mods.HasFlag(ModifierKeys.Control),
            mods.HasFlag(ModifierKeys.Shift),
            mods.HasFlag(ModifierKeys.Alt),
            winDown,
            bareKeyOk: key is >= Key.F1 and <= Key.F24);

    // ---------- summon-by-tap capture (a LONE modifier, unlike the combo boxes above) ----------
    private void OnSummonTapClick(object sender, MouseButtonEventArgs e)
    {
        StartTapCapture();
        e.Handled = true;
    }

    private void StartTapCapture()
    {
        ShortcutNotice.Visibility = Visibility.Collapsed;
        _capturingTap = true;
        Keyboard.Focus(SummonTapBox);
        SummonTapText.Text = LocalizationService.Instance["Settings.HotkeyPrompt"];
        SummonTapBox.BorderBrush = (Brush)FindResource("Brush.Accent");
    }

    private void OnSummonTapKeyDown(object sender, KeyEventArgs e)
    {
        if (!_capturingTap)
        {
            // same fake-tab-stop fix as the combo boxes: Enter/Space starts the capture
            if (e.Key is Key.Enter or Key.Space) { StartTapCapture(); e.Handled = true; }
            return;
        }
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.Escape) { EndTapCapture(); CheckAssignments(); return; }
        if (key is Key.Delete or Key.Back)
        {
            _summonTapKey = "";
            EndTapCapture();
            SelectChoice(SummonModePanel, "hotkey");
            HotkeyBox.Focus();
            return;
        }
        if (ModifierName(key) is not { } name)
        {
            WarnShortcut(SummonTapBox, L("Settings.SummonTapHint"));
            return;
        }
        _summonTapKey = name;
        EndTapCapture();
        CheckAssignments();
    }

    private void OnSummonTapLostFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_capturingTap) EndTapCapture();
    }

    private void EndTapCapture()
    {
        _capturingTap = false;
        SummonTapText.Text = Core.Interop.ModifierTapKeys.VkOf(_summonTapKey) == null ? L("Settings.SetHotkey") : TapDisplay(_summonTapKey);
        SummonTapBox.SetResourceReference(Border.BorderBrushProperty, "Brush.InputBorder");
    }

    // Only left/right Ctrl/Shift — no OS side effect when tapped alone (Alt activates the menu
    // bar, Win opens Start, so both are excluded).
    private static string? ModifierName(Key k) => k switch
    {
        Key.LeftCtrl => "LCtrl", Key.RightCtrl => "RCtrl",
        Key.LeftShift => "LShift", Key.RightShift => "RShift",
        _ => null,
    };

    internal static string TapDisplay(string name) => name switch
    {
        "LCtrl" => "L-Ctrl", "RCtrl" => "R-Ctrl",
        "LShift" => "L-Shift", "RShift" => "R-Shift",
        _ => "—",
    };

    private static bool IsModifier(Key k) => k is Key.LeftCtrl or Key.RightCtrl
        or Key.LeftShift or Key.RightShift or Key.LeftAlt or Key.RightAlt
        or Key.LWin or Key.RWin or Key.System;

    private static string? KeyToken(Key k)
    {
        if (k >= Key.A && k <= Key.Z) return ((char)('A' + (k - Key.A))).ToString();
        if (k >= Key.D0 && k <= Key.D9) return ((char)('0' + (k - Key.D0))).ToString();
        if (k >= Key.NumPad0 && k <= Key.NumPad9) return ((char)('0' + (k - Key.NumPad0))).ToString();
        if (k >= Key.F1 && k <= Key.F24) return "F" + (k - Key.F1 + 1);
        return k switch
        {
            Key.Space => "Space",
            Key.Oem3 => "`",
            Key.Enter => "Enter",
            Key.Tab => "Tab",
            _ => null,
        };
    }

    private void OnBrowse(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFolderDialog();
        if (dlg.ShowDialog(this) == true) DataFolder.Text = dlg.FolderName;
    }

    // Toggle portable mode immediately (create/remove the marker beside the exe) rather than on
    // Save — the marker is a filesystem side effect, not a saved field, and it only takes hold on
    // the next startup. Click fires on user interaction only, so the ctor's IsChecked set is quiet.
    private void OnPortableToggle(object sender, RoutedEventArgs e)
    {
        var loc = LocalizationService.Instance;
        bool enable = PortableMode.IsChecked == true;
        if (!Core.AppPaths.SetPortable(enable))
        {
            PortableMode.IsChecked = Core.AppPaths.IsPortableAt(Core.AppPaths.ExeDir);
            AppDialog.Alert(this, loc["App.Name"], loc["Settings.PortableFailed"]);
            return;
        }
        AppDialog.Alert(this, loc["App.Name"], loc["Settings.PortableRestart"]);
    }

    // Check GitHub for a newer release right now (explicit user action, so it runs regardless of the
    // saved opt-in flag). The App shows the result as a tray balloon and downloads a newer build.
    private async void OnCheckUpdatesNow(object sender, RoutedEventArgs e)
    {
        CheckNowButton.IsEnabled = false;
        try
        {
            if (Application.Current is App app) await app.CheckForUpdatesAsync(manual: true);
        }
        finally { CheckNowButton.IsEnabled = true; }
    }

    private void OnOpenRepo(object sender, RoutedEventArgs e)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://github.com/rockbenben/QuickText") { UseShellExecute = true }); }
        catch { }
    }

    private async void OnSave(object sender, RoutedEventArgs e)
    {
        if (_saving || _backupBusy || (HasStartupDraft && !Autostart.IsEnabled)) return;
        if (!ValidateShortcutChanges()) return;
        _saving = true;
        SaveButton.IsEnabled = false;
        try
        {
            var s = System.Text.Json.JsonSerializer.Deserialize<Core.Settings.AppSettings>(
                System.Text.Json.JsonSerializer.Serialize(AppState.Current.Settings))!;
            // "tap" mode needs a VALID modifier to work; if the captured key isn't one recognized
            // (empty, an old-build name, a hand-edited value), save as "hotkey" so the mode shown next
            // time matches the trigger that actually fires. Same predicate the runtime arming uses, so
            // display and trigger can't disagree.
            var form = CurrentForm();
            s.SummonMode = Core.Interop.ModifierTapKeys.IsValidTap(form.SummonMode, form.SummonTapKey) ? "tap" : "hotkey";
            s.Hotkey = form.Hotkey;
            s.CaptureHotkey = form.CaptureHotkey;
            s.SummonTapKey = form.SummonTapKey;
            s.SummonTapDouble = form.TapDouble;
            s.DataFolder = form.DataFolder;
            s.Language = form.Language;
            s.AbbrBlacklist = form.AbbrBlacklist;
            s.AbbrPrefix = form.AbbrPrefix;
            s.AbbrEnabled = form.AbbrEnabled;
            s.RestoreClipboard = form.RestoreClipboard;
            // Older configs can have both flags set. Copy wins, and saving unrelated
            // settings must not rewrite that dormant preference.
            if (form.Output != "clip" || !s.CopyToClipboardOnly)
                s.AutoSend = form.Output == "paste-enter";
            s.ClickToSend = form.ClickToSend;
            s.CopyToClipboardOnly = form.Output == "clip";
            s.PanelPlacement = form.Placement;
            s.Theme = form.Theme;
            s.Autostart = form.Autostart;
            s.AutostartElevated = s.Autostart && form.AutostartElevated;
            s.CheckUpdates = form.CheckUpdates;
            if (HasStartupDraft)
            {
                ++_startupReadVersion;
                var result = !s.AutostartElevated || ElevatedStartup.IsAdministratorAccount()
                    ? await _changeStartup(s.Autostart, s.AutostartElevated, false)
                    : new StartupResult(StartupOutcome.Failed, Failure: StartupFailure.AccountMismatch);
                if (result.Outcome is not (StartupOutcome.Applied or StartupOutcome.Unchanged))
                {
                    if (result.Outcome != StartupOutcome.Cancelled)
                    {
                        if (result.Detail is { } detail) QuickText.Core.Log.Error("startup settings", new IOException(detail));
                        AppDialog.Alert(this, L("App.Name"), L(result.Failure == StartupFailure.AccountMismatch
                            ? "Settings.AutostartElevatedHint" : "Settings.AutostartFailed"));
                    }
                    var observed = await Task.Run(_readStartup);
                    s.Autostart = observed?.Enabled ?? AppState.Current.Settings.Autostart;
                    s.AutostartElevated = observed?.Elevated ?? AppState.Current.Settings.AutostartElevated;
                }
            }
            else
            {
                s.Autostart = AppState.Current.Settings.Autostart;
                s.AutostartElevated = AppState.Current.Settings.AutostartElevated;
            }

            await AppState.Current.SaveSettingsAsync(s);
            _savedForm = CurrentForm();

            // Guard: only apply a known culture (SetCulture throws on bad input).
            if (KnownLanguages.Contains(s.Language))
            {
                try { LocalizationService.Instance.SetCulture(s.Language); }
                catch (CultureNotFoundException) { /* keep current culture */ }
            }

            // Apply hotkey / data folder / abbreviation changes immediately — no restart. The summon
            // triggers stay suspended until this window's Close decrements the ref-count and re-arms
            // them, so Close MUST run even if the apply throws — otherwise the window stays open, the
            // ref-count never drops, and the global hotkey + tap-summon stay dead for the session.
            try
            {
                if (Application.Current is App app) await app.ReapplySettingsAsync();
            }
            finally
            {
                if (IsVisible) Close();
            }
        }
        catch (Exception ex)
        {
            _saving = false;
            SaveButton.IsEnabled = true;
            AppDialog.Alert(this, L("App.Name"), ex.Message);
        }
    }
}
