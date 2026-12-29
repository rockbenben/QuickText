using QuickText.Core.Models;
using QuickText.Core.Pinyin;

namespace QuickText.Core.Search;

/// <summary>Which field earned a hit its score. The panel shows the reason — a result that came
/// back for a query appearing nowhere in its visible text is otherwise unexplained.</summary>
public enum MatchKind
{
    None = 0,
    /// <summary>Query appears literally in the name.</summary>
    Name,
    /// <summary>Query appears in the abbreviation.</summary>
    Abbr,
    /// <summary>Query matched the name's pinyin initials.</summary>
    Initials,
    /// <summary>Query matched the name's full pinyin.</summary>
    Pinyin,
    /// <summary>Query appears in the body only.</summary>
    Body,
}

/// <param name="NameStart">Start of the matched run within <c>Snippet.Name</c>, or -1 when the
/// match cannot be pinned to specific name characters (an abbr- or body-only hit, or a full-pinyin
/// hit the romanization map could not locate). Never guess a span: highlighting the wrong
/// characters is worse than highlighting none.</param>
public sealed record SearchHit(
    Snippet Snippet, string Category, int Score,
    MatchKind Kind = MatchKind.None, int NameStart = -1, int NameLength = 0);

public sealed class SearchIndex
{
    private readonly IPinyinProvider _pinyin;
    private volatile IndexBuild _current = new([], Task.FromResult<Partition[]>([]));
    private readonly object _buildLock = new();

    /// <summary>The UI thread dispatches the keyboard hooks. While a text search would block,
    /// defer it until <see cref="BuildCompleted"/>.</summary>
    public bool IsBuilt => _current.Entries.IsCompleted;

    /// <summary>Raised on a background thread after the results are readable. A failed build
    /// publishes an empty result and passes the error to the subscriber.</summary>
    public event Action<Exception?>? BuildCompleted;

    public SearchIndex(IPinyinProvider pinyin) => _pinyin = pinyin;

    /// <summary>
    /// Optional usage-count source. Match quality still dominates ranking; this only
    /// orders hits WITHIN the same score tier, so the snippets the user actually
    /// sends float to the top of equally-good matches (frequency learning).
    /// </summary>
    public Func<string, int>? UsageOf { get; set; }

    private sealed record IndexBuild(string[] CategoryNames, Task<Partition[]> Entries);
    private sealed record Partition(string Name, Category? Source, Entry[] Rows);

    private sealed record Entry(
        Snippet Snippet, string Category,
        string NameLower, string PinyinFull, string Initials, string AbbrLower, string BodyLower,
        PinyinMap Map);

    /// <summary>
    /// Category names are available immediately for panel commands. Build the text index in
    /// the background so loading the pinyin dictionary cannot stall startup or keyboard input.
    /// </summary>
    public void Build(IEnumerable<Category> categories) =>
        QueueBuild(categories.Select(c => new Category { Name = c.Name, Snippets = [.. c.Snippets] }).ToArray(), false);

    /// <summary>Published categories and their snippets are never edited in place.
    /// Unchanged categories can therefore share their entire search partition.</summary>
    public void BuildCommitted(IReadOnlyList<Category> categories) => QueueBuild(categories, true);

    private void QueueBuild(IReadOnlyList<Category> categories, bool committed)
    {
        var ready = new TaskCompletionSource<Partition[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        var build = new IndexBuild(categories.Select(c => c.Name).ToArray(), ready.Task);
        lock (_buildLock)
        {
            var previous = _current.Entries;
            _current = build;
            _ = previous.ContinueWith(t =>
            {
                // Skip superseded queued work, passing the last completed partitions forward.
                if (_current != build) { ready.SetResult(t.Result); return; }
                Exception? error = null;
                try
                {
                    ready.SetResult(BuildEntries(categories, t.Result, committed));
                }
                catch (Exception ex)
                {
                    error = ex;
                    ready.SetResult([]);
                }
                if (_current == build) BuildCompleted?.Invoke(error);
            }, TaskScheduler.Default);
        }
    }

    private Partition[] BuildEntries(IReadOnlyList<Category> categories, Partition[] previous, bool committed)
    {
        var result = new Partition[categories.Count];
        // Only keep shared romanizations for the duration of a build. A large library
        // must not evict all the names the next save is about to use.
        var names = new Dictionary<string, Entry>();
        for (int i = 0; i < result.Length; i++)
        {
            var old = committed && i < previous.Length && previous[i].Source != null ? previous[i] : null;
            var category = categories[i];
            result[i] = old?.Source == category ? old :
                new Partition(category.Name, committed ? category : null, BuildRows(category, old?.Rows, names));
        }
        return result;
    }

    private Entry[] BuildRows(Category category, Entry[]? previous, Dictionary<string, Entry> names)
    {
        var rows = new Entry[category.Snippets.Count];
        for (int i = 0; i < rows.Length; i++)
        {
            var s = category.Snippets[i];
            var old = previous != null && i < previous.Length ? previous[i] : null;
            if (old != null && old.Snippet == s && old.Category == category.Name)
            {
                rows[i] = old;
                continue;
            }
            if (old?.Snippet.Name != s.Name) old = names.GetValueOrDefault(s.Name);
            if (old != null)
            {
                rows[i] = old with
                {
                    Snippet = s, Category = category.Name,
                    AbbrLower = old.Snippet.Abbr == s.Abbr ? old.AbbrLower : s.Abbr.ToLowerInvariant(),
                    BodyLower = old.Snippet.Body == s.Body ? old.BodyLower : s.Body.ToLowerInvariant()
                };
                continue;
            }
            var map = _pinyin.GetMap(s.Name);
            rows[i] = names[s.Name] = new Entry(s, category.Name, s.Name.ToLowerInvariant(), _pinyin.GetFullPinyin(s.Name),
                map.Initials, s.Abbr.ToLowerInvariant(), s.Body.ToLowerInvariant(), map);
        }
        return rows;
    }

    /// <summary>
    /// Search; <paramref name="category"/> (from an <c>@分类</c> query prefix) narrows the scan
    /// to categories whose name starts with it (falls back to contains), case-insensitive.
    /// </summary>
    public IReadOnlyList<SearchHit> Search(string query, int limit = 200, string? category = null, bool exactCategory = false)
    {
        var partitions = FilterByCategory(category, exactCategory);
        var entries = partitions.SelectMany(p => p.Rows);
        if (limit <= 0) return [];

        if (string.IsNullOrWhiteSpace(query))
            return entries
                .OrderByDescending(e => e.Snippet.UpdatedAt)
                .Take(limit)
                .Select(e => new SearchHit(e.Snippet, e.Category, 0))
                .ToList();

        var q = query.Trim().ToLowerInvariant();
        var usage = UsageOf;
        // Keep only visible hits. Earlier entries win complete ties, as in the stable sort.
        var best = new PriorityQueue<(Entry Row, MatchKind Kind, int Start, int Length),
            (int Score, int Uses, long Updated, int Order)>();
        int order = 0;
        // Only score in parallel. Ordered results keep ties stable and usage reads on the caller.
        var matches = Environment.ProcessorCount > 1 && partitions.Sum(p => p.Rows.Length) >= 4096
            ? entries.AsParallel().AsOrdered().WithDegreeOfParallelism(Math.Min(4, Environment.ProcessorCount))
                .Select(e => (e, Rank: Match(e, q))).Where(hit => hit.Rank.Score > 0).AsSequential()
            : entries.Select(e => (e, Rank: Match(e, q))).Where(hit => hit.Rank.Score > 0);
        foreach (var (e, m) in matches)
        {
            var priority = (m.Score, usage?.Invoke(e.Snippet.Id) ?? 0, e.Snippet.UpdatedAt.UtcTicks, order--);
            var item = (e, m.Kind, m.Start, m.Length);
            if (best.Count < limit) best.Enqueue(item, priority);
            else best.EnqueueDequeue(item, priority);
        }
        var hits = new SearchHit[best.Count];
        while (best.TryDequeue(out var hit, out var rank))
            hits[best.Count] = new SearchHit(hit.Row.Snippet, hit.Row.Category, rank.Score, hit.Kind, hit.Start, hit.Length);
        return hits;
    }

    /// <summary>Would an "@category" filter match anything? Callers fall back to a literal search when not.</summary>
    public bool HasCategory(string category) =>
        !string.IsNullOrWhiteSpace(category) &&
        _current.CategoryNames.Any(name => name.Contains(category, StringComparison.OrdinalIgnoreCase));

    private Partition[] FilterByCategory(string? category, bool exactCategory)
    {
        IndexBuild index;
        Partition[] partitions;
        do
        {
            index = _current;
            partitions = index.Entries.GetAwaiter().GetResult();
        } while (index != _current);
        if (string.IsNullOrWhiteSpace(category)) return partitions;

        // A picker selection targets one whole category, even when other names share its prefix.
        if (exactCategory) return Array.FindAll(partitions, p => p.Name == category);

        // Empty categories still win prefix matches. Preserve library order for tied hits.
        var prefix = Array.FindAll(partitions, p => p.Name.StartsWith(category, StringComparison.OrdinalIgnoreCase));
        return prefix.Length > 0 ? prefix
            : Array.FindAll(partitions, p => p.Name.Contains(category, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Score a query against one entry AND report why it matched. The tier order is
    /// unchanged from when this only returned a score; each tier now also names the field and,
    /// where the matched characters are exactly derivable, their range within the name.</summary>
    private static (int Score, MatchKind Kind, int Start, int Length) Match(Entry e, string q)
    {
        if (e.NameLower == q) return (1000, MatchKind.Name, 0, e.Snippet.Name.Length);
        if (!string.IsNullOrEmpty(e.AbbrLower) && e.AbbrLower.Contains(q))
            return (700, MatchKind.Abbr, -1, 0);
        if (e.NameLower.StartsWith(q)) return (600, MatchKind.Name, 0, q.Length);

        int initialsAt = e.Initials.IndexOf(q, StringComparison.Ordinal);
        if (initialsAt >= 0)
        {
            // Initials are one character per map entry, so the query's first and last initials
            // index directly into the map — no scanning, no ambiguity.
            var (start, length) = e.Map.SourceSpan(initialsAt, initialsAt + q.Length - 1);
            return (500, MatchKind.Initials, start, Clamp(e.Snippet.Name, start, length));
        }

        int nameAt = e.NameLower.IndexOf(q, StringComparison.Ordinal);
        if (nameAt >= 0) return (450, MatchKind.Name, nameAt, q.Length);

        if (e.PinyinFull.Contains(q))
        {
            // The scorer matches against GetFullPinyin, but the character map is built from a
            // different romanization path, so the query may not appear in the map's own
            // concatenation. Locate it there when possible; otherwise report the kind with no
            // span rather than a fabricated one.
            int joinedAt = e.Map.Joined.IndexOf(q, StringComparison.Ordinal);
            int from = e.Map.SyllableAt(joinedAt);
            int to = e.Map.SyllableAt(joinedAt + q.Length - 1);
            if (from >= 0 && to >= from)
            {
                var (start, length) = e.Map.SourceSpan(from, to);
                return (400, MatchKind.Pinyin, start, Clamp(e.Snippet.Name, start, length));
            }
            return (400, MatchKind.Pinyin, -1, 0);
        }

        if (e.BodyLower.Contains(q)) return (100, MatchKind.Body, -1, 0);
        return (0, MatchKind.None, -1, 0);
    }

    /// <summary>Keep a span inside the name. The map is built from the name, so this should always
    /// be a no-op; it exists so a romanization change can never hand the UI an out-of-range span.</summary>
    private static int Clamp(string name, int start, int length) =>
        start < 0 || start >= name.Length ? 0 : Math.Min(length, name.Length - start);
}
