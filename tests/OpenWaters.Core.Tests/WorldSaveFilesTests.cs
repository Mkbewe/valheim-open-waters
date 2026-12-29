namespace OpenWaters.Core.Tests;

public class WorldSaveFilesTests : IDisposable
{
    private readonly string _root;

    public WorldSaveFilesTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "ow-worldfiles-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_root, recursive: true);
        }
        catch
        {
            // Best-effort cleanup of the temporary test root.
        }
    }

    [Fact]
    public void MissingDirectory_IsNewWorld()
    {
        Assert.True(WorldSaveFiles.IsNewWorld(_root, "OWTest"));
    }

    [Fact]
    public void HeaderOnly_IsNewWorld()
    {
        string dir = Path.Combine(_root, "OWTest");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "_main.0.fwl2"), "header");

        Assert.True(WorldSaveFiles.IsNewWorld(_root, "OWTest"));
    }

    [Fact]
    public void WorldDatabase_IsExistingWorld()
    {
        string dir = Path.Combine(_root, "OWTest");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "_main.0.fwl2"), "header");
        File.WriteAllText(Path.Combine(dir, "_main.2.db2"), "database");

        Assert.False(WorldSaveFiles.IsNewWorld(_root, "OWTest"));
    }

    [Fact]
    public void LegacyDatabase_IsExistingWorld()
    {
        string dir = Path.Combine(_root, "OWTest");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "_main.2.db"), "database");

        Assert.False(WorldSaveFiles.IsNewWorld(_root, "OWTest"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("..")]
    public void InvalidNames_AreNotNewWorlds(string? worldName)
    {
        Assert.False(WorldSaveFiles.IsNewWorld(_root, worldName!));
    }
}
