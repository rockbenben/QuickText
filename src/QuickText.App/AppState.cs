using QuickText.Core.Abbr;
using QuickText.Core.Models;
using QuickText.Core.Persistence;
using QuickText.Core.Pinyin;
using QuickText.Core.Search;
using QuickText.Core.Settings;

namespace QuickText.App;

public sealed class AppState
{
    public static AppState Current { get; } = new();

    public SettingsStore SettingsStore { get; } = new(Core.Settings.SettingsStore.DefaultPath);
    public AppSettings Settings { get; set; } = new();
    public Store Store { get; private set; } = null!;
    public SearchIndex Search { get; } = new(new ToolGoodPinyinProvider());
    public AbbrMatcher Abbr { get; } = new();

    /// <summary>Increments every time the library model is replaced (disk reload or an in-memory
    /// apply). The Manager records the value it loaded; a mismatch means its whole-category save
    /// would overwrite newer data, so writes are paused until the user reloads.</summary>
    public int DataVersion { get; private set; }

    /// <summary>Warnings produced by the last disk load (corrupt index/category, unsafe paths).</summary>
    public IReadOnlyList<string> LoadWarnings { get; private set; } = Array.Empty<string>();

    /// <summary>Categories with their snippets, for browse-by-category in the search panel.</summary>
    public IReadOnlyList<Category> Categories { get; private set; } = new List<Category>();

    // Assigned by ReloadData (always called during startup); no eager bootstrap load —
    // constructing a store here would read and parse usage.stats only to be discarded.
    public UsageStore Usage { get; private set; } = null!;

    private readonly Dictionary<string, (Snippet Snippet, string Category)> _byId = new();

    /// <summary>Last rail category the user browsed, so the panel reopens where they left off (this session).</summary>
    public string LastCategory { get; set; } = "";

    // Machine-local state root: %APPDATA%\QuickText, or <exeDir>\Data in portable mode.
    private static string MachineStateDir => Core.AppPaths.MachineStateDir;

    /// <summary>Where the daily automatic zips live (Settings has an "open" button for it).</summary>
    public static string BackupDir => Core.AppPaths.BackupDir;

    /// <summary>One-time move of usage.stats out of the data folder into %APPDATA%.</summary>
    private static void MigrateUsageStats(string dataFolder)
    {
        try
        {
            var old = System.IO.Path.Combine(dataFolder, Core.AppPaths.UsageFileName);
            if (!System.IO.File.Exists(old)) return;
            System.IO.Directory.CreateDirectory(MachineStateDir);
            var dest = System.IO.Path.Combine(MachineStateDir, Core.AppPaths.UsageFileName);
            if (SameFolder(old, dest)) return;
            if (!System.IO.File.Exists(dest)) System.IO.File.Move(old, dest);
            else System.IO.File.Delete(old);
        }
        catch { }
    }

    public string ResolveDataFolder()
    {
        if (!string.IsNullOrWhiteSpace(Settings.DataFolder)) return Settings.DataFolder;
        // Documents\QuickText normally; <exeDir>\Data\library when running portable.
        var def = Core.AppPaths.DefaultDataFolder;
        // Best-effort create. If the default location is unavailable (redirected/offline
        // Documents), do NOT throw here — this runs on the startup path and from StartWatching
        // outside their guards; return the path and let the actual read/write fail where it's
        // already handled (startup falls back to InitEmpty; saves surface a "save failed" error).
        try { System.IO.Directory.CreateDirectory(def); } catch { }
        return def;
    }

    /// <summary>
    /// Fallback when the configured data folder can't be reached at startup (unplugged USB /
    /// offline share / deleted): set up empty in-memory state so the tray + hotkey still come up
    /// instead of throwing before they exist (which would leave a hidden zombie process). The
    /// Store points at the unreachable folder — saves fail gracefully with a message — and the
    /// user can re-point it in Settings or replug and relaunch.
    /// </summary>
    public void InitEmpty()
    {
        var folder = ResolveDataFolder();   // never throws (best-effort create)
        Store = new Store(folder);
        LoadWarnings = Array.Empty<string>();
        Usage?.Flush();
        try { Usage = new UsageStore(MachineStateDir); } catch { Usage = new UsageStore(System.IO.Path.GetTempPath()); }
        RebuildIndexes(new List<Category>());
    }

    /// <summary>Read the library off the UI thread, then apply it on the caller's (UI) thread.</summary>
    public async Task ReloadDataAsync(bool notify = true)
    {
        var folder = ResolveDataFolder();
        int version = DataVersion;
        var store = new Store(folder);
        var cats = await Task.Run(() => store.LoadAll(strict: true));
        TryApplyReload(folder, version, cats, store, notify);
    }

    private static bool SameFolder(string first, string second) =>
        string.Equals(System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(first)),
            System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(second)), StringComparison.OrdinalIgnoreCase);

    private bool TryApplyReload(string folder, int version, List<Category> cats, Store store, bool notify = true)
    {
        if (IsLibraryBusy || version != DataVersion || !SameFolder(folder, ResolveDataFolder())) return false;
        if (cats.Count == Categories.Count && cats.Zip(Categories).All(p =>
            p.First.Name == p.Second.Name && p.First.Color == p.Second.Color &&
            p.First.Snippets.Count == p.Second.Snippets.Count && p.First.Snippets.Zip(p.Second.Snippets).All(s =>
                s.First.Id == s.Second.Id && s.First.UpdatedAt == s.Second.UpdatedAt &&
                SnippetEdit.From(s.First) == SnippetEdit.From(s.Second))))
        {
            // Formatting-only sync changes still establish a new on-disk write baseline.
            Store = store;
            LoadWarnings = store.LoadWarnings.ToList();
            return true;
        }
        ApplyLoaded(folder, cats, store, notify);
        return true;
    }

    public bool IsLibraryBusy { get; private set; }

    public async Task ImportLibraryAsync(string source)
    {
        if (IsLibraryBusy) throw new InvalidOperationException("Library is busy.");
        IsLibraryBusy = true;
        var folder = Store.Root;
        try
        {
            var store = new Store(folder);
            var cats = await Task.Run(() => store.ImportBackup(source));
            ApplyLoaded(folder, cats, store);
        }
        finally
        {
            IsLibraryBusy = false;
            ScheduleReload();
        }
    }

    public async Task SaveSettingsAsync(AppSettings next)
    {
        if (IsLibraryBusy) throw new InvalidOperationException("Library is busy.");
        string folder = string.IsNullOrWhiteSpace(next.DataFolder) ? Core.AppPaths.DefaultDataFolder : next.DataFolder;
        Store? prepared = null;
        List<Category>? cats = null;
        int version = DataVersion;
        if (!SameFolder(folder, Store.Root))
        {
            prepared = new Store(folder);
            cats = await Task.Run(() => prepared.LoadAll(strict: true));
        }
        if (IsLibraryBusy || version != DataVersion) throw new System.IO.IOException("Library changed while saving settings. Retry.");
        SettingsStore.Save(next);
        Settings = next;
        if (prepared != null) ApplyLoaded(folder, cats!, prepared);
    }

    /// <summary>Rebuild the abbreviation trigger table from the CURRENT saved model, without a disk
    /// read or a version bump. Used when a settings-only save changes the prefix.</summary>
    public void RefreshAbbrTriggers()
    {
        Abbr.Rebuild(Categories.SelectMany(c => c.Snippets), Settings.AbbrPrefix);
    }

    /// <summary>A deep copy the Manager can mutate without touching AppState's snapshot.</summary>
    public List<Category> SnapshotCategories() => Categories.Select(CopyCategory).ToList();

    private static Category CopyCategory(Category c) => new()
    {
        Name = c.Name, Color = c.Color, Snippets = c.Snippets.ConvertAll(s => s.Copy())
    };

    internal void SaveCategory(Category draft)
    {
        MarkSelfWrite();
        Store.SaveCategory(draft);
        PublishCategory(draft);
    }

    // Only the category that reached disk may leave the editor. Other drafts can still fail.
    private void PublishCategory(Category draft)
    {
        var next = Categories.ToList();
        int at = next.FindIndex(c => c.Name == draft.Name);
        if (at < 0) next.Add(CopyCategory(draft));
        else
        {
            var old = next[at].Snippets;
            var saved = new Category { Name = draft.Name, Color = draft.Color, Snippets = new(draft.Snippets.Count) };
            bool sameKeys = old.Count == draft.Snippets.Count;
            for (int i = 0; i < draft.Snippets.Count; i++)
            {
                var row = draft.Snippets[i];
                sameKeys = sameKeys && row.Id == old[i].Id && row.Abbr == old[i].Abbr;
                saved.Snippets.Add(i < old.Count && row.SameContent(old[i]) ? old[i] : row.Copy());
            }
            next[at] = saved;
            // Moves may temporarily duplicate an id. Only replace the exact winning target.
            if (sameKeys && Abbr.Prefix == Settings.AbbrPrefix)
            {
                foreach (var (before, after) in old.Zip(saved.Snippets))
                {
                    if (before == after) continue;
                    if (_byId[before.Id].Snippet == before) _byId[before.Id] = (after, saved.Name);
                    Abbr.ReplaceTarget(before, after);
                }
                Abbr.Reset();
                Publish(next);
                return;
            }
        }
        RebuildIndexes(next);
    }

    internal void ReorderCategories(List<string> names)
    {
        MarkSelfWrite();
        Store.ReorderCategories(names);
        RebuildIndexes(Categories.OrderBy(c =>
        {
            int position = names.IndexOf(c.Name);
            return position < 0 ? int.MaxValue : position;
        }).ToList());
    }

    private readonly SemaphoreSlim _captureGate = new(1, 1);

    /// <summary>Capture from the committed snapshot. The background write excludes other app
    /// writes until publication, keeping slow-library I/O off the hook's dispatcher thread.</summary>
    public async Task<Snippet?> CaptureClipboardAsync(string name, string body, bool notify = true)
    {
        await _captureGate.WaitAsync();
        bool ownsWrite = false;
        try
        {
            var store = Store;
            if (IsLibraryBusy) return null;
            IsLibraryBusy = true;
            ownsWrite = true;
            MarkSelfWrite();
            var cat = Categories.Count > 0
                ? new Category { Name = Categories[0].Name, Color = Categories[0].Color, Snippets = [.. Categories[0].Snippets] }
                : new Category { Name = Core.Localization.LocalizationService.Instance["Manager.Categories"] };
            var sn = new Snippet { Name = name, Body = body };
            cat.Snippets.Add(sn);
            await Task.Run(() => store.SaveCategory(cat));

            PublishCategory(cat);
            if (notify)
            {
                try { DataReloaded?.Invoke(); }
                catch (Exception ex) { Core.Log.Error("DataReloaded subscriber", ex); }
            }
            MarkSelfWrite();
            return sn;
        }
        finally
        {
            if (ownsWrite) IsLibraryBusy = false;
            _captureGate.Release();
        }
    }

    /// <summary>On a fresh install (no library yet), seed a small starter set so the tool is usable immediately.</summary>
    public void SeedStarterLibraryIfEmpty()
    {
        var store = new Store(ResolveDataFolder());
        if (store.HasLibrary) return;

        // Seed in the user's UI language (SetCulture already ran at startup); non-CJK locales fall
        // back to English. The STRUCTURE — which snippets, their category, and which bodies use
        // {variables} — lives HERE, once; only the translated strings vary per language (in
        // SeedContentFor). Abbreviations are stored bare; the trigger prefix (default ";") is
        // prepended when matching and when the search panel renders the keycap, so they fire and
        // read as ";yx", ";em", … The meeting body uses a plain
        // {开始时间} variable — NOT the built-in {时间}, which would auto-fill the current clock time
        // instead of asking for the meeting's start.
        var t = SeedContentFor(SeedLang(Core.Localization.LocalizationService.Instance.Culture));

        Snippet Snip(string key, bool vars = false)
        {
            var (name, abbr, body) = t.Texts[key];
            return new Snippet { Name = name, Abbr = abbr, Body = body, UseVariables = vars };
        }
        Category Cat(string name, params Snippet[] snips)
        {
            var cat = new Category { Name = name };
            foreach (var s in snips) cat.Snippets.Add(s);
            return cat;
        }

        store.SaveCategory(Cat(t.Common,
            Snip("email"),
            Snip("greeting",  vars: true),
            Snip("signature", vars: true)));
        store.SaveCategory(Cat(t.Templates,
            Snip("meeting", vars: true),
            Snip("reply")));
    }

    /// <summary>Which of the four seeded languages fits a UI culture (non-CJK → English).</summary>
    private static string SeedLang(System.Globalization.CultureInfo c)
    {
        if (c.TwoLetterISOLanguageName == "ja") return "ja";
        if (c.TwoLetterISOLanguageName != "zh") return "en";
        // Traditional Chinese: modern zh-Hant / zh-Hant-*, region-only zh-TW/HK/MO, legacy zh-CHT;
        // every other zh culture is Simplified.
        var n = c.Name;
        bool traditional = n.Contains("Hant", StringComparison.OrdinalIgnoreCase)
            || n.Equals("zh-TW", StringComparison.OrdinalIgnoreCase)
            || n.Equals("zh-HK", StringComparison.OrdinalIgnoreCase)
            || n.Equals("zh-MO", StringComparison.OrdinalIgnoreCase)
            || n.Equals("zh-CHT", StringComparison.OrdinalIgnoreCase);
        return traditional ? "zh-Hant" : "zh-Hans";
    }

    /// <summary>Category display names + each starter snippet's (name, abbr, body), keyed by the
    /// structural keys used in <see cref="SeedStarterLibraryIfEmpty"/> (email / greeting / signature
    /// / meeting / reply). One flat table per language — add a snippet key here for every language.</summary>
    private sealed record SeedContent(
        string Common, string Templates,
        Dictionary<string, (string Name, string Abbr, string Body)> Texts);

    private static SeedContent SeedContentFor(string lang)
    {
        const string email = "your.name@example.com";
        return lang switch
        {
            "en" => new("Common", "Templates", new()
            {
                ["email"]     = ("Email",            "em",  email),
                ["greeting"]  = ("Greeting",         "hi",  "Hi {name}, "),
                ["signature"] = ("Signature",        "sig", "Best regards,\n{name}"),
                ["meeting"]   = ("Meeting reminder", "mtg", "Reminder: {meeting} starts at {start time}. Please join on time."),
                ["reply"]     = ("Reply later",      "re",  "Got it — let me take a look and get back to you shortly."),
            }),
            "ja" => new("よく使う", "テンプレート", new()
            {
                ["email"]     = ("メール",         "ml",  email),
                ["greeting"]  = ("あいさつ",       "ai",  "こんにちは、{名前}さん。"),
                ["signature"] = ("署名",           "sig", "よろしくお願いいたします。\n{名前}"),
                ["meeting"]   = ("会議リマインド", "mtg", "リマインド：{会議}は{開始時間}に始まります。時間どおりにご参加ください。"),
                ["reply"]     = ("後で返信",       "re",  "承知しました。確認して、のちほど返信します。"),
            }),
            "zh-Hant" => new("常用", "範本", new()
            {
                ["email"]     = ("郵箱",     "yx", email),
                ["greeting"]  = ("打招呼",   "nh", "你好 {暱稱}，"),
                ["signature"] = ("簽名",     "qm", "此致\n敬禮\n{姓名}"),
                ["meeting"]   = ("會議提醒", "hy", "提醒：{會議} 將於 {開始時間} 開始，請準時參加。"),
                ["reply"]     = ("稍後回覆", "sh", "收到，我看一下，稍後回覆你~"),
            }),
            _ => new("常用", "模板", new()   // zh-Hans (the app's primary language)
            {
                ["email"]     = ("邮箱",     "yx", email),
                ["greeting"]  = ("打招呼",   "nh", "你好 {昵称}，"),
                ["signature"] = ("签名",     "qm", "此致\n敬礼\n{姓名}"),
                ["meeting"]   = ("会议提醒", "hy", "提醒：{会议} 将于 {开始时间} 开始，请准时参加。"),
                ["reply"]     = ("稍后回复", "sh", "收到，我看一下，稍后回复你~"),
            }),
        };
    }

    /// <summary>
    /// One-time upgrade: placeholder processing used to be always-on; preserve that behavior
    /// for pre-existing libraries by opting in every snippet whose body contains a {…} token
    /// (exactly the bodies the legacy pipeline would have acted on). New snippets stay opt-in.
    /// </summary>
    public void MigrateVarsOptInOnce()
    {
        if (Settings.VarsOptInMigrated) return;
        try
        {
            var store = new Store(ResolveDataFolder());
            if (store.HasLibrary)
            {
                foreach (var cat in store.LoadAll(strict: true))
                {
                    bool changed = false;
                    foreach (var s in cat.Snippets)
                        if (!s.UseVariables && !s.IsImage && Core.Snippets.Placeholders.HasAnyToken(s.Body))
                        {
                            s.UseVariables = true;
                            changed = true;
                        }
                    if (changed) { MarkSelfWrite(); store.SaveCategory(cat); }
                }
            }
            Settings.VarsOptInMigrated = true;
            SettingsStore.Save(Settings);
        }
        catch { /* unreadable folder: leave the flag unset so the next launch retries */ }
    }

    /// <summary>
    /// Silent daily safety net alongside the manual export: zip the data folder into
    /// %APPDATA%\QuickText\backups, keep the newest 10. Call from a background thread.
    /// </summary>
    public void AutoBackupIfDue()
    {
        try
        {
            var dataFolder = ResolveDataFolder();
            var backupDir = BackupDir;
            // Guard against a data folder that CONTAINS the backup dir (recursive zip).
            var dataPrefix = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(dataFolder)) + System.IO.Path.DirectorySeparatorChar;
            if (SameFolder(backupDir, dataFolder) || System.IO.Path.GetFullPath(backupDir).StartsWith(dataPrefix, StringComparison.OrdinalIgnoreCase)) return;
            if (!System.IO.File.Exists(System.IO.Path.Combine(dataFolder, "index.json"))) return;

            System.IO.Directory.CreateDirectory(backupDir);
            var existing = System.IO.Directory.GetFiles(backupDir, "qt-*.zip")
                .OrderBy(f => f, StringComparer.Ordinal).ToList();   // names sort chronologically
            if (existing.Count > 0
                && DateTime.UtcNow - System.IO.File.GetLastWriteTimeUtc(existing[^1]) < TimeSpan.FromHours(20))
                return;   // already backed up today

            var name = $"qt-{DateTime.Now:yyyyMMdd-HHmmss}.zip";
            var tmp = System.IO.Path.Combine(backupDir, name + ".tmp");
            LibraryBackup.Export(dataFolder, tmp);
            System.IO.File.Move(tmp, System.IO.Path.Combine(backupDir, name));

            existing.Add(System.IO.Path.Combine(backupDir, name));
            foreach (var old in existing.SkipLast(10))
                try { System.IO.File.Delete(old); } catch { }
        }
        catch { /* a failed backup must never disturb the app */ }
    }

    /// <summary>Read and apply the library synchronously during initialization. Use
    /// <see cref="ReloadDataAsync"/> for background reads with UI-thread publication.</summary>
    public void ReloadData(bool notify = true)
    {
        var folder = ResolveDataFolder();
        var store = new Store(folder);
        var cats = store.LoadAll();   // disk read + JSON parse
        ApplyLoaded(folder, cats, store, notify);
    }

    // Swap in a library that was just read from disk: point the Store at the folder, refresh
    // the machine-local usage store, then rebuild the in-memory indexes.
    private void ApplyLoaded(string folder, List<Category> cats, Store? store = null, bool notify = true)
    {
        Store = store ?? new Store(folder);
        bool usageSaved = Usage?.Flush() ?? true;
        // Usage counts are machine-local state: keep them OUT of the (possibly synced)
        // data folder — the file changes on every send and would conflict across machines.
        MigrateUsageStats(folder);
        // A locked usage file must not discard the in-memory counts/favorites awaiting retry.
        if (usageSaved) Usage = new UsageStore(MachineStateDir);
        RebuildIndexes(cats);
        LoadWarnings = Store.LoadWarnings.ToList();
        foreach (var warning in LoadWarnings)
            Core.Log.Write("library load: " + warning);
        if (!notify) return;
        try { DataReloaded?.Invoke(); }
        catch (Exception ex) { Core.Log.Error("DataReloaded subscriber", ex); }
    }

    public void ApplyCategories(IReadOnlyList<Category> cats) => RebuildIndexes(cats.Select(CopyCategory).ToList());

    private void RebuildIndexes(IReadOnlyList<Category> cats)
    {
        _byId.Clear();
        foreach (var c in cats)
            foreach (var s in c.Snippets)
                _byId[s.Id] = (s, c.Name);
        // Rank equal-quality matches by how often the user actually sends them.
        // The lambda reads the Usage property so it always sees the current store.
        Search.UsageOf = id => Usage.CountOf(id);
        // Image snippets expand too: the hook deletes the typed abbr and pastes the image.
        Abbr.Rebuild(cats.SelectMany(c => c.Snippets), Settings.AbbrPrefix);
        // Collisions are silent last-wins in the matcher (case-insensitive; images count
        // too since they became expandable) — record them so startup can warn the user.
        AbbrConflicts = cats.SelectMany(c => c.Snippets)
            .Where(s => !string.IsNullOrEmpty(s.Abbr))
            .GroupBy(s => s.Abbr, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();
        Publish(cats);
    }

    private void Publish(IReadOnlyList<Category> cats)
    {
        Categories = cats;
        DataVersion++;
        Search.BuildCommitted(cats);
    }

    private System.IO.FileSystemWatcher? _watcher;
    private System.Windows.Threading.DispatcherTimer? _reloadDebounce;
    private int _reloadGen;    // UI-thread only: monotonic tag assigned per scheduled reload
    private int _appliedGen;   // UI-thread only: highest reload generation actually applied
    /// <summary>Raised on the UI thread after the whole library model was replaced (disk reload,
    /// import or capture). Open windows must reconcile with the new snapshot instead of saving
    /// their old model over it.</summary>
    public event Action? DataReloaded;

    private long _selfWriteUntilTicks;

    /// <summary>Suppress watcher-driven reloads for our own writes. The watcher runs on a pool
    /// thread, so use an atomic tick value rather than a plain DateTime field.</summary>
    public void MarkSelfWrite(int milliseconds = 800) =>
        Volatile.Write(ref _selfWriteUntilTicks, DateTime.UtcNow.AddMilliseconds(milliseconds).Ticks);

    private bool IsSelfWriteSuppressed =>
        DateTime.UtcNow.Ticks < Volatile.Read(ref _selfWriteUntilTicks);

    public string CategoryOf(string id) => _byId.TryGetValue(id, out var v) ? v.Category : "";

    /// <summary>
    /// {片段:名称} lookup: exact snippet name (case-insensitive); text snippets only.
    /// UseVariables travels along so an opt-out body can be inlined verbatim.
    /// </summary>
    public (string Body, bool UseVariables)? SnippetForNesting(string name)
    {
        var s = _byId.Values
            .Select(v => v.Snippet)
            .FirstOrDefault(x => !x.IsImage && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        return s == null ? null : (s.Body, s.UseVariables);
    }

    /// <summary>Abbreviations claimed by more than one snippet (the matcher keeps only one) — surfaced at startup.</summary>
    public IReadOnlyList<string> AbbrConflicts { get; private set; } = Array.Empty<string>();

    /// <summary>The absolute image path, or "" when the stored path escapes the library.</summary>
    public string ResolveImagePath(string relativePath) => Store.ResolveImage(relativePath) ?? "";

    public void RecordUse(string id) => Usage.Record(id);

    /// <summary>Most-used-then-recent snippets across all categories.</summary>
    public List<Snippet> Recents(int n) =>
        Usage.TopIds(n, _byId.ContainsKey)
            .Select(id => _byId[id].Snippet)
            .ToList();

    public bool IsFavorite(string id) => Usage.IsFavorite(id);
    public void ToggleFavorite(string id) => Usage.ToggleFavorite(id);

    public List<Snippet> Favorites() =>
        Usage.FavoriteIds
            .Where(_byId.ContainsKey)
            .Select(id => _byId[id].Snippet)
            .ToList();

    public void StartWatching()
    {
        var folder = ResolveDataFolder();
        StopWatching();
        // An unreachable/absent data folder (offline share, unplugged USB) makes the
        // FileSystemWatcher ctor throw — don't let that take down startup; live reload simply
        // stays off until the folder is present again (re-armed on the next settings apply).
        try
        {
            var w = new System.IO.FileSystemWatcher(folder, "*.json")
                { NotifyFilter = System.IO.NotifyFilters.LastWrite | System.IO.NotifyFilters.FileName, EnableRaisingEvents = true };
            System.IO.FileSystemEventHandler handler = (_, _) =>
            {
                System.Windows.Application.Current?.Dispatcher.BeginInvoke(new Action(ScheduleReload));
            };
            w.Changed += handler; w.Created += handler;
            w.Deleted += handler; w.Renamed += (_, _) => handler(this, null!);
            _watcher = w;
        }
        catch { /* folder not present: no live reload until it is */ }
    }

    public void StopWatching()
    {
        _watcher?.Dispose();
        _watcher = null;
        _reloadDebounce?.Stop();
    }

    // A sync client (OneDrive/Dropbox/…) usually drops several files in a burst; coalesce the
    // resulting watcher events into a single reload instead of doing a full rebuild per file.
    private void ScheduleReload()
    {
        if (_reloadDebounce == null)
        {
            _reloadDebounce = new System.Windows.Threading.DispatcherTimer
                { Interval = TimeSpan.FromMilliseconds(250) };
            _reloadDebounce.Tick += (_, _) =>
            {
                _reloadDebounce!.Stop();
                if (IsSelfWriteSuppressed || IsLibraryBusy) { _reloadDebounce.Start(); return; }
                // The change came from OUTSIDE (a sync client or another editor). Do the
                // blocking library read on a background thread — on a slow sync drive a
                // UI-thread read here froze the app — then apply on the UI thread.
                var folder = ResolveDataFolder();
                // Two bursts can launch two overlapping reads that finish out of order; tag each
                // with a generation and apply a read only if it's newer than the last one applied.
                // Guarding on last-APPLIED (not last-scheduled) means a newer read that FAILS its
                // disk load doesn't strand an older read that succeeded.
                int gen = ++_reloadGen;
                int version = DataVersion;
                System.Threading.Tasks.Task.Run(() =>
                {
                    var store = new Store(folder);
                    List<Category> cats;
                    try { cats = store.LoadAll(strict: true); }
                    catch { return; }   // mid-write by the sync client: let the next event retry
                    System.Windows.Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (gen <= _appliedGen) return;   // an equal-or-newer reload already applied
                        _appliedGen = gen;
                        TryApplyReload(folder, version, cats, store);
                    }));
                });
            };
        }
        _reloadDebounce.Stop();
        _reloadDebounce.Start();   // restart on each event → fires once, 250ms after the last
    }
}
