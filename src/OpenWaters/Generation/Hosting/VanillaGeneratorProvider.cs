namespace OpenWaters
{
    internal sealed class VanillaGeneratorProvider : IGeneratorProvider
    {
        public const string ProviderId = GeneratorRegistry.VanillaId;
        public const int ProviderVersion = 1;

        public string Id => ProviderId;

        public string DisplayName => "Vanilla";

        public int Version => ProviderVersion;

        public bool IsAvailable => true;

        public IGeneratorSession CreateSession(GeneratorContext context)
        {
            return new VanillaGeneratorSession(context);
        }
    }

    internal sealed class VanillaGeneratorSession : IGeneratorSession
    {
        private readonly GeneratorContext _context;

        public VanillaGeneratorSession(GeneratorContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            // Clear any Open Waters state left by a previous world, but do not
            // apply settings or alter vanilla generation.
            NoiseModifier.ResetForVanilla(_context.World);
        }

        public void Build(WorldGenerator generator)
        {
        }

        public bool TryGetBaseHeight(
            float wx, float wy, bool menuTerrain, out float value)
        {
            value = 0f;
            return false;
        }

        public void AdjustBaseHeight(
            float wx, float wy, bool menuTerrain, ref float value)
        {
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
            return false;
        }

        public void AdjustBiomeHeight(
            Heightmap.Biome biome, float wx, float wy, ref float value)
        {
        }

        public void FilterRivers(System.Collections.Generic.List<WorldGenerator.River> rivers)
        {
        }

        public void GenerateLocations(ZoneSystem zoneSystem)
        {
        }

        public void OnLocationsCleared()
        {
        }

        public void Tick()
        {
        }

        public void Cancel()
        {
        }

        public void Reset()
        {
        }
    }
}
