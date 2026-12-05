using System;
using System.IO;
using System.Threading.Tasks;

namespace QuickText.App.Interop;

/// <summary>Outcome of <see cref="Autostart.Apply"/> for backward compatibility.</summary>
public enum AutostartResult { Applied, Declined, Failed }

/// <summary>
/// "Start with Windows" toggle. Two mutually exclusive mechanisms share one settings switch:
/// <list type="bullet">
///   <item><b>Normal</b>: installed copies use the HKCU Run registry value, and ZIP copies use a
///   Startup-folder shortcut. Both launch unelevated.</item>
///   <item><b>Elevated</b> (opt-in): a Task Scheduler logon task with <c>RunLevel=HighestAvailable</c>,
///   so the app comes up as administrator and can paste into elevated windows — see <see cref="ElevatedStartup"/>.
///   The Run/Shortcut entry is removed in the same transaction.</item>
/// </list>
/// Enabling one mechanism clears the other, and disabling clears both with full transactional rollback.
/// </summary>
public static class Autostart
{
    /// <summary>Marks a launch as "Windows started us at login", so it comes up silently in the tray
    /// instead of popping the search panel the way a hand-launched exe does.</summary>
    public const string Flag = "--autostart";

    public static StartupOptions DefaultOptions => OptionsForDirectory(AppContext.BaseDirectory);

    internal static StartupOptions OptionsForDirectory(string exeDirectory) => new(
        AppId: "QuickText",
        ExecutableName: "QuickText.exe",
        TrayArguments: Flag,
        LegacyRunValueName: null,
        PlainArguments: null,
        LogonDelaySeconds: 3,
        UseStartupShortcut: !File.Exists(Path.Combine(exeDirectory, "installed.mode")),
        LegacyTaskNames: LegacyTasks
    );

    internal static string[] LegacyTasks
    {
        get
        {
            try
            {
                using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                string sid = identity.User?.Value ?? "";
                return string.IsNullOrEmpty(sid) ? ["QuickText"] : [$"QuickText.{sid}", "QuickText"];
            }
            catch { return ["QuickText"]; }
        }
    }

    internal static string ResolveExePath(string executableName)
    {
        var processPath = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(processPath) &&
            Path.GetFileName(processPath).Equals(executableName, StringComparison.OrdinalIgnoreCase))
        {
            return processPath;
        }
        // Fallback when running inside unit test host (testhost.exe / QuickText.App.Tests.exe)
        return Path.Combine(AppContext.BaseDirectory, executableName);
    }

    internal readonly record struct State(bool Enabled, bool Elevated, bool NeedsRepair = false);

    internal static State? TryReadState()
    {
        if (ElevatedStartup.IsHelperPending) return null;
        try
        {
            using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            var options = DefaultOptions;
            var target = ElevatedStartup.Target(options, Environment.ProcessPath ?? "", identity.User!.Value);
            var store = new WindowsStartupStore();
            string? task = store.ReadTask(target.TaskName);
            if (task is not null && !ElevatedStartup.Owned(task, target)) return null;
            string? run = store.ReadRun(options.AppId);
            var shortcut = store.ReadShortcut(options.AppId);
            foreach (string name in LegacyTasks)
            {
                string? legacy = store.ReadTask(name);
                if (legacy is not null && (ElevatedStartup.Owned(legacy, target) ||
                    ElevatedStartup.BelongsToLegacyQuickText(legacy, target.UserSid)))
                    return new(true, true, true);
            }
            if (task is not null)
                return new(true, true, !ElevatedStartup.Matches(task, target) || run is not null || shortcut is not null);
            if (run is null && shortcut is null) return new(false, false);
            return new(true, false, options.UseStartupShortcut
                ? run is not null || !ElevatedStartup.MatchesShortcut(shortcut, ElevatedStartup.PlainShortcut(target))
                : shortcut is not null || run != ElevatedStartup.PlainCommand(target));
        }
        catch (Exception ex)
        {
            QuickText.Core.Log.Error("read startup state", ex);
            return null;
        }
    }

    /// <summary>
    /// Apply the (enabled, elevated) setting with transactional rollback.
    /// Synchronous variant suitable for unit testing with an injected store or direct execution.
    /// </summary>
    public static StartupResult Apply(bool enabled, bool elevated, IStartupStore? storeOverride = null, StartupOptions? optionsOverride = null)
    {
        var options = optionsOverride ?? DefaultOptions;
        var store = storeOverride ?? new WindowsStartupStore();
        using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        string userSid = identity.User!.Value;
        string exePath = ResolveExePath(options.ExecutableName);
        var target = ElevatedStartup.Target(options, exePath, userSid);

        StartupOperation op = (!enabled)
            ? StartupOperation.Uninstall
            : (!elevated ? StartupOperation.Plain : StartupOperation.Install);

        return ElevatedStartup.Apply(op, target, store);
    }

    /// <summary>
    /// Apply the (enabled, elevated) setting asynchronously via <see cref="ElevatedStartup.ChangeAsync"/>.
    /// Handles UAC helper dispatch without blocking the WPF dispatcher.
    /// </summary>
    public static Task<StartupResult> ApplyAsync(bool enabled, bool elevated, bool repair = false) =>
        ApplyAsync(enabled, elevated, repair, ElevatedStartup.ChangeAsync);

    internal static Task<StartupResult> ApplyAsync(bool enabled, bool elevated, bool repair,
        Func<StartupOperation, StartupOptions, Task<StartupResult>> change)
    {
        var options = DefaultOptions;
        StartupOperation op = (!enabled)
            ? StartupOperation.Uninstall
            : (!elevated ? StartupOperation.Plain : repair ? StartupOperation.Repair : StartupOperation.Install);

        return change(op, options);
    }
}
