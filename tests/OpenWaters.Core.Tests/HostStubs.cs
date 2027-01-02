// Minimal stand-ins for the Valheim types referenced by the host contract.
// The host contract, registry and dispatcher source files are linked into this
// test project so their logic can be tested without the game assemblies.

public static class Heightmap
{
    [System.Flags]
    public enum Biome
    {
        None = 0,
        Meadows = 1,
        BlackForest = 2,
        Swamp = 4,
        Mountain = 8,
        Plains = 16,
        Mistlands = 32,
        AshLands = 64,
        DeepNorth = 128,
        Ocean = 256,
    }
}

public class World
{
}

public class WorldGenerator
{
    public class River
    {
    }
}

public class ZoneSystem
{
}
