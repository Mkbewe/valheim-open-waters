namespace OpenWaters.Core.Tests;

public class LocationRulesTests
{
    [Fact]
    public void MountainCaveRule_UsesPresetAltitudeAndDistance()
    {
        WorldSettings low = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false,
            lowMountainCaveAltitude: 85f, lowMountainCaveDistance: 150f);

        Assert.True(LocationRules.TryGet("MountainCave02", out LocationRule rule));
        Assert.True(rule.SetDistance);
        Assert.Equal(85f, rule.Altitude(low));
        Assert.Equal(150f, low.MountainCaveMinDistance);
    }

    [Fact]
    public void HighPreset_UsesHighLocationAltitudes()
    {
        WorldSettings high = new WorldSettings(
            WorldSettings.HighIslands, 9000, 0, 0, false,
            highDragonqueenAltitude: 81f,
            highHildirCaveAltitude: 151f,
            highMountainRunestoneAltitude: 91f);

        Assert.True(LocationRules.TryGet("Dragonqueen", out LocationRule dragonqueen));
        Assert.True(LocationRules.TryGet("Hildir_cave", out LocationRule hildir));
        Assert.True(LocationRules.TryGet("Runestone_Mountains", out LocationRule runestone));

        Assert.Equal(81f, dragonqueen.Altitude(high));
        Assert.Equal(151f, hildir.Altitude(high));
        Assert.Equal(91f, runestone.Altitude(high));
    }

    [Fact]
    public void UnknownLocation_IsIgnored()
    {
        Assert.False(LocationRules.TryGet("DragonqueenAltar", out _));
        Assert.True(LocationRules.TryGet("dragonqueen", out LocationRule rule));
        Assert.False(rule.SetDistance);
    }
}
