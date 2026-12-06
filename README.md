# BackdoorBandit

Breach doors, containers and car trunks in SPT 4.1 (Single Player Tushonka): shotguns, grenade launchers, melee and C4.

One solution, three projects, one version (`Directory.Build.props` → `ModVersion`):

| Project | What | Output |
|---|---|---|
| `src/BackdoorBandit.Server` | C# server mod (config, C4 item + hideout recipe via WTT-ServerCommonLib) | `SPT_Runtime/user/mods/BackdoorBanditServer` |
| `src/BackdoorBandit.Client` | BepInEx client plugin (`DoorBreach.dll`) | `BepInEx/plugins/BackdoorBanditClient` |
| `src/BackdoorBandit.Fika` | Fika sync addon (`DoorBreachFika.dll`), separate zip | `BepInEx/plugins/BackdoorBanditClient` |

Requires SPT 4.1.3+ and [WTT-ServerCommonLib](https://forge.sp-tushonka.com) 3.x. Config: `user/mods/BackdoorBanditServer/config/config.json`.

## Building
- Client/Fika compile against a local SPT 4.1 install (`-p:GameDir="F:\SPT_4.1 - Dev"`, default in `Directory.Build.props`). Server restores from NuGet.
- Debug builds deploy into the dev install (server: `$(SptServerDir)`, client: `$(GameDir)`); Release and CI never deploy.

## Cutting a release
1. Bump `ModVersion` in `Directory.Build.props`, add a `## [vX.Y.Z]` entry to `CHANGELOG.md`, commit.
2. `scripts/Build-Release.ps1` → zips + `SHA256SUMS.txt` in `bin/Release` (also copied to `D:\Staging Area\BackdoorBandit`).
3. `scripts/Build-Release.ps1 -Publish` → tags `vX.Y.Z`, pushes the tag; CI (`.github/workflows/release.yml`) creates a **draft** release (client/Fika can't be built on a runner); the script attaches the zips. Publish the draft by hand.
