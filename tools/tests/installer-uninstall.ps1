[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$InnoCompiler,
    [switch]$AllUsers
)

$ErrorActionPreference = 'Stop'
$compiler = (Resolve-Path -LiteralPath $InnoCompiler).Path
$include = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../installer/UninstallStartup.iss')).Path
$installer = Get-Content -LiteralPath (Join-Path $PSScriptRoot '../installer/QuickText.iss') -Raw
$code = ($installer -split '(?m)^\[Code\]\s*$', 2)[1].Replace('#include "UninstallStartup.iss"', ('#include "' + $include + '"'))
$perUserInclude = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../installer/per-user-uninstall.isi')).Path
$code = $code.Replace('#include "per-user-uninstall.isi"', ('#include "' + $perUserInclude + '"'))
$sid = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
$scope = if ($AllUsers) { 'admin' } else { 'lowest' }
if ($AllUsers -and -not ([Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent())).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'The all-users fixture requires an elevated test runner.'
}
$id = 'QuickText-Uninstall-Test-' + [guid]::NewGuid().ToString('N')
$root = Join-Path ([IO.Path]::GetTempPath()) $id
$app = Join-Path $root 'QuickText test 测试'
$key = "Software\$id"
$script = Join-Path $root 'fixture.iss'
$hive = if ($AllUsers) { 'HKLM:' } else { 'HKCU:' }
$registration = "$hive\Software\Microsoft\Windows\CurrentVersion\Uninstall\${id}_is1"
$proof = Join-Path $root 'passed.txt'
$uninstallLog = Join-Path $root 'uninstall.log'
New-Item -ItemType Directory -Path $root | Out-Null

try {
    Set-Content -LiteralPath (Join-Path $root 'QuickText.exe') -Value 'Fixture. Never executed.'
    Set-Content -LiteralPath (Join-Path $root 'installed.mode') -Value 'Fixture installer payload'
    @"
[Setup]
AppId=$id
AppName=$id
AppVersion=1.0.0
DefaultDirName=$app
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=$scope
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayName=$id
[Files]
Source: "QuickText.exe"; DestDir: "{app}"
Source: "installed.mode"; DestDir: "{app}"
[Code]
$code

procedure Require(Condition: Boolean; Detail: String);
begin
  if not Condition then RaiseException(Detail);
end;

<event('CurUninstallStepChanged')>
procedure CheckStartupCleanup(Step: TUninstallStep);
var
  Executable, Command, OtherCopy, Path, Stored: String;
  Profiles: TArrayOfString;
  I: Integer;
  CurrentProfileFound: Boolean;
  Scheduler, Definition, Action: Variant;
  TaskObject: IUnknown;
begin
  if Step <> usUninstall then Exit;
  Executable := ExpandConstant('{app}\QuickText.exe');
  Log('Fixture: verify missing executable and retained payload.');
  Require(not FileExists(Executable), 'The executable must be missing at uninstall time.');
  Require(FileExists(ExpandConstant('{app}\installed.mode')), 'Cleanup must run before removing the payload.');
  OtherCopy := ExpandConstant('{app}\Other\QuickText.exe');
  Command := '"' + Executable + '" --autostart';

  Log('Fixture: enumerate profile hives and verify selective Run cleanup.');
  Require(RegGetSubkeyNames(HKU, '', Profiles), 'Could not enumerate loaded profile hives.');
  CurrentProfileFound := False;
  for I := 0 to GetArrayLength(Profiles) - 1 do
    if Profiles[I] = '$sid' then CurrentProfileFound := True;
  Require(CurrentProfileFound, 'The signed-in user must have a loaded hive.');
  Require(RegWriteStringValue(HKCU, '$key', 'QuickText', Command), 'Could not create fixture Run value.');
  Require(RegWriteStringValue(HKCU, '$key', 'Unrelated', Command), 'Could not create control value.');
  RemoveStartupRun(HKU, '$sid\$key', Executable);
  Require(not RegValueExists(HKCU, '$key', 'QuickText'), 'Run cleanup missed the profile hive.');
  Require(RegValueExists(HKCU, '$key', 'Unrelated'), 'Run cleanup removed a different name.');
  Require(RegWriteStringValue(HKCU, '$key', 'QuickText', '"' + OtherCopy + '" --autostart'), 'Could not create control command.');
  RemoveStartupRun(HKCU, '$key', Executable);
  Require(RegQueryStringValue(HKCU, '$key', 'QuickText', Stored) and
    (Stored = '"' + OtherCopy + '" --autostart'), 'Run cleanup removed another copy.');

  Path := ExpandConstant('{app}\OtherQuickText.lnk');
  Require(FileExists(Path), 'The other-copy shortcut fixture is missing.');
  Log('Fixture: inspect and preserve another copy shortcut.');
  RemoveStartupShortcut(Path, Executable);
  Require(FileExists(Path), 'Shortcut cleanup removed another copy.');
  Path := ExpandConstant('{app}\QuickText.lnk');
  Require(FileExists(Path), 'The matching shortcut fixture is missing.');
  Log('Fixture: inspect and remove this copy shortcut.');
  RemoveStartupShortcut(Path, Executable);
  Require(not FileExists(Path), 'Shortcut cleanup missed the deleted application.');

  Log('Fixture: verify task ownership naming.');
  Require(OwnsStartupTask(TaskPrefix + '$sid', TaskSourcePrefix + '$sid', ''), 'The registered task must be recognized.');
  Require(not OwnsStartupTask(TaskPrefix + '$sid', TaskSourcePrefix + 'S-1-5-21-999', ''), 'A mismatched task source must survive.');
  Require(OwnsStartupTask('QuickText.' + '$sid', '', LegacyTaskDescription), 'The legacy task must be recognized.');
  Require(not OwnsStartupTask('QuickText.other', '', LegacyTaskDescription), 'Unrelated task names must survive.');
  Log('Fixture: connect to Task Scheduler COM service.');
  TaskObject := CreateComObject(StringToGUID('{0F87369F-A4E5-4CFC-BD3E-73E6154572DD}'));
  Scheduler := IDispatch(TaskObject);
  Scheduler.Connect();
  Log('Fixture: create an unregistered task definition.');
  Definition := Scheduler.NewTask(0);
  Action := Definition.Actions.Create(0);
  Action.Path := OtherCopy;
  Log('Fixture: verify action target and reject multi-action tasks.');
  Require(not TaskPointsToInstalledCopy(Definition, Executable), 'Tasks for another copy must survive.');
  Action.Path := Executable;
  Require(TaskPointsToInstalledCopy(Definition, Executable), 'A task for the deleted executable must match.');
  Action := Definition.Actions.Create(0);
  Action.Path := OtherCopy;
  Require(not TaskPointsToInstalledCopy(Definition, Executable), 'Custom multi-action tasks must survive.');

  Log('Fixture: all selective cleanup assertions passed.');
  Require(SaveStringToFile('$proof', 'OK', False), 'Could not write result.');
end;
"@ | Set-Content -LiteralPath $script -Encoding utf8BOM

    $fixture = Get-Content -LiteralPath $script -Raw
    $baseline = Join-Path $root 'baseline.iss'
    ($fixture -split '(?m)^\[Code\]\s*$', 2)[0] | Set-Content -LiteralPath $baseline -Encoding utf8BOM
    & $compiler /Q "/O$root" /Fbaseline $baseline
    if ($LASTEXITCODE) { throw "Baseline fixture compile failed ($LASTEXITCODE)." }
    $scopeRules = [regex]::Matches($installer, '(?m)^PrivilegesRequired(?:OverridesAllowed)?=[^\r\n]+').Value -join "`n"
    $fixture.Replace("PrivilegesRequired=$scope", $scopeRules).Replace('AppVersion=1.0.0', 'AppVersion=1.0.1').Replace(
        "DefaultDirName=$app", "DefaultDirName=$root\fresh-default") | Set-Content -LiteralPath $script -Encoding utf8BOM
    & $compiler /Q "/O$root" /Ffixture $script
    if ($LASTEXITCODE) { throw "Inno fixture compile failed ($LASTEXITCODE)." }
    $flags = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-'
    $setup = Start-Process (Join-Path $root 'baseline.exe') -ArgumentList $flags -WindowStyle Hidden -Wait -PassThru
    if ($setup.ExitCode -or (Get-ItemProperty -LiteralPath $registration).DisplayVersion -ne '1.0.0') { throw 'Baseline scope mismatch' }
    Set-Content -LiteralPath (Join-Path $app 'data.txt') -Value 'User data'
    $update = Start-Process (Join-Path $root 'fixture.exe') -ArgumentList $flags -WindowStyle Hidden -Wait -PassThru
    if ($update.ExitCode -or (Get-ItemProperty -LiteralPath $registration).DisplayVersion -ne '1.0.1' -or
        (Test-Path -LiteralPath (Join-Path $root 'fresh-default'))) { throw 'Upgrade lost the prior scope or directory' }
    # Create real Shell links in the disposable fixture directory before running
    # Inno's uninstaller. Hosted elevated uninstallers can fail to activate the
    # script-only WScript.Shell COM object; that object is not used by production
    # shortcut cleanup. Use Windows ShellLink/IPersistFile directly instead.
    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
public static class InstallerShortcutFixture {
    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLinkW {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int capacity, IntPtr findData, uint flags);
        void GetIDList(out IntPtr list);
        void SetIDList(IntPtr list);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder value, int capacity);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string value);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder value, int capacity);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string value);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder value, int capacity);
        void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string value);
        void GetHotkey(out short hotkey);
        void SetHotkey(short hotkey);
        void GetShowCmd(out int command);
        void SetShowCmd(int command);
        void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder value, int capacity, out int index);
        void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string value, int index);
        void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string value, uint reserved);
        void Resolve(IntPtr hwnd, uint flags);
        void SetPath([MarshalAs(UnmanagedType.LPWStr)] string value);
    }
    public static void Create(string shortcut, string target) {
        object link = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046")));
        try {
            var shellLink = (IShellLinkW)link;
            shellLink.SetPath(target);
            shellLink.SetArguments("--autostart");
            ((IPersistFile)link).Save(shortcut, true);
        } finally { Marshal.FinalReleaseComObject(link); }
    }
}
"@
    [InstallerShortcutFixture]::Create((Join-Path $app 'OtherQuickText.lnk'), (Join-Path $app 'Other\QuickText.exe'))
    [InstallerShortcutFixture]::Create((Join-Path $app 'QuickText.lnk'), (Join-Path $app 'QuickText.exe'))
    Remove-Item -LiteralPath (Join-Path $app 'QuickText.exe')
    $entry = Get-ItemProperty -LiteralPath $registration
    $uninstaller = $entry.UninstallString.Trim('"')
    if ((Get-Item -LiteralPath (Split-Path -Parent $uninstaller)).FullName -ne (Get-Item -LiteralPath $app).FullName) { throw 'Unexpected test uninstall path' }
    $uninstall = Start-Process $uninstaller -ArgumentList "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG=`"$uninstallLog`"" -WindowStyle Hidden -Wait -PassThru
    $startupLog = Get-Content -LiteralPath $uninstallLog -Raw
    $expected = if ($AllUsers) { 'Checking startup entries for this QuickText installation.' } else { 'The application executable is missing.' }
    if ($uninstall.ExitCode -or (Test-Path -LiteralPath $registration) -or -not (Test-Path -LiteralPath $proof) -or
        -not $startupLog.Contains($expected) -or
        $startupLog.Contains('QuickText startup cleanup did not complete.')) {
        Get-Content -LiteralPath $uninstallLog
        throw "Fixture uninstall failed ($($uninstall.ExitCode))."
    }
    if ((Test-Path -LiteralPath (Join-Path $app 'installed.mode')) -or
        (Get-Content -LiteralPath (Join-Path $app 'data.txt')) -ne 'User data') {
        throw 'Uninstall did not remove the payload while preserving user data.'
    }
    'PASS: uninstall with missing executable, selective Run and shortcut cleanup, task ownership, and user data preservation.'
} finally {
    Remove-Item -LiteralPath $registration -ErrorAction SilentlyContinue
    foreach ($value in 'QuickText', 'Unrelated') {
        Remove-ItemProperty -LiteralPath "HKCU:\$key" -Name $value -ErrorAction SilentlyContinue
    }
    Remove-Item -LiteralPath "HKCU:\$key" -ErrorAction SilentlyContinue
    if ($root -and (Test-Path -LiteralPath $root)) {
        $resolvedRoot = (Resolve-Path -LiteralPath $root).Path
        if ($resolvedRoot -eq (Join-Path ([IO.Path]::GetTempPath()) $id)) {
            Remove-Item -LiteralPath $resolvedRoot -Recurse -Force
        }
    }
}
