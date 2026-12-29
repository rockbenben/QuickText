#Requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Installer,
    [Parameter(Mandatory)][string]$ExpectedHash
)
$ErrorActionPreference = 'Stop'
# Run in a fresh standard-user profile. The real installer uses HKCU and the Start menu.
$identity = [Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent())
if ($identity.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Run installer smoke as a standard user.'
}
function Initialize-LoadedProfileEnvironment {
    # Start-Process -Credential -LoadUserProfile loads the test user's hive, but
    # the child can still inherit the runner administrator's environment block.
    # Build a non-inherited block from the actual token before touching any files.
    Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
public static class InstallerSmokeProfileEnvironment {
    [DllImport("userenv.dll", SetLastError = true)]
    static extern bool CreateEnvironmentBlock(out IntPtr block, SafeAccessTokenHandle token, bool inherit);
    [DllImport("userenv.dll")]
    static extern bool DestroyEnvironmentBlock(IntPtr block);
    public static Dictionary<string, string> Read(SafeAccessTokenHandle token) {
        if (!CreateEnvironmentBlock(out IntPtr block, token, false))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        try {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (IntPtr p = block;;) {
                string entry = Marshal.PtrToStringUni(p);
                if (String.IsNullOrEmpty(entry)) break;
                int separator = entry.IndexOf('=');
                if (separator > 0) values[entry.Substring(0, separator)] = entry.Substring(separator + 1);
                p = IntPtr.Add(p, (entry.Length + 1) * 2);
            }
            return values;
        } finally { DestroyEnvironmentBlock(block); }
    }
}
"@
    $current = [Security.Principal.WindowsIdentity]::GetCurrent()
    try {
        $values = [InstallerSmokeProfileEnvironment]::Read($current.AccessToken)
        $profileKey = "HKLM:/SOFTWARE/Microsoft/Windows NT/CurrentVersion/ProfileList/$($current.User.Value)"
        $registered = (Get-ItemProperty -LiteralPath $profileKey -Name ProfileImagePath).ProfileImagePath
        $profile = [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetFullPath($registered))
        if ($values['USERPROFILE'] -ne $profile) { throw 'Loaded environment does not match the test user profile.' }
        foreach ($key in 'APPDATA', 'LOCALAPPDATA') {
            if ([string]::IsNullOrWhiteSpace($values[$key]) -or
                -not [IO.Path]::GetFullPath($values[$key]).StartsWith($profile + '\', [StringComparison]::OrdinalIgnoreCase)) {
                throw "Expected a local test-user $key path."
            }
        }
        foreach ($key in 'USERPROFILE', 'APPDATA', 'LOCALAPPDATA', 'HOMEDRIVE', 'HOMEPATH', 'USERNAME', 'USERDOMAIN') {
            if ($values.ContainsKey($key)) { [Environment]::SetEnvironmentVariable($key, $values[$key], 'Process') }
        }
        $env:TEMP = Join-Path $values['LOCALAPPDATA'] 'Temp'
        $env:TMP = $env:TEMP
    } finally { $current.Dispose() }
}
Initialize-LoadedProfileEnvironment
[IO.Directory]::CreateDirectory($env:TEMP) | Out-Null
$root = [IO.Directory]::CreateTempSubdirectory('QuickText installer smoke ').FullName
$install = Join-Path $root 'Installed 测试'
$settings = Join-Path $env:APPDATA 'QuickText'
$sentinel = Join-Path $settings 'settings.json'
New-Item -ItemType Directory -Path $settings -Force | Out-Null
New-Item -ItemType File -Path $sentinel -Value '{}' -ErrorAction Stop | Out-Null

$flags = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
$setup = Start-Process $Installer -ArgumentList "$flags /CURRENTUSER /SP- /DIR=`"$install`"" -WindowStyle Hidden -Wait -PassThru
if ($setup.ExitCode) { throw "Installer exited $($setup.ExitCode)" }
$exe = Join-Path $install 'QuickText.exe'
if ((Get-FileHash -LiteralPath $exe).Hash -ne $ExpectedHash) { throw 'Installed executable differs from the published x64 build' }
& "$PSScriptRoot/test-release-smoke.ps1" -Executable $exe -NoShellTray

$registrations = @(Get-ItemProperty 'HKCU:/Software/Microsoft/Windows/CurrentVersion/Uninstall/*' |
    Where-Object { $_.InstallLocation -and $_.InstallLocation.TrimEnd('\') -eq $install })
if ($registrations.Count -ne 1) { throw 'Expected one uninstall registration for the installed directory' }
$entry = $registrations[0]
$uninstaller = $entry.UninstallString.Trim('"')
if ((Split-Path -Parent $uninstaller) -ne $install) { throw 'Registered uninstaller points outside the install directory' }
$uninstall = Start-Process $uninstaller -ArgumentList $flags -WindowStyle Hidden -Wait -PassThru
if ($uninstall.ExitCode -or (Test-Path -LiteralPath $entry.PSPath) -or (Test-Path -LiteralPath $exe) -or (Get-Content -LiteralPath $sentinel -Raw) -cne '{}') {
    throw 'Uninstall failed or did not preserve settings'
}
