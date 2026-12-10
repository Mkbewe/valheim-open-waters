namespace OpenWaters.Core.Tests;

public class WorldSettingsTests
{
    [Fact]
    public void VanillaWithSmallIsland_KeepsVanillaGlobalTuning()
    {
        // Small island may only replace the centre; outside it the world must
        // stay vanilla. A hand-built tuning set must not leak any effective
        // value into a Vanilla world.
        GenerationTuning tuning = PresetTuning.Medium.Copy();
        tuning.IslandMaskStrength = 0.9f;
        WorldSettings settings = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 0, false,
            tuning: tuning, smallStartIsland: true, useCustomValues: true);

        Assert.Equal(1f, settings.LandFraction);
        Assert.Equal(1f, settings.FrequencyScale);
        Assert.Equal(1f, settings.DetailDamping);
        Assert.Equal(0f, settings.IslandMaskStrength);
        Assert.Equal(0f, settings.Tuning.IslandMaskStrength);
        Assert.False(settings.UseCustomValues);
        Assert.False(settings.AppliesTuning);
        Assert.True(settings.AffectsGeneration);
    }

    [Fact]
    public void Vanilla_DefaultSettingsUseNeutralGlobalTuning()
    {
        WorldSettings settings = WorldSettings.Vanilla;

        Assert.Equal(1f, settings.FrequencyScale);
        Assert.Equal(1f, settings.DetailDamping);
        Assert.Equal(0f, settings.IslandMaskStrength);
    }

    [Fact]
    public void EachPreset_CopiesItsOwnEffectiveValues()
    {
        WorldSettings low = new WorldSettings(WorldSettings.LowIslands, 10000, 0, 0, false);
        WorldSettings medium = new WorldSettings(WorldSettings.MediumIslands, 10000, 0, 0, false);
        WorldSettings high = new WorldSettings(WorldSettings.HighIslands, 10000, 0, 0, false);

        Assert.Equal(0.35f, low.LandFraction);
        Assert.Equal(0.70f, low.FrequencyScale);
        Assert.Equal(PresetTuning.Low.IslandMaskStrength, low.IslandMaskStrength);
        Assert.Equal(low.Tuning.IslandMaskStrength, low.IslandMaskStrength);

        Assert.Equal(0.50f, medium.LandFraction);
        Assert.Equal(PresetTuning.Medium.IslandMaskStrength, medium.IslandMaskStrength);

        Assert.Equal(0.70f, high.LandFraction);
        Assert.Equal(PresetTuning.High.IslandMaskStrength, high.IslandMaskStrength);
    }

    [Fact]
    public void TuningSnapshot_DoesNotMutateSettings()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 0, false);
        GenerationTuning snapshot = settings.Tuning;
        snapshot.LandFraction = 0.01f;

        Assert.Equal(0.35f, settings.LandFraction);
    }

    [Fact]
    public void EffectiveSet_IsIndependentOfThePresetId()
    {
        GenerationTuning tuning = PresetTuning.Low.Copy();
        tuning.LandFraction = 0.9f;
        WorldSettings custom = new WorldSettings(
            WorldSettings.HighIslands, 10000, 0, 0, false,
            tuning: tuning, useCustomValues: true);

        Assert.Equal(0.9f, custom.LandFraction);
        Assert.Equal(PresetTuning.Low.FrequencyScale, custom.FrequencyScale);
        Assert.True(custom.AppliesTuning);
    }
}
