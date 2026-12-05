using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using QuickText.App;
using QuickText.App.Ui;
using QuickText.App.Interop;
using QuickText.Core;
using QuickText.Core.Models;
using QuickText.Core.Persistence;

namespace QuickText.App.Tests;

public class ManagerSaveTests
{
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct ScreenRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hwnd, out ScreenRect rect);

    // Keep one Application on one STA thread. The host deliberately bypasses production startup,
    // so pumping modal dialogs cannot install hooks or touch the user's running instance.
    private sealed class TestApp : Application
    {
        protected override void OnStartup(StartupEventArgs e) { }
        protected override void OnExit(ExitEventArgs e) { }
    }

    [Fact]
    public void Library_workflows_preserve_saved_data_and_retry_state_on_the_STA_dispatcher()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            var root = Path.Combine(Path.GetTempPath(), "QuickText-manager-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            File.WriteAllText(Path.Combine(root, AppPaths.PortableMarkerName), "");
            AppPaths.SetExeDir(root);
            AppPaths.PinPortableState();
            var app = new TestApp { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
            try
            {
                app.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri("/QuickText;component/Ui/Theme.xaml", UriKind.Relative)
                });
                CheckUpdatePreferenceOnSettingsSave();
                CheckDelayedStartupRead(saveStartup: false);
                CheckDelayedStartupRead(saveStartup: true);
                CheckStartupRepairDoesNotReplaceDraft();
                CheckPortablePreferenceOnReopen();
                foreach (var action in new[] { "save", "snippet", "category", "close", "structural", "discard", "discard-locked", "partial" })
                    CheckAction(root, action);
                CheckUndo(root, lockTrashCleanup: false);
                CheckUndo(root, lockTrashCleanup: true);
                foreach (var action in new[] { "replace", "remove", "discard", "stale", "replace-twice", "capture" })
                    CheckImage(root, action);
                CheckLibraryChanges(root);
                CheckCreateFromScopedQuery(root);
                CheckModalLayoutAndLabels(root);
                CheckPanelRowRecycling(root);
                CheckLayout(root);
                CheckSettingsLayout();
                CheckMainAndManagerLayout(root);
                CheckMove(root, lockDestination: true);
                CheckMove(root, lockDestination: false);
                CheckTrashDuringCapture(root);
            }
            catch (Exception ex) { failure = ex; }
            finally
            {
                AppState.Current.StopWatching();
                // Cleanup must never retry a test draft after an assertion fails.
                typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, true);
                foreach (Window window in app.Windows.Cast<Window>().ToArray()) window.Close();
                app.Shutdown();
                Directory.Delete(root, recursive: true);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(45)), "Manager regression test timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static void CheckCreateFromScopedQuery(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "panel-create");
        var store = new Store(state.Settings.DataFolder);
        // A stale send in this test must never write to the user's clipboard.
        var existing = new Snippet { Name = "Existing", ImagePath = "images/missing.png" };
        store.SaveCategory(new Category { Name = "First", Snippets = { existing } });
        store.SaveCategory(new Category { Name = "Inbox" });
        state.ReloadData();
        Assert.Single(state.Search.Search("Existing"));

        var manager = new ManagerWindow();
        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        panel.ShotsPin();
        panel.Show();
        panel.ShotsFill("Existing");
        Assert.Single(panel.Results.Items);
        panel.Query.Text = "@inbox First note";
        panel.Query.RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,
            PresentationSource.FromVisual(panel), 0, System.Windows.Input.Key.Enter)
            { RoutedEvent = System.Windows.Input.Keyboard.PreviewKeyDownEvent });
        Save(manager);
        Assert.Equal("First note", Assert.Single(store.LoadAll().Single(c => c.Name == "Inbox").Snippets).Body);

        Assert.Single(state.Search.Search("First note"));
        panel.ShotsFill("@unknown Another note");
        var create = (Button)panel.FindName("CreateButton");
        var loc = Core.Localization.LocalizationService.Instance;
        Assert.Equal(string.Format(loc["Search.CreateNew"], "@unknown Another note"), create.Content);
        create.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Save(manager);
        Assert.Contains(store.LoadAll().SelectMany(c => c.Snippets), s => s.Body == "@unknown Another note");
        manager.Close();
        Assert.Single(state.Search.Search("Existing"));
        panel.ShotsFill("Existing");
        Assert.NotNull(panel.Results.SelectedItem);
        state.ApplyCategories([]);
        panel.ShotsFill("");
        Assert.Null(panel.Results.SelectedItem);
        panel.Close();
    }

    private static void CheckPanelRowRecycling(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "panel-recycling");
        state.InitEmpty();
        var category = new Category { Name = "Templates" };
        for (int i = 0; i < 150; i++)
            category.Snippets.Add(new Snippet { Name = $"Template {i}", Body = $"Body {i}" });
        state.ApplyCategories([category]);
        Assert.Equal(category.Snippets.Count, state.Search.Search("Template").Count);

        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        panel.ShotsPin();
        panel.Show();
        // Keep the real routed mouse handler isolated from clipboard writes and keystroke injection.
        typeof(SearchPanel).GetField("_sending", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(panel, true);
        foreach (var query in new[] { "", "Template" })
        {
            panel.ShotsFill(query);
            panel.UpdateLayout();
            var list = query.Length == 0 ? panel.BrowseList : panel.Results;
            Assert.Equal(150, list.Items.Count);
            Assert.Null(list.ItemContainerGenerator.ContainerFromIndex(120));
            foreach (var index in new[] { 0, 149, 120, 2 })
            {
                list.SelectedIndex = index;
                list.ScrollIntoView(list.SelectedItem);
                list.UpdateLayout();
                var row = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(index));
                var hit = Assert.IsType<Core.Search.SearchHit>(row.DataContext);
                Assert.Same(list.Items[index], hit);
                Assert.Equal(hit.Snippet.Name, UIElementAutomationPeer.CreatePeerForElement(row).GetName());
                Assert.Equal(index < 9 ? (index + 1).ToString() : "", FindBadge(row)?.Text);
            }
            list.ScrollIntoView(list.Items[1]);
            list.UpdateLayout();
            var otherRow = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(1));
            Assert.False(DoubleClick(list, MouseButton.Left));
            Assert.False(DoubleClick(otherRow, MouseButton.Right));
            Assert.Equal(2, list.SelectedIndex);
            Assert.True(DoubleClick(otherRow, MouseButton.Left));
            Assert.Equal(1, list.SelectedIndex);
            state.Settings.ClickToSend = true;
            Assert.False(DoubleClick(otherRow, MouseButton.Left));
            state.Settings.ClickToSend = false;

            bool DoubleClick(DependencyObject source, MouseButton button)
            {
                var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button)
                    { RoutedEvent = Control.MouseDoubleClickEvent, Source = source };
                list.RaiseEvent(args);
                return args.Handled;
            }
        }
        panel.Close();

        static TextBlock? FindBadge(DependencyObject visual)
        {
            if (visual is TextBlock { Name: "QuickPickBadge" } badge) return badge;
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(visual); i++)
                if (FindBadge(System.Windows.Media.VisualTreeHelper.GetChild(visual, i)) is { } found) return found;
            return null;
        }
    }

    private static void CheckAction(string root, string action)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, action);
        var store = new Store(state.Settings.DataFolder);
        var first = new Snippet { Name = "First", Body = "saved body" };
        store.SaveCategory(new Category { Name = "A", Snippets = new() { first, new() { Name = "Second", Body = "second" } } });
        store.SaveCategory(new Category { Name = "B", Snippets = new() { new() { Name = "Other", Body = "other" } } });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(first.Id);
        var body = (BodyEditor)manager.FindName("Body");
        var snippets = (ListBox)manager.FindName("Snippets");
        var categories = (ListBox)manager.FindName("Categories");
        if (action == "structural") manager.AddSnippet("Draft", "draft body");
        else body.Text = "draft body";
        if (action == "partial")
        {
            var cats = (List<Category>)typeof(ManagerWindow).GetField("_cats", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(manager)!;
            cats[1].Snippets[0].Body = "saved independently";
            var dirty = (HashSet<Category>)typeof(ManagerWindow).GetField("_dirty", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(manager)!;
            dirty.Add(cats[1]);
        }

        string file = Path.Combine(store.Root, store.LoadIndex().Categories[0].File);
        int savedVersion = state.DataVersion;
        using (var locked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var choices = action is "snippet" or "category" or "close" or "structural"
                ? new[] { "OkButton", "OkButton" } : new[] { "OkButton" };
            using (var dialogs = new DialogAnswers(choices))
            {
                switch (action)
                {
                    case "snippet": snippets.SelectedIndex = 1; break;
                    case "category": categories.SelectedIndex = 1; break;
                    case "close": case "structural": manager.Close(); break;
                    default: Save(manager); break;
                }
            }
            Assert.True(manager.IsVisible, action);
            Assert.Equal(0, categories.SelectedIndex);
            Assert.Equal(action == "structural" ? "Draft" : "First", ((Snippet)snippets.SelectedItem).Name);
            Assert.Equal("draft body", body.Text);
            Assert.Equal("saved body", state.Search.Search("First").Single().Snippet.Body);
            Assert.DoesNotContain(state.Search.Search("draft body"), h => h.Snippet.Body == "draft body");
            if (action == "partial") Assert.Equal("saved independently", state.Search.Search("Other").Single().Snippet.Body);
            else Assert.Equal(savedVersion, state.DataVersion);
            if (action == "discard-locked")
            {
                using var dialogs = new DialogAnswers("DiscardButton");
                manager.Close();
                Assert.False(manager.IsVisible);
            }
        }
        Assert.Equal("saved body", store.LoadAll()[0].Snippets[0].Body);
        if (action == "discard-locked")
        {
            Assert.Equal(first.UpdatedAt, store.LoadAll()[0].Snippets[0].UpdatedAt);
            return;
        }

        if (action == "discard")
        {
            using (var dialogs = new DialogAnswers("DiscardButton")) snippets.SelectedIndex = 1;
            manager.Close();
            Assert.Equal("saved body", store.LoadAll()[0].Snippets[0].Body);
            Assert.Equal("saved body", state.Search.Search("First").Single().Snippet.Body);
        }
        else
        {
            if (action is "snippet" or "category" or "close")
            {
                using var dialogs = new DialogAnswers("OkButton");
                if (action == "snippet") snippets.SelectedIndex = 1;
                else if (action == "category") categories.SelectedIndex = 1;
                else manager.Close();
            }
            else if (action == "structural")
            {
                using var dialogs = new DialogAnswers("OkButton");
                manager.Close();
            }
            else Save(manager);
            var saved = store.LoadAll()[0].Snippets.Single(s => s.Name == (action == "structural" ? "Draft" : "First"));
            Assert.Equal("draft body", saved.Body);
            Assert.Equal(saved.Body, state.Search.Search(saved.Name).Single().Snippet.Body);
            if (manager.IsVisible) manager.Close();
        }
        Assert.False(manager.IsVisible);
    }

    private static void Save(ManagerWindow manager) =>
        ((Button)manager.FindName("SaveButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static void CheckUndo(string root, bool lockTrashCleanup)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, lockTrashCleanup ? "undo-trash-locked" : "undo-category-locked");
        var store = new Store(state.Settings.DataFolder);
        var deleted = new Snippet { Name = "RestoreMe", Body = "recoverable body" };
        var keep = new Snippet { Name = "KeepMe", Body = "unaffected body" };
        store.SaveCategory(new Category { Name = "Undo", Snippets = new() { deleted, keep } });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(deleted.Id);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        typeof(ManagerWindow).GetMethod("OnDeleteSnippet", flags)!.Invoke(manager, new object[] { manager, new RoutedEventArgs() });
        Assert.DoesNotContain(store.LoadAll()[0].Snippets, s => s.Id == deleted.Id);
        Assert.Equal(deleted.Id, Assert.Single(store.LoadTrash()).Snippet.Id);
        byte[] trashBefore = File.ReadAllBytes(Path.Combine(store.Root, "trash.json"));

        void Undo() => typeof(ManagerWindow).GetMethod("UndoDelete", flags)!.Invoke(manager, null);
        string categoryFile = Path.Combine(store.Root, store.LoadIndex().Categories[0].File);
        // Locking the cleanup temp file keeps trash readable while exercising an actual write
        // failure after the restored category has already reached disk.
        string lockedFile = lockTrashCleanup ? Path.Combine(store.Root, "trash.json.tmp") : categoryFile;
        using (var locked = new FileStream(lockedFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
        {
            using (var dialogs = new DialogAnswers("OkButton")) Undo();
            Assert.Equal(trashBefore, File.ReadAllBytes(Path.Combine(store.Root, "trash.json")));
            Assert.Equal(deleted.Id, Assert.Single(new Store(store.Root).LoadTrash()).Snippet.Id);
            var matches = state.Search.Search(deleted.Name);
            Assert.Equal(lockTrashCleanup ? 1 : 0, matches.Count);
            if (lockTrashCleanup)
                Assert.Single(store.LoadAll()[0].Snippets, s => s.Id == deleted.Id);
        }

        var beforeRetry = store.LoadAll()[0].Snippets.Where(s => s.Id == deleted.Id).ToList();
        Assert.Equal(lockTrashCleanup ? 1 : 0, beforeRetry.Count);
        Undo();
        Assert.Empty(store.LoadTrash());
        // A second Ctrl+Z after success must leave the restored category unchanged.
        Undo();
        var afterRetry = new Store(store.Root).LoadAll()[0].Snippets;
        Assert.Equal(new[] { deleted.Id, keep.Id }, afterRetry.Select(s => s.Id));
        Assert.Equal(deleted.Body, afterRetry[0].Body);
        Assert.Equal(keep.Body, afterRetry[1].Body);
        Assert.Equal(deleted.Body, Assert.Single(state.Search.Search(deleted.Name)).Snippet.Body);
        manager.Close();
        Assert.False(manager.IsVisible);
    }

    private static void CheckImage(string root, string action)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "image-" + action);
        var store = new Store(state.Settings.DataFolder);
        var old = store.SaveImage(new byte[] { 1, 2, 3 }, ".png");
        var sn = new Snippet { Name = "Image", Body = "body", ImagePath = old };
        store.SaveCategory(new Category { Name = "Images", Snippets = new() { sn } });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(sn.Id);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        if (action == "remove")
            typeof(ManagerWindow).GetMethod("OnImageRemove", flags)!.Invoke(manager, new object[] { manager, new RoutedEventArgs() });
        else
            typeof(ManagerWindow).GetMethod("SetImage", flags)!.Invoke(manager, new object[] { new byte[] { 4, 5, 6 }, ".png" });
        var editing = (Snippet)typeof(ManagerWindow).GetField("_editing", flags)!.GetValue(manager)!;
        var firstDraft = editing.ImagePath;
        if (action == "replace-twice")
            typeof(ManagerWindow).GetMethod("SetImage", flags)!.Invoke(manager, new object[] { new byte[] { 7, 8, 9 }, ".png" });
        string draft = editing.ImagePath;
        if (action == "capture")
        {
            Assert.True(Capture(manager, "SilentCapture", "captured body"));
            Assert.Equal(old, store.LoadAll()[0].Snippets[0].ImagePath);
            Assert.Equal(draft, editing.ImagePath);
            Assert.Single(store.LoadAll()[0].Snippets, s => s.Name == "SilentCapture");
        }
        Assert.True(File.Exists(store.ResolveImage(old)));
        using (var locked = new FileStream(Path.Combine(store.Root, "Images.json"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            using (var dialogs = new DialogAnswers("OkButton")) Save(manager);
            Assert.Equal(old, Assert.Single(state.Search.Search(sn.Name)).Snippet.ImagePath);
            Assert.True(File.Exists(store.ResolveImage(old)));
        }
        Assert.Equal(old, store.LoadAll()[0].Snippets[0].ImagePath);
        if (action == "discard")
        {
            using var dialogs = new DialogAnswers("DiscardButton");
            manager.Close();
        }
        else if (action == "stale")
        {
            state.ApplyCategories(state.SnapshotCategories());
            using var dialogs = new DialogAnswers("OkButton");
            manager.Close();
        }
        else
        {
            Save(manager);
            Assert.Equal(draft, store.LoadAll()[0].Snippets[0].ImagePath);
            Assert.Equal(draft, Assert.Single(state.Search.Search(sn.Name)).Snippet.ImagePath);
            Assert.False(File.Exists(store.ResolveImage(old)));
            manager.Close();
        }
        if (action is "discard" or "stale")
        {
            Assert.Equal(old, store.LoadAll()[0].Snippets[0].ImagePath);
            Assert.True(File.Exists(store.ResolveImage(old)));
            Assert.False(File.Exists(store.ResolveImage(draft)));
        }
        if (action == "replace-twice") Assert.False(File.Exists(store.ResolveImage(firstDraft)));
    }

    private static bool Capture(ManagerWindow manager, string name, string body)
    {
        var task = manager.TryAddCapturedSnippetAsync(name, body);
        Await(task);
        return task.GetAwaiter().GetResult();
    }

    private static void Await(Task task)
    {
        var frame = new DispatcherFrame();
        task.ContinueWith(_ => Application.Current.Dispatcher.BeginInvoke(new Action(() => frame.Continue = false)));
        Dispatcher.PushFrame(frame);
        task.GetAwaiter().GetResult();
    }

    private static void CheckLibraryChanges(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "reload-A");
        var old = new Store(state.Settings.DataFolder);
        old.SaveCategory(new Category { Name = "A", Snippets = new() { new() { Name = "Old", Body = "old" } } });
        state.ReloadData();
        int version = state.DataVersion;
        var oldCats = old.LoadAll();
        var current = new Store(Path.Combine(root, "reload-B"));
        current.SaveCategory(new Category { Name = "B", Snippets = new() { new() { Name = "New", Body = "new" } } });
        Await(state.SaveSettingsAsync(new() { DataFolder = current.Root }));
        var apply = typeof(AppState).GetMethod("TryApplyReload", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.False((bool)apply.Invoke(state, new object[] { old.Root, version, oldCats, old, true })!);
        Assert.Equal(current.Root, state.Store.Root);
        Assert.Single(state.Search.Search("New"));
        int localVersion = state.DataVersion;
        state.ApplyCategories(new List<Category> { new() { Name = "B", Snippets = new() { new() { Name = "SavedLater", Body = "later" } } } });
        Assert.False((bool)apply.Invoke(state, new object[] { current.Root, localVersion, current.LoadAll(), current, true })!);
        Assert.Single(state.Search.Search("SavedLater"));
        // Restore disk-backed state before testing capture and failed settings changes.
        state.ReloadData();
        var writeGate = typeof(Store).GetField("_writeGate", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(state.Store)!;
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var writer = new Thread(() =>
        {
            lock (writeGate)
            {
                entered.Set();
                release.Wait(TimeSpan.FromSeconds(5));
            }
        }) { IsBackground = true };
        writer.Start();
        try
        {
            Assert.True(entered.Wait(TimeSpan.FromSeconds(5)));
            var captures = Task.WhenAll(state.CaptureClipboardAsync("Capture1", "one"), state.CaptureClipboardAsync("Capture2", "two"));
            Assert.False(captures.IsCompleted);
            Assert.True(state.IsLibraryBusy);
            bool dispatcherRan = false;
            Application.Current.Dispatcher.BeginInvoke(new Action(() => { dispatcherRan = true; release.Set(); }));
            Await(captures);
            Assert.True(dispatcherRan);
            Assert.All(captures.Result, sn => Assert.NotNull(sn));
            Assert.False(state.IsLibraryBusy);
        }
        finally
        {
            release.Set();
            Assert.True(writer.Join(TimeSpan.FromSeconds(5)));
        }
        Assert.Equal(3, current.LoadAll()[0].Snippets.Count);

        state.StartWatching();
        state.MarkSelfWrite(600);
        var external = current.LoadAll()[0];
        external.Snippets.Add(new Snippet { Name = "ExternalDuringSuppression", Body = "external" });
        current.SaveCategory(external);
        var deadline = DateTime.UtcNow.AddSeconds(8);
        while (!state.Categories.SelectMany(c => c.Snippets).Any(s => s.Name == "ExternalDuringSuppression") && DateTime.UtcNow < deadline)
            Await(Task.Delay(50));
        Assert.Single(state.Search.Search("ExternalDuringSuppression"));
        state.StopWatching();
        int unchangedVersion = state.DataVersion;
        string categoryPath = Path.Combine(current.Root, current.LoadIndex().Categories[0].File);
        File.AppendAllText(categoryPath, "\n\n");
        Await(state.ReloadDataAsync());
        Assert.Equal(unchangedVersion, state.DataVersion);
        Await(state.CaptureClipboardAsync("AfterFormatting", "formatting only"));
        string settingsBefore = File.ReadAllText(AppPaths.SettingsPath);
        var unavailable = Path.Combine(root, "not-a-directory");
        File.WriteAllText(unavailable, "blocked");
        Assert.ThrowsAny<IOException>(() => Await(state.SaveSettingsAsync(new() { DataFolder = unavailable })));
        Assert.Equal(settingsBefore, File.ReadAllText(AppPaths.SettingsPath));
        Assert.Equal(current.Root, state.Store.Root);
        Assert.Equal(current.Root, state.Settings.DataFolder);
        var invalid = new Store(Path.Combine(root, "invalid-import"));
        Directory.CreateDirectory(invalid.Root);
        File.WriteAllText(Path.Combine(invalid.Root, "index.json"), "{\"Categories\":[{\"Name\":\"Missing\",\"File\":\"missing.json\"}]}");
        byte[] index = File.ReadAllBytes(Path.Combine(current.Root, "index.json"));
        var importing = state.ImportLibraryAsync(invalid.Root);
        Assert.True(state.IsLibraryBusy);
        var blocked = state.CaptureClipboardAsync("Blocked", "blocked");
        Assert.True(state.IsLibraryBusy);
        Await(blocked);
        Assert.Null(blocked.Result);
        Assert.Throws<InvalidDataException>(() => Await(importing));
        Assert.False(state.IsLibraryBusy);
        Assert.Equal(index, File.ReadAllBytes(Path.Combine(current.Root, "index.json")));
        Assert.Equal(5, current.LoadAll()[0].Snippets.Count);

        var valid = new Store(Path.Combine(root, "valid-import"));
        valid.SaveCategory(new Category { Name = "AImported", Snippets = new() { new() { Name = "Imported", Body = "validated" } } });
        using (var locked = new FileStream(Path.Combine(current.Root, "index.json"), FileMode.Open, FileAccess.Read, FileShare.None))
            Assert.ThrowsAny<IOException>(() => Await(state.ImportLibraryAsync(valid.Root)));
        Assert.Equal(index, File.ReadAllBytes(Path.Combine(current.Root, "index.json")));
        Assert.False(File.Exists(Path.Combine(current.Root, "AImported.json")));
        Assert.Equal(5, state.Categories[0].Snippets.Count);
        Await(state.ImportLibraryAsync(valid.Root));
        Assert.Single(state.Search.Search("Imported"));
        Assert.Equal("AImported", Assert.Single(state.Store.LoadAll(strict: true)).Name);

        // A library at the machine-state root must not migrate usage.stats onto itself.
        state.Settings.DataFolder = AppPaths.MachineStateDir;
        new Store(state.Settings.DataFolder).SaveCategory(new Category { Name = "Usage" });
        File.WriteAllText(Path.Combine(AppPaths.MachineStateDir, "usage.stats"), "{\"Favorites\":[\"kept\"]}");
        state.ReloadData();
        Assert.True(state.Usage.IsFavorite("kept"));
        Assert.True(File.Exists(Path.Combine(AppPaths.MachineStateDir, "usage.stats")));
        var pendingUsage = state.Usage;
        pendingUsage.Record("pending");
        pendingUsage.ToggleFavorite("pending");
        using (var locked = new FileStream(Path.Combine(AppPaths.MachineStateDir, "usage.stats"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            state.ReloadData(notify: false);
            Assert.Same(pendingUsage, state.Usage);
        }
        Assert.True(state.Usage.Flush());
        var savedUsage = new UsageStore(AppPaths.MachineStateDir);
        Assert.Equal(1, savedUsage.CountOf("pending"));
        Assert.True(savedUsage.IsFavorite("pending"));
    }

    private static void InvokeButton(Button button, string expectedName)
    {
        var peer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(button);
        Assert.Equal(expectedName, peer.GetName());
        ((System.Windows.Automation.Provider.IInvokeProvider)peer.GetPattern(
            System.Windows.Automation.Peers.PatternInterface.Invoke)!).Invoke();
        // WPF queues Invoke at Input priority; a timed Normal-priority callback can run
        // first under rendering load. Drain the queue instead of racing a delay.
        button.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        button.UpdateLayout();
    }

    private static void CheckMainAndManagerLayout(string root)
    {
        var loc = Core.Localization.LocalizationService.Instance;
        var state = AppState.Current;
        state.StopWatching();
        state.Settings.DataFolder = Path.Combine(root, "workspace-layout");
        var store = new Store(state.Settings.DataFolder);
        for (int i = 0; i < 12; i++)
            store.SaveCategory(new Category { Name = $"Category {i:00}", Snippets = new(
                Enumerable.Range(0, 30).Select(n => new Snippet { Name = $"Entry {n}", Body = "body preview" })) });
        state.ReloadData();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, true);
        try
        {
            foreach (var language in new[] { "en", "de", "ar" })
            {
                loc.SetCulture(language);
                var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
                manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; manager.MaxHeight = 464; };
                manager.Show();
                manager.UpdateLayout();
                Assert.True(((ListBox)manager.FindName("Categories")).ActualHeight >= 40);
                var snippets = (ListBox)manager.FindName("Snippets");
                Assert.True(snippets.ActualHeight >= 60);
                var filter = (TextBox)manager.FindName("FilterBox");
                filter.Text = "Entry 1";
                typeof(ManagerWindow).GetMethod("ApplyFilter", flags)!.Invoke(manager, null);
                Assert.True(snippets.Items.Count < 30);
                snippets.SelectedItems.Add(snippets.Items[1]);
                var selectedIds = snippets.SelectedItems.Cast<Snippet>().Select(x => x.Id).Order().ToArray();
                Assert.Equal(2, selectedIds.Length);
                var filterPeer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(filter);
                Assert.Equal(loc["Manager.Filter"], filterPeer.GetName());
                var name = (TextBox)manager.FindName("SnippetName");
                var originalName = name.Text;
                var status = (TextBlock)manager.FindName("UnsavedHint");
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                name.Text = "unsaved editor draft";
                Assert.True(status.IsVisible);
                Assert.Equal(loc["Manager.Unsaved"],
                    System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(status).GetName());
                InvokeButton((Button)manager.FindName("ClearFilterButton"), loc["Common.Clear"]);
                Assert.Equal("", filter.Text);
                Assert.Equal(30, snippets.Items.Count);
                Assert.Equal("unsaved editor draft", name.Text);
                Assert.Equal(selectedIds, snippets.SelectedItems.Cast<Snippet>().Select(x => x.Id).Order().ToArray());
                Assert.True(status.IsVisible);
                name.Text = originalName;
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                var body = (BodyEditor)manager.FindName("Body");
                var savedBody = body.Text;
                body.Text += " edited";
                Assert.True(status.IsVisible);
                body.Text = savedBody;
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                var variables = (CheckBox)manager.FindName("UseVars");
                var savedVariables = variables.IsChecked;
                variables.IsChecked = savedVariables != true;
                Assert.True(status.IsVisible);
                variables.IsChecked = savedVariables;
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                var output = (ComboBox)manager.FindName("OutputMode");
                int savedOutput = output.SelectedIndex;
                output.SelectedIndex = (savedOutput + 1) % output.Items.Count;
                Assert.True(status.IsVisible);
                output.SelectedIndex = savedOutput;
                Assert.Equal(Visibility.Collapsed, status.Visibility);

                filter.Text = "Entry";
                Assert.True(System.Windows.Input.ApplicationCommands.Find.CanExecute(null, name));
                System.Windows.Input.ApplicationCommands.Find.Execute(null, name);
                Assert.Equal(filter.Text.Length, filter.SelectionLength);
                Assert.Contains(System.Windows.Input.ApplicationCommands.Find.InputGestures.Cast<System.Windows.Input.InputGesture>(),
                    x => x is System.Windows.Input.KeyGesture k && k.Key == System.Windows.Input.Key.F
                        && k.Modifiers == System.Windows.Input.ModifierKeys.Control);
                Assert.Contains(System.Windows.Input.ApplicationCommands.Save.InputGestures.Cast<System.Windows.Input.InputGesture>(),
                    x => x is System.Windows.Input.KeyGesture k && k.Key == System.Windows.Input.Key.S
                        && k.Modifiers == System.Windows.Input.ModifierKeys.Control);
                var editingId = ((Snippet)snippets.SelectedItem).Id;
                name.Text = "saved using Ctrl+S " + language;
                Assert.True(System.Windows.Input.ApplicationCommands.Save.CanExecute(null, name));
                if (language == "en")
                {
                    var category = (Category)((ListBox)manager.FindName("Categories")).SelectedItem;
                    using (var locked = new FileStream(Path.Combine(store.Root, category.Name + ".json"), FileMode.Open, FileAccess.Read, FileShare.None))
                    using (var answers = new DialogAnswers("OkButton"))
                        System.Windows.Input.ApplicationCommands.Save.Execute(null, name);
                    Assert.True(status.IsVisible);
                }
                System.Windows.Input.ApplicationCommands.Save.Execute(null, name);
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                Assert.Equal("saved using Ctrl+S " + language,
                    new Store(store.Root).LoadAll().SelectMany(c => c.Snippets).Single(x => x.Id == editingId).Name);
                manager.Close();

                var panel = new SearchPanel { Width = 480, ShowActivated = false, ShowInTaskbar = false };
                panel.Left = -32000; panel.Top = -32000;
                // Foreground events from the user's desktop must not hide the off-screen probe.
                panel.ShotsPin();
                panel.Show();
                panel.ShotsFill("body");
                panel.UpdateLayout();
                var query = (TextBox)panel.FindName("Query");
                InvokeButton((Button)panel.FindName("ClearQueryButton"), loc["Common.Clear"]);
                Assert.Equal("", query.Text);
                Assert.True(((FrameworkElement)panel.FindName("BrowseView")).IsVisible);
                panel.ShotsFill("body");
                ((DispatcherTimer)typeof(SearchPanel).GetField("_debounce", flags)!.GetValue(panel)!).Stop();
                panel.ShotsPreviewLong();
                panel.UpdateLayout();
                var previewButton = (Button)panel.FindName("PreviewHeader");
                InvokeButton(previewButton, loc["Search.Preview"]);
                Assert.True(((ScrollViewer)panel.FindName("PreviewScroll")).IsVisible);
                InvokeButton(previewButton, loc["Search.Preview"]);
                Assert.False(((ScrollViewer)panel.FindName("PreviewScroll")).IsVisible);
                panel.Close();
            }
        }
        finally
        {
            typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, false);
            loc.SetCulture("en");
        }
    }

    private static void CheckUpdatePreferenceOnSettingsSave()
    {
        var state = AppState.Current;
        state.ReloadData();
        Await(state.SaveSettingsAsync(new()
        {
            CheckUpdates = true, RestoreClipboard = true, Autostart = true, AutostartElevated = true,
        }));
        var store = new Core.Settings.SettingsStore(AppPaths.SettingsPath);
        Assert.True(store.Load().CheckUpdates);

        var newDataFolder = Path.Combine(AppPaths.ExeDir, "changed-library");
        int startupChanges = 0;
        var inSmoke = typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!;
        inSmoke.SetValue(null, true);
        try
        {
            var window = new SettingsWindow(() => new Autostart.State(true, true), (_, _, _) =>
            {
                startupChanges++;
                return Task.FromResult(new StartupResult(StartupOutcome.Applied));
            }) { ShowActivated = false, ShowInTaskbar = false };
            window.SourceInitialized += (_, _) => { window.Left = -32000; window.Top = -32000; };
            window.Show();
            window.ShowStartupState(new(Enabled: true, Elevated: true));
            var updates = (CheckBox)window.FindName("CheckUpdates");
            var initiallyChecked = updates.IsChecked;
            window.DataFolder.Text = newDataFolder;

            var closed = new TaskCompletionSource();
            window.Closed += (_, _) => closed.SetResult();
            ((Button)window.FindName("SaveButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Await(closed.Task.WaitAsync(TimeSpan.FromSeconds(10)));

            var saved = store.Load();
            Assert.Equal(newDataFolder, saved.DataFolder);
            Assert.True(saved.CheckUpdates, "Saving another preference turned off startup update checks.");
            Assert.True(initiallyChecked);
            Assert.True(saved.Autostart);
            Assert.True(saved.AutostartElevated);
            Assert.Equal(0, startupChanges);
        }
        finally
        {
            inSmoke.SetValue(null, false);
        }
    }

    private static void CheckStartupRepairDoesNotReplaceDraft()
    {
        var inSmoke = typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!;
        inSmoke.SetValue(null, true);
        try
        {
            foreach (bool administrator in new[] { false, true })
            {
                var operations = new List<StartupOperation>();
                var refreshed = new TaskCompletionSource();
                bool readUnavailable = true;
                var window = new SettingsWindow(() => readUnavailable ? null :
                        new Autostart.State(true, administrator, NeedsRepair: operations.Count == 0),
                    (enabled, elevated, repair) => Autostart.ApplyAsync(enabled, elevated, repair, (operation, _) =>
                    {
                        operations.Add(operation);
                        return Task.FromResult(new StartupResult(StartupOutcome.Applied));
                    }));
                try
                {
                    window.ShowStartupState(new(Enabled: true, Elevated: administrator, NeedsRepair: true));
                    Assert.True(window.StartupRepair.IsEnabled);

                    window.AutostartElevated.IsChecked = !administrator;
                    window.AutostartElevated.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(window.StartupRepair.IsEnabled);
                    window.StartupRepair.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Empty(operations);

                    Await(window.RefreshStartupStateAsync().WaitAsync(TimeSpan.FromSeconds(10)));
                    Assert.True(window.Autostart.IsChecked);
                    Assert.Equal(!administrator, window.AutostartElevated.IsChecked);
                    Assert.False(window.AutostartElevated.IsEnabled);
                    Assert.False(window.SaveButton.IsEnabled);
                    Assert.False(window.StartupRepair.IsEnabled);
                    window.StartupRepair.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.Empty(operations);

                    readUnavailable = false;
                    Await(window.RefreshStartupStateAsync().WaitAsync(TimeSpan.FromSeconds(10)));
                    Assert.Equal(!administrator, window.AutostartElevated.IsChecked);
                    Assert.True(window.SaveButton.IsEnabled);
                    Assert.False(window.StartupRepair.IsEnabled);

                    window.AutostartElevated.IsChecked = administrator;
                    window.AutostartElevated.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.True(window.StartupRepair.IsEnabled);
                    window.StartupRefresh.IsEnabledChanged += (_, _) =>
                    {
                        if (window.StartupRefresh.IsEnabled && operations.Count != 0 &&
                            window.StartupRepair.Visibility == Visibility.Collapsed)
                            refreshed.TrySetResult();
                    };
                    window.StartupRepair.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Await(refreshed.Task.WaitAsync(TimeSpan.FromSeconds(10)));
                    Assert.Equal(administrator ? StartupOperation.Repair : StartupOperation.Plain, Assert.Single(operations));
                    Assert.False(window.StartupRepair.IsEnabled);

                    window.Autostart.IsChecked = false;
                    window.Autostart.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert.False(window.StartupRepair.IsEnabled);
                }
                finally { window.Close(); }
            }
        }
        finally { inSmoke.SetValue(null, false); }
    }

    private static void CheckDelayedStartupRead(bool saveStartup)
    {
        var state = AppState.Current;
        Await(state.SaveSettingsAsync(new() { Autostart = true, AutostartElevated = true, CheckUpdates = true }));
        var smoke = typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!;
        smoke.SetValue(null, true);
        using var release = new ManualResetEventSlim();
        var started = new TaskCompletionSource();
        int reads = 0;
        bool readOnDispatcher = false;
        var changes = new List<(bool Enabled, bool Elevated, bool Repair)>();
        var dispatcher = Dispatcher.CurrentDispatcher;
        var window = new SettingsWindow(() =>
        {
            if (Interlocked.Increment(ref reads) == 1)
            {
                readOnDispatcher = dispatcher.CheckAccess();
                started.SetResult();
                if (!release.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("Startup query was never released.");
            }
            return new Autostart.State(true, true, true);
        }, (enabled, elevated, repair) =>
        {
            changes.Add((enabled, elevated, repair));
            return Task.FromResult(new StartupResult(StartupOutcome.Applied));
        }) { ShowActivated = false, ShowInTaskbar = false };
        window.SourceInitialized += (_, _) => { window.Left = -32000; window.Top = -32000; };
        window.Show();
        var pending = window.RefreshStartupStateAsync();

        void AssertSavedPreferences()
        {
            var saved = new Core.Settings.SettingsStore(AppPaths.SettingsPath).Load();
            Assert.False(saved.CheckUpdates);
            Assert.True(saved.Autostart);
            Assert.Equal(!saveStartup, saved.AutostartElevated);
        }

        try
        {
            Assert.False(pending.IsCompleted);
            Await(started.Task.WaitAsync(TimeSpan.FromSeconds(10)));
            Assert.False(readOnDispatcher);
            window.SettingsTabs.SelectedItem = window.GeneralTab;
            window.UpdateLayout();
            Assert.False(window.StartupRepair.IsEnabled);
            window.StartupRepair.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(changes);
            Assert.True(window.SaveButton.IsEnabled);

            if (saveStartup)
            {
                // A newer read confirms elevated startup before the old snapshot returns.
                Await(window.RefreshStartupStateAsync().WaitAsync(TimeSpan.FromSeconds(10)));
                Assert.True(window.StartupRepair.IsEnabled);
                window.AutostartElevated.IsChecked = false;
                Await(window.RefreshStartupStateAsync().WaitAsync(TimeSpan.FromSeconds(10)));
                Assert.False(window.AutostartElevated.IsChecked);
                Assert.False(window.StartupRepair.IsEnabled);
                window.StartupRepair.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Empty(changes);
                Assert.True(new Core.Settings.SettingsStore(AppPaths.SettingsPath).Load().AutostartElevated);
            }
            Assert.True(window.CheckUpdates.IsVisible && window.CheckUpdates.IsEnabled);
            Assert.True(window.CheckUpdates.IsChecked);
            ((IToggleProvider)new CheckBoxAutomationPeer(window.CheckUpdates)).Toggle();
            var closed = new TaskCompletionSource();
            window.Closed += (_, _) => closed.SetResult();
            window.SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Await(closed.Task.WaitAsync(TimeSpan.FromSeconds(10)));
            AssertSavedPreferences();
            Assert.False(pending.IsCompleted);
            Assert.Equal(saveStartup ? 1 : 0, changes.Count);

            release.Set();
            Await(pending);
            AssertSavedPreferences();
            Assert.False(window.AutostartElevated.IsChecked);
            if (saveStartup) Assert.Equal((true, false, false), Assert.Single(changes));
            else Assert.Empty(changes);
        }
        finally
        {
            release.Set();
            Await(pending);
            if (window.IsVisible) window.Close();
            smoke.SetValue(null, false);
        }
    }

    private static void CheckPortablePreferenceOnReopen()
    {
        var inSmoke = typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!;
        inSmoke.SetValue(null, true);
        string activeSettingsPath = AppPaths.SettingsPath;
        int startupChanges = 0;
        try
        {
            foreach (bool enable in new[] { false, true })
            {
                var window = new SettingsWindow(() => new Autostart.State(true, true), (_, _, _) =>
                {
                    startupChanges++;
                    return Task.FromResult(new StartupResult(StartupOutcome.Applied));
                }) { ShowActivated = false, ShowInTaskbar = false };
                window.SourceInitialized += (_, _) => { window.Left = -32000; window.Top = -32000; };
                window.Show();
                window.ShowStartupState(new(Enabled: true, Elevated: true));
                var option = (CheckBox)window.FindName("PortableMode");
                Assert.Equal(!enable, option.IsChecked);
                option.IsChecked = enable;
                using (var dialog = new DialogAnswers("OkButton"))
                    option.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                window.Close();

                Assert.Equal(enable, AppPaths.IsPortableAt(AppPaths.ExeDir));
                Assert.True(AppPaths.IsPortable);
                Assert.Equal(activeSettingsPath, AppPaths.SettingsPath);
                Assert.Equal(0, startupChanges);
                var reopened = new SettingsWindow();
                try { Assert.Equal(enable, ((CheckBox)reopened.FindName("PortableMode")).IsChecked); }
                finally { reopened.Close(); }
            }
        }
        finally
        {
            AppPaths.SetPortable(true);
            inSmoke.SetValue(null, false);
        }
    }

    private static void CheckSettingsLayout()
    {
        var loc = Core.Localization.LocalizationService.Instance;
        foreach (var language in new[] { "zh-Hans", "en", "de", "ru", "ar" })
        {
            loc.SetCulture(language);
            var window = new SettingsWindow { Width = 720, ShowActivated = false, ShowInTaskbar = false };
            window.SourceInitialized += (_, _) =>
            {
                window.Left = -32000;
                window.Top = -32000;
                window.MaxHeight = 464;
            };
            window.Show();
            var repo = Assert.IsType<Button>(window.FindName("RepoButton"));
            Assert.Equal("QuickText · GitHub", new ButtonAutomationPeer(repo).GetName());
            Assert.True(repo.ActualWidth >= 32 && repo.ActualHeight >= 32);
            var tabs = (TabControl)window.FindName("SettingsTabs");
            var folder = (TextBox)window.FindName("DataFolder");
            var original = folder.Text;
            folder.Text = "unsaved folder";
            var tabsPeer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(tabs);
            var tabPeers = tabsPeer.GetChildren();
            Assert.Equal(tabs.Items.Count, tabPeers.Count);
            foreach (TabItem tab in tabs.Items)
            {
                // Exercise the same selection provider used by assistive technology.
                var peer = tabPeers[tabs.Items.IndexOf(tab)];
                Assert.Equal(tab.Header, peer.GetName());
                var selection = (System.Windows.Automation.Provider.ISelectionItemProvider)peer.GetPattern(
                    System.Windows.Automation.Peers.PatternInterface.SelectionItem)!;
                selection.Select();
                window.UpdateLayout();
                Assert.True(selection.IsSelected);
                Assert.True(((FrameworkElement)tab.Content).IsVisible);
                var scroller = (ScrollViewer)tab.Content;
                Assert.True(scroller.ActualHeight > 0);
                scroller.ScrollToBottom();
                window.UpdateLayout();
                Assert.True(scroller.ScrollableHeight <= 0 || scroller.VerticalOffset > 0);
                var tabBorder = (Border)tab.Template.FindName("TabBorder", tab);
                Assert.True(tabBorder.ActualHeight <= tab.ActualHeight);
                Assert.True(GetWindowRect(new System.Windows.Interop.WindowInteropHelper(window).Handle, out var tabBounds));
                var tabBottom = tab.PointToScreen(new Point(0, tab.ActualHeight));
                Assert.True(tabBottom.Y < tabBounds.Bottom);
                var save = (Button)window.FindName("SaveButton");
                Assert.True(GetWindowRect(new System.Windows.Interop.WindowInteropHelper(window).Handle, out var bounds));
                var bottom = save.PointToScreen(new Point(0, save.ActualHeight));
                var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(window).DpiScaleY;
                Assert.InRange((bottom.Y - bounds.Top) / dpi, 1, 464);
                Assert.Equal("unsaved folder", folder.Text);
            }
            tabs.SelectedIndex = 0;
            window.UpdateLayout();
            Assert.False(((FrameworkElement)((TabItem)tabs.Items[4]).Content).IsVisible);
            folder.Text = original;
            window.Close();
        }
        loc.SetCulture("en");
    }

    private static void CheckModalLayoutAndLabels(string root)
    {
        var prompt = new AppDialog { ShowActivated = false, Left = -32000, Top = -32000,
            WindowStartupLocation = WindowStartupLocation.Manual };
        AppDialog.SetupPrompt(prompt, "QuickText", "Category name", "");
        prompt.Show();
        prompt.Dispatcher.Invoke(() => { }, DispatcherPriority.Input);
        var labelPeer = UIElementAutomationPeer.CreatePeerForElement(prompt.MessageText);
        var promptPeer = UIElementAutomationPeer.CreatePeerForElement(prompt.InputBox);
        Assert.Same(labelPeer, promptPeer.GetLabeledBy());
        Assert.Equal("Category name", promptPeer.GetName());
        prompt.Close();

        foreach (string[] options in new[] { Array.Empty<string>(), new[] { "dev", "test" } })
        {
            var dialog = new VariablesDialog { ShowActivated = false, Left = -32000, Top = -32000,
                WindowStartupLocation = WindowStartupLocation.Manual };
            dialog.Populate([new("Environment", "dev", options)]);
            dialog.Show();
            dialog.Dispatcher.Invoke(() => { }, DispatcherPriority.Input);
            var input = Assert.IsType<TextBox>(FocusManager.GetFocusedElement(dialog));
            Assert.True(input.IsVisible);
            Assert.Equal(options.Length > 0, input.Name == "PART_EditableTextBox");
            Assert.Equal("dev", input.SelectedText);
            var label = Assert.IsType<TextBlock>(AutomationProperties.GetLabeledBy(input));
            UIElementAutomationPeer.CreatePeerForElement(label);
            Assert.Equal("Environment", UIElementAutomationPeer.CreatePeerForElement(input).GetName());
            dialog.Close();
        }

        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "modal-layout");
        state.InitEmpty();
        var owner = new Window { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        owner.Show();
        var trash = new TrashDialog { Owner = owner, ShowActivated = false };
        try
        {
            var area = WindowTheming.OwnerOrCursorWorkArea(trash);
            trash.Show();
            Assert.InRange(trash.MaxHeight, trash.MinHeight, area.Height);
            trash.MaxHeight = Math.Min(360, trash.MaxHeight);
            trash.UpdateLayout();
            var close = Assert.IsType<Button>(trash.FindName("CloseButton"));
            Assert.InRange(close.TranslatePoint(new Point(0, close.ActualHeight), trash).Y, 1, trash.ActualHeight);
        }
        finally
        {
            trash.Close();
            owner.Close();
        }
    }

    private static void CheckLayout(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "layout");
        new Store(state.Settings.DataFolder).SaveCategory(new Category { Name = "Layout", Snippets = new() { new() { Name = "Entry", Body = "body" } } });
        state.ReloadData();
        foreach (var language in new[] { "en", "de", "ar" })
        {
            Core.Localization.LocalizationService.Instance.SetCulture(language);
            var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
            manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; manager.MaxHeight = 464; };
            manager.Show();
            ((CheckBox)manager.FindName("ImageToggle")).IsChecked = true;
            manager.UpdateLayout();
            var button = (Button)manager.FindName("SaveButton");
            Assert.True(GetWindowRect(new System.Windows.Interop.WindowInteropHelper(manager).Handle, out var bounds));
            var bottom = button.PointToScreen(new Point(0, button.ActualHeight));
            var scale = System.Windows.Media.VisualTreeHelper.GetDpi(manager).DpiScaleY;
            Assert.True(manager.ActualHeight <= 464);
            Assert.InRange((bottom.Y - bounds.Top) / scale, 1, 464);
            var peer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(button);
            Assert.Equal(Core.Localization.LocalizationService.Instance["Manager.Save"], peer.GetName());
            manager.MaxHeight = 1032;
            manager.Height = 680;
            manager.UpdateLayout();
            Await(Task.Delay(30));
            Assert.True(manager.ActualHeight >= 600);
            Assert.True(GetWindowRect(new System.Windows.Interop.WindowInteropHelper(manager).Handle, out var resized));
            Assert.True((resized.Bottom - resized.Top) / scale >= 600);
            manager.Close();
        }
        Core.Localization.LocalizationService.Instance.SetCulture("en");
        state.Settings.PanelW = 700;
        state.Settings.PanelH = 680;
        var panel = new SearchPanel();
        typeof(SearchPanel).GetMethod("PositionAndSize", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(panel, null);
        var area = WindowTheming.MonitorWorkAreaDipAt(panel.Left, panel.Top);
        Assert.Equal(area.Height, panel.MaxHeight);
        Assert.Equal(Math.Min(680, area.Height), panel.Height);
        panel.Close();
        var editor = new BodyEditorWindow("JSON", "{\"a\":1}", false, 0);
        var picker = (ComboBox)editor.FindName("CodeFormatBox");
        var host = (ContentControl)editor.FindName("EditorHost");
        Assert.IsType<CodeEditor>(host.Content);
        picker.SelectedIndex = 0;
        Assert.IsType<BodyEditor>(host.Content);
        editor.Close();
        var retryPanel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false };
        retryPanel.ShotsPin();   // An off-screen window must not depend on the desktop's foreground.
        retryPanel.SourceInitialized += (_, _) => { retryPanel.Left = -32000; retryPanel.Top = -32000; };
        ((TextBox)retryPanel.FindName("Query")).Text = "retry query";
        var report = typeof(SearchPanel).GetMethod("ReportOutput", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.False((bool)report.Invoke(retryPanel, new object?[] { false, null })!);
        Assert.True(retryPanel.IsVisible);
        Assert.Equal("retry query", ((TextBox)retryPanel.FindName("Query")).Text);
        retryPanel.Close();
        var managerForDraft = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        managerForDraft.SourceInitialized += (_, _) => { managerForDraft.Left = -32000; managerForDraft.Top = -32000; };
        managerForDraft.Show();
        var formatOnly = Assert.Single(state.Categories[0].Snippets);
        managerForDraft.SelectSnippet(formatOnly.Id);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var editing = (Snippet)typeof(ManagerWindow).GetField("_editing", flags)!.GetValue(managerForDraft)!;
        // The enlarged editor supplies its format through the model; no text control changes.
        editing.CodeFormat = "json";
        Assert.True((bool)typeof(ManagerWindow).GetMethod("CommitAndPersistCurrent", flags)!.Invoke(managerForDraft, null)!);
        Assert.Equal("json", Assert.Single(state.Store.LoadAll()[0].Snippets).CodeFormat);
        Assert.Equal("body", Assert.Single(state.Store.LoadAll()[0].Snippets).Body);
        Assert.Equal("json", Assert.Single(state.Search.Search("Entry")).Snippet.CodeFormat);
        managerForDraft.AddSnippet("ClipboardDraft", "clipboard body");
        Assert.True(Capture(managerForDraft, "SilentWhileDraft", "silent body"));
        Assert.DoesNotContain(state.Store.LoadAll().SelectMany(c => c.Snippets), s => s.Name == "ClipboardDraft");
        using (var dialogs = new DialogAnswers("DiscardButton")) managerForDraft.Close();
        Assert.DoesNotContain(state.Store.LoadAll().SelectMany(c => c.Snippets), s => s.Name == "ClipboardDraft");
        Assert.Single(state.Store.LoadAll().SelectMany(c => c.Snippets), s => s.Name == "SilentWhileDraft");
    }

    private static void CheckMove(string root, bool lockDestination)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, lockDestination ? "move-target" : "move-source");
        var store = new Store(state.Settings.DataFolder);
        var sn = new Snippet { Name = "Moved", Body = "survives" };
        store.SaveCategory(new Category { Name = "From", Snippets = new() { sn } });
        store.SaveCategory(new Category { Name = "To" });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(sn.Id);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var cats = (List<Category>)typeof(ManagerWindow).GetField("_cats", flags)!.GetValue(manager)!;
        using (var locked = new FileStream(Path.Combine(store.Root, lockDestination ? "To.json" : "From.json"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            using (var dialogs = new DialogAnswers("OkButton"))
                typeof(ManagerWindow).GetMethod("MoveSelectedTo", flags)!.Invoke(manager, new object[] { cats[1] });
            if (!lockDestination)
                Assert.Equal(sn.Id, Assert.Single(new Store(store.Root).LoadAll().Single(c => c.Name == "To").Snippets).Id);
        }
        if (lockDestination)
            typeof(ManagerWindow).GetMethod("MoveSelectedTo", flags)!.Invoke(manager, new object[] { cats[1] });
        else Save(manager);
        var saved = store.LoadAll();
        Assert.Empty(saved[0].Snippets);
        Assert.Equal(sn.Id, Assert.Single(saved[1].Snippets).Id);
        Assert.Single(state.Search.Search("Moved"));
        manager.Close();
    }

    private static void CheckTrashDuringCapture(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "trash-concurrency");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "A", Snippets = new() { new() { Name = "Existing", Body = "old" } } });
        var deleted = new TrashEntry { Category = "A", Snippet = new() { Name = "Restored", Body = "recoverable" } };
        store.SaveTrash(new() { deleted });
        state.ReloadData();
        var dialog = new TrashDialog { ShowActivated = false, ShowInTaskbar = false };
        dialog.SourceInitialized += (_, _) => { dialog.Left = -32000; dialog.Top = -32000; };
        dialog.Show();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var gate = typeof(Store).GetField("_writeGate", flags)!.GetValue(state.Store)!;
        using var entered = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var writer = new Thread(() =>
        {
            lock (gate) { entered.Set(); release.Wait(TimeSpan.FromSeconds(5)); }
        }) { IsBackground = true };
        writer.Start();
        Task<Snippet?>? capture = null;
        try
        {
            Assert.True(entered.Wait(TimeSpan.FromSeconds(5)));
            capture = state.CaptureClipboardAsync("Captured", "background");
            Assert.True(state.IsLibraryBusy);
            using (var answers = new DialogAnswers("OkButton"))
                typeof(TrashDialog).GetMethod("OnRestore", flags)!.Invoke(dialog, new object[] { dialog, new RoutedEventArgs() });
            Assert.Equal(deleted.Snippet.Id, Assert.Single(new Store(store.Root).LoadTrash()).Snippet.Id);
            Assert.Single(new Store(store.Root).LoadAll()[0].Snippets);
        }
        finally
        {
            release.Set();
            Assert.True(writer.Join(TimeSpan.FromSeconds(5)));
            if (capture != null) Await(capture);
        }
        typeof(TrashDialog).GetMethod("OnRestore", flags)!.Invoke(dialog, new object[] { dialog, new RoutedEventArgs() });
        Assert.Equal(3, new Store(store.Root).LoadAll()[0].Snippets.Count);
        Assert.Single(state.Search.Search("Captured"));
        Assert.Single(state.Search.Search("Restored"));
        dialog.Close();

        new Store(store.Root).SaveTrash(new() { deleted });
        dialog = new TrashDialog { ShowActivated = false, ShowInTaskbar = false };
        dialog.SourceInitialized += (_, _) => { dialog.Left = -32000; dialog.Top = -32000; };
        dialog.Show();
        var external = new TrashEntry { Category = "A", Snippet = new() { Name = "ExternalTrash" } };
        new Store(store.Root).SaveTrash(new() { deleted, external });
        typeof(TrashDialog).GetMethod("OnDeleteForever", flags)!.Invoke(dialog, new object[] { dialog, new RoutedEventArgs() });
        Assert.Equal(external.Snippet.Id, Assert.Single(new Store(store.Root).LoadTrash()).Snippet.Id);
        var other = new Store(Path.Combine(root, "other-trash-library"));
        other.SaveCategory(new Category { Name = "B" });
        state.Settings.DataFolder = other.Root;
        state.ReloadData();
        using (var answers = new DialogAnswers("OkButton"))
            typeof(TrashDialog).GetMethod("OnRestore", flags)!.Invoke(dialog, new object[] { dialog, new RoutedEventArgs() });
        Assert.Empty(new Store(other.Root).LoadAll()[0].Snippets);
        Assert.Equal(external.Snippet.Id, Assert.Single(new Store(store.Root).LoadTrash()).Snippet.Id);
        dialog.Close();
    }

    private sealed class DialogAnswers : IDisposable
    {
        private readonly Queue<string> _buttons;
        private readonly DispatcherTimer _timer;
        private readonly DateTime _deadline = DateTime.UtcNow.AddSeconds(5);
        private bool _timedOut;

        public DialogAnswers(params string[] buttons)
        {
            _buttons = new(buttons);
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(10) };
            _timer.Tick += (_, _) =>
            {
                var dialog = Application.Current.Windows.OfType<AppDialog>().LastOrDefault(w => w.IsVisible);
                if (dialog == null) return;
                if (DateTime.UtcNow > _deadline || _buttons.Count == 0)
                {
                    _timedOut = true;
                    dialog.Close();
                    return;
                }
                ((Button)dialog.FindName(_buttons.Dequeue())).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            _timer.Start();
        }

        public void Dispose()
        {
            _timer.Stop();
            Assert.False(_timedOut, "Unexpected manager dialog.");
            Assert.Empty(_buttons);
        }
    }
}
