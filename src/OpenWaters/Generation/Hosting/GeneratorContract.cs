#nullable disable
using System.Collections.Generic;

namespace OpenWaters
{
    /// <summary>
    /// Identifies the world being generated and the host environment.
    /// Providers receive this when the host creates a session for a world.
    /// </summary>
    public sealed class GeneratorContext
    {
        public World World { get; }
        public string SeedName { get; }
        public long Seed { get; }
        public bool IsPreview { get; }
        public bool IsDedicatedServer { get; }

        public GeneratorContext(
            World world,
            string seedName,
            long seed,
            bool isPreview,
            bool isDedicatedServer)
        {
            World = world;
            SeedName = seedName;
            Seed = seed;
            IsPreview = isPreview;
            IsDedicatedServer = isDedicatedServer;
        }
    }

    /// <summary>
    /// Describes a world generator that can be selected by the host.
    /// Providers must not add their own Harmony patches; the host owns them
    /// and dispatches calls to the active session.
    /// </summary>
    public interface IGeneratorProvider
    {
        string Id { get; }
        string DisplayName { get; }
        int Version { get; }
        bool IsAvailable { get; }
        IGeneratorSession CreateSession(GeneratorContext context);
    }

    /// <summary>
    /// Per-world generation session owned by a provider.
    /// Hook methods return false / do nothing when the provider does not
    /// override that step, so the host keeps the vanilla implementation.
    /// </summary>
    public interface IGeneratorSession
    {
        void Initialize();
        void Build(WorldGenerator generator);

        bool TryGetBaseHeight(float wx, float wy, bool menuTerrain, out float value);
        void AdjustBaseHeight(float wx, float wy, bool menuTerrain, ref float value);

        bool TryGetBiome(
            float wx,
            float wy,
            float oceanLevel,
            bool waterAlwaysOcean,
            Heightmap.Biome original,
            out Heightmap.Biome biome);
        void AdjustBiomeHeight(
            Heightmap.Biome biome, float wx, float wy, ref float value);

        void FilterRivers(List<WorldGenerator.River> rivers);
        void GenerateLocations(ZoneSystem zoneSystem);
        void OnLocationsCleared();

        void Tick();
        void Cancel();
        void Reset();
    }
}
