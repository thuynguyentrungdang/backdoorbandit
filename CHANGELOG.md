# Changelog

## [v3.0.0]
- Updated for SPT 4.1 (built against 4.1.6 / current EFT client). Server mod requires SPT `~4.1.3` and WTT-ServerCommonLib `~3.0.0`.
- Client, Fika addon and server are now one repo / one solution; one version number for all three.
- Release layout: `SPT_Runtime/user/mods/BackdoorBanditServer` + `BepInEx/plugins/BackdoorBanditClient`. Fika addon ships as a separate zip (needs Fika; plugin now declares a hard dependency on `com.fika.core`).
- Removed the legacy TypeScript `DoorBreacher` server mod and unused json lists (superseded by the C# server mod and its `config/config.json`).
- Built against 4.1.6; not yet verified in a live 4.1.6 raid. Please report issues.
