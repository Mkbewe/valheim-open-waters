using System;
using System.Collections.Generic;
using UnityEngine;

namespace OpenWaters
{
    internal sealed class OpenWatersGeneratorProvider : IGeneratorProvider
    {
        public const string ProviderId = GeneratorRegistry.OpenWatersId;

        public string Id => ProviderId;

        public string DisplayName => "Open Waters";

        public int Version => WorldSettings.GeneratorVersion;

        public bool IsAvailable => true;

        public IGeneratorSession CreateSession(GeneratorContext context)
        {
            return new OpenWatersGeneratorSession(context);
        }
    }

    internal sealed class OpenWatersGeneratorSession : IGeneratorSession
    {
        private readonly GeneratorContext _context;

        public OpenWatersGeneratorSession(GeneratorContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            World world = _context.World;
            WorldSettings settings = WorldSettingsStore.Apply(world);
            if (WorldSettingsStore.HasFatalError)
            {
                string message = WorldSettingsStore.FatalErrorMessage;
                OpenWatersPlugin.Log.LogError(
                    $"[Settings] Stopping dedicated server: {message}");
                Application.Quit(1);
                throw new InvalidOperationException(message);
            }
            NoiseModifier.SetWorld(world, settings);
            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] Initialize world='{world.m_worldName}' seed='{world.m_seedName}', menu={world.m_menu}, " +
                $"preset={WorldSettingsStore.GetDisplayName(settings)}, " +
                $"custom={settings.UseCustomValues}, " +
                $"generatorVersion={settings.GeneratorVersionValue}, landFraction={settings.LandFraction:P0}");
        }

        public void Build(WorldGenerator generator)
        {
            NoiseModifier.Build(generator);
        }

        public bool TryGetBaseHeight(
            float wx, float wy, bool menuTerrain, out float value)
        {
            value = 0f;
            GenerationSession session = GenerationSession.Current;
            if (menuTerrain || session.Stage == GenerationStage.Idle ||
                session.Stage == GenerationStage.Calibrating ||
                !session.UsesGlobalNoise || session.Field == null)
            {
                return false;
            }

            value = NoiseModifier.ApplyGlobal(session, wx, wy);
            return true;
        }

        public void AdjustBaseHeight(
            float wx, float wy, bool menuTerrain, ref float value)
        {
            GenerationSession session = GenerationSession.Current;
            if (!menuTerrain && session.Stage == GenerationStage.Ready &&
                !session.UsesGlobalNoise)
            {
                value = StartIslandModifier.Apply(value, wx, wy);
            }
        }

        public bool TryGetBiome(
            float wx,
            float wy,
            float oceanLevel,
            bool waterAlwaysOcean,
            Heightmap.Biome original,
            out Heightmap.Biome biome)
        {
            biome = original;
            if (GenerationSession.Current.Stage != GenerationStage.Ready ||
                IslandAnalysis.Analyzing)
            {
                return false;
            }

            if (original == Heightmap.Biome.Ocean)
            {
                return false;
            }

            WorldSettings settings = GenerationSession.Current.Settings;
            NoiseField field = GenerationSession.Current.Field;
            if (settings.SmallStartIsland && field != null &&
                field.IsSmallStartShapedArea(wx, wy))
            {
                // Force Meadows over the entire shaped area, including islets
                // that the start-region BFS did not reach.
                biome = Heightmap.Biome.Meadows;
                return true;
            }

            if (settings.SmallStartIsland && IslandAnalysis.IsStartRegion(wx, wy))
            {
                if (StartIslandModifier.TryGetBiomeOverride(
                        wx, wy, original, out Heightmap.Biome smallBiome))
                {
                    biome = smallBiome;
                    return true;
                }
                return false;
            }

            if (original == Heightmap.Biome.AshLands ||
                original == Heightmap.Biome.DeepNorth ||
                original == Heightmap.Biome.Mountain)
            {
                return false;
            }

            if (StartIslandModifier.TryGetBiomeOverride(
                    wx, wy, original, out Heightmap.Biome overridden))
            {
                biome = overridden;
                return true;
            }
            return false;
        }

        public void AdjustBiomeHeight(
            Heightmap.Biome biome, float wx, float wy, ref float value)
        {
            if (biome != Heightmap.Biome.Meadows)
            {
                return;
            }

            GenerationSession session = GenerationSession.Current;
            if (!session.Settings.SmallStartIsland || session.Field == null)
            {
                return;
            }

            // Both values are in metres (GetBiomeHeight). Damp the relief in
            // water and let it return smoothly across the beach. The damping
            // fades with the same radial weight as the height blend: a hard
            // shaped-area circle here cut a several-metre step into the seabed
            // and drew a visible ring on the minimap.
            float weight = session.Field.SmallStartShapeWeight(wx, wy);
            if (weight <= 0f)
            {
                return;
            }
            float baseHeight = session.Field.BaseHeight(wx, wy) * 200f;
            float damped = NoiseField.SmallIslandCoastalRelief(baseHeight, value);
            value = MathUtil.Lerp(value, damped, weight);
        }

        public void FilterRivers(List<WorldGenerator.River> rivers)
        {
            GenerationSession session = GenerationSession.Current;
            if (!session.Settings.SmallStartIsland || session.Field == null ||
                rivers == null)
            {
                return;
            }

            // PlaceRivers/PlaceStreams put their segments into this very list
            // before rendering them into the height field, so thinning here
            // removes the carve without touching the rest of the world.
            float radius = session.Field.SmallStartBiomeRadius;
            int seen = 0;
            for (int i = rivers.Count - 1; i >= 0; i--)
            {
                WorldGenerator.River river = rivers[i];
                if (!StartIslandStreams.NearIsland(
                        river.p0.x, river.p0.y, river.p1.x, river.p1.y, radius))
                {
                    continue;
                }
                seen++;
                if (!StartIslandStreams.Keep(seen))
                {
                    rivers.RemoveAt(i);
                }
            }
        }

        public void GenerateLocations(ZoneSystem zoneSystem)
        {
            WorldSettings settings = GenerationSession.Current.Settings;
            if (!settings.AffectsGeneration || !settings.AppliesTuning)
            {
                return;
            }

            foreach (ZoneSystem.ZoneLocation location in zoneSystem.m_locations)
            {
                if (location == null)
                {
                    continue;
                }

                string name = string.IsNullOrEmpty(location.m_prefabName)
                    ? location.m_name
                    : location.m_prefabName;
                if (!LocationRules.TryGet(name, out LocationRule rule))
                {
                    continue;
                }

                float target = rule.Altitude(settings);
                if (location.m_minAltitude > target)
                {
                    OpenWatersPlugin.Log.LogInfo(
                        $"[Gen] {WorldSettingsStore.GetDisplayName(settings)}: {name} " +
                        $"m_minAltitude {location.m_minAltitude:0} -> {target:0}");
                    location.m_minAltitude = target;
                }
                if (rule.SetDistance)
                {
                    float distance = settings.MountainCaveMinDistance;
                    if (Math.Abs(location.m_minDistanceFromSimilar - distance) > 0.01f)
                    {
                        OpenWatersPlugin.Log.LogInfo(
                            $"[Gen] {WorldSettingsStore.GetDisplayName(settings)}: {name} " +
                            $"m_minDistanceFromSimilar {location.m_minDistanceFromSimilar:0} -> {distance:0}");
                        location.m_minDistanceFromSimilar = distance;
                    }
                }
            }
        }

        public void OnLocationsCleared()
        {
            StartTempleInjector.TryInject();
        }

        public void Tick()
        {
            LocationAudit.Tick();
            SpawnAligner.Tick();
        }

        public void Cancel()
        {
            NoiseModifier.Cancel();
        }

        public void Reset()
        {
            NoiseModifier.Cancel();
            LocationAudit.Reset();
            OreAudit.Reset();
            SpawnAligner.Reset();
            StartTempleInjector.Reset();
        }
    }
}
