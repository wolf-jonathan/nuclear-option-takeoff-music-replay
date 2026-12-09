# Takeoff Music Replay 1.0.1 — preview

Requires BepInEx 5. Supported game version remains pending in-game verification.

- Plays takeoff themes once per aircraft life; respawning in the same frame allows playback again.
- Prevents landing bounces and later takeoffs in the same life from restarting the theme.
- Preserves takeoff conditions, music priorities, and fades.
- MIT licensed; developed with substantial AI assistance.

## Known limitations

- The first eligible takeoff consumes the music allowance, even if a higher-priority track or active crossfade blocks playback.
- Landing gear must be deployed for the game's takeoff music trigger.
- Gameplay audio, multiplayer, other music mods, and NOMM import require validation.

## Install

With BepInEx 5 installed, close the game and copy `TakeoffMusicReplay.dll` from the release ZIP into `BepInEx/plugins/TakeoffMusicReplay/`.

Compilation and packaging checks pass. Full in-game release validation remains pending.

