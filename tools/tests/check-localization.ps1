#Requires -Version 7.4
# Supplement the Core satellite tests with nonempty values and translated README structure.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$resources = Join-Path $root 'src/QuickText.Core/Localization'
function Read-ResourceKeys([string]$Path) {
    $xml = [xml](Get-Content -LiteralPath $Path -Raw)
    $seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($item in $xml.root.data) {
        if (-not $seen.Add($item.name)) { throw "Duplicate key $($item.name) in $Path" }
        if ([string]::IsNullOrWhiteSpace($item.value) -or $item.value -ceq $item.name) {
            throw "Missing translation for $($item.name) in $Path"
        }
    }
    return ,$seen
}

$neutral = Read-ResourceKeys (Join-Path $resources 'Strings.resx')
$satellites = Get-ChildItem -LiteralPath $resources -Filter 'Strings.*.resx'
foreach ($file in $satellites) {
    $keys = Read-ResourceKeys $file.FullName
    if (-not $neutral.SetEquals($keys)) { throw "Resource keys differ in $($file.Name)" }
}

function Get-HeadingLevels([string]$Path) {
    $fenced = $false
    foreach ($line in Get-Content -LiteralPath $Path) {
        if ($line -match '^\s*(~~~|```)') { $fenced = -not $fenced }
        if (-not $fenced -and $line -match '^(#{1,6})\s') { $Matches[1].Length }
    }
}

$levels = (Get-HeadingLevels (Join-Path $root 'README.md')) -join ','
$translations = @(Get-Item (Join-Path $root 'README.zh.md')) +
    @(Get-ChildItem -LiteralPath (Join-Path $root 'docs/i18n') -Filter 'README.*.md')
foreach ($file in $translations) {
    if (((Get-HeadingLevels $file.FullName) -join ',') -ne $levels) {
        throw "README heading levels differ in $($file.Name)"
    }
}
Write-Output "Checked $($neutral.Count) keys in $($satellites.Count + 1) resource files and $($translations.Count + 1) README files."
