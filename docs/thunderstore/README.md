<p align="center">
  <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/assets/icons/logo-256.png" alt="Open Waters" width="160" />
</p>

# Open Waters

**Alpha:** Open Waters is a **Valheim world generation mod** that creates more water, more open ocean, fewer islands, and a more deliberate sailing experience for Valheim 1.0.x. Preview a world seed before creating it, then adjust the starting island.

Open Waters changes how Valheim generates its terrain, creating more water, more open ocean and fewer islands. It works in **hosted worlds and on dedicated servers**, with settings synchronized from the host or server to every client.

[Report a problem](https://github.com/Mkbewe/valheim-open-waters/issues)

## What it changes

Open Waters is for players who want more open ocean, fewer islands, more sailing, and a more exploration-focused Valheim world.

- **More open ocean, fewer islands, straighter routes:** choose the `Low` or `Medium` island preset; fewer landmasses mean less island-hopping and more direct sailing. `High` gives a denser world with more land.
- **New-world preview:** compare land and biomes for a seed before creating the world.
- **Starting-island controls:** generate a small starting island or cluster, remove high mountains and limit the biomes on the starting island; the mod places the spawn temple there before vanilla generates locations.
- **Per-world settings:** `OpenWaters.worldSettings` records the options and UID beside the world save, so the same seed can have different worlds.

Low removes more land than Medium; High removes less. All three are relative to the same seed in vanilla, not the whole map.

Vanilla often builds long, ribbon-like landmasses that force a long detour around a single coast. The reduced presets cut those ribbons into shorter islands, so there is less coastline to sail around.

## Controls and preview

<p align="center">
  <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/open-waters-0.4.0.gif" alt="Open Waters preview and starting-island controls" />
</p>

| Land preview | Biome preview |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/form-islands.png" alt="New World panel with a land preview"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/form-bioms.png" alt="New World panel with a biome preview"> |
| The `Preview` toggle shows land coverage for this seed. | Press **Biomes** to see biome colours and the island count. |

## Worlds preview

Generated worlds on the same seed show how the presets compare. Vanilla is the baseline; High keeps about 70% of vanilla land, Medium about half, and Low the least.

| Vanilla | High |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-vanilla-0.4.0.png" alt="Generated vanilla Valheim world"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-high-0.4.0.png" alt="Generated Valheim world with the High preset"> |
| The vanilla baseline. | Denser islands with about 70% of vanilla land. |

| Medium | Low |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-medium-0.4.0.png" alt="Generated Valheim world with the Medium preset"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-low-0.4.0.png" alt="Generated Valheim world with the Low preset"> |
| About half of vanilla land. | Fewer islands and the most open ocean. |

## Small island

The `Small island` option replaces the centre of the starting island with a compact island or a handful of islets. The spawn temple is placed there; land beyond the start region keeps the selected preset's terrain and biomes.

| Low - Small island | Low - Small island close-up |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-low-small-island-0.4.0.png" alt="Low world with a small starting island"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-low-small-island-zoom-0.4.0.png" alt="Low small starting island close-up"> |
| Compact spawn area with open water around it. | Spawn temple on the generated islets. |

## Remove mountains

`Remove mountains` suppresses high peaks on the starting island. It also works with the Vanilla preset, where only the start area changes.

| Vanilla preview | Remove mountains preview |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/preview-vanilla-0.4.0.png" alt="Vanilla preview with the starting island"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/preview-vanilla-remove-mountains-0.4.0.png" alt="Vanilla preview with mountains removed"> |
| The vanilla starting island. | The same seed with high peaks suppressed. |

| Vanilla - Remove mountains | Close-up |
| --- | --- |
| <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-vanilla-remove-mountains-0.4.0.png" alt="Generated Vanilla world with mountains removed"> | <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/docs/images/world-vanilla-remove-mountains-zoom-0.4.0.png" alt="Vanilla starting island with mountains removed close-up"> |
| Generated Vanilla world with mountains removed. | The flattened starting island from above. |

## Installation

### Thunderstore / r2modman

1. Install **BepInExPack Valheim** if it is not already installed.
2. Install **Open Waters** from Thunderstore or r2modman.
3. Start the game through **Start modded**.

### Nexus Mods / Vortex

Install **Open Waters** from [Nexus Mods](https://www.nexusmods.com/valheim/mods/5104) with Vortex, or extract the Nexus/Vortex ZIP into `<VALHEIM_DIR>` so `BepInEx/plugins/OpenWaters/OpenWaters.dll` is preserved.

### Manual installation

1. Install BepInExPack Valheim.
2. Copy `OpenWaters.dll` to:
   ```text
   <VALHEIM_DIR>/BepInEx/plugins/OpenWaters/
   ```
3. Set the Open Waters options on the New World screen.

## Dedicated servers

Open Waters runs on the Valheim dedicated server (`valheim_server.exe` on Windows and `valheim_server.x86_64` on Linux). The server has no New World screen or preview, so a new world is configured from the server command line. Clients only install the mod; they do not need matching flags or a copy of the settings file.

1. Install **BepInExPack Valheim** 5.4.x in the dedicated server folder and confirm that BepInEx loads by checking `BepInEx/LogOutput.log`.
2. Copy `OpenWaters.dll` to the server's `BepInEx/plugins/OpenWaters/` folder. Install the **same Open Waters version** on every player's client.
3. Add all four required flags to the server launch command when creating a new world:
   - `-owPreset Low|Medium|High|Vanilla`
   - `-owStartBiomeLimit 0|1|2`
   - `-owExcludeMountains true|false`
   - `-owSmallStartIsland true|false`

   Example Windows command:

   ```text
   valheim_server.exe -nographics -batchmode -name "My Server" -port 2456 -world "MyWorld" -owPreset Medium -owStartBiomeLimit 2 -owExcludeMountains false -owSmallStartIsland false -password "change-me" -public 0 -savedir "C:\valheim-server\ow_save"
   ```

   On Linux, use `./valheim_server.x86_64` with the same arguments and a Linux save path.

4. Optional: edit `BepInEx/config/valheim.openwaters.cfg` on the server for `StartIslandSizeScale` or custom tuning. `UseCustomValues = true` requires the `Low`, `Medium` or `High` preset; empty custom keys inherit the selected preset.
5. Start the server and check `BepInEx/LogOutput.log` for `dedicatedServer=True` and `Created dedicated server sidecar`.

Missing, duplicate, unknown or invalid `-ow*` flags, out-of-range config values and invalid custom overrides (with `UseCustomValues = true`) stop startup with a clear error in `BepInEx/LogOutput.log`. A failed startup leaves no playable world; fix the command line and start again.

Clients:

- When the world uses Open Waters, every client needs the same Open Waters version. The server sends the settings during the connection handshake.
- Clients without Open Waters are rejected before entering a world that uses Open Waters. They see Valheim's generic "incompatible version" error because an unmodded client has no Open Waters code for a custom message.
- Clients with an incompatible Open Waters settings or generator version see a clear message and are disconnected before entering the world.

## Recommended mods

Open Waters creates long stretches of open ocean and fewer islands. Vanilla's map reveal radius is small, so sailing across an ocean-heavy world can leave large areas unexplored even when the coastline is already visible.

These optional mods make sailing and map exploration less tedious:

- **[DiscoveryRadius](https://thunderstore.io/c/valheim/p/FixItFelix/DiscoveryRadius/)** - configurable discovery radius on land and at sea, with server-synced settings.
- **[ShipExploration](https://thunderstore.io/c/valheim/p/GemHunter1/ShipExploration/)** - increases map reveal while sailing; the multiplier depends on the ship type.
- **[VikingOarsmen](https://thunderstore.io/c/valheim/p/fabenejr/VikingOarsmen/)** - row your ship by hand with your crew: craft an oar, sit on a bench and shift gears with W/S; each rower adds thrust. Requires Jötunn and BepInEx, and works in multiplayer.

**DiscoveryRadius note:** version 1.1.1 can throw a host-side error on **Crossplay/PlayFab** when a client joins. Hosting over Steam with **Crossplay off** works. The problem is in DiscoveryRadius's bundled ServerSync library; update DiscoveryRadius when a fixed version is available, or disable it on the host.

None of these mods are required by Open Waters. Check each mod's multiplayer requirements before installing it.

## Configuration

The config file is created at:

```text
BepInEx/config/valheim.openwaters.cfg
```

To reset it, close the game, delete that file (in the r2modman profile folder, or in the Valheim folder for a manual install), and start the game once. The file is recreated with the current defaults and comments; this also clears your custom overrides. Old `[3 Low]` and `[4 Medium]` sections are ignored, so a reset is optional, but it gives you a clean file with the `[3 Custom - Generation]` and `[4 Custom - Locations]` keys.

| Section | Key | Default |
| --- | --- | --- |
| 1 General | `Enabled` | `true` |
| 1 General | `DebugSelfTest` | `false` |
| 1 General | `LocalSidecarFallback` | `false` |
| 1 General | `UseCustomValues` | `false` |
| 2 Generation | `StartIslandSizeScale` | `1.0` |

- `StartIslandSizeScale`: how much of the seed-shaped start-island outline becomes land (`1.0` default; lower values leave more water and a thinner core, higher values fill the outline). Only used with `Small island`.
- `UseCustomValues`: turns on the optional `[3 Custom - Generation]` and `[4 Custom - Locations]` overrides for new worlds. Every custom key is empty by default and inherits the selected preset; the generated cfg comments list each key, its range and preset defaults. Vanilla worlds ignore custom values.

Old `[3 Low]` and `[4 Medium]` sections are ignored; a config reset is optional. `LandReductionMode`, `PeakProtection` and mountain-compression keys are no longer used.

The `Small island` option starts you on a small, low island or a few islets instead of a large landmass, with the spawn temple placed there. You'll be sailing early for resources. Expect sandy beaches, occasional cliffs and a few ravines, shallow bays you can sail into, and open sea beyond — and a different island in every world. `StartIslandSizeScale` controls how much of the seed-shaped outline becomes land (`1.0` default; lower values leave more water and a thinner core, higher values fill the outline). The starting region is Meadows regardless of `Max biomes`; land beyond it keeps its vanilla terrain and biomes.

`DebugSelfTest` is a diagnostic switch; leave it off for normal play. `LocalSidecarFallback` lets a client use a manually copied settings file when the host does not provide compatible settings; leave it off for normal play.

## FAQ

### How do I get more open ocean and fewer islands in Valheim?

Install Open Waters, start a new world, and choose the `Low` or `Medium` island preset for more ocean, or `High` for a denser world. The mod changes world generation; it does not reshape existing worlds.

### Why are the islands shorter than in vanilla?

Vanilla keeps long, ribbon-like ridges above the waterline, so a single landmass can run for kilometres and force a long detour along its coast — unless you find a river to cut through, and you have to spot that first. Open Waters shapes the same terrain near sea level, so those long ridges break into separate, shorter islands with channels between them. You sail around less coastline and can often pass between islands instead of all the way around one.

There is no separate island-shape setting: the effect follows from the land amount you pick. `High` keeps more land and closes some of those channels again, while `Low` opens the most. Above the coastal lowlands the terrain fades back to its vanilla shape, so mountains and high ground are unchanged, and the seed still decides the overall layout, which the preview shows before you commit.

### Can I preview a Valheim world before creating it?

Yes. The New World panel renders a land or biome preview for the current seed and settings.

### Does Open Waters work with existing worlds?

It is designed around new worlds. Worlds created with an older Open Waters version are not compatible with this build; back them up and create a new world.

### Does Open Waters work in multiplayer?

Yes, in **hosted worlds** and on **dedicated servers**. To make it work for everyone:

1. Install the **same Open Waters version** on the host/server and on every player.
2. Create the world on the host or configure the new dedicated-server world with the required `-ow*` flags. These settings are saved with the world.
3. Have everyone join normally. The host or server sends the world settings to each client during the connection handshake, so all players generate the same terrain. No manual file copying or config matching is needed in normal play.

Players without Open Waters cannot join a world that uses Open Waters and see Valheim's generic "incompatible version" error. See [Dedicated servers](#dedicated-servers) for server setup and CLI flags.

### Is Open Waters compatible with other world-generation mods?

No compatibility is guaranteed. Avoid combining it with other mods that replace Valheim's world generation.

## Known limitations

**Open Waters changes world generation substantially.** Some locations may fail to place correctly, others may be much rarer than in vanilla, and the game can become considerably harder — for example, the starting island may be small with few nearby resources. Check the `[Loc]` lines in `BepInEx/LogOutput.log` before committing to a world.

- **Settings-file matching uses the world UID.** When joining a hosted world the client uses the settings received from the host. If those settings are unavailable, a manually copied settings file is matched by the world UID when `LocalSidecarFallback` is enabled. There is no seed fallback.
- **Worlds from older Open Waters versions are not compatible.** The settings file format and generator version must match this build; otherwise the world is blocked with a message. Back up old saves and create a new world, or stay on the previous Open Waters version.
- **Missing-mod clients see a generic error.** They are rejected before entering a world that uses Open Waters, but the unmodded client can only show Valheim's "incompatible version" message because it has no Open Waters code for a detailed error.
- **DiscoveryRadius 1.1.1 can throw a host-side error on a PlayFab/crossplay join.** Use Steam hosting with **Crossplay off**, update DiscoveryRadius when a fixed version is available, or disable it on the host. The failure is in DiscoveryRadius's bundled ServerSync library, not in Open Waters.
- **Preview generation can briefly freeze the game.**
- **The preview samples the height field, not the generated world.** It uses the same seed and settings, but it does not run the game's river carving, so rivers and some terrain details can differ from the world you create.
- **Starting-island detection is still heuristic**, especially on Vanilla worlds with many islands close together. The biome limit covers the detected island, its coastal water and nearby small islets, but stops at other large islands. Small pieces cut off by rivers are now absorbed when they touch the detected island; larger or more distant pieces can still be left out. `Remove mountains` can shift rivers and change the island's final shape.
- **Spawn alignment is best-effort.** If no valid spot for the spawn temple is found on the detected island, vanilla placement is kept and the starting-island options can affect a different island. Check `[Gen] StartTemple injection` in `BepInEx/LogOutput.log`.
- **Low, Medium and High worlds can reduce available resources.** Because land area is reduced relative to vanilla, the number of resource locations is also lower. On some seeds a location type can fail to generate entirely. This affects crypts, caves, runestones and other resource sites, not just scenery.
- **Boss and location placement is not fully reliable.** Boss altars usually spawn, but the generator places fewer of them than vanilla and 100% reliability cannot be guaranteed. The in-game log reports the result of location generation so a problematic seed can be identified.
- **The game can be much harder.** Fewer islands mean fewer resources and longer journeys. With `Max biomes: 1`, reaching a Black Forest may require building a raft, and finding boars to tame can be harder on a small starting island.
- **The starting island is the only island with biome limits.**

## Links

- [Nexus Mods](https://www.nexusmods.com/valheim/mods/5104)
- [Nexus posts and discussion](https://www.nexusmods.com/valheim/mods/5104?tab=posts)
- [Thunderstore](https://thunderstore.io/c/valheim/p/MkbewePP/OpenWaters/)
- [Source code](https://github.com/Mkbewe/valheim-open-waters)
- [Issues and feedback](https://github.com/Mkbewe/valheim-open-waters/issues)
- [Changelog](https://github.com/Mkbewe/valheim-open-waters/blob/main/docs/thunderstore/CHANGELOG.md)

## AI disclosure

Developed with AI coding assistance (OpenCode) under the author's direction.

## License

MIT. Third-party credits are listed in [THIRD-PARTY-NOTICES.md](https://github.com/Mkbewe/valheim-open-waters/blob/main/THIRD-PARTY-NOTICES.md).
