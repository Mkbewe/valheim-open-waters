namespace OpenWaters.Core.Tests;

public class LocationAuditReportTests
{
    [Fact]
    public void KeySummary_KeepsExistingFormatAndCanonicalGrouping()
    {
        LocationAuditReport report = new LocationAuditReport();
        report.AddDefinition("StoneSpawner:TheQueen", 2);
        report.AddDefinition("Mistlands_DvergrBossEntrance1", 1);
        report.AddInstance("Mistlands_DvergrBossEntrance1");
        report.AddInstance("StoneSpawner:TheQueen");
        report.AddDefinition("Eikthyrnir", 3);
        report.AddInstance("Eikthyrnir");
        report.AddInstance("Eikthyrnir");
        report.AddInstance("Eikthyrnir");

        string line = report.BuildKeySummary(WorldSettings.MediumIslands);

        Assert.StartsWith("[Loc] Locations:", line);
        Assert.Contains(" Queen 2/3 (min 1);", line);
        Assert.Contains(" Eikthyrnir 3/3 (min 1);", line);
    }

    [Fact]
    public void OtherLocations_ListEveryEnabledDefinitionWithPlacedCounts()
    {
        LocationAuditReport report = new LocationAuditReport();
        report.AddDefinition("SwampHut2", 5);
        report.AddDefinition("GoblinHut03", 10);
        for (int i = 0; i < 4; i++)
        {
            report.AddInstance("GoblinHut03");
        }
        report.AddDefinition("GoblinCamp2_1", 5);
        report.AddDefinition("DisabledLocation", 0);
        report.AddDefinition("", 3);
        report.AddDefinition("Crypt2", 10);

        string line = report.BuildOtherSummary();

        Assert.Equal(
            "[Loc] Other locations: GoblinCamp2_1 0/5; GoblinHut03 4/10; SwampHut2 0/5;",
            line);
        Assert.DoesNotContain("DisabledLocation", line);
        Assert.DoesNotContain("Crypt2", line);
    }

    [Fact]
    public void Warnings_FlagKeyMinimumsAndOnlyMissingNonKeyLocations()
    {
        LocationAuditReport report = new LocationAuditReport();
        report.AddDefinition("TrollCave02", 10);
        report.AddInstance("TrollCave02");
        report.AddDefinition("MountainCave02", 100);
        report.AddInstance("MountainCave02");
        report.AddDefinition("GoblinCamp2_1", 5);
        report.AddDefinition("GoblinHut03", 10);
        for (int i = 0; i < 4; i++)
        {
            report.AddInstance("GoblinHut03");
        }

        List<string> warnings = report.BuildWarnings(WorldSettings.MediumIslands);

        Assert.DoesNotContain(warnings, warning => warning.Contains("TrollCave02"));
        Assert.Contains(
            warnings,
            warning => warning == "[Loc] BELOW MINIMUM: MountainCave02 1/100 (min 40).");
        Assert.Contains(
            warnings,
            warning => warning == "[Loc] NOT PLACED: GoblinCamp2_1 0/5.");
        Assert.DoesNotContain(warnings, warning => warning.Contains("GoblinHut03"));
    }

    [Theory]
    [InlineData(WorldSettings.HighIslands, 60)]
    [InlineData(WorldSettings.MediumIslands, 40)]
    [InlineData(WorldSettings.LowIslands, 20)]
    public void MountainCaveWarning_UsesPresetThreshold(int islandAmount, int minimum)
    {
        LocationAuditReport report = new LocationAuditReport();
        report.AddDefinition("MountainCave02", 100);
        for (int i = 0; i < minimum - 1; i++)
        {
            report.AddInstance("MountainCave02");
        }

        List<string> warnings = report.BuildWarnings(islandAmount);

        Assert.Contains(
            warnings,
            warning => warning ==
                $"[Loc] BELOW MINIMUM: MountainCave02 {minimum - 1}/100 (min {minimum}).");
    }

    [Fact]
    public void PlacedOnlyLocation_IsReportedWithoutMissingWarning()
    {
        LocationAuditReport report = new LocationAuditReport();
        report.AddInstance("UnexpectedLocation");

        Assert.Equal("[Loc] Other locations: UnexpectedLocation 1/0;", report.BuildOtherSummary());
        Assert.DoesNotContain(
            report.BuildWarnings(WorldSettings.LowIslands),
            warning => warning.Contains("UnexpectedLocation"));
    }
}
