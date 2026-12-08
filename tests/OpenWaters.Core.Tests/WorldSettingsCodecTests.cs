namespace OpenWaters.Core.Tests;

public class WorldSettingsCodecTests
{
    private static WorldSettings Sample(string uid = null) =>
        new WorldSettings(WorldSettings.MediumIslands, 8000, 2, 1, true, uid: uid);

    [Fact]
    public void SmallStartIsland_RoundTripsAndDefaultsToFalse()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false, smallStartIsland: true);
        string text = WorldSettingsCodec.Serialize(settings, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.True(parsed.SmallStartIsland);

        string withoutKey = text.Replace("smallStartIsland=true\n", string.Empty);
        Assert.True(WorldSettingsCodec.TryParse(withoutKey, out WorldSettings fallback));
        Assert.False(fallback.SmallStartIsland);
    }

    [Fact]
    public void StartIslandSizeScale_RoundTripsAndRejectsOutOfRange()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false,
            smallStartIsland: true, startIslandSizeScale: 1.75f);
        string text = WorldSettingsCodec.Serialize(settings, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(1.75f, parsed.StartIslandSizeScale);

        string invalid = text.Replace(
            "startIslandSizeScale=1.75", "startIslandSizeScale=2.5");
        Assert.False(WorldSettingsCodec.TryParse(invalid, out _));
    }

    [Fact]
    public void RoundTrip_PreservesAllFields()
    {
        WorldSettings original = Sample();
        string text = WorldSettingsCodec.Serialize(original, "my-seed");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(original.IslandAmount, parsed.IslandAmount);
        Assert.Equal(original.WorldRadius, parsed.WorldRadius);
        Assert.Equal(original.BiomeLimit, parsed.BiomeLimit);
        Assert.Equal(original.StartBiomeLimit, parsed.StartBiomeLimit);
        Assert.Equal(original.ExcludeMountains, parsed.ExcludeMountains);
    }

    [Fact]
    public void Uid_RoundTrips()
    {
        string text = WorldSettingsCodec.Serialize(Sample("abc123"), "my-seed");

        Assert.True(WorldSettingsCodec.TryParseByUid(text, "abc123", out WorldSettings parsed));
        Assert.Equal("abc123", parsed.Uid);
    }

    [Fact]
    public void WrongVersion_IsRejected()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a")
            .Replace("version=3", "version=4");
        Assert.False(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void OldSidecarFormat_IsRejectedWithVersionInfo()
    {
        // A real 0.3.0 sidecar: file version 2, `few*` keys and no High preset.
        const string text = """
            # Open Waters world settings
            version=2
            generatorVersion=2
            uid=-778055579
            modVersion=0.3.0
            seed=elBUd0RyeURXbQ==
            islandAmount=0
            worldRadius=9000
            biomeLimit=0
            startBiomeLimit=2
            excludeMountains=false
            smallStartIsland=true
            startIslandSizeScale=1
            noisePowerOverride=0
            islandMaskStrength=0.2
            islandMaskScale=0.7
            fewDragonqueenAltitude=80
            fewMountainCaveAltitude=85
            fewHildirCaveAltitude=150
            fewMountainRunestoneAltitude=90
            mediumDragonqueenAltitude=80
            mediumMountainCaveAltitude=90
            mediumHildirCaveAltitude=150
            mediumMountainRunestoneAltitude=90
            fewMountainCaveDistance=150
            mediumMountainCaveDistance=150
            fewLandFraction=0.35
            fewFrequencyScale=0.6
            fewDetailDamping=0.35
            mediumLandFraction=0.5
            mediumFrequencyScale=0.7
            mediumDetailDamping=0.35
            """;

        Assert.False(WorldSettingsCodec.TryParse(text, out _));

        Assert.True(WorldSettingsCodec.TryReadVersionInfo(
            text, out int fileVersion, out int generatorVersion, out string uid));
        Assert.Equal(2, fileVersion);
        Assert.Equal(2, generatorVersion);
        Assert.Equal("-778055579", uid);

        string message = WorldSettingsCodec.IncompatibleSidecarMessage(
            "worlds/Test102L/OpenWaters.worldSettings", fileVersion, generatorVersion);
        Assert.Contains("file version 2", message);
        Assert.Contains("requires file version 3", message);
        Assert.Contains("Create a new world", message);
    }

    [Fact]
    public void VersionInfo_ReadsOldFormat()
    {
        const string text = "version=1\ngeneratorVersion=1\nuid=old-world\n";

        Assert.True(WorldSettingsCodec.TryReadVersionInfo(
            text, out int version, out int generatorVersion, out string uid));
        Assert.Equal(1, version);
        Assert.Equal(1, generatorVersion);
        Assert.Equal("old-world", uid);
    }

    [Fact]
    public void VersionInfo_RejectsMissingVersion()
    {
        Assert.False(WorldSettingsCodec.TryReadVersionInfo(
            "generatorVersion=3\nuid=world\n", out _, out _, out _));
    }

    [Fact]
    public void OutOfRangeRadius_IsRejected()
    {
        WorldSettings invalid = new WorldSettings(WorldSettings.LowIslands, 100, 0, 0, false);
        string text = WorldSettingsCodec.Serialize(invalid, "seed-a");
        Assert.False(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void VanillaSettings_DoNotAffectGeneration()
    {
        Assert.False(WorldSettings.Vanilla.AffectsGeneration);
        Assert.True(Sample().AffectsGeneration);
    }

    [Fact]
    public void SeedWithSpecialCharacters_RoundTrips()
    {
        const string seed = "ab=cd/xyz+1";
        string text = WorldSettingsCodec.Serialize(Sample(), seed);
        Assert.True(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void EmptySeed_RoundTrips()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), string.Empty);
        Assert.True(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void EffectiveTuningValues_RoundTrip()
    {
        WorldSettings original = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 2, true, "0.4.0",
            0.31f, 0.55f, 0.44f,
            0.62f, 0.81f, 0.22f);
        string text = WorldSettingsCodec.Serialize(original, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(0.31f, parsed.LowLandFraction);
        Assert.Equal(0.55f, parsed.LowFrequencyScale);
        Assert.Equal(0.44f, parsed.LowDetailDamping);
        Assert.Equal(0.62f, parsed.MediumLandFraction);
        Assert.Equal(0.81f, parsed.MediumFrequencyScale);
        Assert.Equal(0.22f, parsed.MediumDetailDamping);
        Assert.Equal("0.4.0", parsed.ModVersion);
    }

    [Fact]
    public void HighPreset_RoundTrips()
    {
        WorldSettings original = new WorldSettings(
            WorldSettings.HighIslands, 9000, 0, 0, false);

        string text = WorldSettingsCodec.Serialize(original, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(WorldSettings.HighIslands, parsed.IslandAmount);
        Assert.Equal(0.70f, parsed.HighLandFraction);
        Assert.Equal(0.70f, parsed.HighFrequencyScale);
        Assert.Equal(0.35f, parsed.HighDetailDamping);
        Assert.Equal(80f, parsed.HighDragonqueenAltitude);
        Assert.Equal(90f, parsed.HighMountainCaveAltitude);
        Assert.Equal(150f, parsed.HighHildirCaveAltitude);
        Assert.Equal(90f, parsed.HighMountainRunestoneAltitude);
        Assert.Equal(150f, parsed.HighMountainCaveDistance);
    }

    [Fact]
    public void MissingHighFields_UseDefaults()
    {
        WorldSettings original = new WorldSettings(
            WorldSettings.HighIslands, 9000, 0, 0, false);
        string text = WorldSettingsCodec.Serialize(original, "seed-a");
        string withoutHigh = System.Text.RegularExpressions.Regex.Replace(
            text, @"^high.*\r?\n", string.Empty,
            System.Text.RegularExpressions.RegexOptions.Multiline);

        Assert.True(WorldSettingsCodec.TryParse(withoutHigh, out WorldSettings parsed));
        Assert.Equal(WorldSettings.HighIslands, parsed.IslandAmount);
        Assert.Equal(WorldSettings.HighLandFractionDefault, parsed.HighLandFraction);
        Assert.Equal(WorldSettings.HighFrequencyScaleDefault, parsed.HighFrequencyScale);
        Assert.Equal(WorldSettings.HighDetailDampingDefault, parsed.HighDetailDamping);
    }

    [Fact]
    public void MissingField_IsRejected()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a")
            .Replace("mediumDetailDamping=0.35\n", string.Empty);
        Assert.False(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void InvalidTuningValues_AreRejected()
    {
        WorldSettings invalid = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 0, false, "0.1.0",
            float.NaN, 0.6f, 0.35f,
            0.5f, 0.7f, 0.35f);
        string text = WorldSettingsCodec.Serialize(invalid, "seed-a");
        Assert.False(WorldSettingsCodec.TryParse(text, out _));

        WorldSettings outOfRange = new WorldSettings(
            WorldSettings.LowIslands, 10000, 0, 0, false, "0.1.0",
            5f, 0.6f, 0.35f,
            0.5f, 0.7f, 0.35f);
        text = WorldSettingsCodec.Serialize(outOfRange, "seed-a");
        Assert.False(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void GeneratorVersionControlsCompatibility()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a")
            .Replace("generatorVersion=3", "generatorVersion=999");
        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.False(parsed.IsGeneratorCompatible);
        Assert.True(Sample().IsGeneratorCompatible);
    }

    [Fact]
    public void TryParseByUid_MatchesRegardlessOfSeed()
    {
        string text = WorldSettingsCodec.Serialize(Sample("uid-a"), "seed-a");

        Assert.True(WorldSettingsCodec.TryParseByUid(text, "UID-A", out WorldSettings parsed));
        Assert.Equal("uid-a", parsed.Uid);
    }

    [Fact]
    public void TryParseByUid_RejectsWrongUid()
    {
        string text = WorldSettingsCodec.Serialize(Sample("uid-a"), "seed-a");

        Assert.False(WorldSettingsCodec.TryParseByUid(text, "uid-b", out _));
    }

    [Fact]
    public void FindByUid_SelectsMatchingSidecarWithSameSeed()
    {
        string first = WorldSettingsCodec.Serialize(Sample("uid-a"), "same-seed");
        string second = WorldSettingsCodec.Serialize(Sample("uid-b"), "same-seed");

        string found = SidecarLocator.FindByUid(
            new[] { "dir-a", "dir-b" },
            "uid-b",
            path => path.EndsWith("dir-a/OpenWaters.worldSettings") ? first : second,
            directory => directory + "/OpenWaters.worldSettings");

        Assert.Equal("dir-b/OpenWaters.worldSettings", found);
    }

    [Fact]
    public void PayloadSerialization_DoesNotIncludeUid()
    {
        string text = WorldSettingsCodec.Serialize(Sample("uid-a"), "seed-a", includeUid: false);

        Assert.DoesNotContain("uid=", text);
    }

    [Fact]
    public void TryParseByUid_WorksWithEmptySeed()
    {
        string text = WorldSettingsCodec.Serialize(Sample("uid-a"), string.Empty);

        Assert.True(WorldSettingsCodec.TryParseByUid(text, "uid-a", out WorldSettings parsed));
        Assert.Equal("uid-a", parsed.Uid);
    }

    [Fact]
    public void TryParseByUid_RejectsSidecarWithoutUid()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a");

        Assert.False(WorldSettingsCodec.TryParseByUid(text, "uid-a", out _));
    }

    [Fact]
    public void NoiseTuning_RoundTrips()
    {
        WorldSettings original = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false,
            noisePowerOverride: 1.85f,
            islandMaskStrength: 0.55f,
            islandMaskScale: 1.4f);
        string text = WorldSettingsCodec.Serialize(original, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(1.85f, parsed.NoisePowerOverride);
        Assert.Equal(0.55f, parsed.IslandMaskStrength);
        Assert.Equal(1.4f, parsed.IslandMaskScale);
    }

    [Fact]
    public void MountainTuning_RoundTrips()
    {
        WorldSettings original = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false,
            lowMountainCaveAltitude: 85f,
            lowMountainCaveDistance: 150f,
            mediumMountainCaveAltitude: 90f,
            mediumMountainCaveDistance: 150f);
        string text = WorldSettingsCodec.Serialize(original, "seed-a");

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(85f, parsed.LowMountainCaveAltitude);
        Assert.Equal(150f, parsed.LowMountainCaveDistance);
        Assert.Equal(90f, parsed.MediumMountainCaveAltitude);
        Assert.Equal(150f, parsed.MediumMountainCaveDistance);
    }

    [Fact]
    public void MountainTuning_UsesConfigRanges()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.LowIslands, 9000, 0, 0, false,
            lowMountainCaveDistance: 800f);
        string text = WorldSettingsCodec.Serialize(settings, "seed-a");
        Assert.True(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void IncompatibleSidecarMessage_ReportsBothVersions()
    {
        string message = WorldSettingsCodec.IncompatibleSidecarMessage(
            "worlds/old/OpenWaters.worldSettings", 1, 1);

        Assert.Equal(
            "Sidecar 'worlds/old/OpenWaters.worldSettings' uses file version 1 and " +
            "generator version 1; this mod requires file version 3 and generator version 3. " +
            "Create a new world, or install an Open Waters version that matches this world's " +
            "generator version.",
            message);
    }

    [Fact]
    public void MissingNoiseTuning_UsesDefaults()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a")
            .Replace("noisePowerOverride=0\n", string.Empty)
            .Replace("islandMaskStrength=0.2\n", string.Empty)
            .Replace("islandMaskScale=0.7\n", string.Empty);

        Assert.True(WorldSettingsCodec.TryParse(text, out WorldSettings parsed));
        Assert.Equal(0f, parsed.NoisePowerOverride);
        Assert.Equal(0.20f, parsed.IslandMaskStrength);
        Assert.Equal(0.7f, parsed.IslandMaskScale);
    }

    [Fact]
    public void OutOfRangeNoiseTuning_IsRejected()
    {
        string text = WorldSettingsCodec.Serialize(Sample(), "seed-a")
            .Replace("islandMaskStrength=0.2", "islandMaskStrength=5");

        Assert.False(WorldSettingsCodec.TryParse(text, out _));
    }

    [Fact]
    public void DefaultGeneratorVersion_IsCompatible()
    {
        WorldSettings settings = new WorldSettings(
            WorldSettings.MediumIslands, 8000, 0, 0, false,
            generatorVersion: WorldSettings.GeneratorVersion);

        Assert.True(settings.IsGeneratorCompatible);
    }
}
