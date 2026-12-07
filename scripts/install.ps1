[CmdletBinding(SupportsShouldProcess)]
param(
    [Alias('GamePath')][string]$GameDir
)

$repo = Split-Path $PSScriptRoot -Parent
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if (-not $GameDir) {
    $steamPath = Get-ItemPropertyValue 'HKCU:\Software\Valve\Steam' -Name SteamPath -ErrorAction SilentlyContinue
    if (-not $steamPath) {
        $steamPath = Join-Path ${env:ProgramFiles(x86)} 'Steam'
    }
    $libraries = @($steamPath)
    $libraryFile = Join-Path $steamPath 'steamapps\libraryfolders.vdf'
    if (Test-Path -LiteralPath $libraryFile) {
        foreach ($line in Get-Content -LiteralPath $libraryFile) {
            if ($line -match '"path"\s+"([^"]+)"') {
                $libraries += $Matches[1].Replace('\\', '\')
            }
        }
    }
    foreach ($library in $libraries | Select-Object -Unique) {
        $candidate = Join-Path $library 'steamapps\common\Nuclear Option'
        if (Test-Path -LiteralPath (Join-Path $candidate 'NuclearOption.exe')) {
            $GameDir = $candidate
            break
        }
    }
    if (-not $GameDir) {
        throw 'Nuclear Option was not found. Run again with -GameDir <game folder>.'
    }
}

$GameDir = (Resolve-Path -LiteralPath $GameDir).Path
foreach ($required in @('NuclearOption.exe', 'BepInEx\core\BepInEx.dll', 'BepInEx\core\0Harmony.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $GameDir $required) -PathType Leaf)) {
        throw "Missing $required. Select a Nuclear Option installation with BepInEx 5 installed."
    }
}
if (-not $WhatIfPreference -and (Get-Process -Name NuclearOption -ErrorAction SilentlyContinue)) {
    throw 'Close Nuclear Option before installing.'
}

$destination = Join-Path $GameDir 'BepInEx\plugins\TakeoffMusicReplay\TakeoffMusicReplay.dll'
if ($PSCmdlet.ShouldProcess($destination, 'Build Release and install Takeoff Music Replay (replace existing DLL)')) {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'Install the .NET SDK to build this plugin.'
    }
    & dotnet build (Join-Path $repo 'src\TakeoffMusicReplay.csproj') -c Release "-p:GameDir=$GameDir" --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Build failed; plugin was not installed.' }
    $source = Join-Path $repo 'src\bin\Release\net472\TakeoffMusicReplay.dll'
    New-Item -ItemType Directory -Path (Split-Path -Parent $destination) -Force | Out-Null
    Copy-Item -LiteralPath $source -Destination $destination -Force
    Write-Host "Installed: $destination"
}

