# Testing

## Build checks

Run `scripts/build.ps1` from the repository root. Confirm compilation succeeds without warnings. Preview `scripts/install.ps1 -WhatIf` and confirm it selects the intended installation.

Run `dotnet run --project tests/TakeoffChecks` to verify the actual playback wrapper against game API stubs: first takeoff, landing bounce, same-theme respawn, null clip, and preserved playback arguments.

## In-game checks

Record the Nuclear Option version, BepInEx version, aircraft types, and results for each release candidate.

1. Install with the game closed. Launch through BepInEx and check `BepInEx/LogOutput.log` for `Takeoff music replay enabled.` and no patch errors.
2. Set audible music volume. Take off with landing gear deployed and confirm the aircraft's theme plays.
3. Land, wait for music to finish, then take off again in the same aircraft. Confirm its theme does not play again. Include a landing bounce with a brief airborne transition.
4. Respawn in the same aircraft type and confirm the first takeoff plays its theme again. Check another aircraft type, too.
5. Confirm menu and nuclear-event music behave normally. Higher-priority music and active crossfades may still block takeoff music.
6. Test a multiplayer session and any music-mod combinations claimed as supported. Record combinations separately.
7. Close the game, remove the plugin, and confirm normal playback behavior returns.

## Release checks

Run `scripts/package.ps1 -GameVersion '<tested game version>'`. Inspect the ZIP: it must contain only `TakeoffMusicReplay.dll`, `README.md`, `CHANGELOG.md`, and `LICENSE`. Check the manifest's archive hash against `SHA256SUMS.txt`.

Import the ZIP using NOMM's local-file installation and repeat playback checks. Confirm the plugin loads once and NOMM removes the installed plugin when uninstalled.

## Current validation

Compilation, PowerShell syntax, archive contents, checksum consistency, and installer preview have been checked. Audible gameplay, multiplayer, other music mods, and NOMM import remain unverified.

