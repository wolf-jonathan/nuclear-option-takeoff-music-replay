[CmdletBinding()]
param(
    [Alias('GamePath')][string]$GameDir,
    [string]$GitHubOwner = 'wolf-jonathan',
    [string]$Repository = 'nuclear-option-music-replay',
    [string]$Author = 'wolf-jonathan',
    [string]$GameVersion
)

$repo = Split-Path $PSScriptRoot -Parent
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

# Build locally: proprietary game assemblies must never be committed or uploaded.
$project = Join-Path $repo 'src\TakeoffMusicReplay.csproj'
[xml]$projectXml = Get-Content -LiteralPath $project -Raw
$version = [string]$projectXml.Project.PropertyGroup.Version
$buildArguments = @('build', $project, '-c', 'Release', '--nologo')
if ($GameDir) { $buildArguments += "-p:GameDir=$GameDir" }
& dotnet @buildArguments
if ($LASTEXITCODE -ne 0) { throw 'Build failed; no release package created.' }

$dll = Join-Path $repo 'src\bin\Release\net472\TakeoffMusicReplay.dll'
$assemblyVersion = [Reflection.AssemblyName]::GetAssemblyName($dll).Version
if ($assemblyVersion -ne [version]"$version.0") { throw 'Assembly and project versions disagree.' }
$dist = Join-Path $repo "artifacts\$version"
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$archive = Join-Path $dist 'TakeoffMusicReplay.zip'
# Explicit allowlist: no game DLLs, debug symbols, credentials, or local paths.
$files = @($dll, (Join-Path $repo 'README.md'),
    (Join-Path $repo 'LICENSE'), (Join-Path $repo 'CHANGELOG.md'))
Compress-Archive -LiteralPath $files -DestinationPath $archive -Force
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  TakeoffMusicReplay.zip" | Set-Content (Join-Path $dist 'SHA256SUMS.txt') -Encoding ascii

$repoUrl = "https://github.com/$GitHubOwner/$Repository"
$artifact = [ordered]@{
    fileName = 'TakeoffMusicReplay.zip'
    version = $version
    category = 'release'
    type = 'plugin'
    downloadUrl = "$repoUrl/releases/download/v$version/TakeoffMusicReplay.zip"
    hash = "sha256:$hash"
}
if ($GameVersion) {
    if ($GameVersion -notmatch '^\d+(\.\d+){1,3}$') { throw 'GameVersion must be a numeric game version, e.g. 0.34.2.' }
    $artifact.gameVersion = $GameVersion
}
$manifest = [ordered]@{
    id = 'TakeoffMusicReplay'
    displayName = 'Takeoff Music Replay'
    description = 'Play aircraft takeoff music once per aircraft life, including after respawning in the same frame.'
    tags = @('QoL', 'Audio')
    urls = @(@{ name = 'info'; url = $repoUrl })
    authors = @($Author)
    isClientOrServer = 'Client'
    githubOwner = $GitHubOwner
    githubRepoName = $Repository
    autoUpdateArtifacts = 'True'
    isAiAssisted = 'True'
    releaseTagPrefix = 'v'
    releaseAssetName = 'TakeoffMusicReplay.zip'
    artifacts = @($artifact)
}
$manifest | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $dist 'TakeoffMusicReplay.json') -Encoding utf8
Write-Host "Packaged version $version in $dist"
if (-not $GameVersion) {
    Write-Warning 'Manifest draft generated without gameVersion. Rerun with -GameVersion after verifying compatibility in game before submitting to NOMNOM.'
}

