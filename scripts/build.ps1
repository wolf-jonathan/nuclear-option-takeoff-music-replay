[CmdletBinding()]
param([Alias('GameDir')][string]$GamePath)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$arguments = @('build', (Join-Path $repo 'src\TakeoffMusicReplay.csproj'), '-c', 'Release', '--nologo')
if ($GamePath) { $arguments += "-p:GameDir=$GamePath" }
& dotnet @arguments
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
Write-Host "Built: $repo\src\bin\Release\net472\TakeoffMusicReplay.dll"
