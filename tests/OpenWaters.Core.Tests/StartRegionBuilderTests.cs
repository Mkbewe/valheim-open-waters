namespace OpenWaters.Core.Tests;

public class StartRegionBuilderTests
{
    [Fact]
    public void RegionIncludesWaterAroundTheIsland()
    {
        int[] labels = { -1, -1, -1, -1, 0, -1, -1, -1, -1 };

        bool[] region = StartRegionBuilder.Build(labels, new[] { 1 }, 3, new[] { 0 }, 1, 1);

        Assert.True(region[4]);
        Assert.True(region[0]);
        Assert.True(region[8]);
    }

    [Fact]
    public void RegionExcludesForeignLargeIslands()
    {
        int[] labels = { -1, -1, -1, -1, 0, 1, -1, -1, -1 };

        bool[] region = StartRegionBuilder.Build(labels, new[] { 1, 3 }, 3, new[] { 0 }, 2, 1);

        Assert.False(region[5]);
        Assert.True(region[1]);
        Assert.True(region[7]);
    }

    [Fact]
    public void RegionIncludesSmallForeignIslets()
    {
        int[] labels = { -1, -1, -1, -1, 0, 1, -1, -1, -1 };

        bool[] region = StartRegionBuilder.Build(labels, new[] { 1, 1 }, 3, new[] { 0 }, 2, 1);

        Assert.True(region[5]);
    }

    [Fact]
    public void OutOfRangeLabelsDoNotCrash()
    {
        int[] labels = { -1, 3, -1, -1, 0, -1, -1, -1, -1 };

        bool[] region = StartRegionBuilder.Build(labels, new[] { 1 }, 3, new[] { 0 }, 1, 1);

        Assert.True(region[4]);
        Assert.False(region[1]);
    }

    [Fact]
    public void LargerRadiusReachesFurtherCells()
    {
        int[] labels = new int[25];
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i] = -1;
        }
        labels[12] = 0;

        bool[] small = StartRegionBuilder.Build(labels, new[] { 1 }, 5, new[] { 0 }, 1, 1);
        bool[] large = StartRegionBuilder.Build(labels, new[] { 1 }, 5, new[] { 0 }, 1, 2);

        Assert.False(small[0]);
        Assert.True(large[0]);
        Assert.True(large[24]);
    }

    [Fact]
    public void ZeroRadiusKeepsOnlyTheIsland()
    {
        int[] labels = { -1, -1, -1, -1, 0, -1, -1, -1, -1 };

        bool[] region = StartRegionBuilder.Build(labels, new[] { 1 }, 3, new[] { 0 }, 1, 0);

        Assert.True(region[4]);
        Assert.False(region[0]);
    }
}
