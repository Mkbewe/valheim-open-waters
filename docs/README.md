<p align="center">
  <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/assets/icons/logo-256.png" alt="Open Waters" width="160" />
</p>

# Open Waters

**Early alpha:** Open Waters is a **Valheim world generation mod** that creates more open ocean, fewer islands, and a more deliberate sailing experience for Valheim 1.0.x. Preview a world seed before creating it, then adjust the starting island.

Open Waters changes how Valheim generates its terrain, creating more open ocean and fewer islands. It works in **hosted worlds**, with settings synchronized from the host to every client. Dedicated-server support is planned for a future release.

[Read the full User Guide](https://github.com/Mkbewe/valheim-open-waters/blob/main/docs/USER_GUIDE.md) | [Report a problem](https://github.com/Mkbewe/valheim-open-waters/issues)

## What it changes

Open Waters is for players who want more open ocean, fewer islands, more sailing, and a more exploration-focused Valheim world.

- **More open ocean, fewer islands:** choose the `Few` or `Medium` island preset.
- **New-world preview:** compare land and biomes for a seed before creating the world.
- **Starting-island controls:** generate a small starting island or cluster, remove high mountains and limit the biomes on the starting island; the mod places the spawn temple there before vanilla generates locations.
- **Generated terrain:** the mod changes world generation instead of reshaping an existing world.
- **Per-world settings:** `OpenWaters.worldSettings` records the options and UID beside the world save, so the same seed can have different worlds.

Few removes more land than Medium. Both are relative to the same seed in vanilla, not the whole map.

## Preview examples

| Vanilla - land | Vanilla - biomes |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/vanila-generated-lands.png" alt="Vanilla land preview"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/vanila-generated-bioms.png" alt="Vanilla biome preview"> |
| Vanilla land distribution. | Vanilla biome distribution. |

| Medium - land | Medium - biomes |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/medium-lands.png" alt="Medium land preview"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/medium-bioms.png" alt="Medium biome preview"> |
| Medium preset; less land than vanilla. | Biome colours with the Medium preset. |

## Starting island options

| Few - vanilla biomes | Few - Remove mountains |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-vanila.png" alt="Few starting island with vanilla biomes"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-no-mountains.png" alt="Few starting island without high mountains"> |
| Starting island keeps its normal biomes. | High peaks on the starting island are suppressed. |

| Few - Max biomes: 1 | Few - Max biomes: 1, mountains kept |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-one-biome.png" alt="Few starting island with one biome"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-one-biom-with-mountains.png" alt="Few starting island with one biome and mountains"> |
| Counted biomes become Meadows. | Biome limit applies, but mountain peaks remain. |

## Generated world

| Few world map | Starting island close-up |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-game-map.png" alt="Few generated world map"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/few-game-map-zoom.png" alt="Few starting island close-up"> |
| Ocean-heavy world with fewer islands. | Close-up of the starting island. |

| Vanilla world | Few world | Medium world |
| --- | --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-vanila.png" alt="Generated vanilla Valheim world"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-few.png" alt="Generated Valheim world with the Few preset"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-medium.png" alt="Generated Valheim world with the Medium preset"> |
| Vanilla world generation. | More open ocean, fewer islands. | Medium islands, about half the vanilla land. |

## Installation

### Thunderstore / r2modman

1. Install **BepInExPack Valheim** if it is not already installed.
2. Install **Open Waters** from Thunderstore or r2modman.
3. Start the game through **Start modded**.

### Manual installation

1. Install BepInExPack Valheim.
2. Copy `OpenWaters.dll` to:
   ```text
   <VALHEIM_DIR>/BepInEx/plugins/OpenWaters/
   ```
3. Set the Open Waters options on the New World screen.

## Recommended mods

Open Waters creates long stretches of open ocean and fewer islands. Vanilla's map reveal radius is small, so sailing across an ocean-heavy world can leave large areas unexplored even when the coastline is already visible.

These optional mods increase the discovery radius and make sailing and map exploration less tedious:

- **[DiscoveryRadius](https://thunderstore.io/c/valheim/p/FixItFelix/DiscoveryRadius/)** - configurable discovery radius on land and at sea, with server-synced settings.
- **[ShipExploration](https://thunderstore.io/c/valheim/p/GemHunter1/ShipExploration/)** - increases map reveal while sailing; the multiplier depends on the ship type.

Neither mod is required by Open Waters. Check each mod's multiplayer requirements before installing it.

## Configuration

The config file is created at:

```text
BepInEx/config/valheim.openwaters.cfg
```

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

`LandFraction` is relative to vanilla land for the same seed, not a percentage of the world. Lower `FrequencyScale` creates larger islands; the other keys fine-tune land shape and density. The `[Generation]` keys are advanced terrain tuning for Few and Medium: `NoisePowerOverride` (`0` derives the exponent, higher values remove more land), `IslandMaskStrength` (regional land-density variation) and `IslandMaskScale` (size of those regions). Vanilla ignores them, except when `SmallStartIsland` is enabled — then Vanilla uses the global noise path and these keys can affect Vanilla worlds too.

The `[Few]` and `[Medium]` sections also tune mountain-location placement. These settings apply only to Few and Medium; Vanilla ignores them, but starting-island options still apply. Older `LandReductionMode`, `PeakProtection` and mountain-compression settings are no longer used.

`SmallStartIsland` replaces the noise near the world centre with a small island or cluster and places the spawn temple there. `StartIslandSizeScale` multiplies that island's size (`1.0` default, `0.5` halves it and `2.0` doubles it); it scales the island itself, not the modified area around it — the mod always replaces the noise within about 1000 m of the world centre. When this option is enabled, the whole starting region is forced to Meadows regardless of `Max biomes`, so the spawn temple always has a valid biome.

`DebugSelfTest` is a diagnostic switch; leave it off for normal play. `LocalSidecarFallback` lets a client use a manually copied settings file when the host does not provide compatible settings; leave it off for normal play.

## FAQ

### How do I get more open ocean and fewer islands in Valheim?

Install Open Waters, start a new world, and choose the `Few` or `Medium` island preset. The mod changes world generation; it does not reshape existing worlds.

### Can I preview a Valheim world before creating it?

Yes. The New World panel renders a land or biome preview for the current seed and settings.

### Does Open Waters work with existing worlds?

It is designed around new worlds. Worlds created with an older Open Waters version are not compatible with this build; back them up and create a new world.

### Does Open Waters work in multiplayer?

Yes, in **hosted worlds**. To make it work for everyone:

1. Install the **same Open Waters version** on the host and on every player.
2. Create the world on the host and set the island preset and starting-island options there. These settings are saved with the world.
3. Have everyone join normally. The host sends the world settings to each client during the connection handshake, so all players generate the same terrain. No manual file copying or config matching is needed in normal play.

Players without Open Waters cannot join a world that uses custom settings and will see the game's "wrong version" error. Dedicated servers are not supported yet.

### Is Open Waters compatible with other world-generation mods?

No compatibility is guaranteed. Avoid combining it with other mods that replace Valheim's world generation.

## Known limitations

**Open Waters changes world generation substantially.** Some locations may fail to place correctly, others may be much rarer than in vanilla, and the game can become considerably harder — for example, the starting island may be small with few nearby resources. Check the `[Loc]` lines in `BepInEx/LogOutput.log` before committing to a world.

- **Settings-file matching uses the world UID.** When joining a hosted world the client uses the settings received from the host. If those settings are unavailable, a manually copied settings file is matched by the world UID when `LocalSidecarFallback` is enabled. There is no seed fallback.
- **Worlds from older Open Waters versions are not compatible.** The settings file format and generator version must match this build; otherwise the world is blocked with a message. Back up old saves and create a new world.
- **Preview generation can briefly freeze the game.**
- **Starting-island detection is not perfect**, especially on Vanilla worlds with many islands close together. The biome limit covers the detected island, its coastal water and nearby small islets, but stops at other large islands. Parts of the starting island cut off by rivers can still become separate islands and are not modified. `Remove mountains` can also change river placement and therefore the starting island's shape, which can cause differences between the preview and the generated world.
- **Spawn alignment is best-effort.** If no valid spot for the spawn temple is found on the detected island, vanilla placement is kept and the starting-island options can affect a different island. Check `[Gen] StartTemple injection` in `BepInEx/LogOutput.log`.
- **Fewer and Medium worlds can reduce available resources.** Because land area is reduced relative to vanilla, the number of resource locations is also lower. On some seeds a location type can fail to generate entirely. This affects crypts, caves, runestones and other resource sites, not just scenery.
- **Boss and location placement is not fully reliable.** Boss altars usually spawn, but the generator places fewer of them than vanilla and 100% reliability cannot be guaranteed. The in-game log reports the result of location generation so a problematic seed can be identified.
- **The game can be much harder.** Fewer islands mean fewer resources and longer journeys. With `Max biomes: 1`, reaching a Black Forest may require building a raft, and finding boars to tame can be harder on a small starting island.
- **The starting island is the only island with biome limits.**

## Links

- [User Guide](https://github.com/Mkbewe/valheim-open-waters/blob/main/docs/USER_GUIDE.md)
- [Source code](https://github.com/Mkbewe/valheim-open-waters)
- [Issues and feedback](https://github.com/Mkbewe/valheim-open-waters/issues)
- [Changelog](https://github.com/Mkbewe/valheim-open-waters/blob/main/docs/CHANGELOG-STORE.md)

## AI disclosure

Developed with AI coding assistance (OpenCode) under the author's direction.

## License

MIT. Third-party credits are listed in [THIRD-PARTY-NOTICES.md](https://github.com/Mkbewe/valheim-open-waters/blob/main/THIRD-PARTY-NOTICES.md).
