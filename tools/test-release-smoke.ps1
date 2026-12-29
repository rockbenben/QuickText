#Requires -Version 7.4
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Executable, [switch]$NoShellTray)

$ErrorActionPreference = 'Stop'
$exe = (Resolve-Path -LiteralPath $Executable).ProviderPath
$sandbox = [IO.Directory]::CreateTempSubdirectory('quicktext-smoke-').FullName
try {
    $temp = (New-Item -Path (Join-Path $sandbox 'temp') -ItemType Directory).FullName
    $data = (New-Item -Path (Join-Path $sandbox 'data') -ItemType Directory).FullName
    $environment = @{ TEMP = $temp; TMP = $temp; APPDATA = $data; LOCALAPPDATA = $data }
    if ($NoShellTray) {
        # The non-interactive credential-created test account has no usable
        # Explorer notification area. Smoke still verifies the tray resource.
        $environment.WPF_SMOKE_NO_TRAY = '1'
        Write-Host '::notice::Testing tray resources without live notification registration in the fresh non-interactive installation profile.'
    }
    $process = Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe) -ArgumentList '--smoke' -Environment $environment -WindowStyle Hidden -PassThru
    try {
        if (-not $process.WaitForExit(60000)) {
            $process.Kill()
            $process.WaitForExit()
            throw "Smoke timed out: $exe"
        }
        $marker = Join-Path $temp 'quicktext-smoke.txt'
        if (-not (Test-Path -LiteralPath $marker -PathType Leaf)) { throw "Missing smoke marker: $exe" }
        $report = (Get-Content -LiteralPath $marker -Raw).Trim()
        if ($report -cne 'OK' -or $process.ExitCode) { throw "Smoke failed: $exe - $report" }
        Write-Host "Smoke OK: $exe"
    } finally { $process.Dispose() }
} finally {
    $resolved = [IO.Path]::GetFullPath($sandbox)
    if ([IO.Path]::GetDirectoryName($resolved) -ne [IO.Path]::GetTempPath().TrimEnd('\')) { throw 'Unexpected smoke cleanup directory' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
