using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using QuickText.App.Interop;
using QuickText.Core.Interop;

namespace QuickText.App.Ui;

public partial class SettingsWindow
{
    // WPF does not include the Windows key in Keyboard.Modifiers.
    private static bool WinDown => (NativeMethods.GetKeyState(0x5B) & 0x8000) != 0
                                || (NativeMethods.GetKeyState(0x5C) & 0x8000) != 0;

    private void OnHotkeyKeyUp(object sender, KeyEventArgs e)
    {
        if (_capBox != null && sender == _capBox && IsModifier(e.Key == Key.System ? e.SystemKey : e.Key))
            ShowModifiers(_capBox);
    }

    private void ShowModifiers(Border box)
    {
        Target(box).Text.Text = BuildCombo(Key.None, "…", Keyboard.Modifiers, WinDown) ?? L("Settings.HotkeyPrompt");
    }

    private void OnResetHotkey(object sender, RoutedEventArgs e)
    {
        BeginCapture(HotkeyBox);
        RecordShortcut(HotkeyBox, Core.Settings.AppSettings.DefaultHotkey);
    }

    private bool TapActive => ModifierTapKeys.IsValidTap(Choice(SummonModePanel), _summonTapKey);

    private static HotkeyDefinition? ParseShortcut(string text)
    {
        try { return HotkeyDefinition.Parse(text); }
        catch (FormatException) { return null; }
    }

    internal Func<HotkeyDefinition, bool>? RegistrationCheck { get; init; }

    // Settings suspends both runtime registrations. Release the test registration immediately.
    // The real registration on close still reports races with other applications.
    private bool Available(HotkeyDefinition definition)
    {
        if (RegistrationCheck != null) return RegistrationCheck(definition);
        if (App.InSmoke || Application.Current is not App || !_suspended) return true;
        using var probe = new GlobalHotkey(new WindowInteropHelper(this).Handle, definition, GlobalHotkey.DefaultId + 2);
        return probe.TryRegister(out _);
    }

    private static string ShortcutName(Border box) => AutomationProperties.GetName(box);

    private void WarnShortcut(Border box, string message, Border? edit = null)
    {
        ShortcutMessage.Text = message;
        ShortcutNotice.Visibility = Visibility.Visible;
        if (box == _capBox || (box == SummonTapBox && _capturingTap))
            box.SetResourceReference(Border.BorderBrushProperty, "Brush.Amber");
        EditShortcut.Visibility = edit == null ? Visibility.Collapsed : Visibility.Visible;
        EditShortcut.Tag = edit;
        if (edit != null)
        {
            EditShortcutLabel.Text = string.Format(L("Settings.ChangeHotkey"), ShortcutName(edit));
            AutomationProperties.SetName(EditShortcut, EditShortcutLabel.Text);
        }
        if (SummonTab.IsSelected)
        {
            ShortcutNotice.UpdateLayout();
            ShortcutNotice.BringIntoView();
        }
    }

    private void OnEditShortcut(object sender, RoutedEventArgs e)
    {
        if (EditShortcut.Tag is not Border box) return;
        if (box == HotkeyBox) SelectChoice(SummonModePanel, "hotkey");
        box.BringIntoView();
        BeginCapture(box);
    }

    private bool CheckShortcut(Border box, string combo)
    {
        if (box == CaptureBox && string.IsNullOrWhiteSpace(combo)) return true;
        var definition = ParseShortcut(combo);
        var other = box == HotkeyBox ? CaptureBox : HotkeyBox;
        var otherKey = other == HotkeyBox ? _hotkey : _captureHotkey;
        var existing = string.IsNullOrWhiteSpace(otherKey) ? null : ParseShortcut(otherKey);
        if (definition == null)
        {
            WarnShortcut(box, string.Format(L("Msg.HotkeyInvalid"), combo), box);
            return false;
        }
        if (!TapActive && existing?.Vk == definition.Vk && existing.Modifiers == definition.Modifiers)
        {
            WarnShortcut(box, string.Format(L("Settings.HotkeyUsedBy"), combo, ShortcutName(other)), other);
            return false;
        }
        if (!Available(definition))
        {
            WarnShortcut(box, $"{ShortcutName(box)} · {string.Format(L("Msg.HotkeyTaken"), combo)}", box);
            return false;
        }
        return true;
    }

    private void RecordShortcut(Border box, string combo)
    {
        if (!CheckShortcut(box, combo)) return;
        Target(box).Set(combo);
        EndCapture();
        ShortcutNotice.Visibility = Visibility.Collapsed;
        if (box == HotkeyBox) CheckShortcut(CaptureBox, _captureHotkey);
        else if (!TapActive) CheckShortcut(HotkeyBox, _hotkey);
    }

    private bool CheckAssignments()
    {
        ShortcutNotice.Visibility = Visibility.Collapsed;
        if (!TapActive && !CheckShortcut(HotkeyBox, _hotkey)) return false;
        return CheckShortcut(CaptureBox, _captureHotkey);
    }

    private bool ValidateShortcutChanges()
    {
        var form = CurrentForm();
        if (_savedForm is { } saved && saved.Hotkey == form.Hotkey && saved.CaptureHotkey == form.CaptureHotkey &&
            saved.SummonMode == form.SummonMode && saved.SummonTapKey == form.SummonTapKey) return true;
        if (CheckAssignments()) return true;
        SummonTab.IsSelected = true;
        ShortcutNotice.BringIntoView();
        EditShortcut.Focus();
        return false;
    }
}
