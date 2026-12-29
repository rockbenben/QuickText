using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using QuickText.Core.Models;
using QuickText.Core.Persistence;

namespace QuickText.App.Ui;

public partial class SettingsWindow
{
    private const string ZipFilter = "ZIP (*.zip)|*.zip";
    private bool _backupBusy;

    internal sealed record LocalBackup(string Path, DateTime Modified, long Bytes)
    {
        public override string ToString() => $"{Modified:yyyy-MM-dd  HH:mm:ss}   ·   " +
            (Bytes >= 1048576 ? $"{Bytes / 1048576d:0.##} MB" : $"{Math.Ceiling(Bytes / 1024d)} KB");
    }

    private static string Counts(IReadOnlyList<Category> categories) =>
        string.Format(L("Backup.Counts"), categories.Count, categories.Sum(c => c.Snippets.Count),
            categories.Sum(c => c.Snippets.Count(s => s.IsImage)));

    private void UpdateActivePath()
    {
        var state = AppState.Current;
        var current = state.Store.Root;
        LibraryCounts.ToolTip = current;
        ActivePath.Text = string.Format(L("Backup.Active"), current);
        ActivePath.Visibility = DataFolder.Text.Trim() == state.Settings.DataFolder?.Trim()
            ? Visibility.Collapsed : Visibility.Visible;
    }

    private async void OnDataLoaded(object sender, RoutedEventArgs e)
    {
        UpdateActivePath();
        LibraryCounts.Text = Counts(AppState.Current.Categories);
        if (!App.InSmoke) await RefreshBackupsAsync();
    }

    internal static LocalBackup[] ReadBackups(string directory)
    {
        try
        {
            return new DirectoryInfo(directory).EnumerateFiles("qt-*.zip")
                .OrderByDescending(f => f.LastWriteTimeUtc)
                .ThenByDescending(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .Select(f => new LocalBackup(f.FullName, f.LastWriteTime, f.Length)).ToArray();
        }
        catch (DirectoryNotFoundException) { return []; }
    }

    private int _backupListVersion;

    internal async Task RefreshBackupsAsync()
    {
        int version = ++_backupListVersion;
        try
        {
            var backups = await Task.Run(() => ReadBackups(AppState.BackupDir));
            if (version == _backupListVersion) ShowBackups(backups);
        }
        catch (Exception ex)
        {
            if (version != _backupListVersion) return;
            ShowBackups([]);
            NoBackups.Text = ex.Message;
        }
    }

    internal void ShowBackups(LocalBackup[] backups)
    {
        Backups.ItemsSource = backups;
        Backups.SelectedIndex = backups.Length > 0 ? 0 : -1;
        RestoreRow.Visibility = backups.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        NoBackups.Visibility = backups.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        NoBackups.Text = L("Backup.None");
    }

    private void OnOpenFolder(object sender, RoutedEventArgs e)
    {
        var typed = DataFolder.Text.Trim();
        OpenDirectory(typed.Length == 0 ? Core.AppPaths.DefaultDataFolder : typed);
    }

    private void OnOpenBackups(object sender, RoutedEventArgs e) => OpenDirectory(AppState.BackupDir, create: true);

    private void OpenDirectory(string folder, bool create = false)
    {
        try
        {
            if (create) Directory.CreateDirectory(folder);
            if (!Directory.Exists(folder)) throw new DirectoryNotFoundException(folder);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Path.GetFullPath(folder))
                { UseShellExecute = true });
        }
        catch (Exception ex) { AppDialog.Alert(this, L("App.Name"), ex.Message); }
    }

    private void SetBackupBusy(bool busy)
    {
        _backupBusy = busy;
        BackupProgress.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        SettingsTabs.IsEnabled = !busy;
        SaveButton.IsEnabled = !busy && (Autostart.IsEnabled || !HasStartupDraft);
    }

    private async void OnExportBackup(object sender, RoutedEventArgs e)
    {
        if (_saving || _backupBusy) return;
        var dlg = new Microsoft.Win32.SaveFileDialog
        {
            Title = L("Settings.ExportBackup"), Filter = ZipFilter, DefaultExt = ".zip",
            FileName = $"QuickText-backup-{DateTime.Now:yyyyMMdd-HHmm}.zip",
        };
        if (dlg.ShowDialog(this) != true) return;
        SetBackupBusy(true);
        try
        {
            var root = AppState.Current.Store.Root;
            string file = dlg.FileName;
            await Task.Run(() => LibraryBackup.Export(root, file));
            AppDialog.Alert(this, L("Settings.ExportBackup"), $"{L("Msg.Exported")}\n\n{file}");
        }
        catch (Exception ex) { AppDialog.Alert(this, L("Settings.ExportBackup"), ex.Message); }
        finally { SetBackupBusy(false); }
    }

    private async void OnImportBackup(object sender, RoutedEventArgs e)
    {
        if (_saving || _backupBusy) return;
        var dlg = new Microsoft.Win32.OpenFileDialog { Title = L("Settings.ImportBackup"), Filter = ZipFilter };
        if (dlg.ShowDialog(this) == true) await RestoreArchiveAsync(dlg.FileName);
    }

    private async void OnRestoreLocal(object sender, RoutedEventArgs e)
    {
        if (Backups.SelectedItem is LocalBackup selected) await RestoreArchiveAsync(selected.Path);
    }

    internal static void SetupRestore(AppDialog dialog, string archive, string target, IReadOnlyList<Category> categories)
    {
        dialog.Title = L("Backup.Restore");
        dialog.Width = 490;
        dialog.InputBox.Visibility = Visibility.Collapsed;
        dialog.OkButton.Style = (Style)dialog.FindResource("DarkButtonDanger");
        dialog.OkButton.Content = L("Backup.Overwrite");
        dialog.OkButton.IsDefault = false;
        dialog.CancelButton.Content = L("Dialog.Cancel");
        dialog.CancelButton.IsDefault = true;
        var text = dialog.MessageText.Inlines;
        text.Add(new Bold(new Run(L("Msg.ImportConfirm"))));
        text.Add(new Run("\n\n" + Counts(categories)) { Foreground = (Brush)dialog.FindResource("Brush.AbbrText") });
        text.Add(new Run("\n" + archive) { FlowDirection = FlowDirection.LeftToRight });
        text.Add(new Run("\n\n" + string.Format(L("Backup.Active"), target)));
        // A TextBlock built from styled runs can expose an empty Text property to UIA.
        System.Windows.Automation.AutomationProperties.SetName(dialog.MessageText,
            new TextRange(dialog.MessageText.ContentStart, dialog.MessageText.ContentEnd).Text);
    }

    internal async Task RestoreArchiveAsync(string archive)
    {
        if (_saving || _backupBusy) return;
        SetBackupBusy(true);
        var state = AppState.Current;
        string target = state.Store.Root;
        string tmp = Path.Combine(Path.GetTempPath(), "QuickText-import-" + Guid.NewGuid().ToString("N"));
        try
        {
            // Preview and restore the same extracted files, even if the ZIP changes during confirmation.
            var categories = await Task.Run(() =>
            {
                ZipFile.ExtractToDirectory(archive, tmp);
                return new Store(tmp).ReadValidatedBackup();
            });
            var confirm = new AppDialog { Owner = this };
            SetupRestore(confirm, archive, target, categories);
            if (confirm.ShowDialog() != true) return;

            // An open manager can still veto closing when it has an unsaved draft.
            var manager = Application.Current.Windows.OfType<ManagerWindow>().FirstOrDefault();
            if (manager != null)
            {
                manager.Close();
                if (manager.IsVisible) return;
            }
            if (!string.Equals(target, state.Store.Root, StringComparison.OrdinalIgnoreCase))
            {
                AppDialog.Alert(this, L("App.Name"), L("Manager.StaleNotice"));
                return;
            }
            await state.ImportLibraryAsync(tmp);
            LibraryCounts.Text = Counts(state.Categories);
            AppDialog.Alert(this, L("Backup.Restore"), $"{L("Msg.Imported")}\n{LibraryCounts.Text}");
        }
        catch (InvalidDataException) { AppDialog.Alert(this, L("App.Name"), L("Msg.ImportInvalid")); }
        catch (Exception ex)
        {
            state.MarkSelfWrite(0);
            AppDialog.Alert(this, L("Backup.Restore"), ex.Message);
        }
        finally
        {
            SetBackupBusy(false);
            try { if (Directory.Exists(tmp)) Directory.Delete(tmp, recursive: true); }
            catch (Exception ex) { Core.Log.Error("clean up backup preview", ex); }
        }
    }
}
