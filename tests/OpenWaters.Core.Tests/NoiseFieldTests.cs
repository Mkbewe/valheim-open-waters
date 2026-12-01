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
    }
}
