#Requires -Version 7.4
$ErrorActionPreference = 'Stop'
$package = Join-Path $PSScriptRoot '../package-release.ps1'
# CI builds the application before this check; Debug is also supported locally.
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$fixture = @('Release', 'Debug') | ForEach-Object {
    Join-Path $repo "src/QuickText.App/bin/$_/net10.0-windows/QuickText.exe"
} | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
if (!$fixture) { throw 'Build QuickText before running package validation tests' }
$version = ([Diagnostics.FileVersionInfo]::GetVersionInfo($fixture).ProductVersion -split '\+', 2)[0]
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Expected a versioned QuickText build, got '$version'" }
$otherExe = Join-Path $PSHOME 'pwsh.exe'
$otherVersion = ([Diagnostics.FileVersionInfo]::GetVersionInfo($otherExe).ProductVersion -split '\+', 2)[0].Trim()
if ($otherVersion -eq $version) { throw 'The alternate executable must have different version metadata' }
$root = Join-Path ([IO.Path]::GetTempPath()) ("QuickText packaging test " + [guid]::NewGuid())
New-Item -ItemType Directory -Path $root | Out-Null
try {
    $publish = Join-Path $root 'publish'
    foreach ($arch in 'x64', 'arm64') {
        foreach ($form in '', '-needs-dotnet10') {
            $directory = if ($arch -eq 'x64') { "publish$form" } else { "publish-$arch$form" }
            $directory = Join-Path $publish $directory
            New-Item -ItemType Directory -Path $directory -Force | Out-Null
            # Real version metadata, with only the PE machine field changed to reach
            # the architecture gate. These synthetic binaries are never started.
            $bytes = [IO.File]::ReadAllBytes($fixture)
            $machineOffset = [BitConverter]::ToInt32($bytes, 0x3c) + 4
            $machine = if ($arch -eq 'x64') { [byte[]](0x64, 0x86) } else { [byte[]](0x64, 0xaa) }
            [Array]::Copy($machine, 0, $bytes, $machineOffset, 2)
            [IO.File]::WriteAllBytes((Join-Path $directory 'QuickText.exe'), $bytes)
            New-Item -ItemType Directory -Path (Join-Path $directory 'resources') | Out-Null
            [IO.File]::WriteAllText((Join-Path $directory 'resources/defaults.json'), '{"fixture":true}')
        }
    }
    $installer = Join-Path $root 'installer fixture.exe'
    Copy-Item (Join-Path $publish 'publish/QuickText.exe') $installer
    $arguments = @{ AppName='QuickText'; Tag="v$version"; PublishRoot=$publish; Installer=$installer; OutputDirectory=(Join-Path $root 'output') }
    function ExpectFailure([string]$message, [hashtable]$extra = @{}) {
        try { & $package @arguments @extra }
        catch {
            if ($_.Exception.Message -notlike "*$message*") { throw }
            Write-Host "PASS: $message"
            return
        }
        throw "Expected failure: $message"
    }
    $arguments.Installer = Join-Path $root 'missing installer.exe'
    ExpectFailure 'does not exist'
    $arguments.Installer = $installer

    # A real older build must not be relabeled as a newer release, and a valid
    # installer must not conceal a mismatched executable in any publish profile.
    $renamedInstaller = Join-Path $root 'installer fixture.msi'
    Copy-Item -LiteralPath $installer -Destination $renamedInstaller
    $arguments.Installer = $renamedInstaller
    ExpectFailure 'Installer extension must be .exe'
    $arguments.Installer = $installer
    $arguments.Tag = 'v999.999.999'
    if ($arguments.Tag -eq "v$version") { $arguments.Tag = 'v999.999.998' }
    ExpectFailure "Expected product version $($arguments.Tag.Substring(1)) in $installer"
    $arguments.Tag = "v$version"
    $appExe = Join-Path $publish 'publish/QuickText.exe'
    $appBytes = [IO.File]::ReadAllBytes($appExe)
    Copy-Item -LiteralPath $otherExe -Destination $appExe -Force
    ExpectFailure "Expected product version $version in $appExe"
    [IO.File]::WriteAllBytes($appExe, $appBytes)
    if (Test-Path -LiteralPath $arguments.OutputDirectory) { throw 'Version rejection copied release assets' }

    ExpectFailure 'Missing published file' @{ RequiredFiles=@('resources/missing.dll') }
    ExpectFailure 'Required file outside profile' @{ RequiredFiles=@('../outside.dll') }
    $armExe = Join-Path $publish 'publish-arm64/QuickText.exe'
    $original = [IO.File]::ReadAllBytes($armExe)
    Copy-Item (Join-Path $publish 'publish/QuickText.exe') $armExe -Force
    ExpectFailure 'Wrong PE architecture'
    [IO.File]::WriteAllBytes($armExe, $original)
    ExpectFailure 'Configured signing did not produce valid signatures' @{ RequireSigning=$true }
    # Positive control: allow validated snapshot promotion but stop before
    # archives or smoke. Exercise the source-equals-destination path.
    function tar { throw 'Fixture archive reached' }
    $asset = Join-Path $arguments.OutputDirectory "QuickText-v$version-setup.exe"
    Copy-Item -LiteralPath $installer -Destination $asset -Force
    $arguments.Installer = $asset
    $hash = (Get-FileHash -LiteralPath $asset).Hash
    ExpectFailure 'Fixture archive reached'
    if ((Get-FileHash -LiteralPath $asset).Hash -ne $hash -or @(Get-ChildItem -LiteralPath $arguments.OutputDirectory -Filter '.installer-*' -Force).Count) {
        throw 'Validated in-place installer snapshot was not preserved or cleaned up'
    }
    $arguments.Installer = $installer
    $tarExecutable = (Get-Command tar -CommandType Application | Select-Object -First 1).Source
    function tar {
        & $tarExecutable @args
        if ($LASTEXITCODE) { throw 'Fixture archive command failed' }
        if ($args[0] -eq '-x') {
            $unpacked = $args[[Array]::IndexOf($args, '-C') + 1]
            $resource = Join-Path $unpacked 'resources/defaults.json'
            if ($corruption -eq 'content') { [IO.File]::WriteAllText($resource, 'corrupted') }
            else { Remove-Item -LiteralPath $resource }
        }
    }
    $corruption = 'content'
    ExpectFailure 'ZIP content mismatch'
    $corruption = 'inventory'
    ExpectFailure 'ZIP inventory mismatch'
    # Simulate a concurrent publish replacing a validated profile before staging.
    # The archive has internally consistent bytes, but must not run stale code.
    function Get-AuthenticodeSignature {
        param([string[]]$LiteralPath)
        $result = @(Microsoft.PowerShell.Security\Get-AuthenticodeSignature -LiteralPath $LiteralPath)
        Copy-Item -LiteralPath $otherExe -Destination $appExe -Force
        $result
    }
    function tar { & $tarExecutable @args; if ($LASTEXITCODE) { throw 'Fixture archive command failed' } }
    ExpectFailure "Expected product version $version in *verify-x64*QuickText.exe"
    if (Test-Path (Join-Path $arguments.OutputDirectory 'SHA256SUMS.txt')) { throw 'Failed validation generated checksums' }
} finally {
    $resolved = [IO.Path]::GetFullPath($root)
    if ([IO.Path]::GetDirectoryName($resolved) -ne [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')) { throw 'Unexpected test cleanup directory' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
