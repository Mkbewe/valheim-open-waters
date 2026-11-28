namespace OpenWaters.Core.Tests;

public class LocationRulesTests
{
    [Fact]
    public void MountainCaveRule_UsesPresetAltitudeAndDistance()
    {
        WorldSettings few = new WorldSettings(
            WorldSettings.FewIslands, 9000, 0, 0, false,
            fewMountainCaveAltitude: 85f, fewMountainCaveDistance: 150f);

        Assert.True(LocationRules.TryGet("MountainCave02", out LocationRule rule));
        Assert.True(rule.SetDistance);
        Assert.Equal(85f, rule.Altitude(few));
        Assert.Equal(150f, few.MountainCaveMinDistance);
    }

    [Fact]
    public void UnknownLocation_IsIgnored()
    {
        Assert.False(LocationRules.TryGet("DragonqueenAltar", out _));
        Assert.True(LocationRules.TryGet("dragonqueen", out LocationRule rule));
        Assert.False(rule.SetDistance);
    }
}
