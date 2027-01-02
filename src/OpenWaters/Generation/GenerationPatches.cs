using System;
using System.Collections.Generic;
using HarmonyLib;

namespace OpenWaters
{
    // The host owns every generation patch. Providers implement the contract
    // and are called through GeneratorDispatcher; they must not patch the game
    // themselves.

    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.Initialize))]
    internal static class WorldGeneratorInitializePatch
    {
        [HarmonyPrefix]
        private static void Prefix(World world)
        {
            GeneratorContext context = new GeneratorContext(
                world,
                world != null ? world.m_seedName : null,
                world != null ? world.m_seed : 0L,
                world != null && world.m_worldName == OpenWatersSettings.PreviewWorldName,
                OpenWatersPlugin.IsDedicatedServer);
            if (!GeneratorDispatcher.Initialize(GeneratorRegistry.DefaultId, context))
            {
                OpenWatersPlugin.Log.LogError(
                    $"[Gen] Generator '{GeneratorRegistry.DefaultId}' is not available; " +
                    "keeping vanilla generation.");
            }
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
                GeneratorDispatcher.Build(__instance);
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogError($"[Gen] Noise frequency failed: {exception}");
                GeneratorDispatcher.Cancel();
            }
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetBiome),
        new Type[] { typeof(float), typeof(float), typeof(float), typeof(bool) })]
    internal static class WorldGeneratorGetBiomePatch
    {
        [HarmonyPostfix]
        private static void Postfix(
            float wx,
            float wy,
            float oceanLevel,
            bool waterAlwaysOcean,
            ref Heightmap.Biome __result)
        {
            if (GeneratorDispatcher.TryGetBiome(
                    wx, wy, oceanLevel, waterAlwaysOcean, __result,
                    out Heightmap.Biome biome))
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
            if (GeneratorDispatcher.TryGetBaseHeight(
                    wx, wy, menuTerrain, out float value))
            {
                __result = value;
                return false;
            }
            return true;
        }

        [HarmonyPostfix]
        private static void Postfix(float wx, float wy, bool menuTerrain, ref float __result)
        {
            GeneratorDispatcher.AdjustBaseHeight(wx, wy, menuTerrain, ref __result);
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), "RenderRivers")]
    internal static class WorldGeneratorRenderRiversPatch
    {
        [HarmonyPrefix]
        private static void Prefix(List<WorldGenerator.River> rivers)
        {
            GeneratorDispatcher.FilterRivers(rivers);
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
            GeneratorDispatcher.AdjustBiomeHeight(biome, wx, wy, ref __result);
        }
    }

    [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.GenerateLocations))]
    internal static class ZoneSystemGenerateLocationsPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ZoneSystem __instance)
        {
            GeneratorDispatcher.GenerateLocations(__instance);
        }
    }

    [HarmonyPatch(typeof(ZoneSystem), "ClearNonPlacedLocations")]
    internal static class ZoneSystemClearNonPlacedLocationsPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            GeneratorDispatcher.OnLocationsCleared();
        }
    }
}
