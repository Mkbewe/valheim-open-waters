# Worldsmith TODO

Status: planning / experimental

Working name for a new Valheim world generator, developed separately from the
current Open Waters filter. This document is a design TODO, not a release plan.

## Why

Vanilla Valheim world generation has two problems that Open Waters cannot solve
by tuning the existing noise:

- islands are mostly round or elongated blobs produced by thresholding a smooth
  noise field;
- biomes are applied by distance from the world centre and then mixed locally,
  so unrelated biomes can appear next to each other without a geographic reason.

Open Waters currently works as a **filter on the vanilla generator**: it changes
the height field, land fraction and some location thresholds, but it still uses
Valheim's world generator, biome lookup and location placement. A world with
coherent continents, mountain ranges, river basins and climate-driven biomes
needs a different generation pipeline.

## Naming

`Worldsmith` = "world" + "smith" (a craftsman or forger). It is a working name
for the new generator: a forge that builds a world plan before Valheim turns it
into terrain.

It is not an existing Valheim class and not a namespace that must exist inside
the current plugin. It is the name of the new mod/project.

## Target architecture

```text
OpenWaters.Core
  Pure generation math and data models.
  No Unity, BepInEx or Harmony references.

OpenWaters.Plugin
  Current Open Waters BepInEx plugin:
  filter on the vanilla generator, UI, config, sidecar, network sync,
  preview and diagnostics.

OpenWaters.Worldsmith
  New experimental BepInEx plugin (or optional generator mode).
  Builds a WorldPlan and renders it into Valheim terrain, biomes and locations.
```

### OpenWaters.Core

Move pure, testable code here:

- noise primitives and fields;
- land reduction and island masks;
- land calibration and metrics;
- `WorldSettings`, codec and versioning;
- grid/components and location-name mapping;
- the future `WorldPlan` model and generators.

The existing test project already links several source files directly. These
files are the natural first extraction. Core should be a class library with a
public (or `InternalsVisibleTo`) API for the plugins.

### OpenWaters.Plugin

Keep the current plugin responsibilities:

- Harmony patches for the vanilla filter;
- config and UI;
- preview rendering and cache;
- sidecar storage and world UID handling;
- host/client settings synchronization;
- location audit and diagnostics.

It should reference Core instead of containing the math itself.

### OpenWaters.Worldsmith

A separate plugin/project that owns the new generation pipeline:

1. build a deterministic `WorldPlan` from seed and version;
2. render terrain, biomes, rivers and locations from that plan;
3. provide preview and diagnostics for the plan;
4. synchronize the plan version/seed from host to clients;
5. reject incompatible worlds instead of silently generating different terrain.

It may reuse Open Waters UI/settings through a small public contract, but it
should not duplicate the current filter patches.

## Ownership rule

Only one generator may own the height/biome/location patches at a time.

Possible modes:

- `Vanilla` - no generation patches;
- `OpenWaters` - current filter on top of vanilla;
- `Worldsmith` - new generator replaces the vanilla pipeline.

If Worldsmith is a separate mod, it must disable or bypass the Open Waters filter
patches when active. If both are installed and both patch the same methods, the
result will be undefined.

## Single patch owner

The host plugin owns the generation Harmony patches. Generator modules must not
patch the same methods themselves.

```text
Open Waters host patches
        |
        v
GeneratorRegistry.Active
        |
        +-- Vanilla
        +-- OpenWaters
        +-- Worldsmith
```

The host applies each patch once and dispatches to the active provider:

```csharp
[HarmonyPatch(typeof(WorldGenerator), "GetBaseHeight")]
static bool Prefix(float wx, float wy, bool menuTerrain, ref float __result)
{
    IGeneratorSession active = GeneratorRegistry.ActiveSession;
    if (active != null &&
        active.TryGetBaseHeight(wx, wy, menuTerrain, out float value))
    {
        __result = value;
        return false; // skip the original method
    }

    return true; // use the vanilla implementation
}
```

`Worldsmith` should implement the provider contract and register itself; it
should not contain `GetBaseHeight`/`GetBiome`/`GenerateLocations` patches of its
own.

### Contract

Keep the provider contract in a small shared assembly
(`OpenWaters.Contracts`), separate from the pure `OpenWaters.Core` math:

```csharp
public interface IGeneratorProvider
{
    string Id { get; }
    string DisplayName { get; }
    int Version { get; }
    bool IsAvailable { get; }
    IGeneratorSession CreateSession(GeneratorContext context);
}

public interface IGeneratorSession
{
    void Build(WorldGenerator generator);
    bool TryGetBaseHeight(float wx, float wy, bool menuTerrain, out float value);
    bool TryGetBiome(
        float wx, float wy, float oceanLevel, bool waterAlwaysOcean,
        out Heightmap.Biome biome);
    void GenerateLocations(ZoneSystem zoneSystem);
}
```

The contract may reference Valheim/Unity types. `OpenWaters.Core` stays free of
Unity and BepInEx dependencies.

### Registration and load order

`Worldsmith` should have a hard dependency on the host:

```csharp
[BepInDependency(OpenWatersPlugin.PluginGuid,
    BepInDependency.DependencyFlags.HardDependency)]
```

In `Awake`, it registers its provider:

```csharp
GeneratorRegistry.Register(new WorldsmithProvider());
```

The host builds its UI from the registry, so an installed generator appears
automatically. If the host is missing, `Worldsmith` must not load silently.

### Selection is a world property

The generator selector is **not** a runtime toggle. It belongs to the New World
screen and is frozen in the sidecar:

```text
generatorId=openwaters
generatorVersion=2
```

or:

```text
generatorId=worldsmith
generatorVersion=1
```

Rules:

- changing the generator requires a new world;
- existing worlds show the generator read-only;
- loading a world whose generator is missing or incompatible is blocked with a
  clear error;
- never silently fall back to vanilla after a Worldsmith world was created;
- the host choice is authoritative for clients.

The UI can be a dropdown (`Vanilla`, `Open Waters`, `Worldsmith`) rather than a
checkbox, because there may be three modes. A checkbox is fine only when the
only choices are vanilla and Worldsmith.

### Packaging

There are three viable distributions:

1. `Worldsmith` depends on the Open Waters package and uses its public contract.
   This is the simplest first step.
2. `OpenWaters.Core` and `OpenWaters.Contracts` are shipped as shared
   dependencies used by both plugins. Cleaner, but needs careful assembly
   versioning; never ship duplicate contract assemblies.
3. Worldsmith is an optional generator mode inside the Open Waters package.
   Easiest for players, but keeps both code paths in one plugin.

Recommended: start with option 1 for the experimental release and move to
option 3 only after the generator is stable.

## WorldPlan

The generator should produce a low-resolution plan before producing a height
field:

```text
WorldPlan
  seed, generatorVersion, radius
  islands: masks, shapes, sizes, elevation profiles
  climate: latitude, elevation, moisture, distance to coast
  biome regions and adjacency rules
  rivers, lakes and drainage
  spawn region and progression graph
  POIs: boss altars, caves, dungeons, resources
```

The height field and Valheim biome lookup should be derived from the plan, not
the other way around.

## Design rules

- **Deterministic:** same seed + generator version must produce the same plan on
  host and clients.
- **Versioned:** changing the plan algorithm requires a new generator version;
  old worlds are not silently regenerated.
- **Progression-aware:** Meadows -> Black Forest -> Swamp -> Mountain -> Plains
  -> Mistlands -> Ashlands/Deep North must remain playable. Random climate alone
  is not enough; guaranteed biome presence and connectivity are required.
- **Geographically coherent:** mountains form ranges, swamps occupy low/wet
  basins, plains occupy dry interiors, and biome transitions follow climate and
  elevation.
- **Island variety:** mix continents, large islands, small islets and
  archipelagos; avoid a single thresholded-noise silhouette.
- **Preview parity:** the preview and the generated world must use the same plan
  and the same rendering rules.
- **Performance budget:** plan generation must be cheap enough for preview; the
  height field and locations can be built in stages.
- **Compatibility:** document conflicts with other world-generation mods and
  avoid patching the same methods as the current filter.

## Phases

### Phase 0 - stabilize the current mod

- Fix `LocationAudit` completion detection and minimum counts.
- Add preview/generation parity checks for land and biomes.
- Keep `generatorVersion=2` stable for the current Open Waters filter.

### Phase 1 - extract Core

- Create `src/OpenWaters.Core` as a class library.
- Move pure math, settings, codecs and `WorldPlan` foundations.
- Make the test project reference Core directly.
- Keep the plugin behaviour unchanged.

### Phase 2 - plan prototype

- Define `WorldPlan` and its serialization/versioning.
- Build a low-resolution island/climate plan.
- Add deterministic seed tests and a seed-comparison harness.
- Do not patch Valheim yet; render only debug maps.

### Phase 3 - terrain and biomes

- Render island masks to a height field.
- Add mountain ranges, coastlines and erosion.
- Add climate-driven biome regions with adjacency rules.
- Add rivers/lakes from drainage, not random bands.

### Phase 4 - progression and locations

- Define a progression graph and guaranteed biome/resource presence.
- Place boss altars, caves and dungeons from plan rules.
- Add validation for reachable progression and location minimums.

### Phase 5 - Valheim integration

- Patch the minimum set of `WorldGenerator`/`ZoneSystem` methods.
- Keep the Open Waters filter disabled while Worldsmith owns generation.
- Add preview, logs and a clear incompatible-world error.

### Phase 6 - multiplayer and saves

- Send plan seed/version from host to clients.
- Verify identical generation on host and client.
- Version sidecars and refuse incompatible worlds.
- Document that old worlds require a new world.

### Phase 7 - packaging

- Decide between:
  - separate `OpenWaters.Worldsmith` package depending on a shared Core;
  - an optional `Generator=Worldsmith` mode inside Open Waters.
- Prefer a separate package for the first experimental release.
- Publish only after seed-matrix and multiplayer tests pass.

## Acceptance metrics

- land fraction within an agreed tolerance of the configured target;
- island count and size distribution compared with vanilla;
- biome adjacency rules pass on a seed matrix;
- progression is possible on every accepted seed;
- boss altars, caves and required resources meet minimum counts;
- preview and generated world match;
- host and client generate identical terrain;
- generation time and preview time stay within budget;
- no silent compatibility fallback.

## Open questions

- Should Worldsmith require Open Waters, share only Core, or be a mode inside
  Open Waters?
- How much of Valheim's `WorldGenerator` can be replaced without breaking
  locations, vegetation and save compatibility?
- Which biome progression constraints are hard requirements and which are
  seed-dependent?
- Do we need a custom map format or can the plan be regenerated from seed +
  version?
- How do we present world-plan choices in the UI without exposing too many
  tuning knobs?

## Out of scope

- Migrating existing Open Waters worlds to Worldsmith.
- Changing the world radius (separate issue).
- A full custom heightmap editor.
- Adding the Many preset before the generator is stable.
