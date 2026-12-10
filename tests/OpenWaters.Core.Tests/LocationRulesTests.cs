namespace OpenWaters.Core.Tests;

public class LocationRulesTests
{
    [Fact]
    public void MountainCaveRule_UsesEffectiveAltitudeAndDistance()
    {
        GenerationTuning tuning = PresetTuning.Low.Copy();
        tuning.MountainCaveMinAltitude = 85f;
        tuning.MountainCaveMinDistance = 150f;
        WorldSettings low = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false, tuning: tuning);

        Assert.True(LocationRules.TryGet("MountainCave02", out LocationRule rule));
        Assert.True(rule.SetDistance);
        Assert.Equal(85f, rule.Altitude(low));
        Assert.Equal(150f, low.MountainCaveMinDistance);
    }

    [Fact]
    public void CustomValues_UseEffectiveLocationAltitudes()
    {
        GenerationTuning tuning = PresetTuning.High.Copy();
        tuning.DragonqueenMinAltitude = 81f;
        tuning.HildirCaveMinAltitude = 151f;
        tuning.MountainRunestoneMinAltitude = 91f;
        WorldSettings custom = new WorldSettings(
            WorldSettings.HighIslands, 9000, 0, 0, false,
            tuning: tuning, useCustomValues: true);

        Assert.True(LocationRules.TryGet("Dragonqueen", out LocationRule dragonqueen));
        Assert.True(LocationRules.TryGet("Hildir_cave", out LocationRule hildir));
        Assert.True(LocationRules.TryGet("Runestone_Mountains", out LocationRule runestone));

        Assert.Equal(81f, dragonqueen.Altitude(custom));
        Assert.Equal(151f, hildir.Altitude(custom));
        Assert.Equal(91f, runestone.Altitude(custom));
    }

    [Fact]
    public void UnknownLocation_IsIgnored()
    {
        Assert.False(LocationRules.TryGet("DragonqueenAltar", out _));
        Assert.True(LocationRules.TryGet("dragonqueen", out LocationRule rule));
        Assert.False(rule.SetDistance);
    }
}
