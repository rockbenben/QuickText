#Requires -Version 7.4
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Guard', 'Publish')][string]$Phase,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*$')][string]$AppName,
    [Parameter(Mandatory)][ValidatePattern('^v(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$')][string]$Tag,
    [Parameter(Mandatory)][ValidatePattern('^[0-9a-f]{40}$')][string]$Commit,
    [Parameter(Mandatory)][string]$AssetDirectory,
    [ValidatePattern('^[1-9]\d*$')][string]$ReleaseId
)

$ErrorActionPreference = 'Stop'
$repo = $env:GITHUB_REPOSITORY
if ($repo -notmatch '^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$') { throw 'Expected GITHUB_REPOSITORY' }
$endpoint = "repos/$repo/releases"
$manifest = 'SHA256SUMS.txt'
$payloads = @(
    "$AppName-$Tag-setup.exe"
    "$AppName-$Tag-win-x64.zip"
    "$AppName-$Tag-win-x64-needs-dotnet10.zip"
    "$AppName-$Tag-win-arm64.zip"
    "$AppName-$Tag-win-arm64-needs-dotnet10.zip"
)
$files = $payloads + $manifest
$local = (Resolve-Path -LiteralPath $AssetDirectory).ProviderPath

function Read-GitHubJson {
    param([Parameter(ValueFromRemainingArguments)][string[]]$Arguments)

    $json = & gh api @Arguments
    if ($LASTEXITCODE) { throw "GitHub API failed: $($Arguments -join ' ')" }
    ConvertFrom-Json -InputObject ($json -join "`n") -NoEnumerate
}

function Assert-TagCommit {
    # A fully qualified ref resolves the peeled commit of an annotated tag.
    # Bare tags could collide with branches; tags/<tag> alone returns HTTP 422.
    $source = Read-GitHubJson "repos/$repo/commits/refs/tags/$Tag"
    if ($source.sha -cne $Commit) { throw "Tag $Tag no longer points to the verified commit $Commit" }
}

function Assert-ReleaseInventory([string]$Directory) {
    $items = @(Get-ChildItem -LiteralPath $Directory -Force)
    if ($items.Count -ne $files.Count -or
        ($items | Where-Object { $_.PSIsContainer -or $_.Attributes.HasFlag([IO.FileAttributes]::ReparsePoint) }) -or
        (Compare-Object $files @($items.Name) -CaseSensitive)) {
        throw "Unexpected release asset inventory in $Directory"
    }

    $rows = foreach ($name in $payloads) {
        $hash = (Get-FileHash -LiteralPath (Join-Path $Directory $name) -Algorithm SHA256).Hash.ToLowerInvariant()
        "$hash  $name"
    }
    $text = Get-Content -LiteralPath (Join-Path $Directory $manifest) -Raw
    if (!$text -or $text.Contains([char]13) -or !$text.EndsWith("`n") -or
        (Compare-Object $rows ($text.Substring(0, $text.Length - 1) -split "`n") -CaseSensitive)) {
        throw "Release manifest does not describe the packaged assets with LF line endings: $Directory"
    }
    Push-Location -LiteralPath $Directory
    try {
        & sha256sum --strict -c $manifest
        if ($LASTEXITCODE) { throw "GNU SHA-256 verification failed: $Directory" }
    } finally { Pop-Location }
}

Assert-ReleaseInventory $local
Assert-TagCommit

$candidate = [version]$Tag.Substring(1)
$preserveBody = $false
$pages = Read-GitHubJson "${endpoint}?per_page=100" --paginate --slurp
foreach ($page in $pages) {
    foreach ($release in $page) {
        if ($release.draft) {
            if ($release.tag_name -ceq $Tag -and -not [string]::IsNullOrWhiteSpace($release.body)) {
                $preserveBody = $true
            }
            continue
        }
        if ($release.tag_name -ceq $Tag) { throw "$Tag is already public; use a new version" }
        if (!$release.prerelease -and $release.tag_name -cmatch '^v\d+\.\d+\.\d+$' -and
            [version]$release.tag_name.Substring(1) -gt $candidate) {
            throw "A newer stable version is already public: $($release.tag_name)"
        }
    }
}
if ($Phase -eq 'Guard') {
    # A same-tag custom draft is the authoritative release note. Let the upload
    # action retain it instead of supplying a replacement or auto-generated notes.
    if ($env:GITHUB_OUTPUT) { "preserve_body=$($preserveBody.ToString().ToLowerInvariant())" >> $env:GITHUB_OUTPUT }
    return
}
if (!$ReleaseId) { throw 'Publish requires a verified upload release ID' }
$draft = Read-GitHubJson "$endpoint/$ReleaseId"
if ([string]$draft.id -cne $ReleaseId -or $draft.tag_name -cne $Tag -or
    $draft.draft -ne $true -or $draft.prerelease -ne $false) {
    throw "Expected the unpublished stable draft for $Tag"
}

$pages = Read-GitHubJson "$endpoint/$ReleaseId/assets?per_page=100" --paginate --slurp
$assets = @(foreach ($page in $pages) { $page })
if ($assets.Count -ne $files.Count -or (Compare-Object $files @($assets.name) -CaseSensitive)) {
    throw 'Draft asset inventory differs from the verified build'
}
foreach ($name in $files) {
    $asset = $assets | Where-Object name -CEQ $name
    $hash = (Get-FileHash -LiteralPath (Join-Path $local $name) -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($asset.state -cne 'uploaded' -or $asset.digest -cne "sha256:$hash") {
        throw "Draft asset differs from the verified build: $name"
    }
}

Assert-TagCommit
$published = Read-GitHubJson "$endpoint/$ReleaseId" --method PATCH -F draft=false -f make_latest=true
if ([string]$published.id -cne $ReleaseId -or $published.tag_name -cne $Tag -or $published.draft -ne $false) {
    throw "GitHub did not return the expected published release for $Tag"
}
$latest = Read-GitHubJson "$endpoint/latest"
if ([string]$latest.id -cne $ReleaseId -or $latest.tag_name -cne $Tag) { throw "Latest does not point to $Tag" }

$download = [IO.Directory]::CreateTempSubdirectory('wpf-release-download-').FullName
try {
    & gh release download $Tag --repo $repo --dir $download
    if ($LASTEXITCODE) { throw "Could not download published assets for $Tag" }
    Assert-ReleaseInventory $download
    foreach ($name in $files) {
        $publishedHash = (Get-FileHash -LiteralPath (Join-Path $download $name) -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($publishedHash -cne ($assets | Where-Object name -CEQ $name).digest.Substring(7)) {
            throw "Published asset differs from the verified draft: $name"
        }
    }
} finally {
    if ([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($download)) -ne [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath())) {
        throw 'Unexpected release download cleanup directory'
    }
    Remove-Item -LiteralPath $download -Recurse -Force
}
Write-Host "Published and verified $Tag (release $ReleaseId)"
