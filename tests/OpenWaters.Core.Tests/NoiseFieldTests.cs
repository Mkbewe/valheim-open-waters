namespace OpenWaters.Core.Tests;

public class NoiseFieldTests
{
    private sealed class ConstantNoise : INoise
    {
        public float Perlin(double x, double y) => 0.5f;
    }

    private static NoiseField CreateField()
    {
        return new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            FrequencyScale = 1f,
            LandFraction = 1f,
            DetailDamping = 1f
        });
    }

    [Fact]
    public void BaseHeight_IsDeterministic()
    {
        NoiseField field = CreateField();
        float first = field.BaseHeight(120f, -340f);
        float second = field.BaseHeight(120f, -340f);
        Assert.Equal(first, second);
    }

    [Fact]
    public void BaseHeight_DropsAtWorldEdge()
    {
        NoiseField field = CreateField();
        float center = field.BaseHeight(0f, 0f);
        float edge = field.BaseHeight(10400f, 0f);
        Assert.True(edge < center);
    }

    [Fact]
    public void SmallStartBiomeRadius_CoversTheBlend()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        Assert.Equal(1000f, field.SmallStartRadius, 3);
        Assert.Equal(1250f, field.SmallStartBiomeRadius, 3);
        Assert.Equal(1600f, field.SmallStartClearanceRadius, 3);
    }

    [Fact]
    public void SmallStartBiomeRadius_TracksSeedScale()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 0.5f
        });

        Assert.Equal(500f, field.SmallStartRadius, 3);
        Assert.Equal(750f, field.SmallStartBiomeRadius, 3);
        Assert.Equal(800f, field.SmallStartClearanceRadius, 3);
    }

    private sealed class ClearanceNoise : INoise
    {
        public float Perlin(double x, double y)
        {
            // Feed the terrain stack a high, constant value and give the two
            // river-band samples different values so the band does not erase land.
            if (x > 40d)
            {
                return 0.9f;
            }
            return y - Math.Floor(y) < 0.2d ? 0.9f : 0.1f;
        }
    }

    private static NoiseField ClearanceField(bool smallStart)
    {
        return new NoiseField(new ClearanceNoise(), new NoiseFieldConfig
        {
            FrequencyScale = 0.60f,
            LandFraction = 1f,
            DetailDamping = 1f,
            SmallStartIsland = smallStart,
            SmallStartScale = 1f
        });
    }

    [Fact]
    public void SmallStartIsland_KeepsOtherLandBeyondTheWideWaterRing()
    {
        NoiseField original = ClearanceField(false);
        NoiseField shaped = ClearanceField(true);

        // Land this close to the island is cleared by the widened border.
        Assert.True(original.BaseHeight(1200f, 0f) > LandCalibrator.VisibleLandThreshold);
        Assert.True(shaped.BaseHeight(1200f, 0f) < LandCalibrator.VisibleLandThreshold);

        // The island itself keeps its size: land at the centre, water before 1000 m.
        Assert.True(shaped.BaseHeight(0f, 0f) > LandCalibrator.VisibleLandThreshold);
        Assert.True(shaped.BaseHeight(900f, 0f) < LandCalibrator.VisibleLandThreshold);

        // Past the clearance the original terrain comes back unchanged.
        Assert.Equal(original.BaseHeight(2200f, 0f), shaped.BaseHeight(2200f, 0f), 4);
    }

    private sealed class PeakNoise : INoise
    {
        public float Perlin(double x, double y) => 1f;
    }

    [Fact]
    public void SmallStartIsland_PeakIsLoweredAgain()
    {
        NoiseField field = new NoiseField(new PeakNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // With a flat peak noise the island reaches its ceiling at the centre.
        // 0.01 of base height is roughly 2 m, so 0.20 is another 2 m below 0.21.
        Assert.Equal(0.20f, field.BaseHeight(0f, 0f), 3);
    }

    private sealed class BeachPeakNoise : INoise
    {
        // Same island pattern as PeakNoise, but the cliff sample stays low so
        // the lowland beach branch is used.
        public float Perlin(double x, double y) => x > 1500d ? 0.5f : 1f;
    }

    [Fact]
    public void SmallStartIsland_LowlandKeepsTheSameCeiling()
    {
        NoiseField field = new NoiseField(new BeachPeakNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // The lowland branch must not lower the maximum height.
        Assert.Equal(0.20f, field.BaseHeight(0f, 0f), 3);
    }

    [Fact]
    public void SmallIslandLowland_KeepsWaterlineAndCeiling()
    {
        Assert.Equal(0.15f, NoiseField.SmallIslandLowland(0.15f), 4);
        Assert.Equal(0.22f, NoiseField.SmallIslandLowland(0.22f), 4);
        Assert.Equal(0.27f, NoiseField.SmallIslandLowland(0.27f), 4);

        // Typical inland heights are pulled down towards the waterline.
        Assert.InRange(NoiseField.SmallIslandLowland(0.25f), 0.22f, 0.25f);
        Assert.True(NoiseField.SmallIslandLowland(0.25f) < 0.25f);
    }

    [Fact]
    public void SmallStartRiverWeight_FadesAtTheClearanceEdge()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // The vanilla river-band carve is off across the whole cleared zone
        // and only comes back where the open ocean starts (1600 m + fade).
        Assert.Equal(0f, field.SmallStartRiverWeight(0f, 0f), 3);
        Assert.Equal(0f, field.SmallStartRiverWeight(700f, 0f), 3);
        Assert.Equal(0f, field.SmallStartRiverWeight(1400f, 0f), 3);
        Assert.InRange(field.SmallStartRiverWeight(1700f, 0f), 0.01f, 0.99f);
        Assert.Equal(1f, field.SmallStartRiverWeight(2000f, 0f), 3);
        Assert.Equal(1f, CreateField().SmallStartRiverWeight(0f, 0f), 3);
    }

    private sealed class LowNoise : INoise
    {
        public float Perlin(double x, double y) => 0.1f;
    }

    [Fact]
    public void SmallStartIsland_CoastalWaterKeepsTheBiome()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // 1200 m is in the cleared water ring. It must stay above the 0.02
        // Ocean threshold while remaining below the 0.15 waterline.
        Assert.InRange(field.BaseHeight(1200f, 0f), 0.02f, 0.15f);

        // A bay inside the island (no land at this spot) is shallow water too.
        NoiseField bay = new NoiseField(new LowNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });
        Assert.InRange(bay.BaseHeight(300f, 0f), 0.02f, 0.15f);
    }

    [Fact]
    public void SmallStartIsland_ShallowWaterIsNotFlat()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // Both points are well inside the fully-shaped shelf (below 1350 m),
        // so only the depth gradient is sampled, not the clearance blend.
        float near = field.BaseHeight(1150f, 0f);
        float far = field.BaseHeight(1300f, 0f);

        Assert.InRange(near, 0.02f, 0.15f);
        Assert.InRange(far, 0.02f, 0.15f);
        Assert.True(Math.Abs(near - far) > 0.001f);
    }

    [Fact]
    public void SmallStartIsland_HasOneGentleShore()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // Vanilla's coast is one continuous level set of a smooth field:
        // a single crossing and a gentle height gradient. A flat shelf with
        // high-frequency noise instead produced hundreds of crossings (dots)
        // and a steep step. Sample a radial line to guard both properties.
        int crossings = 0;
        float previous = field.BaseHeight(0f, 0f);
        bool previousLand = previous > LandCalibrator.VisibleLandThreshold;
        float maxStep = 0f;
        for (float wx = 10f; wx <= 900f; wx += 10f)
        {
            float height = field.BaseHeight(wx, 0f);
            bool land = height > LandCalibrator.VisibleLandThreshold;
            if (land != previousLand)
            {
                crossings++;
            }
            maxStep = Math.Max(maxStep, Math.Abs(height - previous));
            previous = height;
            previousLand = land;
        }

        Assert.InRange(crossings, 0, 2);
        Assert.True(maxStep < 0.01f);
    }

    [Fact]
    public void SmallIslandCoastalRelief_DampsWaterWithoutFlatteningLand()
    {
        // GetBiomeHeight works in metres: waterline = 30 m.
        const float waterline = 30f;
        const float relief = 14f;

        // Water keeps only 20% of the relief, so bumps cannot become islets,
        // but the variation survives for the map's wave contours.
        float water = NoiseField.SmallIslandCoastalRelief(23f, 23f + relief);
        Assert.InRange(water, 23f, waterline);
        Assert.Equal(23f + relief * 0.2f, water, 3);

        // Well inland the relief is fully restored.
        float land = NoiseField.SmallIslandCoastalRelief(50f, 50f + relief);
        Assert.Equal(50f + relief, land, 3);

        // The old hard water/land threshold caused a several-metre jump here.
        // Both sides of the contour must now agree.
        float below = NoiseField.SmallIslandCoastalRelief(
            waterline - 0.01f, waterline + 5f);
        float above = NoiseField.SmallIslandCoastalRelief(
            waterline + 0.01f, waterline + 5f);
        Assert.True(Math.Abs(above - below) < 0.05f);
    }

    [Fact]
    public void SmallIslandBeachSlope_HalvesTheUnderwaterDrop()
    {
        // Land and the waterline itself are untouched.
        Assert.Equal(0.27f, NoiseField.SmallIslandBeachSlope(0.27f), 4);
        Assert.Equal(0.22f, NoiseField.SmallIslandBeachSlope(0.22f), 4);

        // The seabed is lifted halfway towards the waterline, so the shore
        // climbs half as steeply out of the water (no vertical wall).
        Assert.Equal(0.16f, NoiseField.SmallIslandBeachSlope(0.10f), 4);
        float gap = NoiseField.SmallIslandBeachSlope(0.19f) -
                    NoiseField.SmallIslandBeachSlope(0.10f);
        Assert.True(gap < 0.19f - 0.10f);
    }

    private sealed class RippleNoise : INoise
    {
        // Only the low-frequency seabed ripple sample differs (x around 200).
        public float Perlin(double x, double y) =>
            x > 190d && x < 210d ? 0.9f : 0.5f;
    }

    [Fact]
    public void SmallStartIsland_SeabedRippleSurvivesIntoTheHeightTexture()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        };
        NoiseField calm = new NoiseField(new ConstantNoise(), config);
        NoiseField rippled = new NoiseField(new RippleNoise(), config);

        // The minimap draws its wave contours from height changes in water.
        // If the ripple is clamped away, the water is flat and the waves vanish.
        float difference = Math.Abs(
            rippled.BaseHeight(1200f, 0f) - calm.BaseHeight(1200f, 0f));
        Assert.True(difference > 0.004f);
    }

    private sealed class CoastalRippleNoise : INoise
    {
        // Narrow enough to hit only the seabed ripple sample (~199), not the
        // vanilla-field samples (~202 and above).
        public float Perlin(double x, double y) =>
            x > 196d && x < 200d ? 0.9f : 0.5f;
    }

    [Fact]
    public void SmallStartIsland_WaveContoursStayNearTheCoast()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        };
        NoiseField calm = new NoiseField(new ConstantNoise(), config);
        NoiseField rippled = new NoiseField(new CoastalRippleNoise(), config);

        // The ripple still varies the shallow shelf near the island, so the
        // map keeps its wave contours at the coast.
        float near = Math.Abs(
            rippled.BaseHeight(1200f, 0f) - calm.BaseHeight(1200f, 0f));
        Assert.True(near > 0.004f);

        // In the open water the seabed is flat: no contours, no waves all the
        // way out to the edge of the shaped circle.
        float far = Math.Abs(
            rippled.BaseHeight(1500f, 0f) - calm.BaseHeight(1500f, 0f));
        Assert.True(far < 0.001f);
    }

    [Fact]
    public void SmallStartIsland_OpenWaterIsDeeperThanTheCoast()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // Both points are inside the fully shaped field (before the vanilla
        // blend), so this compares only the coastal shelf with the deep floor.
        Assert.True(field.BaseHeight(900f, 0f) >
                    field.BaseHeight(1300f, 0f) + 0.02f);
        Assert.InRange(field.BaseHeight(1300f, 0f), 0.02f, 0.15f);
    }

    [Fact]
    public void SmallStartShapeWeight_HasNoHardCircle()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        Assert.Equal(1f, field.SmallStartShapeWeight(900f, 0f), 3);
        Assert.Equal(0f, field.SmallStartShapeWeight(1900f, 0f), 3);

        // The old hard shaped-area circle was at 1600 m (scale 1). Both sides
        // must now agree; a boolean check here cut a step into the seabed.
        float below = field.SmallStartShapeWeight(1599f, 0f);
        float above = field.SmallStartShapeWeight(1601f, 0f);
        Assert.True(Math.Abs(above - below) < 0.01f);
        Assert.True(field.SmallStartCoastalWeight(0f, 0f) > 0.99f);
        Assert.True(field.SmallStartCoastalWeight(1500f, 0f) < 0.01f);
    }

    [Fact]
    public void SmallIslandCliffs_AreSporadic()
    {
        // A moderately high cliff noise used to produce a cliff; now it is a beach.
        Assert.True(0.85f < NoiseField.SmallIslandCliffChance);
        Assert.True(0.95f > NoiseField.SmallIslandCliffChance);
    }

    private sealed class BeachCliffNoise : INoise
    {
        // Only the cliff sample sits in this coordinate window; broad, detail
        // and the new coastline octaves stay identical so both branches can
        // be compared on the same island pattern.
        public float Perlin(double x, double y) =>
            x > 1900d && x < 2200d ? 1f : 0.5f;
    }

    [Fact]
    public void SmallStartIsland_CliffRampIsSteeper()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        };
        NoiseField beach = new NoiseField(new ConstantNoise(), config);
        NoiseField cliff = new NoiseField(new BeachCliffNoise(), config);

        // The new footprint/core no longer forces the exact same ceiling at
        // the centre for both noise variants; the point of the cliff branch is
        // the steeper shore away from the centre.
        Assert.True(beach.BaseHeight(0f, 0f) > LandCalibrator.VisibleLandThreshold);
        Assert.True(cliff.BaseHeight(0f, 0f) > LandCalibrator.VisibleLandThreshold);
        Assert.True(cliff.BaseHeight(300f, 0f) > beach.BaseHeight(300f, 0f));
    }

    [Fact]
    public void StartIslandStreams_ThinsOnlySegmentsNearTheIsland()
    {
        // A segment crossing the centre and one grazing the island count;
        // distant segments are left alone.
        Assert.True(StartIslandStreams.NearIsland(-100f, 0f, 100f, 0f, 800f));
        Assert.True(StartIslandStreams.NearIsland(900f, 0f, 1100f, 0f, 1000f));
        Assert.False(StartIslandStreams.NearIsland(2000f, 0f, 2200f, 0f, 800f));
        Assert.False(StartIslandStreams.NearIsland(1500f, 0f, 1500f, 200f, 1000f));
    }

    [Fact]
    public void StartIslandStreams_KeepsSomeGorges()
    {
        // The first near-island segment always survives; then one in three.
        Assert.True(StartIslandStreams.Keep(1));
        Assert.False(StartIslandStreams.Keep(2));
        Assert.False(StartIslandStreams.Keep(3));
        Assert.True(StartIslandStreams.Keep(4));
        Assert.False(StartIslandStreams.Keep(5));
        Assert.True(StartIslandStreams.Keep(7));
    }

    [Fact]
    public void SmallStartShapedArea_CoversIsletsButNotOpenOcean()
    {
        NoiseField field = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        });

        // The forced Meadows biome must cover the whole height blend. Ending
        // it at the inner radius (1600 m) left a round colour edge on the map;
        // the blend reaches 1600 + 250 = 1850 m, and the open ocean beyond
        // that keeps its own biome.
        Assert.True(field.IsSmallStartShapedArea(0f, 0f));
        Assert.True(field.IsSmallStartShapedArea(900f, 0f));
        Assert.True(field.IsSmallStartShapedArea(1400f, 0f));
        Assert.True(field.IsSmallStartShapedArea(1700f, 0f));
        Assert.False(field.IsSmallStartShapedArea(1900f, 0f));
        Assert.False(CreateField().IsSmallStartShapedArea(0f, 0f));

        // The radius follows the seed scale, like the island itself:
        // 800 m clearance + 250 m blend = 1050 m.
        NoiseField scaled = new NoiseField(new ConstantNoise(), new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 0.5f
        });
        Assert.True(scaled.IsSmallStartShapedArea(900f, 0f));
        Assert.False(scaled.IsSmallStartShapedArea(1200f, 0f));
    }

    private sealed class HighFrequencyNoise : INoise
    {
        // Oscillates only in the two highest coastline octave bands
        // (67 m and 22 m); broad, detail, cliff and the main stack stay calm.
        public float Perlin(double x, double y)
        {
            if ((x > 1200d && x < 1900d) || x > 3000d)
            {
                return 0.5f + 0.5f * (float)Math.Sin(x * 0.8d);
            }
            return 0.5f;
        }
    }

    [Fact]
    public void SmallStartIsland_HighFrequencyNoiseNeverCreatesIslets()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        };
        NoiseField calm = new NoiseField(new ConstantNoise(), config);
        NoiseField noisy = new NoiseField(new HighFrequencyNoise(), config);

        // High-frequency noise must stay land height texture: it may not
        // flip a single cell across the waterline, or the coast turns into
        // a scatter of tiny islets.
        bool textureApplied = false;
        for (float wx = 0f; wx <= 900f; wx += 25f)
        {
            float calmHeight = calm.BaseHeight(wx, 0f);
            float noisyHeight = noisy.BaseHeight(wx, 0f);
            bool calmLand = calmHeight > LandCalibrator.VisibleLandThreshold;
            bool noisyLand = noisyHeight > LandCalibrator.VisibleLandThreshold;
            Assert.Equal(calmLand, noisyLand);
            if (Math.Abs(noisyHeight - calmHeight) > 0.0005f)
            {
                textureApplied = true;
            }
        }

        // ...but it is still applied as terrain detail on solid land.
        Assert.True(textureApplied);
    }

    private sealed class CoastGradientNoise : INoise
    {
        // A gentle spatial gradient for the land mask; the coast-warp band
        // stays calm, giving an unwarped shoreline.
        public float Perlin(double x, double y) =>
            x > 390d && x < 420d ? 0.20f + (float)(x - 390d) * 0.02f : 0.5f;
    }

    private sealed class CoastWarpNoise : INoise
    {
        // Same gradient, but the mid-frequency coast-warp band oscillates.
        public float Perlin(double x, double y) =>
            x > 390d && x < 420d ? 0.20f + (float)(x - 390d) * 0.02f :
            x > 980d && x < 1100d ? 0.5f + 0.5f * (float)Math.Sin(x * 0.15d) : 0.5f;
    }

    [Fact]
    public void SmallStartIsland_CoastWarpBendsTheShoreWithoutIslets()
    {
        NoiseFieldConfig config = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f
        };
        NoiseField straight = new NoiseField(new CoastGradientNoise(), config);
        NoiseField bent = new NoiseField(new CoastWarpNoise(), config);

        float difference = 0f;
        int straightCrossings = 0;
        int bentCrossings = 0;
        bool straightLand = straight.BaseHeight(0f, 0f) >
            LandCalibrator.VisibleLandThreshold;
        bool bentLand = bent.BaseHeight(0f, 0f) >
            LandCalibrator.VisibleLandThreshold;
        for (float wx = 10f; wx <= 900f; wx += 10f)
        {
            float a = straight.BaseHeight(wx, 0f);
            float b = bent.BaseHeight(wx, 0f);
            difference = Math.Max(difference, Math.Abs(a - b));
            bool nowStraight = a > LandCalibrator.VisibleLandThreshold;
            bool nowBent = b > LandCalibrator.VisibleLandThreshold;
            if (nowStraight != straightLand)
            {
                straightCrossings++;
                straightLand = nowStraight;
            }
            if (nowBent != bentLand)
            {
                bentCrossings++;
                bentLand = nowBent;
            }
        }

        // The warp actually bends the height field near the coast...
        Assert.True(difference > 0.0001f);
        // ...without breaking the shore into extra islands.
        Assert.InRange(straightCrossings, 0, 2);
        Assert.InRange(bentCrossings, 0, 2);
    }

    [Fact]
    public void SmallStartShape_ChangesTheIslandStructure()
    {
        NoiseFieldConfig compact = new NoiseFieldConfig
        {
            SmallStartIsland = true,
            SmallStartScale = 1f,
            SmallStartShape = 0f
        };
        NoiseFieldConfig scattered = compact.Clone();
        scattered.SmallStartShape = 1f;

        NoiseField first = new NoiseField(new ConstantNoise(), compact);
        NoiseField second = new NoiseField(new ConstantNoise(), scattered);

        // Same noise, different seed-derived shape: different land coverage.
        Assert.True(Math.Abs(
            first.BaseHeight(500f, 0f) - second.BaseHeight(500f, 0f)) > 0.001f);
    }
}
