namespace OpenWaters.Core.Tests;

public class ServerSettingsTests
{
    private static string[] Args(
        string preset = "High",
        string startBiomeLimit = "0",
        string excludeMountains = "false",
        string smallStartIsland = "false")
    {
        return new[]
        {
            "valheim_server.exe",
            "-nographics",
            "-batchmode",
            "-world", "OWTest",
            "-owPreset", preset,
            "-owStartBiomeLimit", startBiomeLimit,
            "-owExcludeMountains", excludeMountains,
            "-owSmallStartIsland", smallStartIsland
        };
    }

    private static ServerSettingsConfig Config(
        bool useCustomValues = false,
        float startIslandSizeScale = 1f,
        Dictionary<string, string>? custom = null)
    {
        return new ServerSettingsConfig
        {
            UseCustomValues = useCustomValues,
            StartIslandSizeScale = startIslandSizeScale,
            ReadCustomValue = key =>
                custom != null && custom.TryGetValue(key, out string? value) ? value : null
        };
    }

    private static WorldSettings Resolve(
        string[] args,
        ServerSettingsConfig? config = null,
        string uid = "12345")
    {
        Assert.True(
            ServerSettings.TryResolve(args, config ?? Config(), "0.5.0", uid, out WorldSettings settings, out string? error),
            error);
        return settings;
    }

    private static string ErrorFor(string[] args, ServerSettingsConfig? config = null)
    {
        Assert.False(
            ServerSettings.TryResolve(args, config ?? Config(), "0.5.0", "12345", out _, out string? error));
        return error ?? string.Empty;
    }

    [Theory]
    [InlineData("Low", 0)]
    [InlineData("Medium", 1)]
    [InlineData("High", 3)]
    [InlineData("Vanilla", 2)]
    [InlineData("high", 3)]
    public void Preset_IsMappedToIslandAmount(string preset, int expected)
    {
        WorldSettings settings = Resolve(Args(preset: preset));
        Assert.Equal(expected, settings.IslandAmount);
    }

    [Fact]
    public void ValidArgs_BuildExpectedWorldSettings()
    {
        WorldSettings settings = Resolve(
            Args(
                preset: "Low",
                startBiomeLimit: "2",
                excludeMountains: "true",
                smallStartIsland: "true"),
            Config(startIslandSizeScale: 1.5f),
            "uid-1");

        Assert.Equal(WorldSettings.LowIslands, settings.IslandAmount);
        Assert.Equal(WorldSettings.DefaultWorldRadius, settings.WorldRadius);
        Assert.Equal(0, settings.BiomeLimit);
        Assert.Equal(2, settings.StartBiomeLimit);
        Assert.True(settings.ExcludeMountains);
        Assert.True(settings.SmallStartIsland);
        Assert.Equal(1.5f, settings.StartIslandSizeScale);
        Assert.False(settings.UseCustomValues);
        Assert.Equal("0.5.0", settings.ModVersion);
        Assert.Equal("uid-1", settings.Uid);
        Assert.Equal(WorldSettings.SidecarVersion, settings.SidecarFormatVersion);
        Assert.Equal(WorldSettings.GeneratorVersion, settings.GeneratorVersionValue);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("2")]
    public void StartBiomeLimit_AcceptsSupportedValues(string value)
    {
        WorldSettings settings = Resolve(Args(startBiomeLimit: value));
        Assert.Equal(int.Parse(value), settings.StartBiomeLimit);
    }

    [Theory]
    [InlineData("3")]
    [InlineData("-1")]
    [InlineData("9")]
    [InlineData("abc")]
    public void StartBiomeLimit_RejectsUnsupportedValues(string value)
    {
        string error = ErrorFor(Args(startBiomeLimit: value));
        Assert.Contains("-owStartBiomeLimit", error);
    }

    [Fact]
    public void Vanilla_WithoutStartOptions_DoesNotAffectGeneration()
    {
        WorldSettings settings = Resolve(Args(preset: "Vanilla"));
        Assert.False(settings.AffectsGeneration);
    }

    [Fact]
    public void MissingRequiredFlag_IsReported()
    {
        string[] args =
        {
            "valheim_server.exe",
            "-world", "OWTest",
            "-owPreset", "High",
            "-owStartBiomeLimit", "0",
            "-owExcludeMountains", "false"
        };

        string error = ErrorFor(args);
        Assert.Contains("-owSmallStartIsland", error);
    }

    [Fact]
    public void MissingEveryRequiredFlag_IsReported()
    {
        string error = ErrorFor(new[] { "valheim_server.exe", "-world", "OWTest" });
        Assert.Contains("-owPreset", error);
    }

    [Fact]
    public void UnknownFlag_IsRejected()
    {
        string[] args = Args().Concat(new[] { "-owRadius", "8000" }).ToArray();
        string error = ErrorFor(args);
        Assert.Contains("Unknown", error);
        Assert.Contains("-owRadius", error);
    }

    [Fact]
    public void DuplicateFlag_IsRejected()
    {
        string[] args = Args().Concat(new[] { "-owPreset", "Low" }).ToArray();
        string error = ErrorFor(args);
        Assert.Contains("Duplicate", error);
        Assert.Contains("-owPreset", error);
    }

    [Fact]
    public void MissingFlagValue_IsRejected()
    {
        string[] args =
        {
            "valheim_server.exe",
            "-owPreset", "High",
            "-owStartBiomeLimit", "0",
            "-owExcludeMountains", "false",
            "-owSmallStartIsland"
        };

        string error = ErrorFor(args);
        Assert.Contains("Missing value", error);
        Assert.Contains("-owSmallStartIsland", error);
    }

    [Theory]
    [InlineData("Invalid", "Low, Medium, High or Vanilla")]
    public void InvalidPreset_IsRejected(string preset, string expectedText)
    {
        string error = ErrorFor(Args(preset: preset));
        Assert.Contains("-owPreset", error);
        Assert.Contains(expectedText, error);
    }

    [Theory]
    [InlineData("-owExcludeMountains")]
    [InlineData("-owSmallStartIsland")]
    public void InvalidBoolean_IsRejected(string flag)
    {
        string[] args = Args();
        int index = Array.FindIndex(
            args, arg => arg.Equals(flag, StringComparison.OrdinalIgnoreCase));
        args[index + 1] = "yes";
        string error = ErrorFor(args);
        Assert.Contains(flag, error);
        Assert.Contains("true or false", error);
    }

    [Fact]
    public void CustomOverrides_AreAppliedWhenEnabled()
    {
        ServerSettingsConfig config = Config(
            useCustomValues: true,
            custom: new Dictionary<string, string>
            {
                ["LandFraction"] = "0.4",
                ["FrequencyScale"] = "",
                ["MountainCaveMinDistance"] = "300"
            });

        WorldSettings settings = Resolve(Args(preset: "High"), config);

        Assert.True(settings.UseCustomValues);
        Assert.Equal(0.4f, settings.LandFraction);
        Assert.Equal(PresetTuning.High.FrequencyScale, settings.FrequencyScale);
        Assert.Equal(300f, settings.MountainCaveMinDistance);
    }

    [Fact]
    public void CustomOverrides_RequireNonVanillaPreset()
    {
        ServerSettingsConfig config = Config(
            useCustomValues: true,
            custom: new Dictionary<string, string> { ["LandFraction"] = "0.4" });

        string error = ErrorFor(Args(preset: "Vanilla"), config);
        Assert.Contains("UseCustomValues", error);
        Assert.Contains("-owPreset", error);
    }

    [Theory]
    [InlineData("LandFraction", "5")]
    [InlineData("LandFraction", "abc")]
    [InlineData("LandFraction", "NaN")]
    [InlineData("FrequencyScale", "0.01")]
    [InlineData("MountainCaveMinDistance", "9999")]
    public void InvalidCustomOverride_IsRejected(string key, string value)
    {
        ServerSettingsConfig config = Config(
            useCustomValues: true,
            custom: new Dictionary<string, string> { [key] = value });

        string error = ErrorFor(Args(preset: "High"), config);
        Assert.Contains(key, error);
        Assert.Contains("Invalid value", error);
    }

    [Fact]
    public void CustomValues_AreIgnoredWhenDisabled()
    {
        ServerSettingsConfig config = Config(
            useCustomValues: false,
            custom: new Dictionary<string, string> { ["LandFraction"] = "not-a-number" });

        WorldSettings settings = Resolve(Args(preset: "Medium"), config);
        Assert.False(settings.UseCustomValues);
        Assert.Equal(PresetTuning.Medium.LandFraction, settings.LandFraction);
    }

    [Theory]
    [InlineData(0.4f)]
    [InlineData(2.1f)]
    public void InvalidStartIslandSizeScale_IsRejected(float scale)
    {
        string error = ErrorFor(Args(), Config(startIslandSizeScale: scale));
        Assert.Contains("StartIslandSizeScale", error);
    }
}
