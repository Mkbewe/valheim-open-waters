#nullable disable
using System.Collections.Generic;

namespace OpenWaters
{
    /// <summary>
    /// Host dispatch layer. Harmony patches call these methods once and the
    /// active provider session decides whether to override or post-process
    /// the vanilla result.
    /// </summary>
    internal static class GeneratorDispatcher
    {
        public static bool Initialize(string generatorId, GeneratorContext context)
        {
            if (!GeneratorRegistry.Activate(generatorId, context, out IGeneratorSession session))
            {
                return false;
            }
            session.Initialize();
            return true;
        }

        public static void Build(WorldGenerator generator)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.Build(generator);
            }
        }

        public static bool TryGetBaseHeight(
            float wx, float wy, bool menuTerrain, out float value)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null &&
                session.TryGetBaseHeight(wx, wy, menuTerrain, out value))
            {
                return true;
            }
            value = 0f;
            return false;
        }

        public static void AdjustBaseHeight(
            float wx, float wy, bool menuTerrain, ref float value)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.AdjustBaseHeight(wx, wy, menuTerrain, ref value);
            }
        }

        public static bool TryGetBiome(
            float wx,
            float wy,
            float oceanLevel,
            bool waterAlwaysOcean,
            Heightmap.Biome original,
            out Heightmap.Biome biome)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null &&
                session.TryGetBiome(
                    wx, wy, oceanLevel, waterAlwaysOcean, original, out biome))
            {
                return true;
            }
            biome = original;
            return false;
        }

        public static void AdjustBiomeHeight(
            Heightmap.Biome biome, float wx, float wy, ref float value)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.AdjustBiomeHeight(biome, wx, wy, ref value);
            }
        }

        public static void FilterRivers(List<WorldGenerator.River> rivers)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.FilterRivers(rivers);
            }
        }

        public static void GenerateLocations(ZoneSystem zoneSystem)
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.GenerateLocations(zoneSystem);
            }
        }

        public static void OnLocationsCleared()
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.OnLocationsCleared();
            }
        }

        public static void Tick()
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.Tick();
            }
        }

        public static void Cancel()
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.Cancel();
            }
        }

        public static void Reset()
        {
            IGeneratorSession session = GeneratorRegistry.ActiveSession;
            if (session != null)
            {
                session.Reset();
            }
        }
    }
}
