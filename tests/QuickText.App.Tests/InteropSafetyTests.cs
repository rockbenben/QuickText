using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using QuickText.App.Interop;

namespace QuickText.App.Tests;

public class InteropSafetyTests
{
    [Fact]
    public void Fresh_profile_creates_the_startup_folder_only_when_writing_a_shortcut()
    {
        var root = Directory.CreateTempSubdirectory("quicktext-startup-");
        try
        {
            var directory = Path.Combine(root.FullName, "Startup");
            var store = new StartupShortcutStore(directory);
            Assert.Null(store.Read("QuickText"));
            store.Write("QuickText", null);
            Assert.False(Directory.Exists(directory));

            var link = new StartupShortcut(Environment.ProcessPath!, "--autostart", root.FullName);
            store.Write("QuickText", link);
            Assert.True(ElevatedStartup.MatchesShortcut(store.Read("QuickText"), link));
        }
        finally { root.Delete(recursive: true); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Switching_data_location_preserves_the_deployments_plain_startup_entry(bool installed)
    {
        var directory = Directory.CreateTempSubdirectory("quicktext-data-mode-");
        try
        {
            if (installed) File.WriteAllText(Path.Combine(directory.FullName, "installed.mode"), "");
            var store = new MockStartupStore();
            var initial = Autostart.OptionsForDirectory(directory.FullName);
            Assert.Equal(!installed, initial.UseStartupShortcut);
            Autostart.Apply(true, false, store, initial);
            var run = store.RunCommand;
            var shortcut = store.Shortcut;
            store.Trace.Clear();
            foreach (bool portableData in new[] { true, false })
            {
                Assert.True(Core.AppPaths.SetPortableAt(directory.FullName, portableData));
                Assert.Equal(portableData, Core.AppPaths.IsPortableAt(directory.FullName));
                var options = Autostart.OptionsForDirectory(directory.FullName);
                Assert.Equal(StartupOutcome.Unchanged, Autostart.Apply(true, false, store, options).Outcome);
                Assert.Equal(run, store.RunCommand);
                Assert.Equal(shortcut, store.Shortcut);
                Assert.Null(store.TaskXml);
                Assert.Empty(store.Trace);
            }
        }
        finally { directory.Delete(recursive: true); }
    }

    [Fact]
    public void Each_input_step_checks_the_original_target()
    {
        IntPtr original = new(1), current = original;
        var sent = new List<string>();
        Assert.True(ForegroundTarget.TrySend(original, () => current, () => sent.Add("paste")));
        current = new IntPtr(2);
        Assert.False(ForegroundTarget.TrySend(original, () => current, () => sent.Add("enter")));
        Assert.False(ForegroundTarget.TrySend(original, () => current, () => sent.Add("left")));
        Assert.False(ForegroundTarget.TrySend(original, () => current, () => sent.Add("backspace")));
        Assert.False(ForegroundTarget.TrySend(IntPtr.Zero, () => IntPtr.Zero, () => sent.Add("invalid")));
        Assert.Equal(new[] { "paste" }, sent);
    }

    [Fact]
    public void Elevated_task_xml_and_ownership_require_application_and_account()
    {
        var options = new StartupOptions("QuickText", "QuickText.exe", "--autostart", LogonDelaySeconds: 3);
        var target = ElevatedStartup.Target(options, @"C:\Program Files\QuickText\QuickText.exe", "S-1-5-21-1");
        var xml = ElevatedStartup.TaskXml(target);

        Assert.Contains("<Priority>4</Priority>", xml);
        Assert.Contains("<Delay>PT3S</Delay>", xml);
        Assert.Contains(@"<WorkingDirectory>C:\Program Files\QuickText</WorkingDirectory>", xml);
        Assert.Contains(@"<Command>C:\Program Files\QuickText\QuickText.exe</Command>", xml);
        Assert.Contains("<Arguments>--autostart</Arguments>", xml);
        Assert.True(ElevatedStartup.Owned(xml, target));
        Assert.True(ElevatedStartup.Matches(xml, target));

        var otherTarget = ElevatedStartup.Target(options, @"C:\Program Files\QuickText\QuickText.exe", "S-1-5-21-2");
        Assert.False(ElevatedStartup.Owned(xml, otherTarget));
        Assert.False(ElevatedStartup.Matches(xml, otherTarget));
    }

    [Fact]
    public void Legacy_quicktext_task_format_is_recognized()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var sid = identity.User!.Value;
        var legacyXml = $"""
            <Task xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">
              <RegistrationInfo><Description>QuickText logon autostart (elevated)</Description></RegistrationInfo>
              <Triggers><LogonTrigger><UserId>{sid}</UserId></LogonTrigger></Triggers>
              <Principals><Principal id="Author"><UserId>{sid}</UserId></Principal></Principals>
              <Actions Context="Author"><Exec><Command>C:\Program Files\QuickText\QuickText.exe</Command><Arguments>--autostart</Arguments></Exec></Actions>
            </Task>
            """;
        Assert.True(ElevatedStartup.BelongsToLegacyQuickText(legacyXml, sid));
        Assert.True(ElevatedStartup.BelongsToLegacyQuickText(legacyXml.Replace(sid, System.Security.SecurityElement.Escape(identity.Name)), sid));
        Assert.False(ElevatedStartup.BelongsToLegacyQuickText(legacyXml, "S-1-5-18"));
        foreach (var unexpected in new[] { legacyXml.Replace("QuickText.exe", "other.exe"),
            legacyXml.Replace("QuickText logon autostart (elevated)", "Unrelated"), legacyXml.Replace("</Exec>", "</Exec><Exec/>") })
            Assert.False(ElevatedStartup.BelongsToLegacyQuickText(unexpected, sid));
    }

    [Fact]
    public void Helper_command_validation_rejects_unauthorized_invocations()
    {
        Assert.Throws<UnauthorizedAccessException>(() =>
            ElevatedStartup.ParseHelper(new[] { "--startup-task", "install", "S-1-0-0" }, "S-1-0-1"));
        Assert.Throws<ArgumentException>(() =>
            ElevatedStartup.ParseHelper(new[] { "--invalid", "install", "S-1-0-0" }, "S-1-0-0"));
        Assert.Throws<ArgumentException>(() =>
            ElevatedStartup.ParseHelper(new[] { "--startup-task", "unknown-op", "S-1-0-0" }, "S-1-0-0"));

        var op = ElevatedStartup.ParseHelper(new[] { "--startup-task", "install", "S-1-0-0" }, "S-1-0-0");
        Assert.Equal(StartupOperation.Install, op);
    }

    [Fact]
    public void Administrator_account_is_detected_under_uac()
    {
        Assert.True(ElevatedStartup.IsAdministratorAccount());
    }

    [Fact]
    public void Writable_portable_paths_are_supported_and_development_hosts_are_rejected()
    {
        var options = Autostart.DefaultOptions;
        string sid = "S-1-5-21-123-456-789-1001";
        string portable = Path.Combine(Path.GetTempPath(), "便携 QuickText", options.ExecutableName);
        Assert.Equal(portable, ElevatedStartup.Target(options, portable, sid).Executable);
        Assert.Throws<ArgumentException>(() =>
            ElevatedStartup.Target(options, Path.Combine(Path.GetTempPath(), "dotnet.exe"), sid));
    }

    [Fact]
    public void Autostart_portable_plain_creates_shortcut_and_clears_registry_and_task()
    {
        var store = new MockStartupStore { RunCommand = "old run" };
        var opt = Autostart.DefaultOptions with { UseStartupShortcut = true };
        var res = Autostart.Apply(enabled: true, elevated: false, store, opt);
        Assert.Equal(StartupOutcome.Applied, res.Outcome);
        Assert.NotNull(store.Shortcut);
        Assert.Null(store.RunCommand);
        Assert.Null(store.TaskXml);
    }

    [Fact]
    public void Autostart_installed_plain_writes_registry_and_clears_shortcut_and_task()
    {
        var store = new MockStartupStore { Shortcut = new StartupShortcut("C:\\path\\QuickText.exe", "--autostart", "C:\\path") };
        var opt = Autostart.DefaultOptions with { UseStartupShortcut = false };
        var res = Autostart.Apply(enabled: true, elevated: false, store, opt);
        Assert.Equal(StartupOutcome.Applied, res.Outcome);
        Assert.NotNull(store.RunCommand);
        Assert.Null(store.Shortcut);
        Assert.Null(store.TaskXml);
    }

    [Fact]
    public void Autostart_elevated_registers_task_and_clears_both_entries()
    {
        var store = new MockStartupStore
        {
            RunCommand = "old run",
            Shortcut = new StartupShortcut("C:\\path\\QuickText.exe", "--autostart", "C:\\path")
        };
        var res = Autostart.Apply(enabled: true, elevated: true, store);
        Assert.Equal(StartupOutcome.Applied, res.Outcome);
        Assert.NotNull(store.TaskXml);
        Assert.Null(store.RunCommand);
        Assert.Null(store.Shortcut);
    }

    [Fact]
    public void Autostart_rollback_restores_task_and_entries_when_mutation_fails()
    {
        var store = new MockStartupStore
        {
            RunCommand = "previous run",
            FailWriteOnce = true
        };
        var ex = Assert.Throws<IOException>(() => Autostart.Apply(enabled: true, elevated: false, store));
        Assert.Contains("previous startup restored", ex.Message);
        Assert.Equal("previous run", store.RunCommand);
    }

    [Fact]
    public void Autostart_rollback_reports_incomplete_when_restore_also_fails()
    {
        var store = new MockStartupStore
        {
            RunCommand = "previous run",
            FailOnWrite = true
        };
        var ex = Assert.Throws<StartupRollbackException>(() => Autostart.Apply(enabled: true, elevated: false, store));
        Assert.Contains("rollback incomplete", ex.Message);
    }

    [Fact]
    public void Autostart_disabled_clears_all_entries()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var opt = Autostart.DefaultOptions;
        string exePath = Autostart.ResolveExePath(opt.ExecutableName);
        var target = ElevatedStartup.Target(opt, exePath, identity.User!.Value);
        var store = new MockStartupStore
        {
            TaskXml = ElevatedStartup.TaskXml(target),
            RunCommand = "run",
            Shortcut = new StartupShortcut(exePath, "--autostart", Path.GetDirectoryName(exePath)!)
        };
        var res = Autostart.Apply(enabled: false, elevated: false, store);
        Assert.Equal(StartupOutcome.Applied, res.Outcome);
        Assert.Null(store.TaskXml);
        Assert.Null(store.RunCommand);
        Assert.Null(store.Shortcut);
    }

    [Fact]
    public void Installed_cleanup_helper_accepts_only_the_requesting_account_and_no_target_path()
    {
        const string sid = "S-1-5-21-123-456-789-1001";
        Assert.Equal(StartupOperation.UninstallInstalled,
            ElevatedStartup.ParseHelper(["--startup-task", "uninstallinstalled", sid], sid));
        Assert.Throws<UnauthorizedAccessException>(() =>
            ElevatedStartup.ParseHelper(["--startup-task", "uninstallinstalled", "S-1-5-18"], sid));
        Assert.Throws<ArgumentException>(() =>
            ElevatedStartup.ParseHelper(["--startup-task", "uninstallinstalled", sid, @"C:\Other.exe"], sid));
    }

    [Fact]
    public void Installed_cleanup_preserves_other_copies_and_requests_consent_only_for_its_task()
    {
        var options = new StartupOptions("QuickText", "QuickText.exe", "--autostart", LegacyTaskNames: ["QuickText"]);
        var installed = ElevatedStartup.Target(options, @"C:\installed\QuickText.exe", "S-1-5-21-1-2-3-1001");
        var portable = ElevatedStartup.Target(options, @"C:\portable\QuickText.exe", installed.UserSid);
        var store = new MockStartupStore();
        store.LegacyTasks["QuickText"] = ElevatedStartup.TaskXml(portable);
        int? NoPrompt(System.Diagnostics.ProcessStartInfo _) => throw new Exception("Unexpected UAC");
        var op = StartupOperation.UninstallInstalled;
        Assert.Equal(StartupOutcome.Unchanged, ElevatedStartup.Request(op, installed, NoPrompt, store).Outcome);
        store.RunCommand = ElevatedStartup.PlainCommand(installed);
        Assert.Equal(StartupFailure.OwnershipConflict, ElevatedStartup.Request(op, installed, NoPrompt, store).Failure);
        store.LegacyTasks["QuickText"] = ElevatedStartup.TaskXml(installed);
        Assert.Equal(StartupOutcome.Cancelled, ElevatedStartup.Request(op, installed,
            _ => throw new System.ComponentModel.Win32Exception(1223), store).Outcome);
        Assert.Empty(store.Trace);
        var result = ElevatedStartup.Request(op, installed, _ => { ElevatedStartup.Apply(op, installed, store); return 0; }, store);
        Assert.Equal(StartupOutcome.Applied, result.Outcome);
        Assert.Empty(store.LegacyTasks);
        store.RunCommand = ElevatedStartup.PlainCommand(installed);
        Assert.Equal(StartupOutcome.Applied, ElevatedStartup.Request(op, installed, NoPrompt, store).Outcome);
        Assert.Null(store.RunCommand);
    }

    private sealed class MockStartupStore : IStartupStore
    {
        public string? TaskXml { get; set; }
        public string? RunCommand { get; set; }
        public StartupShortcut? Shortcut { get; set; }
        public bool FailWriteOnce { get; set; }
        public bool FailOnWrite { get; set; }
        public List<string> Trace { get; } = [];

        public Dictionary<string, string> LegacyTasks { get; } = [];
        public string? ReadTask(string name) => name.StartsWith("QuickText.Startup.", StringComparison.Ordinal)
            ? TaskXml : LegacyTasks.GetValueOrDefault(name);
        public void WriteTask(string name, string xml, string userSid)
        {
            Trace.Add($"WriteTask:{name}");
            if (FailWriteOnce) { FailWriteOnce = false; throw new IOException("Mock Task write failed"); }
            if (FailOnWrite) throw new IOException("Mock Task write failed");
            if (name.StartsWith("QuickText.Startup.", StringComparison.Ordinal)) TaskXml = xml;
            else LegacyTasks[name] = xml;
        }
        public void DeleteTask(string name)
        {
            Trace.Add($"DeleteTask:{name}");
            if (FailWriteOnce) { FailWriteOnce = false; throw new IOException("Mock Task delete failed"); }
            if (FailOnWrite) throw new IOException("Mock Task delete failed");
            if (name.StartsWith("QuickText.Startup.", StringComparison.Ordinal)) TaskXml = null;
            else LegacyTasks.Remove(name);
        }

        public string? ReadRun(string valueName) => RunCommand;
        public void WriteRun(string valueName, string? command)
        {
            Trace.Add($"WriteRun:{command ?? "null"}");
            if (FailWriteOnce) { FailWriteOnce = false; throw new IOException("Mock Run write failed"); }
            if (FailOnWrite) throw new IOException("Mock Run write failed");
            RunCommand = command;
        }

        public StartupShortcut? ReadShortcut(string name) => Shortcut;
        public void WriteShortcut(string name, StartupShortcut? shortcut)
        {
            Trace.Add($"WriteShortcut:{(shortcut != null ? shortcut.Executable : "null")}");
            if (FailWriteOnce) { FailWriteOnce = false; throw new IOException("Mock Shortcut write failed"); }
            if (FailOnWrite) throw new IOException("Mock Shortcut write failed");
            Shortcut = shortcut;
        }
    }
}
