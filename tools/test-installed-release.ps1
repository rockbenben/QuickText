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
$env:TEMP = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Temp'
$env:TMP = $env:TEMP
[IO.Directory]::CreateDirectory($env:TEMP) | Out-Null
$root = [IO.Directory]::CreateTempSubdirectory('QuickText installer smoke ').FullName
$install = Join-Path $root 'Installed 测试'
$settings = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'QuickText'
$sentinel = Join-Path $settings 'settings.json'
New-Item -ItemType Directory -Path $settings -Force | Out-Null
New-Item -ItemType File -Path $sentinel -Value '{}' -ErrorAction Stop | Out-Null

$flags = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
$setup = Start-Process $Installer -ArgumentList "$flags /CURRENTUSER /SP- /DIR=`"$install`"" -WindowStyle Hidden -Wait -PassThru
if ($setup.ExitCode) { throw "Installer exited $($setup.ExitCode)" }
$exe = Join-Path $install 'QuickText.exe'
if ((Get-FileHash -LiteralPath $exe).Hash -ne $ExpectedHash) { throw 'Installed executable differs from the published x64 build' }
& "$PSScriptRoot/test-release-smoke.ps1" -Executable $exe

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
