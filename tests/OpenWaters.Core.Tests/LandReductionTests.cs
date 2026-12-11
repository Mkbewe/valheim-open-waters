namespace OpenWaters.Core.Tests;

public class LandReductionTests
{
    private sealed class LayerNoise : INoise
    {
        private readonly float _value;

        public LayerNoise(float value)
        {
            _value = value;
        }

        public float Perlin(double x, double y)
        {
            return x < 100d ? (x < 51.7d ? 0.9f : 0.3f) : _value;
        }
    }

    private sealed class CoordNoise : INoise
    {
        public float Perlin(double x, double y)
        {
            return 0.5f + 0.5f * (float)Math.Sin(x * 3d);
        }
    }

    private sealed class YNoise : INoise
    {
        public float Perlin(double x, double y)
        {
            return 0.5f + 0.5f * (float)Math.Sin(y * 3d);
        }
    }

    private static NoiseFieldConfig Config(float landFraction)
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            LandFraction = landFraction,
            DetailDamping = 1f
        };
        LandReduction.Configure(config, landFraction, WorldSettings.LowIslands);
        return config;
    }

    private static NoiseField Field(float noiseValue, float landFraction = 0.35f)
    {
        return new NoiseField(new LayerNoise(noiseValue), Config(landFraction));
    }

    [Fact]
    public void NoisePower_DerivesFromLandFraction()
    {
        NoiseFieldConfig low = new NoiseFieldConfig();
        NoiseFieldConfig medium = new NoiseFieldConfig();
        NoiseFieldConfig high = new NoiseFieldConfig();
        LandReduction.Configure(low, 0.35f, WorldSettings.LowIslands);
        LandReduction.Configure(medium, 0.50f, WorldSettings.MediumIslands);
        LandReduction.Configure(high, 0.70f, WorldSettings.HighIslands);

        Assert.True(low.NoisePower > medium.NoisePower);
        Assert.True(medium.NoisePower > high.NoisePower);
        Assert.InRange(high.NoisePower, 1.09f, 1.10f);
    }

    [Fact]
    public void PowerSlope_IsPerPreset()
    {
        NoiseFieldConfig low = new NoiseFieldConfig();
        NoiseFieldConfig medium = new NoiseFieldConfig();
        LandReduction.Configure(low, 0.35f, WorldSettings.LowIslands);
        LandReduction.Configure(medium, 0.50f, WorldSettings.MediumIslands);

        Assert.Equal(1.12f, LandReduction.SlopeFor(WorldSettings.LowIslands));
        Assert.Equal(1.08f, LandReduction.SlopeFor(WorldSettings.MediumIslands));
        Assert.Equal(0.85f, LandReduction.SlopeFor(WorldSettings.HighIslands));
        Assert.InRange(low.NoisePower, 1.49f, 1.52f);
        Assert.InRange(medium.NoisePower, 1.28f, 1.32f);
    }

    [Fact]
    public void PowerOverrideBelowOne_IsIgnored()
    {
        Assert.Equal(0f, LandReduction.NormalizePower(0.5f));
        Assert.Equal(1.8f, LandReduction.NormalizePower(1.8f));

        NoiseFieldConfig config = new NoiseFieldConfig();
        LandReduction.Configure(config, 0.35f, WorldSettings.LowIslands, 0.5f);
        Assert.InRange(config.NoisePower, 1.49f, 1.52f);
    }

    [Fact]
    public void SmallStartShaping_LeavesRestOfWorldIntact()
    {
        const float value = 0.5f;

        Assert.Equal(0.3f, NoiseField.ShapeSmallCluster(value, 0.3f, 0f, 900f), 4);
        Assert.Equal(0.3f, NoiseField.ShapeSmallCluster(value, 0.3f, 500f, 900f), 4);
        Assert.Equal(value, NoiseField.ShapeSmallCluster(value, 0.3f, 2000f, 900f), 4);
        Assert.InRange(
            NoiseField.ShapeSmallCluster(value, 0.3f, 900f, 900f),
            Math.Min(value, 0.3f), Math.Max(value, 0.3f));
    }

    private static NoiseField SmallStartField(float sizeScale, float variant = 0.5f)
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            FrequencyScale = 0.60f,
            LandFraction = 0.35f,
            DetailDamping = 0.35f,
            IslandMaskStrength = 0.20f,
            IslandMaskScale = 0.70f,
            SmallStartIsland = true,
            SmallStartScale = 1f,
            SmallStartSizeScale = sizeScale,
            SmallStartVariant = variant
        };
        LandReduction.Configure(config, config.LandFraction, WorldSettings.LowIslands);
        return new NoiseField(new LayerNoise(0.6f), config);
    }

    private static float CoastExtent(NoiseField field, float dx, float dy)
    {
        for (float distance = 100f; distance <= 1400f; distance += 10f)
        {
            if (field.BaseHeight(dx * distance, dy * distance) <=
                LandCalibrator.VisibleLandThreshold)
            {
                return distance;
            }
        }
        return 1400f;
    }

    [Fact]
    public void SmallStartIsland_CentreIsAboveLandThreshold()
    {
        NoiseField field = SmallStartField(1f);

        Assert.True(field.BaseHeight(0f, 0f) > LandCalibrator.VisibleLandThreshold);
    }

    [Fact]
    public void LargerSizeScale_WidensTheIsland()
    {
        float small = SmallStartField(0.5f).BaseHeight(300f, 0f);
        float large = SmallStartField(2f).BaseHeight(300f, 0f);

        Assert.True(large >= small);
    }

    [Fact]
    public void SmallStartVariant_ChangesTheFootprint()
    {
        // A second seed-derived value must change the silhouette, not only
        // rotate the same circular footprint.
        NoiseField round = SmallStartField(1f, 0f);
        NoiseField elongated = SmallStartField(1f, 1f);

        float eastRound = CoastExtent(round, 1f, 0f);
        float eastElongated = CoastExtent(elongated, 1f, 0f);
        float northRound = CoastExtent(round, 0f, 1f);
        float northElongated = CoastExtent(elongated, 0f, 1f);

        Assert.True(Math.Abs(eastRound - eastElongated) > 20f);
        Assert.True(Math.Abs(northRound - northElongated) > 20f);
    }

    [Fact]
    public void SizeScaleBounds_KeepCentreAsLand()
    {
        Assert.True(SmallStartField(0.5f).BaseHeight(0f, 0f) >
                    LandCalibrator.VisibleLandThreshold);
        Assert.True(SmallStartField(2f).BaseHeight(0f, 0f) >
                    LandCalibrator.VisibleLandThreshold);
        Assert.True(SmallStartField(2f).BaseHeight(150f, 0f) >=
                    SmallStartField(0.5f).BaseHeight(150f, 0f));
    }

    [Fact]
    public void ShapeHeight_RestoresMountainBand_KeepsLowlandsReduced()
    {
        Assert.InRange(NoiseField.ShapeHeight(0.50f, 1.505f, 1f), 0.39f, 0.42f);
        Assert.InRange(NoiseField.ShapeHeight(0.60f, 1.505f, 1f), 0.58f, 0.60f);
        Assert.Equal(0.80f, NoiseField.ShapeHeight(0.80f, 1.505f, 1f), 4);
        Assert.True(NoiseField.ShapeHeight(0.25f, 1.505f, 1f) < 0.15f);
        Assert.Equal(0.50f, NoiseField.ShapeHeight(0.50f, 1.505f, 0f), 4);
    }

    [Fact]
    public void FullLand_DisablesTransform()
    {
        NoiseFieldConfig config = new NoiseFieldConfig();
        LandReduction.Configure(config, 1f, WorldSettings.LowIslands);

        Assert.Equal(1f, config.NoisePower);
    }

    [Fact]
    public void PowerOverride_ReplacesDerivedExponent()
    {
        NoiseFieldConfig config = new NoiseFieldConfig();
        LandReduction.Configure(config, 0.35f, WorldSettings.LowIslands, 1.8f);

        Assert.Equal(1.8f, config.NoisePower);
    }

    [Fact]
    public void NoisePower_LowersLowTerrain_AndKeepsHighPeaks()
    {
        NoiseFieldConfig plainConfig = new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            LandFraction = 0.35f,
            DetailDamping = 1f
        };
        float lowBase = new NoiseField(new LayerNoise(0.25f), plainConfig)
            .BaseHeight(3000f, 0f);
        float highBase = new NoiseField(new LayerNoise(0.9f), plainConfig)
            .BaseHeight(3000f, 0f);

        NoiseFieldConfig config = Config(0.35f);
        float lowNoise = new NoiseField(new LayerNoise(0.25f), config).BaseHeight(3000f, 0f);
        float highNoise = new NoiseField(new LayerNoise(0.9f), config).BaseHeight(3000f, 0f);

        Assert.True(lowNoise < lowBase - 0.01f);
        Assert.Equal(highBase, highNoise, 5);
    }

    [Fact]
    public void NoiseTransform_LeavesSpawnAreaUnchanged()
    {
        NoiseFieldConfig config = Config(0.35f);
        NoiseField plain = new NoiseField(new LayerNoise(0.25f), config);
        NoiseFieldConfig changed = config.Clone();
        changed.IslandMaskStrength = 0.5f;
        NoiseField boosted = new NoiseField(new LayerNoise(0.25f), changed);

        Assert.Equal(plain.BaseHeight(0f, 0f), boosted.BaseHeight(0f, 0f), 5);
    }

    [Fact]
    public void IslandMask_VariesLandDensity()
    {
        NoiseFieldConfig plain = Config(0.35f);
        NoiseFieldConfig masked = plain.Clone();
        masked.IslandMaskStrength = 0.5f;

        NoiseField plainField = new NoiseField(new CoordNoise(), plain);
        NoiseField maskedField = new NoiseField(new CoordNoise(), masked);
        float maxDifference = 0f;
        for (float wx = 2000f; wx <= 9000f; wx += 500f)
        {
            maxDifference = Math.Max(maxDifference,
                Math.Abs(plainField.BaseHeight(wx, 0f) - maskedField.BaseHeight(wx, 0f)));
        }

        Assert.True(maxDifference > 0.01f);
    }

    [Fact]
    public void IslandMask_IsMirroredAcrossEquator()
    {
        NoiseFieldConfig plain = Config(0.35f);
        NoiseFieldConfig masked = plain.Clone();
        masked.IslandMaskStrength = 0.5f;

        NoiseField plainField = new NoiseField(new YNoise(), plain);
        NoiseField maskedField = new NoiseField(new YNoise(), masked);
        float north = plainField.BaseHeight(3000f, 8000f) -
                      maskedField.BaseHeight(3000f, 8000f);
        float south = plainField.BaseHeight(3000f, -8000f) -
                      maskedField.BaseHeight(3000f, -8000f);

        Assert.True(Math.Abs(north) > 0.001f);
        Assert.InRange(Math.Abs(north - south), 0f, 0.03f);
    }

    [Fact]
    public void LandCalibrator_MeetsTargetApproximately()
    {
        NoiseField field = Field(0.6f, 0.35f);
        LandCalibrator calibrator = new LandCalibrator(1000f);
        calibrator.Run(field, (wx, wy) => true);

        float ratio = (float)calibrator.ActualLand / calibrator.VanillaLand;
        Assert.InRange(ratio, 0.25f, 0.42f);
    }

    [Fact]
    public void LandCalibrator_CountsHeightsAboveDiagnosticThresholds()
    {
        NoiseField field = Field(0.9f);
        LandCalibrator calibrator = new LandCalibrator(500f);
        calibrator.Run(field, (wx, wy) => true);

        int low = calibrator.CountAbove(0.4f);
        int high = calibrator.CountAbove(0.8f);

        Assert.True(low > 0);
        Assert.True(high <= low);
    }

    [Fact]
    public void LandCalibrator_UsesNoOffset()
    {
        NoiseField field = Field(0.5f);
        LandCalibrator calibrator = new LandCalibrator(1000f);
        calibrator.Run(field, (wx, wy) => true);

        Assert.True(calibrator.ActualLand < calibrator.VanillaLand);
    }
}
