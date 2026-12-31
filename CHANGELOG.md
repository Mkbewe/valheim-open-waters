# Changelog

## [0.5.0](https://github.com/Mkbewe/valheim-open-waters/compare/v0.4.0...v0.5.0) (2026-12-31)

### Features

* **112:** load plugin on dedicated servers ([#115](https://github.com/Mkbewe/valheim-open-waters/issues/115)) ([bd187bc](https://github.com/Mkbewe/valheim-open-waters/commit/bd187bc2da488ea10c02ec948c1d6d7c8bd628b7))

  - allow Open Waters to run on Valheim dedicated servers as well as the game client
  - skip client-only UI and error popups on the server so startup stays clean
  - keep the existing client behavior unchanged
* **114:** create dedicated-server worlds from CLI and config ([#117](https://github.com/Mkbewe/valheim-open-waters/issues/117)) ([a698eb6](https://github.com/Mkbewe/valheim-open-waters/commit/a698eb6e7baf5ba55bf161880bda64a9cd551f0b))

  - New server worlds read required -ow* arguments and custom config instead of the world UI.
  - Invalid or missing settings stop startup with a clear error; existing worlds load their
    saved settings and ignore CLI or config changes.
  - StartBiomeLimit value 3 is rejected when reading world settings.

### Documentation

* **113:** document dedicated-server setup and update changelogs ([#118](https://github.com/Mkbewe/valheim-open-waters/issues/118)) ([6c7b0d6](https://github.com/Mkbewe/valheim-open-waters/commit/6c7b0d65de4396ce909ed510c1630d05a054ca44))

  - Update the 0.5.0 changelogs and note there are no breaking changes
  - Recommend VikingOarsmen for sailing

## [0.4.0](https://github.com/Mkbewe/valheim-open-waters/compare/v0.3.0...v0.4.0) (2026-12-11)

### Features

* **100:** make small island shores less geometric ([#101](https://github.com/Mkbewe/valheim-open-waters/issues/101)) ([4879e4c](https://github.com/Mkbewe/valheim-open-waters/commit/4879e4c5f987e4ad8803ae227e7653d829506dd7))

  - Small island shores gain small bays and promontories instead of a straight edge.
  - Irregular coastlines do not recreate the scatter of tiny islets.
  - Beaches, waves, cliffs and shallow coastal water stay as they are.
* **103:** move Preview above the title bar ([#108](https://github.com/Mkbewe/valheim-open-waters/issues/108)) ([19203fc](https://github.com/Mkbewe/valheim-open-waters/commit/19203fc4e476b60a80fee26e9a77902ac9866c67))

  - Move Preview to the top-right of the New World panel and label the mod
    toggle Enabled.
  - Keep the panel and all rows visible when Open Waters is disabled; only
    controls that need the mod become non-interactable.
  - Keep the panel height stable and leave the Cancel/Done spacing unchanged.
  - Hide the preview window while the mod is disabled and restore it when the
    mod is re-enabled.
  - Replace the old New World options block with a preview GIF and refreshed
    land and biome screenshots.
  - Update the Thunderstore README and 0.4.0 changelog.
  - Explain how to reset `valheim.openwaters.cfg`.
  - Document the DiscoveryRadius 1.1.1 PlayFab/crossplay issue and workarounds.
* **69:** add a High islands preset and rename Few to Low ([#106](https://github.com/Mkbewe/valheim-open-waters/issues/106)) ([e2ad413](https://github.com/Mkbewe/valheim-open-waters/commit/e2ad413b79a9a93e71b1ed27cd3a3a6de82b5a18))

  - Add High: about 70% of vanilla land, denser than Medium and lighter than Vanilla.
  - Retune Low and Medium so they generate close to their advertised 35% and 50%.
  - Bump the settings and generator versions to 3.
  - All presets share one base map: higher presets grow the same islands instead of reshaping them.
* **93:** add optional custom tuning overrides ([#107](https://github.com/Mkbewe/valheim-open-waters/issues/107)) ([bd0cb9c](https://github.com/Mkbewe/valheim-open-waters/commit/bd0cb9c06b78a4dfb58558b6a4233ba82b120572))

  - Add optional `[3 Custom - Generation]` and `[4 Custom - Locations]` overrides;
    an empty key inherits the selected preset.
  - Apply overrides only when `UseCustomValues` is on; Vanilla worlds ignore them
    and keep untouched terrain.
  - Bring Low, Medium and High land shares closer to their targets.
  - Store one effective settings set in the sidecar and sync it between host and
    clients.
  - Refresh the Thunderstore screenshots and document the current config keys and
    release checklist.
  - Replace deleted screenshot references with the 0.4.0 images.
  - Document the current config keys, custom overrides and config reset.
  - Regenerate the Nexus changelog.

### Bug Fixes

* **98:** pin published image URLs to the release tag ([#99](https://github.com/Mkbewe/valheim-open-waters/issues/99)) ([9e7b75e](https://github.com/Mkbewe/valheim-open-waters/commit/9e7b75e1ba364a4d83f3a402a10f29c0a59510ee))

  - Published README uses its release tag, so later image renames cannot break its screenshots.
  - Nexus description keeps GitHub images; the release tag is substituted before pasting it.
  - README documents the rule and that old screenshots are not kept for compatibility.

### Documentation

* align the 0.4.0 release documentation ([#109](https://github.com/Mkbewe/valheim-open-waters/issues/109)) ([62d4cb6](https://github.com/Mkbewe/valheim-open-waters/commit/62d4cb60eb1aba189a0e594bf72a43796df21799))

  - Update the main README UI, config, calibration and compatibility notes.
  - Point Nexus images at v0.4.0 and add the land and biome preview screenshots.
  - Clarify that existing worlds can stay on the previous version.
  - Set the 0.4.0 changelog date to 2026-12-11 and regenerate the Nexus changelog.
* split platform docs and automate the Nexus changelog ([#96](https://github.com/Mkbewe/valheim-open-waters/issues/96)) ([d81e980](https://github.com/Mkbewe/valheim-open-waters/commit/d81e9802ee576a1271945db88f9ae9b8be219b35))

  * docs: split platform docs and automate the Nexus changelog

  - Keep Nexus and Thunderstore pages in separate docs folders.
  - Generate the Nexus changelog from the player-facing Thunderstore changelog.
  - Check the Nexus description and Thunderstore page before release.
  - Catch broken images, links and formatting in both platform docs.
  - Link the README, Nexus page and Thunderstore page to each other.
  - Use the shorter alpha wording across the current docs.
  - Mention more water and straighter sailing routes so players can find the mod.

  * docs: document commit message limits

  * docs: clarify commit requests are message-only

  - Explain that asking for a commit means the commit message, not running git commit.
  - Require an explicit "run git commit" instruction before any commit is made.

## [0.3.0](https://github.com/Mkbewe/valheim-open-waters/compare/v0.2.1...v0.3.0) (2026-12-03)

### Features

* **44:** add small starting island option ([#86](https://github.com/Mkbewe/valheim-open-waters/issues/86)) ([ca55c78](https://github.com/Mkbewe/valheim-open-waters/commit/ca55c78d2e7fe2f3adf288b96a8f39441ac16850))

  - Add a Small starting island toggle next to Remove mountains.
  - Add StartIslandSizeScale config (0.5-2.0, default 1.0) to scale the island.
  - Replace the height field near the centre with a small island or cluster within about 1000 m.
  - Place StartTemple on the generated island before vanilla generates locations.
  - Force the start region to Meadows so the spawn always has a valid biome.
  - Store the option and size scale in the sidecar and preview cache key.
  - Make Vanilla use the global noise path when the option is on.
  - Document that advanced Generation keys can affect Vanilla with this option on.
  - Add tests for island height, size scale bounds and the forced Meadows rule.
* **49:** align spawn with starting island ([#83](https://github.com/Mkbewe/valheim-open-waters/issues/83)) ([790a199](https://github.com/Mkbewe/valheim-open-waters/commit/790a199a631d24d5a11d8ab5384a0d9f4c2bcb81))

  - Place the spawn temple on the selected island before vanilla generates locations.
  - Apply starting-island biome and height options where the player actually spawns.
  - Validate temple candidates with biome, altitude, slope, forest and zone rules.
  - Verify the spawn point deterministically for the host and every client.
  - Log location-generation RNG state and spawn alignment for debugging.
  - Keep existing worlds and their spawn points unchanged.
* **61:** rework land reduction and world compatibility ([#81](https://github.com/Mkbewe/valheim-open-waters/issues/81)) ([8c04f88](https://github.com/Mkbewe/valheim-open-waters/commit/8c04f8870d92266799627a032ec486589043f754))

  - Few now keeps about 35% of vanilla land and Medium about 50%, tuned per preset.
  - Mountain ranges widen as land reduction fades out above the mountain band.
  - Frost caves, Hildir's cave, Dragonqueen altar and runestones need lower altitude.
  - The log lists generated locations and warns when an audited type is below its minimum.
  - Old or damaged world settings now show a clear error instead of silently going vanilla.
  - Compatible settings win when several files share a UID; migrate saves only after validation.
* **preview:** show land share beside island count ([#82](https://github.com/Mkbewe/valheim-open-waters/issues/82)) ([5964172](https://github.com/Mkbewe/valheim-open-waters/commit/5964172c1f5f23b3009029efafbb029c1c33cb76))

  * feat(preview): show land share beside island count

  - Show world land coverage and the share relative to vanilla in the preview title
  - Log the vanilla-relative land share for preview generation

  * fix(preview): display land percentages correctly

  - Show land coverage and the vanilla-relative share as percentages in the preview title.

### Bug Fixes

* **48:** stop coastal biome leaks ([#84](https://github.com/Mkbewe/valheim-open-waters/issues/84)) ([c633799](https://github.com/Mkbewe/valheim-open-waters/commit/c633799bf92cf4bfa2c17570486dd225b9659aa0))

  - Extend the starting-island biome region to shallow water and nearby small islets.
  - Keep nearby large islands excluded so biome limits do not spread across the world.
  - Override mountain and northern biomes inside the region while leaving ocean unchanged.
  - Log region size and radius so a seed can be verified from the generator log.
* **start-island:** gentle shores, fewer offshore waves, no visible ring ([#88](https://github.com/Mkbewe/valheim-open-waters/issues/88)) ([47c8826](https://github.com/Mkbewe/valheim-open-waters/commit/47c8826a03d23f719f9eeee0f6eeb72b22fccc36))

  - Gentle beaches replace the steep cliffs that ran along most shores.
  - Bays and coastal water stay shallow Meadows water, with wave lines on the map near the shore.
  - Waves fade out offshore instead of covering the whole area around the island.
  - The island blends into the open sea with no visible ring or cut in the seabed.
  - No scatter of tiny islets, and each world gets a different coastline.
  - The island stays low, with a few ravines and occasional cliffs.
  - The README and Thunderstore page now describe the current island.
* vary the island and keep the world vanilla ([#89](https://github.com/Mkbewe/valheim-open-waters/issues/89)) ([f0feb1b](https://github.com/Mkbewe/valheim-open-waters/commit/f0feb1b6b10f415c0e406326c5e5fc6e28308040))

  - Starting islands now vary by seed: compact, elongated or archipelagic
    shapes with different orientations and bays.
  - `Vanilla` with `Small island` replaces only the start area; terrain and
    biomes beyond it stay vanilla.
  - Beach detail stays on the beach without turning the coast into a scatter
    of tiny islets.
  - `StartIslandSizeScale` now describes land coverage inside the seed-shaped
    outline instead of a linear size multiplier.
  - The release script runs the core tests first, then builds both
    Thunderstore and Nexus packages.
  - The GitHub Release carries both ZIPs; the release workflow publishes
    Thunderstore, while the Nexus ZIP is uploaded manually.
  - Docs cover the Nexus install, the island variants and the preview's
    terrain differences.

### Documentation

* **85:** refresh README and Thunderstore screenshots ([#87](https://github.com/Mkbewe/valheim-open-waters/issues/87)) ([203f1b0](https://github.com/Mkbewe/valheim-open-waters/commit/203f1b0b6a31444ca3859eedd51d25f8c4c08acb))

  - replace stale New World, preview and generated-world screenshots
  - keep README and the Thunderstore page as the only player-facing docs
  - remove the duplicate user guide and stale image links
  - group settings into numbered config sections and keep Small island in the panel
  - stop release tooling from updating the removed guide
  - code refactor

## [0.2.1](https://github.com/Mkbewe/valheim-open-waters/compare/v0.2.0...v0.2.1) (2026-11-27)

### Features

* **42:** match local world settings by UID ([#62](https://github.com/Mkbewe/valheim-open-waters/issues/62)) ([f37a3f8](https://github.com/Mkbewe/valheim-open-waters/commit/f37a3f8917bd0dc6931f90f79eb72fd7b47847f3))

  - store the vanilla world UID in each new world's settings file
  - match local settings by UID so worlds with the same seed keep separate presets
  - ignore settings files from older alpha builds without a UID; those worlds start vanilla
  - add opt-in LocalSidecarFallback for copied settings files when the host sends none
  - print the world UID in the log so an old settings file can be updated by hand
  - update the Thunderstore description and guides for UID matching and the fallback switch
* **60:** sync world settings through Steam Cloud ([#66](https://github.com/Mkbewe/valheim-open-waters/issues/66)) ([dd259d0](https://github.com/Mkbewe/valheim-open-waters/commit/dd259d0bdb70cc955a1f79a27bd6dd4365e38335))

  - keep the sidecar beside the world in cloud or local save folders
  - write cloud sidecars through FileHelpers with a local fallback on failure
  - find sidecars by world UID in the world's source, then the other source
  - migrate a sidecar to the world's current source when it moves
  - add core tests for UID lookup, copying and migration
  - update guides and the store changelog for cloud and local paths

### Bug Fixes

* **63:** reserve a valid test version block for zero patches ([#64](https://github.com/Mkbewe/valheim-open-waters/issues/64)) ([40cb013](https://github.com/Mkbewe/valheim-open-waters/commit/40cb013a1bcf537d2a5e14cf7ad46af0098a2229))

  - start zero-patch test builds at 0.2.101 instead of 0.2.1
  - keep 0.2.1 through 0.2.100 free for real releases
  - reset the test counter when the base version changes
  - reject builds that would leave the reserved version block
  - document the zero-patch versioning rule

### Documentation

* **56:** backfill and enforce the store changelog ([#65](https://github.com/Mkbewe/valheim-open-waters/issues/65)) ([c7b1d9c](https://github.com/Mkbewe/valheim-open-waters/commit/c7b1d9c9a8f762ae356dbea3529e742d437cecb5))

  - add 0.2.0, 0.1.2, 0.1.1 and 0.1.0 entries for Thunderstore
  - refuse a release without a matching docs/CHANGELOG-STORE.md section
  - include the store changelog in the release commit
  - document the manual step in README
* **59:** refactor README and player guides ([#67](https://github.com/Mkbewe/valheim-open-waters/issues/67)) ([cda3f7d](https://github.com/Mkbewe/valheim-open-waters/commit/cda3f7d6ec6c0d799dfecd98348270f741353cfa))

  - describe the mod as more open ocean with fewer islands
  - make installation and hosted-world setup easier to follow
  - document how to upgrade settings files from older alpha builds
  - clarify Steam Cloud storage and world UID matching
  - list known generation limitations consistently across the docs

## [0.2.0](https://github.com/Mkbewe/valheim-open-waters/compare/v0.1.2...v0.2.0) (2026-11-23)

### Features

* **50:** synchronize world settings between host and clients ([#53](https://github.com/Mkbewe/valheim-open-waters/issues/53)) ([3872dc0](https://github.com/Mkbewe/valheim-open-waters/commit/3872dc0e40fde1f7f995d63b069b3b3d7d051bd7))

  - clients use the host's settings during the handshake instead of local sidecars
  - clients without the mod are rejected and disconnected before generating terrain
  - incompatible settings show a specific message and disconnect the client
  - a disabled mod stays vanilla instead of advertising support to modded hosts
  - add unit tests and a startup self-check for the new peer-info logic
  - document hosted-world requirements, test results and the diagnostics switch

### Documentation

* document world generation limits and follow-up work ([#35](https://github.com/Mkbewe/valheim-open-waters/issues/35)) ([a91a7c7](https://github.com/Mkbewe/valheim-open-waters/commit/a91a7c76804f08c7006b75f1afe0b0602357cebe))
* update generated world gallery ([#34](https://github.com/Mkbewe/valheim-open-waters/issues/34)) ([ea5cc9b](https://github.com/Mkbewe/valheim-open-waters/commit/ea5cc9bf9631356399d786557152f16066d1ff53))

  - replace world1/world2 with per-preset screenshots
  - add Vanilla, Few and Medium comparison images
  - refresh the existing generated-world screenshots

## [0.1.2](https://github.com/Mkbewe/valheim-open-waters/compare/v0.1.1...v0.1.2) (2026-11-21)

### Documentation

* add dedicated Thunderstore README ([#31](https://github.com/Mkbewe/valheim-open-waters/issues/31)) ([12c8b8c](https://github.com/Mkbewe/valheim-open-waters/commit/12c8b8c2217eebef7a745d3f57fd699b2ffa56ab))

  - add a user-facing store page with preview and generated-world screenshots
  - package docs/README.md as the Thunderstore README
  - compress existing documentation images and add two new world examples
  - disclose AI-assisted development in the README and assembly metadata
* improve Thunderstore page discoverability ([#32](https://github.com/Mkbewe/valheim-open-waters/issues/32)) ([fbb0320](https://github.com/Mkbewe/valheim-open-waters/commit/fbb0320f3074b055d38f6e0ab4ea06a54980faa2))

  - add SEO-friendly world generation wording to the store page
  - add FAQ entries for common Valheim searches
  - update the short package description
  - mark multiplayer as planned for the next release

## [0.1.1](https://github.com/Mkbewe/valheim-open-waters/compare/v0.1.0...v0.1.1) (2026-11-21)

### Features

* **settings:** freeze generation settings in the world sidecar ([#27](https://github.com/Mkbewe/valheim-open-waters/issues/27)) ([d0768fc](https://github.com/Mkbewe/valheim-open-waters/commit/d0768fcc89ef5e28b183dfaf21df2198c0f233bb))

  - store an immutable per-world snapshot: effective config values, mod and
    generator versions, and a Base64-encoded seed
  - route all generation through GenerationSession instead of global settings
  - block world loads with malformed or incompatible sidecars
  - cancel world creation when the sidecar cannot be written
  - add codec tests for escaping, ranges and compatibility

### Bug Fixes

* **settings:** find sidecar by seed when joining a world ([#28](https://github.com/Mkbewe/valheim-open-waters/issues/28)) ([2d293cb](https://github.com/Mkbewe/valheim-open-waters/commit/2d293cb09ea9ec3a5ee21977675e099ddc2779af))

  - fall back to matching local sidecars by seed when the client has no world name
  - add tests for sidecar lookup by seed
  - fix the BepInEx pack dependency namespace
  - document the temporary seed lookup and planned world UID
  - add split starting island to the TODO list
* **settings:** store world sidecar in the local worlds folder ([#26](https://github.com/Mkbewe/valheim-open-waters/issues/26)) ([4630d6f](https://github.com/Mkbewe/valheim-open-waters/commit/4630d6f9a03cf1c9283fe86ba5134520ba3e7085))

  - rename the sidecar to OpenWaters.worldSettings
  - always resolve the local worlds_local directory
  - document that Steam Cloud does not synchronize the sidecar
  - exclude mountains from the Max biomes count
  - clarify preview freezing and refresh TODO
  - remove the stale release ZIP

### Documentation

* prepare early alpha release copy ([#29](https://github.com/Mkbewe/valheim-open-waters/issues/29)) ([007fb71](https://github.com/Mkbewe/valheim-open-waters/commit/007fb714ac291d298950926d4f9e0170be39294b))

  - mark the project as early alpha in README and manifest
  - document local ZIP installation through r2modman
  - clarify seed-based sidecar lookup when joining a hosted world
  - update distribution status for the Thunderstore release

## 0.1.0

- Initial alpha release.
- Few and Medium island presets with configurable terrain tuning.
- Starting-island options: Remove mountains and Max biomes.
- New World preview with Land and Biomes views.
- Per-world `OpenWaters.worldSettings` sidecar.
- Manual per-world settings for unsupported multiplayer experiments.
