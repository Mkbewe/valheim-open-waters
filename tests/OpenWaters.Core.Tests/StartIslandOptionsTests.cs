namespace OpenWaters.Core.Tests;

public class StartIslandOptionsTests
{
    [Fact]
    public void NoOptions_DoNotApply()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 0, false);

        Assert.False(StartIslandOptions.Apply(settings));
    }

    [Fact]
    public void SmallStartIsland_AloneApplies()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 0, false, smallStartIsland: true);

        Assert.True(StartIslandOptions.Apply(settings));
        Assert.True(settings.AffectsGeneration);
    }

    [Fact]
    public void SmallStartIsland_ForcesMeadowsRegardlessOfMaxBiomes()
    {
        WorldSettings smallWithTwoBiomes = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 2, false, smallStartIsland: true);
        WorldSettings smallWithoutLimit = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 0, false, smallStartIsland: true);
        WorldSettings noSmall = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 2, false);

        Assert.True(StartIslandOptions.ForceMeadows(smallWithTwoBiomes));
        Assert.True(StartIslandOptions.ForceMeadows(smallWithoutLimit));
        Assert.False(StartIslandOptions.ForceMeadows(noSmall));
    }

    [Fact]
    public void MountainsAndBiomeLimit_StillApply()
    {
        WorldSettings mountains = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 0, true);
        WorldSettings biome = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 1, false);

        Assert.True(StartIslandOptions.Apply(mountains));
        Assert.True(StartIslandOptions.Apply(biome));
    }
}
