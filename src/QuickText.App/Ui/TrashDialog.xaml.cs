using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuickText.Core.Localization;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

/// <summary>Soft-deleted snippets: restore to their original category, delete for good, or empty all.</summary>
public partial class TrashDialog : Window
{
    private sealed class Row
    {
        public TrashEntry Entry { get; init; } = null!;
        public string Name => Entry.Snippet.Name ?? "";
        public string Detail { get; init; } = "";
        public string Preview { get; init; } = "";
        public string Abbr { get; init; } = "";

        public bool Matches(string query) =>
            Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            Abbr.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (Entry.Category ?? "").Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (Entry.Snippet.Body ?? "").Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private static string L(string key) => LocalizationService.Instance[key];
    private List<Row> _rows = new();
    private bool _previewOpen;
    private int _previewGeneration;
    private bool Narrow => ActualWidth < 640;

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
        SearchHint.Text = L("Trash.Search");
        Highlight.Attach(PreviewText);
        PreviewText.SelectionChanged += (_, _) => Highlight.Update([], PreviewText.SelectionLength > 0);
        PreviewText.SizeChanged += (_, _) => Highlight.InvalidateVisual();
        PreviewText.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler((_, _) => Highlight.InvalidateVisual()));
        Query.TextChanged += (_, _) => Filter();
        Items.SelectionChanged += (_, _) => UpdatePreview();
        SizeChanged += (_, _) =>
        {
            bool wasVisible = PreviewCard.IsVisible;
            ArrangeCards();
            if (!wasVisible && PreviewCard.IsVisible) UpdatePreview();
        };
        Loaded += (_, _) =>
        {
            UpdatePreview();
            if (SearchBar.IsVisible) Query.Focus();
        };
        Reload();
    }

    private void Reload()
    {
        var state = AppState.Current;
        state.MarkSelfWrite();   // LoadTrash may purge expired entries and write back
        _trash = state.Store.LoadTrash();
        ShowEntries();
    }

    private HashSet<(string Id, DateTimeOffset DeletedAt)>? _review;
    internal bool RestoreAttempted { get; private set; }

    internal void ReviewBatch(DateTimeOffset deletedAt, IEnumerable<string> ids)
    {
        _review = ids.Select(id => (id, deletedAt)).ToHashSet();
        Title = TitleText.Text = L("Trash.Restore") + "  ·  " + L("Trash.Destinations");
        ShowEntries();
        Items.SelectAll();
    }

    private void ShowEntries()
    {
        var entries = _trash.Where(t => _review == null || _review.Contains((t.Snippet.Id, t.DeletedAt)));
        _rows = entries.OrderByDescending(t => t.DeletedAt).Select(t =>
        {
            var sn = t.Snippet;
            var head = Core.SnippetNaming.Ellipsize(sn.Body ?? "", 90, "…");
            int nl = head.IndexOfAny(new[] { '\r', '\n' });
            return new Row
            {
                Entry = t,
                Detail = $"{t.Category} · {t.DeletedAt.ToLocalTime():yyyy-MM-dd HH:mm}",
                Preview = sn.IsImage ? L("Manager.ImageSection") : (nl < 0 ? head : head[..nl]).Trim(),
                Abbr = string.IsNullOrEmpty(sn.Abbr) ? "" : AppState.Current.Settings.AbbrPrefix + sn.Abbr,
            };
        }).ToList();
        Filter();
    }

    private void Filter()
    {
        Feedback.Text = "";
        _previewOpen = false;
        string query = Query.Text.Trim();
        var filtered = query.Length == 0 ? _rows : _rows.Where(r => r.Matches(query)).ToList();
        bool empty = _rows.Count == 0;
        SearchBar.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
        EmptyButton.Visibility = _review == null && !empty && Query.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        ClearQuery.Visibility = Query.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        SearchHint.Visibility = Query.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        Count.Text = query.Length == 0 ? $"{_rows.Count}" : $"{filtered.Count} / {_rows.Count}";
        EmptyCard.Visibility = filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Text = empty ? L("Trash.EmptyState") : string.Format(L("Search.NoMatch"), Core.SnippetNaming.Ellipsize(query, 48, "…"));
        RestoreButton.Visibility = DeleteButton.Visibility = filtered.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        if (_review != null) DeleteButton.Visibility = Visibility.Collapsed;
        // Rebuild the selection so a filtered-out row can never join a batch action.
        Items.UnselectAll();
        Items.ItemsSource = filtered;
        if (filtered.Count > 0)
        {
            Items.SelectedIndex = 0;
            Items.ScrollIntoView(filtered[0]);
        }
        ArrangeCards();
    }

    private void ArrangeCards()
    {
        bool any = Items.Items.Count > 0;
        bool split = !Narrow && Items.SelectedIndex >= 0;
        bool previewOnly = Narrow && _previewOpen && Items.SelectedIndex >= 0;
        HintText.Visibility = ActualHeight >= 375 ? Visibility.Visible : Visibility.Collapsed;
        TitleText.ToolTip = HintText.Text;
        ToggleView.Visibility = Narrow && any ? Visibility.Visible : Visibility.Collapsed;
        ToggleView.IsEnabled = Items.SelectedIndex >= 0;
        ToggleView.Content = L(previewOnly ? "Trash.List" : "Trash.Preview");
        ListCard.Visibility = any && !previewOnly ? Visibility.Visible : Visibility.Collapsed;
        PreviewCard.Visibility = split || previewOnly ? Visibility.Visible : Visibility.Collapsed;
        Grid.SetColumnSpan(ListCard, split ? 1 : 2);
        Grid.SetColumn(PreviewCard, split ? 1 : 0);
        Grid.SetColumnSpan(PreviewCard, split ? 1 : 2);
        PreviewCard.Margin = split ? new Thickness(10, 0, 0, 0) : new Thickness();
    }

    private async void UpdatePreview()
    {
        int generation = ++_previewGeneration;
        int count = Items.SelectedItems.Count;
        RestoreButton.IsEnabled = DeleteButton.IsEnabled = count > 0;
        RestoreButton.Content = count > 1 ? $"{L("Trash.Restore")} ({count})" : L("Trash.Restore");
        PreviewImage.Source = null;
        PreviewImage.Visibility = Visibility.Collapsed;
        TextFrame.Visibility = Visibility.Visible;
        PreviewText.Text = "";
        ArrangeCards();
        if (Items.SelectedItem is not Row row || !PreviewCard.IsVisible) return;
        var entry = row.Entry;
        var sn = entry.Snippet;
        PreviewTitle.Text = count == 1 ? sn.Name : string.Format(L("Trash.Selected"), count);
        Destination.Text = count == 1 ? string.Format(L("Trash.Destination"), OriginalCategory(entry)) : L("Trash.Destinations");
        if (count > 1)
        {
            ShowBody(string.Join("\n", SelectedEntries().Select(t => $"{t.Snippet.Name}  →  {OriginalCategory(t)}")));
            return;
        }
        if (!sn.IsImage)
        {
            ShowBody(sn.Body ?? "");
            return;
        }
        PreviewText.Text = "…";
        var image = _sampleImage != null && sn.ImagePath == "gone.png" ? _sampleImage :
            await ImageLoader.LoadAsync(sn.ImagePath, 960);
        if (generation != _previewGeneration) return;
        if (image == null) { ShowBody(L("Image.Error")); return; }
        TextFrame.Visibility = Visibility.Collapsed;
        PreviewImage.Source = image;
        PreviewImage.Visibility = Visibility.Visible;
    }

    private static string OriginalCategory(TrashEntry entry) =>
        string.IsNullOrEmpty(entry.Category) ? L("Manager.Categories") : entry.Category;

    private void ShowBody(string body)
    {
        TextFrame.FlowDirection = Core.BidiText.IsRightToLeft(body) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        PreviewText.Text = body;
        PreviewText.ScrollToHome();
        string query = Query.Text.Trim();
        int match = query.Length == 0 ? -1 : body.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        if (match < 0) return;
        PreviewText.Select(match, query.Length);
        int generation = _previewGeneration;
        PreviewText.Dispatcher.BeginInvoke(new Action(() =>
        {
            if (!PreviewText.IsVisible || generation != _previewGeneration) return;
            int line = PreviewText.GetLineIndexFromCharacterIndex(match);
            if (line >= 0) PreviewText.ScrollToLine(line);
        }), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void OnToggleView(object sender, RoutedEventArgs e)
    {
        _previewOpen = !_previewOpen;
        ArrangeCards();
        if (_previewOpen) UpdatePreview();
    }

    private void OnClear(object sender, RoutedEventArgs e)
    {
        Query.Clear();
        Query.Focus();
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control && SearchBar.IsVisible)
        {
            Query.Focus();
            Query.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && Narrow && _previewOpen)
        {
            OnToggleView(this, e);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && Query.Text.Length > 0 && SearchBar.IsVisible)
        {
            OnClear(this, e);
            e.Handled = true;
        }
        else if (e.Key == Key.Down && Query.IsKeyboardFocusWithin && Items.SelectedItem != null && Items.IsVisible)
        {
            if (Items.ItemContainerGenerator.ContainerFromItem(Items.SelectedItem) is ListBoxItem item)
                e.Handled = item.Focus();
        }
    }

    private System.Windows.Media.Imaging.BitmapSource? _sampleImage;

    /// <summary>--shots only: populate the list without writing test entries to the store.</summary>
    internal void ShotsBatch(List<TrashEntry> entries)
    {
        _trash = entries;
        ReviewBatch(entries[0].DeletedAt, entries.Select(t => t.Snippet.Id));
    }

    internal void ShotsPopulate()
    {
        _sampleImage = ManagerWindow.ShotsPicture();
        var now = DateTimeOffset.Now;
        _trash = new()
        {
            new TrashEntry { Category = "常用", DeletedAt = now.AddHours(-3),
                Snippet = new Snippet { Name = "欢迎语", Abbr = "hi", Body = "你好 {姓名}，\n\n感谢来信。我们将在两个工作日内回复。\n\n祝好！" } },
            new TrashEntry { Category = "签名", DeletedAt = now.AddDays(-2),
                Snippet = new Snippet { Name = "名片图", ImagePath = "gone.png" } },
            new TrashEntry { Category = "很长的分类名字用来检查折行与截断", DeletedAt = now.AddDays(-9),
                Snippet = new Snippet { Name = "长文本", Body = new string('字', 60) + "\n" + new string('字', 60) } },
        };
        ShowEntries();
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
        RestoreAttempted = true;
        try { Restore(selected); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            Core.Log.Error("restore from trash", ex);
            var key = ex switch
            {
                Core.Persistence.LibraryChangedException => "Manager.StaleNotice",
                InvalidDataException => "Msg.LibraryLoadWarning",
                _ => "Manager.SaveFailed",
            };
            AppDialog.Alert(this, L("App.Name"), L(key));
        }
    }

    internal (string Id, int Count)? LastRestore { get; private set; }

    private void Restore(List<TrashEntry> selected)
    {
        var state = AppState.Current;
        var trash = state.Store.LoadTrash();
        var selectedKeys = selected.Select(t => (t.Snippet.Id, t.DeletedAt)).ToHashSet();
        selected = trash.Where(t => selectedKeys.Contains((t.Snippet.Id, t.DeletedAt))).ToList();
        var cats = state.Store.LoadAll(strict: true);
        // A crash mid-delete can leave a snippet in both the library and the trash; restoring
        // such an entry must not create a duplicate Id — just drop the trash copy.
        var existingIds = new HashSet<string>(cats.SelectMany(c => c.Snippets).Select(s => s.Id));

        string? firstId = null;
        int restored = 0;
        foreach (var group in selected.GroupBy(OriginalCategory))
        {
            var toAdd = group.Where(t => existingIds.Add(t.Snippet.Id)).ToList();
            if (toAdd.Count == 0) continue;
            var cat = cats.FirstOrDefault(c => c.Name == group.Key);
            if (cat == null)
            {
                // Original category is gone — recreate it so the snippet lands where it lived.
                cat = new Category { Name = group.Key };
                cats.Add(cat);
            }
            foreach (var t in toAdd) cat.Snippets.Add(t.Snippet);
            state.MarkSelfWrite();
            state.Store.SaveCategory(cat);
            firstId ??= toAdd[0].Snippet.Id;
            restored += toAdd.Count;
        }

        var remaining = trash.Where(t => !selected.Contains(t)).ToList();
        state.MarkSelfWrite();
        state.Store.SaveTrash(remaining);
        // The owning Manager is modal/disabled and reloads when this dialog closes; notifying it
        // here would make it refresh (or prompt about a conflict) behind an open modal.
        state.ReloadData(notify: false);
        Reload();
        if (firstId != null) LastRestore = (firstId, restored);
        Feedback.Text = string.Format(L("Trash.Restored"), restored);
        if (_review != null && _rows.Count == 0 && IsVisible) Close();
    }

    private void OnDeleteForever(object s, RoutedEventArgs e)
    {
        var selected = SelectedEntries();
        if (selected.Count == 0) return;
        PurgeEntries(selected);
    }

    private void OnEmptyTrash(object s, RoutedEventArgs e)
    {
        if (_trash.Count == 0 || Query.Text.Length != 0) return;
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
