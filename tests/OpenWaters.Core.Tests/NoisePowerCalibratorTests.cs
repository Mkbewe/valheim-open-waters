using System;

namespace OpenWaters.Core.Tests;

public class NoisePowerCalibratorTests
{
    private sealed class WaveNoise : INoise
    {
        public float Perlin(double x, double y)
        {
            return 0.5f + 0.5f * (float)(Math.Sin(x * 1.7d) * Math.Cos(y * 1.3d));
        }
    }

    [Fact]
    public void CreateCalibrationConfig_DropsStartIslandAndPower()
    {
        NoiseFieldConfig source = new NoiseFieldConfig
        {
            LandFraction = 0.35f,
            FrequencyScale = 0.7f,
            DetailDamping = 0.35f,
            IslandMaskStrength = 0.2f,
            IslandMaskScale = 0.7f,
            NoisePower = 2f,
            SmallStartIsland = true,
            SmallStartScale = 1.5f,
            SmallStartSizeScale = 1.3f
        };

        NoiseFieldConfig calibration = NoisePowerCalibrator.CreateCalibrationConfig(source);

        Assert.False(calibration.SmallStartIsland);
        Assert.Equal(LandReduction.MinPower, calibration.NoisePower);
        Assert.Equal(0.35f, calibration.LandFraction);
        Assert.Equal(0.7f, calibration.FrequencyScale);
        Assert.Equal(0.2f, calibration.IslandMaskStrength);
        Assert.True(source.SmallStartIsland, "the original config must stay untouched");
        Assert.Equal(2f, source.NoisePower);
    }

    [Fact]
    public void Calibrate_IsIndependentOfSmallStartIsland()
    {
        INoise noise = new WaveNoise();
        NoiseFieldConfig vanilla = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            DetailDamping = 1f,
            LandFraction = 1f
        };
        NoiseField vanillaField = new NoiseField(noise, vanilla);
        Func<float, float, bool> isVanillaLand =
            (wx, wy) => vanillaField.BaseHeight(wx, wy) > LandCalibrator.VisibleLandThreshold;

        NoiseFieldConfig plain = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            DetailDamping = 1f,
            LandFraction = 0.35f
        };
        NoiseFieldConfig withIsland = plain.Clone();
        withIsland.SmallStartIsland = true;
        withIsland.SmallStartScale = 1f;
        withIsland.SmallStartSizeScale = 1f;
        withIsland.SmallStartShape = 0.5f;
        withIsland.SmallStartVariant = 0.5f;

        float plainPower = NoisePowerCalibrator.Calibrate(
            plain, noise, 3000f, isVanillaLand, 0.35f);
        float islandPower = NoisePowerCalibrator.Calibrate(
            withIsland, noise, 3000f, isVanillaLand, 0.35f);

        Assert.Equal(plainPower, islandPower, 5);
    }

    [Fact]
    public void Calibrate_MakesLandFractionAnApproximateTarget()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            DetailDamping = 1f,
            LandFraction = 0.5f
        };
        INoise noise = new WaveNoise();
        NoiseFieldConfig vanillaConfig = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            DetailDamping = 1f,
            LandFraction = 1f
        };
        NoiseField vanillaField = new NoiseField(noise, vanillaConfig);
        Func<float, float, bool> isVanillaLand =
            (wx, wy) => vanillaField.BaseHeight(wx, wy) > LandCalibrator.VisibleLandThreshold;

        float power = NoisePowerCalibrator.Calibrate(
            config, noise, 3000f, isVanillaLand, 0.5f);
        Assert.InRange(power, LandReduction.MinPower, LandReduction.MaxPower);

        LandCalibrator baseline = new LandCalibrator(3000f);
        baseline.Run(new NoiseField(noise, config), isVanillaLand);
        double baselineShare = (double)baseline.ActualLand / baseline.VanillaLand;

        LandReduction.Configure(config, power);
        LandCalibrator calibrator = new LandCalibrator(3000f);
        calibrator.Run(new NoiseField(noise, config), isVanillaLand);

        // ShapeHeight protects the mountain band, so very aggressive targets
        // stop at an achievable floor instead of matching exactly.
        double share = (double)calibrator.ActualLand / calibrator.VanillaLand;
        Assert.True(share < baselineShare, "calibration must reduce the land share");
        Assert.InRange(share, 0.47d, 0.53d);
    }
}
