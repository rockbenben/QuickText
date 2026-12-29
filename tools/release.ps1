[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [string]$InnoCompiler = "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe"
)
$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Push-Location $repoRoot
try {
    $sdk = dotnet --version
    if ($LASTEXITCODE -or $sdk -notmatch '^10\.0\.\d+$') { throw "Expected a stable .NET 10 SDK, got $sdk" }
    Write-Host "Build SDK: $sdk"
    $output = Join-Path $repoRoot 'artifacts/release'
    New-Item -ItemType Directory -Path $output -Force | Out-Null
    foreach ($p in 'win-x64', 'win-x64-needs-dotnet10', 'win-arm64', 'win-arm64-needs-dotnet10') {
        $settings = dotnet msbuild src/QuickText.App/QuickText.App.csproj -p:Configuration=Release -p:PublishProfile=$p -p:Version=$Version '-getProperty:TargetFramework,RuntimeIdentifier,SelfContained'
        if ($LASTEXITCODE) { throw "Publish failed: $p" }
        $props = (ConvertFrom-Json -InputObject ($settings -join "`n")).Properties
        $rid = $p -replace '-needs-dotnet10$', ''
        $selfContained = if ($p -eq $rid) { 'true' } else { 'false' }
        if ($props.TargetFramework -notmatch '^net10\.0-windows(?:\d+(?:\.\d+)*)?$' -or
            $props.RuntimeIdentifier -ne $rid -or $props.SelfContained -ne $selfContained) {
          throw "Profile $p must target .NET 10 Windows with RID $rid and SelfContained=$selfContained. Evaluated properties: $settings"
        }
        dotnet publish src/QuickText.App/QuickText.App.csproj -c Release -p:PublishProfile=$p -p:Version=$Version --nologo
        if ($LASTEXITCODE) { throw "Publish failed: $p" }
    }
    if (-not (Test-Path -LiteralPath $InnoCompiler)) {
        $candidates = @(
            "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe",
            "$env:ProgramFiles/Inno Setup 6/ISCC.exe",
            "D:/Backup/Libraries/Documents/GitHub/Projects/365/037-scene-anchor/.deps/inno/InnoSetup6/ISCC.exe"
        )
        $InnoCompiler = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    }
    if (-not $InnoCompiler -or -not (Test-Path -LiteralPath $InnoCompiler)) { throw 'Pass -InnoCompiler with the path to Inno Setup 6 ISCC.exe' }
    & $InnoCompiler "/DAppVersion=$Version" "/O$output" "/FQuickText-v$Version-setup" 'tools/installer/QuickText.iss'
    if ($LASTEXITCODE) { throw 'Installer compilation failed' }
    $installer = Join-Path $output "QuickText-v$Version-setup.exe"
    if (-not (Test-Path $installer)) { throw 'Installer was not generated' }
    & (Join-Path $PSScriptRoot 'package-release.ps1') -AppName QuickText -Tag "v$Version" -PublishRoot (Join-Path $repoRoot 'src/QuickText.App/bin/Release') -Installer $installer -OutputDirectory $output
    Write-Host "Release files: $output"
} finally { Pop-Location }
