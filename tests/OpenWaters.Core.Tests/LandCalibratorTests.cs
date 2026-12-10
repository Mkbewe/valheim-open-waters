namespace OpenWaters.Core.Tests;

public class LandCalibratorTests
{
    private sealed class ConstantNoise : INoise
    {
        public float Perlin(double x, double y) => 0.5f;
    }

    private static NoiseField CreateField(float landFraction)
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            LandFraction = landFraction,
            DetailDamping = 1f
        };
        LandReduction.Configure(config, 1f + (float)Math.Pow(1f - landFraction, 1.85f) * 1.12f);
        return new NoiseField(new ConstantNoise(), config);
    }

    [Fact]
    public void FullLandFraction_DoesNotLowerTerrain()
    {
        LandCalibrator calibrator = new LandCalibrator(3000f);
        calibrator.Run(CreateField(1f), (wx, wy) => true);
        Assert.Equal(calibrator.VanillaLand, calibrator.ReportedTargetLand);
        Assert.True(calibrator.ActualLand > 0);
    }

    [Fact]
    public void ReducedLandFraction_LowersTerrain()
    {
        LandCalibrator calibrator = new LandCalibrator(3000f);
        calibrator.Run(CreateField(0.5f), (wx, wy) => true);
        Assert.True(calibrator.ReportedTargetLand < calibrator.VanillaLand);
        Assert.True(calibrator.ActualLand < calibrator.VanillaLand);
    }
}
