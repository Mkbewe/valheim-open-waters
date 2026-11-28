namespace OpenWaters.Core.Tests;

public class LocationNamesTests
{
    [Fact]
    public void SpawnerNames_MapToBossNames()
    {
        Assert.Equal("Queen", LocationNames.Canonical("StoneSpawner:TheQueen"));
        Assert.Equal("Fader", LocationNames.Canonical("StoneSpawner:Fader"));
        Assert.Equal("Fader", LocationNames.Canonical("FaderLocation"));
        Assert.Equal("Queen", LocationNames.Canonical("Mistlands_DvergrBossEntrance1"));
    }

    [Fact]
    public void OrdinaryNames_AreUnchanged()
    {
        Assert.Equal("Hildir_cave", LocationNames.Canonical("Hildir_cave"));
        Assert.Equal("Dragonqueen", LocationNames.Canonical("Dragonqueen"));
        Assert.Equal("MountainCave02", LocationNames.Canonical("MountainCave02"));
    }
}
