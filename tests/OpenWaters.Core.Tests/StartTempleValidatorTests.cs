namespace OpenWaters.Core.Tests;

public class StartTempleValidatorTests
{
    [Fact]
    public void TerrainDelta_IsZeroOnFlatGround()
    {
        float delta = StartTempleValidator.TerrainDelta((_, _) => 40f, 0f, 0f, 25f);

        Assert.Equal(0f, delta, 4);
    }

    [Fact]
    public void TerrainDelta_MeasuresSampledRange()
    {
        float delta = StartTempleValidator.TerrainDelta(
            (x, _) => 40f + x, 0f, 0f, 10f);

        Assert.InRange(delta, 19f, 21f);
    }

    [Fact]
    public void MedianBiome_RequiresMajorityOfSamples()
    {
        Assert.True(StartTempleValidator.IsMedianBiome((_, _) => 1, 1, 0f, 0f, 25f));
        Assert.True(StartTempleValidator.IsMedianBiome(
            (x, _) => x > 20f ? 4 : 1, 1, 0f, 0f, 25f));
        Assert.False(StartTempleValidator.IsMedianBiome(
            (x, _) => x > 0f ? 4 : 1, 1, 0f, 0f, 25f));
    }
}
