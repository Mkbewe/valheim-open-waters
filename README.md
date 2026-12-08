<p align="center">
  <img src="https://raw.githubusercontent.com/Mkbewe/valheim-open-waters/main/assets/icons/logo-256.png" alt="Open Waters" width="160" />
</p>

# Open Waters

Valheim 1.0.x mod for BepInEx that adds more water, increases open ocean and reduces the number of islands by changing how the world's terrain is generated.

> **Alpha:** hosted worlds are supported; the host and every client need the same mod version when the host uses custom settings. Dedicated-server support is still planned, and settings or world compatibility may change between builds.

[![Release downloads](https://img.shields.io/github/downloads/Mkbewe/valheim-open-waters/total?style=flat-square&label=release%20downloads)](https://github.com/Mkbewe/valheim-open-waters/releases)

## Facts

- Version: `0.3.0`
- Plugin GUID: `valheim.openwaters`
- Assembly / namespace: `OpenWaters`
- Target: `netstandard2.1`
- Game: Valheim 1.0.x, BepInEx 5.4.x
- License: MIT
- Distribution: alpha; published on [Thunderstore](https://thunderstore.io/c/valheim/p/MkbewePP/OpenWaters/) and [Nexus Mods](https://www.nexusmods.com/valheim/mods/5104).

## Features

### Generation

- Island presets: `Low`, `Medium`, `High`, `Vanilla` (default).
- Low, Medium and High re-implement the vanilla noise stack and reduce land with a noise-power transform. The reduction fades out above the mountain band, so high terrain stays close to its vanilla height; Low removes more land than Medium, and High removes less than Medium.
- A slow island mask varies land density between regions, so some areas form large islands and others small islets. The noise-power reduction is blended back toward the original height above the mountain band, preserving high terrain and keeping mountain slopes natural.
- `Vanilla` changes nothing unless `Remove mountains`, `Max biomes` or `Small island` is set. With `Small island`, only the start area is replaced; the rest of the world keeps vanilla terrain and biomes.
- With `Low`, `Medium` and `High`, mountain locations are easier to place: the mod lowers altitude requirements for the Dragonqueen altar, frost caves, Hildir's cave and mountain runestones, and sets frost-cave spacing. The generator log lists placed counts and warns when an audited location type falls below its minimum.

### Starting island

- The starting island is detected from a height sample near the world centre. The mod places the spawn temple on that island before vanilla generates other locations, so the options below apply where the player actually starts.
- `Small island` (default off): start on a small, low island or a handful of islets instead of a big landmass, so you'll be sailing early for resources. Expect sandy beaches, occasional cliffs and a few ravines, shallow bays you can sail into, and open sea beyond — with a different island in every world. `StartIslandSizeScale` in the config controls how much of the seed-shaped outline becomes land (`1.0` default; lower values leave more water and a thinner core, higher values fill the outline). The starting region is Meadows regardless of `Max biomes`; land beyond it keeps its vanilla terrain and biomes.
- `Remove mountains` (default off): suppresses high peaks on the starting island; also active with Vanilla.
- `Max biomes` (default `Vanilla`): `1` turns the counted starting-island biomes into Meadows; `2` keeps native Meadows/BlackForest, keeps a safe spawn area and maps other counted biomes to Meadows/BlackForest. Mountains do not count toward the limit.

### New World UI and preview

- Enable toggle, island preset slider, starting-island section (`Small island`, `Remove mountains`, `Max biomes`), `Preview` toggle.
- `Generate preview` renders a map with `Land` / `Biomes` views, biome colours, separate swamp-water colour and a marker at the world centre.
- Preview work is split across frames; land and biome textures are cached in memory.
- New-world settings are saved as `OpenWaters.worldSettings` next to the world save (local or Steam Cloud). The file stores the preset and tuning snapshot and is matched by the world UID. It is immutable, so later config changes do not affect existing worlds. A settings file that cannot be read, has no matching UID, or uses an incompatible format or generator version blocks the load with a message. Hosted clients receive the settings from the host during the handshake.

### Hosted worlds

- The host sends its generation settings to each client in the `PeerInfo` handshake; clients generate the same world without copying settings files.
- Clients without Open Waters are rejected from a world that uses custom settings before they can generate terrain. They see the game's "wrong version" connection error.
- Clients with Open Waters get a specific in-game message and are disconnected if the server's settings or generator version are incompatible.
- A client with the mod joining a vanilla host plays a vanilla world and ignores its local settings file, so local settings cannot corrupt the host's world. `LocalSidecarFallback` can override this for a manually copied settings file.
- Setting `Enabled = false` keeps that client fully vanilla - it does not advertise the mod and does not apply server settings.

## Constraints

- Open Waters changes world generation substantially. Some locations may fail to place correctly, others may be much rarer than in vanilla, and the game can become considerably harder — for example, the starting island may be small with few nearby resources. Check the `[Loc]` lines in `BepInEx/LogOutput.log` before committing to a world.
- Hosted worlds synchronize their generation settings to clients during the handshake; every client needs the mod when the world uses custom settings. Steam Cloud worlds keep their settings file in the cloud save folder; local worlds keep it in `worlds_local`.
- Local settings files are matched by the world UID. A file that exists but cannot be read, has no matching UID, or uses an old format blocks the world with a message. Back up old saves and create a new world.
- `LocalSidecarFallback` is off by default; enabling it can change terrain on a vanilla host.
- Land reduction is derived from config on each generation; there is no calibration offset or disk cache. Only preview textures are cached.
- The starting island is the only island with biome limits; the general per-island biome limit is stored but not applied yet.
- Spawn alignment is best-effort: if no valid spot for the spawn temple is found on the detected island, vanilla placement is kept and the starting-island options can affect a different island. Check `[Gen] StartTemple injection` in `BepInEx/LogOutput.log`.

## Install

Install **Open Waters** from [Thunderstore](https://thunderstore.io/c/valheim/p/MkbewePP/OpenWaters/) or [Nexus Mods](https://www.nexusmods.com/valheim/mods/5104), or with r2modman/Vortex. For a manual install:

1. Install BepInExPack Valheim.
2. Copy `OpenWaters.dll` to `<VALHEIM_DIR>/BepInEx/plugins/OpenWaters/`.
3. Set the Open Waters options on the New World screen.

For Nexus/Vortex, install from the [Nexus page](https://www.nexusmods.com/valheim/mods/5104) or extract `OpenWaters-<version>-nexus.zip` into `<VALHEIM_DIR>` so `BepInEx/plugins/OpenWaters/OpenWaters.dll` is preserved.

Feedback and discussion: [Nexus posts](https://www.nexusmods.com/valheim/mods/5104?tab=posts) or [GitHub issues](https://github.com/Mkbewe/valheim-open-waters/issues).

## Build

The SDK is under `~/.dotnet`; the game directory is set in `Directory.Build.props` (override with `-p:ValheimDir=...`). A successful build copies the DLL to `BepInEx/plugins/OpenWaters/`:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" build OpenWaters.sln -c Debug
```

Use `-p:SkipPluginCopy=true` when the game is running and the DLL is locked.

To build a release package locally:

```powershell
npm run build:thunderstore
npm run build:nexus
```

`npm run build` is an alias for `build:thunderstore`.

Docs layout:

- `docs/nexus/` - Nexus description and generated changelog
- `docs/thunderstore/` - Thunderstore page and curated changelog
- `docs/images/` - shared screenshots

The Thunderstore package uses `docs/thunderstore/README.md` as its page. The repository `README.md` is for GitHub. The changelog shipped in the package comes from `docs/thunderstore/CHANGELOG.md`, which is written by hand in player-facing language; the generated `CHANGELOG.md` stays in the repository for GitHub Release notes. Add a section for the next version and commit it before running the release; the release script refuses to start without it.

The script validates the version in `manifest.json`, `package.json`, `package-lock.json` and `Plugin.cs`, checks the 256x256 icon, builds `Release`, and writes `release/MkbewePP-OpenWaters-<version>.zip`. The package contains the DLL, manifest, icon, README, changelog and license files. It deliberately excludes `valheim.openwaters.cfg` and `OpenWaters.worldSettings`.

The build scripts only build and package. Run the core tests separately:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" test tests/OpenWaters.Core.Tests/OpenWaters.Core.Tests.csproj --nologo
```

`npm run release` runs these tests first, before it creates the release branch.

To build only the Nexus/Vortex ZIP, run `npm run build:nexus`; the output is `release-nexus/OpenWaters-<version>-nexus.zip`.

For repeatable test packages use:

```powershell
npm run build:test
```

This writes a unique three-part test version. Above patch zero, the test patch is `patch * 1000 + counter` (base `0.1.2` gives `0.1.2001`, `0.1.2002`, ...). Patch zero has no thousands prefix, so its tests start at `101` and leave `0.2.1` through `0.2.100` for real releases (base `0.2.0` gives `0.2.101`, `0.2.102`, ...). No leading zeros are used because they are invalid SemVer.

The package is written to `release/test/MkbewePP-OpenWaters-<version>.zip`, then the original version files are restored. Three parts matter: r2modman rejects a fourth component and falls back to `0.0.0`, which would reuse the same cache entry. The counter lives in the gitignored `tooling/test-build-counter.txt` as `baseVersion:counter`; it resets automatically when the base version changes, so every release line starts at `101`/`1001`/`...`. A patch-zero block holds 899 builds (`101..999`) and higher blocks hold 999; the script throws when the block is full. Delete the counter file to start again manually. Test packages are for local multiplayer verification only — they are never published to Thunderstore.

## Releases

Release changelog, versions and both release ZIPs are built locally. Preview the next release:

```powershell
npm run release:dry
```

Run the release and confirm the proposed version:

```powershell
npm run release
# npm run release:patch
# npm run release:minor
# npm run release:major
```

The script requires a clean `main`, runs the core tests, creates `release/v<version>`, updates `package.json`, `package-lock.json`, `manifest.json`, `CHANGELOG.md`, `Plugin.cs` and README, builds the Thunderstore ZIP (`release/MkbewePP-OpenWaters-<version>.zip`) and the Nexus/Vortex ZIP (`release-nexus/OpenWaters-<version>-nexus.zip`), and creates one release commit. Both ZIPs are committed. It does not tag or push.

Push the release branch and merge the PR. After merge, run the `Publish Release` workflow manually from GitHub Actions; type `release` in the `confirm` input to continue. It creates the Git tag and GitHub Release, attaches both ZIPs, and publishes the Thunderstore ZIP to Thunderstore. CI does not build the mod or upload the Nexus package to Nexus Mods; upload `release-nexus/OpenWaters-<version>-nexus.zip` to the Nexus page manually. Thunderstore publishing requires the `TCLI_AUTH_TOKEN` repository secret.

If there is no previous `v*` tag, the first changelog includes the full history; create a baseline `v0.1.0` tag first. Do not edit `CHANGELOG.md` manually for new releases.

Platform docs are generated or validated from the curated sources:

- The player-facing `docs/thunderstore/CHANGELOG.md` is the source of truth for both stores. Add a `## <version> (YYYY-MM-DD)` section before releasing.
- `npm run docs:nexus` reformats that section into `docs/nexus/CHANGELOG.txt` and validates `docs/nexus/DESCRIPTION.bbcode`. It never reads the technical `CHANGELOG.md`.
- `npm run docs:nexus:check` verifies the generated changelog is up to date without writing it.
- `npm run docs:thunderstore` validates `docs/thunderstore/README.md` and `docs/thunderstore/CHANGELOG.md` (version section, links and images).
- `npm run docs:thunderstore:check` is the CI form of the Thunderstore check.
- The release script only validates both docs; run `docs:nexus` manually and commit the result before releasing.
- Paste `docs/nexus/CHANGELOG.txt` into the Nexus changelog entry and `docs/nexus/DESCRIPTION.bbcode` into the description source mode when the page changes.
- Published pages must not track `main`: `build-thunderstore.ps1` rewrites image URLs in the packaged `README.md` from `/main/docs/images/` to `/v<version>/docs/images/`. The curated `docs/thunderstore/README.md` keeps `/main/` so GitHub previews work before the tag exists.
- Before pasting `docs/nexus/DESCRIPTION.bbcode` into the Nexus description, replace `/main/docs/images/` with `/v<version>/docs/images/`. Images stay on GitHub; no gallery upload or API key is needed.
- Do not keep old image files for backwards compatibility. A short gap with missing images on the previously published page until the new release is live is expected.

## Configuration

`BepInEx/config/valheim.openwaters.cfg`:

| Section | Key | Default |
| --- | --- | --- |
| 1 General | `Enabled` | `true` |
| 1 General | `DebugSelfTest` | `false` |
| 1 General | `LocalSidecarFallback` | `false` |
| 2 Generation | `StartIslandSizeScale` | `1.0` |
| 2 Generation | `NoisePowerOverride` | `0` |
| 2 Generation | `IslandMaskStrength` | `0.20` |
| 2 Generation | `IslandMaskScale` | `0.7` |
| 3 Low | `LandFraction` | `0.35` |
| 3 Low | `FrequencyScale` | `0.70` |
| 3 Low | `DetailDamping` | `0.35` |
| 3 Low | `DragonqueenMinAltitude` | `80` |
| 3 Low | `MountainCaveMinAltitude` | `85` |
| 3 Low | `MountainCaveMinDistance` | `150` |
| 3 Low | `HildirCaveMinAltitude` | `150` |
| 3 Low | `MountainRunestoneMinAltitude` | `90` |
| 4 Medium | `LandFraction` | `0.50` |
| 4 Medium | `FrequencyScale` | `0.70` |
| 4 Medium | `DetailDamping` | `0.35` |
| 4 Medium | `DragonqueenMinAltitude` | `80` |
| 4 Medium | `MountainCaveMinAltitude` | `90` |
| 4 Medium | `MountainCaveMinDistance` | `150` |
| 4 Medium | `HildirCaveMinAltitude` | `150` |
| 4 Medium | `MountainRunestoneMinAltitude` | `90` |

`[3 Low]` replaces the old `[3 Few]` section. Old `[3 Few]` keys are ignored; delete the old config or recreate it to pick up the new section.

`LandFraction` is relative to vanilla land for the same seed, not a percentage of the world. Lower values mean less land; lower `FrequencyScale` means larger islands.

`High` uses fixed tuning in code and has no config section. The numeric target is `LandFraction = 0.70`, with its frequency, detail and mountain-location values held in the build.

- `NoisePowerOverride`: `0` = automatic; higher values remove more land.
- `IslandMaskStrength`: regional land-density variation.
- `IslandMaskScale`: region size; lower values make larger regions.
- `StartIslandSizeScale`: how much of the seed-shaped start-island outline becomes land (`1.0` default; lower values leave more water and a thinner core, higher values fill the outline). Only used with `Small island`.

`NoisePowerOverride`, `IslandMaskStrength` and `IslandMaskScale` only affect Low, Medium and High. Vanilla ignores them, even with `Small island`: only the start area changes, the rest stays vanilla.

`LandReductionMode`, `PeakProtection` and mountain-compression keys are no longer used.

## Development

Commit messages follow Conventional Commits: lowercase type/scope, subject starts lowercase, header max 72 characters, body bullets max 100 characters. Husky `commit-msg` enforces it. Run `npm install` once after cloning. Pull request titles are checked by `.github/workflows/pr-title-check.yml`.

Remaining work is tracked on the [Open Waters Board](https://github.com/users/Mkbewe/projects/6). Internal design notes and future plans live in [`design/`](design/).

## License

MIT - see [LICENSE](https://github.com/Mkbewe/valheim-open-waters/blob/main/LICENSE). Third-party credits and runtime dependencies are listed in [THIRD-PARTY-NOTICES.md](https://github.com/Mkbewe/valheim-open-waters/blob/main/THIRD-PARTY-NOTICES.md).
