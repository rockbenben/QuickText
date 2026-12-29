using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using QuickText.App;
using QuickText.App.Ui;
using QuickText.Core;
using QuickText.Core.Models;
using QuickText.Core.Search;

// Run from an interactive Windows session. No tray startup, hooks, clipboard or real library.
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        int rounds = args.Length == 0 ? 100 : int.Parse(args[0]);
        var dir = Directory.CreateTempSubdirectory("QuickText-panel-");
        try
        {
            AppPaths.SetExeDir(dir.FullName);
            File.WriteAllText(Path.Combine(dir.FullName, AppPaths.PortableMarkerName), "");
            AppPaths.PinPortableState();
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            typeof(App).GetProperty("InSmoke", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, true);
            app.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/QuickText;component/Ui/Theme.xaml", UriKind.Relative)
            });
            var data = Enumerable.Range(0, 100).Select(i => new Category { Name = "组" + i }).ToArray();
            for (int i = 0; i < 20000; i++)
                data[i % 100].Snippets.Add(new Snippet
                {
                    Id = i.ToString(), Name = "客户回复模板" + i, Abbr = "a" + i,
                    Body = $"needle{i}z" + new string('x', 256), UpdatedAt = DateTimeOffset.UnixEpoch.AddSeconds(i)
                });
            var state = AppState.Current;
            state.Settings.DataFolder = dir.FullName;
            state.InitEmpty();
            state.ApplyCategories(data);
            if (state.Search.Search("needle99z").Single().Snippet.Id != "99") throw new InvalidDataException();
            var panel = new SearchPanel { ShowActivated = false, ShowInTaskbar = false, Left = -32000, Top = -32000 };
            typeof(SearchPanel).GetMethod("ShotsPin", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(panel, null);
            panel.Show();
            Measure(panel, rounds);
            panel.Close();
            app.Shutdown();
        }
        finally { dir.Delete(true); }
    }

    private static void Measure(SearchPanel panel, int rounds)
    {
        var box = (TextBox)panel.FindName("Query");
        var list = (ListBox)panel.FindName("Results");
        var timer = new Stopwatch();
        int refreshes = 0;
        double highlight = 0, bound = 0;
        DependencyPropertyDescriptor.FromProperty(SearchPanel.HighlightQueryProperty, typeof(SearchPanel))
            .AddValueChanged(panel, (_, _) => highlight = timer.Elapsed.TotalMicroseconds);
        DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty, typeof(ListBox))
            .AddValueChanged(list, (_, _) => { bound = timer.Elapsed.TotalMicroseconds; refreshes++; });

        Console.WriteLine("scenario,round,us,highlight_us,bound_us,refreshes,allocated_bytes");
        for (int i = -5; i < rounds; i++)
        {
            var item = ((i + 5) % 5) switch
            {
                0 => ("scope", "@组99 needle99z", 1, "99"),
                1 => ("unique", "needle98z", 1, "98"),
                2 => ("initials", "kh", 200, "19999"),
                3 => ("wide", "客", 200, "19999"),
                _ => ("absent", "missing-key", 0, "")
            };
            Run(item.Item1, i, item.Item2, item.Item3, item.Item4);
        }
        foreach (string scenario in new[] { "queued", "rapid" })
            for (int i = -2; i < rounds / 2; i++)
                Run(scenario, i, $"needle{i + 10}z", 1, (i + 10).ToString());

        void Run(string scenario, int i, string text, int count, string first)
        {
            string keyword = text.Split(' ')[^1];
            var frame = new DispatcherFrame();
            var timeout = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            timeout.Tick += (_, _) => frame.Continue = false;
            var burst = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(15) };
            string[] edits = ["n", "nee", "needle", text];
            int pos = 0;
            burst.Tick += (_, _) =>
            {
                if (++pos == edits.Length - 1) { burst.Stop(); timer.Restart(); }
                box.Text = edits[pos];
            };
            double elapsed = 0;
            void Render(object? sender, EventArgs e)
            {
                if (panel.HighlightQuery != keyword || list.Items.Count != count) return;
                if (count > 0 && (list.SelectedItem is not SearchHit hit || hit.Snippet.Id != first ||
                    list.ItemContainerGenerator.ContainerFromIndex(0) is not ListBoxItem { ActualHeight: > 0 })) return;
                elapsed = timer.Elapsed.TotalMicroseconds;
                frame.Continue = false;
            }

            CompositionTarget.Rendering += Render;
            timeout.Start();
            refreshes = 0;
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            if (scenario == "rapid")
            {
                timer.Restart();
                box.Text = edits[0];
                burst.Start();
            }
            else
            {
                if (scenario == "queued")
                    for (int j = 0; j < edits.Length - 1; j++) box.Text = edits[j];
                timer.Restart();
                box.Text = text;
            }
            Dispatcher.PushFrame(frame);
            timeout.Stop();
            burst.Stop();
            CompositionTarget.Rendering -= Render;
            allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
            if (elapsed == 0) throw new TimeoutException($"{scenario}: {text}");
            if (i >= 0)
                Console.WriteLine(FormattableString.Invariant($"{scenario},{i},{elapsed},{highlight},{bound},{refreshes},{allocated}"));
        }
    }
}
