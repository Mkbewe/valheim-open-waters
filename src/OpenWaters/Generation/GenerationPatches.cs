using System;
using System.Collections.Generic;
using HarmonyLib;

namespace OpenWaters
{
    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.Initialize))]
    internal static class WorldGeneratorInitializePatch
    {
        [HarmonyPrefix]
        private static void Prefix(World world)
        {
            WorldSettings settings = WorldSettingsStore.Apply(world);
            if (WorldSettingsStore.HasFatalError)
            {
                string message = WorldSettingsStore.FatalErrorMessage;
                OpenWatersPlugin.Log.LogError(
                    $"[Settings] Stopping dedicated server: {message}");
                UnityEngine.Application.Quit(1);
                throw new InvalidOperationException(message);
            }
            NoiseModifier.SetWorld(world, settings);
            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] Initialize world='{world.m_worldName}' seed='{world.m_seedName}', menu={world.m_menu}, " +
                $"preset={WorldSettingsStore.GetDisplayName(settings)}, " +
                $"custom={settings.UseCustomValues}, " +
                $"generatorVersion={settings.GeneratorVersionValue}, landFraction={settings.LandFraction:P0}");
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), "Pregenerate")]
    internal static class WorldGeneratorPregeneratePatch
    {
        [HarmonyPrefix]
        private static void Prefix(WorldGenerator __instance)
        {
            try
            {
                NoiseModifier.Build(__instance);
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogError($"[Gen] Noise frequency failed: {exception}");
                NoiseModifier.Cancel();
            }
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetBiome),
        new Type[] { typeof(float), typeof(float), typeof(float), typeof(bool) })]
    internal static class WorldGeneratorGetBiomePatch
    {
        [HarmonyPostfix]
        private static void Postfix(float wx, float wy, ref Heightmap.Biome __result)
        {
            if (GenerationSession.Current.Stage != GenerationStage.Ready || IslandAnalysis.Analyzing)
            {
                return;
            }

            if (__result == Heightmap.Biome.Ocean)
            {
                return;
            }

            WorldSettings settings = GenerationSession.Current.Settings;
            NoiseField field = GenerationSession.Current.Field;
            if (settings.SmallStartIsland && field != null &&
                field.IsSmallStartShapedArea(wx, wy))
            {
                // Force Meadows over the entire shaped area, including islets
                // that the start-region BFS did not reach.
                __result = Heightmap.Biome.Meadows;
                return;
            }

            if (settings.SmallStartIsland && IslandAnalysis.IsStartRegion(wx, wy))
            {
                if (StartIslandModifier.TryGetBiomeOverride(wx, wy, __result, out Heightmap.Biome smallBiome))
                {
                    __result = smallBiome;
                }
                return;
            }

            if (__result == Heightmap.Biome.AshLands ||
                __result == Heightmap.Biome.DeepNorth ||
                __result == Heightmap.Biome.Mountain)
            {
                return;
            }

            if (StartIslandModifier.TryGetBiomeOverride(wx, wy, __result, out Heightmap.Biome biome))
            {
                __result = biome;
            }
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), "GetBaseHeight")]
    internal static class WorldGeneratorGetBaseHeightPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(float wx, float wy, bool menuTerrain, ref float __result)
        {
            GenerationSession session = GenerationSession.Current;
            if (menuTerrain || session.Stage == GenerationStage.Idle ||
                session.Stage == GenerationStage.Calibrating ||
                !session.UsesGlobalNoise || session.Field == null)
            {
                return true;
            }

            __result = NoiseModifier.ApplyGlobal(session, wx, wy);
            return false;
        }

        [HarmonyPostfix]
        private static void Postfix(float wx, float wy, bool menuTerrain, ref float __result)
        {
            GenerationSession session = GenerationSession.Current;
            if (!menuTerrain && session.Stage == GenerationStage.Ready && !session.UsesGlobalNoise)
            {
                __result = StartIslandModifier.Apply(__result, wx, wy);
            }
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), "RenderRivers")]
    internal static class WorldGeneratorRenderRiversPatch
    {
        [HarmonyPrefix]
        private static void Prefix(List<WorldGenerator.River> rivers)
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
    }

    // GetBiomeHeight is the public entry point that wraps the private
    // per-biome height helpers. Patching it instead of the private
    // GetMeadowsHeight keeps the mod off private method names, which are
    // the most likely thing to change between game versions. Unlike the
    // helpers, it returns metres (base height x 200).
    [HarmonyPatch(typeof(WorldGenerator), "GetBiomeHeight")]
    internal static class WorldGeneratorBiomeHeightPatch
    {
        [HarmonyPostfix]
        private static void Postfix(
            Heightmap.Biome biome, float wx, float wy, ref float __result)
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
            float damped = NoiseField.SmallIslandCoastalRelief(baseHeight, __result);
            __result = MathUtil.Lerp(__result, damped, weight);
        }
    }
}
