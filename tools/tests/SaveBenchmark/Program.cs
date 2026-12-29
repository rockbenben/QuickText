using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using QuickText.App;
using QuickText.App.Ui;
using QuickText.Core;
using QuickText.Core.Models;
using QuickText.Core.Persistence;

// dotnet run -c Release --project tools/tests/SaveBenchmark -- 100
// A plain Application avoids normal startup, global hooks and the single-instance handoff.
internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        int rounds = args.Length == 0 ? 100 : int.Parse(args[0]);
        using var root = new TemporaryLibrary();
        AppPaths.SetExeDir(root.Path);
        File.WriteAllText(Path.Combine(root.Path, AppPaths.PortableMarkerName), "");
        AppPaths.PinPortableState();
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("/QuickText;component/Ui/Theme.xaml", UriKind.Relative)
        });
        Console.WriteLine("size,groups,round,click_us,hit_us,allocated_bytes,versions,working_set_bytes");
        foreach (var (size, groups) in new[] { (1000, 100), (10000, 100), (10001, 100), (20000, 100), (10001, 1) })
            Run(Path.Combine(root.Path, $"{size}-{groups}"), size, groups, rounds);
        app.Shutdown();
    }

    private static void Run(string folder, int size, int groups, int rounds)
    {
        Directory.CreateDirectory(folder);
        var index = new LibraryIndex();
        for (int i = 0; i < groups; i++)
        {
            var category = new CategoryRef { Name = $"组{i}", File = $"group{i}.json" };
            index.Categories.Add(category);
            var snippets = new List<Snippet>();
            for (int j = i; j < size; j += groups)
                snippets.Add(new Snippet { Id = j.ToString(), Name = $"客户回复模板{j}", Abbr = $"a{j}",
                    Body = new string('x', 256), UpdatedAt = DateTimeOffset.UnixEpoch.AddSeconds(j) });
            File.WriteAllText(Path.Combine(folder, category.File), JsonSerializer.Serialize(snippets, JsonConfig.Write));
        }
        File.WriteAllText(Path.Combine(folder, "index.json"), JsonSerializer.Serialize(index, JsonConfig.Write));
        var state = AppState.Current;
        state.Settings.DataFolder = folder;
        state.ReloadData();
        if (state.Search.Search("客户").Count != 200 || state.LoadWarnings.Count != 0) throw new InvalidDataException();
        var manager = new ManagerWindow { ShowActivated = false, ShowInTaskbar = false };
        manager.SourceInitialized += (_, _) => { manager.Left = -32000; manager.Top = -32000; };
        manager.Show();
        manager.SelectSnippet("0");
        var body = (BodyEditor)manager.FindName("Body");
        var save = (Button)manager.FindName("SaveButton");
        for (int i = -3; i < rounds; i++)
        {
            manager.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            var token = $"needle{i + 3}z";
            body.Text = token + new string('x', 256);
            int version = state.DataVersion;
            long bytes = GC.GetTotalAllocatedBytes(true);
            long start = Stopwatch.GetTimestamp();
            save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            double click = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
            // Search waits for the active build before scoring the first query.
            if (state.Search.Search(token).Single().Snippet.Id != "0") throw new InvalidDataException();
            double elapsed = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
            long allocated = GC.GetTotalAllocatedBytes(true) - bytes;
            if (version == state.DataVersion || state.Search.Search($"needle{i + 2}z").Count != 0)
                throw new InvalidDataException("Save did not replace the previous body.");
            if (i >= 0)
                Console.WriteLine(FormattableString.Invariant($"{size},{groups},{i},{click},{elapsed},{allocated},{state.DataVersion-version},{Environment.WorkingSet}"));
        }
        manager.Close();
        var saved = new Store(folder).LoadAll(strict: true);
        if (saved.Sum(c => c.Snippets.Count) != size || saved[0].Snippets[0].Body != $"needle{rounds + 2}z" + new string('x', 256))
            throw new InvalidDataException("Reopened library differs.");
    }

    private sealed class TemporaryLibrary : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory("QuickText-bench-").FullName;
        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
