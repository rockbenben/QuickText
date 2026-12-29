using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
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
                CheckEditorTools();
                CheckBodyEditorFooter();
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
                CheckSavedRevision(root);
                CheckCreateFromScopedQuery(root);
                CheckModalLayoutAndLabels(root);
                CheckQueryInput(root);
                CheckOutputHints(root);
                CheckBrowseGroups(root);
                CheckPanelRowRecycling(root);
                CheckBodyHitPreview(root);
                CheckLayout(root);
                CheckCaptureShortcut();
                CheckSettingsLayout();
                CheckMainAndManagerLayout(root);
                CheckOrganization(root);
                CheckSnippetDrag(root);
                CheckManagerFilters(root);
                CheckManagerSort(root);
                CheckManagerShortcuts(root);
                CheckResultPreview(root);
                CheckGroupedResults(root);
                CheckCreation(root);
                CheckBatchSelection(root);
                CheckAbbreviations(root);
                CheckMove(root, lockDestination: true);
                CheckMove(root, lockDestination: false);
                CheckTrashFiltering(root);
                CheckTrashDuringCapture(root);
                CheckBackupTransfer(root);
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
        // This single STA owns dozens of window paths; keep a bounded budget even on shared CI runners.
        Assert.True(thread.Join(TimeSpan.FromSeconds(90)), "Manager regression test timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static void CheckEditorTools()
    {
        const string body = "Alpha beta alpha {date}";
        foreach (string format in new[] { "", "json" })
        {
            var window = new BodyEditorWindow("Find", body, true, 6, 4, format)
                { ShowActivated = false, ShowInTaskbar = false };
            window.SourceInitialized += (_, _) => { window.Left = -32000; window.Top = -32000; };
            window.Show();
            var surface = (IBodyEditorSurface)window.EditorHost.Content;
            var tools = surface.Toolbar;
            Assert.Equal((6, 4), (surface.SelectionStart, surface.SelectionLength));
            Assert.False(tools.HandleKey(Key.F, ModifierKeys.Control, expanded: false));
            Assert.True(tools.HandleKey(Key.F, ModifierKeys.Control, expanded: true));
            window.UpdateLayout();
            Assert.Equal(Core.Localization.LocalizationService.Instance["Editor.Find"],
                UIElementAutomationPeer.CreatePeerForElement(tools.Query)!.GetName());
            Assert.Equal("beta", tools.Query.Text);
            tools.Query.Text = "ALPHA";
            Assert.Equal("2 / 2", tools.Count.Text);
            Assert.Equal((11, 5), (surface.SelectionStart, surface.SelectionLength));
            tools.Next.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(0, surface.SelectionStart);
            tools.Previous.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(11, surface.SelectionStart);
            tools.Query.Text = "absent";
            Assert.False(tools.Next.IsEnabled);
            Assert.True(tools.HandleKey(Key.Escape, ModifierKeys.None, expanded: true));
            Assert.False(tools.HandleKey(Key.Escape, ModifierKeys.None, expanded: true));
            tools.NextToken.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal((17, 6), (surface.SelectionStart, surface.SelectionLength));
            var menu = tools.CreateInsertMenu();
            var variable = (MenuItem)menu.Items[0];
            variable.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            string name = Core.Localization.LocalizationService.Instance["Manager.Name"];
            Assert.Equal("Alpha beta alpha {" + name + "}", surface.Text);
            Assert.Equal((18, name.Length), (surface.SelectionStart, surface.SelectionLength));
            if (surface is BodyEditor plain) plain.Editor.Undo();
            else ((CodeEditor)surface).Editor.Undo();
            Assert.Equal(body, surface.Text);
            surface.UseVariables = false;
            Assert.False(tools.Insert.IsVisible);
            Assert.False(tools.NextToken.IsVisible);
            using (new DialogAnswers()) window.Close();
        }
    }

    private static void CheckBodyEditorFooter()
    {
        var loc = Core.Localization.LocalizationService.Instance;
        var previousCulture = loc.Culture.Name;
        try
        {
            foreach (var culture in new[] { "zh-CN", "de", "ar" })
            {
                loc.SetCulture(culture);
                var editor = new BodyEditorWindow("footer", new string('a', 10001), false, 0, codeFormat: "json")
                {
                    Width = 420, Height = 320, Left = -32000, Top = -32000,
                    ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual
                };
                try
                {
                    editor.Show();
                    editor.UpdateLayout();
                    var format = (ComboBox)editor.FindName("CodeFormatBox")!;
                    var wrap = (CheckBox)editor.FindName("WrapToggle")!;
                    var notice = (TextBlock)editor.FindName("LongLineNotice")!;
                    Assert.True(notice.IsVisible);

                    Rect Bounds(FrameworkElement control) => control.TransformToAncestor(editor)
                        .TransformBounds(new Rect(control.RenderSize));

                    Assert.False(Bounds(format).IntersectsWith(Bounds(wrap)));
                    Assert.False(Bounds(notice).IntersectsWith(Bounds(wrap)));
                    Assert.InRange(Bounds(notice).Left, 0, editor.ActualWidth);
                    Assert.InRange(Bounds(notice).Right, 1, editor.ActualWidth);
                    Assert.Equal(loc["Manager.CodeFormat"], new ComboBoxAutomationPeer(format).GetName());
                }
                finally
                {
                    editor.Close();
                }
            }
        }
        finally
        {
            loc.SetCulture(previousCulture);
        }
    }

    private static void CheckSavedRevision(string root)
    {
        var state = AppState.Current;
        var folder = state.Settings.DataFolder = Path.Combine(root, "saved-revision");
        var store = new Store(folder);
        store.SaveCategory(new Category { Name = "A", Snippets = { new() { Id = "first", Name = "问候", Abbr = "hi" } } });
        store.SaveCategory(new Category { Name = "B", Snippets = { new() { Id = "last", Name = "签名", Abbr = "HI" } } });
        // Older files omit output, image and code-format fields.
        File.WriteAllText(Path.Combine(folder, store.LoadIndex().Categories[1].File),
            """[{"Id":"last","Name":"签名","Abbr":"HI","Body":"old"}]""");
        state.ReloadData();
        var manager = new ManagerWindow();
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet("last");
        var editor = (BodyEditor)manager.FindName("Body");
        editor.Text = "new body";
        Assert.Single(state.Search.Search("old"));
        var unchanged = state.Categories[0];
        int version = state.DataVersion;
        using (var dialogs = new DialogAnswers()) Save(manager);
        Assert.True(manager.ConflictPanel.IsVisible);
        Assert.Contains("A / 问候", manager.AbbrConflict.Text);
        Assert.Equal(version + 1, state.DataVersion);
        Assert.Same(unchanged, state.Categories[0]);
        editor.Text = "uncommitted";
        Assert.Empty(state.Search.Search("old"));
        Assert.Equal("last", Assert.Single(state.Search.Search("new body")).Snippet.Id);
        Assert.Equal("new body", state.SnippetForNesting("签名")?.Body);
        Assert.Equal("B", state.CategoryOf("last"));
        Assert.Single(state.AbbrConflicts);
        foreach (char c in state.Settings.AbbrPrefix + "hi") state.Abbr.FeedChar(c);
        Assert.Equal("new body", state.Abbr.OnTerminator()?.Snippet.Body);
        editor.Text = "new body";
        manager.Close();
        Assert.Equal(version + 1, state.DataVersion);
        var saved = store.LoadAll(strict: true)[1].Snippets.Single();
        Assert.Equal("new body", saved.Body);
        Assert.Null(saved.CodeFormat);
        Assert.False(saved.UseVariables);
        Assert.Equal("", saved.OutputMode);

        var draft = state.SnapshotCategories()[0];
        draft.Color = "#5B9BD5";
        draft.Snippets[0].Body = "shadowed";
        state.SaveCategory(draft);
        draft.Snippets[0].Body = "not yet saved";
        Assert.Equal("#5B9BD5", state.Categories[0].Color);
        Assert.Equal("shadowed", state.SnippetForNesting("问候")?.Body);
        Assert.Equal("last", Expand());
        state.ReorderCategories(["B", "A"]);
        Assert.Equal("first", Expand());
        Assert.Equal(["B", "A"], store.LoadAll(strict: true).Select(c => c.Name));
        draft.Snippets[0].Abbr = "different";
        state.SaveCategory(draft);
        Assert.Empty(state.AbbrConflicts);
        Assert.Equal("last", Expand());

        string? Expand()
        {
            foreach (char c in state.Settings.AbbrPrefix + "HI") state.Abbr.FeedChar(c);
            return state.Abbr.OnTerminator()?.Snippet.Id;
        }
    }

    private static void CheckCreateFromScopedQuery(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "panel-create");
        var store = new Store(state.Settings.DataFolder);
        // A stale send in this test must never write to the user's clipboard.
        var existing = new Snippet { Name = "Existing", ImagePath = "images/missing.png" };
        store.SaveCategory(new Category { Name = "First Inbox", Snippets = { existing } });
        store.SaveCategory(new Category { Name = "Inbox" });
        state.ReloadData();
        Assert.Single(state.Search.Search("Existing"));

        var manager = new ManagerWindow();
        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        panel.ShotsPin();
        panel.Show();
        var create = (Button)panel.FindName("CreateButton");
        var loc = Core.Localization.LocalizationService.Instance;

        var picker = panel.ScopePicker;
        Assert.Equal(loc["Manager.Categories"], UIElementAutomationPeer.CreatePeerForElement(picker).GetName());
        panel.ShotsFill("Existing");
        picker.SelectedIndex = 2;
        panel.UpdateLayout();
        Assert.Equal("Existing", panel.Query.Text);
        Assert.Empty(panel.Results.Items);
        Assert.Equal(string.Format(loc["Search.CreateIn"], "Inbox"), panel.EmptySub.Text);
        Assert.True(panel.HintCreate.IsVisible);
        Assert.False(panel.HintSend.IsVisible);
        InvokeButton(panel.SearchAllButton, loc["Search.SearchAll"]);
        Assert.Equal("Existing", panel.Query.Text);
        Assert.Single(panel.Results.Items);
        Assert.True(panel.HandleShortcut(Key.F, ModifierKeys.Control));
        Assert.Equal("Existing", panel.Query.SelectedText);
        Assert.Equal(0, picker.SelectedIndex);
        picker.SelectedIndex = 1;
        InvokeButton(panel.ClearQueryButton, loc["Common.Clear"]);
        Assert.Equal("", panel.Query.Text);
        Assert.Single(panel.Results.Items);
        Assert.Equal(1, picker.SelectedIndex);
        Assert.Equal(loc["Manager.Filter"], UIElementAutomationPeer.CreatePeerForElement(panel.Query).GetName());
        picker.SelectedIndex = 2;
        Assert.Equal(loc["Search.Empty.Action"], create.Content);
        Assert.True(panel.HintCreate.IsVisible);
        picker.SelectedIndex = 0;
        Assert.True(panel.BrowseView.IsVisible);

        // The empty Inbox wins over First Inbox. Only a scope without a prefix match falls back.
        panel.ShotsFill("@inb Existing");
        Assert.Empty(panel.Results.Items);
        Assert.Equal(string.Format(loc["Search.CreateNew"], "Existing"), create.Content);
        Assert.Equal(loc["Search.ChooseCategory"], panel.EmptySub.Text);
        InvokeButton(panel.SearchAllButton, loc["Search.SearchAll"]);
        Assert.Equal("Existing", panel.Query.Text);
        Assert.Single(panel.Results.Items);
        panel.ShotsFill("@box Existing");
        Assert.Single(panel.Results.Items);
        Assert.Equal(existing.Id, Assert.IsType<Core.Search.SearchHit>(panel.Results.SelectedItem).Snippet.Id);

        panel.Query.Text = "@inbox First note";
        panel.Query.RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,
            PresentationSource.FromVisual(panel), 0, System.Windows.Input.Key.Enter)
            { RoutedEvent = System.Windows.Input.Keyboard.PreviewKeyDownEvent });
        Save(manager);
        Assert.Equal("First note", Assert.Single(store.LoadAll().Single(c => c.Name == "Inbox").Snippets).Body);

        Assert.Single(state.Search.Search("First note"));
        panel.ShotsFill("@unknown Another note");
        Assert.Equal(string.Format(loc["Search.CreateNew"], "@unknown Another note"), create.Content);
        create.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Save(manager);
        Assert.Contains(store.LoadAll().SelectMany(c => c.Snippets), s => s.Body == "@unknown Another note");
        Assert.Empty(state.Search.Search("Proposal"));
        panel.ShotsFill("Proposal");
        picker.SelectedIndex = 1;
        panel.Query.Text = "Proposal for team";
        Assert.True(panel.HandleShortcut(Key.Enter, ModifierKeys.None));
        Save(manager);
        Assert.Contains(store.LoadAll().Single(c => c.Name == "First Inbox").Snippets, s => s.Body == "Proposal for team");
        picker.SelectedIndex = 0;
        manager.Close();
        Assert.Single(state.Search.Search("Existing"));
        panel.ShotsFill("Existing");
        Assert.NotNull(panel.Results.SelectedItem);
        state.ApplyCategories([]);
        panel.ShotsFill("");
        Assert.Null(panel.Results.SelectedItem);
        panel.Close();
    }

    private static void CheckQueryInput(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "input");
        state.InitEmpty();
        var category = new Category { Name = "模板" };
        category.Snippets.Add(new Snippet { Name = "Old" });
        for (int i = 0; i < 9; i++)
            category.Snippets.Add(new Snippet { Name = $"客户回复{i}", Body = $"正文{i}" });
        // A queued file-watcher reload can run while the dispatcher drains.
        state.Store.SaveCategory(category);
        state.ReloadData();
        var hits = state.Search.Search("客户");
        Assert.Equal(9, hits.Count);

        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        panel.ShotsPin();
        panel.Show();
        // Stop at the output boundary without touching the desktop clipboard or the foreground app.
        typeof(SearchPanel).GetField("_sending", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(panel, true);
        var query = panel.Query;
        void Drain()
        {
            Await(Task.Delay(70));
            query.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        }
        void Composition(RoutedEvent kind, string text) =>
            query.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice,
                new TextComposition(InputManager.Current, query, text, TextCompositionAutoComplete.Off))
                { RoutedEvent = kind });
        string Selected() => Assert.IsType<Core.Search.SearchHit>(panel.Results.SelectedItem).Snippet.Id;

        panel.ShotsFill("Old");
        var previous = Selected();
        Composition(TextCompositionManager.PreviewTextInputStartEvent, "");
        foreach (var part in new[] { "k", "ke", "kehu", "客户" })
        {
            query.Text = part;
            Composition(TextCompositionManager.PreviewTextInputUpdateEvent, part);
            panel.RefreshAfterIndexBuild();
            Drain();
            Assert.Equal("Old", panel.HighlightQuery);
            Assert.False(panel.HandleShortcut(Key.Enter, ModifierKeys.None));
            Assert.False(panel.HandleShortcut(Key.D1, ModifierKeys.Alt));
            Assert.False(panel.HandleShortcut(Key.Escape, ModifierKeys.None));
            Assert.False(panel.HandleShortcut(Key.Down, ModifierKeys.None));
            Assert.False(panel.HandleShortcut(Key.Down, ModifierKeys.Alt));
            Assert.False(panel.HandleShortcut(Key.F, ModifierKeys.Control));
            Assert.False(panel.HandleShortcut(Key.P, ModifierKeys.Control));
            Assert.False(panel.HandleShortcut(Key.F1, ModifierKeys.None));
            Assert.Equal(previous, Selected());
        }
        var committed = new TaskCompletionSource();
        var source = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
            ItemsControl.ItemsSourceProperty, typeof(ListBox));
        void Bound(object? sender, EventArgs e) => committed.TrySetResult();
        source.AddValueChanged(panel.Results, Bound);
        Composition(TextCompositionManager.PreviewTextInputEvent, "客户");
        Await(committed.Task.WaitAsync(TimeSpan.FromSeconds(3)));
        source.RemoveValueChanged(panel.Results, Bound);
        Assert.Equal("客户", panel.HighlightQuery);
        Assert.Equal(hits[0].Snippet.Id, Selected());

        // Each shortcut arrives before the pending refresh. An obsolete tick must not reset selection.
        for (int i = 0; i < hits.Count; i++)
        {
            panel.ShotsFill("Old");
            query.Text = "客";
            query.Text = "客户";
            Assert.True(panel.HandleShortcut(Key.D1 + i, ModifierKeys.Alt));
            Assert.Equal(hits[i].Snippet.Id, Selected());
            Drain();
            Assert.Equal(hits[i].Snippet.Id, Selected());
        }
        query.Text = "正文3";
        var enter = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(query), 0, Key.Enter)
            { RoutedEvent = Keyboard.PreviewKeyDownEvent };
        query.RaiseEvent(enter);
        Assert.True(enter.Handled);
        Assert.Equal(category.Snippets[4].Id, Selected());

        Composition(TextCompositionManager.PreviewTextInputStartEvent, "");
        query.Text = "ke";
        Composition(TextCompositionManager.PreviewTextInputEvent, "");
        query.Text = "正文3";
        Drain();
        Assert.Equal(category.Snippets[4].Id, Selected());
        query.Text = "missing";
        Assert.True(panel.HandleShortcut(Key.D1, ModifierKeys.Alt));
        Assert.Null(panel.Results.SelectedItem);

        panel.ShotsFill("客户");
        var replacement = new Snippet { Name = "客户新版本" };
        state.ApplyCategories([new Category { Name = "模板", Snippets = [replacement] }]);
        Assert.Single(state.Search.Search("客户"));
        Assert.True(panel.HandleShortcut(Key.Enter, ModifierKeys.None));
        Assert.Equal(replacement.Id, Selected());
        panel.Close();

        var label = new TextBlock();
        Highlight.SetText(label, "客户回复");
        Highlight.SetQuery(label, "客户");
        Assert.Contains(label.Inlines.OfType<Run>(), r => r.FontWeight == FontWeights.Bold);
        Highlight.SetQuery(label, "other");
        Assert.Equal("客户回复", label.Text);
        Assert.DoesNotContain(label.Inlines.OfType<Run>(), r => r.FontWeight == FontWeights.Bold);
    }

    private static void CheckOutputHints(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "panel-output");
        state.InitEmpty();
        state.ApplyCategories([new Category { Name = "Templates", Snippets =
            [new Snippet { Name = "Caret", Body = "Hello{cursor}", UseVariables = true }] }]);
        var settings = state.Settings;
        var old = (settings.CopyToClipboardOnly, settings.AutoSend);
        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        try
        {
            settings.CopyToClipboardOnly = true;
            settings.AutoSend = true;
            Assert.True(SearchPanel.PreviewOutput(new Snippet(), true).CopyOnly);
            var sn = new Snippet { OutputMode = "paste-enter", Body = "{snippet:Caret}", UseVariables = true };
            Assert.True(SearchPanel.PreviewOutput(sn, false).CopyOnly);
            Assert.False(SearchPanel.PreviewOutput(sn, true).AutoSend);
            sn.UseVariables = false;
            Assert.True(SearchPanel.PreviewOutput(sn, true).AutoSend);
            sn.UseVariables = true;
            sn.ImagePath = "example.png";
            Assert.True(SearchPanel.PreviewOutput(sn, true).AutoSend);
            settings.CopyToClipboardOnly = false;
            Assert.True(SearchPanel.PreviewOutput(new Snippet(), true).AutoSend);

            panel.ShotsPin();
            panel.Show();
            panel.ShotsFill("Caret");
            panel.UpdateLayout();
            var loc = Core.Localization.LocalizationService.Instance;
            Assert.Equal(loc["Manager.Output.Copy"], panel.OutputAction.Text);
            Assert.Equal(loc["Search.NoPasteTarget"], panel.OutputAction.ToolTip);
            panel.ShotsOutput("paste-enter");
            foreach (int i in new[] { 2, 0, 1 })
            {
                panel.Results.SelectedIndex = i;
                panel.UpdateLayout();
                var row = Assert.IsType<ListBoxItem>(panel.Results.ItemContainerGenerator.ContainerFromIndex(i));
                var expected = loc["Manager.Output." + new[] { "Copy", "Paste", "PasteEnter" }[i]];
                Assert.Equal(expected, panel.OutputAction.Text);
                Assert.Equal(expected, Assert.Single(RowText(row), t => t.Name == "RowOutput").Text);
            }
            panel.ShowOutputFeedback("Search.EnterSkipped", warning: true);
            Assert.True(panel.Feedback.IsVisible);
            Assert.Equal(loc["Search.EnterSkipped"], panel.FeedbackText.Text);
            panel.Hide();
            Assert.Equal(Visibility.Collapsed, panel.Feedback.Visibility);
        }
        finally
        {
            (settings.CopyToClipboardOnly, settings.AutoSend) = old;
            panel.Close();
        }
    }

    private static void CheckBrowseGroups(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "browse-groups");
        state.InitEmpty();
        var loc = Core.Localization.LocalizationService.Instance;
        var items = Enumerable.Range(1, 55).Select(i => new Snippet { Name = $"Letter {i}", Body = $"Text {i}" }).ToList();
        state.ApplyCategories([new Category { Name = "@favorites", Snippets = items }, new Category { Name = "Empty" }]);
        Assert.Equal(55, state.Search.Search("").Count);
        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000, Width = 480 };
        var previous = state.LastCategory;
        state.LastCategory = "";
        panel.ShotsPin();
        panel.Show();
        try
        {
            panel.ShotsFill("");
            panel.UpdateLayout();
            Assert.Equal(0, panel.CategoryRail.SelectedIndex);
            Assert.Equal("0", panel.FavoritesCount.Text);
            Assert.Equal(loc["Search.Recents"], UIElementAutomationPeer.CreatePeerForElement(
                (ListBoxItem)panel.QuickRail.Items[0]).GetName());
            Assert.True(panel.HandleShortcut(Key.D1, ModifierKeys.Control));
            Assert.Equal(loc["Search.NoRecents"], panel.EmptySub.Text);
            Assert.False(panel.CreateButton.IsVisible);
            Assert.True(panel.HandleShortcut(Key.Right, ModifierKeys.None));
            Assert.Equal(loc["Search.NoFavorites"], panel.EmptySub.Text);
            Assert.True(panel.HandleShortcut(Key.Right, ModifierKeys.None));
            panel.UpdateLayout();

            var row = Assert.IsType<ListBoxItem>(panel.BrowseList.ItemContainerGenerator.ContainerFromIndex(0));
            var star = Assert.Single(RowText(row).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            InvokeButton(star, loc["Ctx.Favorite"]);
            Assert.True(state.IsFavorite(items[0].Id));
            Assert.Equal("1", panel.FavoritesCount.Text);
            Assert.Equal(loc["Ctx.Unfavorite"], UIElementAutomationPeer.CreatePeerForElement(star).GetName());
            Assert.True(panel.HandleShortcut(Key.D2, ModifierKeys.Control));
            Assert.Equal("@favorites", Assert.IsType<Core.Search.SearchHit>(Assert.Single(panel.BrowseList.Items)).Category);
            Assert.True(panel.HandleShortcut(Key.D, ModifierKeys.Control));
            Assert.Empty(panel.BrowseList.Items);
            Assert.False(panel.HintSend.IsVisible);
            Assert.Equal("0", panel.FavoritesCount.Text);

            for (int i = 0; i < 10; i++) state.RecordUse("missing-" + i);
            foreach (var item in items) state.ToggleFavorite(item.Id);
            state.RecordUse(items[1].Id);
            state.RecordUse(items[1].Id);
            state.RecordUse(items[0].Id);
            panel.ShotsFill("");
            Assert.Equal(55, panel.BrowseList.Items.Count);
            panel.BrowseList.SelectedIndex = 54;
            panel.HandleShortcut(Key.D, ModifierKeys.Control);
            Assert.Equal(53, panel.BrowseList.SelectedIndex);
            panel.HandleShortcut(Key.Left, ModifierKeys.None);
            Assert.Equal(2, panel.BrowseList.Items.Count);
            Assert.Equal(items[1].Id, Assert.IsType<Core.Search.SearchHit>(panel.BrowseList.SelectedItem).Snippet.Id);
            panel.CategoryRail.SelectedIndex = 1;
            panel.UpdateLayout();
            Assert.True(panel.CreateButton.IsVisible);
            Assert.False(panel.HintSend.IsVisible);
            panel.CategoryRail.SelectedIndex = 0;
            panel.ShotsFill("Letter");
            panel.Results.SelectedIndex = 1;
            var selected = Assert.IsType<Core.Search.SearchHit>(panel.Results.SelectedItem);
            panel.HandleShortcut(Key.D, ModifierKeys.Control);
            Assert.False(state.IsFavorite(selected.Snippet.Id));
            Assert.Same(selected, panel.Results.SelectedItem);
            panel.ShotsFill("");
            Assert.Equal(0, panel.CategoryRail.SelectedIndex);
            Assert.Equal(-1, panel.QuickRail.SelectedIndex);
        }
        finally
        {
            panel.Close();
            state.LastCategory = previous;
        }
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
                var badge = Assert.Single(RowText(row), t => t.Name == "QuickPickBadge");
                Assert.Equal(index < 9, badge.IsVisible);
                Assert.Equal(index < 9 ? (index + 1).ToString() : "", badge.Text);
            }
            list.ScrollIntoView(list.Items[1]);
            list.UpdateLayout();
            var otherRow = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(1));
            Assert.False(DoubleClick(list, MouseButton.Left));
            Assert.False(DoubleClick(otherRow, MouseButton.Right));
            Assert.Equal(2, list.SelectedIndex);
            var favorite = Assert.Single(RowText(otherRow).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            Assert.False(DoubleClick(favorite, MouseButton.Left));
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
    }

    private static IEnumerable<TextBlock> RowText(DependencyObject visual)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(visual); i++)
        {
            var child = VisualTreeHelper.GetChild(visual, i);
            if (child is TextBlock text)
                yield return text;
            else
                foreach (var nested in RowText(child)) yield return nested;
        }
    }

    /// <summary>A body-only hit several lines down must preview the line that matched: the row
    /// used to show line 1 with nothing accented and never explained why it was there. Rows whose
    /// name/abbr/pinyin already explain the match keep their first-line preview, and browsing is
    /// unchanged.</summary>
    private static void CheckBodyHitPreview(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "panel-body-preview");
        state.InitEmpty();
        var bodyHit = new Snippet
        {
            Name = "Standup notes",
            Body = "Unrelated opening line\n\nSecond line mentions the needle\nThird line",
        };
        var nameHit = new Snippet
        {
            Name = "Weekly needle report",
            Body = "Preamble line\nneedle also appears in the body",
        };
        var pinyinHit = new Snippet
        {
            Name = "请假条",
            Body = "第一行内容\n第二行 qj 也出现了",
        };
        var abbrHit = new Snippet
        {
            Name = "周报模板",
            Abbr = "zt",
            Body = "第一行内容\n第二行 zt 也出现了",
        };
        state.ApplyCategories([new Category { Name = "Preview", Snippets = { bodyHit, nameHit, pinyinHit, abbrHit } }]);
        // The index builds in the background and the panel defers a typed query until it lands.
        // Search blocks on that task, so one call is the wait (same as the recycling check above).
        Assert.Equal(4, state.Search.Search("").Count);

        var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
        panel.ShotsPin();
        panel.Show();
        try
        {
            panel.ShotsFill("needle");
            panel.UpdateLayout();
            var preview = BodyPreview(RowFor(panel.Results, bodyHit));
            Assert.Equal("Second line mentions the needle", Highlight.GetText(preview));
            var accent = preview.Inlines.OfType<Run>().Where(r => r.FontWeight == FontWeights.Bold).ToArray();
            Assert.Single(accent);
            Assert.Equal("needle", accent[0].Text);

            // Already explained by the name, so the body preview must keep line 1.
            Assert.Equal("Preamble line", Highlight.GetText(BodyPreview(RowFor(panel.Results, nameHit))));

            // Same for initials/pinyin and abbreviation hits, even when the body happens to
            // contain the query letters.
            panel.ShotsFill("qj");
            panel.UpdateLayout();
            Assert.Equal("第一行内容", Highlight.GetText(BodyPreview(RowFor(panel.Results, pinyinHit))));
            panel.ShotsFill("zt");
            panel.UpdateLayout();
            Assert.Equal("第一行内容", Highlight.GetText(BodyPreview(RowFor(panel.Results, abbrHit))));

            // Browse mode (no query) still previews the first line, unchanged.
            panel.ShotsFill("");
            panel.UpdateLayout();
            var browse = BodyPreview(RowFor(panel.BrowseList, bodyHit));
            Assert.Equal("Unrelated opening line", Highlight.GetText(browse));
            Assert.DoesNotContain(browse.Inlines.OfType<Run>(), r => r.FontWeight == FontWeights.Bold);

            var loc = Core.Localization.LocalizationService.Instance;
            string text = new string('a', 1799) + "😀" + new string('b', 1796) + "needle" + new string('c', 500);
            var longHit = new Snippet { Name = "Long report", Body = text };
            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(ManagerWindow.ShotsPicture()));
            using var stream = new MemoryStream();
            encoder.Save(stream);
            var logo = new Snippet { Name = "Logo", ImagePath = state.Store.SaveImage(stream.ToArray(), ".png") };
            state.ApplyCategories([new Category { Name = "Details", Snippets = { longHit, logo } }]);
            Assert.Single(state.Search.Search("needle"));
            panel.ShotsFill("needle");
            panel.UpdateLayout();
            Assert.Contains("needle", Highlight.GetText(BodyPreview(RowFor(panel.Results, longHit))));
            Assert.Contains("needle", panel.PreviewSummary.Text);
            InvokeButton(panel.PreviewHeader, loc["Search.Preview"]);
            Assert.Contains("needle", Highlight.GetText(panel.PreviewText));
            Assert.True(panel.PreviewPages.IsVisible);
            Assert.Equal("3 / 3", panel.PageNumber.Text);
            InvokeButton(panel.PreviousPage, loc["Search.PreviousPage"]);
            InvokeButton(panel.PreviousPage, loc["Search.PreviousPage"]);
            Assert.False(panel.PreviousPage.IsEnabled);
            var content = Highlight.GetText(panel.PreviewText);
            Assert.False(char.IsHighSurrogate(content[^1]));
            for (int page = 0; page < 2; page++)
            {
                InvokeButton(panel.NextPage, loc["Search.NextPage"]);
                content += Highlight.GetText(panel.PreviewText);
            }
            Assert.Equal(text, content);
            panel.ShotsFill("Logo");
            panel.UpdateLayout();
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (panel.PreviewImage.Source == null && timeout.ElapsedMilliseconds < 3000) Await(Task.Delay(10));
            panel.UpdateLayout();
            Assert.NotNull(panel.PreviewImage.Source);
            Assert.Equal(loc["Image.View"], UIElementAutomationPeer.CreatePeerForElement(panel.ViewPicture).GetName());
            Assert.True(panel.ViewPicture.IsVisible);
            Assert.False(panel.PreviewPages.IsVisible);
            Assert.True(panel.ShotsPreviewKeyToggle());
            Assert.True(panel.PreviewImage.IsVisible);
            panel.ShotsFill("needle");
            Assert.Null(panel.PreviewImage.Source);
            Assert.False(panel.ViewPicture.IsVisible);

            panel.MaxHeight = 464;
            panel.ShotsPreviewLong();
            foreach (bool expanded in new[] { false, true })
            {
                if (expanded) panel.ShotsPreviewToggle();
                panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                panel.UpdateLayout();
                var row = Assert.IsType<ListBoxItem>(panel.Results.ItemContainerGenerator.ContainerFromIndex(11));
                Assert.True(row.TranslatePoint(new Point(0, row.ActualHeight), panel.PreviewPane).Y <= 1);
            }
        }
        finally { panel.Close(); }

        static ListBoxItem RowFor(ListBox list, Snippet snippet)
        {
            for (int i = 0; i < list.Items.Count; i++)
            {
                // ApplyCategories deep-copies the model, so the row's snippet is a copy: match by id.
                if (list.Items[i] is Core.Search.SearchHit hit && hit.Snippet.Id == snippet.Id)
                {
                    list.ScrollIntoView(list.Items[i]);
                    list.UpdateLayout();
                    return Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(i));
                }
            }
            throw new InvalidOperationException($"No row for '{snippet.Name}'.");
        }

        static TextBlock BodyPreview(DependencyObject row) =>
            FindBodyPreview(row) ?? throw new InvalidOperationException("Row has no body-preview TextBlock.");

        static TextBlock? FindBodyPreview(DependencyObject visual)
        {
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(visual); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(visual, i);
                // 12.5px alone also matches the favorite star; the body preview is the ellipsized one.
                if (child is TextBlock { FontSize: 12.5 } preview
                    && preview.TextTrimming == System.Windows.TextTrimming.CharacterEllipsis) return preview;
                if (FindBodyPreview(child) is { } nested) return nested;
            }
            return null;
        }
    }

    private static void CheckAction(string root, string action)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, action);
        var store = new Store(state.Settings.DataFolder);
        var first = new Snippet { Name = "First", Body = "saved body" };
        store.SaveCategory(new Category { Name = "A", Snippets = new() { first, new() { Name = "Second", Body = "second", Abbr = "test", UseVariables = true, OutputMode = "copy" } } });
        store.SaveCategory(new Category { Name = "B", Snippets = new() { new() { Name = "Other", Body = "other" } } });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(first.Id);
        var body = (BodyEditor)manager.FindName("Body");
        var snippets = (ListBox)manager.FindName("Snippets");
        var categories = (ListBox)manager.FindName("Categories");
        if (action == "snippet")
        {
            var abbr = (TextBox)manager.FindName("Abbr");
            var hint = (TextBlock)manager.FindName("AbbrConflict");
            abbr.Text = " TEST ";
            Assert.Contains("Second", hint.Text);
            abbr.Text = "";
            Assert.Equal(Visibility.Collapsed, hint.Visibility);
            var output = (ComboBox)manager.FindName("OutputMode");
            snippets.SelectedIndex = 1;
            Assert.True(body.UseVariables);
            Assert.Equal(3, output.SelectedIndex);
            snippets.SelectedIndex = 0;
            Assert.False(body.UseVariables);
            Assert.Equal(0, output.SelectedIndex);
        }
        if (action == "structural") manager.AddSnippet("Draft", "draft body");
        else body.Text = "draft body";
        if (action == "snippet")
        {
            using (var dialogs = new DialogAnswers("CancelButton")) snippets.SelectedIndex = 1;
            Assert.Equal(first.Id, ((Snippet)snippets.SelectedItem).Id);
            Assert.Equal("draft body", body.Text);
        }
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
        var images = new Category { Name = "Images", Snippets = new() { sn } };
        var other = new Snippet { Name = "Other", Body = "other" };
        if (action == "replace") images.Snippets.Add(other);
        store.SaveCategory(images);
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet(sn.Id);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var editing = (Snippet)typeof(ManagerWindow).GetField("_editing", flags)!.GetValue(manager)!;
        Assert.True(manager.ImageCanvas.IsVisible);
        Assert.False(manager.Body.IsVisible);
        if (action == "remove")
        {
            var pending = manager.ImportImageAsync(store.ResolveImage(old)!);
            manager.RemoveImage.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Await(pending);
            Assert.Empty(editing.ImagePath);
            Assert.True(manager.Body.IsVisible);
            Assert.False(manager.RemoveImage.IsVisible);
            Assert.Equal("body", manager.Body.Text);
        }
        else if (action == "replace")
        {
            manager.SwitchContent.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(manager.Body.IsVisible);
            Assert.Equal("body", manager.Body.Text);
            manager.SwitchContent.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(Core.Localization.LocalizationService.Instance["Image.View"],
                UIElementAutomationPeer.CreatePeerForElement(manager.ImageCanvas)!.GetName());
            using (new DialogAnswers("OkButton")) Await(manager.ImportImageAsync(store.ResolveImage(old)!));
            Assert.Equal(old, editing.ImagePath);

            var source = ManagerWindow.ShotsPicture();
            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(source));
            var file = Path.Combine(root, "replacement.png");
            using (var stream = File.Create(file)) encoder.Save(stream);
            var pending = manager.ImportImageAsync(file);
            manager.SelectSnippet(other.Id);
            Await(pending);
            Assert.Equal("other", manager.Body.Text);
            Assert.False(manager.ImageCanvas.IsVisible);
            manager.SelectSnippet(sn.Id);
            Assert.Equal(old, editing.ImagePath);
            Await(manager.ImportImageAsync(file));
            Assert.NotEqual(old, editing.ImagePath);
            Assert.Equal(File.ReadAllBytes(file), File.ReadAllBytes(store.ResolveImage(editing.ImagePath)!));
            var viewer = new ImageViewer(source) { ShowActivated = false, ShowInTaskbar = false };
            viewer.SourceInitialized += (_, _) => { viewer.Left = -32000; viewer.Top = -32000; };
            viewer.Show();
            viewer.Actual.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(source.PixelWidth / VisualTreeHelper.GetDpi(viewer).DpiScaleX, viewer.Picture.Width);
            viewer.Fit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(double.IsNaN(viewer.Picture.Width));
            viewer.Close();
        }
        else
            typeof(ManagerWindow).GetMethod("SetImage", flags)!.Invoke(manager, new object[] { new byte[] { 4, 5, 6 }, ".png" });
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
                Enumerable.Range(0, 30).Select(n => new Snippet
                {
                    Name = $"Entry {n}", Body = n == 29 ? "body preview\n" + new string('x', 300) + "needle" : "body preview",
                    Abbr = n == 0 ? $"e{i}" : ""
                })) });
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
                var menu = Assert.IsType<ContextMenu>(snippets.ContextMenu);
                Assert.Same(menu, manager.ShotsSelectionMenu());
                Assert.Equal(manager.FlowDirection, menu.FlowDirection);
                var commands = menu.Items.OfType<MenuItem>().ToArray();
                Assert.Equal(loc["Manager.Duplicate"], commands[0].Header);
                Assert.Equal(loc["Manager.AddSnippet"], commands[1].Header);
                Assert.Equal(loc["Manager.Rename"], commands[2].Header);
                Assert.Equal(12, commands[3].Items.OfType<MenuItem>().Count());
                manager.ShotsSelectionMenu(multiple: true);
                Assert.Equal(new[] { loc["Manager.MoveTo"], loc["Ctx.Favorite"], string.Format(loc["Manager.DeleteSelected"], 2) },
                    menu.Items.OfType<MenuItem>().Select(item => (string)item.Header));
                snippets.SelectedItem = snippets.Items[0];
                Assert.Equal(loc["Manager.Name"], UIElementAutomationPeer.CreatePeerForElement(manager.SnippetName).GetName());
                Assert.Equal(loc["Manager.Abbr"], UIElementAutomationPeer.CreatePeerForElement(manager.Abbr).GetName());
                manager.Height = manager.MinHeight;
                manager.UpdateLayout();
                var row = Assert.IsType<ListBoxItem>(snippets.ItemContainerGenerator.ContainerFromIndex(0));
                Assert.InRange(row.ActualHeight, 1, snippets.ActualHeight);
                Assert.Equal("Entry 0", UIElementAutomationPeer.CreatePeerForElement(row).GetName());
                Assert.Contains(RowText(row), t => t.IsVisible && t.Text == state.Settings.AbbrPrefix + ((Snippet)row.DataContext).Abbr);
                Assert.Contains(RowText(row), t => t.IsVisible && t.Text == "body preview");
                var last = snippets.Items[^1];
                snippets.ScrollIntoView(last);
                manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                manager.UpdateLayout();
                var lastRow = Assert.IsType<ListBoxItem>(snippets.ItemContainerGenerator.ContainerFromItem(last));
                Assert.True(lastRow.TranslatePoint(new Point(0, lastRow.ActualHeight), snippets).Y <= snippets.ActualHeight + 1);
                snippets.ScrollIntoView(snippets.Items[0]);
                Assert.Equal(loc["Manager.FindCategory"], UIElementAutomationPeer.CreatePeerForElement(manager.CategoryQuery)!.GetName());
                Assert.Equal(loc["Manager.CategoryActions"], UIElementAutomationPeer.CreatePeerForElement(manager.CategoryActions)!.GetName());
                manager.CategoryQuery.Text = "category 1";
                Assert.Equal("2/12", manager.CategoryMatchCount.Text);
                Assert.True(manager.HandleCategoryKey(Key.Down));
                Assert.True(manager.HandleCategoryKey(Key.Enter));
                manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                manager.UpdateLayout();
                Assert.Equal(11, manager.Categories.SelectedIndex);
                var categoryRow = Assert.IsType<ListBoxItem>(manager.Categories.ItemContainerGenerator.ContainerFromIndex(11));
                Assert.True(categoryRow.TranslatePoint(new Point(0, categoryRow.ActualHeight), manager.Categories).Y
                    <= manager.Categories.ActualHeight + 1);
                manager.CategoryQuery.Text = "absent";
                Assert.True(manager.CategoryEmpty.IsVisible);
                Assert.False(manager.HandleCategoryKey(Key.Enter));
                Assert.True(manager.HandleCategoryKey(Key.Escape));
                Assert.Equal(11, manager.Categories.SelectedIndex);
                manager.CategoryQuery.Text = "00";
                Assert.True(manager.HandleCategoryKey(Key.Enter));
                Assert.Equal(0, manager.Categories.SelectedIndex);
                manager.Height = manager.MaxHeight;
                manager.UpdateLayout();
                var filter = (TextBox)manager.FindName("FilterBox");
                var field = manager.FilterField;
                Assert.Equal(loc["Manager.SearchField"], UIElementAutomationPeer.CreatePeerForElement(field)!.GetName());
                filter.Text = "body";
                field.SelectedIndex = 1;
                Assert.Empty(snippets.Items);
                Assert.Equal(Visibility.Visible, manager.NoMatches.Visibility);
                Assert.False(manager.MoveButton.IsEnabled);
                field.SelectedIndex = 2;
                Assert.Equal(30, snippets.Items.Count);
                Assert.Equal("30/30", manager.ResultCount.Text);
                filter.Text = "needle";
                typeof(ManagerWindow).GetMethod("ApplyFilter", flags)!.Invoke(manager, null);
                manager.UpdateLayout();
                var bodyMatch = Assert.IsType<ListBoxItem>(snippets.ItemContainerGenerator.ContainerFromIndex(0));
                Assert.Contains(RowText(bodyMatch), t => t.IsVisible && t.Text.Contains("needle"));
                filter.Text = "e";
                field.SelectedIndex = 3;
                Assert.Single(snippets.Items);
                Assert.False(manager.SelectResults.IsEnabled);
                field.SelectedIndex = 0;
                filter.Text = "Entry 1";
                typeof(ManagerWindow).GetMethod("ApplyFilter", flags)!.Invoke(manager, null);
                Assert.True(snippets.Items.Count < 30);
                // Earlier cultures in this loop rename and save the first match.
                int matches = ((Category)manager.Categories.SelectedItem).Snippets.Count(sn => sn.Name.Contains("Entry 1"));
                Assert.Equal($"1 / {matches}", manager.EditorPosition.Text);
                Assert.False(manager.PreviousSnippet.IsEnabled);
                var firstMatch = snippets.SelectedItem;
                InvokeButton(manager.NextSnippet, loc["Manager.NextSnippet"]);
                Assert.Equal(1, snippets.SelectedIndex);
                Assert.Equal($"2 / {matches}", manager.EditorPosition.Text);
                Assert.Equal(((Snippet)snippets.SelectedItem).Name, manager.EditorTitle.Text);
                Assert.Equal(((Category)manager.Categories.SelectedItem).Name, manager.EditorCategory.Text);
                InvokeButton(manager.PreviousSnippet, loc["Manager.PreviousSnippet"]);
                Assert.Same(firstMatch, snippets.SelectedItem);
                Assert.Equal($"{matches}/30", manager.ResultCount.Text);
                InvokeButton(manager.SelectResults, loc["Manager.SelectAll"]);
                Assert.Equal(matches, snippets.SelectedItems.Count);
                Assert.False(manager.DuplicateButton.IsEnabled);
                Assert.Equal(string.Format(loc["Manager.DeleteSelected"], matches),
                    UIElementAutomationPeer.CreatePeerForElement(manager.DeleteButton)!.GetName());
                InvokeButton(manager.SelectResults, loc["Manager.KeepOne"]);
                Assert.Single(snippets.SelectedItems);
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
                Assert.Equal(name.Text, manager.EditorTitle.Text);
                Assert.Equal(loc["Manager.Name"], manager.ChangedFields.Text);
                manager.CategoryQuery.Text = "11";
                using (new DialogAnswers("CancelButton")) Assert.True(manager.HandleCategoryKey(Key.Enter));
                Assert.Equal("11", manager.CategoryQuery.Text);
                Assert.Equal(0, manager.Categories.SelectedIndex);
                InvokeButton(manager.ClearCategoryQuery, loc["Common.Clear"]);
                using (new DialogAnswers("CancelButton")) InvokeButton(manager.NextSnippet, loc["Manager.NextSnippet"]);
                Assert.Equal("unsaved editor draft", name.Text);
                Assert.Same(firstMatch, snippets.SelectedItem);
                Assert.Equal(2, snippets.SelectedItems.Count);
                Assert.True(status.IsVisible);
                Assert.Equal(loc["Manager.Unsaved"] + " · Ctrl+S",
                    System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(status).GetName());
                field.SelectedIndex = 1;
                Assert.Equal("unsaved editor draft", name.Text);
                Assert.Equal(2, snippets.SelectedItems.Count);
                using (new DialogAnswers("CancelButton")) field.SelectedIndex = 2;
                Assert.Equal(1, field.SelectedIndex);
                Assert.Equal("unsaved editor draft", name.Text);
                Assert.Equal(matches, snippets.Items.Count);
                field.SelectedIndex = 0;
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
                Assert.Equal(loc["Manager.Body"], manager.ChangedFields.Text);
                body.Text = savedBody;
                Assert.Empty(manager.ChangedFields.Text);
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                var variables = (CheckBox)manager.FindName("UseVars");
                var savedVariables = variables.IsChecked;
                variables.IsChecked = savedVariables != true;
                Assert.True(status.IsVisible);
                variables.IsChecked = savedVariables;
                Assert.Equal(Visibility.Collapsed, status.Visibility);
                var output = (ComboBox)manager.FindName("OutputMode");
                int savedOutput = output.SelectedIndex;
                string inherited = state.Settings.CopyToClipboardOnly ? "Copy" : state.Settings.AutoSend ? "PasteEnter" : "Paste";
                Assert.Contains(loc["Manager.Output." + inherited], Assert.IsType<string>(output.Items[0]));
                output.SelectedIndex = 2;
                Assert.True(manager.EnterWarning.IsVisible);
                Assert.Equal(loc["Manager.EnterHint"], manager.EnterWarning.Text);
                output.SelectedIndex = 1;
                Assert.False(manager.EnterWarning.IsVisible);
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
                InvokeButton(manager.ClearFilterButton, loc["Common.Clear"]);
                var editingId = ((Snippet)snippets.SelectedItem).Id;
                name.Text = "saved using Ctrl+S " + language;
                body.SelectRange(1, 3);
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
                Assert.True(manager.SavedHint.IsVisible);
                Assert.Contains("saved using Ctrl+S " + language, manager.SavedHint.Text);
                Assert.Empty(manager.ChangedFields.Text);
                Assert.Equal(1, body.SelectionStart);
                Assert.Equal(3, body.SelectionLength);
                Assert.Equal(2, snippets.SelectedItems.Count);
                InvokeButton(manager.NextSnippet, loc["Manager.NextSnippet"]);
                Assert.False(manager.SavedHint.IsVisible);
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
                var pinPeer = UIElementAutomationPeer.CreatePeerForElement(panel.PinButton)!;
                Assert.Equal(loc["Search.Unpin"], pinPeer.GetName());
                var toggle = (IToggleProvider)pinPeer.GetPattern(PatternInterface.Toggle)!;
                Assert.Equal(ToggleState.On, toggle.ToggleState);
                toggle.Toggle();
                Assert.Equal(loc["Search.KeepOpen"], pinPeer.GetName());
                Assert.True(panel.HandleShortcut(Key.P, ModifierKeys.Control));
                Assert.Equal(ToggleState.On, toggle.ToggleState);
                Assert.Equal(loc["Search.Pinned"], panel.PinCaption.Text);
                Assert.Equal("Alt+1–9", panel.QuickRange.Text);
                Assert.Equal(loc["Search.Shortcuts"], UIElementAutomationPeer.CreatePeerForElement(panel.ShortcutButton)!.GetName());
                Assert.True(panel.HandleShortcut(Key.F1, ModifierKeys.None));
                panel.UpdateLayout();
                Assert.True(panel.ShortcutSheet.IsVisible);
                Assert.True(panel.Results.ActualHeight > 50);
                Assert.True(panel.HandleShortcut(Key.F1, ModifierKeys.None));
                Assert.False(panel.ShortcutSheet.IsVisible);

                if (language == "en")
                {
                    panel.ScopePicker.SelectedIndex = 1;
                    panel.Results.SelectedIndex = 1;
                    var hit = Assert.IsType<QuickText.Core.Search.SearchHit>(panel.Results.SelectedItem);
                    Await(panel.ReactivatePinnedAsync(0));
                    Assert.Equal("body", query.SelectedText);
                    Assert.Same(hit, panel.Results.SelectedItem);
                    Assert.Equal(1, panel.ScopePicker.SelectedIndex);

                    query.Select(0, 0);
                    var pending = panel.ReactivatePinnedAsync(0);
                    query.Text = "Entry 23";
                    Await(pending);
                    Assert.Equal("", query.SelectedText);
                    panel.ShotsFill("Entry 23");
                    Assert.Equal("Alt+1", panel.QuickRange.Text);
                    panel.ScopePicker.SelectedIndex = 0;
                    panel.ShotsFill("body");
                }
                InvokeButton((Button)panel.FindName("ClearQueryButton"), loc["Common.Clear"]);
                Assert.Equal("", query.Text);
                Assert.True(((FrameworkElement)panel.FindName("BrowseView")).IsVisible);
                panel.ShotsFill("body");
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
            void Pick(Panel panel, string value) =>
                panel.Children.OfType<RadioButton>().Single(r => Equals(r.Tag, value)).IsChecked = true;
            Pick(window.OutputPanel, "clip");
            Pick(window.PlacementPanel, "caret");
            Pick(window.ThemePanel, "light");
            Pick(window.SummonModePanel, "tap");
            Assert.Equal(Visibility.Visible, window.TapModePanel.Visibility);
            Pick(window.SummonModePanel, "hotkey");

            var closed = new TaskCompletionSource();
            window.Closed += (_, _) => closed.SetResult();
            ((Button)window.FindName("SaveButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Await(closed.Task.WaitAsync(TimeSpan.FromSeconds(10)));

            var saved = store.Load();
            Assert.Equal(newDataFolder, saved.DataFolder);
            Assert.True(saved.CopyToClipboardOnly);
            Assert.Equal("caret", saved.PanelPlacement);
            Assert.Equal("light", saved.Theme);
            Assert.Equal("hotkey", saved.SummonMode);
            Assert.True(saved.CheckUpdates, "Saving another preference turned off startup update checks.");
            Assert.True(initiallyChecked);
            Assert.True(saved.Autostart);
            Assert.True(saved.AutostartElevated);
            Assert.Equal(0, startupChanges);
            Assert.True(saved.RestoreClipboard);
            Assert.False(saved.AutoSend);

            // Old files could have both switches enabled. Keep the dormant flag until
            // the user explicitly chooses a paste mode.
            saved.AutoSend = true;
            Await(state.SaveSettingsAsync(saved));
            void SaveMode(string initial, string next, bool copy, bool enter)
            {
                var output = new SettingsWindow(() => null, (_, _, _) => throw new InvalidOperationException())
                    { ShowActivated = false, ShowInTaskbar = false };
                output.SourceInitialized += (_, _) => output.Left = output.Top = -32000;
                output.Show();
                output.OutputTab.IsSelected = true;
                var selected = output.OutputPanel.Children.OfType<RadioButton>().Single(r => r.IsChecked == true);
                Assert.Equal(initial, selected.Tag);
                Pick(output.OutputPanel, next);
                output.ClickToSend.IsChecked = true;
                var done = new TaskCompletionSource();
                output.Closed += (_, _) => done.SetResult();
                output.SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Await(done.Task.WaitAsync(TimeSpan.FromSeconds(10)));
                var loaded = store.Load();
                Assert.Equal(copy, loaded.CopyToClipboardOnly);
                Assert.Equal(enter, loaded.AutoSend);
                Assert.True(loaded.ClickToSend && loaded.RestoreClipboard);
            }
            SaveMode("clip", "clip", true, true);
            SaveMode("clip", "paste", false, false);
            SaveMode("paste", "paste-enter", false, true);
            SaveMode("paste-enter", "clip", true, false);
            saved.AutoSend = false;
            Await(state.SaveSettingsAsync(saved));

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

    private static void CheckCaptureShortcut()
    {
        var loc = Core.Localization.LocalizationService.Instance;
        var settings = AppState.Current.Settings;
        string previous = settings.CaptureHotkey;
        string previousHotkey = settings.Hotkey;
        string previousMode = settings.SummonMode;
        settings.SummonMode = "hotkey";
        settings.Hotkey = "F8";
        settings.CaptureHotkey = "Ctrl+F9";
        string? busy = "F10";
        var window = new SettingsWindow
        {
            ShowActivated = false, ShowInTaskbar = false,
            RegistrationCheck = key => key.ToString() != busy
        };
        void Press(UIElement element, Key key) =>
            element.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(element), 0, key)
                { RoutedEvent = Keyboard.PreviewKeyDownEvent });
        window.SourceInitialized += (_, _) => window.Left = window.Top = -32000;
        window.Show();
        try
        {
            var box = window.CaptureBox;
            var peer = UIElementAutomationPeer.CreatePeerForElement(box);
            var invoke = Assert.IsAssignableFrom<IInvokeProvider>(peer.GetPattern(PatternInterface.Invoke));
            Assert.Contains("Ctrl+F9", peer.GetName());
            Assert.True(window.ClearCaptureButton.IsVisible);
            invoke.Invoke();
            Assert.Contains(loc["Settings.HotkeyPrompt"], peer.GetName());
            box.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(box), 0, Key.Escape)
                { RoutedEvent = Keyboard.PreviewKeyDownEvent });
            Assert.Contains("Ctrl+F9", peer.GetName());
            invoke.Invoke();
            Press(box, Key.A);
            Assert.Equal(loc["Settings.HotkeyHint"], window.ShortcutMessage.Text);
            Press(box, Key.F10);
            Assert.Contains("F10", window.ShortcutMessage.Text);
            Press(box, Key.F8);
            Assert.Contains(loc["Settings.Hotkey"], window.ShortcutMessage.Text);
            Assert.True(window.ShortcutNotice.IsVisible);
            InvokeButton(window.EditShortcut, string.Format(loc["Settings.ChangeHotkey"], loc["Settings.Hotkey"]));
            Assert.Equal(loc["Settings.HotkeyPrompt"], window.HotkeyText.Text);
            Press(window.HotkeyBox, Key.F7);
            Assert.Equal("F7", window.HotkeyText.Text);
            Assert.Equal("Ctrl+F9", window.CaptureText.Text);
            Assert.False(window.ShortcutNotice.IsVisible);
            InvokeButton(window.ResetHotkey, loc["Settings.ResetHotkey"]);
            Assert.Equal(Core.Settings.AppSettings.DefaultHotkey, window.HotkeyText.Text);
            window.SummonModePanel.Children.OfType<RadioButton>().Single(r => Equals(r.Tag, "tap")).IsChecked = true;
            window.SummonTapBox.RequestInvoke();
            Press(window.SummonTapBox, Key.RightCtrl);
            Assert.Equal("R-Ctrl", window.SummonTapText.Text);
            window.SummonTapBox.RequestInvoke();
            Press(window.SummonTapBox, Key.Delete);
            Assert.True(window.HotkeyModePanel.IsVisible);
            invoke.Invoke();
            Press(box, Key.F11);
            Assert.Equal("F11", window.CaptureText.Text);
            busy = "F11";
            window.SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(window.IsVisible && window.ShortcutNotice.IsVisible && window.SaveButton.IsEnabled);
            Assert.Contains("F11", window.ShortcutMessage.Text);
            Assert.Equal("F8", settings.Hotkey);
            window.ClearCaptureButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(window.ClearCaptureButton.IsVisible);
            Assert.Contains(loc["Settings.SetHotkey"], peer.GetName());
            Assert.Equal("Ctrl+F9", settings.CaptureHotkey);
            using var answers = new DialogAnswers("DiscardButton", "DiscardButton");
            window.Close();
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            Assert.False(window.IsVisible);
            Assert.Equal("Ctrl+F9", settings.CaptureHotkey);

            // An older config can use a different modifier order and spelling.
            settings.CaptureHotkey = "Shift+Control+8";
            var alias = new SettingsWindow { ShowActivated = false, ShowInTaskbar = false };
            alias.SourceInitialized += (_, _) => alias.Left = alias.Top = -32000;
            alias.Show();
            InvokeButton(alias.ResetHotkey, loc["Settings.ResetHotkey"]);
            Assert.Contains(loc["Settings.CaptureHotkey"], alias.ShortcutMessage.Text);
            Press(alias.HotkeyBox, Key.Escape);
            Assert.Equal("F8", alias.HotkeyText.Text);
            alias.SummonModePanel.Children.OfType<RadioButton>().Single(r => Equals(r.Tag, "tap")).IsChecked = true;
            alias.SummonTapBox.RequestInvoke();
            Press(alias.SummonTapBox, Key.LeftShift);
            alias.CaptureBox.RequestInvoke();
            Press(alias.CaptureBox, Key.F8);
            Assert.Equal("F8", alias.CaptureText.Text);
            Assert.False(alias.ShortcutNotice.IsVisible);
            alias.SummonModePanel.Children.OfType<RadioButton>().Single(r => Equals(r.Tag, "hotkey")).IsChecked = true;
            Assert.True(alias.ShortcutNotice.IsVisible);
            alias.Close();
            alias.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            Assert.False(alias.IsVisible);
        }
        finally
        {
            settings.CaptureHotkey = previous;
            settings.Hotkey = previousHotkey;
            settings.SummonMode = previousMode;
        }
    }

    private static void CheckSettingsLayout()
    {
        var loc = Core.Localization.LocalizationService.Instance;
        foreach (var language in new[] { "zh-Hans", "en", "de", "ru", "ar" })
        {
            loc.SetCulture(language);
            var window = new SettingsWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
            window.SourceInitialized += (_, _) =>
            {
                window.Left = -32000;
                window.Top = -32000;
                window.MaxHeight = 464;
            };
            window.Show();
            string prefix = window.AbbrPrefixBox.Text;
            window.AbbrPrefixBox.Text = "!!";
            Assert.Equal("!!qm", window.PrefixExample.Text);
            window.AbbrPrefixBox.Clear();
            Assert.Equal("qm", window.PrefixExample.Text);
            window.AbbrPrefixBox.Text = prefix;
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
            string[] sections = ["Summon", "Abbr", "Output", "Data", "General"];
            Assert.Equal(sections.Length, tabs.Items.Count);
            foreach (TabItem tab in tabs.Items)
            {
                // Exercise the same selection provider used by assistive technology.
                int index = tabs.Items.IndexOf(tab);
                var peer = tabPeers[index];
                Assert.Equal(loc["Settings.Section" + sections[index]], peer.GetName());
                var summary = loc["Settings.Summary" + sections[index]];
                Assert.Equal(summary, peer.GetHelpText());
                var selection = (System.Windows.Automation.Provider.ISelectionItemProvider)peer.GetPattern(
                    System.Windows.Automation.Peers.PatternInterface.SelectionItem)!;
                selection.Select();
                window.UpdateLayout();
                Assert.True(selection.IsSelected);
                if (tab == window.OutputTab)
                {
                    var keys = new[] { "OutputPaste", "OutputClipboard", "AutoSend" };
                    var hints = new[] { "PasteHint", "CopyHint", "EnterHint" };
                    for (int n = 0; n < keys.Length; n++)
                    {
                        var choice = (RadioButton)window.OutputPanel.Children[n];
                        var option = UIElementAutomationPeer.CreatePeerForElement(choice);
                        Assert.Equal(loc["Settings." + keys[n]], option.GetName());
                        Assert.Equal(loc["Settings." + hints[n]], option.GetHelpText());
                        Assert.Contains(RowText(choice), t => t.Text == option.GetName());
                    }
                    Assert.Contains(RowText(window.ClickToSend), t => t.Text == loc["Settings.ClickToSend"]);
                }
                Assert.True(((FrameworkElement)tab.Content).IsVisible);
                var scroller = (ScrollViewer)tab.Content;
                Assert.True(scroller.ActualHeight > 0);
                scroller.ScrollToBottom();
                window.UpdateLayout();
                Assert.True(scroller.ScrollableHeight <= 0 || scroller.VerticalOffset > 0);
                var tabBorder = (Border)tab.Template.FindName("TabBorder", tab);
                Assert.Contains(RowText(tabBorder), text => text.IsVisible && text.Text == summary);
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
            window.Height = window.MinHeight;
            window.UpdateLayout();
            Assert.False(((FrameworkElement)window.GeneralTab.Content).IsVisible);
            foreach (TabItem tab in tabs.Items)
            {
                Assert.Equal(AutomationProperties.GetHelpText(tab), tab.ToolTip);
                var center = tab.TranslatePoint(new Point(tab.ActualWidth / 2, tab.ActualHeight / 2), window);
                var hit = Assert.IsAssignableFrom<DependencyObject>(window.InputHitTest(center));
                Assert.True(hit == tab || tab.IsAncestorOf(hit));
            }
            folder.Text = original;
            window.Close();
        }
        loc.SetCulture("en");
    }

    private static void CheckVariableFields()
    {
        static IEnumerable<Button> Buttons(DependencyObject root)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && button.IsVisible) yield return button;
                foreach (var nested in Buttons(child)) yield return nested;
            }
        }

        var last = (Dictionary<string, string>)typeof(VariablesDialog)
            .GetField("LastValues", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        const string key = "Previous environment";
        last[key] = "local";
        var dialog = new VariablesDialog { ShowActivated = false, Topmost = false, Left = -32000, Top = -32000,
            WindowStartupLocation = WindowStartupLocation.Manual, MaxHeight = 330 };
        try
        {
            dialog.Populate([new(key, "dev", ["dev", "test", "prod"]), new("Name", "", []),
                new("Subject", "Title", []), new("Note", "", [])]);
            dialog.Show();
            dialog.Dispatcher.Invoke(() => { }, DispatcherPriority.Input);
            TextBox Focused() => Assert.IsType<TextBox>(FocusManager.GetFocusedElement(dialog));
            var choice = (VariablesDialog.Field)dialog.Fields.Items[0];
            Assert.Equal("local", choice.Value);
            Assert.Equal(Core.Localization.LocalizationService.Instance["Variables.Last"], choice.SourceLabel);
            Assert.Equal("2 / 4", dialog.Progress.Text);
            Assert.Equal("Name", AutomationProperties.GetName(Focused()));
            dialog.NextEmpty.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("Note", AutomationProperties.GetName(Focused()));
            Focused().Text = "ok";
            Assert.Equal("3 / 4", dialog.Progress.Text);
            dialog.NextEmpty.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("Name", AutomationProperties.GetName(Focused()));
            Focused().Text = "Lin";
            Assert.Equal("4 / 4", dialog.Progress.Text);
            Assert.False(dialog.NextEmpty.IsVisible);
            var row = dialog.Fields.ItemContainerGenerator.ContainerFromIndex(0);
            Buttons(row).Single(b => Equals(b.Content, "test")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("test", Focused().Text);
            Assert.Equal("test", choice.Value);
            Focused().Text = "te";
            Assert.Equal("te", choice.Value);
            Buttons(row).Single(b => b.Name == "Reset").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("dev", Focused().SelectedText);
            Assert.Equal("dev", choice.Value);
            Assert.Equal("local", last[key]);
        }
        finally { dialog.Close(); last.Remove(key); }
    }

    private static void CheckModalLayoutAndLabels(string root)
    {
        // A manual off-screen position misses WPF centering against the initial XAML height.
        var tall = new VariablesDialog { ShowActivated = false, Topmost = false, Opacity = 0 };
        tall.Populate(Enumerable.Range(0, 48).Select(i =>
            new Core.Snippets.Placeholders.VariableSpec($"Field {i}", "", [])).ToArray());
        try
        {
            tall.Show();
            tall.Dispatcher.Invoke(() => { }, DispatcherPriority.Input);
            var handle = new System.Windows.Interop.WindowInteropHelper(tall).Handle;
            var area = WindowTheming.MonitorWorkAreaDip(
                NativeMethods.MonitorFromWindow(handle, NativeMethods.MONITOR_DEFAULTTONEAREST));
            var dpi = VisualTreeHelper.GetDpi(tall).DpiScaleY;
            foreach (var button in new[] { tall.CancelButton, tall.OkButton })
            {
                var bottom = button.PointToScreen(new Point(0, button.ActualHeight));
                Assert.InRange(bottom.Y / dpi, area.Top, area.Bottom);
            }
        }
        finally { tall.Close(); }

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
            Assert.Equal("Environment", UIElementAutomationPeer.CreatePeerForElement(input).GetName());
            Assert.Equal("Environment", label.Text);
            dialog.Close();
        }

        CheckVariableFields();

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
            Assert.True(trash.EmptyText.IsVisible);
            Assert.False(trash.EmptyButton.IsVisible);
            Assert.False(trash.DeleteButton.IsVisible);
            Assert.False(trash.RestoreButton.IsVisible);
            trash.ShotsPopulate();
            trash.Width = trash.MinWidth;
            trash.Height = trash.MinHeight;
            trash.UpdateLayout();
            Assert.True(trash.RestoreButton.IsEnabled);
            var row = (ListBoxItem)trash.Items.ItemContainerGenerator.ContainerFromIndex(0);
            Assert.Equal("欢迎语", UIElementAutomationPeer.CreatePeerForElement(row).GetName());
            trash.ToggleView.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(trash.PreviewCard.IsVisible);
            Assert.Contains("感谢来信", trash.PreviewText.Text);
            trash.ToggleView.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            trash.Items.UnselectAll();
            Assert.False(trash.RestoreButton.IsEnabled);
            Assert.False(trash.DeleteButton.IsEnabled);
            Assert.True(trash.EmptyButton.IsEnabled);
            trash.Items.SelectAll();
            Assert.True(trash.RestoreButton.IsEnabled);
            Assert.True(trash.DeleteButton.IsEnabled);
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
        editor.ShowActivated = editor.ShowInTaskbar = false;
        editor.SourceInitialized += (_, _) => { editor.Left = -32000; editor.Top = -32000; };
        editor.Show();
        int json = picker.SelectedIndex;
        Assert.Equal("", editor.ResultCodeFormat);
        const string draft = "{name} 编辑中的草稿";
        Assert.IsType<CodeEditor>(host.Content).Text = draft;
        var code = (CodeEditor)host.Content;
        code.SelectRange(1, 4);
        picker.SelectedIndex = json == 1 ? 2 : 1;
        Assert.Same(code, host.Content);
        Assert.Equal((1, 4), (code.SelectionStart, code.SelectionLength));
        picker.SelectedIndex = 0;
        Assert.Equal(4, ((BodyEditor)host.Content).SelectionLength);
        Assert.Equal(draft, Assert.IsType<BodyEditor>(host.Content).Text);
        picker.SelectedIndex = json;
        Assert.Equal(draft, Assert.IsType<CodeEditor>(host.Content).Text);
        using (var dialogs = new DialogAnswers("CancelButton")) editor.Close();
        Assert.Equal(draft, Assert.IsType<CodeEditor>(host.Content).Text);
        using (var dialogs = new DialogAnswers("DiscardButton")) editor.Close();
        Assert.False(editor.Committed);
        Assert.Equal((0, 0), (editor.ResultCaret, editor.ResultSelectionLength));
        Assert.Equal("{\"a\":1}", editor.ResultText);
        Assert.Equal("", editor.ResultCodeFormat);
        // A plain-text rendering fallback must not become a format edit.
        foreach (var (format, text) in new[]
        {
            ("future-format", "hello {name}"),
            ("json", new string('x', Core.Snippets.CodeFormatDetector.MaxLineLengthForCode + 1))
        })
        {
            var fallback = new BodyEditorWindow("Fallback", text, true, 0, 0, format)
                { ShowActivated = false, ShowInTaskbar = false };
            fallback.SourceInitialized += (_, _) => { fallback.Left = -32000; fallback.Top = -32000; };
            fallback.Show();
            var plain = Assert.IsType<BodyEditor>(((ContentControl)fallback.FindName("EditorHost")).Content);
            Assert.True(plain.UseVariables);
            using (new DialogAnswers()) fallback.Close();
            Assert.Equal(format, fallback.ResultCodeFormat);
            Assert.Equal(text, fallback.ResultText);
        }
        var retryPanel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false };
        retryPanel.ShotsPin();   // An off-screen window must not depend on the desktop's foreground.
        // A second summon can reuse the same window and target while an old image is loading.
        var generation = typeof(SearchPanel).GetField("_summonId", BindingFlags.Instance | BindingFlags.NonPublic)!;
        retryPanel.ShowActivated = false;
        retryPanel.WindowStartupLocation = WindowStartupLocation.Manual;
        retryPanel.Left = retryPanel.Top = -32000;
        Assert.False(retryPanel.CanFinishImageOutput(0));
        retryPanel.Show();
        Assert.True(retryPanel.CanFinishImageOutput(0));
        retryPanel.Hide();
        Assert.False(retryPanel.CanFinishImageOutput(0));
        generation.SetValue(retryPanel, 1);
        retryPanel.Show();
        Assert.False(retryPanel.CanFinishImageOutput(0));
        Assert.True(retryPanel.CanFinishImageOutput(1));
        // A delayed pinned handoff must not clear a newer query or revive a hidden panel.
        var query = (TextBox)retryPanel.FindName("Query");
        var staleReactivation = retryPanel.ReactivatePinnedAsync(1);
        generation.SetValue(retryPanel, 2);
        query.Text = "new session query";
        Await(staleReactivation);
        Assert.Equal("new session query", query.Text);
        var closedReactivation = retryPanel.ReactivatePinnedAsync(2);
        retryPanel.Hide();
        Await(closedReactivation);
        Assert.False(retryPanel.IsVisible);
        Assert.Equal("new session query", query.Text);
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

    private static void CheckAbbreviations(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "abbreviations");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "Inbox", Snippets = [
            new() { Name = "First", Abbr = "hi" }, new() { Name = "Taken", Abbr = "hi2" }] });
        store.SaveCategory(new Category { Name = "Work", Snippets = [
            new() { Name = "Reply", Abbr = "HI" }, new() { Name = "Other", Abbr = "HI2" }] });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        try
        {
            Assert.Equal("2", manager.ConflictCount.Text);
            Assert.Contains("Work / Reply", manager.AbbrConflict.Text);
            Assert.Equal($"{loc["Manager.AbbrConflicts"]} · 2", new ButtonAutomationPeer(manager.ConflictList).GetName());
            manager.FilterBox.Text = "First";
            typeof(ManagerWindow).GetMethod("ApplyFilter", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(manager, null);
            var items = manager.BuildConflictMenu().Items.OfType<MenuItem>().ToArray();
            Assert.Equal(4, items.Length);
            Assert.Equal("Work / Reply", items[1].Header);
            manager.SnippetName.Text = "Draft";
            using (new DialogAnswers("CancelButton")) items[1].RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Equal("Draft", manager.SnippetName.Text);
            using (new DialogAnswers("DiscardButton")) items[1].RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Empty(manager.FilterBox.Text);
            Assert.Equal("Reply", manager.SnippetName.Text);
            Assert.Equal("HI", manager.Abbr.SelectedText);
            string trigger = state.Settings.AbbrPrefix + "HI3";
            InvokeButton(manager.UseSuggestion, string.Format(loc["Manager.UseAbbr"], trigger));
            Assert.Equal("HI3", manager.Abbr.Text);
            Assert.Equal(trigger, manager.TriggerText.Text);
            Assert.Equal("1", manager.ConflictCount.Text);
            Assert.Equal("HI", store.LoadAll()[1].Snippets[0].Abbr);
            manager.Abbr.Text = " HI3 ";
            Save(manager);
            Assert.Equal("HI3", store.LoadAll()[1].Snippets[0].Abbr);
            Assert.Single(state.AbbrConflicts);
            manager.BuildConflictMenu().Items.OfType<MenuItem>().First().RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            InvokeButton(manager.ClearAbbr, loc["Common.Clear"]);
            Assert.Equal(loc["Manager.AbbrEmpty"], manager.TriggerHint.Text);
            Assert.Equal(state.Settings.AbbrPrefix + "qm", manager.TriggerText.Text);
            Assert.Equal(Visibility.Collapsed, manager.ConflictList.Visibility);
            Save(manager);
            Assert.Empty(state.AbbrConflicts);
        }
        finally
        {
            using var answers = new DialogAnswers();
            manager.Close();
        }
    }

    private static void CheckOrganization(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "organize");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "Inbox", Snippets = [
            new() { Name = "One" }, new() { Name = "Two" }, new() { Name = "Three" }] });
        store.SaveCategory(new Category { Name = "Other" });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        try
        {
            var categoryMenu = Assert.IsType<ContextMenu>(manager.BuildCategoryMenu(manager.Categories.ContextMenu));
            Assert.Same(manager.Categories.ContextMenu, categoryMenu);
            var commands = categoryMenu.Items.OfType<MenuItem>().ToArray();
            Assert.Equal("Inbox", commands[0].Header);
            Assert.Equal(loc["Manager.RenameCategory"], commands[1].Header);
            Assert.Equal(7, commands[2].Items.Count);
            var blue = Assert.IsType<MenuItem>(commands[2].Items[2]);
            blue.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Equal("#5B9BD5", store.LoadAll()[0].Color);
            Assert.False(commands[3].IsEnabled);
            Assert.True(commands[4].IsEnabled);
            Assert.False(manager.CategoryUp.IsEnabled);
            InvokeButton(manager.CategoryDown, loc["Manager.CategoryDown"]);
            Assert.Equal("Inbox", store.LoadAll()[1].Name);
            Assert.False(manager.CategoryDown.IsEnabled);
            InvokeButton(manager.SnippetDown, loc["Manager.SnippetDown"]);
            Assert.Equal(1, manager.Snippets.SelectedIndex);
            Save(manager);
            Assert.Equal(new[] { "Two", "One", "Three" }, store.LoadAll()[1].Snippets.Select(x => x.Name));
            manager.FilterBox.Text = "o";
            Assert.False(manager.SnippetUp.IsEnabled);
            manager.ClearFilterButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            manager.Snippets.SelectedItems.Add(manager.Snippets.Items[0]);
            Assert.False(manager.SnippetUp.IsEnabled);
            Assert.Equal(string.Format(loc["Trash.Selected"], 2), manager.SelectionCount.Text);
            string label = $"{manager.SelectionCount.Text} · {loc["Manager.MoveTo"]}";
            Assert.Equal(label, UIElementAutomationPeer.CreatePeerForElement(manager.MoveButton).GetName());
            var destinations = manager.BuildDestinationMenu().Items.OfType<MenuItem>().ToArray();
            Assert.Equal(new[] { loc["Manager.NewCategory"] + "…", "Other" }, destinations.Select(x => x.Header));
            using (new DialogAnswers("CancelButton")) destinations[0].RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.Equal(2, manager.Snippets.SelectedItems.Count);
            using (new DialogAnswers("OkButton")) destinations[0].RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            var saved = store.LoadAll(strict: true);
            Assert.Equal("Three", Assert.Single(saved[1].Snippets).Name);
            Assert.Equal(new[] { "Two", "One" }, saved[2].Snippets.Select(x => x.Name));
            Assert.Equal(3, manager.Categories.Items.Count);
            manager.Categories.SelectedIndex = 2;
            manager.Snippets.SelectAll();
            manager.CategoryQuery.Text = "oTHer";
            manager.UpdateLayout();
            Assert.Single(manager.CategoryMatches.Items);
            var match = Assert.IsType<ListBoxItem>(manager.CategoryMatches.ItemContainerGenerator.ContainerFromIndex(0));
            var move = Assert.Single(RowText(match).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            Assert.Equal("Other", UIElementAutomationPeer.CreatePeerForElement(match)!.GetName());
            InvokeButton(move, $"{loc["Manager.MoveHere"]} · {manager.SelectionCount.Text} → Other");
            Assert.Empty(manager.CategoryQuery.Text);
            Assert.Equal(2, manager.Categories.SelectedIndex);
            var moved = store.LoadAll(strict: true);
            Assert.Equal(new[] { "Two", "One" }, moved[0].Snippets.Select(x => x.Name));
            Assert.Empty(moved[2].Snippets);
        }
        finally { manager.Close(); }
    }

    private static void CheckManagerFilters(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "filters");
        var store = new Store(state.Settings.DataFolder);
        var rows = new List<Snippet>
        {
            new() { Name = "Plain", Body = "match" },
            new() { Name = "Welcome", Abbr = "hi", Body = "match", UseVariables = true },
            new() { Name = "Other", Body = "match", UseVariables = true },
            new() { Name = "Image", ImagePath = store.SaveImage(new byte[] { 1, 2, 3 }, ".png") },
            new() { Name = "Query", Body = "select", CodeFormat = "sql" }
        };
        store.SaveCategory(new Category { Name = "Replies", Snippets = rows });
        state.ReloadData();
        state.ToggleFavorite(rows[1].Id);
        state.ToggleFavorite(rows[4].Id);
        state.RecordUse(rows[2].Id);
        state.RecordUse(rows[1].Id);
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        manager.UpdateLayout();
        var list = manager.Snippets;
        void Open() => InvokeButton(manager.AdvancedButton, loc["Manager.Advanced"]);
        void Choose(WrapPanel group, int index, string name)
        {
            var chip = (RadioButton)group.Children[index];
            var peer = UIElementAutomationPeer.CreatePeerForElement(chip)!;
            Assert.Contains(loc[name], peer.GetName());
            ((ISelectionItemProvider)peer.GetPattern(PatternInterface.SelectionItem)!).Select();
        }
        void Apply(int count) => InvokeButton(manager.ApplyChoices, string.Format(loc["Manager.ShowMatches"], count));
        string Only() => Assert.IsType<Snippet>(Assert.Single(list.Items)).Name;
        try
        {
            manager.FilterBox.Text = "match";
            Open();
            Assert.True(manager.AdvancedPane.IsVisible);
            Assert.True(manager.ApplyChoices.TranslatePoint(new Point(0, manager.ApplyChoices.ActualHeight), manager).Y <= manager.ActualHeight);
            Choose(manager.KindChoices, 3, "Manager.Variables");
            Choose(manager.StarChoices, 1, "Search.Favorites");
            Choose(manager.UsageChoices, 3, "Manager.UsedWeek");
            Apply(1);
            Assert.Equal("Welcome", Only());
            Assert.Equal("1/5", manager.ResultCount.Text);
            Assert.Contains(loc["Manager.UsedWeek"], manager.FilterSummary.Text);
            Assert.False(manager.SnippetUp.IsEnabled);
            manager.Body.Text = "match draft";
            Open();
            Choose(manager.KindChoices, 2, "Manager.ImageSection");
            using (new DialogAnswers("CancelButton")) Apply(0);
            Assert.Equal("Welcome", Only());
            Assert.Equal("match draft", manager.Body.Text);
            Assert.Contains(loc["Manager.Variables"], manager.FilterSummary.Text);
            Save(manager);
            InvokeButton(manager.ResetFilters, loc["Manager.ResetFilters"]);
            Assert.Equal("match", manager.FilterBox.Text);
            Assert.Equal(3, list.Items.Count);
            InvokeButton(manager.ClearFilterButton, loc["Common.Clear"]);
            list.SelectAll();
            Open();
            Choose(manager.KindChoices, 3, "Manager.Variables");
            Apply(2);
            Assert.Equal(2, list.SelectedItems.Count);
            Open();
            Choose(manager.StarChoices, 2, "Manager.NotFavorite");
            Apply(1);
            Assert.Equal("Other", Only());
            var row = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(0));
            var star = Assert.Single(RowText(row).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            InvokeButton(star, loc["Ctx.Favorite"]);
            Assert.Empty(list.Items);
            Assert.True(manager.NoMatches.IsVisible);
            Assert.False(manager.DeleteButton.IsEnabled);
            Open();
            InvokeButton(manager.ClearChoices, loc["Manager.ResetFilters"]);
            Choose(manager.KindChoices, 2, "Manager.ImageSection");
            Choose(manager.UsageChoices, 2, "Manager.NeverUsed");
            Apply(1);
            Assert.Equal("Image", Only());
            InvokeButton(manager.FavoritesTab, loc["Search.Favorites"]);
            Open();
            Assert.False(manager.StarChoices.IsVisible);
            Choose(manager.KindChoices, 4, "Manager.Code");
            Apply(1);
            Assert.Single(manager.ShortcutRows.Items);
            InvokeButton(manager.RecentTab, loc["Search.Recents"]);
            Assert.Equal(2, manager.ShortcutRows.Items.Count);
            InvokeButton(manager.LibraryTab, loc["Manager.Categories"]);
            Assert.Equal("Image", Only());
            manager.SelectSnippet(rows[0].Id);
            Assert.Equal(5, list.Items.Count);
            Assert.Equal("Plain", manager.SnippetName.Text);
            Open();
            Choose(manager.UsageChoices, 4, "Manager.Inactive");
            Assert.Equal(string.Format(loc["Manager.ShowMatches"], 0), manager.MatchCount.Text);
            InvokeButton(manager.CancelAdvanced, loc["Dialog.Cancel"]);
            Assert.Equal(5, list.Items.Count);
        }
        finally
        {
            if (manager.UnsavedHint.IsVisible) Save(manager);
            manager.Close();
        }
    }

    private static void CheckManagerSort(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "manager-sort");
        var store = new Store(state.Settings.DataFolder);
        var date = DateTimeOffset.UtcNow.AddDays(-30);
        var items = Enumerable.Range(0, 16).Select(i => new Snippet
        {
            Name = $"Item {i}", Body = i < 3 ? "match" : "other", UpdatedAt = date.AddDays(i)
        }).ToList();
        store.SaveCategory(new Category { Name = "Work", Snippets = items });
        store.SaveCategory(new Category { Name = "Archive" });
        state.ReloadData();
        state.RecordUse(items[2].Id);
        state.RecordUse(items[2].Id);
        Assert.True(SpinWait.SpinUntil(() => DateTimeOffset.UtcNow > state.Usage.LastUsedOf(items[2].Id), 1000));
        state.RecordUse(items[1].Id);
        foreach (var item in items.Take(3)) state.ToggleFavorite(item.Id);

        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        var list = manager.Snippets;
        void Sort(string key)
        {
            var menu = manager.BuildSortMenu();
            var item = Assert.Single(menu.Items.OfType<MenuItem>(), mi => (string)mi.Header == loc["Manager." + key]);
            item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            manager.UpdateLayout();
        }
        IEnumerable<string> Order() => list.Items.Cast<Snippet>().Select(sn => sn.Id);
        try
        {
            Assert.Equal(loc["Manager.Sort"] + " · " + loc["Manager.DefaultOrder"],
                UIElementAutomationPeer.CreatePeerForElement(manager.SortButton)!.GetName());
            Assert.Contains(items[0].UpdatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), manager.ModifiedStat.Text);
            list.SelectedItems.Add(list.Items[1]);
            manager.Body.Text = "match draft";
            Sort("UseCount");
            Assert.Equal(new[] { items[2].Id, items[1].Id, items[0].Id }, Order().Take(3));
            Assert.Equal(2, list.SelectedItems.Count);
            Assert.Equal("match draft", manager.Body.Text);
            Assert.Equal(items[0].Id, Assert.IsType<Snippet>(list.SelectedItem).Id);
            Assert.False(manager.SnippetDown.IsEnabled);
            var first = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(0));
            Assert.Contains(RowText(first), t => t.IsVisible && t.Text == loc["Manager.UseCount"] + " · 2");
            Assert.True(manager.BeginSnippetDrag());
            Assert.Null(manager.PreviewSnippetDrop(list, first, 1));
            Assert.Equal(loc["Manager.ManualHint"], manager.MoveMessage.Text);
            manager.EndSnippetDrag();
            Sort("Ascending");
            Assert.Equal(items[2].Id, Order().Last());
            Sort("LastUsed");
            Assert.Equal(new[] { items[1].Id, items[2].Id, items[0].Id }, Order().Take(3));
            Sort("Ascending");
            Assert.Equal(new[] { items[2].Id, items[1].Id, items[0].Id }, Order().Take(3));
            Sort("Modified");
            Assert.Equal(items.AsEnumerable().Reverse().Select(sn => sn.Id), Order());
            var last = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(15));
            Assert.True(last.TranslatePoint(new Point(0, last.ActualHeight), list).Y <= list.ActualHeight + 1);
            manager.FilterBox.Text = "match";
            Sort("Ascending");
            Assert.Equal(items.Take(3).Select(sn => sn.Id), Order());
            Assert.Equal("match draft", manager.Body.Text);
            Sort("Descending");
            Save(manager);
            Assert.Equal(items[0].Id, Order().First());
            Assert.Equal(items.Select(sn => sn.Id), store.LoadAll()[0].Snippets.Select(sn => sn.Id));
            Assert.True(manager.HandleLibraryKey(Key.D2, ModifierKeys.Control));
            Sort("UseCount");
            var favorite = Assert.IsType<ListBoxItem>(manager.ShortcutRows.ItemContainerGenerator.ContainerFromIndex(0));
            Assert.Contains(RowText(favorite), t => t.Text == items[2].Name);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            manager.FilterBox.Clear();
            Sort("DefaultOrder");
            Assert.Equal(items.Select(sn => sn.Id), Order());
            Assert.Equal(2, list.SelectedItems.Count);
            Sort("UseCount");
            Assert.True(manager.BeginSnippetDrag());
            var target = Assert.IsType<ListBoxItem>(manager.Categories.ItemContainerGenerator.ContainerFromIndex(1));
            var drop = manager.PreviewSnippetDrop(manager.Categories, target, 1);
            Assert.True(manager.CommitSnippetDrop(drop!.Value));
            manager.EndSnippetDrag();
            Assert.Equal(items.Take(2).Select(sn => sn.Id), store.LoadAll()[1].Snippets.Select(sn => sn.Id));
        }
        finally
        {
            if (manager.UnsavedHint.IsVisible) Save(manager);
            manager.Close();
        }
    }

    private static void CheckManagerShortcuts(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "manager-shortcuts");
        var store = new Store(state.Settings.DataFolder);
        var items = Enumerable.Range(1, 16).Select(i => new Snippet { Name = $"Reply {i}", Body = $"Body {i}" }).ToList();
        store.SaveCategory(new Category { Name = "Sales", Snippets = items });
        var other = new Snippet { Name = "Reply 1", Abbr = "other", Body = "Different\nFollow up" };
        store.SaveCategory(new Category { Name = "Inbox", Snippets = [other] });
        store.SaveCategory(new Category { Name = "Archive" });
        state.ReloadData();
        foreach (var item in items) state.RecordUse(item.Id);
        state.RecordUse(other.Id);
        state.RecordUse(other.Id);
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        manager.UpdateLayout();
        try
        {
            var first = Assert.IsType<ListBoxItem>(manager.Snippets.ItemContainerGenerator.ContainerFromIndex(0));
            var star = Assert.Single(RowText(first).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            manager.SnippetName.Text = "Draft";
            InvokeButton(star, loc["Ctx.Favorite"]);
            Assert.True(state.IsFavorite(items[0].Id));
            Assert.Equal(loc["Ctx.Unfavorite"], UIElementAutomationPeer.CreatePeerForElement(star).GetName());
            Assert.Equal("Draft", manager.SnippetName.Text);
            Assert.True(manager.HandleLibraryKey(Key.D1, ModifierKeys.Control));
            Assert.Equal(9, manager.ShortcutRows.Items.Count);
            manager.UpdateLayout();
            Button RowAction(int index, string name)
            {
                var row = Assert.IsType<ListBoxItem>(manager.ShortcutRows.ItemContainerGenerator.ContainerFromIndex(index));
                return Assert.Single(RowText(row).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct(),
                    b => UIElementAutomationPeer.CreatePeerForElement(b).GetName().Contains(name));
            }
            InvokeButton(RowAction(0, loc["Ctx.Favorite"]), loc["Ctx.Favorite"]);
            Assert.True(state.IsFavorite(other.Id));
            InvokeButton(manager.FavoritesTab, loc["Search.Favorites"]);
            Assert.Equal(2, manager.ShortcutRows.Items.Count);
            manager.ShortcutQuery.Text = "missing";
            Assert.True(manager.ShortcutEmpty.IsVisible);
            manager.ShortcutQuery.Text = "other";
            manager.UpdateLayout();
            Assert.Single(manager.ShortcutRows.Items);
            var open = RowAction(0, "Inbox");
            string label = UIElementAutomationPeer.CreatePeerForElement(open).GetName();
            using (new DialogAnswers("CancelButton")) InvokeButton(open, label);
            Assert.Equal("Draft", manager.SnippetName.Text);
            Assert.True(manager.ShortcutRows.IsVisible);
            using (new DialogAnswers("DiscardButton")) InvokeButton(RowAction(0, "Inbox"), label);
            Assert.True(manager.LibraryPane.IsVisible);
            Assert.Equal(other.Id, Assert.IsType<Snippet>(manager.Snippets.SelectedItem).Id);
            manager.Categories.SelectedIndex = 0;
            manager.Snippets.SelectAll();
            void BatchFavorite(string action)
            {
                var menu = Assert.IsType<ContextMenu>(typeof(ManagerWindow).GetMethod("PopulateSelectionMenu",
                    BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(manager, null));
                var command = Assert.Single(menu.Items.OfType<MenuItem>(), mi => (string)mi.Header == action);
                command.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            }
            BatchFavorite(loc["Ctx.Favorite"]);
            Assert.All(items, item => Assert.True(state.IsFavorite(item.Id)));
            Assert.True(manager.HandleLibraryKey(Key.D2, ModifierKeys.Control));
            Assert.Equal(17, manager.ShortcutRows.Items.Count);
            var rows = manager.ShortcutRows;
            rows.ScrollIntoView(rows.Items[^1]);
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            manager.UpdateLayout();
            var last = Assert.IsType<ListBoxItem>(rows.ItemContainerGenerator.ContainerFromIndex(16));
            Assert.True(last.TranslatePoint(new Point(0, last.ActualHeight), rows).Y <= rows.ActualHeight + 1);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            BatchFavorite(loc["Ctx.Unfavorite"]);
            Assert.Single(state.Favorites());
            Assert.True(state.IsFavorite(other.Id));

            Assert.Equal(items.Count, manager.Snippets.SelectedItems.Count);
            InvokeButton(manager.GlobalTab, loc["Search.SearchAll"]);
            Assert.Equal(17, rows.Items.Count);
            Assert.Contains("2", manager.GlobalSummary.Text);
            rows.ScrollIntoView(rows.Items[^1]);
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            manager.UpdateLayout();
            last = Assert.IsType<ListBoxItem>(rows.ItemContainerGenerator.ContainerFromIndex(16));
            Assert.True(last.TranslatePoint(new Point(0, last.ActualHeight), rows).Y <= rows.ActualHeight + 1);
            var check = Assert.IsType<CheckBox>(rows.ItemTemplate.FindName("GlobalCheck",
                TreeSearch.FindAncestor<ContentPresenter>(RowAction(16, "Inbox"))));
            var peer = UIElementAutomationPeer.CreatePeerForElement(check);
            Assert.Contains("Inbox", peer.GetName());
            ((IToggleProvider)peer.GetPattern(PatternInterface.Toggle)).Toggle();
            manager.UpdateLayout();
            Assert.True(manager.GlobalActions.IsVisible);
            Assert.Contains(string.Format(loc["Trash.Selected"], 1), manager.GlobalSummary.Text);
            InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
            Assert.Contains(string.Format(loc["Trash.Selected"], 17), manager.GlobalSummary.Text);
            rows.ScrollIntoView(rows.Items[^1]);
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            manager.UpdateLayout();
            last = Assert.IsType<ListBoxItem>(rows.ItemContainerGenerator.ContainerFromIndex(16));
            Assert.True(last.TranslatePoint(new Point(0, last.ActualHeight), rows).Y <= rows.ActualHeight + 1);
            InvokeButton(manager.GlobalStar, loc["Ctx.Favorite"]);
            Assert.Equal(17, state.Favorites().Count);
            InvokeButton(manager.GlobalStar, loc["Ctx.Unfavorite"]);
            Assert.Empty(state.Favorites());
            manager.ShortcutQuery.Text = "Inbox";
            Assert.Contains(string.Format(loc["Trash.Selected"], 1), manager.GlobalSummary.Text);
            manager.ShortcutQuery.Clear();
            Assert.Contains(string.Format(loc["Trash.Selected"], 1), manager.GlobalSummary.Text);
            InvokeButton(manager.GlobalClear, loc["Manager.Unselect"]);
            Assert.False(manager.GlobalActions.IsVisible);
            manager.ShortcutQuery.Text = "Reply 1";
            Assert.Equal(9, rows.Items.Count);
            var old = new TrashEntry { Category = "Earlier", Snippet = other, DeletedAt = DateTimeOffset.UtcNow.AddHours(-1) };
            store.SaveTrash([old]);
            InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
            var delete = string.Format(loc["Manager.DeleteSelected"], 9);
            using (new DialogAnswers("CancelButton")) InvokeButton(manager.GlobalDelete, delete);
            Assert.Single(store.LoadTrash());
            Assert.True(manager.GlobalActions.IsVisible);
            using (new DialogAnswers("OkButton")) InvokeButton(manager.GlobalDelete, delete);
            Assert.Empty(rows.Items);
            Assert.True(manager.ReviewDeleted.IsVisible);
            Assert.Contains("Sales (8)", manager.DeletedNames.Text);
            Assert.Contains("Inbox (1)", manager.DeletedNames.Text);
            Assert.Equal(8, store.LoadAll(strict: true).Sum(c => c.Snippets.Count));
            var trash = store.LoadTrash().Where(t => t.Category != "Earlier").ToList();
            Assert.Equal(9, trash.Count);
            var time = Assert.Single(trash.Select(t => t.DeletedAt).Distinct());
            Assert.True(manager.UndoButton.TranslatePoint(new Point(0, manager.UndoButton.ActualHeight), manager).Y <= manager.ActualHeight);
            InvokeButton(manager.UndoButton, loc["Manager.UndoDelete"]);
            Assert.Equal("Reply 1", manager.ShortcutQuery.Text);
            Assert.Equal(9, rows.Items.Count);
            Assert.Equal("Earlier", Assert.Single(store.LoadTrash()).Category);
            Assert.Equal(items.Select(sn => sn.Id), store.LoadAll(strict: true).Single(c => c.Name == "Sales").Snippets.Select(sn => sn.Id));
            Assert.Equal(other.Id, Assert.Single(store.LoadAll(strict: true).Single(c => c.Name == "Inbox").Snippets).Id);
            manager.ShortcutQuery.Text = "Sales";
            Assert.Equal(items.Count, rows.Items.Count);
            manager.ShortcutQuery.Text = "follow";
            manager.UpdateLayout();
            Assert.Single(rows.Items);
            var match = Assert.IsType<ListBoxItem>(rows.ItemContainerGenerator.ContainerFromIndex(0));
            Assert.Contains("Follow up", RowText(match).Select(Highlight.GetText));
            Assert.Contains(RowText(match).SelectMany(t => t.Inlines.OfType<Run>()),
                r => r.Text == "Follow" && r.FontWeight == FontWeights.Bold);
            Assert.Contains("Inbox", UIElementAutomationPeer.CreatePeerForElement(match).GetName());
            var move = RowAction(0, loc["Manager.MoveTo"]);
            Assert.True(move.IsVisible);
            var destinations = manager.BuildDestinationMenu(move).Items.OfType<MenuItem>().ToList();
            Assert.DoesNotContain(destinations, m => Equals(m.Header, "Inbox"));
            Assert.True(manager.PopulateResultMenu(match.DataContext));
            var moveMenu = rows.ContextMenu!.Items.OfType<MenuItem>().Single(m => Equals(m.Header, loc["Manager.MoveTo"]));
            var targets = moveMenu.Items.OfType<MenuItem>().ToArray();
            Assert.DoesNotContain(targets, m => Equals(m.Header, "Inbox"));
            targets.Single(m => Equals(m.Header, "Sales")).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            manager.UpdateLayout();
            Assert.True(rows.IsVisible);
            Assert.Single(rows.Items);
            var moved = RowAction(0, "Sales");
            InvokeButton(moved, UIElementAutomationPeer.CreatePeerForElement(moved).GetName());
            Assert.Equal(other.Id, Assert.IsType<Snippet>(manager.Snippets.SelectedItem).Id);
            Assert.Equal(17, manager.Snippets.Items.Count);
            Assert.True(manager.HandleLibraryKey(Key.D3, ModifierKeys.Control));
            Assert.Equal("follow", manager.ShortcutQuery.Text);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            Assert.Equal(17, rows.Items.Count);

            void MoveChecks(string destination)
            {
                InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
                var menu = manager.BuildDestinationMenu(manager.GlobalMove);
                menu.Items.OfType<MenuItem>().Single(m => Equals(m.Header, destination))
                    .RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                manager.UpdateLayout();
                Assert.False(manager.GlobalActions.IsVisible);
            }
            Category? Hover(string destination)
            {
                manager.UpdateLayout();
                var targets = manager.ResultTargets;
                var row = Enumerable.Range(0, targets.Items.Count)
                    .Select(i => Assert.IsType<ListBoxItem>(targets.ItemContainerGenerator.ContainerFromIndex(i)))
                    .Single(r => UIElementAutomationPeer.CreatePeerForElement(r).GetName().StartsWith(destination));
                return manager.PreviewResultDrop(row.DataContext);
            }
            manager.ShortcutQuery.Text = "follow";
            Assert.True(manager.BeginResultDrag(rows.Items[0]));
            Assert.Null(Hover("Sales"));
            Assert.Null(manager.PreviewResultDrop(null));
            Assert.False(manager.EndResultDrag(null));
            Assert.False(manager.ResultDropPanel.IsVisible);
            Assert.Equal("follow", manager.ShortcutQuery.Text);
            Assert.True(manager.BeginResultDrag(rows.Items[0]));
            Assert.True(manager.EndResultDrag(Hover("Inbox")));
            Assert.Equal("follow", manager.ShortcutQuery.Text);
            Assert.Equal(other.Id, Assert.Single(store.LoadAll().Single(c => c.Name == "Inbox").Snippets).Id);
            manager.ShortcutQuery.Clear();
            InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
            Assert.True(manager.BeginResultDrag(rows.Items[0]));
            Assert.NotNull(Hover("Sales"));
            Assert.Equal(string.Format(loc["Manager.DropIn"], 1, "Sales"), manager.ResultDropMessage.Text);
            var archive = Hover("Archive");
            Assert.Equal(string.Format(loc["Manager.DropIn"], 17, "Archive"), manager.ResultDropMessage.Text);
            Assert.True(manager.EndResultDrag(archive));
            manager.UpdateLayout();
            Assert.False(manager.GlobalActions.IsVisible);
            Assert.Equal(string.Format(loc["Manager.Moved"], 17, "Archive"), manager.MoveMessage.Text);
            var archived = store.LoadAll().Single(c => c.Name == "Archive");
            Assert.Equal(items.Select(s => s.Id).Append(other.Id), archived.Snippets.Select(s => s.Id));
            Assert.Equal(17, store.LoadAll().Sum(c => c.Snippets.Count));
            Assert.True(manager.MoveUndoBar.IsVisible);
            Assert.Contains("Sales (16)", manager.MoveOrigins.Text);
            Assert.Contains("Inbox (1)", manager.MoveOrigins.Text);
            InvokeButton(manager.MoveDetailsButton, loc["Manager.MoveDetails"]);
            Assert.Contains("Sales (16)  →  Archive", manager.MoveDetails.Text);
            Assert.Contains("16.  Reply 16", manager.MoveDetails.Text);
            Assert.True(manager.UndoMoveButton.TranslatePoint(new Point(0, manager.UndoMoveButton.ActualHeight), manager).Y <= manager.ActualHeight);
            using (new FileStream(Path.Combine(store.Root, "Inbox.json"), FileMode.Open, FileAccess.Read, FileShare.None))
            using (new DialogAnswers("OkButton"))
                InvokeButton(manager.UndoMoveButton, loc["Manager.UndoMove"]);
            Assert.True(manager.MoveUndoBar.IsVisible);
            Assert.Equal(16, store.LoadAll(strict: true).Single(c => c.Name == "Sales").Snippets.Count);
            InvokeButton(manager.UndoMoveButton, loc["Manager.UndoMove"]);
            Assert.False(manager.MoveUndoBar.IsVisible);
            var restored = store.LoadAll(strict: true);
            Assert.Equal(items.Select(sn => sn.Id), restored.Single(c => c.Name == "Sales").Snippets.Select(sn => sn.Id));
            Assert.Equal(other.Id, Assert.Single(restored.Single(c => c.Name == "Inbox").Snippets).Id);
            Assert.Empty(restored.Single(c => c.Name == "Archive").Snippets);
            Assert.Contains(string.Format(loc["Trash.Restored"], 17), manager.MoveMessage.Text);

            manager.ShortcutQuery.Text = "Reply 1";
            MoveChecks("Archive");
            using (new FileStream(Path.Combine(store.Root, "Archive.json"), FileMode.Open, FileAccess.Read, FileShare.None))
            using (new DialogAnswers("OkButton"))
                InvokeButton(manager.UndoMoveButton, loc["Manager.UndoMove"]);
            Assert.True(manager.MoveUndoBar.IsVisible);
            InvokeButton(manager.UndoMoveButton, loc["Manager.UndoMove"]);
            Assert.Equal("Reply 1", manager.ShortcutQuery.Text);
            restored = store.LoadAll(strict: true);
            Assert.Equal(items.Select(sn => sn.Id), restored.Single(c => c.Name == "Sales").Snippets.Select(sn => sn.Id));
            Assert.Equal(17, restored.Sum(c => c.Snippets.Count));
            manager.ShortcutQuery.Clear();
            MoveChecks("Archive");
            manager.ShortcutQuery.Text = "follow";
            MoveChecks("Inbox");
            manager.ShortcutQuery.Clear();
            MoveChecks("Archive");
            Assert.Equal(string.Format(loc["Manager.Moved"], 1, "Archive"), manager.MoveMessage.Text);
            Assert.Equal(17, store.LoadAll().Single(c => c.Name == "Archive").Snippets.Count);

            Assert.Contains("Inbox", manager.MoveOrigins.Text);
            InvokeButton(manager.UndoMoveButton, loc["Manager.UndoMove"]);
            Assert.Equal(items.Select(sn => sn.Id), store.LoadAll(strict: true).Single(c => c.Name == "Archive").Snippets.Select(sn => sn.Id));
            MoveChecks("Archive");
            manager.ShortcutQuery.Text = "follow";
            MoveChecks("Inbox");
            manager.ShortcutQuery.Text = "Reply 1";
            InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
            using (new DialogAnswers("OkButton")) InvokeButton(manager.GlobalDelete, delete);
            trash = store.LoadTrash().Where(t => t.Category != "Earlier").ToList();
            time = Assert.Single(trash.Select(t => t.DeletedAt).Distinct());
            var review = new TrashDialog { ShowActivated = false, ShowInTaskbar = false };
            review.SourceInitialized += (_, _) => { review.Left = -32000; review.Top = -32000; };
            review.ReviewBatch(time, trash.Select(t => t.Snippet.Id));
            review.Show();
            try
            {
                Assert.Equal(9, review.Items.SelectedItems.Count);
                Assert.False(review.DeleteButton.IsVisible);
                Assert.False(review.EmptyButton.IsVisible);
                review.Query.Text = "Inbox";
                Assert.Single(review.Items.SelectedItems);
                review.RestoreButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(other.Id, Assert.Single(store.LoadAll(strict: true).Single(c => c.Name == "Inbox").Snippets).Id);
                Assert.Equal(9, store.LoadTrash().Count);
            }
            finally { review.Close(); }
        }
        finally { manager.Close(); }
    }

    private static void CheckResultPreview(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "result-preview");
        var store = new Store(state.Settings.DataFolder);
        using var stream = new MemoryStream();
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(ManagerWindow.ShotsPicture()));
        encoder.Save(stream);
        var picture = new Snippet { Name = "Needle", ImagePath = store.SaveImage(stream.ToArray(), ".png") };
        var text = new Snippet { Name = "Same", Body = new string('\n', 60) + "Needle in a long reply" };
        store.SaveCategory(new Category { Name = "Sales", Snippets = [new() { Name = "Same", Body = "Needle" }] });
        store.SaveCategory(new Category { Name = "Inbox", Snippets = [text, picture] });
        state.ReloadData();
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        try
        {
            manager.SnippetName.Text = "Pending";
            InvokeButton(manager.GlobalTab, loc["Search.SearchAll"]);
            manager.ShortcutQuery.Text = "needle";
            InvokeButton(manager.GlobalAll, loc["Manager.SelectAll"]);
            var list = manager.ShortcutRows;
            list.ScrollIntoView(list.Items[1]);
            manager.UpdateLayout();
            var row = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(1));
            Assert.False(manager.PopulateResultMenu(null));
            void InvokeResultMenu(string key)
            {
                Assert.True(manager.PopulateResultMenu(list.Items[1]));
                var commands = list.ContextMenu!.Items.OfType<MenuItem>().ToArray();
                Assert.Contains("Inbox", Assert.IsType<string>(commands[0].Header));
                Assert.False(commands[0].IsEnabled);
                commands.Single(m => Equals(m.Header, loc[key])).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                manager.UpdateLayout();
            }
            var edit = Assert.Single(RowText(row).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct(),
                b => UIElementAutomationPeer.CreatePeerForElement(b).GetName() == loc["Ctx.Edit"]);
            using (new DialogAnswers("CancelButton")) InvokeButton(edit, loc["Ctx.Edit"]);
            Assert.Equal("Pending", manager.SnippetName.Text);
            InvokeResultMenu("Ctx.Favorite");
            Assert.True(state.IsFavorite(text.Id));
            Assert.False(state.IsFavorite(picture.Id));
            InvokeResultMenu("Ctx.Unfavorite");
            Assert.False(state.IsFavorite(text.Id));
            Assert.Contains(string.Format(loc["Trash.Selected"], 3), manager.GlobalSummary.Text);
            InvokeResultMenu("Trash.Preview");
            Assert.True(manager.ResultPreview.IsVisible);
            Assert.Contains("Inbox", manager.ResultDetail.Text);
            using (new DialogAnswers("CancelButton")) InvokeResultMenu("Ctx.Edit");
            Assert.Equal("Pending", manager.SnippetName.Text);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            list.ScrollIntoView(list.Items[1]);
            manager.UpdateLayout();
            row = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(1));
            var preview = Assert.Single(RowText(row).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct(),
                b => UIElementAutomationPeer.CreatePeerForElement(b).GetName() == loc["Trash.Preview"]);
            InvokeButton(preview, loc["Trash.Preview"]);
            Assert.True(manager.ResultPreview.IsVisible);
            Assert.Contains("Inbox", manager.ResultDetail.Text);
            Assert.Equal("Needle", manager.ResultText.SelectedText);
            Assert.True(manager.ResultText.VerticalOffset > 0);
            Assert.Equal("Pending", manager.SnippetName.Text);
            InvokeButton(manager.NextResult, loc["Manager.NextSnippet"]);
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (manager.ResultImage.Source == null && timeout.ElapsedMilliseconds < 3000) Await(Task.Delay(10));
            Assert.NotNull(manager.ResultImage.Source);
            InvokeButton(manager.PreviousResult, loc["Manager.PreviousSnippet"]);
            Assert.Null(manager.ResultImage.Source);
            using (new DialogAnswers("CancelButton")) InvokeButton(manager.QuickEdit, loc["Ctx.Edit"]);
            Assert.True(manager.ResultPreview.IsVisible);
            using (new DialogAnswers("DiscardButton")) InvokeButton(manager.QuickEdit, loc["Ctx.Edit"]);
            Assert.True(manager.EditorPane.IsVisible);
            Assert.Equal(text.Id, Assert.IsType<Snippet>(manager.Snippets.SelectedItem).Id);
            Assert.Equal("2 / 3", manager.ResultPosition.Text);
            manager.Body.Text = "Needle revised";
            using (new DialogAnswers("CancelButton")) InvokeButton(manager.BackToResults, loc["Manager.BackResults"]);
            Assert.True(manager.ResultBar.IsVisible);
            Assert.Equal("Needle revised", manager.Body.Text);
            InvokeButton(manager.SaveButton, loc["Manager.Save"]);
            Assert.Equal("Needle revised", store.LoadAll(strict: true).Single(c => c.Name == "Inbox").Snippets[0].Body);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            Assert.False(manager.ResultBar.IsVisible);
            Assert.Equal("needle", manager.ShortcutQuery.Text);
            Assert.Equal(1, list.SelectedIndex);
            Assert.Contains(string.Format(loc["Trash.Selected"], 3), manager.GlobalSummary.Text);
        }
        finally { if (manager.UnsavedHint.IsVisible) Save(manager); manager.Close(); }
    }

    private static void CheckGroupedResults(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "result-groups");
        var store = new Store(state.Settings.DataFolder);
        var date = DateTimeOffset.UtcNow.AddDays(-30);
        var rows = Enumerable.Range(0, 16).Select(i => new Snippet
        {
            Name = $"Note {i}", UpdatedAt = date.AddDays(i), Body = i < 3 ? "shared" : "other"
        }).ToList();
        store.SaveCategory(new Category { Name = "Work", Snippets = rows.Take(2).ToList() });
        store.SaveCategory(new Category { Name = "Inbox", Snippets = rows.Skip(2).ToList() });
        state.ReloadData();
        state.RecordUse(rows[1].Id);
        state.RecordUse(rows[3].Id);
        state.RecordUse(rows[3].Id);
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        var list = manager.ShortcutRows;
        IEnumerable<string> Order() => list.Items.Cast<object>().Select(row =>
            (string)row.GetType().GetProperty("Id")!.GetValue(row)!);
        void Invoke(Button button) => InvokeButton(button, UIElementAutomationPeer.CreatePeerForElement(button).GetName());
        try
        {
            InvokeButton(manager.GlobalTab, loc["Search.SearchAll"]);
            Assert.True(manager.GroupResults.IsVisible && manager.OrderByUses.IsVisible && manager.OrderByModified.IsVisible);
            InvokeButton(manager.GroupResults, loc["Manager.GroupByCategory"]);
            Assert.Equal(2, list.Items.Groups!.Count);
            Assert.Equal(16, list.Items.Count);
            var pick = Assert.Single(RowText(list).Select(TreeSearch.FindAncestor<Button>).OfType<Button>()
                .Where(b => b.Name == "PickGroup" && b.DataContext == list.Items.Groups[0]).Distinct());
            InvokeButton(pick, $"{loc["Manager.SelectAll"]} · Work · 2");
            Assert.Contains(string.Format(loc["Trash.Selected"], 2), manager.GlobalSummary.Text);
            InvokeButton(manager.OrderByUses, loc["Manager.UseCount"]);
            Assert.Equal(new[] { rows[1].Id, rows[0].Id, rows[3].Id, rows[2].Id }, Order().Take(4));
            Assert.Equal(1, list.SelectedIndex);
            Invoke(manager.OrderByUses);
            Assert.Equal(rows[0].Id, Order().First());
            Assert.Equal(rows[3].Id, Order().Last());
            InvokeButton(manager.OrderByModified, loc["Manager.Modified"]);
            Assert.Equal(rows.Take(2).Reverse().Concat(rows.Skip(2).Reverse()).Select(r => r.Id), Order());
            list.ScrollIntoView(list.Items[^1]);
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            manager.UpdateLayout();
            var last = Assert.Single(RowText(list), t => t.Text == "Note 2");
            var container = Assert.IsType<ListBoxItem>(TreeSearch.FindAncestor<ListBoxItem>(last));
            Assert.InRange(container.TranslatePoint(new Point(0, container.ActualHeight), list).Y, 1, list.ActualHeight + 1);
            manager.ShortcutQuery.Text = "shared";
            manager.UpdateLayout();
            Assert.Equal(3, list.Items.Count);
            Assert.Equal(2, list.Items.Groups!.Count);
            Assert.Contains(string.Format(loc["Trash.Selected"], 2), manager.GlobalSummary.Text);
            Button Header(string name) => Assert.Single(RowText(list).Select(TreeSearch.FindAncestor<Button>)
                .OfType<Button>().Where(b => b.Name == "FoldGroup" && b.IsVisible &&
                    UIElementAutomationPeer.CreatePeerForElement(b).GetName().Contains(name)).Distinct());
            Assert.True(manager.GroupTools.IsVisible);
            InvokeButton(Header("Work"), $"{loc["Manager.FoldGroup"]} · Work · 2/2");
            Assert.False(manager.GlobalActions.IsVisible);
            Assert.Equal(rows[2].Id, Assert.Single(Order()));
            Assert.Contains(string.Format(loc["Search.Count.Hits"], 3), manager.GlobalSummary.Text);
            InvokeButton(manager.GlobalAll, loc["Manager.SelectExpanded"]);
            Assert.Contains(string.Format(loc["Trash.Selected"], 1), manager.GlobalSummary.Text);
            InvokeButton(manager.FoldAll, loc["Manager.FoldAll"]);
            Assert.Empty(list.Items);
            Assert.True(Header("Inbox").IsVisible);
            Assert.False(manager.ShortcutEmpty.IsVisible);
            Assert.False(manager.GlobalAll.IsEnabled);
            Assert.True(manager.HandleLibraryKey(Key.G, ModifierKeys.Control));
            Assert.False(manager.ResultBrowser.IsVisible);
            Assert.True(manager.CloseGroupPicker.IsVisible);
            manager.GroupQuery.Text = "no match";
            Assert.Empty(manager.GroupList.Items);
            Assert.NotEmpty(manager.GroupMiss.Text);
            manager.GroupQuery.Text = "nBo";
            manager.UpdateLayout();
            Assert.Single(manager.GroupList.Items);
            var jump = Assert.Single(RowText(manager.GroupList).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            InvokeButton(jump, "Inbox · 1");
            Assert.False(manager.GroupPicker.IsVisible);
            Assert.True(manager.ResultBrowser.IsVisible);
            Assert.Equal(rows[2].Id, Assert.Single(Order()));
            var target = Assert.Single(RowText(list), t => t.Text == "Note 2");
            Assert.InRange(target.TranslatePoint(new Point(0, target.ActualHeight), list).Y, 1, list.ActualHeight + 1);
            Assert.Equal(0, list.SelectedIndex);
            Assert.Equal("shared", manager.ShortcutQuery.Text);
            InvokeButton(Header("Work"), $"{loc["Manager.UnfoldGroup"]} · Work · 2");
            Assert.Equal(3, list.Items.Count);
            InvokeButton(manager.FoldAll, loc["Manager.FoldAll"]);
            InvokeButton(manager.FoldAll, loc["Manager.UnfoldAll"]);
            Assert.Equal(3, list.Items.Count);
            InvokeButton(manager.FindGroup, loc["Manager.FindCategory"]);
            Assert.True(manager.HandleLibraryKey(Key.Escape, ModifierKeys.None));
            Assert.False(manager.GroupPicker.IsVisible);
            Assert.Equal("shared", manager.ShortcutQuery.Text);
            const ModifierKeys ctrl = ModifierKeys.Control, batch = ctrl | ModifierKeys.Shift;
            bool Press(UIElement target, Key key)
            {
                var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(target), 0, key)
                    { RoutedEvent = Keyboard.PreviewKeyDownEvent };
                target.RaiseEvent(args);
                manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                manager.UpdateLayout();
                return args.Handled;
            }
            Assert.True(manager.ResultHints.IsVisible);
            Assert.True(Press(manager.ShortcutQuery, Key.F1));
            Assert.True(manager.ResultKeysPane.IsVisible);
            Assert.False(manager.ResultBrowser.IsVisible);
            Assert.Contains(RowText(manager.ResultKeysPane), t => t.Text == "Ctrl+Enter");
            Assert.True(Press(manager.CloseResultKeysButton, Key.Escape));
            Assert.True(manager.ResultBrowser.IsVisible);
            Assert.False(Press(manager.SnippetName, Key.F1));
            Assert.False(manager.HandleResultKey(Key.Space, ModifierKeys.None, false));
            Assert.False(manager.HandleResultKey(Key.A, ctrl, false));
            Assert.True(manager.HandleResultKey(Key.Up, ctrl, false));
            Assert.Equal(0, list.SelectedIndex);
            Assert.True(manager.HandleResultKey(Key.Enter, ctrl, false));
            Assert.True(manager.HandleResultKey(Key.Enter, ctrl, false, repeat: true));
            Assert.Contains(string.Format(loc["Trash.Selected"], 1), manager.GlobalSummary.Text);
            Assert.True(manager.HandleResultKey(Key.Down, ctrl, false));
            Assert.Equal(2, list.SelectedIndex);
            Assert.True(Press(list, Key.Space));
            Assert.Contains(string.Format(loc["Trash.Selected"], 2), manager.GlobalSummary.Text);
            Assert.False(manager.HandleResultKey(Key.Delete, ModifierKeys.None, false));
            using (new DialogAnswers("CancelButton")) Assert.True(Press(list, Key.Delete));
            Assert.Empty(store.LoadTrash());
            Assert.True(manager.HandleResultKey(Key.D, batch, false));
            Assert.True(state.IsFavorite(rows[1].Id));
            Assert.True(state.IsFavorite(rows[2].Id));
            Assert.True(manager.HandleResultKey(Key.D, batch, false));
            Assert.False(state.IsFavorite(rows[2].Id));
            Assert.True(manager.HandleResultKey(Key.A, ctrl, true));
            Assert.Contains(string.Format(loc["Trash.Selected"], 3), manager.GlobalSummary.Text);
            Assert.True(Press(list, Key.Escape));
            Assert.False(manager.GlobalActions.IsVisible);
            Assert.True(Press(manager.ShortcutQuery, Key.F6));
            Assert.Equal("shared", manager.ShortcutQuery.Text);
            list.SelectedIndex = 2;
            Assert.True(Press(list, Key.Space));
            list.SelectedIndex = 0;
            Assert.False(manager.HandleResultKey(Key.Down, ModifierKeys.Shift, false));
            Assert.True(manager.HandleResultKey(Key.Down, ModifierKeys.Shift, true));
            Assert.Equal(1, list.SelectedIndex);
            Assert.Contains(string.Format(loc["Trash.Selected"], 3), manager.GlobalSummary.Text);
            Assert.True(manager.HandleResultKey(Key.Down, ModifierKeys.Shift, true));
            Assert.True(manager.HandleResultKey(Key.Up, ModifierKeys.Shift, true));
            Assert.True(manager.HandleResultKey(Key.Up, ModifierKeys.Shift, true));
            Assert.Equal(0, list.SelectedIndex);
            Assert.Contains(string.Format(loc["Trash.Selected"], 2), manager.GlobalSummary.Text);
            Assert.True(Press(list, Key.Escape));
            InvokeButton(manager.FoldAll, loc["Manager.FoldAll"]);
            Assert.True(manager.HandleResultKey(Key.Down, ctrl, false));
            Assert.Equal(rows.Take(2).Reverse().Select(r => r.Id), Order());
            Assert.True(manager.HandleResultKey(Key.Down, ctrl, false));
            Assert.Equal(2, list.SelectedIndex);
            Invoke(manager.GroupResults);
            Assert.Null(list.Items.Groups);
            Assert.Equal(rows.Take(3).Reverse().Select(r => r.Id), Order());
            Assert.Equal("shared", manager.ShortcutQuery.Text);
            Assert.Equal(rows.Select(r => r.Id), store.LoadAll(strict: true).SelectMany(c => c.Snippets).Select(r => r.Id));
        }
        finally { manager.Close(); }
    }

    private static void CheckCreation(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "creation");
        var store = new Store(state.Settings.DataFolder);
        var source = new Snippet { Name = "Welcome", Body = "Hello", Abbr = "hi", UseVariables = true,
            OutputMode = "copy", CodeFormat = "sql" };
        var image = store.SaveImage(new byte[] { 1, 2, 3 }, ".png");
        store.SaveCategory(new Category { Name = "Sales", Snippets = new()
        {
            source, new() { Name = "Picture", ImagePath = image },
        } });
        store.SaveCategory(new Category { Name = "Other", Snippets = new() { new() { Name = "Welcome (2)", Body = "old" } } });
        state.ReloadData();
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.MaxHeight = 464;
        try
        {
            manager.FilterBox.Text = "hi";
            typeof(ManagerWindow).GetMethod("ApplyFilter", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(manager, null);
            Assert.True(manager.HandleCreationKey(Key.D, ModifierKeys.Control));
            Assert.Empty(manager.FilterBox.Text);
            var copy = Assert.IsType<Snippet>(manager.Snippets.SelectedItem);
            Assert.NotEqual(source.Id, copy.Id);
            Assert.Equal(1, manager.Snippets.SelectedIndex);
            Assert.Equal("Welcome (3)", manager.SnippetName.SelectedText);
            Assert.Equal(source.Body, copy.Body);
            Assert.Equal(source.OutputMode, copy.OutputMode);
            Assert.Equal(source.CodeFormat, copy.CodeFormat);
            Assert.True(copy.UseVariables);
            Assert.Empty(copy.Abbr);
            Assert.Contains("Welcome", manager.NameHintText.Text);
            manager.SnippetName.Text = "welcome";
            Assert.Contains("Sales", manager.NameHintText.Text);
            InvokeButton(manager.UseName, string.Format(loc["Manager.UseName"], "welcome (3)"));
            Assert.Equal("welcome (3)", manager.SnippetName.Text);
            Save(manager);
            Assert.False(manager.NameHint.IsVisible);
            InvokeButton(manager.DuplicateButton, loc["Manager.Duplicate"]);
            Assert.Equal("welcome (4)", manager.SnippetName.Text);
            using (new DialogAnswers("DiscardButton")) manager.Snippets.SelectedIndex = 0;
            Assert.Equal(3, manager.Snippets.Items.Count);
            Assert.True(manager.HandleCreationKey(Key.F2, ModifierKeys.None));
            Assert.Equal("Welcome", manager.SnippetName.SelectedText);
            manager.SnippetName.Text = "Greeting";
            Save(manager);
            Assert.Equal("Greeting", store.LoadAll()[0].Snippets[0].Name);
            manager.Snippets.SelectedIndex = 2;
            InvokeButton(manager.DuplicateButton, loc["Manager.Duplicate"]);
            var picture = Assert.IsType<Snippet>(manager.Snippets.SelectedItem);
            Assert.NotEqual(image, picture.ImagePath);
            Assert.True(File.Exists(store.ResolveImage(picture.ImagePath)));
            using (new DialogAnswers("DiscardButton")) manager.Snippets.SelectedIndex = 0;
            Assert.False(File.Exists(store.ResolveImage(picture.ImagePath)));
            Assert.True(File.Exists(store.ResolveImage(image)));
            Assert.True(manager.HandleCreationKey(Key.N, ModifierKeys.Control));
            Assert.Contains("Sales", manager.NameHintText.Text);
            Assert.Equal(loc["Manager.NewSnippetName"], manager.SnippetName.SelectedText);
            InvokeButton(manager.SnippetHeading, loc["Manager.AddSnippet"]);
            Assert.Equal(4, manager.Snippets.Items.Count);
            manager.SnippetName.Text = "New entry";
            Save(manager);
            Assert.Equal("New entry", store.LoadAll()[0].Snippets.Last().Name);
        }
        finally { manager.Close(); }
    }

    private static void CheckBatchSelection(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "batch");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "Sales", Snippets = new(
            new[] { "Old", "Reply A", "Reply B", "Reply C" }.Select(name => new Snippet { Name = name, Body = "details" })) });
        state.ReloadData();
        var manager = new ManagerWindow { Width = 680, ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        try
        {
            var list = manager.Snippets;
            manager.UpdateLayout();
            IToggleProvider Check(int index)
            {
                var row = Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromIndex(index));
                var text = RowText(row).First(t => t.Text == ((Snippet)row.DataContext).Name);
                var presenter = Assert.IsType<ContentPresenter>(TreeSearch.FindAncestor<ContentPresenter>(text));
                var check = Assert.IsType<CheckBox>(list.ItemTemplate.FindName("RowCheck", presenter));
                var peer = UIElementAutomationPeer.CreatePeerForElement(check)!;
                Assert.Equal(((Snippet)row.DataContext).Name, peer.GetName());
                return (IToggleProvider)peer.GetPattern(PatternInterface.Toggle)!;
            }
            Assert.Equal(ToggleState.On, Check(0).ToggleState);
            Check(3).Toggle();
            Check(2).Toggle();
            Assert.True(manager.BatchBar.IsVisible);
            Assert.Equal(3, list.SelectedItems.Count);
            manager.FilterBox.Text = "Reply";
            Assert.False(manager.BatchDelete.IsEnabled);
            typeof(ManagerWindow).GetMethod("ApplyFilter", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(manager, null);
            manager.UpdateLayout();
            Assert.Equal(ToggleState.Off, Check(0).ToggleState);
            Assert.Equal(ToggleState.On, Check(1).ToggleState);
            Assert.Equal(ToggleState.On, Check(2).ToggleState);
            Assert.Equal(string.Format(loc["Trash.Selected"], "2/3"), manager.BatchCount.Text);
            Assert.Same(manager.BatchMove, manager.BuildDestinationMenu().PlacementTarget);
            InvokeButton(manager.ReviewButton, $"{manager.BatchCount.Text} · {loc["Manager.Review"]}");
            Assert.True(manager.SelectionReview.IsVisible);
            Assert.Equal(new[] { "Reply B", "Reply C" }, manager.SelectionReview.Items.Cast<Snippet>().Select(x => x.Name));
            var reviewRow = Assert.IsType<ListBoxItem>(manager.SelectionReview.ItemContainerGenerator.ContainerFromIndex(1));
            var remove = Assert.Single(RowText(reviewRow).Select(TreeSearch.FindAncestor<Button>).OfType<Button>().Distinct());
            InvokeButton(remove, $"{loc["Manager.Unselect"]} · Reply C");
            Assert.False(manager.BatchBar.IsVisible);
            Assert.True(manager.EditorScroll.IsVisible);
            Assert.Equal("Reply B", Assert.IsType<Snippet>(Assert.Single(list.SelectedItems)).Name);
            Check(2).Toggle();
            InvokeButton(manager.KeepPrimary, loc["Manager.KeepOne"]);
            Assert.Single(list.SelectedItems);
            Check(2).Toggle();
            var delete = string.Format(loc["Manager.DeleteSelected"], 2);
            using (new DialogAnswers("CancelButton")) InvokeButton(manager.BatchDelete, delete);
            Assert.Equal(2, list.SelectedItems.Count);
            Assert.Empty(store.LoadTrash());
            using (new DialogAnswers("OkButton")) InvokeButton(manager.BatchDelete, delete);
            Assert.Equal(new[] { "Old", "Reply A" }, store.LoadAll(strict: true)[0].Snippets.Select(sn => sn.Name));
            Assert.Equal(new[] { "Reply B", "Reply C" }, store.LoadTrash().Select(entry => entry.Snippet.Name).Order());
            Assert.Equal(string.Format(loc["Manager.Trashed"], 2), manager.DeletedCount.Text);
            Assert.Equal("Sales / Reply B · Reply C", manager.DeletedNames.Text);
            manager.MaxHeight = 464;
            manager.UpdateLayout();
            Assert.True(manager.UndoButton.TranslatePoint(new Point(0, manager.UndoButton.ActualHeight), manager).Y <= manager.ActualHeight);
            manager.FilterBox.Text = "Old";
            InvokeButton(manager.UndoButton, loc["Manager.UndoDelete"]);
            Assert.Empty(store.LoadTrash());
            Assert.Empty(manager.FilterBox.Text);
            Assert.Equal("Reply B", Assert.IsType<Snippet>(list.SelectedItem).Name);
            Assert.Equal(new[] { "Old", "Reply A", "Reply B", "Reply C" },
                store.LoadAll(strict: true)[0].Snippets.Select(sn => sn.Name));
            Assert.False(manager.DeletionBar.IsVisible);
            Assert.Contains(string.Format(loc["Trash.Restored"], 2), manager.MoveMessage.Text);

            manager.SnippetName.Text = "Draft";
            using (new DialogAnswers("CancelButton")) InvokeButton(manager.DeleteButton, loc["Manager.Delete"]);
            Assert.Equal("Draft", manager.SnippetName.Text);
            Assert.Empty(store.LoadTrash());
            using (new DialogAnswers("DiscardButton")) InvokeButton(manager.DeleteButton, loc["Manager.Delete"]);
            Assert.Equal(loc["Manager.TrashedOne"], manager.DeletedCount.Text);
            Assert.Equal("Sales / Reply B", manager.DeletedNames.Text);
            list.SelectAll();
            using (new DialogAnswers("OkButton"))
                InvokeButton(manager.BatchDelete, string.Format(loc["Manager.DeleteSelected"], 3));
            Assert.Empty(list.Items);
            Assert.True(manager.UndoButton.IsEnabled);
            InvokeButton(manager.UndoButton, loc["Manager.UndoDelete"]);
            Assert.Equal("Reply B", Assert.Single(store.LoadTrash()).Snippet.Name);
            Assert.Equal("Sales / Reply B", manager.DeletedNames.Text);
            InvokeButton(manager.UndoButton, loc["Manager.UndoDelete"]);
            Assert.Empty(store.LoadTrash());
            Assert.Equal(new[] { "Old", "Reply A", "Reply B", "Reply C" }, list.Items.Cast<Snippet>().Select(sn => sn.Name));
        }
        finally { manager.Close(); }
    }

    private static void CheckSnippetDrag(string root)
    {
        var state = AppState.Current;
        var loc = Core.Localization.LocalizationService.Instance;
        state.Settings.DataFolder = Path.Combine(root, "drag");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "Inbox", Snippets = new(
            Enumerable.Range(1, 5).Select(i => new Snippet { Name = $"Row {i}", Body = "sample" })) });
        store.SaveCategory(new Category { Name = "Archive" });
        state.ReloadData();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        try
        {
            var list = manager.Snippets;
            ListBoxItem Row(ListBox box, int index) =>
                Assert.IsType<ListBoxItem>(box.ItemContainerGenerator.ContainerFromIndex(index));
            ManagerWindow.SnippetDrop? Hover(int index, double fraction)
            {
                var row = Row(list, index);
                return manager.PreviewSnippetDrop(list, row, row.TranslatePoint(new Point(0, row.ActualHeight * fraction), list).Y);
            }
            manager.UpdateLayout();
            Assert.True(manager.BeginSnippetDrag());
            Assert.Null(Hover(0, .75));
            Assert.Null(Hover(1, .25));
            Assert.Equal(1, Hover(1, .75)?.Index);
            Assert.True(manager.InsertionMark.IsVisible);
            Assert.False(manager.InsertionMark.IsHitTestVisible);
            Assert.Equal(1, Hover(2, .25)?.Index);
            Assert.Equal(4, manager.PreviewSnippetDrop(list, null, list.ActualHeight - 1)?.Index);
            manager.EndSnippetDrag();
            Assert.False(manager.MoveNotice.IsVisible);
            Assert.False(manager.InsertionMark.IsVisible);

            list.SelectedItems.Add(list.Items[2]);
            manager.Body.Text = "draft";
            Assert.True(manager.BeginSnippetDrag());
            var insert = Hover(3, .75);
            Assert.Equal(2, insert?.Index);
            Assert.True(manager.CommitSnippetDrop(insert!.Value));
            manager.EndSnippetDrag();
            Assert.Equal(new[] { "Row 2", "Row 4", "Row 1", "Row 3", "Row 5" }, list.Items.Cast<Snippet>().Select(s => s.Name));
            Assert.Equal(2, list.SelectedItems.Count);
            Assert.Equal("draft", manager.Body.Text);
            Assert.True(manager.UnsavedHint.IsVisible);
            Assert.Equal(string.Format(loc["Manager.Reordered"], 2, 3), manager.MoveMessage.Text);
            Save(manager);
            manager.FilterBox.Text = "Row";
            typeof(ManagerWindow).GetMethod("ApplyFilter", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(manager, null);
            manager.UpdateLayout();
            Assert.True(manager.BeginSnippetDrag());
            Assert.Null(Hover(0, .25));
            Assert.Equal(loc["Manager.ClearToSort"], manager.MoveMessage.Text);
            Assert.Null(manager.PreviewSnippetDrop(manager.Categories, Row(manager.Categories, 0), 1));
            var destination = manager.PreviewSnippetDrop(manager.Categories, Row(manager.Categories, 1), 1);
            Assert.True(manager.CategoryTarget.IsVisible);
            Assert.False(manager.CategoryTarget.IsHitTestVisible);
            Assert.Equal(string.Format(loc["Manager.DropIn"], 2, "Archive"), manager.MoveMessage.Text);
            Assert.True(manager.CommitSnippetDrop(destination!.Value));
            manager.EndSnippetDrag();
            Assert.False(manager.CategoryTarget.IsVisible);
            Assert.Equal(string.Format(loc["Manager.Moved"], 2, "Archive"), manager.MoveMessage.Text);
            var saved = store.LoadAll(strict: true);
            Assert.Equal(new[] { "Row 1", "Row 3" }, saved[1].Snippets.Select(s => s.Name));
            Assert.Equal("draft", saved[1].Snippets[0].Body);
            Assert.Equal(3, saved[0].Snippets.Count);
        }
        finally { manager.Close(); }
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
            Assert.False(manager.MoveNotice.IsVisible);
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

    private static void CheckTrashFiltering(string root)
    {
        var state = AppState.Current;
        state.Settings.DataFolder = Path.Combine(root, "trash-search");
        var store = new Store(state.Settings.DataFolder);
        store.SaveCategory(new Category { Name = "Sales" });
        var first = new TrashEntry { Category = "Sales", Snippet = new() { Name = "Reply", Body = "Hello\nSample reply", Abbr = "abc" } };
        var second = new TrashEntry { Category = "Support", Snippet = new() { Name = "Reply", Body = "Other sample" } };
        var keep = new TrashEntry { Category = "Sales", Snippet = new() { Name = "Draft", Body = "Keep me" } };
        store.SaveTrash([first, second, keep]);
        state.ReloadData();
        var dialog = new TrashDialog { ShowActivated = false, ShowInTaskbar = false };
        dialog.SourceInitialized += (_, _) => { dialog.Left = -32000; dialog.Top = -32000; };
        dialog.Show();
        try
        {
            dialog.UpdateLayout();
            var input = UIElementAutomationPeer.CreatePeerForElement(dialog.Query);
            Assert.Equal(Core.Localization.LocalizationService.Instance["Trash.Search"], input.GetName());
            Assert.Same(dialog.SearchHint, AutomationProperties.GetLabeledBy(dialog.Query));
            dialog.Items.SelectAll();
            dialog.Query.Text = "ABC";
            Assert.Single(dialog.Items.SelectedItems.Cast<object>());
            Assert.Equal(first.Snippet.Body, dialog.PreviewText.Text);
            Assert.Contains("Sales", dialog.Destination.Text);
            Assert.False(dialog.EmptyButton.IsVisible);
            dialog.Query.Text = "Support";
            Assert.Single(dialog.Items.Items.Cast<object>());
            Assert.Equal(second.Snippet.Body, dialog.PreviewText.Text);
            dialog.Query.Text = "nothing here";
            Assert.Empty(dialog.Items.Items.Cast<object>());
            Assert.False(dialog.RestoreButton.IsVisible);
            Assert.False(dialog.DeleteButton.IsVisible);
            dialog.ClearQuery.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(dialog.EmptyButton.IsVisible);
            dialog.Query.Text = "Reply";
            Assert.Equal(2, dialog.Items.Items.Count);
            dialog.Query.Text = "sample";
            Assert.Equal("sample", dialog.PreviewText.SelectedText.ToLowerInvariant());
            dialog.Items.SelectAll();
            Assert.Contains("Sales", dialog.PreviewText.Text);
            Assert.Contains("Support", dialog.PreviewText.Text);
            dialog.RestoreButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("sample", dialog.Query.Text);
            Assert.False(dialog.RestoreButton.IsVisible);
            Assert.Contains("2", dialog.Feedback.Text);
            var saved = new Store(store.Root);
            Assert.Equal(keep.Snippet.Id, Assert.Single(saved.LoadTrash()).Snippet.Id);
            var restored = saved.LoadAll();
            Assert.Equal(first.Snippet.Id, Assert.Single(restored.Single(c => c.Name == "Sales").Snippets).Id);
            Assert.Equal(second.Snippet.Id, Assert.Single(restored.Single(c => c.Name == "Support").Snippets).Id);
        }
        finally { dialog.Close(); }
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
        Assert.Equal((deleted.Snippet.Id, 1), dialog.LastRestore);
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

    private static void CheckBackupTransfer(string root)
    {
        var state = AppState.Current;
        var source = new Store(Path.Combine(root, "zip-source"));
        string image = source.SaveImage([1, 2, 3, 4], ".png");
        string body = new string('a', 40000) + "尾部🚀";
        source.SaveCategory(new Category { Name = "Templates", Snippets = new()
        {
            new() { Name = "Letter", Body = body }, new() { Name = "Logo", ImagePath = image }
        } });
        string dir = Path.Combine(root, "zip-archives");
        Assert.Empty(SettingsWindow.ReadBackups(dir));
        Directory.CreateDirectory(dir);
        string zip = Path.Combine(dir, "qt-20261202-110000.zip");
        LibraryBackup.Export(source.Root, zip);
        string broken = Path.Combine(dir, "qt-20261201-120000.zip");
        File.WriteAllText(broken, "not a ZIP");
        File.SetLastWriteTimeUtc(broken, DateTime.UtcNow.AddDays(-2));
        File.WriteAllText(Path.Combine(dir, "qt-20261203-120000.zip.tmp"), "partial");
        var backups = SettingsWindow.ReadBackups(dir);
        Assert.Equal(new[] { zip, broken }, backups.Select(b => b.Path));
        state.Settings.DataFolder = Path.Combine(root, "zip-target");
        var target = new Store(state.Settings.DataFolder);
        target.SaveCategory(new Category { Name = "Original", Snippets = new() { new() { Name = "Before", Body = "keep" } } });
        state.ReloadData();
        var window = new SettingsWindow { ShowActivated = false, ShowInTaskbar = false };
        window.SourceInitialized += (_, _) => { window.Left = -32000; window.Top = -32000; };
        window.Show();
        try
        {
            window.DataTab.IsSelected = true;
            window.UpdateLayout();
            Await(window.RefreshBackupsAsync());
            window.ShowBackups([]);
            Assert.True(window.NoBackups.IsVisible);
            Assert.False(window.RestoreRow.IsVisible);
            window.ShowBackups(backups);
            window.UpdateLayout();
            Assert.Equal(zip, Assert.IsType<SettingsWindow.LocalBackup>(window.Backups.SelectedItem).Path);
            Assert.Equal(Core.Localization.LocalizationService.Instance["Backup.Local"],
                UIElementAutomationPeer.CreatePeerForElement(window.Backups).GetName());
            var draft = Path.Combine(root, "zip-pending");
            window.DataFolder.Text = draft;
            Assert.Contains(target.Root, window.ActivePath.Text);
            Assert.True(window.ActivePath.IsVisible);
            var preview = new AppDialog();
            SettingsWindow.SetupRestore(preview, zip, target.Root, source.ReadValidatedBackup());
            var message = UIElementAutomationPeer.CreatePeerForElement(preview.MessageText).GetName();
            Assert.Contains(zip, message);
            Assert.Contains(target.Root, message);
            Assert.Contains(string.Format(Core.Localization.LocalizationService.Instance["Backup.Counts"], 1, 2, 1), message);
            Assert.False(preview.OkButton.IsDefault);
            Assert.True(preview.CancelButton.IsDefault);
            preview.Close();
            using (new DialogAnswers("OkButton")) Await(window.RestoreArchiveAsync(broken));
            using (new DialogAnswers("CancelButton")) Await(window.RestoreArchiveAsync(zip));
            Assert.Equal("Original", Assert.Single(new Store(target.Root).LoadAll(strict: true)).Name);
            Assert.True(window.SettingsTabs.IsEnabled);
            using (new DialogAnswers("OkButton", "OkButton")) Await(window.RestoreArchiveAsync(zip));
            var restored = new Store(target.Root);
            var category = Assert.Single(restored.ReadValidatedBackup());
            Assert.Equal("Templates", category.Name);
            Assert.Equal(body, category.Snippets[0].Body);
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, File.ReadAllBytes(restored.ResolveImage(image)!));
            Assert.False(Directory.Exists(draft));
            Assert.Single(state.Search.Search("Letter"));
            Assert.True(window.SettingsTabs.IsEnabled);
            Assert.False(window.BackupProgress.IsVisible);
        }
        finally { window.DataFolder.Text = state.Settings.DataFolder; window.Close(); }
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
