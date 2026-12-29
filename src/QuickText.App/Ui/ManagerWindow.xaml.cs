using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using QuickText.App;
using QuickText.Core.Localization;
using QuickText.Core.Models;

namespace QuickText.App.Ui;

public partial class ManagerWindow : Window
{
    private List<Category> _cats = new();
    private Snippet? _editing;
    private Category? _editingCategory;
    private readonly HashSet<Category> _dirty = new();
    private readonly HashSet<string> _uncommittedSnippets = new();

    /// <summary>AppState.DataVersion this window loaded. A mismatch means an external/in-app
    /// reload replaced the library; writing this window's stale categories would lose that data.</summary>
    private int _loadedVersion;
    private bool _staleNoticeShown;
    private string _saveFailureKey = "Manager.SaveFailed";
    private bool _reloadPending;
    private bool _reloadQueued;

    /// <summary>The editable fields as they were when the current snippet was loaded. Dirty means
    /// "the controls differ from this", not "the editor was touched" — clicking into a snippet and
    /// straight back out must never prompt. Null when no snippet is loaded.</summary>
    private SnippetEdit? _baseline;
    private DateTimeOffset _baselineUpdatedAt;
    private readonly HashSet<string> _createdImages = new(StringComparer.OrdinalIgnoreCase);
    private Core.Persistence.Store _imageStore = AppState.Current.Store;

    /// <summary>Guards the selection-revert we do when the user cancels leaving a dirty editor:
    /// putting SelectedItem back raises SelectionChanged again, which would prompt a second time.</summary>
    private bool _revertingSelection;

    // Snippet.OutputMode values, in the ComboBox's item order.
    private static readonly string[] OutputModes = { "", "paste", "paste-enter", "copy" };

    public ManagerWindow()
    {
        InitializeComponent();
        WindowTheming.UseDarkChrome(this);
        WindowTheming.ApplyFlowDirection(this);
        WindowTheming.PlaceOnActiveMonitor(this);   // shared with Settings: on the user's monitor, capped, on-screen
        AbbrPrefixText.Text = AppState.Current.Settings.AbbrPrefix;   // the auto-added trigger prefix

        var loc = LocalizationService.Instance;
        foreach (var key in new[] { "Manager.Output.Default", "Manager.Output.Paste", "Manager.Output.PasteEnter", "Manager.Output.Copy" })
            OutputMode.Items.Add(loc[key]);
        RefreshGlobalOutput();
        OutputMode.SelectedIndex = 0;

        // Point at the Manager's own live _cats, NOT AppState's index — that index is only
        // rebuilt on Save/Close, while _cats is the authoritative in-memory model while this
        // window is open. Using the stale index made a nested reference to a snippet just created
        // (or renamed into place) here show a false "no such snippet" squiggle until Save. Match
        // AppState.SnippetForNesting's own rule: case-insensitive name, image snippets excluded.
        Body.SnippetExists = name => _cats.SelectMany(c => c.Snippets)
            .Any(x => !x.IsImage && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        WrapToggle.IsChecked = AppState.Current.Settings.EditorWrap;
        LineNumberToggle.IsChecked = AppState.Current.Settings.EditorLineNumbers;
        ImageToggle.IsChecked = AppState.Current.Settings.EditorImageExpanded;
        Body.WrapText = WrapToggle.IsChecked == true;
        Body.ShowLineNumbers = LineNumberToggle.IsChecked == true;
        ApplyImageSection();

        Closing += OnClosing;
        _moveTimer.Tick += (_, _) => ClearMoveNotice();
        _filterDebounce.Tick += (_, _) => ApplyFilter();
        FilterField.SelectionChanged += (_, _) =>
        {
            if (_filter.Length > 0 && FilterField.SelectedIndex != _appliedField) ApplyFilter();
        };
        AppState.Current.DataReloaded += OnDataReloaded;
        Closed += (_, _) =>
        {
            _filterDebounce.Stop();
            _moveTimer.Stop();
            AppState.Current.DataReloaded -= OnDataReloaded;
        };
        InitAdvanced();
        LoadFromState();
        LibraryTab.Tag = "active";
        UpdateSortButtons();
        UpdateOrganization();
        SnippetHeading.ToolTip = CompactNew.ToolTip = L("Manager.AddSnippet") + "  ·  Ctrl+N";
        DuplicateButton.ToolTip = L("Manager.Duplicate") + "  ·  Ctrl+D";
        SnippetName.TextChanged += (_, _) =>
        {
            if (!_fillingEditor) UpdateNameHint();
            UpdateSaveStatus();
        };
        Abbr.TextChanged += (_, _) => UpdateSaveStatus();
        Abbr.IsKeyboardFocusWithinChanged += (_, _) => UpdateAbbrConflictHint(reindex: false);
        Body.EditorTextChanged += (_, _) => UpdateSaveStatus();
        UseVars.Checked += (_, _) => UpdateSaveStatus();
        UseVars.Unchecked += (_, _) => UpdateSaveStatus();
        OutputMode.SelectionChanged += (_, _) =>
        {
            UpdateEnterWarning();
            UpdateSaveStatus();
        };
        UpdateEnterWarning();
        AddHandler(Button.ClickEvent, new RoutedEventHandler((_, _) => UpdateSaveStatus()), true);
        UpdateSaveStatus();
    }

    private bool IsStale => _loadedVersion != AppState.Current.DataVersion;

    private bool HasOpenOwnedWindow()
    {
        foreach (Window w in OwnedWindows)
            if (w.IsVisible) return true;
        return false;
    }

    private void OnDataReloaded()
    {
        if (App.InSmoke || !IsVisible || !IsStale) return;
        _reloadPending = true;
        if (!HasOpenOwnedWindow()) ApplyReloadToModel();
    }

    /// <summary>Reconcile with the latest AppState snapshot. Called only when no modal owned
    /// window is open, so a full body editor's target cannot be orphaned mid-save.</summary>
    private void ApplyReloadToModel()
    {
        if (!IsVisible || HasOpenOwnedWindow()) return;
        if (!IsStale) { _reloadPending = false; return; }
        _reloadPending = false;

        if (!EditorIsDirty() && _dirty.Count == 0)
        {
            var keep = SelectedSnippet?.Id;
            LoadFromState();
            if (!string.IsNullOrEmpty(keep)) SelectSnippetCore(keep, reveal: false);
            return;
        }

        // Never replace an editor with unsaved work behind the user's back; tell them once and
        // leave the write gate (EnsureFreshForWrite) armed.
        Dispatcher.BeginInvoke(new Action(ShowStaleNotice),
            System.Windows.Threading.DispatcherPriority.Background);
    }

    /// <summary>Queue reconciliation after the current modal-close call stack has finished; using
    /// Background priority is what lets the enlarged editor's Save/Discard result reach the old
    /// model before the model is replaced.</summary>
    private void QueuePendingReload()
    {
        if (_reloadQueued || !IsVisible) return;
        if (!IsStale) { _reloadPending = false; return; }
        _reloadPending = true;
        _reloadQueued = true;
        Dispatcher.BeginInvoke(new Action(() =>
        {
            _reloadQueued = false;
            if (_reloadPending) ApplyReloadToModel();
        }), System.Windows.Threading.DispatcherPriority.Background);
    }

    private void ShowStaleNotice()
    {
        if (!IsLoaded || !IsStale || _staleNoticeShown) return;
        _staleNoticeShown = true;
        AppDialog.Alert(this, L("App.Name"), L("Manager.StaleNotice"));
    }

    /// <summary>Called at every write point. A stale window may not write: offer a reload that
    /// discards its local snapshot, or abort the operation.</summary>
    private bool EnsureFreshForWrite()
    {
        if (AppState.Current.IsLibraryBusy) { AlertSaveFailed(); return false; }
        if (!IsStale) return true;
        bool reload = AppDialog.Confirm(this, L("App.Name"), L("Manager.StaleNotice"),
            L("Manager.Reload"), L("Dialog.Cancel"));
        if (reload) LoadFromState();
        return false;
    }

    private void OnWrapToggled(object sender, RoutedEventArgs e)
    {
        var state = AppState.Current;
        Body.WrapText = WrapToggle.IsChecked == true;
        if (state.Settings.EditorWrap == Body.WrapText) return;
        state.Settings.EditorWrap = Body.WrapText;
        state.SettingsStore.Save(state.Settings);
    }

    private void OnLineNumbersToggled(object sender, RoutedEventArgs e)
    {
        var state = AppState.Current;
        Body.ShowLineNumbers = LineNumberToggle.IsChecked == true;
        if (state.Settings.EditorLineNumbers == Body.ShowLineNumbers) return;
        state.Settings.EditorLineNumbers = Body.ShowLineNumbers;
        state.SettingsStore.Save(state.Settings);
    }

    /// <summary>Show/hide the image block. A snippet that HAS an image always shows it — the
    /// remembered collapse is a default for image-less snippets, not a way to hide real content.</summary>
    private void ApplyImageSection()
    {
        bool hasImage = _editing?.IsImage == true;
        bool showImage = hasImage && !_showBody;
        ImageToggle.Visibility = DropHint.Visibility = hasImage ? Visibility.Collapsed : Visibility.Visible;
        ReplaceLabel.Visibility = RemoveImage.Visibility = SwitchContent.Visibility = hasImage ? Visibility.Visible : Visibility.Collapsed;
        ImageSection.Visibility = hasImage || ImageToggle.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        SwitchLabel.Text = L(showImage ? "Manager.Body" : "Manager.ImageSection");
        ImageHeader.Visibility = ImageCanvas.Visibility = showImage ? Visibility.Visible : Visibility.Collapsed;
        BodyHeader.Visibility = Body.Visibility = UseVars.Visibility = showImage ? Visibility.Collapsed : Visibility.Visible;
    }

    private bool _showBody;

    private void OnSwitchContent(object sender, RoutedEventArgs e)
    {
        _showBody = !_showBody;
        ApplyImageSection();
        if (_showBody) Body.FocusEditor();
        else ImageCanvas.Focus();
    }

    private void OnImageSectionToggled(object sender, RoutedEventArgs e)
    {
        ApplyImageSection();
        var state = AppState.Current;
        if (App.InSmoke) return;   // --smoke/--shots fixtures must not write the user's settings
        if (state.Settings.EditorImageExpanded != (ImageToggle.IsChecked == true))
        {
            state.Settings.EditorImageExpanded = ImageToggle.IsChecked == true;
            state.SettingsStore.Save(state.Settings);
        }
    }

    /// <summary>Open the enlarged body editor, then take its text, caret and selection back.</summary>
    private void OnExpandBody(object sender, RoutedEventArgs e)
    {
        if (_editing is not { } target) return;
        var win = new BodyEditorWindow(SnippetName.Text, Body.Text, UseVars.IsChecked == true,
                                       Body.SelectionStart, Body.SelectionLength, target.CodeFormat)
        {
            Owner = this,
        };
        win.ShowDialog();

        // The enlarged editor's own wrap checkbox writes straight to AppSettings, so the disk
        // value can have moved out from under this window's checkbox/inline editor — re-sync now.
        WrapToggle.IsChecked = AppState.Current.Settings.EditorWrap;

        // The selection can move under a modal: the global summon hotkey still fires (it's
        // delivered to a message-only window, not blocked by WPF modality), so the SearchPanel can
        // re-target THIS open Manager at a different snippet. If that happened, writing the
        // enlarged editor's result into the inline Body box would paste this snippet's edited text
        // over the now-selected one's — land it on the snippet the window was opened for instead.
        if (!ReferenceEquals(_editing, target))
        {
            if (!win.Committed) { if (_reloadPending) QueuePendingReload(); return; }   // discarded
            bool changed = target.Body != win.ResultText
                           || (target.CodeFormat ?? "") != win.ResultCodeFormat;
            if (changed)
            {
                target.Body = win.ResultText;
                target.CodeFormat = win.ResultCodeFormat.Length == 0 ? null : win.ResultCodeFormat;
                target.UpdatedAt = DateTimeOffset.UtcNow;
                if (_cats.FirstOrDefault(c => c.Snippets.Contains(target)) is { } cat) _dirty.Add(cat);
            }
            if (_reloadPending) QueuePendingReload();
            return;
        }

        bool changedInWindow = Body.Text != win.ResultText || (target.CodeFormat ?? "") != win.ResultCodeFormat;
        Body.Text = win.ResultText;
        Body.SelectRange(win.ResultCaret, win.ResultSelectionLength);
        if (win.Committed && changedInWindow)
        {
            // Save was chosen in the enlarged editor, and Save means disk everywhere. The code
            // format has no control in the Manager, so it goes onto the snippet directly before
            // CommitAndPersistCurrent() writes the rest.
            target.CodeFormat = win.ResultCodeFormat.Length == 0 ? null : win.ResultCodeFormat;
            CommitAndPersistCurrent();
        }
        Body.FocusEditor();
        if (_reloadPending) QueuePendingReload();
    }

    /// <summary>Ctrl+Shift+Enter / F11 while editing the body opens the enlarged editor.</summary>
    private void MaybeExpandBodyFromKey(KeyEventArgs e)
    {
        if (_editing == null || !Body.IsKeyboardFocusWithin) return;
        bool combo = e.Key == Key.Enter &&
                     Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift);
        if (combo || e.Key == Key.F11)
        {
            OnExpandBody(this, new RoutedEventArgs());
            e.Handled = true;
        }
    }

    private void OnUseVarsToggled(object sender, RoutedEventArgs e) =>
        Body.UseVariables = UseVars.IsChecked == true;

    private void RefreshGlobalOutput()
    {
        var settings = AppState.Current.Settings;
        var policy = Core.Snippets.OutputPolicy.Resolve("", settings.CopyToClipboardOnly, settings.AutoSend, hasCursor: false);
        string action = L(policy.CopyOnly ? "Manager.Output.Copy" : policy.AutoSend ? "Manager.Output.PasteEnter" : "Manager.Output.Paste");
        string label = $"{L("Manager.Output.Default")} · {action}";
        if (Equals(OutputMode.Items[0], label)) return;
        int selected = OutputMode.SelectedIndex;
        OutputMode.Items[0] = label;
        OutputMode.SelectedIndex = selected;
        UpdateEnterWarning();
    }

    private void UpdateEnterWarning()
    {
        var settings = AppState.Current.Settings;
        int index = OutputMode.SelectedIndex;
        if (index < 0) return;
        var policy = Core.Snippets.OutputPolicy.Resolve(OutputModes[index], settings.CopyToClipboardOnly, settings.AutoSend, hasCursor: false);
        EnterWarning.Visibility = policy.AutoSend ? Visibility.Visible : Visibility.Collapsed;
        EnterWarning.Text = policy.AutoSend ? L(index == 0 ? "Settings.EnterHint" : "Manager.EnterHint") : "";
        System.Windows.Automation.AutomationProperties.SetHelpText(OutputMode,
            policy.AutoSend ? EnterWarning.Text : L("Manager.OutputModeHint"));
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        RefreshShortcuts();
        if (SortMode is SnippetSort.UseCount or SnippetSort.LastUsed || _categoryFilter != default) QueueSortedRefresh();
        RefreshGlobalOutput();
        // Reflect a prefix change made in Settings while this window stayed open.
        AbbrPrefixText.Text = AppState.Current.Settings.AbbrPrefix;
        UpdateAbbrConflictHint();
        // A reload that arrived while a modal dialog was open is reconciled after that dialog's
        // caller has finished handling its result.
        if (IsStale && !HasOpenOwnedWindow()) QueuePendingReload();
        // A filter tick deferred while a modal was open is applied now, after its selection can no
        // longer change behind the dialog.
        if (_filterRefreshPending && !HasOpenOwnedWindow()) ApplyFilter();
    }

    private void ReloadAndPublish()
    {
        var state = AppState.Current;
        ApplyModel(state.Store.LoadAll());
        state.ApplyCategories(_cats);
        _loadedVersion = state.DataVersion;
    }

    /// <summary>Refresh from the snapshot AppState just loaded, without another disk read.</summary>
    private void LoadFromState() =>
        ApplyModel(AppState.Current.SnapshotCategories());

    private void ApplyModel(List<Category> cats)
    {
        // Move targets belong to the old model if a library reload arrives during a popup.
        CategoryQuery.Clear();
        if (_categoryMenu != null) _categoryMenu.IsOpen = false;
        Snippets.ContextMenu!.IsOpen = false;
        if (_conflictMenu != null) _conflictMenu.IsOpen = false;
        if (_destinationMenu != null) _destinationMenu.IsOpen = false;
        CleanupCreatedImages();
        _imageStore = AppState.Current.Store;
        var keepId = SelectedSnippet?.Id;
        _cats = cats;
        _folded.Clear();
        _editing = null;
        _editingCategory = null;
        _baseline = null;
        _dirty.Clear();
        _uncommittedSnippets.Clear();
        RefreshShortcuts();
        _deleted.Clear();
        ClearMoveUndo();
        UpdateDeletionBar();
        _staleNoticeShown = false;
        Categories.ItemsSource = null;
        Categories.ItemsSource = _cats;
        if (_cats.Count > 0) Categories.SelectedIndex = 0;
        // With no category/snippet (e.g. an empty library) nothing set _editing, so make sure
        // the editor reflects that and is grayed out rather than a live-looking dead form.
        EditorPane.IsEnabled = _editing != null;
        // A reload can change which snippet names exist (add/rename/delete/category
        // add-or-delete all route through here) — clear any now-stale nested-reference marks.
        Body.Rescan();
        if (!string.IsNullOrEmpty(keepId)) SelectSnippetCore(keepId, reveal: false);
        UpdateAbbrConflictHint();
        _loadedVersion = AppState.Current.DataVersion;
    }

    private Category? SelectedCategory => Categories.SelectedItem as Category;
    private Snippet? SelectedSnippet => Snippets.SelectedItem as Snippet;

    /// <summary>Focus the name box ready to type (used after creating from the panel/tray).</summary>
    public void FocusNameField()
    {
        if (_shortcutTab != null) ShowLibraryTab(LibraryTab);
        CloseAdvanced();
        if (SelectionReview.IsVisible) SetReview(false);
        EditorScroll.ScrollToTop();
        SnippetName.Focus();
        SnippetName.SelectAll();
    }

    /// <summary>Navigate to the snippet with the given id (e.g. after "new from clipboard" or
    /// "edit" from the search panel).</summary>
    public void SelectSnippet(string id) => SelectSnippetCore(id, reveal: true);

    private void SelectSnippetCore(string id, bool reveal)
    {
        CloseAdvanced();
        if (_shortcutTab != null) ShowLibraryTab(LibraryTab);
        foreach (var c in _cats)
        {
            if (c.Snippets.FirstOrDefault(x => x.Id == id) is not { } sn) continue;
            if (reveal && (!MatchesKeyword(sn) || !MatchesCriteria(sn, _categoryFilter, DateTimeOffset.Now)))
            {
                RevealThroughFilters(sn);
                ApplyFilter();
            }
            if (!reveal && !FilteredSnippets(c).Contains(sn)) return;
            Categories.SelectedItem = c;      // triggers RefreshSnippets
            Snippets.SelectedItem = sn;
            Snippets.ScrollIntoView(sn);
            // Deferred, not synchronous: the SelectedItem assignments above only queue the
            // selection-changed handling that loads sn into Body — calling FocusEditor() here would
            // focus a control that's about to be repopulated (or, worse, still holds the PREVIOUS
            // snippet's content). Dispatching at Input priority runs after that load has completed,
            // in both the freshly-created-window case and the already-open one (the caller may be
            // re-targeting an already-visible Manager at a different snippet).
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input,
                new Action(() =>
                {
                    if (ImageCanvas.IsVisible) ViewImage.Focus();
                    else Body.FocusEditor();
                }));
            return;
        }
    }

    /// <summary>Create a snippet from the search panel / tray straight into THIS window's model —
    /// the single source of truth — and focus its name box. Nothing is written to disk behind the
    /// Manager, so a stale in-memory cache can never overwrite it on the next save (the two-window /
    /// concurrent-edit data loss the earlier write-then-reload attempts kept reintroducing). It is
    /// persisted together with the Manager's other edits on save/close. <paramref name="body"/> is
    /// the snippet text (empty for a panel "new"); <paramref name="preferCategoryName"/> is an
    /// optional home category, resolved against this window's own list.</summary>
    public void AddSnippet(string name, string body, string? preferCategoryName = null)
    {
        if (!TryLeaveEditor()) return;
        if (!EnsureFreshForWrite()) return;
        var c = (preferCategoryName is not null ? _cats.FirstOrDefault(x => x.Name == preferCategoryName) : null)
                ?? SelectedCategory ?? _cats.FirstOrDefault();
        if (c is null)                   // empty library: start a category so the snippet has a home
        {
            c = new Category { Name = UniqueCategoryName() };
            _cats.Add(c);
            Categories.ItemsSource = null;
            Categories.ItemsSource = _cats;
        }
        var sn = new Snippet
            { Name = string.IsNullOrWhiteSpace(name) ? L("Manager.NewSnippetName") : name, Body = body ?? "" };
        c.Snippets.Add(sn);
        _uncommittedSnippets.Add(sn.Id);
        _dirty.Add(c);
        FilterBox.Clear();
        RevealThroughFilters(sn);
        CategoryQuery.Clear();
        SelectCategoryByName(c.Name);
        RefreshSnippets(sn);
        Snippets.ScrollIntoView(sn);
        Categories.Items.Refresh();
        Body.Rescan();   // the new name may resolve a nested reference elsewhere
        FocusNameField();
    }

    /// <summary>Silent capture saves the committed category and updates this window's membership,
    /// preserving its drafts while ensuring a later editor save retains the captured snippet.
    /// Returns false when this window is stale or capture fails; the caller then falls back to
    /// the disk path (whose reload will make this window reconcile or pause saving).</summary>
    public async Task<bool> TryAddCapturedSnippetAsync(string name, string body)
    {
        if (IsStale) return false;
        Snippet? sn;
        try
        {
            sn = await AppState.Current.CaptureClipboardAsync(name, body, notify: false);
        }
        catch (Exception ex)
        {
            Core.Log.Error("capture clipboard", ex);
            return false;
        }
        if (sn == null) return false;
        var state = AppState.Current;
        var categoryName = state.CategoryOf(sn.Id);
        var c = _cats.FirstOrDefault(cat => cat.Name == categoryName);
        if (c == null)
        {
            c = new Category { Name = categoryName, Color = state.Categories.First(cat => cat.Name == categoryName).Color };
            _cats.Add(c);
            var selectedCategory = Categories.SelectedItem;
            _revertingSelection = true;
            try
            {
                Categories.ItemsSource = null;
                Categories.ItemsSource = _cats;
                Categories.SelectedItem = selectedCategory;
            }
            finally { _revertingSelection = false; }
        }
        if (!c.Snippets.Any(s => s.Id == sn.Id)) c.Snippets.Add(sn);
        _loadedVersion = state.DataVersion;
        _staleNoticeShown = false;
        if (ReferenceEquals(SelectedCategory, c))
        {
            // Keep the editor exactly where it was: RefreshSnippets would re-select a row and
            // re-enter TryLeaveEditor, turning a silent capture into an unsaved-changes prompt.
            var selected = SelectedSnippet;
            _revertingSelection = true;
            try
            {
                Snippets.ItemsSource = FilteredSnippets(c);
                if (selected != null) Snippets.SelectedItem = selected;
                UpdateFilterStatus();
            }
            finally { _revertingSelection = false; }
        }
        Body.Rescan();   // the new name may resolve a nested reference in the open editor
        return true;
    }

    /// <summary>The editable fields as the controls currently hold them.</summary>
    private SnippetEdit CurrentEdit() => SnippetEdit.Of(
        SnippetName.Text, Abbr.Text, Body.Text, UseVars.IsChecked == true,
        OutputModes[Math.Max(0, OutputMode.SelectedIndex)], _editing?.CodeFormat, _editing?.ImagePath);

    /// <summary>Snapshot the loaded snippet as the new "unchanged" state.</summary>
    private void ResetBaseline(bool fillEditor = false)
    {
        _baseline = _editing == null ? null : SnippetEdit.From(_editing);
        _baselineUpdatedAt = _editing?.UpdatedAt ?? default;
        if (fillEditor) FillEditor(_baseline);
        else UpdateSaveStatus();
        UpdateNameHint();
    }

    private void UpdateSaveStatus()
    {
        if (_fillingEditor) return;
        var edit = _editing == null ? null : CurrentEdit();
        bool dirty = EditorIsDirty(edit) || _dirty.Count > 0;
        EditorTitle.Text = edit == null ? "—" : string.IsNullOrWhiteSpace(edit.Name) ? L("Manager.NewSnippetName") : edit.Name;
        UnsavedHint.Visibility = dirty ? Visibility.Visible : Visibility.Collapsed;
        ChangedFields.Text = dirty && edit != null && _baseline != null ? DescribeChanges(_baseline, edit) : "";
        UsageStat.Visibility = dirty || _editing == null || _uncommittedSnippets.Contains(_editing.Id)
            ? Visibility.Collapsed : Visibility.Visible;
        if (dirty) ClearSavedHint();
    }

    private string DescribeChanges(SnippetEdit before, SnippetEdit after)
    {
        var fields = new List<string>();
        if (before.Name != after.Name) fields.Add(L("Manager.Name"));
        if (before.Abbr != after.Abbr) fields.Add(L("Manager.Abbr"));
        if (before.Body != after.Body) fields.Add(L("Manager.Body"));
        if (before.UseVariables != after.UseVariables) fields.Add(L("Manager.Variables"));
        if (before.OutputMode != after.OutputMode) fields.Add(L("Manager.OutputMode"));
        if (before.CodeFormat != after.CodeFormat) fields.Add(L("Manager.CodeFormat"));
        if (before.ImagePath != after.ImagePath) fields.Add(L("Manager.ImageSection"));
        return string.Join(" · ", fields);
    }

    private void ClearSavedHint()
    {
        if (SavedHint.Visibility == Visibility.Collapsed) return;
        SavedHint.BeginAnimation(OpacityProperty, null);
        SavedHint.Opacity = 0;
        SavedHint.Visibility = Visibility.Collapsed;
    }

    private bool EditorIsDirty(SnippetEdit? edit = null) =>
        _editing != null && _baseline != null && ((edit ?? CurrentEdit()) != _baseline ||
            (_uncommittedSnippets.Contains(_editing.Id) && !_editing.IsBlankDraft(L("Manager.NewSnippetName"))));

    // Flush the editor fields back into the snippet currently loaded, so switching
    // selection (or closing) never silently discards unsaved edits.
    private void CommitEditor()
    {
        if (_editing == null) return;
        // Preserve untouched imported values, but match the preview when pasting a new abbreviation.
        if (Abbr.Text != _baseline?.Abbr) Abbr.Text = Abbr.Text.Trim();
        var edit = CurrentEdit();
        if (edit != SnippetEdit.From(_editing) || EditorIsDirty(edit))
        {
            edit.ApplyTo(_editing);
            _editing.UpdatedAt = DateTimeOffset.UtcNow;
            if (_editingCategory != null) _dirty.Add(_editingCategory);
        }
    }

    /// <summary>Commit the editor onto the loaded snippet, write just that snippet's category, and
    /// take a fresh baseline. The single "the user said save" path — used by the Save button's
    /// prompt-free flow's sibling and by every TryLeaveEditor prompt that answers Save.</summary>
    private bool CommitAndPersistCurrent()
    {
        if (!EnsureFreshForWrite()) return false;
        CommitEditor();
        bool ok = _editingCategory == null || PersistCategory(_editingCategory);
        if (!ok) { AlertSaveFailed(); return false; }
        ResetBaseline();
        // A rename changes the list label and can create or break a {片段:名称} reference.
        Snippets.Items.Refresh();
        if (SortMode == SnippetSort.Modified || _categoryFilter != default) QueueSortedRefresh();
        Body.Rescan();
        return ok;
    }

    /// <summary>
    /// Gate every path that leaves the snippet currently in the editor. Returns false when the
    /// user chose Cancel, a required save failed, or a stale-library reload discarded the local snapshot; the caller
    /// MUST then abort whatever it was doing (the navigation can be retried after the reload).
    /// <para>Structural operations call this too, but what it asks about is the half-finished
    /// snippet sitting in the EDITOR (those operations move the selection or rewrite the list).
    /// It never asks about the structural operation itself — renames, drags and deletes are
    /// deliberate acts with a visible result and keep their own existing save timing.</para>
    /// </summary>
    private bool TryLeaveEditor()
    {
        if (!EditorIsDirty()) return true;
        if (IsStale)
        {
            // The dialog below would save into a stale model; offer the reload first.
            return EnsureFreshForWrite();
        }

        // The list may already highlight the destination. Identify the draft from the
        // loaded editor rather than the new selection.
        string context = $"{_editingCategory?.Name} / {EditorTitle.Text}";
        if (ChangedFields.Text.Length > 0) context += "\n" + ChangedFields.Text;
        bool? choice = AppDialog.ConfirmSaveDiscard(this, L("App.Name"), context + "\n\n" + L("Manager.UnsavedConfirm"),
            L("Manager.Save"), L("Manager.DontSave"), L("Dialog.Cancel"));
        if (choice == null) return false;

        if (choice == true) return CommitAndPersistCurrent();
        RestoreEditorFromBaseline();
        return true;
    }

    /// <summary>Restore both controls and the model: a failed save may already have copied the
    /// draft into the model, and a later category save must not resurrect a discarded edit.</summary>
    private void RestoreEditorFromBaseline()
    {
        if (_baseline is not { } b) return;
        if (_editing != null && _uncommittedSnippets.Remove(_editing.Id))
        {
            var category = _editingCategory;
            category?.Snippets.Remove(_editing);
            RefreshShortcuts();
            if (category != null) ReleaseUnchangedCategory(category);
            _editing = null;
            _editingCategory = null;
            CleanupCreatedImages(preserveDrafts: true);
            return;
        }
        if (_editing != null)
        {
            b.ApplyTo(_editing);
            _editing.UpdatedAt = _baselineUpdatedAt;
        }
        if (_editingCategory != null) ReleaseUnchangedCategory(_editingCategory);
        CleanupCreatedImages(preserveDrafts: true);
        FillEditor(b);
    }

    private void ReleaseUnchangedCategory(Category category)
    {
        var saved = AppState.Current.Categories.FirstOrDefault(c => c.Name == category.Name);
        if (saved == null && category.Snippets.Count == 0)
        {
            _cats.Remove(category);
            _dirty.Remove(category);
        }
        else if (saved != null && saved.Color == category.Color && category.Snippets
            .Select(s => (s.Id, SnippetEdit.From(s), s.UpdatedAt))
            .SequenceEqual(saved.Snippets.Select(s => (s.Id, SnippetEdit.From(s), s.UpdatedAt))))
            _dirty.Remove(category);
    }

    /// <summary>Drop empty drafts so a "new" the user abandoned isn't kept as a blank row (see
    /// Snippet.IsBlankDraft). Runs only on window close: while the Manager is open a blank row may be
    /// one the user just created and is about to fill (or lined up several of), so pruning on every
    /// Save would delete those — and an unrelated blank starter in another category — out from under
    /// them. By close, a still-blank draft is genuinely abandoned. Marks touched categories dirty so
    /// the removal is written, and clears the editor reference if the edited snippet was removed.</summary>
    private void PruneBlankDrafts()
    {
        var defaultName = L("Manager.NewSnippetName");   // resolve the localized label once, not per snippet
        foreach (var c in _cats)
            if (c.Snippets.RemoveAll(s => s.IsBlankDraft(defaultName)) > 0) _dirty.Add(c);
        if (_editing != null && !_cats.Any(c => c.Snippets.Contains(_editing)))
        {
            _editing = null; _editingCategory = null;
        }
    }

    /// <summary>
    /// Write every dirty category. A write can throw (IOException) when the data folder is a
    /// sync drive and the client has the file open — catch it so a save never crashes the app;
    /// the category stays dirty and retries on the next save/close. Returns false if any failed.
    ///
    /// Callers decide how to report failure. Navigation and close must keep the draft available
    /// for retry when a required write fails.
    /// </summary>
    private bool PersistDirty()
    {
        if (IsStale || AppState.Current.IsLibraryBusy) return false;
        bool ok = true;
        foreach (var c in _dirty.ToList())
            if (!PersistCategory(c))
            {
                ok = false;
                if (_saveFailureKey == "Manager.StaleNotice") break;
            }
        return ok;
    }

    /// <summary>Write ONE dirty category; drop it from _dirty on success. Returns false if the
    /// write threw (it stays dirty for a later retry). Lets a specific commit point (DeleteSnippets)
    /// report its own category's failure without misattributing an unrelated dirty category's.</summary>
    private bool PersistCategory(Category c)
    {
        if (!_dirty.Contains(c)) return true;
        if (IsStale || AppState.Current.IsLibraryBusy) return false;
        _saveFailureKey = "Manager.SaveFailed";
        try
        {
            var previousImages = AppState.Current.Categories.Where(x => x.Name == c.Name)
                .SelectMany(x => x.Snippets).Where(s => s.IsImage).Select(s => s.ImagePath).ToList();
            AppState.Current.SaveCategory(c);
            _dirty.Remove(c);
            foreach (var snippet in c.Snippets) _uncommittedSnippets.Remove(snippet.Id);
            RefreshShortcuts();
            _loadedVersion = AppState.Current.DataVersion;
            foreach (var image in previousImages.Except(c.Snippets.Select(s => s.ImagePath), StringComparer.OrdinalIgnoreCase))
                AppState.Current.Store.DeleteUnreferencedImage(image);
            CleanupCreatedImages(preserveDrafts: true);
            return true;
        }
        catch (Core.Persistence.LibraryChangedException ex)
        {
            Core.Log.Error("save conflict", ex);
            _saveFailureKey = "Manager.StaleNotice";
            ReloadAfterConflict();
            return false;
        }
        catch (Exception ex)
        {
            Core.Log.Error("save category", ex);
            if (ex is InvalidDataException or System.Text.Json.JsonException) _saveFailureKey = "Msg.LibraryLoadWarning";
            return false;
        }
        finally { UpdateSaveStatus(); }
    }

    private async void ReloadAfterConflict()
    {
        try { await AppState.Current.ReloadDataAsync(); }
        catch (Exception ex) { Core.Log.Error("reload after save conflict", ex); }
    }

    /// <summary>The one "save failed" message. Centralized so every disk-write catch reports it
    /// identically and a future change (e.g. surfacing the exception detail) lands in one place.</summary>
    private void AlertSaveFailed() => AppDialog.Alert(this, L("App.Name"), L(_saveFailureKey));

    // ---------- snippet list (filter-aware) ----------
    private string _filter = "";
    private bool _filterRefreshPending;
    private readonly DispatcherTimer _filterDebounce = new() { Interval = TimeSpan.FromMilliseconds(120) };

    public static readonly DependencyProperty NameQueryProperty =
        DependencyProperty.Register(nameof(NameQuery), typeof(string), typeof(ManagerWindow), new PropertyMetadata(""));
    public static readonly DependencyProperty BodyQueryProperty =
        DependencyProperty.Register(nameof(BodyQuery), typeof(string), typeof(ManagerWindow), new PropertyMetadata(""));
    public string NameQuery => (string)GetValue(NameQueryProperty);
    public string BodyQuery => (string)GetValue(BodyQueryProperty);

    private void OnClearFilter(object sender, RoutedEventArgs e)
    {
        FilterBox.Clear();
        FilterBox.Focus();
        ApplyFilter();
    }

    private void OnFilterKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && FilterBox.Text.Length > 0 && Keyboard.Modifiers == ModifierKeys.None)
        {
            OnClearFilter(sender, e);
            e.Handled = true;
        }
    }

    private void OnSelectResults(object sender, RoutedEventArgs e)
    {
        if (_filterDebounce.IsEnabled) ApplyFilter();
        if (_filterRefreshPending || Snippets.Items.Count == 0) return;
        if (Snippets.SelectedItems.Count == Snippets.Items.Count) KeepOnlyPrimary();
        else Snippets.SelectAll();
    }

    private void OnFilterChanged(object s, TextChangedEventArgs e)
    {
        // Keep the effective filter current immediately, but defer the full-category scan:
        // typing a word otherwise rebuilds the list once per keystroke, scanning every body.
        _filter = FilterBox.Text.Trim();
        _filterDebounce.Stop();
        _filterDebounce.Start();
        UpdateOrganization();
    }

    private void ApplyFilter()
    {
        _filterDebounce.Stop();
        // A DispatcherTimer keeps ticking inside ShowDialog's nested loop. Refreshing here would
        // move the selection behind the modal (and can stack a second unsaved-changes prompt).
        if (HasOpenOwnedWindow()) { _filterRefreshPending = true; return; }
        _filterRefreshPending = false;
        if (SelectedCategory is not { } category) { UpdateFilterStatus(); return; }
        var items = FilteredSnippets(category);
        var selected = SelectedSnippets().ToHashSet();
        if (_editing != null && items.Contains(_editing))
        {
            // ItemsSource briefly removes every selection. Avoid leaving a matching draft,
            // and never carry hidden rows into a batch operation.
            _revertingSelection = true;
            try
            {
                Snippets.ItemsSource = items;
                Snippets.SelectedItem = _editing;
                foreach (var item in items)
                    if (item != _editing && selected.Contains(item)) Snippets.SelectedItems.Add(item);
                Snippets.ScrollIntoView(_editing);
            }
            finally { _revertingSelection = false; }
        }
        else
        {
            bool wasDirty = EditorIsDirty();
            if (!TryLeaveEditor())
            {
                _categoryFilter = _appliedCriteria;
                // Favorites and usage can change independently of the editor.
                // If Cancel keeps a draft, leave that row visible.
                bool changed = _editing != null && !MatchesCriteria(_editing, _categoryFilter, DateTimeOffset.Now);
                if (changed) _categoryFilter = _appliedCriteria = default;
                UpdateFilterStrip();
                FilterBox.Text = _appliedFilter;
                _filterDebounce.Stop();
                FilterField.SelectedIndex = _appliedField;
                if (changed && _editing != null && MatchesKeyword(_editing)) ApplyFilter();
                UpdateOrganization();
                return;
            }
            // Saving or discarding can change which rows match.
            if (wasDirty) items = FilteredSnippets(category);
            Snippets.ItemsSource = items;
            // Filtering out the editor row should not replace a surviving selection
            // with an unrelated first match.
            foreach (var item in items)
                if (selected.Contains(item)) Snippets.SelectedItems.Add(item);
            if (items.Count > 0 && Snippets.SelectedItems.Count == 0) Snippets.SelectedIndex = 0;
        }
        UpdateFilterStatus();
    }

    private enum SearchField { All, Name, Body, Abbr }

    private string _appliedFilter = "";
    private int _appliedField;

    private void UpdateFilterStatus()
    {
        _appliedCriteria = _categoryFilter;
        _appliedFilter = _filter;
        _appliedField = FilterField.SelectedIndex;
        var field = (SearchField)_appliedField;
        SetValue(NameQueryProperty, field is SearchField.All or SearchField.Name ? _filter : "");
        SetValue(BodyQueryProperty, field is SearchField.All or SearchField.Body ? _filter : "");
        int count = Snippets.Items.Count;
        ResultCount.Text = !HasFilter ? count.ToString() : $"{count}/{SelectedCategory?.Snippets.Count ?? 0}";
        ResultCount.ToolTip = string.Format(L("Search.Count.Hits"), count);
        NoMatches.Visibility = count == 0 && HasFilter ? Visibility.Visible : Visibility.Collapsed;
        NoMatches.Text = _categoryFilter != default ? L("Manager.FilterMiss") : string.Format(L("Search.NoMatch"), _filter);
        NoMatches.ToolTip = NoMatches.Text;
        UpdateOrganization();
    }

    private List<Snippet> FilteredSnippets(Category c)
    {
        if (!HasFilter) return SortRows(c.Snippets, sn => sn).ToList();
        var now = DateTimeOffset.Now;
        var matches = c.Snippets.Where(sn => MatchesCriteria(sn, _categoryFilter, now) && MatchesKeyword(sn));
        return SortRows(matches, sn => sn).ToList();
    }

    /// <summary>Re-apply the filter; keep <paramref name="select"/> selected when it still matches, else select the first row.</summary>
    private void RefreshSnippets(Snippet? select = null)
    {
        _filterDebounce.Stop();
        if (SelectedCategory is not { } c) { Snippets.ItemsSource = null; UpdateFilterStatus(); return; }
        var items = FilteredSnippets(c);
        Snippets.ItemsSource = items;
        if (select != null && items.Contains(select)) Snippets.SelectedItem = select;
        else if (items.Count > 0) Snippets.SelectedIndex = 0;
        UpdateFilterStatus();
        UpdateSaveStatus();
    }

    private void OnCategorySelected(object s, SelectionChangedEventArgs e)
    {
        UpdateOrganization();
        if (_revertingSelection) return;
        if (!TryLeaveEditor())
        {
            _revertingSelection = true;
            try { Categories.SelectedItem = _editingCategory; }
            finally { _revertingSelection = false; }
            return;
        }
        CategoryQuery.Clear();
        RefreshSnippets();
    }

    private void OnSnippetSelected(object s, SelectionChangedEventArgs e)
    {
        UpdateOrganization();
        if (_revertingSelection || (_editing != null && SelectedSnippet == _editing)) return;
        var previousDraft = _editing;
        if (!TryLeaveEditor())
        {
            // Cancelled: SelectionChanged already moved the selection, so put it back. The
            // re-entrancy flag stops that assignment prompting a second time.
            _revertingSelection = true;
            try
            {
                var previous = Snippets.SelectedItems.Cast<Snippet>().Except(e.AddedItems.Cast<Snippet>())
                    .Concat(e.RemovedItems.Cast<Snippet>()).ToArray();
                Snippets.SelectedItem = _editing;
                foreach (var sn in previous)
                    if (Snippets.Items.Contains(sn) && !Snippets.SelectedItems.Contains(sn)) Snippets.SelectedItems.Add(sn);
            }
            finally { _revertingSelection = false; }
            return;
        }

        // The filtered list is a snapshot. Discarding a new draft removed it
        // from its category, so rebuild the rows before another action can pick it.
        if (previousDraft != null && _editing == null && SelectedCategory is { } category
            && Snippets.Items.Contains(previousDraft) && !category.Snippets.Contains(previousDraft))
        {
            _revertingSelection = true;
            try { RefreshSnippets(SelectedSnippet); }
            finally { _revertingSelection = false; }
            Categories.Items.Refresh();
        }
        ClearMoveNotice();
        _editing = SelectedSnippet;
        _editingCategory = _editing == null ? null : SelectedCategory;
        if (_quickItem != null && _editing != _quickItem) SetResultView(ResultView.Closed);
        ResetBaseline(fillEditor: true);
    }

    private bool _fillingEditor;

    private void FillEditor(SnippetEdit? edit)
    {
        // WPF raises change events synchronously. Only compare the complete form and scan
        // the library once, including when two consecutive snippets share an abbreviation.
        _fillingEditor = true;
        try
        {
            SnippetName.Text = edit?.Name ?? "";
            Abbr.Text = edit?.Abbr ?? "";
            Body.Text = edit?.Body ?? "";
            UseVars.IsChecked = edit?.UseVariables == true;
            OutputMode.SelectedIndex = Math.Max(0, Array.IndexOf(OutputModes, edit?.OutputMode));
            UpdateSnippetImage();
        }
        finally { _fillingEditor = false; }
        ClearSavedHint();
        EditorScroll.ScrollToTop();
        EditorPane.IsEnabled = edit != null;
        UpdateStats();
        UpdateAbbrConflictHint();
        UpdateSaveStatus();
    }

    /// <summary>Demystify frecency: show how often (and when) the selected snippet was sent.</summary>
    private string UsageText(string id)
    {
        int count = UseCount(id);
        if (count == 0) return L("Manager.NeverUsed");
        var last = LastUsed(id);
        return string.Format(L("Manager.UsageStat"), count,
            last?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") ?? "—");
    }

    // ---------- image snippets ----------
    // Decode off the UI thread: ImageLoader uses BitmapCacheOption.OnLoad, which reads and
    // decodes the whole file synchronously — and if the image is a OneDrive "files on-demand"
    // placeholder, merely touching it forces a synchronous download. Doing that on the UI
    // thread froze the window on a simple click. ImageLoader.Load Freezes the bitmap, so it's
    // safe to build on the background thread and assign on the UI thread.
    private int _imageLoadGen;   // UI-thread only: newest image load wins
    private async void UpdateSnippetImage()
    {
        UpdateSaveStatus();
        int gen = ++_imageLoadGen;
        _showBody = false;
        ApplyImageSection();
        SnippetImage.ImageSource = null;
        ImageStatus.Text = "…";
        ViewImage.IsEnabled = ImageCanvas.IsEnabled = false;
        if (_editing is not { IsImage: true } s) return;
        var image = await ImageLoader.LoadAsync(s.ImagePath, 960);
        if (gen != _imageLoadGen) return;
        SnippetImage.ImageSource = image;
        ImageStatus.Text = image == null ? L("Image.Error") : "";
        ViewImage.IsEnabled = ImageCanvas.IsEnabled = image != null;
    }

    private async void OnViewImage(object sender, RoutedEventArgs e)
    {
        if (_editing is not { IsImage: true } snippet) return;
        int gen = _imageLoadGen;
        ViewImage.IsEnabled = ImageCanvas.IsEnabled = false;
        var image = await ImageLoader.LoadAsync(snippet.ImagePath);
        if (gen != _imageLoadGen || !IsVisible) return;
        ViewImage.IsEnabled = ImageCanvas.IsEnabled = true;
        if (image == null) { ImageError(); return; }
        new ImageViewer(image) { Owner = this }.ShowDialog();
    }

    private void ImageError() => AppDialog.Alert(this, L("Manager.ImageSection"), L("Image.Error"));

    private void OnImageFromClipboard(object sender, RoutedEventArgs e)
    {
        if (_editing == null) return;
        BitmapSource? img = null;
        for (int i = 0; i < 5 && img == null; i++)
        {
            try { img = Clipboard.GetImage(); break; }
            catch (System.Runtime.InteropServices.COMException) { System.Threading.Thread.Sleep(30); }
            catch { ImageError(); return; }
        }
        if (img == null)
        {
            AppDialog.Alert(this, L("Manager.ImageSection"), L("Image.NoClipboard"));
            return;
        }
        try { SetImage(EncodePng(img), ".png"); }
        catch { ImageError(); }
    }

    private async void OnImageFromFile(object sender, RoutedEventArgs e)
    {
        if (_editing == null) return;
        var dlg = new Microsoft.Win32.OpenFileDialog
        { Filter = L("Manager.ImageSection") + "|*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.webp" };
        if (dlg.ShowDialog(this) == true) await ImportImageAsync(dlg.FileName);
    }

    private static bool IsImageFile(string file) =>
        Path.GetExtension(file).ToLowerInvariant() is ".png" or ".jpg" or ".jpeg" or ".gif" or ".bmp" or ".webp";

    private static string? DroppedImage(DragEventArgs e) =>
        e.AllowedEffects.HasFlag(DragDropEffects.Copy) &&
        e.Data.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files && IsImageFile(files[0])
            ? files[0] : null;

    private void OnImageDragOver(object sender, DragEventArgs e)
    {
        if (_dragSource != null)
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }
        if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
        e.Effects = DroppedImage(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private async void OnImageDrop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
        e.Handled = true;
        var file = DroppedImage(e);
        e.Effects = file == null ? DragDropEffects.None : DragDropEffects.Copy;
        if (file != null) await ImportImageAsync(file);
        else ImageError();
    }

    private int _importGen;

    internal async Task ImportImageAsync(string file)
    {
        if (!IsImageFile(file)) { ImageError(); return; }
        int load = _imageLoadGen, request = ++_importGen;
        bool Current() => load == _imageLoadGen && request == _importGen && IsVisible;
        try
        {
            var data = await Task.Run(() =>
            {
                byte[] bytes = File.ReadAllBytes(file);
                // Verify decodability before replacing a working draft, including optional WIC codecs.
                using var stream = new MemoryStream(bytes);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.DecodePixelWidth = 96;
                bitmap.EndInit();
                return bytes;
            });
            if (Current()) SetImage(data, Path.GetExtension(file));
        }
        catch { if (Current()) ImageError(); }
    }

    private void OnImageRemove(object sender, RoutedEventArgs e)
    {
        if (_editing == null) return;
        if (!EnsureFreshForWrite()) return;
        _editing.ImagePath = "";
        _editing.UpdatedAt = DateTimeOffset.UtcNow;
        if (_editingCategory != null) _dirty.Add(_editingCategory);
        UpdateSnippetImage();
    }

    private void SetImage(byte[] data, string ext)
    {
        if (_editing == null) return;
        if (!EnsureFreshForWrite()) return;
        _editing.ImagePath = AppState.Current.Store.SaveImage(data, ext);
        _createdImages.Add(_editing.ImagePath);
        _editing.UpdatedAt = DateTimeOffset.UtcNow;
        if (_editingCategory != null) _dirty.Add(_editingCategory);
        UpdateSnippetImage();
    }

    private void CleanupCreatedImages(bool preserveDrafts = false)
    {
        foreach (var image in _createdImages.ToList())
        {
            if (preserveDrafts && _cats.SelectMany(c => c.Snippets).Any(s => s.ImagePath == image)) continue;
            _imageStore.DeleteUnreferencedImage(image);
            _createdImages.Remove(image);
        }
    }

    private static byte[] EncodePng(BitmapSource img)
    {
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(img));
        using var ms = new MemoryStream();
        enc.Save(ms);
        return ms.ToArray();
    }

    private static string L(string key) => LocalizationService.Instance[key];

    private void OnCategoryColor(object sender, RoutedEventArgs e)
    {
        if (SelectedCategory is not Category c || sender is not MenuItem b) return;
        if (!TryLeaveEditor()) return;
        if (!EnsureFreshForWrite()) return;
        var prevColor = c.Color;
        c.Color = (b.Tag as string) ?? "";
        try
        {
            AppState.Current.SaveCategory(c);
            _loadedVersion = AppState.Current.DataVersion;
        }
        catch { c.Color = prevColor; AlertSaveFailed(); }   // write didn't happen — revert to match disk
        Categories.Items.Refresh();
    }

    private void OnAddCategory(object s, RoutedEventArgs e)
    {
        if (!TryLeaveEditor()) return;
        if (!EnsureFreshForWrite()) return;
        var name = PromptCategoryName();
        if (name == null || !EnsureFreshForWrite()) return;
        if (!PersistDirty()) { AlertSaveFailed(); return; }
        FilterBox.Clear();
        _categoryFilter = default;
        UpdateFilterStrip();
        // Seed the new category with one starter snippet, so the (always-visible) editor is
        // bound to a real item from the start — otherwise anything typed into the fields of a
        // brand-new, empty category would be silently discarded on save.
        var first = new Snippet { Name = L("Manager.NewSnippetName") };
        var cat = new Category { Name = name, Snippets = { first } };
        AppState.Current.MarkSelfWrite();
        // On failure no index entry is committed, so the category doesn't appear. (SaveCategory
        // writes the file then the index; a rare partial failure — file written, index write
        // failed — can leave an orphan .json that the index-driven load simply ignores. Cleaning
        // it up would need transactional writes, which this file store doesn't do.)
        try { AppState.Current.Store.SaveCategory(cat); }
        catch { AlertSaveFailed(); return; }
        ReloadAndPublish();
        SelectCategoryByName(name);                // its lone snippet auto-selects (RefreshSnippets picks row 0)
        FocusNameField();                          // ready to rename the starter snippet
    }

    private void SelectCategoryByName(string name)
    {
        if (_cats.FirstOrDefault(x => x.Name == name) is { } c)
        {
            Categories.SelectedItem = c;
            Categories.ScrollIntoView(c);
        }
    }

    private string? PromptCategoryName()
    {
        var name = AppDialog.Prompt(this, L("Manager.NewCategory"), L("Manager.CategoryName"), UniqueCategoryName());
        if (string.IsNullOrWhiteSpace(name)) return null;
        if (_cats.Any(x => x.Name == name))
        {
            AppDialog.Alert(this, L("App.Name"), L("Manager.DuplicateCategory"));
            return null;
        }
        return name;
    }

    /// <summary>A default name for a new category — the localized base, suffixed to stay unique.</summary>
    private string UniqueCategoryName()
    {
        var baseName = L("Manager.NewCategoryName");
        if (_cats.All(x => x.Name != baseName)) return baseName;
        for (int i = 2; ; i++)
        {
            var candidate = $"{baseName} {i}";
            if (_cats.All(x => x.Name != candidate)) return candidate;
        }
    }

    private void OnRenameCategory(object s, RoutedEventArgs e)
    {
        if (!TryLeaveEditor()) return;
        if (!EnsureFreshForWrite()) return;
        if (SelectedCategory is not { } c) return;
        var name = AppDialog.Prompt(this, L("Manager.RenameCategory"), L("Manager.CategoryName"), c.Name);
        if (string.IsNullOrWhiteSpace(name) || name == c.Name) return;
        if (_cats.Any(x => x != c && x.Name == name))
        {
            AppDialog.Alert(this, L("App.Name"), L("Manager.DuplicateCategory"));
            return;
        }
        if (!PersistDirty()) { AlertSaveFailed(); return; }
        var oldName = c.Name;
        c.Name = name;
        // One store operation: it writes the new-name file and index entry and drops the old file,
        // keeping the category's POSITION — saving the new name and then deleting the old one used
        // to append it to the end of the list, so a rename also moved it. On failure revert the
        // in-memory name and abort with a message rather than a raw exception.
        AppState.Current.MarkSelfWrite();
        try
        {
            AppState.Current.Store.RenameCategory(oldName, c);
        }
        catch { c.Name = oldName; AlertSaveFailed(); return; }
        ReloadAndPublish();
        SelectCategoryByName(name);
    }

    private void OnDeleteCategory(object s, RoutedEventArgs e)
    {
        if (!EnsureFreshForWrite()) return;
        if (SelectedCategory is not { } c) return;
        if (!AppDialog.Confirm(this, L("App.Name"),
                string.Format(L("Manager.DeleteCategoryConfirm"), c.Name), L("Manager.Delete"))) return;
        _dirty.Remove(c);   // don't bother persisting a category we're about to delete
        int idx = Categories.SelectedIndex;
        if (!PersistDirty()) { _dirty.Add(c); AlertSaveFailed(); return; }
        // Copy the snippets to the trash and delete the category on disk, BEFORE mutating the model:
        // on failure abort with a message rather than a raw exception, and re-add c to _dirty so its
        // own unsaved edits (dropped above) aren't lost. The snippets live on in the trash 30 days.
        // KNOWN LIMITATION: if MoveToTrash succeeds but DeleteCategory fails, the snippets sit in
        // the trash while still live in the library (a duplicate on restore, and a retry appends
        // another copy) — a non-transactional artifact not worth undoing here (the undo is itself a
        // write that can fail).
        try
        {
            if (c.Snippets.Count > 0) MoveToTrash(c.Name, c.Snippets.ToArray());
            AppState.Current.MarkSelfWrite();
            AppState.Current.Store.DeleteCategory(c.Name);
        }
        catch { _dirty.Add(c); AlertSaveFailed(); return; }
        if (_editingCategory == c) { _editing = null; _editingCategory = null; }
        ReloadAndPublish();
        if (_cats.Count > 0) Categories.SelectedIndex = Math.Min(idx, _cats.Count - 1);
    }

    private void OnAddSnippet(object s, RoutedEventArgs e)
    {
        if (_editing != null && _editing.IsBlankDraft(L("Manager.NewSnippetName")) && !EditorIsDirty())
        {
            FocusNameField();
            return;
        }
        AddSnippet("", "");
    }

    private void OnDuplicateSnippet(object s, RoutedEventArgs e)
    {
        if (!DuplicateButton.IsEnabled || SelectedCategory is not { } c || SelectedSnippet is not { } sn) return;
        if (!TryLeaveEditor() || !EnsureFreshForWrite() || SelectedCategory != c) return;
        if (!c.Snippets.Contains(sn)) { RefreshSnippets(); return; }
        // Abbr stays empty: two snippets with the same abbreviation would be ambiguous.
        var copy = new Snippet { Name = NextName(sn.Name), Body = sn.Body, UseVariables = sn.UseVariables, OutputMode = sn.OutputMode, CodeFormat = sn.CodeFormat };
        if (sn.IsImage)
        {
            // Copy the image file — sharing one file would break when either snippet is deleted.
            try
            {
                var source = AppState.Current.Store.ResolveImage(sn.ImagePath)
                             ?? throw new FileNotFoundException("image path is outside the library");
                var bytes = File.ReadAllBytes(source);
                var ext = Path.GetExtension(sn.ImagePath);
                copy.ImagePath = AppState.Current.Store.SaveImage(bytes, string.IsNullOrEmpty(ext) ? ".png" : ext);
                _createdImages.Add(copy.ImagePath);
            }
            catch { AlertSaveFailed(); return; }   // don't create a silently image-less duplicate
        }
        c.Snippets.Insert(c.Snippets.IndexOf(sn) + 1, copy);
        _dirty.Add(c);
        _uncommittedSnippets.Add(copy.Id);
        _copySource = (copy.Id, sn.Name);
        CategoryQuery.Clear();
        RevealThroughFilters(copy);
        RefreshSnippets(copy);
        Snippets.ScrollIntoView(copy);
        Categories.Items.Refresh();
        Body.Rescan();
        FocusNameField();
    }

    private List<Snippet> SelectedSnippets() => Snippets.SelectedItems.Cast<Snippet>().ToList();

    private void OnDeleteSnippet(object s, RoutedEventArgs e)
    {
        if (!DeleteButton.IsEnabled || SelectedCategory is not { } source) return;
        var rows = OrderedSelection();
        if (rows.Count > 1 && !AppDialog.Confirm(this, L("App.Name"), BatchDeleteMessage(source.Name, rows),
                string.Format(L("Manager.DeleteSelected"), rows.Count))) return;
        if (SelectedCategory != source || !TryLeaveEditor()) return;
        if (SelectedCategory != source || !rows.SequenceEqual(OrderedSelection())) return;
        rows.RemoveAll(sn => !source.Snippets.Contains(sn));
        if (rows.Count == 0) { RefreshSnippets(); return; }
        DeleteSnippets(rows);
    }

    private void DeleteSnippets(List<Snippet> selected)
    {
        if (!EnsureFreshForWrite()) return;
        if (SelectedCategory is not { } c || selected.Count == 0) return;
        DeleteRows(SnippetPositions([c], selected.ToHashSet()), global: false);
    }

    private sealed record SnippetPosition(Category Cat, Snippet Snippet, int Index);

    private static List<SnippetPosition> SnippetPositions(IEnumerable<Category> categories, HashSet<Snippet> selected) =>
        categories.SelectMany(c => c.Snippets.Select((sn, i) => new SnippetPosition(c, sn, i))
            .Where(row => selected.Contains(row.Snippet))).ToList();

    private static string ResultsDeleteMessage(List<SnippetPosition> rows)
    {
        var groups = rows.GroupBy(r => r.Cat).ToList();
        var question = groups.Count == 1
            ? string.Format(L("Manager.BatchConfirm"), rows.Count, groups[0].Key.Name)
            : string.Format(L("Manager.CrossConfirm"), rows.Count, groups.Count);
        return question + "\n\n" + string.Join("\n\n", groups.Select(group =>
            $"{group.Key.Name}  ·  {group.Count()}\n" +
            string.Join("\n", group.Select(r => "• " + SnippetLabel(r.Snippet)))));
    }

    private void OnDeleteResults(object sender, RoutedEventArgs e)
    {
        if (_shortcutTab != GlobalTab || _globalPicks.Count == 0) return;
        var rows = SnippetPositions(_cats, _globalPicks);
        if (rows.Count == 0 || !AppDialog.Confirm(this, L("App.Name"), ResultsDeleteMessage(rows),
                string.Format(L("Manager.DeleteSelected"), rows.Count))) return;
        // Dialogs can reload the library, discard a draft or change which rows still match.
        if (!TryLeaveEditor() || !EnsureFreshForWrite() || _shortcutTab != GlobalTab ||
            !rows.SequenceEqual(SnippetPositions(_cats, _globalPicks))) return;
        DeleteRows(rows, global: true);
    }

    private void DeleteRows(List<SnippetPosition> rows, bool global)
    {
        if (rows.Count == 0) return;
        int idx = Snippets.SelectedIndex;
        // Write the entire batch before touching any category, including its image references.
        DateTimeOffset deletedAt;
        try { deletedAt = SaveTrashBatch(rows.Select(r => (r.Cat.Name, r.Snippet))); }
        catch { AlertSaveFailed(); return; }
        var removing = rows.Select(r => r.Snippet).ToHashSet();
        if (_editing != null && removing.Contains(_editing)) { _editing = null; _editingCategory = null; }
        var categories = rows.Select(r => r.Cat).Distinct().ToList();
        foreach (var cat in categories)
        {
            cat.Snippets.RemoveAll(removing.Contains);
            _dirty.Add(cat);
        }
        ClearMoveUndo();
        _deleted.Push(new(rows, deletedAt, global));
        bool saved = true;
        foreach (var cat in categories)
        {
            if (PersistCategory(cat)) continue;
            saved = false;
            if (!_cats.Contains(cat)) { AlertSaveFailed(); return; }
        }
        PersistDirty();
        if (!saved) AlertSaveFailed();
        RefreshSnippets(global ? _editing : null);
        Body.Rescan();
        if (Snippets.Items.Count == 0) FillEditor(null);
        else if (!global) Snippets.SelectedIndex = Math.Min(idx, Snippets.Items.Count - 1);
        Categories.Items.Refresh();
        if (global) RefreshShortcuts();
        UpdateDeletionBar();
        if (global && IsActive) UndoButton.Focus();
    }

    // ---------- multi-select context menu (batch move / delete) ----------
    private void OnSnippetsMenuOpening(object sender, ContextMenuEventArgs e)
    {
        // A cancelled edit can restore the old selection underneath the pointer.
        if (!MoveButton.IsEnabled || Snippets.SelectedItems.Count == 0 || (e.CursorLeft >= 0 &&
            ItemsControl.ContainerFromElement(Snippets, e.OriginalSource as DependencyObject) is not ListBoxItem { IsSelected: true }))
        {
            e.Handled = true;
            return;
        }
        PopulateSelectionMenu();
    }

    // Icons ride the same vocabulary as the tray and row menus: every command
    // item in the app shows its glyph. Delete stays muted, not red — deletion here is
    // reversible (the trash's 30 days), and the danger colour means "gone for good".
    private MenuItem WithGlyph(string header, string glyph, System.Windows.Media.Brush? tint = null)
    {
        var mi = new MenuItem { Header = header, Style = (Style)FindResource("DarkMenuItem") };
        mi.Icon = new System.Windows.Controls.TextBlock
        {
            Text = glyph,
            FontFamily = new System.Windows.Media.FontFamily("Segoe MDL2 Assets"),
            FontSize = 14,
            Foreground = tint ?? (System.Windows.Media.Brush)FindResource("Brush.TextMuted"),
        };
        return mi;
    }

    private ContextMenu PopulateSelectionMenu()
    {
        var menu = Snippets.ContextMenu!;
        menu.Items.Clear();
        menu.FlowDirection = FlowDirection;
        int count = Snippets.SelectedItems.Count;
        if (count == 1)
        {
            var duplicate = WithGlyph(L("Manager.Duplicate"), "\uE8C8", (Brush)FindResource("Brush.Accent"));
            duplicate.InputGestureText = "Ctrl+D";
            duplicate.Click += OnDuplicateSnippet;
            menu.Items.Add(duplicate);
            var add = WithGlyph(L("Manager.AddSnippet"), "\uE710");
            add.InputGestureText = "Ctrl+N";
            add.Click += OnAddSnippet;
            menu.Items.Add(add);
            var rename = WithGlyph(L("Manager.Rename"), "\uE70F");
            rename.InputGestureText = "F2";
            rename.Click += OnRenameSnippet;
            menu.Items.Add(rename);
            menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        }

        var move = WithGlyph(L("Manager.MoveTo"), "\uE8DE");
        AddDestinations(move);
        menu.Items.Add(move);

        var chosen = OrderedSelection();
        bool remove = chosen.All(sn => AppState.Current.IsFavorite(sn.Id));
        var star = WithGlyph(L(remove ? "Ctx.Unfavorite" : "Ctx.Favorite"), remove ? "\uE735" : "\uE734",
            (Brush)FindResource("Brush.Star"));
        star.Click += (_, _) =>
        {
            var state = AppState.Current;
            foreach (var sn in chosen)
                if (state.IsFavorite(sn.Id) == remove) state.ToggleFavorite(sn.Id);
            FavoritesChanged();
        };
        menu.Items.Add(star);
        var del = WithGlyph(string.Format(L("Manager.DeleteSelected"), count), "\uE74D");
        del.Click += OnDeleteSnippet;
        menu.Items.Add(del);
        return menu;
    }

    /// <summary>--shots only: the selection menu exactly as a real right-click builds it.</summary>
    internal ContextMenu? ShotsSelectionMenu(bool multiple = false)
    {
        if (Snippets.Items.Count == 0) return null;
        Snippets.SelectedIndex = 0;
        if (multiple && Snippets.Items.Count > 1) Snippets.SelectedItems.Add(Snippets.Items[1]);
        return PopulateSelectionMenu();
    }

    /// <summary>--shots only: focus the new category button.</summary>
    internal void ShotsFocusGhost() => System.Windows.Input.Keyboard.Focus(AddCategoryButton);

    /// <summary>--shots only: show a duplicate draft without writing it to the library.</summary>
    internal void ShotsAbbrConflict()
    {
        if (Snippets.Items.Count < 2) return;
        Snippets.SelectedIndex = 0;
        if (Snippets.Items[1] is Snippet other && !string.IsNullOrEmpty(other.Abbr))
            Abbr.Text = other.Abbr;
    }

    /// <summary>--shots only: freeze the "✓ 已保存" flash at full opacity (it self-fades in 2s).</summary>
    internal void ShotsSaved() => FlashSaved(EditorTitle.Text, animate: false);

    /// <summary>Use the bundled icon for an offline preview without writing to a library.</summary>
    internal static BitmapSource ShotsPicture()
    {
        var icon = new IconBitmapDecoder(new Uri("pack://application:,,,/QuickText;component/Assets/quicktext.ico"),
            BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        return icon.Frames.MaxBy(frame => frame.PixelWidth)!;
    }

    internal void ShotsImageSection()
    {
        var picture = ShotsPicture();
        _editing = new Snippet { Name = "QuickText", ImagePath = "images/demo.png" };
        SnippetName.Text = _editing.Name;
        Abbr.Text = "";
        ApplyImageSection();
        SnippetImage.ImageSource = picture;
        ImageStatus.Text = "";
        ViewImage.IsEnabled = ImageCanvas.IsEnabled = true;
    }

    private ContextMenu? _destinationMenu;

    private void OnChooseDestination(object sender, RoutedEventArgs e)
    {
        if (_filterDebounce.IsEnabled) ApplyFilter();
        if (Snippets.SelectedItems.Count == 0) return;
        _destinationMenu = BuildDestinationMenu();
        _destinationMenu.IsOpen = true;
    }

    private void OnMoveResult(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        _destinationMenu = BuildDestinationMenu(button);
        _destinationMenu.IsOpen = true;
    }

    internal ContextMenu BuildDestinationMenu(Button? result = null)
    {
        var menu = new ContextMenu
        {
            Style = (Style)FindResource("DarkContextMenu"), FlowDirection = FlowDirection,
            PlacementTarget = result ?? (BatchBar.IsVisible ? BatchMove : MoveButton),
            Placement = result != null || BatchBar.IsVisible ? System.Windows.Controls.Primitives.PlacementMode.Bottom
                                           : System.Windows.Controls.Primitives.PlacementMode.Top
        };
        AddDestinations(menu, result == GlobalMove ? GlobalSelection() :
            result == null ? null : [(ShortcutRow)result.DataContext]);
        return menu;
    }

    private void AddDestinations(ItemsControl menu, List<ShortcutRow>? results = null)
    {
        var create = new MenuItem
        {
            Header = L("Manager.NewCategory") + "…", Style = (Style)FindResource("DarkMenuItem"),
            Icon = new TextBlock { Text = "\uE710", FontFamily = new FontFamily("Segoe MDL2 Assets"),
                Foreground = (Brush)FindResource("Brush.Accent") }
        };
        create.Click += (_, _) => MoveTo(null, results);
        menu.Items.Add(create);
        if (_cats.Count > 1) menu.Items.Add(new Separator { Style = (Style)FindResource("DarkMenuSeparator") });
        var itemStyle = (Style)FindResource("DarkMenuItem");
        var sources = results?.Select(r => r.Category).Distinct().ToList();
        var excluded = sources == null ? SelectedCategory : sources.Count == 1 ? sources[0] : null;
        foreach (var cat in _cats.Where(x => !ReferenceEquals(x, excluded)))
        {
            var target = cat;
            var mi = new MenuItem { Header = cat.Name, Style = itemStyle, ToolTip = cat.Name,
                HeaderTemplate = (DataTemplate)FindResource("CategoryMenuHeader") };
            var dot = new System.Windows.Shapes.Ellipse { Width = 8, Height = 8 };
            dot.SetBinding(System.Windows.Shapes.Shape.FillProperty, new System.Windows.Data.Binding(nameof(Category.Color))
            {
                Source = cat, Converter = (HexToBrushConverter)FindResource("HexBrush")
            });
            mi.Icon = dot;
            mi.Click += (_, _) => MoveTo(target, results);
            menu.Items.Add(mi);
        }
    }

    private bool MoveSelectedTo(Category? target) => MoveTo(target, null);

    private bool MoveTo(Category? target, List<ShortcutRow>? results)
    {
        ClearMoveNotice();
        var source = SelectedCategory;
        // Snapshot the menu's rows before a save or discard can change the visible results.
        var selection = results == null ? Snippets.SelectedItems.Cast<Snippet>().ToHashSet()
                                        : results.Select(r => r.Item).ToHashSet();
        if (selection.Count == 0 || !TryLeaveEditor() || !EnsureFreshForWrite()) return false;
        bool create = target == null;
        if (target == null)
        {
            var name = PromptCategoryName();
            if (name == null || !EnsureFreshForWrite()) return false;
            target = new Category { Name = name };
        }
        if (!create && !_cats.Contains(target)) return false;
        if (results == null && !ReferenceEquals(source, SelectedCategory)) return false;
        // Preserve library order across sources. Rows already in the destination stay in place.
        var sources = results?.Select(r => r.Category).ToHashSet();
        if (sources != null && !selection.IsSubsetOf(_cats.Where(sources.Contains).SelectMany(c => c.Snippets)))
            return false;
        var origins = _cats.Where(c => c != target && (sources?.Contains(c) ?? c == source));
        var groups = SnippetPositions(origins, selection).GroupBy(r => r.Cat).ToList();
        var positions = new List<SnippetPosition>();
        int moved = 0;
        bool complete = true;
        foreach (var group in groups)
        {
            var items = group.Select(r => r.Snippet).ToList();
            if (!MoveSnippets(group.Key, target, items))
            {
                complete = false;
                break;
            }
            ClearMoveUndo();
            if (create)
            {
                _cats.Add(target);
                create = false;
            }
            // A failed source write leaves the destination durable but the move incomplete.
            if (_dirty.Contains(group.Key))
            {
                complete = false;
                break;
            }
            moved += items.Count;
            if (results != null) positions.AddRange(group);
            _globalPicks.ExceptWith(items);
        }
        if (groups.Count == 0) return false;
        if (complete && results != null && results.Count > 1) _globalPicks.Clear();
        CategoryQuery.Clear();
        Categories.Items.Refresh();
        RefreshSnippets(results == null ? null : _editing);
        if (Snippets.Items.Count == 0) FillEditor(null);
        if (results != null) RefreshShortcuts();
        if (positions.Count > 0) ShowMoveUndo(target, positions);
        else if (moved > 0) ShowMoveNotice(string.Format(L("Manager.Moved"), moved, target.Name), completed: true);
        return complete;
    }

    private bool MoveSnippets(Category from, Category target, List<Snippet> snippets,
        IReadOnlyDictionary<Snippet, int>? originalIndices = null)
    {
        var added = snippets.Where(s => !target.Snippets.Any(t => t.Id == s.Id)).ToList();
        bool targetWasDirty = _dirty.Contains(target);
        if (originalIndices == null) target.Snippets.AddRange(added);
        else
            foreach (var sn in added)
                target.Snippets.Insert(Math.Min(originalIndices[sn], target.Snippets.Count), sn);
        _dirty.Add(target);
        if (!PersistCategory(target))
        {
            foreach (var sn in added) target.Snippets.Remove(sn);
            if (!targetWasDirty) _dirty.Remove(target);
            AlertSaveFailed();
            return false;
        }
        // The destination is durable before removing the source. A failed source write leaves a
        // recoverable duplicate, and the Id check above makes retrying that move idempotent.
        foreach (var sn in snippets)
        {
            if (_editing == sn) { _editing = null; _editingCategory = null; }
            from.Snippets.Remove(sn);
        }
        _dirty.Add(from);
        if (!PersistCategory(from)) AlertSaveFailed();
        return true;
    }

    private static DateTimeOffset MoveToTrash(string category, params Snippet[] snippets) =>
        SaveTrashBatch(snippets.Select(sn => (category, sn)));

    private static DateTimeOffset SaveTrashBatch(IEnumerable<(string Category, Snippet Item)> rows)
    {
        var state = AppState.Current;
        state.MarkSelfWrite();
        var trash = state.Store.LoadTrash();
        var deletedAt = DateTimeOffset.UtcNow;
        foreach (var (category, sn) in rows)
            trash.Add(new TrashEntry { Snippet = sn, Category = category, DeletedAt = deletedAt });
        state.MarkSelfWrite();
        state.Store.SaveTrash(trash);
        return deletedAt;
    }

    // ---------- undo delete (Ctrl+Z) ----------
    private sealed record DeletedBatch(List<SnippetPosition> Rows, DateTimeOffset DeletedAt, bool Global);
    private readonly Stack<DeletedBatch> _deleted = new();

    private void UpdateDeletionBar()
    {
        if (!_deleted.TryPeek(out var batch)) { DeletionBar.Visibility = Visibility.Collapsed; return; }
        ReviewDeleted.Visibility = batch.Global ? Visibility.Visible : Visibility.Collapsed;
        var groups = batch.Rows.GroupBy(r => r.Cat).ToList();
        ShowDeletion(groups[0].Key.Name, batch.Rows.Select(row => row.Snippet).ToList());
        if (groups.Count > 1)
        {
            DeletedNames.Text = string.Join("  ·  ", groups.Select(g => $"{g.Key.Name} ({g.Count()})"));
            UndoButton.ToolTip = DeletedCount.Text + "\n" + string.Join("\n", groups.Select(g =>
                $"{g.Key.Name} ({g.Count()})  /  " + string.Join(" · ", g.Take(4).Select(r => SnippetLabel(r.Snippet)))));
            System.Windows.Automation.AutomationProperties.SetHelpText(UndoButton, (string)UndoButton.ToolTip);
        }
    }

    private void ShowDeletion(string category, List<Snippet> rows)
    {
        DeletedCount.Text = rows.Count == 1 ? L("Manager.TrashedOne") : string.Format(L("Manager.Trashed"), rows.Count);
        var names = rows.Take(6).Select(SnippetLabel);
        DeletedNames.Text = category + " / " + string.Join(" · ", names) + (rows.Count > 6 ? " …" : "");
        UndoButton.ToolTip = DeletedCount.Text + "\n" + DeletedNames.Text;
        System.Windows.Automation.AutomationProperties.SetHelpText(UndoButton, (string)UndoButton.ToolTip);
        DeletionBar.Visibility = Visibility.Visible;
    }

    private static List<SnippetPosition> SampleDeletion()
    {
        var common = new Category { Name = "常用" };
        var templates = new Category { Name = "模板" };
        return [new(common, new Snippet { Name = "稍后回复", Abbr = "hf" }, 0),
                new(templates, new Snippet { Name = "稍后回复", Abbr = "sh" }, 0),
                new(templates, new Snippet { Name = "确认交付时间" }, 1)];
    }

    internal static void ShotsDeleteConfirm(AppDialog dialog)
    {
        var rows = SampleDeletion();
        dialog.MessageText.Text = ResultsDeleteMessage(rows);
        dialog.OkButton.Content = string.Format(L("Manager.DeleteSelected"), rows.Count);
    }

    internal void ShotsResultsDeleted()
    {
        foreach (var cat in _cats) cat.Snippets.RemoveAll(sn => sn.Name.Contains("回复"));
        ShowLibraryTab(GlobalTab);
        ShortcutQuery.Text = "回复";
        _deleted.Push(new(SampleDeletion(), DateTimeOffset.UtcNow, true));
        UpdateDeletionBar();
    }

    internal static void ShotsReview(TrashDialog dialog)
    {
        var rows = SampleDeletion();
        var now = DateTimeOffset.UtcNow;
        dialog.ShotsBatch(rows.Select(r => new TrashEntry { Snippet = r.Snippet, Category = r.Cat.Name, DeletedAt = now }).ToList());
    }

    internal void ShotsDeleted() => ShowDeletion("Sales", [new() { Name = "Welcome", Abbr = "hi" }, new() { Name = "Follow-up" }]);

    private void OnUndoDelete(object sender, RoutedEventArgs e) => UndoDelete();

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (!HasOpenOwnedWindow() && RouteResultKey(e))
        {
            e.Handled = true;
            return;
        }
        if (e.Key == Key.L && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && !HasOpenOwnedWindow())
        {
            if (AdvancedPane.IsVisible) CloseAdvanced();
            else OnAdvanced(this, e);
            e.Handled = true;
            return;
        }
        if (AdvancedPane.IsVisible && Keyboard.Modifiers == ModifierKeys.None &&
            (e.Key == Key.Escape || e.Key == Key.Enter && AdvancedPane.IsKeyboardFocusWithin && e.OriginalSource is not Button))
        {
            if (e.Key == Key.Enter) SetCriteria(Choices());
            else CloseAdvanced();
            e.Handled = true;
            return;
        }
        if (!FilterField.IsDropDownOpen && !OutputMode.IsDropDownOpen && !HasOpenOwnedWindow()
            && HandleLibraryKey(e.Key, Keyboard.Modifiers))
        {
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Escape && SelectionReview.IsVisible && !CategoryQuery.IsKeyboardFocusWithin
            && !FilterBox.IsKeyboardFocusWithin && !FilterField.IsDropDownOpen && !OutputMode.IsDropDownOpen)
        {
            SetReview(false);
            ReviewButton.Focus();
            e.Handled = true;
            return;
        }
        if (!FilterField.IsDropDownOpen && !OutputMode.IsDropDownOpen && !HasOpenOwnedWindow()
            && HandleCreationKey(e.Key, Keyboard.Modifiers))
        {
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.K && !HasOpenOwnedWindow()
            && !FilterField.IsDropDownOpen && !OutputMode.IsDropDownOpen)
        {
            CloseAdvanced();
            if (_shortcutTab != null) ShowLibraryTab(LibraryTab);
            CategoryQuery.Focus();
            CategoryQuery.SelectAll();
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers == ModifierKeys.Control && e.Key is Key.PageUp or Key.PageDown
            && !FilterField.IsDropDownOpen && !OutputMode.IsDropDownOpen && !HasOpenOwnedWindow())
        {
            StepSnippet(e.Key == Key.PageDown ? 1 : -1);
            e.Handled = true;
            return;
        }
        if (Body.IsKeyboardFocusWithin && Body.Tools.HandleKey(e.Key, Keyboard.Modifiers, expanded: false))
        {
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control && !HasOpenOwnedWindow()
            && e.OriginalSource is not TextBox)   // don't hijack undo inside text editors
        {
            if (!e.IsRepeat)
            {
                if (_moveUndo != null) UndoMove();
                else UndoDelete();
            }
            e.Handled = true;
        }
        else
        {
            // Ctrl+Shift+Enter / F11 while editing the body opens the enlarged editor.
            MaybeExpandBodyFromKey(e);
        }
        UpdateSaveStatus();
        base.OnPreviewKeyDown(e);
    }

    private void UndoDelete()
    {
        if (_deleted.Count == 0 || !TryLeaveEditor() || !EnsureFreshForWrite() || !_deleted.TryPeek(out var batch)) return;
        var (rows, deletedAt, global) = batch;
        // On retry, earlier groups may already be durable. Keep all trash copies until
        // every category has been saved, and never insert the same ID twice.
        var existing = _cats.SelectMany(c => c.Snippets).Select(s => s.Id).ToHashSet();
        foreach (var group in rows.GroupBy(r => r.Cat))
        {
            var cat = group.Key;
            bool wasDirty = _dirty.Contains(cat);
            var inserted = new HashSet<Snippet>();
            foreach (var row in group)
            {
                if (!existing.Add(row.Snippet.Id)) continue;
                cat.Snippets.Insert(Math.Min(row.Index, cat.Snippets.Count), row.Snippet);
                inserted.Add(row.Snippet);
            }
            if (inserted.Count == 0 && !wasDirty) continue;
            _dirty.Add(cat);
            if (!PersistCategory(cat))
            {
                cat.Snippets.RemoveAll(inserted.Contains);
                if (!wasDirty) _dirty.Remove(cat);
                Categories.Items.Refresh();
                RefreshShortcuts();
                RefreshSnippets(_editing);
                AlertSaveFailed();
                return;
            }
        }

        var ids = rows.Select(r => r.Snippet.Id).ToHashSet();
        var state = AppState.Current;
        try
        {
            state.MarkSelfWrite();
            var trash = state.Store.LoadTrash();
            if (trash.RemoveAll(t => t.DeletedAt == deletedAt && ids.Contains(t.Snippet.Id)) > 0)
            {
                state.MarkSelfWrite();
                state.Store.SaveTrash(trash);
            }
            _deleted.Pop();
            UpdateDeletionBar();
        }
        catch { AlertSaveFailed(); }   // the category is safe; retain the undo entry to retry cleanup
        Categories.Items.Refresh();
        RevealRestored(rows[0].Snippet.Id, rows.Count);
        if (global)
        {
            var destinations = rows.Select(r => r.Cat.Name).Distinct().ToList();
            ShowMoveNotice(string.Format(L("Trash.Restored"), rows.Count) + "  ·  " +
                string.Join(" / ", destinations), completed: true);
        }
        Body.Rescan();
    }

    private void RevealRestored(string id, int count)
    {
        foreach (var category in _cats)
        {
            if (category.Snippets.FirstOrDefault(sn => sn.Id == id) is not { } snippet) continue;
            CategoryQuery.Clear();
            RevealThroughFilters(snippet);
            Categories.SelectedItem = category;
            RefreshSnippets(snippet);
            Categories.ScrollIntoView(category);
            Snippets.ScrollIntoView(snippet);
            ShowMoveNotice(string.Format(L("Trash.Restored"), count) + " · " + SnippetLabel(snippet), completed: true);
            return;
        }
    }

    private void OnStepSnippet(object sender, RoutedEventArgs e) =>
        StepSnippet(sender == NextSnippet || sender == NextResult ? 1 : -1);

    private void StepSnippet(int delta)
    {
        if (_resultView != ResultView.Closed) { StepResult(delta); return; }
        if (_filterDebounce.IsEnabled || _filterRefreshPending || Snippets.SelectedIndex < 0) return;
        int index = Snippets.SelectedIndex + delta;
        if (index < 0 || index >= Snippets.Items.Count) return;
        var target = (Snippet)Snippets.Items[index];
        // Resolve the prompt before changing even the primary row of a multi-selection.
        if (!TryLeaveEditor()) return;
        if (SelectedCategory is not { } category || !category.Snippets.Contains(target)) return;
        if (Snippets.Items.Count != category.Snippets.Count || HasFilter)
            RefreshSnippets(target);
        else
            Snippets.SelectedItem = target;
        Snippets.ScrollIntoView(target);
    }

    private void CanSaveCommand(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _resultView != ResultView.Preview && !AppState.Current.IsLibraryBusy && !HasOpenOwnedWindow()
            && (_editing != null || _dirty.Count > 0);
        e.Handled = true;
    }

    private void OnSaveCommand(object sender, ExecutedRoutedEventArgs e)
    {
        OnSave(sender, e);
        e.Handled = true;
    }

    private void CanFindCommand(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = !HasOpenOwnedWindow();
        e.Handled = true;
    }

    private void OnFindCommand(object sender, ExecutedRoutedEventArgs e)
    {
        CloseAdvanced();
        var box = _shortcutTab == null ? FilterBox : GroupPicker.IsVisible ? GroupQuery : ShortcutQuery;
        box.Focus();
        box.SelectAll();
        e.Handled = true;
    }

    private void OnSave(object s, RoutedEventArgs e)
    {
        if (!EnsureFreshForWrite()) return;
        CommitEditor();
        // The inline warning remains actionable after saving, without blocking the next edit.
        var savedName = _editing == null ? "" : EditorTitle.Text;
        if (SelectedCategory is { } c) _dirty.Add(c);
        bool ok = PersistDirty();
        if (!ok) { AlertSaveFailed(); return; }
        _staleNoticeShown = false;
        ResetBaseline();   // what we just wrote is the new "unchanged" state
        // Rebuild the rows without refilling a still-matching editor. Refilling loses
        // the caret, selection, undo history and the current scroll position.
        ApplyFilter();
        Categories.Items.Refresh();
        Body.Rescan();
        UpdateAbbrConflictHint();
        FlashSaved(savedName);
    }

    private void FlashSaved(string name, bool animate = true)
    {
        SavedHint.BeginAnimation(OpacityProperty, null);
        SavedHint.Text = name.Length == 0 ? L("Manager.Saved") : $"{L("Manager.Saved")} · {name}";
        SavedHint.Visibility = Visibility.Visible;
        SavedHint.Opacity = 1;
        if (!animate) return;
        var fade = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromSeconds(1.4)))
            { BeginTime = TimeSpan.FromSeconds(0.7) };
        fade.Completed += (_, _) => SavedHint.Visibility = Visibility.Collapsed;
        SavedHint.BeginAnimation(OpacityProperty, fade);
    }

    // ---------- drag: reorder + move-to-category ----------
    private Point _dragStart;
    private object? _dragItem;   // Category or Snippet under the mouse at press

    private static T? FindAncestor<T>(DependencyObject? d) where T : DependencyObject =>
        TreeSearch.FindAncestor<T>(d);

    private void OnListPressed(object sender, MouseButtonEventArgs e)
    {
        _deferSelection = false;
        if (e.OriginalSource is DependencyObject hit && (FindAncestor<CheckBox>(hit) != null || FindAncestor<Button>(hit) != null))
        {
            _dragItem = null;
            return;
        }
        _dragStart = e.GetPosition(null);
        _dragItem = e.OriginalSource is DependencyObject d && FindAncestor<ListBoxItem>(d) is { } item
            ? item.DataContext : null;
        // Extended selection normally collapses on mouse-down. Defer a plain click
        // on an already selected row until we know whether it starts a drag.
        if (sender == Snippets && Keyboard.Modifiers == ModifierKeys.None && _dragItem is Snippet sn
            && Snippets.SelectedItems.Count > 1 && Snippets.SelectedItems.Contains(sn))
        {
            _deferSelection = Snippets.CaptureMouse();
            e.Handled = _deferSelection;
        }
    }

    private void OnListMove(object sender, MouseEventArgs e)
    {
        if (_dragItem == null || e.LeftButton != MouseButtonState.Pressed) return;
        var pos = e.GetPosition(null);
        if (Math.Abs(pos.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(pos.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance) return;
        var item = _dragItem;
        _dragItem = null;
        if (item is Snippet snippet)
        {
            ReleaseSnippetMouse();
            if (!Snippets.SelectedItems.Contains(snippet) || !BeginSnippetDrag()) return;
            try
            {
                DragDrop.DoDragDrop(Snippets, new DataObject("QuickText.SnippetSelection", "move"), DragDropEffects.Move);
            }
            finally { EndSnippetDrag(); }
        }
        else if (item is Category category && category == SelectedCategory)
            DragDrop.DoDragDrop(Categories, category, DragDropEffects.Move);
    }

    private static T? DropTarget<T>(DragEventArgs e) where T : class =>
        e.OriginalSource is DependencyObject d && FindAncestor<ListBoxItem>(d) is { } it
            ? it.DataContext as T : null;

    private void OnCategoriesDrop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(typeof(Category)) is Category dragged)
        {
            var target = DropTarget<Category>(e);
            if (target == null || ReferenceEquals(dragged, target)) return;
            int from = _cats.IndexOf(dragged);
            int to = _cats.IndexOf(target);
            if (from < 0 || to < 0) return;
            if (TryLeaveEditor() && EnsureFreshForWrite()) OrderCategory(dragged, from, to);
        }
    }

    // On short screens keep a full snippet row visible and the move action within reach.
    private void OnSidebarSizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool compact = e.NewSize.Height < 310;
        if (compact == (MoveLabel.Visibility == Visibility.Collapsed)) return;
        SnippetHeading.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        CompactNew.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        Grid.SetRow(MoveButton, compact ? 3 : 6);
        MoveButton.Margin = compact ? new Thickness(0, 10, 132, 0) : new Thickness(0, 6, 0, 0);
        MoveButton.Padding = compact ? new Thickness(4, 2, 4, 2) : new Thickness(6, 5, 6, 5);
        MoveLabel.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        MoveArrow.Text = compact ? "\uE8DE" : "\uE70D";
        SelectionCount.Margin = compact ? new Thickness() : new Thickness(0, 0, 10, 0);
        UpdateOrganization();
    }

    private void UpdateOrganization()
    {
        int index = Categories.SelectedIndex;
        bool browsing = CategoryMatches.Visibility != Visibility.Visible;
        CategoryActions.IsEnabled = browsing && index >= 0;
        CategoryUp.IsEnabled = browsing && index > 0;
        CategoryDown.IsEnabled = browsing && index >= 0 && index + 1 < _cats.Count;
        int count = Snippets.SelectedItems.Count;
        int row = Snippets.SelectedIndex;
        bool current = !_filterDebounce.IsEnabled && !_filterRefreshPending;
        EditorCategory.Text = SelectedCategory?.Name ?? "—";
        EditorPosition.Text = $"{row + 1} / {Snippets.Items.Count}";
        PreviousSnippet.IsEnabled = current && row > 0;
        NextSnippet.IsEnabled = current && row >= 0 && row + 1 < Snippets.Items.Count;
        bool sortable = CanReorder && count == 1 && row >= 0;
        SnippetUp.IsEnabled = sortable && row > 0;
        SnippetDown.IsEnabled = sortable && row + 1 < Snippets.Items.Count;
        MoveButton.IsEnabled = DeleteButton.IsEnabled = current && count > 0;
        RenameSnippet.IsEnabled = DuplicateButton.IsEnabled = current && count == 1;
        string delete = count > 1 ? string.Format(L("Manager.DeleteSelected"), count) : L("Manager.Delete");
        DeleteButton.ToolTip = count == 1 && SelectedSnippet is { } target
            ? $"{delete} · {SelectedCategory?.Name} / {SnippetLabel(target)}" : delete;
        System.Windows.Automation.AutomationProperties.SetName(DeleteButton, delete);
        SelectResults.IsEnabled = Snippets.Items.Count > 1;
        SelectLabel.Text = L(count > 1 && count == Snippets.Items.Count ? "Manager.KeepOne" : "Manager.SelectAll");
        SelectResults.ToolTip = SelectLabel.Text + "  ·  Ctrl / Shift";
        System.Windows.Automation.AutomationProperties.SetName(SelectResults, SelectLabel.Text);
        string selected = string.Format(L("Trash.Selected"), count);
        SelectionCount.Text = MoveLabel.Visibility == Visibility.Collapsed ? count.ToString() : selected;
        string name = $"{selected} · {L("Manager.MoveTo")}";
        MoveButton.ToolTip = $"{name}  ·  Ctrl / Shift";
        System.Windows.Automation.AutomationProperties.SetName(MoveButton, name);
        UpdateBatchBar(count, name, delete);
    }

    private void OnOrderCategory(object sender, RoutedEventArgs e)
    {
        if (!TryLeaveEditor() || !EnsureFreshForWrite() || SelectedCategory is not { } c) return;
        int from = _cats.IndexOf(c);
        int to = from + (sender == CategoryUp ? -1 : 1);
        if (from >= 0 && to >= 0 && to < _cats.Count) OrderCategory(c, from, to);
    }

    private void OrderCategory(Category dragged, int from, int to)
    {
        _cats.RemoveAt(from);
        _cats.Insert(to, dragged);
        try
        {
            AppState.Current.ReorderCategories(_cats.Select(x => x.Name).ToList());
            _loadedVersion = AppState.Current.DataVersion;
        }
        catch
        {
            _cats.Remove(dragged);
            _cats.Insert(from, dragged);   // reorder didn't persist — restore the shown order
            AlertSaveFailed();
        }
        Categories.Items.Refresh();
        Categories.SelectedItem = dragged;
        Categories.ScrollIntoView(dragged);
        UpdateOrganization();
    }

    private void OnOrderSnippet(object sender, RoutedEventArgs e)
    {
        if (!CanReorder || Snippets.SelectedItems.Count != 1 ||
            !EnsureFreshForWrite() || SelectedCategory is not { } c || SelectedSnippet is not { } sn) return;
        int from = c.Snippets.IndexOf(sn);
        int to = from + (sender == SnippetUp ? -1 : 1);
        if (from < 0 || to < 0 || to >= c.Snippets.Count) return;
        ReorderSelection(c, to);
    }

    private void OnClosing(object? s, System.ComponentModel.CancelEventArgs e)
    {
        // --smoke/--shots park and close windows whose fixtures deliberately dirty the editor
        // (the conflict shot types into Abbr). The unsaved-changes prompt would open a modal
        // dialog the harness waits on forever, and a close-time persist would write fixture
        // state to the real library. Discard silently.
        if (App.InSmoke) { _deleted.Clear(); return; }
        // The editor's own half-finished edit is the only thing that gets asked about. Structural
        // changes (renames, drags, deletes) are deliberate acts with a visible result and keep
        // their existing save timing — asking about them again would be noise, not safety.
        if (IsStale)
        {
            if (_dirty.Count > 0 || EditorIsDirty())
            {
                bool discard = AppDialog.Confirm(this, L("App.Name"), L("Manager.StaleNotice"),
                    L("Manager.DontSave"), L("Dialog.Cancel"));
                if (!discard) { e.Cancel = true; return; }
            }
            _dirty.Clear();
            _deleted.Clear();
            CleanupCreatedImages();
            return;   // never write or publish the stale model
        }
        if (!TryLeaveEditor()) { e.Cancel = true; return; }

        PruneBlankDrafts();   // an abandoned blank "new" shouldn't survive to the next launch
        if (!PersistDirty())
        {
            e.Cancel = true;
            AlertSaveFailed();
            return;
        }
        // Deleted snippets (and their image files) are owned by the trash now — its
        // 30-day purge is what finally deletes image files.
        _deleted.Clear();
        CleanupCreatedImages();
    }

    private void OnOpenTrash(object sender, RoutedEventArgs e)
    {
        if (!TryLeaveEditor()) return;
        if (!EnsureFreshForWrite()) return;
        if (!PersistDirty()) { AlertSaveFailed(); return; }
        var dialog = new TrashDialog { Owner = this };
        bool global = _shortcutTab == GlobalTab;
        if (sender == ReviewDeleted && _deleted.TryPeek(out var batch))
        {
            dialog.ReviewBatch(batch.DeletedAt, batch.Rows.Select(r => r.Snippet.Id));
            dialog.ShowDialog();
            if (!dialog.RestoreAttempted) return;
        }
        else dialog.ShowDialog();
        ReloadAndPublish();
        if (global) ShowLibraryTab(GlobalTab);
        if (dialog.LastRestore is { } result) RevealRestored(result.Id, result.Count);
    }
}
