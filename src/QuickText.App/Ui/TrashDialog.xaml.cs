using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using QuickText.Core.Localization;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

/// <summary>Soft-deleted snippets: restore to their original category, delete for good, or empty all.</summary>
public partial class TrashDialog : Window
{
    private sealed class Row
    {
        public TrashEntry Entry { get; init; } = null!;
        public string Name => Entry.Snippet.Name;
        public string Detail { get; init; } = "";
        public string Preview { get; init; } = "";   // first line of the body ("[图片]" for images)
        public string Tip { get; init; } = "";       // tooltip: body head, for a fuller look
    }

    private static (string Preview, string Tip) PreviewOf(Snippet sn)
    {
        if (sn.IsImage) return ("🖼", "🖼");
        var body = sn.Body ?? "";
        int nl = body.IndexOfAny(new[] { '\r', '\n' });
        var first = (nl >= 0 ? body[..nl] : body).Trim();
        if (first.Length > 80) first = first[..80] + "…";
        var tip = body.Length <= 500 ? body : body[..500] + " …";
        return (first, tip);
    }

    private List<TrashEntry> _trash = new();
    private readonly string _libraryRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppState.Current.Store.Root));

    public TrashDialog()
    {
        InitializeComponent();
        WindowTheming.UseDarkChrome(this);
        WindowTheming.CapHeightToMonitor(this);
        WindowTheming.ApplyFlowDirection(this);
        var loc = LocalizationService.Instance;
        Title = TitleText.Text = loc["Manager.Trash"];
        HintText.Text = string.Format(loc["Trash.Hint"], Core.Persistence.Store.TrashRetentionDays);
        RestoreButton.Content = loc["Trash.Restore"];
        DeleteButton.Content = loc["Trash.DeleteForever"];
        EmptyButton.Content = loc["Trash.Empty"];
        CloseButton.Content = loc["Trash.Close"];
        EmptyText.Text = loc["Trash.EmptyState"];
        Reload();
    }

    private void Reload()
    {
        var state = AppState.Current;
        state.MarkSelfWrite();   // LoadTrash may purge expired entries and write back
        _trash = state.Store.LoadTrash();
        Items.ItemsSource = RowsOf(_trash);
        bool empty = _trash.Count == 0;
        EmptyText.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        RestoreButton.IsEnabled = DeleteButton.IsEnabled = EmptyButton.IsEnabled = !empty;
        // Restore/Delete act on SelectedEntries. Without a default selection the first row is
        // not selected, so those enabled buttons silently did nothing until the row was clicked.
        if (!empty) Items.SelectedIndex = 0;
    }

    private static List<Row> RowsOf(List<TrashEntry> entries) => entries
        .OrderByDescending(t => t.DeletedAt)
        .Select(t =>
        {
            var (preview, tip) = PreviewOf(t.Snippet);
            return new Row
            {
                Entry = t,
                Detail = $"{t.Category} · {t.DeletedAt.ToLocalTime():yyyy-MM-dd HH:mm}",
                Preview = preview,
                Tip = tip,
            };
        })
        .ToList();

    /// <summary>--shots only: render the populated dialog without touching the store — the
    /// enabled/disabled contrast of the button row is the whole point of the fixture.</summary>
    internal void ShotsPopulate()
    {
        var now = DateTimeOffset.Now;
        _trash = new()
        {
            new TrashEntry { Category = "常用", DeletedAt = now.AddHours(-3),
                Snippet = new Snippet { Name = "欢迎语", Body = "你好 {姓名}，\n感谢来信。" } },
            new TrashEntry { Category = "签名", DeletedAt = now.AddDays(-2),
                Snippet = new Snippet { Name = "名片图", ImagePath = "gone.png" } },   // IsImage is computed; the row only shows the 🖼 marker, never loads the file
            new TrashEntry { Category = "很长的分类名字用来检查折行与截断", DeletedAt = now.AddDays(-9),
                Snippet = new Snippet { Name = "长文本", Body = new string('字', 60) + "\n" + new string('字', 60) } },
        };
        Items.ItemsSource = RowsOf(_trash);
        EmptyText.Visibility = Visibility.Collapsed;
        RestoreButton.IsEnabled = DeleteButton.IsEnabled = EmptyButton.IsEnabled = true;
        // Mirror Reload(): the real dialog selects the first row, so the primary action is
        // immediately usable. The fixture must render the same state.
        Items.SelectedIndex = 0;
    }

    private List<TrashEntry> SelectedEntries() =>
        Items.SelectedItems.Cast<Row>().Select(r => r.Entry).ToList();

    private bool EnsureCanWrite()
    {
        var state = AppState.Current;
        string? message = state.IsLibraryBusy ? "Manager.SaveFailed" :
            !string.Equals(_libraryRoot, Path.TrimEndingDirectorySeparator(Path.GetFullPath(state.Store.Root)),
                StringComparison.OrdinalIgnoreCase) ? "Manager.StaleNotice" : null;
        if (message == null) return true;
        var loc = LocalizationService.Instance;
        AppDialog.Alert(this, loc["App.Name"], loc[message]);
        return false;
    }

    private void OnRestore(object s, RoutedEventArgs e)
    {
        var selected = SelectedEntries();
        if (selected.Count == 0) return;
        if (!EnsureCanWrite()) return;
        var state = AppState.Current;
        var trash = state.Store.LoadTrash();
        var selectedKeys = selected.Select(t => (t.Snippet.Id, t.DeletedAt)).ToHashSet();
        selected = trash.Where(t => selectedKeys.Contains((t.Snippet.Id, t.DeletedAt))).ToList();
        var cats = state.Store.LoadAll(strict: true);
        // A crash mid-delete can leave a snippet in both the library and the trash; restoring
        // such an entry must not create a duplicate Id — just drop the trash copy.
        var existingIds = new HashSet<string>(cats.SelectMany(c => c.Snippets).Select(s => s.Id));

        foreach (var group in selected.GroupBy(t => t.Category))
        {
            var toAdd = group.Where(t => existingIds.Add(t.Snippet.Id)).ToList();
            if (toAdd.Count == 0) continue;
            var cat = cats.FirstOrDefault(c => c.Name == group.Key);
            if (cat == null)
            {
                // Original category is gone — recreate it so the snippet lands where it lived.
                cat = new Category { Name = group.Key.Length > 0 ? group.Key : LocalizationService.Instance["Manager.Categories"] };
                cats.Add(cat);
            }
            foreach (var t in toAdd) cat.Snippets.Add(t.Snippet);
            state.MarkSelfWrite();
            state.Store.SaveCategory(cat);
        }

        var remaining = trash.Where(t => !selected.Contains(t)).ToList();
        state.MarkSelfWrite();
        state.Store.SaveTrash(remaining);
        // The owning Manager is modal/disabled and reloads when this dialog closes; notifying it
        // here would make it refresh (or prompt about a conflict) behind an open modal.
        state.ReloadData(notify: false);
        Reload();
    }

    private void OnDeleteForever(object s, RoutedEventArgs e)
    {
        var selected = SelectedEntries();
        if (selected.Count == 0) return;
        PurgeEntries(selected);
    }

    private void OnEmptyTrash(object s, RoutedEventArgs e)
    {
        if (_trash.Count == 0) return;
        var loc = LocalizationService.Instance;
        if (!AppDialog.Confirm(this, loc["App.Name"], loc["Trash.EmptyConfirm"], loc["Trash.Empty"])) return;
        PurgeEntries(_trash.ToList());
    }

    private void PurgeEntries(List<TrashEntry> entries)
    {
        if (!EnsureCanWrite()) return;
        var state = AppState.Current;
        // Sync may have added entries while the dialog was open. Remove only the rows selected
        // from this view, preserving the latest metadata for everything else.
        var keys = entries.Select(t => (t.Snippet.Id, t.DeletedAt)).ToHashSet();
        var current = state.Store.LoadTrash();
        var remaining = current.Where(t => !keys.Contains((t.Snippet.Id, t.DeletedAt))).ToList();
        state.MarkSelfWrite();
        // Trash metadata first: if this write fails, nothing has been deleted yet.
        state.Store.SaveTrash(remaining);
        _trash = remaining;
        foreach (var t in entries)
            if (t.Snippet.IsImage) state.Store.DeleteUnreferencedImage(t.Snippet.ImagePath);
        Reload();
    }

    private void OnClose(object s, RoutedEventArgs e) => Close();
}
