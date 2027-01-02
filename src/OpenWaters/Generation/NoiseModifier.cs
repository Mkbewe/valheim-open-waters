using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace OpenWaters
{
    internal static class NoiseModifier
    {
        private delegate float GetBaseHeightDelegate(float wx, float wy, bool menuTerrain);

        private sealed class UnityNoise : INoise
        {
            public float Perlin(double x, double y)
            {
                return Mathf.PerlinNoise((float)x, (float)y);
            }
        }


        public static bool Active => GenerationSession.Current.Active;
        public static bool UsesGlobalNoise => GenerationSession.Current.UsesGlobalNoise;


        public static void SetWorld(World world, WorldSettings settings)
        {
            ResetRuntime();
            GenerationSession.Begin(world, settings);
        }

        public static void ResetForVanilla(World world)
        {
            ResetRuntime();
            GenerationSession.Begin(world, WorldSettings.Vanilla);
        }

        private static void ResetRuntime()
        {
            LocationAudit.Reset();
            OreAudit.Reset();
            SpawnAligner.Reset();
            StartTempleInjector.Reset();
        }

        public static void Cancel()
        {
            GenerationSession.Current.Cancel();
        }

        public static void LogGeneratorState(string scope, WorldGenerator generator)
        {
            if (generator == null)
            {
                OpenWatersPlugin.Log.LogWarning($"[Gen] Generator state ({scope}): no generator.");
                return;
            }

            World world = generator.m_world;
            string worldName = world != null ? world.m_worldName : "none";
            string seedName = world != null ? world.m_seedName : "none";
            int seed = world != null ? world.m_seed : 0;
            int version = world != null ? world.m_worldGenVersion : -1;
            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] Generator state: scope={scope}, world='{worldName}', seedName='{seedName}', " +
                $"seed={seed}, version={version}, " +
                $"offset0={ReadFloat(generator, "m_offset0"):0.0000}, " +
                $"offset1={ReadFloat(generator, "m_offset1"):0.0000}, " +
                $"riverSeed={ReadInt(generator, "m_riverSeed")}, " +
                $"streamSeed={ReadInt(generator, "m_streamSeed")}, " +
                $"rivers={ReadCount(generator, "m_rivers")}, " +
                $"streams={ReadCount(generator, "m_streams")}, " +
                $"lakes={ReadCount(generator, "m_lakes")}.");
        }

        private static float ReadFloat(WorldGenerator generator, string field)
        {
            FieldInfo info = AccessTools.Field(typeof(WorldGenerator), field);
            return info != null ? (float)info.GetValue(generator) : float.NaN;
        }

        private static int ReadInt(WorldGenerator generator, string field)
        {
            FieldInfo info = AccessTools.Field(typeof(WorldGenerator), field);
            return info != null ? (int)info.GetValue(generator) : -1;
        }

        private static int ReadCount(WorldGenerator generator, string field)
        {
            FieldInfo info = AccessTools.Field(typeof(WorldGenerator), field);
            if (info == null)
            {
                return -1;
            }
            System.Collections.ICollection collection = info.GetValue(generator) as System.Collections.ICollection;
            return collection != null ? collection.Count : 0;
        }

        public static void Build(WorldGenerator generator)
        {
            GenerationSession session = GenerationSession.Current;
            session.BeginBuild();
            WorldSettings settings = session.Settings;

            World world = session.World;
            if (world == null || world.m_menu || !settings.AffectsGeneration)
            {
                // No terrain change means the generated land still matches
                // vanilla; keep preview and diagnostics from reporting 0%.
                session.LandVsVanilla = 1f;
                return;
            }

            long started = DateTime.UtcNow.Ticks;
            try
            {
                FieldInfo offset0 = AccessTools.Field(typeof(WorldGenerator), "m_offset0");
                FieldInfo offset1 = AccessTools.Field(typeof(WorldGenerator), "m_offset1");
                FieldInfo mountainDistance = AccessTools.Field(typeof(WorldGenerator), "m_minMountainDistance");
                session.Offset0 = (float)offset0.GetValue(generator);
                session.Offset1 = (float)offset1.GetValue(generator);
                session.MinMountainDistance = mountainDistance != null
                    ? (float)mountainDistance.GetValue(generator)
                    : 1000f;
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogError($"[Gen] Could not read noise offsets: {exception}");
                return;
            }

            MethodInfo method = AccessTools.Method(typeof(WorldGenerator), "GetBaseHeight");
            if (method == null)
            {
                OpenWatersPlugin.Log.LogError("[Gen] Could not find WorldGenerator.GetBaseHeight.");
                return;
            }

            GetBaseHeightDelegate original;
            try
            {
                original = (GetBaseHeightDelegate)Delegate.CreateDelegate(
                    typeof(GetBaseHeightDelegate), generator, method);
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogError($"[Gen] Could not bind GetBaseHeight: {exception}");
                return;
            }

            // Global noise is driven by the effective values, not the preset id:
            // a vanilla effective set leaves the world untouched outside the
            // start island, while any reduced or masked value needs the field.
            session.UsesGlobalNoise =
                settings.LandFraction < 1f ||
                settings.FrequencyScale != 1f ||
                settings.DetailDamping != 1f ||
                settings.IslandMaskStrength > 0f ||
                settings.SmallStartIsland;
            NoiseFieldConfig config = CreateConfig(session);
            float radius = settings.WorldRadius;
            if (session.UsesGlobalNoise)
            {
                // Patch vanilla's height pipeline: sample its raw noise once and
                // derive the power that lands near LandFraction of vanilla land.
                // The calibrator creates its own start-island-free clone.
                LandReduction.Configure(config, NoisePowerCalibrator.Calibrate(
                    config, new UnityNoise(), radius,
                    (wx, wy) => original(wx, wy, false) > LandCalibrator.VisibleLandThreshold,
                    settings.LandFraction));
            }
            NoiseField field = new NoiseField(new UnityNoise(), config);
            session.Field = field;
            session.SmallStartBiomeRadius = field.SmallStartBiomeRadius;

            if (!session.UsesGlobalNoise)
            {
                if (!settings.ExcludeMountains && settings.StartBiomeLimit == 0)
                {
                    return;
                }
                IslandAnalysis.Build(generator, radius + 500f);
                session.LandVsVanilla = 1f;
                session.MarkReady();
                long elapsed = (DateTime.UtcNow.Ticks - started) / TimeSpan.TicksPerMillisecond;
                OpenWatersPlugin.Log.LogInfo(
                    $"[Gen] Start island only: preset=Vanilla, startIsland={IslandAnalysis.StartCells}, " +
                    $"biomeLimit={settings.StartBiomeLimit}, time={elapsed} ms.");
                return;
            }

            LandCalibrator calibrator = new LandCalibrator(radius);
            int mountains100 = 0;
            int mountains200 = 0;
            calibrator.Run(field, (wx, wy) =>
                original(wx, wy, false) > LandCalibrator.VisibleLandThreshold);

            bool diagnostics = OpenWatersSettings.DebugSelfTest;
            if (diagnostics)
            {
                mountains100 = calibrator.CountAbove(0.45f);
                mountains200 = calibrator.CountAbove(0.60f);
            }

            session.LandVsVanilla = calibrator.VanillaLand > 0
                ? (float)calibrator.ActualLand / calibrator.VanillaLand
                : 0f;
            session.MarkReady();

            int startIslandCells = 0;
            if (StartIslandOptions.Apply(settings))
            {
                IslandAnalysis.Build(generator, radius + 500f);
                startIslandCells = IslandAnalysis.StartCells;
            }
            if (settings.SmallStartIsland)
            {
                OpenWatersPlugin.Log.LogInfo(
                    $"[Gen] Small starting island: replacing centre noise with island field, " +
                    $"scale={SmallStartScale(session):0.00}, sizeScale={settings.StartIslandSizeScale:0.00}, " +
                    $"shape={config.SmallStartShape:0.00}, variant={config.SmallStartVariant:0.00}, " +
                    $"island={field.SmallStartRadius:0} m, " +
                    $"clearance={field.SmallStartClearanceRadius:0} m, maxHeight~40 m.");
            }

            long elapsedMs = (DateTime.UtcNow.Ticks - started) / TimeSpan.TicksPerMillisecond;
            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] Noise frequency: preset={WorldSettingsStore.GetDisplayName(settings)}, " +
                $"custom={settings.UseCustomValues}, " +
                $"reduction={field.LandReductionDescription}, " +
                $"scale={field.FrequencyScale:0.00}, detail={field.DetailDamping:0.00}, " +
                $"vanillaLand={calibrator.VanillaLand}, " +
                $"requested={calibrator.ReportedTargetLand}, actual={calibrator.ActualLand} " +
                $"(share={session.LandVsVanilla:P1}), " +
                $"mountains={calibrator.ActualMountains} " +
                $"({(calibrator.ActualLand > 0 ? 100f * calibrator.ActualMountains / calibrator.ActualLand : 0f):0}% of land), " +
                (diagnostics ? $"mountains100={mountains100}, mountains200={mountains200}, " : "") +
                $"startIsland={startIslandCells}, " +
                $"time={elapsedMs} ms.");
        }

        // One hash of the world seed drives size and land-pattern shape; a
        // second hash derives the footprint variant (elongation, orientation,
        // core strength and land warp), so the two stay independent.
        private static uint SeedHash(GenerationSession session)
        {
            long seed = session.World != null ? session.World.m_seed : 0L;
            unchecked
            {
                uint hash = (uint)(seed * 2654435761u);
                hash ^= hash >> 13;
                return hash;
            }
        }

        private static float SmallStartScale(GenerationSession session)
        {
            return 0.55f + (SeedHash(session) & 0xFFFF) / 65535f * 0.35f;
        }

        private static float SmallStartShape(GenerationSession session)
        {
            return ((SeedHash(session) >> 16) & 0xFFFFu) / 65535f;
        }

        private static float SmallStartVariant(GenerationSession session)
        {
            unchecked
            {
                uint hash = SeedHash(session) ^ 0x9E3779B9u;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 13;
                return (hash & 0xFFFFu) / 65535f;
            }
        }

        private static NoiseFieldConfig CreateConfig(GenerationSession session)
        {
            WorldSettings settings = session.Settings;
            NoiseFieldConfig config = new NoiseFieldConfig
            {
                FrequencyScale = settings.FrequencyScale,
                LandFraction = settings.LandFraction,
                DetailDamping = settings.DetailDamping,
                Offset0 = session.Offset0,
                Offset1 = session.Offset1,
                MinMountainDistance = session.MinMountainDistance
            };
            config.IslandMaskStrength = settings.IslandMaskStrength;
            config.IslandMaskScale = settings.IslandMaskScale;
            config.SmallStartIsland = settings.SmallStartIsland;
            config.SmallStartScale = SmallStartScale(session);
            config.SmallStartShape = SmallStartShape(session);
            config.SmallStartVariant = SmallStartVariant(session);
            config.SmallStartSizeScale = settings.StartIslandSizeScale;
            return config;
        }

        public static float ApplyGlobal(GenerationSession session, float wx, float wy)
        {
            NoiseField field = session.Field;
            float value = field.BaseHeight(wx, wy);
            return StartIslandModifier.Apply(value, wx, wy);
        }
    }
}
