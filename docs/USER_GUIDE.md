# Open Waters - User Guide

Open Waters is an alpha (0.2.1) world-generation mod for Valheim 1.0.x. It gives you more open ocean and fewer islands. It works in **hosted worlds**: the host sends its generation settings to every client during the handshake, so everyone generates the same world. Dedicated-server support is planned for a future release. See [Hosted worlds](#hosted-worlds).

## Requirements

- Valheim 1.0.x - this is the version the mod is tested on; older versions may work but are not verified
- BepInEx 5.4.x (BepInExPack Valheim)
- The mod installed on the host and every client of a hosted world that uses custom settings (the host synchronizes settings automatically)

## Installation

Install **Open Waters** from [Thunderstore](https://thunderstore.io/c/valheim/p/MkbewePP/OpenWaters/) or r2modman. For a manual install:

1. Install BepInExPack Valheim if you have not already.
2. Copy `OpenWaters.dll` into `<VALHEIM_DIR>/BepInEx/plugins/OpenWaters/`.
3. Start the game and create a new world from the New World screen.

For local builds, import the release ZIP through r2modman: **Settings -> Profile -> Import local mod**.

The plugin writes `BepInEx/config/valheim.openwaters.cfg` on first start. Advanced tuning lives there; the in-game panel is enough for normal use.

## The New World panel

The Open Waters section is added below the seed field. All controls apply to the **next world you create** - they cannot be edited on an existing world.

<p align="center">
  <img src="images/new-world.png" alt="Select World menu with the New button highlighted" width="760">
</p>

*Select **New** to open the Open Waters panel.*

| Open Waters off | Open Waters on | Preview enabled |
| --- | --- | --- |
| <img src="images/open-waters-closed.png" alt="Open Waters disabled" width="250"> | <img src="images/open-watres-opend.png" alt="Open Waters enabled" width="250"> | <img src="images/preview-opened-empty.png" alt="Preview window before generation" width="250"> |
| Panel collapsed; generation is vanilla. | Island and starting-island controls are shown. | Preview window is open but empty. |

### General

| Control | What it does |
| --- | --- |
| **Open Waters** | Master switch. Off = vanilla world generation, panel controls hidden. |
| **Number of islands** | `Few`, `Medium` (default: `Vanilla`). Few and Medium replace the terrain noise and reduce land relative to vanilla for the same seed. |

`Few` removes more land than `Medium`. Both are relative to the land of the same seed in vanilla, not percentages of the whole map.

Vanilla reference on the same seed:

| Land view | Biome view |
| --- | --- |
| <img src="images/vanila-generated-lands.png" alt="Vanilla land preview" width="380"> | <img src="images/vanila-generated-bioms.png" alt="Vanilla biome preview" width="380"> |
| Vanilla land/water preview. | Vanilla biome colours. |

### Starting Island

These options affect only the starting island; the rest of the world uses the selected island preset unchanged. The mod places the spawn temple on the detected island before vanilla generates locations, so the same island is used by the host and every client for a given seed and settings.

| Control | What it does |
| --- | --- |
| **Small starting island** | Shapes the noise near the world centre into a small island or a tight cluster of islets. Off by default. |
| **Remove mountains** | Suppresses high peaks on the starting island. Off by default. |
| **Max biomes** | Limits which biomes can appear on the starting island: `1`, `2` or `Vanilla` (no changes). |

Examples on the same seed with the **Few** preset:

| Max biomes: Vanilla | Remove mountains on |
| --- | --- |
| <img src="images/few-vanila.png" alt="Few with vanilla biome limit" width="300"> | <img src="images/few-no-mountains.png" alt="Few with mountains removed" width="300"> |
| Starting island keeps its vanilla biomes. | High peaks on the starting island are suppressed. |

| Max biomes: 1 | Max biomes: 1, mountains kept |
| --- | --- |
| <img src="images/few-one-biome.png" alt="Few with one biome" width="300"> | <img src="images/few-one-biom-with-mountains.png" alt="Few with one biome and mountains" width="300"> |
| All counted starting-island biomes become Meadows. | Biome limit is applied, but mountain peaks remain. |

### Preview

| Control | What it does |
| --- | --- |
| **Preview** | Shows the map preview window. |
| **Generate preview** | Renders a map of the current seed and settings. |
| **Land / Biomes** | Switches the preview between land/water and biome colours. |

## Starting-island options

Both options below apply **only** to the island containing the spawn point. They do not change other islands, which use the selected island preset.

### Remove mountains

High peaks on the starting island are compressed below the game's mountain threshold. Off by default because it changes the look of the start area.

### Max biomes

- `1`: the counted starting-island biomes become **Meadows only**.
- `2`: the starting island gets **two biomes - Meadows and BlackForest**. Native Meadows/BlackForest are kept; the area around spawn is always Meadows; other counted land biomes (Plains, Mistlands, Swamp, etc.) are mapped to Meadows or BlackForest.

When `Small starting island` is enabled, the whole starting region is forced to Meadows regardless of `Max biomes`, so the spawn temple always has a valid biome. `StartIslandSizeScale` in the config multiplies the generated island size: `1.0` is the default, `0.5` halves it and `2.0` doubles it. It scales the island itself, not the modified area around it — the mod always replaces the noise within about 1000 m of the world centre.
- `Vanilla`: no changes.

Mountains do **not count** toward the biome limit. They disappear only through `Remove mountains`, which works on the terrain height itself.

## Preview

The preview renders a map for the entered seed. Rendering is split across frames, but initial setup and island analysis can still freeze the game briefly. Previews are cached in memory.

The preview and the generated world use the same code. If the generator is cached and you change `Max biomes` or `Remove mountains`, the cache is invalidated and rebuilt, which can take a few seconds. A preview that fails shows "Preview failed - see log"; check `BepInEx/LogOutput.log`.

Biome colours: Meadows green, BlackForest dark green, Swamp olive, Mountain light grey, Plains yellow, Mistlands purple, AshLands red, Deep North pale blue. Swamp water is drawn with a separate muted colour. The orange marker is the spawn point.

Medium preset on the same seed:

| Land view | Biome view |
| --- | --- |
| <img src="images/medium-lands.png" alt="Medium land preview" width="300"> | <img src="images/medium-bioms.png" alt="Medium biome preview" width="300"> |
| Land/water view, `Biomes` button visible. | Biome colours, `Land` button visible. |

Generated **Few** world in game:

| World map | Starting island |
| --- | --- |
| <img src="images/few-game-map.png" alt="Few world map" width="380"> | <img src="images/few-game-map-zoom.png" alt="Few starting island close-up" width="380"> |
| Ocean-heavy world map. | Close-up of the starting island. |

## Settings per world

When you create a world, the current settings are saved in a plain-text file called `OpenWaters.worldSettings`, next to the world's save. For a local world, the path is:

`%USERPROFILE%\AppData\LocalLow\IronGate\Valheim\worlds_local\<world name>\OpenWaters.worldSettings`

This is where the world's local files (`.db`, `.fwl`, map caches) live. Local worlds keep the settings file here, in `worlds_local\<world>\`. Steam Cloud worlds keep it alongside their own save in `worlds\<world>\`, so it travels with the world. If cloud storage is unavailable or full, the settings file is written locally and a warning is logged.

If Valheim was started with a custom `-savedir`, use that save root instead of `%USERPROFILE%\AppData\LocalLow\IronGate\Valheim`. The file is read automatically when the world is loaded later - the New World form is not needed again. If no settings file is found at all, generation falls back to Vanilla. A file that exists but cannot be read, has no matching UID, or uses an incompatible version blocks the world with a message. When joining a hosted world the client uses the settings received from the host and ignores its local settings file; see [Hosted worlds](#hosted-worlds).

The settings file stores the generation snapshot. Changing the config later does not change an existing world.

If the file cannot be read, has no matching UID, or its format or generator version does not match this build, the world load is **blocked** with a popup.

### Upgrading from an older version

This build uses a new settings format. Worlds created with an older Open Waters version are blocked with a message; back them up and create a new world.

## Hosted worlds

Open Waters synchronizes generation settings between the host and the clients. Normally, you do not need to copy the settings file or match config files by hand.

1. Install the same Open Waters version on the host and on every client.
2. Create the world on the host and set its options on the New World screen. The settings file is written next to the world's own save, cloud or local.
3. Join the hosted world. During the handshake the host sends the world's generation settings to each client, and every client generates the same terrain.
4. The in-game panel cannot change settings on an existing world; create a new world to change its preset.

**Clients without Open Waters** cannot join a hosted world that uses custom settings. The host rejects them before they generate any terrain; they see the game's "wrong version" connection error.

**Clients with Open Waters** receive a specific in-game message and are disconnected when the host's settings are invalid or its generator version is unsupported. A client with the mod joining a vanilla host simply plays a vanilla world and ignores its own local settings file unless `LocalSidecarFallback` is enabled.

If the host's settings are not received, enable `LocalSidecarFallback` in `valheim.openwaters.cfg` and copy the host's `OpenWaters.worldSettings` into the matching world folder on the client (`worlds_local` or `worlds`). The client matches the file by the world UID from the vanilla handshake, not by seed.

Setting `Enabled = false` in `valheim.openwaters.cfg` keeps that client fully vanilla: it does not advertise the mod and does not apply server settings. Such a client cannot join a hosted world that requires Open Waters.

Dedicated-server support is not included in this release.

## Advanced configuration

The config file is created at:

`<VALHEIM_DIR>\BepInEx\config\valheim.openwaters.cfg`

In an r2modman/Thunderstore profile, look in that profile's `BepInEx\config` folder. The file is only created after the game has started once with the mod installed.

| Section | Key | Default |
| --- | --- | --- |
| General | `Enabled` | `true` |
| General | `DebugSelfTest` | `false` |
| General | `LocalSidecarFallback` | `false` |
| General | `SmallStartIsland` | `false` |
| General | `StartIslandSizeScale` | `1.0` |
| Generation | `NoisePowerOverride` | `0` |
| Generation | `IslandMaskStrength` | `0.20` |
| Generation | `IslandMaskScale` | `0.7` |
| Few | `LandFraction` | `0.35` |
| Few | `FrequencyScale` | `0.60` |
| Few | `DetailDamping` | `0.35` |
| Few | `DragonqueenMinAltitude` | `80` |
| Few | `MountainCaveMinAltitude` | `85` |
| Few | `MountainCaveMinDistance` | `150` |
| Few | `HildirCaveMinAltitude` | `150` |
| Few | `MountainRunestoneMinAltitude` | `90` |
| Medium | `LandFraction` | `0.50` |
| Medium | `FrequencyScale` | `0.70` |
| Medium | `DetailDamping` | `0.35` |
| Medium | `DragonqueenMinAltitude` | `80` |
| Medium | `MountainCaveMinAltitude` | `90` |
| Medium | `MountainCaveMinDistance` | `150` |
| Medium | `HildirCaveMinAltitude` | `150` |
| Medium | `MountainRunestoneMinAltitude` | `90` |

Lower `FrequencyScale` makes larger islands. `LandFraction` is relative to vanilla land for the same seed. The other keys fine-tune land shape and density.

The `[Generation]` keys are advanced terrain tuning for Few and Medium; Vanilla ignores them, except when `SmallStartIsland` is enabled — then Vanilla uses the global noise path and these keys can affect Vanilla worlds too. `NoisePowerOverride` replaces the exponent derived from `LandFraction` (`0` derives it; values between 0 and 1 are treated as 0, and higher values remove more land). `IslandMaskStrength` controls how strongly the slow mask varies land density between regions, and `IslandMaskScale` controls the size of those regions (lower values make larger regions). They stay in `[Generation]` because they change the noise stack directly, not because they are unused.

The `[Few]` and `[Medium]` sections also tune mountain-location placement. These settings apply only to Few and Medium; Vanilla ignores them, but starting-island options still apply. Older `LandReductionMode`, `PeakProtection` and mountain-compression keys are no longer used.

`DebugSelfTest` is a diagnostic switch: with it enabled, the mod runs a short set of world-settings checks at startup and adds the detailed mountain-height counts to the generator log. Leave it off for normal play. The location audit in `BepInEx/LogOutput.log` is always active.

`LocalSidecarFallback` lets the client use a manually copied settings file when the host does not provide compatible settings. Leave it off for normal play: on a vanilla host, a local settings file can change the terrain and desync the client.

## Known limitations (alpha)

**Open Waters changes world generation substantially.** Some locations may fail to place correctly, others may be much rarer than in vanilla, and the game can become considerably harder — for example, the starting island may be small with few nearby resources. Check the `[Loc]` lines in `BepInEx/LogOutput.log` before committing to a world.

- **Settings-file matching uses the world UID.** When joining a hosted world the client uses the settings received from the host. If those settings are unavailable, a manually copied settings file is matched by the world UID when `LocalSidecarFallback` is enabled. There is no seed fallback.
- **Worlds from older Open Waters versions are not compatible.** The settings file format and generator version must match this build; otherwise the world is blocked with a message. Back up old saves and create a new world.
- **Only the starting island has biome limits.** The general per-island biome limit is stored but not applied yet.
- **Land reduction is not cached.** There is no calibration offset or disk cache; land reduction is derived from the config on each generation. Only preview textures are cached.
- **Preview generation can freeze the game.** Windows may report that the application is not responding. Click **Wait**; in most cases the preview finishes successfully.
- **Spawn alignment is best-effort.** If no valid spot for the spawn temple is found on the detected island, vanilla placement is kept and the starting-island options can affect a different island. Check `[Gen] StartTemple injection` in `BepInEx/LogOutput.log`.
- **Starting-island detection is not perfect**, especially on Vanilla worlds with many islands close together. The biome limit covers the detected island, its coastal water and nearby small islets, but stops at other large islands. Parts of the starting island cut off by rivers can still become separate islands and are not modified. `Remove mountains` can also change river placement and therefore the starting island's shape, which can cause differences between the preview and the generated world.
- **Fewer and Medium worlds can reduce available resources.** Because land area is reduced relative to vanilla, the number of resource locations is also lower. On some seeds a location type can fail to generate entirely. This affects crypts, caves, runestones and other resource sites, not just scenery.
- **Boss and location placement is not fully reliable.** Boss altars usually spawn, but the generator places fewer of them than vanilla. `[Loc] Locations` and `[Loc] BELOW MINIMUM` in `BepInEx/LogOutput.log` show the result for each seed.
- **The game is harder and slower with fewer islands.** Fewer islands mean fewer resources and longer journeys. With `Max biomes: 1`, reaching a Black Forest may require building a raft, and finding boars to tame can be harder on a small starting island.

## Reporting a problem

Include all of the following:

- the **seed** and world name,
- preset and starting-island settings,
- what you expected and what you got,
- a screenshot or map excerpt,
- `BepInEx/LogOutput.log` (and `%LOCALAPPDATA%/IronGate/Valheim/Player.log` if the game crashed).

The log line `[Gen] Noise frequency: ...` contains the preset and land counts. `[Loc] Locations` lists placed locations, and `[Preview] ... biomes=...` gives the biome breakdown. Together they make reports reproducible.
