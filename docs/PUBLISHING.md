# Publishing

Public identity: `wolf-jonathan`. Intended repository: `wolf-jonathan/nuclear-option-music-replay`. If the repository name changes, pass `-Repository` to `scripts/package.ps1`.

## Prepare a release

1. Complete the [in-game testing guide](TESTING.md). Record the actual game version tested; compilation alone does not establish compatibility.
2. Keep the version in `src/TakeoffMusicReplay.csproj` and the `BepInPlugin` attribute in `src/Plugin.cs` identical. Update `CHANGELOG.md`.
3. Build the release, supplying the verified game version:

```powershell
.\scripts\package.ps1 -GameVersion '<tested game version>'
# Optional: -GameDir 'D:\SteamLibrary\steamapps\common\Nuclear Option'
```

The script creates `artifacts\<version>\TakeoffMusicReplay.zip`, `artifacts\<version>\SHA256SUMS.txt`, and `artifacts\<version>\TakeoffMusicReplay.json`. The ZIP contains only the plugin DLL, README, license, and changelog at its root. Do not add game assemblies, BepInEx libraries, or music assets.

## GitHub

Publish the source under the MIT license. Create a GitHub release tagged `v1.0.1` (or the corresponding new version). Upload `TakeoffMusicReplay.zip` as the first release asset; upload `SHA256SUMS.txt` afterward. The registry explicitly selects the ZIP by filename. Keep that filename constant across releases.

Release notes should describe behavior, the game/BepInEx versions actually tested, and any known limitations. Mark an unverified build as a prerelease rather than claiming gameplay verification. Do not submit its generated `release` artifact to the registry until verification is complete.

## NOMM listing

NOMM obtains its list from [NOMNOM](https://github.com/KopterBuzz/NOMNOM). Review the current [acceptance policy](https://github.com/KopterBuzz/NOMNOM#mod-submission-acceptance-policy) and [schema/submission instructions](https://github.com/KopterBuzz/NOMNOM/blob/main/Docs/SCHEMA.md) before submitting.

After publishing the release:

1. Verify the generated manifest's repository URL, download URL, game version, and archive SHA-256 against the published asset.
2. Fork NOMNOM and copy `artifacts\<version>\TakeoffMusicReplay.json` to `modManifests/TakeoffMusicReplay.json`.
3. Open a pull request against NOMNOM's `main` branch. Its validation and human review determine acceptance.

The generated manifest identifies this as a client plugin, enables release discovery, and declares `isAiAssisted: "True"`. The code and build workflow were created with substantial AI assistance. BepInEx is installed by NOMM; this plugin has no additional mod dependencies.

Before requesting inclusion, test importing the ZIP through NOMM's local-file installation, then launch the game and repeat the audio checks. Registry inclusion and compatibility with other music mods are not yet verified.


