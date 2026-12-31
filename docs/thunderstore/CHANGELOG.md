# Changelog

Historical entries describe the build at the time. Current behavior is documented in the README.

## 0.5.0 (2026-12-31)

### Breaking changes

- **None:** existing worlds and settings remain compatible.

### Changes

- **Dedicated servers:** Open Waters now works on Valheim dedicated servers (Windows and Linux) and sends the world settings to every client when connecting. New dedicated worlds require `-owPreset`, `-owStartBiomeLimit`, `-owExcludeMountains` and `-owSmallStartIsland`; `StartIslandSizeScale` and custom tuning still come from the config.
- **Startup validation:** missing, duplicate, unknown or invalid server flags and config values stop startup with a clear log error instead of creating a mismatched world.

### Fixes

- **Fixed start-island biome limit validation:** unsupported `Max biomes` values above `2` in a settings file are now rejected.

## 0.4.0 (2026-12-11)

### Breaking changes

- **Existing worlds:** worlds created before this version are blocked and must be recreated, or stay on the previous Open Waters version. Back up old saves first.
- **Config file:** the old per-preset `[3 Low]` and `[4 Medium]` sections are gone. Optional overrides now live in `[3 Custom - Generation]` and `[4 Custom - Locations]`, and `UseCustomValues` in `[1 General]` turns them on. Old keys are ignored. To reset, close the game, delete `BepInEx/config/valheim.openwaters.cfg`, and launch once; the file is recreated with the new defaults and clears custom overrides.

### Changes

- **New High preset:** about 70% of vanilla land, denser than Medium and lighter than Vanilla. High uses fixed values in code and has no config section.
- **One base map for every preset:** Low, Medium and High now shape the same island layout, so a higher preset grows the same islands instead of generating a different world. Low therefore has more, smaller islands than in 0.3.0.
- **Preset names:** Few is now Low; the slider reads Low / Medium / High / Vanilla and the header is `Land amount`.
- **More accurate land:** Low, Medium and High now land close to 35%, 50% and 70% of vanilla land. The old manual land-power override is gone.
- **Clearer New World panel:** `Preview` moved to the top-right of the panel header, the mod toggle is now `Enabled`, and turning it off keeps the controls visible and the panel size stable.
- **Optional custom tuning:** turn on `UseCustomValues` to override individual generation or location values in the config. Leave a value empty to inherit the selected preset; Vanilla worlds ignore custom tuning.
- **Settings stay with the world:** a new world stores the values it was created with, so later config changes do not alter it. Hosts and clients receive the same values.
- **Clearer config:** comments next to each custom key explain what it changes, its range and the Low / Medium / High / Vanilla defaults.
- **Fresh screenshots:** Thunderstore now shows Vanilla, High, Medium and Low worlds, plus Small island and Remove mountains examples.
- **Better diagnostics:** generation, preview and network logs report the settings used by the world, making host/client problems easier to spot.
- **Locations on High:** High uses the same adjusted mountain-location limits as Medium, so caves, Hildir's cave and the Dragonqueen altar still spawn.

### Known issues

- **DiscoveryRadius 1.1.1 on Crossplay/PlayFab:** joining a hosted world can throw a host-side error before the world loads. Host with Crossplay off, update DiscoveryRadius when a fixed version is available, or disable it on the host.

## 0.3.0 (2026-12-03)

### Breaking changes

- **Existing worlds:** worlds from older Open Waters versions use an old settings format and are blocked with a message.
- **Config file:** section names and keys changed. Delete `BepInEx/config/valheim.openwaters.cfg` and start the game once to recreate it with the new defaults. Old custom tuning is not carried over.

### Changes

- **Fixed missing mountain locations:** a bug could stop frost caves, Hildir's cave, the Dragonqueen altar and mountain runestones from spawning. Lower altitude requirements now make them spawn reliably.
- **Location audit:** the generator log lists placed locations and warns when a key type is below its audit minimum.
- Few and Medium retuned: Few now targets 35% of vanilla land (up from 27%), Medium stays around 50%, and the island mix is more varied.
- **Few and Medium generation:** land reduction now shapes the terrain noise instead of lowering the finished terrain and compressing mountain peaks. High terrain stays close to vanilla height, mountain areas are wider, and this should reduce conflicts with other Valheim mechanics.
- **Starting island:** the spawn temple is placed on the detected starting island before other locations, so `Remove mountains`, `Max biomes` and the coastal biome limit apply where you spawn. Placement is deterministic for a seed, and nearby large islands stay excluded.
- **New `Small island` option:** start on a small, low island or a few islets, with the spawn temple placed there. `StartIslandSizeScale` controls how much of the seed-shaped outline becomes land; lower values leave more water and a thinner core, higher values fill the outline. The shape varies by seed (round, elongated or archipelagic); the choice is saved with the world.
- **Vanilla + Small island:** only the start area changes; the rest of the world keeps vanilla terrain and biomes.
- **Nexus Mods:** Open Waters is now available on Nexus Mods.
- **Settings:** old or damaged settings show a clear compatibility error instead of loading the world as vanilla.

## 0.2.1 (2026-11-27)

- World settings are now matched by a world UID instead of the seed, so worlds with the same seed keep separate settings. New worlds save it automatically.
- **Old worlds (0.2.1):** load the world once to get its UID from `BepInEx/LogOutput.log`, then add `uid=<id>` to `OpenWaters.worldSettings`. This applied to 0.2.1 only; newer builds require a new world.
- Steam Cloud worlds now keep `OpenWaters.worldSettings` in the cloud save folder, so the custom terrain travels with the world to another PC. Previously the settings file stayed on the original PC.
- Local worlds keep their settings in `worlds_local`. If Steam Cloud is unavailable or full, the settings fall back to local storage with a warning.
- New `LocalSidecarFallback` option lets a client use a manually copied settings file when the host's settings are unavailable. Leave it off for normal play.
- Hosted worlds work as before: when custom settings are used, every player needs the mod and clients receive the host's settings automatically.
- Updated the Thunderstore page and User Guide with hosted-world setup and settings-file upgrade steps.

## 0.2.0 (2026-11-23)

- Hosted worlds now share the host's generation settings with every client, so everyone explores the same islands.
- Clients without Open Waters can no longer join a world with custom settings; previously they generated different terrain.
- Joining a vanilla host now always uses vanilla terrain, even if you have custom settings saved locally.
- Clients with incompatible settings see a clear in-game message and are disconnected instead of silently generating a different world.

## 0.1.2 (2026-11-21)

- Updated the Thunderstore page with preview screenshots and example worlds.
- Documented that world settings are stored locally and are not synced through Steam Cloud.
- Documented how settings are matched by seed when joining a hosted world.

## 0.1.1 (2026-11-21)

- World settings are now frozen when the world is created, so changing the config later no longer changes existing worlds.
- World settings are stored in the local worlds folder.
- Loading a world with damaged or incompatible settings now shows an error instead of silently generating different terrain.
- Joining a hosted world now finds the matching settings by seed when the world name is not available.
- Mountains no longer count toward the starting-island biome limit.

## 0.1.0 (2026-11-19)

- First alpha release.
- Few and Medium island presets with configurable terrain tuning.
- Starting-island options: remove mountains and limit biomes.
- New World preview with Land and Biomes views.
- Per-world settings file (now `OpenWaters.worldSettings`).
- Manual per-world settings for unsupported multiplayer experiments.
