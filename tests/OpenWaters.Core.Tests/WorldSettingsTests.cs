namespace OpenWaters.Core.Tests;

public class WorldSettingsTests
{
    [Fact]
    public void VanillaWithSmallIsland_KeepsVanillaGlobalTuning()
    {
        // Small island may only replace the centre; outside it the world must
        // stay vanilla. The advanced mask/power overrides must not leak in.
        WorldSettings settings = new WorldSettings(
            WorldSettings.VanillaIslands, 10000, 0, 0, false,
            smallStartIsland: true,
            noisePowerOverride: 2.5f,
            islandMaskStrength: 0.9f);

        Assert.Equal(1f, settings.LandFraction);
        Assert.Equal(1f, settings.FrequencyScale);
        Assert.Equal(1f, settings.DetailDamping);
        Assert.Equal(0f, settings.EffectiveIslandMaskStrength);
        Assert.Equal(0f, settings.EffectiveNoisePowerOverride);
    }

    [Fact]
    public void Vanilla_DefaultSettingsUseNeutralGlobalTuning()
    {
        WorldSettings settings = WorldSettings.Vanilla;

        Assert.Equal(1f, settings.FrequencyScale);
        Assert.Equal(1f, settings.DetailDamping);
        Assert.Equal(0f, settings.EffectiveIslandMaskStrength);
        Assert.Equal(0f, settings.EffectiveNoisePowerOverride);
    }

    [Fact]
    public void FewAndMedium_KeepTheirPresetAndAdvancedTuning()
    {
        WorldSettings few = new WorldSettings(
            WorldSettings.FewIslands, 10000, 0, 0, false,
            noisePowerOverride: 2.5f,
            islandMaskStrength: 0.9f);
        WorldSettings medium = new WorldSettings(
            WorldSettings.MediumIslands, 10000, 0, 0, false,
            noisePowerOverride: 2.5f,
            islandMaskStrength: 0.9f);

        Assert.Equal(0.35f, few.LandFraction);
        Assert.Equal(0.60f, few.FrequencyScale);
        Assert.Equal(0.35f, few.DetailDamping);
        Assert.Equal(0.9f, few.EffectiveIslandMaskStrength);
        Assert.Equal(2.5f, few.EffectiveNoisePowerOverride);

        Assert.Equal(0.50f, medium.LandFraction);
        Assert.Equal(0.70f, medium.FrequencyScale);
        Assert.Equal(0.35f, medium.DetailDamping);
        Assert.Equal(0.9f, medium.EffectiveIslandMaskStrength);
        Assert.Equal(2.5f, medium.EffectiveNoisePowerOverride);
    }
}
