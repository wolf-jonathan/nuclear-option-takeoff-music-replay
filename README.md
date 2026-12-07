# Takeoff Music Replay

BepInEx 5 plugin for Nuclear Option. Allows the aircraft's takeoff theme to play on every takeoff, including after respawning in the same aircraft type and after landing and taking off again.

Changes only the music call in `Aircraft.CheckRadarAlt` to allow replay. Keeps the game's local-player, landing-gear, disabled-aircraft, fade and music-priority rules. Higher-priority music or an active crossfade can still prevent playback. Normal game music volume applies.

## Install a release

Requires Nuclear Option and BepInEx 5. Download `TakeoffMusicReplay.zip` from this repository's GitHub Releases. Extract it and copy `TakeoffMusicReplay.dll` into the game's `BepInEx\plugins\TakeoffMusicReplay\` folder while the game is closed. No .NET SDK is needed to use a release.

Launch through BepInEx. Delete the plugin DLL to uninstall. A NOMM listing is planned; inclusion has not yet been confirmed.

## Build from source

Requires .NET SDK and an installed copy of Nuclear Option with BepInEx 5.

```powershell
dotnet build -c Release
# Optional custom installation path:
dotnet build -c Release '-p:GameDir=D:\SteamLibrary\steamapps\common\Nuclear Option'
```

## Install from source

On Windows, install BepInEx 5 and the .NET SDK, then close the game. From this project's folder, run:

```powershell
.\Install.ps1
```

The script finds Nuclear Option in Steam's libraries, builds the plugin, and installs or replaces its DLL. Run it again after each change. For a custom game location or an installation preview:

```powershell
.\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\Nuclear Option'
.\Install.ps1 -WhatIf
```

If PowerShell blocks scripts, use a one-process execution-policy override:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1
```

Alternatively, copy `bin\Release\net472\TakeoffMusicReplay.dll` into the game's `BepInEx\plugins\TakeoffMusicReplay\` folder. Launch through BepInEx. Remove that DLL to uninstall.

No game assemblies or music assets are included.

## Verify in game

1. Check `BepInEx\LogOutput.log` for `Takeoff music replay enabled.`
2. Take off with landing gear deployed and music volume audible.
3. Land, wait for the music to finish, then take off again in the same aircraft. Its theme should play again.
4. Respawn in the same aircraft type and repeat. Also check another aircraft type.
5. Confirm menu and nuclear-event music behave normally.

Future game updates may require rebuilding or updating the patch. Patch failure is logged and the plugin removes its patches.

Gameplay audio and NOMM import verification must be completed before the first stable release. Compatibility with other music mods has not been verified.

## Publishing and license

See [PUBLISHING.md](PUBLISHING.md) for release packaging and NOMNOM submission. Licensed under [MIT](LICENSE). Nuclear Option, its assemblies, and its music are not included and are not covered by this license.

Created with substantial AI assistance, including code generation and build preparation.
