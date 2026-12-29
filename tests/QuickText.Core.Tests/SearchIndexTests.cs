using QuickText.Core.Models;
using QuickText.Core.Pinyin;
using QuickText.Core.Search;

namespace QuickText.Core.Tests;

public class SearchIndexTests
{
    private static SearchIndex Build(params Snippet[] s)
    {
        var idx = new SearchIndex(new ToolGoodPinyinProvider());
        idx.Build(new[] { new Category { Name = "默认", Snippets = s.ToList() } });
        return idx;
    }

    [Theory]
    [InlineData(601)]
    [InlineData(5001)]
    public void Limited_results_preserve_usage_recency_and_stable_ties_across_categories(int count)
    {
        var index = new SearchIndex(new ToolGoodPinyinProvider());
        var categories = Enumerable.Range(0, 6).Select(i => new Category { Name = $"Group{i}" }).ToArray();
        for (int i = 0; i < count; i++)
            categories[i % categories.Length].Snippets.Add(new Snippet
            {
                Id = i.ToString(), Name = i % 7 == 0 ? "word" : "word-more",
                UpdatedAt = DateTimeOffset.UnixEpoch.AddMinutes(i % 4).ToOffset(TimeSpan.FromHours(i % 3))
            });
        index.BuildCommitted(categories);
        foreach (int offset in new[] { 0, 1, 2 })
        {
            int caller = Environment.CurrentManagedThreadId;
            index.UsageOf = id =>
            {
                Assert.Equal(caller, Environment.CurrentManagedThreadId);
                return (int.Parse(id) + offset) % 3;
            };
            var expected = categories.SelectMany(c => c.Snippets)
                .OrderByDescending(s => s.Name == "word")
                .ThenByDescending(s => index.UsageOf(s.Id))
                .ThenByDescending(s => s.UpdatedAt)
                .Select(s => s.Id).ToArray();
            foreach (int limit in new[] { -1, 0, 1, 63, 200, 601, int.MaxValue })
                Assert.Equal(expected.Take(limit), index.Search("word", limit).Select(h => h.Snippet.Id));
        }
    }

    [Fact]
    public void Large_scoped_queries_preserve_cultural_prefix_matching_and_duplicate_category_order()
    {
        var previous = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new("fr-FR");
            var index = new SearchIndex(new TestPinyin(_ => PinyinMap.Empty));
            var groups = new[] { "A", "Other A", "A" }.Select(name => new Category { Name = name }).ToArray();
            foreach (var group in groups)
                for (int i = 0; i < 2100; i++)
                    group.Snippets.Add(new Snippet { Name = i == 0 ? "école" : "other", UpdatedAt = DateTimeOffset.UnixEpoch });
            index.BuildCommitted(groups);

            // A decomposed accent is a linguistic prefix of the composed name.
            var hits = index.Search("e\u0301", category: "a");
            Assert.Equal([groups[0].Snippets[0], groups[2].Snippets[0]], hits.Select(hit => hit.Snippet));
            Assert.All(hits, hit => Assert.Equal(MatchKind.Name, hit.Kind));
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = previous; }
    }

    [Fact]
    public void Initials_match_finds_snippet()
    {
        var idx = Build(new Snippet { Id = "1", Name = "你好世界", Body = "..." });
        var hits = idx.Search("nhsj");
        Assert.Contains(hits, h => h.Snippet.Id == "1");
    }

    [Fact]
    public void Abbr_match_finds_snippet()
    {
        var idx = Build(new Snippet { Id = "1", Name = "问候", Abbr = ",hi", Body = "x" });
        Assert.Contains(idx.Search(",hi"), h => h.Snippet.Id == "1");
    }

    [Fact]
    public void Category_filter_narrows_the_scan()
    {
        var idx = new SearchIndex(new ToolGoodPinyinProvider());
        idx.Build(new[]
        {
            new Category { Name = "模板", Snippets = { new Snippet { Id = "t", Name = "会议提醒", Body = "x" } } },
            new Category { Name = "常用", Snippets = { new Snippet { Id = "c", Name = "会议纪要", Body = "x" } } },
        });
        // Prefix match on the category name, case-insensitive; keyword searched within it.
        var hits = idx.Search("会议", category: "模");
        Assert.Single(hits);
        Assert.Equal("t", hits[0].Snippet.Id);
        // Empty keywords + category → browse that category (newest first).
        Assert.Single(idx.Search("", category: "常用"));
        // Unknown category → no hits rather than a silent full-library search.
        Assert.Empty(idx.Search("会议", category: "不存在"));
        // HasCategory lets callers detect that and fall back to a literal '@…' search.
        Assert.True(idx.HasCategory("模"));
        Assert.False(idx.HasCategory("example.com"));
    }

    [Fact]
    public void Picked_category_does_not_match_siblings_or_fall_back_to_contains()
    {
        var index = new SearchIndex(new ToolGoodPinyinProvider());
        index.Build([
            new Category { Name = "Client notes" },
            new Category { Name = "Client notes archive", Snippets = { new Snippet { Name = "Quote" } } },
        ]);
        Assert.Single(index.Search("Quote", category: "Client notes"));
        Assert.Empty(index.Search("Quote", category: "Client notes", exactCategory: true));
        Assert.Empty(index.Search("Quote", category: "archive", exactCategory: true));
        Assert.Single(index.Search("", category: "Client notes archive", exactCategory: true));
    }

    [Fact]
    public void Empty_category_prefix_takes_precedence_over_substring_matches()
    {
        var idx = new SearchIndex(new ToolGoodPinyinProvider());
        idx.Build([
            new Category { Name = "Work" },
            new Category { Name = "Homework", Snippets = { new Snippet { Name = "Notes" } } },
        ]);

        Assert.True(idx.HasCategory("wor"));
        Assert.Empty(idx.Search("", category: "wor"));
        Assert.Single(idx.Search("", category: "mew"));
        Assert.False(idx.HasCategory(""));
    }

    [Fact]
    public async Task Category_lookup_is_available_while_pinyin_is_still_building()
    {
        using var release = new ManualResetEventSlim();
        var idx = new SearchIndex(new TestPinyin(_ => { release.Wait(); return PinyinMap.Empty; }));
        idx.Build([
            new Category { Name = "Inbox" },
            new Category { Name = "Work", Snippets = { new Snippet { Name = "Notes" } } },
        ]);

        try
        {
            Assert.False(idx.IsBuilt);
            var cancellation = TestContext.Current.CancellationToken;
            var lookup = Task.Run(() => idx.HasCategory("inbox"), cancellation);
            Assert.True(await lookup.WaitAsync(TimeSpan.FromSeconds(3), cancellation));
        }
        finally
        {
            release.Set();
            idx.Search("");
        }
    }

    private sealed class TestPinyin(Func<string, PinyinMap> map) : IPinyinProvider
    {
        public PinyinMap GetMap(string text) => map(text);
        public string GetFullPinyin(string text) => text;
        public string GetInitials(string text) => "";
    }

    [Fact]
    public void Body_only_change_reuses_romanization_beyond_the_old_cache_boundary()
    {
        int maps = 0;
        var idx = new SearchIndex(new TestPinyin(_ => { maps++; return PinyinMap.Empty; }));
        var original = new Category { Name = "Work" };
        for (int i = 0; i < 10_001; i++)
            original.Snippets.Add(new Snippet { Name = $"Name{i}" });
        idx.BuildCommitted([original]);
        Assert.Single(idx.Search("name9999"));
        Assert.Equal(original.Snippets.Count, maps);

        var edited = new Category { Name = original.Name, Snippets = [.. original.Snippets] };
        var changed = edited.Snippets[0] = original.Snippets[0].Copy();
        changed.Body = "Unique token";
        idx.BuildCommitted([edited]);
        Assert.Same(changed, Assert.Single(idx.Search("unique token")).Snippet);
        Assert.Equal(original.Snippets.Count, maps);
    }

    [Fact]
    public void Incremental_results_match_fresh_builds_including_order_scores_and_highlights()
    {
        var index = new SearchIndex(new ToolGoodPinyinProvider());
        var categories = new List<Category>
        {
            new() { Name = "Work", Snippets = {
                new() { Id = "1", Name = "会议纪要", Abbr = "mt", Body = "Notes" },
                new() { Id = "2", Name = "会议纪要", Abbr = "mt", Body = "Other" } } },
            new() { Name = "HomeWork", Snippets = { new() { Id = "1", Name = "请假条", Body = "Notes" } } },
            new() { Name = "Home" }
        };
        var random = new Random(42);
        for (int step = 0; step < 40; step++)
        {
            var updated = categories.ToList();
            int at = random.Next(updated.Count);
            var category = updated[at] = new Category { Name = categories[at].Name, Snippets = [.. categories[at].Snippets] };
            if (step % 5 == 0) updated.Reverse();
            else if (step % 5 == 1) category.Snippets.Reverse();
            else if (category.Snippets.Count > 0)
            {
                var row = category.Snippets[0] = category.Snippets[0].Copy();
                if (step % 5 == 2) row.Name = step % 2 == 0 ? "重庆" : "会议纪要";
                if (step % 5 == 3) row.Body = "Updated";
                if (step % 5 == 4) row.Abbr = "meet";
            }
            categories = updated;
            var fresh = new SearchIndex(new ToolGoodPinyinProvider());
            fresh.UsageOf = index.UsageOf = id => id == "1" ? step % 2 : 0;
            fresh.Build(categories);
            index.BuildCommitted(categories);
            foreach (var scope in new[] { null, "work", "home", "ork" })
            foreach (var query in new[] { "", "会议", "hy", "huiyi", "cq", "mt", "meet", "notes", "updated", "absent" })
                Assert.Equal(fresh.Search(query, category: scope).ToArray(), index.Search(query, category: scope).ToArray());
        }
    }

    [Fact]
    public async Task Superseded_builds_do_not_publish_stale_errors_or_recompute_queued_names()
    {
        using var started = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var names = new List<string>();
        var idx = new SearchIndex(new TestPinyin(name =>
        {
            names.Add(name);
            if (name != "first") return PinyinMap.Empty;
            started.Set();
            release.Wait(TimeSpan.FromSeconds(5));
            throw new InvalidOperationException("obsolete build");
        }));
        var observed = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        idx.BuildCompleted += error => observed.TrySetResult(error);
        void Queue(string name) => idx.BuildCommitted([new Category { Name = name, Snippets = { new() { Name = name } } }]);
        Queue("first");
        try
        {
            Assert.True(started.Wait(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken));
            Queue("middle");
            Queue("last");
            Assert.True(idx.HasCategory("last"));
            Assert.False(idx.IsBuilt);
        }
        finally { release.Set(); }
        Assert.Null(await observed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));
        Assert.Equal("last", Assert.Single(idx.Search("")).Snippet.Name);
        Assert.Equal(["first", "last"], names);
    }

    [Fact]
    public async Task Build_completion_handler_can_read_the_finished_index()
    {
        var idx = new SearchIndex(new ToolGoodPinyinProvider());
        var observed = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        idx.BuildCompleted += error =>
        {
            if (error != null) observed.SetException(error);
            else observed.SetResult(idx.IsBuilt ? idx.Search("Notes").SingleOrDefault()?.Snippet.Name : null);
        };
        idx.Build([new Category { Name = "Work", Snippets = { new Snippet { Name = "Notes" } } }]);

        Assert.Equal("Notes", await observed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Failed_build_hides_partial_results_and_a_later_build_recovers()
    {
        var failure = new InvalidOperationException("Pinyin unavailable");
        var idx = new SearchIndex(new TestPinyin(name => name == "Fails" ? throw failure : PinyinMap.Empty));
        var observed = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        idx.BuildCompleted += Report;
        void Report(Exception? error) => observed.TrySetResult(error);

        idx.Build([new Category { Name = "Work", Snippets = { new() { Name = "First" }, new() { Name = "Fails" } } }]);
        Assert.Same(failure, await observed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));
        Assert.Empty(idx.Search(""));
        idx.BuildCompleted -= Report;
        idx.Build([new Category { Name = "New", Snippets = { new() { Name = "Recovered" } } }]);
        Assert.False(idx.HasCategory("Work"));
        Assert.Equal("Recovered", Assert.Single(idx.Search("recovered")).Snippet.Name);
    }

    [Fact]
    public void Name_match_outranks_body_only_match()
    {
        var idx = Build(
            new Snippet { Id = "name", Name = "退款政策", Body = "无关" },
            new Snippet { Id = "body", Name = "其它", Body = "关于退款政策的说明" });
        var hits = idx.Search("退款政策");
        Assert.Equal("name", hits[0].Snippet.Id);
    }

    [Fact]
    public void Body_full_text_is_searched()
    {
        var idx = Build(new Snippet { Id = "1", Name = "标题", Body = "这里包含唯一词汇 XYZZY" });
        Assert.Contains(idx.Search("xyzzy"), h => h.Snippet.Id == "1");
    }

    [Fact]
    public void Usage_reorders_equal_score_hits_but_not_better_matches()
    {
        var old = DateTimeOffset.UtcNow.AddDays(-1);
        var idx = Build(
            new Snippet { Id = "rare", Name = "回复模板甲", Body = "x", UpdatedAt = DateTimeOffset.UtcNow },
            new Snippet { Id = "often", Name = "回复模板乙", Body = "x", UpdatedAt = old },
            new Snippet { Id = "exact", Name = "回复", Body = "x", UpdatedAt = old });
        idx.UsageOf = id => id == "often" ? 50 : 0;

        var hits = idx.Search("回复");
        // exact name match (score 1000) still beats the heavily-used prefix match (600)…
        Assert.Equal("exact", hits[0].Snippet.Id);
        // …but within the equal-score tier, usage outranks the newer UpdatedAt.
        Assert.Equal("often", hits[1].Snippet.Id);
        Assert.Equal("rare", hits[2].Snippet.Id);
    }

    [Fact]
    public void Empty_query_returns_all()
    {
        var idx = Build(
            new Snippet { Id = "1", Name = "a" },
            new Snippet { Id = "2", Name = "b" });
        Assert.Equal(2, idx.Search("").Count);
    }

    // --- match reporting: the panel highlights from these, so a wrong span is a visible bug ---

    [Fact]
    public void Initials_match_reports_the_matched_name_characters()
    {
        var idx = Build(new Snippet { Id = "1", Name = "请假条", Body = "x" });
        var hit = Assert.Single(idx.Search("qj"));
        Assert.Equal(MatchKind.Initials, hit.Kind);
        // "qj" are the initials of 请 and 假 — characters 0..1.
        Assert.Equal(0, hit.NameStart);
        Assert.Equal(2, hit.NameLength);
        Assert.Equal("请假", hit.Snippet.Name.Substring(hit.NameStart, hit.NameLength));
    }

    [Fact]
    public void Initials_match_in_the_middle_of_a_name_reports_the_right_offset()
    {
        var idx = Build(new Snippet { Id = "1", Name = "本月会议纪要", Body = "x" });
        var hit = Assert.Single(idx.Search("hy"));
        Assert.Equal(MatchKind.Initials, hit.Kind);
        Assert.Equal("会议", hit.Snippet.Name.Substring(hit.NameStart, hit.NameLength));
    }

    [Fact]
    public void Literal_name_match_reports_its_own_range()
    {
        var idx = Build(new Snippet { Id = "1", Name = "会议纪要模板", Body = "x" });
        var hit = Assert.Single(idx.Search("纪要"));
        Assert.Equal(MatchKind.Name, hit.Kind);
        Assert.Equal("纪要", hit.Snippet.Name.Substring(hit.NameStart, hit.NameLength));
    }

    [Fact]
    public void Abbr_match_reports_no_name_span()
    {
        // The query appears nowhere in "签名" — highlighting any part of the name would be a lie.
        var idx = Build(new Snippet { Id = "1", Name = "签名", Abbr = "qm", Body = "x" });
        var hit = Assert.Single(idx.Search("qm"));
        Assert.Equal(MatchKind.Abbr, hit.Kind);
        Assert.Equal(-1, hit.NameStart);
    }

    [Fact]
    public void Body_only_match_reports_no_name_span()
    {
        var idx = Build(new Snippet { Id = "1", Name = "签名", Body = "zhangsan@example.com" });
        var hit = Assert.Single(idx.Search("example"));
        Assert.Equal(MatchKind.Body, hit.Kind);
        Assert.Equal(-1, hit.NameStart);
    }

    [Fact]
    public void Reported_name_span_always_lies_inside_the_name()
    {
        // Mixed CJK/ASCII, where the romanization map collapses the ASCII run to one entry.
        foreach (var name in new[] { "会议AB纪要", "AB会议", "会议AB", "Hi你好", "你好world" })
        foreach (var q in new[] { "h", "hy", "a", "ab", "n", "hui", "yi" })
        {
            var hits = Build(new Snippet { Id = "1", Name = name, Body = "x" }).Search(q);
            foreach (var h in hits.Where(h => h.NameStart >= 0))
            {
                Assert.InRange(h.NameStart, 0, name.Length - 1);
                Assert.InRange(h.NameStart + h.NameLength, 0, name.Length);
            }
        }
    }
}
