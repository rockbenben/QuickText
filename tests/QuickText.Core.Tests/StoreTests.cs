using QuickText.Core.Models;
using QuickText.Core.Persistence;

namespace QuickText.Core.Tests;

public class StoreTests : IDisposable
{
    private readonly string _root =
        Path.Combine(Path.GetTempPath(), "khstore_" + Guid.NewGuid().ToString("N"));

    public StoreTests() => Directory.CreateDirectory(_root);
    public void Dispose() { try { Directory.Delete(_root, true); } catch { } }

    [Fact]
    public void Streamed_category_has_identical_utf8_bytes_and_detects_external_edits()
    {
        var store = new Store(_root);
        var category = new Category { Name = "Large", Snippets = { new() { Name = "问候", Body = new string('文', 100_000) + "😀" } } };
        string path = Path.Combine(_root, "Large.json");
        store.SaveCategory(category);
        var expected = System.Text.Json.JsonSerializer.Serialize(category.Snippets, JsonConfig.Write);
        Assert.Equal(System.Text.Encoding.UTF8.GetBytes(expected), File.ReadAllBytes(path));
        category.Snippets[0].Body = "second";
        store.SaveCategory(category);
        File.AppendAllText(path, " ");
        Assert.Throws<LibraryChangedException>(() => store.SaveCategory(category));
        Assert.EndsWith(" ", File.ReadAllText(path));
    }

    [Fact]
    public void SaveCategory_then_LoadAll_round_trips_body_verbatim()
    {
        var store = new Store(_root);
        var body = "line1\nline2\t😀 100% a|b";
        var cat = new Category { Name = "项目A" };
        cat.Snippets.Add(new Snippet { Id = "1", Name = "问候", Abbr = ",hi", Body = body });
        store.SaveCategory(cat);

        var loaded = store.LoadAll();
        var one = Assert.Single(loaded);
        Assert.Equal("项目A", one.Name);
        Assert.Equal(body, one.Snippets[0].Body);
    }

    [Fact]
    public void LoadAll_skips_corrupt_category_file()
    {
        var store = new Store(_root);
        store.SaveCategory(new Category { Name = "好的" });
        store.SaveCategory(new Category { Name = "坏的" });
        // corrupt one file on disk
        File.WriteAllText(Path.Combine(_root, Store.SanitizeFile("坏的")), "{ broken");

        var loaded = store.LoadAll();
        Assert.Contains(loaded, c => c.Name == "好的");
        // corrupt one is skipped, not thrown
        Assert.DoesNotContain(loaded, c => c.Name == "坏的");
    }

    [Fact]
    public void Trash_round_trips_and_purges_expired_entries()
    {
        var store = new Store(_root);
        var fresh = new TrashEntry { Snippet = new Snippet { Id = "keep", Name = "新" }, Category = "常用" };
        var expired = new TrashEntry
        {
            Snippet = new Snippet { Id = "gone", Name = "旧" },
            Category = "常用",
            DeletedAt = DateTimeOffset.UtcNow.AddDays(-(Store.TrashRetentionDays + 1)),
        };
        store.SaveTrash(new List<TrashEntry> { fresh, expired });

        var loaded = store.LoadTrash();   // purges the expired entry and persists the rest
        var one = Assert.Single(loaded);
        Assert.Equal("keep", one.Snippet.Id);
        Assert.Equal("常用", one.Category);
        // The purge was written back, not just filtered in memory.
        Assert.Single(store.LoadTrash());
    }

    [Fact]
    public void LoadTrash_missing_is_empty_but_corrupt_is_preserved_and_reported()
    {
        var store = new Store(_root);
        Assert.Empty(store.LoadTrash());
        File.WriteAllText(Path.Combine(_root, "trash.json"), "{ broken");
        Assert.Throws<InvalidDataException>(() => store.LoadTrash());
        Assert.Equal("{ broken", File.ReadAllText(Path.Combine(_root, "trash.json")));
    }

    [Fact]
    public void FindConflictFiles_detects_sync_conflicts()
    {
        File.WriteAllText(Path.Combine(_root, "项目A (conflict).json"), "[]");
        File.WriteAllText(Path.Combine(_root, "项目B-冲突.json"), "[]");
        var found = new Store(_root).FindConflictFiles();
        Assert.Equal(2, found.Count);
    }

    [Fact]
    public void SanitizeFile_replaces_invalid_chars()
    {
        var f = Store.SanitizeFile("a/b:c");
        Assert.DoesNotContain('/', f);
        Assert.DoesNotContain(':', f);
        Assert.EndsWith(".json", f);
    }

    [Fact]
    public void FindConflictFiles_detects_cloud_duplicate_marker()
    {
        File.WriteAllText(Path.Combine(_root, "项目C (1).json"), "[]");
        var found = new Store(_root).FindConflictFiles();
        Assert.Contains(found, f => f.Contains(" (1)"));
    }

    [Fact]
    public void FindConflictFiles_returns_empty_when_the_index_is_unreadable()
    {
        File.WriteAllText(Path.Combine(_root, "index.json"), "{ broken");
        File.WriteAllText(Path.Combine(_root, "项目A (conflict).json"), "[]");

        Assert.Empty(new Store(_root).FindConflictFiles());
    }

    [Fact]
    public void FindConflictFiles_does_not_record_a_warning_for_an_unreadable_index()
    {
        File.WriteAllText(Path.Combine(_root, "index.json"), "{ broken");
        var store = new Store(_root);

        store.FindConflictFiles();

        Assert.Empty(store.LoadWarnings);
    }

    [Fact]
    public void Categories_with_colliding_sanitized_names_do_not_lose_data()
    {
        var store = new Store(_root);
        var a = new Category { Name = "a/b" };
        a.Snippets.Add(new Snippet { Id = "a1", Name = "AA", Body = "bodyA" });
        var b = new Category { Name = "a:b" };
        b.Snippets.Add(new Snippet { Id = "b1", Name = "BB", Body = "bodyB" });
        store.SaveCategory(a);
        store.SaveCategory(b);

        var loaded = store.LoadAll();
        Assert.Equal(2, loaded.Count);
        var la = loaded.Single(c => c.Name == "a/b");
        var lb = loaded.Single(c => c.Name == "a:b");
        Assert.Equal("bodyA", la.Snippets.Single().Body);
        Assert.Equal("bodyB", lb.Snippets.Single().Body);
    }

    [Fact]
    public void RenameCategory_keeps_the_category_in_its_place()
    {
        var store = new Store(_root);
        foreach (var name in new[] { "first", "second", "third" })
            store.SaveCategory(new Category { Name = name, Snippets = { new Snippet { Id = name, Name = name, Body = name } } });
        var fileBefore = store.LoadIndex().Categories.Single(r => r.Name == "first").File;

        // Exactly what the Manager's rename does: same snippet list, a new name/color/body.
        var renamed = store.LoadAll().Single(c => c.Name == "first");
        renamed.Name = "renamed";
        renamed.Color = "#123456";
        renamed.Snippets[0].Body = "changed";
        store.RenameCategory("first", renamed);

        var index = store.LoadIndex().Categories;
        Assert.Equal(new[] { "renamed", "second", "third" }, index.Select(r => r.Name));
        Assert.False(File.Exists(Path.Combine(_root, fileBefore)));   // old file dropped, not orphaned
        Assert.True(File.Exists(Path.Combine(_root, index[0].File)));

        var loaded = new Store(_root).LoadAll();
        Assert.Equal(new[] { "renamed", "second", "third" }, loaded.Select(c => c.Name));
        Assert.Equal("changed", loaded[0].Snippets.Single().Body);
        Assert.Equal("#123456", loaded[0].Color);
        Assert.Empty(new Store(_root).LoadWarnings);
    }

    [Fact]
    public void A_deleted_category_name_can_be_created_again_in_the_same_session()
    {
        var store = new Store(_root);
        store.SaveCategory(new Category { Name = "A", Snippets = { new Snippet { Id = "old", Name = "old", Body = "1" } } });
        store.LoadAll();                 // the Manager's load records the file's hash
        store.DeleteCategory("A");

        // Delete the wrong category, then create one with that name again — the old hash for the
        // removed A.json must not read as an external change.
        store.SaveCategory(new Category { Name = "A", Snippets = { new Snippet { Id = "new", Name = "new", Body = "2" } } });

        var one = Assert.Single(store.LoadAll());
        Assert.Equal("A", one.Name);
        Assert.Equal("2", one.Snippets.Single().Body);
        Assert.Empty(new Store(_root).LoadWarnings);
    }

    [Fact]
    public void A_renamed_categorys_old_name_can_be_created_again_in_the_same_session()
    {
        var store = new Store(_root);
        store.SaveCategory(new Category { Name = "Old", Snippets = { new Snippet { Id = "s", Name = "s", Body = "1" } } });
        var moved = store.LoadAll().Single();
        moved.Name = "New";
        store.RenameCategory("Old", moved);   // drops the old category's file

        store.SaveCategory(new Category { Name = "Old", Snippets = { new Snippet { Id = "n", Name = "n", Body = "2" } } });

        var names = new Store(_root).LoadAll().Select(c => c.Name).ToList();
        Assert.Equal(new[] { "New", "Old" }, names);
    }

    // Sync-drive users (坚果云/OneDrive/NAS) get a full-library diff if every existing snippet
    // sprouts a new field. A snippet that never picked a code format must serialize byte-identical
    // to before this feature existed.
    [Fact]
    public void Snippet_without_a_code_format_writes_no_code_format_field()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(
            new[] { new Snippet { Name = "n", Body = "b" } },
            QuickText.Core.Persistence.JsonConfig.Write);
        Assert.DoesNotContain("codeformat", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Snippet_with_a_code_format_writes_and_reads_it_back()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(
            new[] { new Snippet { Name = "n", Body = "b", CodeFormat = "json" } },
            QuickText.Core.Persistence.JsonConfig.Write);
        Assert.Contains("\"CodeFormat\": \"json\"", json);

        var back = System.Text.Json.JsonSerializer.Deserialize<List<Snippet>>(
            json, QuickText.Core.Persistence.JsonConfig.Read)!;
        Assert.Equal("json", back[0].CodeFormat);
    }

    // Pre-upgrade files have no such field at all.
    [Fact]
    public void Snippet_json_without_the_field_deserializes_as_plain_text()
    {
        var back = System.Text.Json.JsonSerializer.Deserialize<List<Snippet>>(
            """[{"Name":"n","Body":"b"}]""", QuickText.Core.Persistence.JsonConfig.Read)!;
        Assert.True(string.IsNullOrEmpty(back[0].CodeFormat));
    }

    // --- persisted paths are user-editable library data: never let them escape the data folder ---

    private void WriteIndex(params (string Name, string File)[] refs)
    {
        var idx = new LibraryIndex
        {
            Categories = refs.Select(r => new CategoryRef { Name = r.Name, File = r.File }).ToList(),
        };
        File.WriteAllText(Path.Combine(_root, "index.json"),
            System.Text.Json.JsonSerializer.Serialize(idx, JsonConfig.Write));
    }

    private static string OutsidePath(string extension) =>
        Path.Combine(Path.GetTempPath(), "khoutside_" + Guid.NewGuid().ToString("N") + extension);

    [Fact]
    public void ResolveImage_accepts_only_paths_inside_the_library()
    {
        var store = new Store(_root);
        var inside = store.ResolveImage(Path.Combine("images", "a.png"));
        Assert.NotNull(inside);
        Assert.StartsWith(Path.GetFullPath(_root), Path.GetFullPath(inside));

        Assert.Null(store.ResolveImage(Path.Combine("..", "outside.png")));
        Assert.Null(store.ResolveImage(Path.Combine(Path.GetTempPath(), "outside.png")));
        Assert.Null(store.ResolveImage(""));
        // A library file is not an image; deleting the snippet must not delete index.json.
        Assert.Null(store.ResolveImage("index.json"));
        Assert.Null(store.ResolveImage(Path.Combine("images", "..", "index.json")));
    }

    [Fact]
    public void DeleteImage_never_deletes_the_library_index_or_category_files()
    {
        var index = Path.Combine(_root, "index.json");
        File.WriteAllText(index, "{}");
        new Store(_root).DeleteImage("index.json");
        Assert.True(File.Exists(index));
    }

    [Fact]
    public void DeleteImage_never_deletes_a_file_outside_the_library()
    {
        var outside = OutsidePath(".png");
        File.WriteAllText(outside, "keep me");
        try
        {
            new Store(_root).DeleteImage(Path.Combine("..", Path.GetFileName(outside)));
            Assert.True(File.Exists(outside));
        }
        finally { File.Delete(outside); }
    }

    [Fact]
    public void LoadAll_ignores_category_file_paths_outside_the_library()
    {
        var outside = OutsidePath(".json");
        File.WriteAllText(outside, """[{"Id":"x","Name":"outside","Body":"b"}]""");
        try
        {
            WriteIndex(("evil", Path.Combine("..", Path.GetFileName(outside))));
            var store = new Store(_root);
            Assert.Empty(store.LoadAll());
            Assert.NotEmpty(store.LoadWarnings);
        }
        finally { File.Delete(outside); }
    }

    [Fact]
    public void SaveCategory_repairs_an_unsafe_index_file_reference()
    {
        var outside = OutsidePath(".json");
        try
        {
            WriteIndex(("evil", Path.Combine("..", Path.GetFileName(outside))));
            var store = new Store(_root);
            var cat = new Category { Name = "evil" };
            cat.Snippets.Add(new Snippet { Id = "x", Name = "n", Body = "b" });

            store.SaveCategory(cat);

            Assert.False(File.Exists(outside));                 // no write outside the library
            var loaded = store.LoadAll().Single(c => c.Name == "evil");
            Assert.Single(loaded.Snippets);
            var refi = store.LoadIndex().Categories.Single();
            Assert.DoesNotContain("..", refi.File);
            Assert.True(File.Exists(Path.Combine(_root, refi.File)));
        }
        finally { try { File.Delete(outside); } catch { } }
    }

    [Fact]
    public void RenameCategory_never_deletes_a_file_outside_the_library()
    {
        var outside = OutsidePath(".json");
        File.WriteAllText(outside, "keep me");
        try
        {
            WriteIndex(("evil", Path.Combine("..", Path.GetFileName(outside))));
            var store = new Store(_root);
            var cat = new Category { Name = "safe", Snippets = { new Snippet { Id = "x", Name = "n", Body = "b" } } };

            store.RenameCategory("evil", cat);

            Assert.True(File.Exists(outside));
            Assert.Equal(new[] { "safe" }, store.LoadIndex().Categories.Select(r => r.Name));
        }
        finally { File.Delete(outside); }
    }

    [Fact]
    public void DeleteCategory_never_deletes_a_file_outside_the_library()
    {
        var outside = OutsidePath(".json");
        File.WriteAllText(outside, "keep me");
        try
        {
            WriteIndex(("evil", Path.Combine("..", Path.GetFileName(outside))));
            new Store(_root).DeleteCategory("evil");
            Assert.True(File.Exists(outside));
        }
        finally { File.Delete(outside); }
    }

    [Fact]
    public void LoadAll_reports_a_corrupt_index_instead_of_silently_empty()
    {
        File.WriteAllText(Path.Combine(_root, "index.json"), "{ broken");
        var store = new Store(_root);
        Assert.Empty(store.LoadAll());
        Assert.NotEmpty(store.LoadWarnings);
    }

    [Fact]
    public void LoadAll_reports_missing_and_corrupt_category_files()
    {
        var store = new Store(_root);
        store.SaveCategory(new Category { Name = "好的" });
        store.SaveCategory(new Category { Name = "坏的" });
        File.WriteAllText(Path.Combine(_root, Store.SanitizeFile("坏的")), "{ broken");
        WriteIndex(("好的", Store.SanitizeFile("好的")), ("坏的", Store.SanitizeFile("坏的")),
                   ("缺失", "missing.json"));

        var reloaded = new Store(_root);
        reloaded.LoadAll();
        Assert.Contains(reloaded.LoadWarnings, w => w.Contains("坏的"));
        Assert.Contains(reloaded.LoadWarnings, w => w.Contains("missing.json"));
    }

    [Fact]
    public void Category_names_cannot_overwrite_index_or_trash_state_files()
    {
        var store = new Store(_root);
        var index = new Category { Name = "index" };
        index.Snippets.Add(new Snippet { Id = "i", Name = "I", Body = "b" });
        var trash = new Category { Name = "trash" };
        trash.Snippets.Add(new Snippet { Id = "t", Name = "T", Body = "b" });

        store.SaveCategory(index);
        store.SaveCategory(trash);

        Assert.Equal("index_category.json", Store.SanitizeFile("index"));
        Assert.Equal(2, store.LoadAll().Count);
        Assert.Empty(store.LoadTrash());   // trash.json was not turned into a snippet array
        Assert.Empty(store.LoadWarnings);
    }

    [Fact]
    public void A_settings_category_is_allowed_when_the_library_is_not_the_machine_state_folder()
    {
        var store = new Store(_root);
        var cat = new Category { Name = "settings" };
        cat.Snippets.Add(new Snippet { Id = "s", Name = "S", Body = "b" });

        store.SaveCategory(cat);

        Assert.Equal("settings.json", Store.SanitizeFile("settings"));
        Assert.Single(store.LoadAll());
        Assert.True(File.Exists(Path.Combine(_root, "settings.json")));
    }

    [Fact]
    public void FindConflictFiles_does_not_flag_an_indexed_category_named_like_a_cloud_copy()
    {
        var store = new Store(_root);
        var cat = new Category { Name = "项目 (1)" };
        cat.Snippets.Add(new Snippet { Id = "x", Name = "n", Body = "b" });
        store.SaveCategory(cat);

        Assert.Empty(store.FindConflictFiles());   // a real category, not a sync conflict

        File.WriteAllText(Path.Combine(_root, "项目 (1) (conflict).json"), "[]");
        Assert.Contains(store.FindConflictFiles(), f => f!.Contains("conflict"));
    }
}
