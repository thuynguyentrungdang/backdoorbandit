# Changelog

## [v3.0.1]
- Fix: `breachingRoundOpensMetalDoors` config key now reaches the client (was ignored; metal doors never opened with breaching rounds when set).
- Fix: C4 `explosionStat` settings now reach the client (server previously serialized them as 0).
- Fix: config load failures are logged and patches are skipped on null config (previously the mod silently did nothing). Missing config lists default to empty with a warning.
- Fix: Semi-Pleb mode no longer throws when a hit has no weapon.
- Logging: one config summary line at startup, one line on first hit; per-hit log moved to Debug.
- Config is read once per game launch: after editing `config/config.json`, restart both the SPT server and the game.
- Not yet verified in a live raid. Please report issues.

## [v3.0.0]
- Updated for SPT 4.1 (built against 4.1.6 / current EFT client). Server mod requires SPT `~4.1.3` and WTT-ServerCommonLib `~3.0.0`.
- Client, Fika addon and server are now one repo / one solution; one version number for all three.
- Release layout: `SPT_Runtime/user/mods/BackdoorBanditServer` + `BepInEx/plugins/BackdoorBanditClient`. Fika addon ships as a separate zip (needs Fika; plugin now declares a hard dependency on `com.fika.core`).
- Removed the legacy TypeScript `DoorBreacher` server mod and unused json lists (superseded by the C# server mod and its `config/config.json`).
- Built against 4.1.6; not yet verified in a live 4.1.6 raid. Please report issues.
