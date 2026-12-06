<#
.SYNOPSIS
  Build Release, create the release zips, write SHA256SUMS.txt, copy to staging.
.PARAMETER GameDir
  SPT 4.1 install the client/Fika projects compile against (default from Directory.Build.props).
.PARAMETER Publish
  Also: require clean tree + CHANGELOG entry + unused tag, tag vX.Y.Z, push the tag, wait for the CI
  draft release, upload zips + SHA256SUMS.txt. Draft stays a draft: publish it by hand.
#>
param(
    [string]$GameDir,
    [switch]$Publish
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

# Version: single source = Directory.Build.props
[xml]$props = Get-Content (Join-Path $root 'Directory.Build.props')
$version = ($props.Project.PropertyGroup | Where-Object { $_.ModVersion } | Select-Object -First 1).ModVersion
if (-not $version) { throw 'ModVersion not found in Directory.Build.props' }
$tag = "v$version"
Write-Host "Version $version (tag $tag)"

# Build Release (no deploy: DeployToGame only fires for Debug)
$buildArgs = @('build', 'BackdoorBandit.sln', '-c', 'Release', '-nologo', '-v:q', '-clp:ErrorsOnly')
if ($GameDir) { $buildArgs += "-p:GameDir=$GameDir" }
& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed' }

$client = Join-Path $root 'src\BackdoorBandit.Client'
$fika   = Join-Path $root 'src\BackdoorBandit.Fika'
$server = Join-Path $root 'src\BackdoorBandit.Server'

# file list: zip entry (forward slashes, game-root layout) -> source path
$main = [ordered]@{}
$main["SPT_Runtime/user/mods/BackdoorBanditServer/BackdoorBanditServer.dll"] = Join-Path $server 'bin\Release\BackdoorBanditServer.dll'
$main["SPT_Runtime/user/mods/BackdoorBanditServer/bundles.json"] = Join-Path $server 'bundles.json'
foreach ($sub in 'config', 'db', 'bundles') {
    $base = Join-Path $server $sub
    Get-ChildItem $base -Recurse -File | ForEach-Object {
        $rel = $_.FullName.Substring($server.Length + 1).Replace('\', '/')
        $main["SPT_Runtime/user/mods/BackdoorBanditServer/$rel"] = $_.FullName
    }
}
$main["BepInEx/plugins/BackdoorBanditClient/DoorBreach.dll"] = Join-Path $client 'bin\Release\DoorBreach.dll'
Get-ChildItem (Join-Path $client 'audio') -File | ForEach-Object {
    $main["BepInEx/plugins/BackdoorBanditClient/audio/$($_.Name)"] = $_.FullName
}
$fikaZip = [ordered]@{}
$fikaZip["BepInEx/plugins/BackdoorBanditClient/DoorBreachFika.dll"] = Join-Path $fika 'bin\Release\DoorBreachFika.dll'

function New-ReleaseZip([string]$path, $entries) {
    foreach ($e in $entries.GetEnumerator()) {
        if (-not (Test-Path $e.Value)) { throw "Missing file for zip: $($e.Value)" }
    }
    if (Test-Path $path) { Remove-Item $path -Force }
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [System.IO.Compression.ZipFile]::Open($path, 'Create')
    try {
        foreach ($e in $entries.GetEnumerator()) {
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $e.Value, $e.Key, 'Optimal')
        }
    } finally { $zip.Dispose() }
}

$outDir = Join-Path $root 'bin\Release'
New-Item -ItemType Directory -Force $outDir | Out-Null
$zipMain = Join-Path $outDir "BackdoorBandit-4.1_$version.zip"
$zipFika = Join-Path $outDir "BackdoorBandit-4.1_FikaAddon_$version.zip"
New-ReleaseZip $zipMain $main
New-ReleaseZip $zipFika $fikaZip

$sums = foreach ($z in $zipMain, $zipFika) {
    "{0}  {1}" -f (Get-FileHash $z -Algorithm SHA256).Hash.ToLower(), (Split-Path $z -Leaf)
    "{0} ({1:N0} bytes)" -f $z, (Get-Item $z).Length | Write-Host
}
$sumsFile = Join-Path $outDir 'SHA256SUMS.txt'
$sums | Set-Content -Encoding ASCII $sumsFile

$staging = 'D:\Staging Area\BackdoorBandit'
if ($env:CI -ne 'true') {
    New-Item -ItemType Directory -Force $staging | Out-Null
    Copy-Item $zipMain, $zipFika, $sumsFile $staging -Force
    Write-Host "Staged to $staging"
}

if ($Publish) {
    if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { throw 'gh not found' }
    if (git status --porcelain) { throw 'Working tree not clean: commit first' }
    if (-not (Select-String -Path (Join-Path $root 'CHANGELOG.md') -Pattern "^## \[$([regex]::Escape($tag))\]" -Quiet)) {
        throw "CHANGELOG.md has no '## [$tag]' entry"
    }
    if (git tag --list $tag) { throw "Tag $tag already exists locally" }
    if (git ls-remote --tags origin $tag) { throw "Tag $tag already exists on origin" }
    git tag $tag
    git push origin $tag
    Write-Host "Waiting for CI draft release $tag ..."
    $found = $false
    for ($i = 0; $i -lt 40; $i++) {
        Start-Sleep -Seconds 6
        # PS 5.1 turns native stderr into a terminating error under 'Stop'; probe via cmd instead.
        cmd /c "gh release view $tag >nul 2>&1"
        if ($LASTEXITCODE -eq 0) { $found = $true; break }
    }
    if (-not $found) { throw "Draft release $tag did not appear: check the Actions run" }
    gh release upload $tag $zipMain $zipFika $sumsFile --clobber
    Write-Host "Draft $tag has the zips. Publish it by hand (or: gh release edit $tag --draft=false)."
}
