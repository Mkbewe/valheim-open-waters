using System.Collections.Generic;

namespace OpenWaters
{
    public class CustomTuningTests
    {
        private static Dictionary<string, float> Parse(
            Dictionary<string, string> text, out List<string> warnings)
        {
            List<string> log = new List<string>();
            Dictionary<string, float> overrides = CustomTuning.ParseOverrides(
                key => text.TryGetValue(key, out string value) ? value : string.Empty,
                message => log.Add(message));
            warnings = log;
            return overrides;
        }

        [Fact]
        public void PresetDefaults_MatchTheReferenceTable()
        {
            GenerationTuning low = PresetTuning.For(WorldSettings.LowIslands);
            Assert.Equal(0.35f, low.LandFraction);
            Assert.Equal(0.70f, low.FrequencyScale);
            Assert.Equal(0.35f, low.DetailDamping);
            Assert.Equal(85f, low.MountainCaveMinAltitude);

            GenerationTuning medium = PresetTuning.For(WorldSettings.MediumIslands);
            Assert.Equal(0.50f, medium.LandFraction);

            GenerationTuning high = PresetTuning.For(WorldSettings.HighIslands);
            Assert.Equal(0.70f, high.LandFraction);

            GenerationTuning vanilla = PresetTuning.For(WorldSettings.VanillaIslands);
            Assert.Equal(1f, vanilla.LandFraction);
            Assert.Equal(1f, vanilla.FrequencyScale);
            Assert.Equal(1f, vanilla.DetailDamping);
            Assert.Equal(0f, vanilla.IslandMaskStrength);
            Assert.Equal(0.20f, low.IslandMaskStrength);
            Assert.Equal(0.7f, low.IslandMaskScale);
            Assert.Equal(0.20f, medium.IslandMaskStrength);
        }

        [Fact]
        public void ParseOverrides_EmptyAndWhitespace_AreNotSet()
        {
            Dictionary<string, float> overrides = Parse(new Dictionary<string, string>
            {
                { "LandFraction", "" },
                { "FrequencyScale", "   " }
            }, out List<string> warnings);

            Assert.Empty(overrides);
            Assert.Empty(warnings);
        }

        [Fact]
        public void ParseOverrides_InvalidAndOutOfRange_WarnAndIgnore()
        {
            Dictionary<string, float> overrides = Parse(new Dictionary<string, string>
            {
                { "LandFraction", "abc" },
                { "FrequencyScale", "5" },
                { "DetailDamping", "-0.1" },
                { "IslandMaskStrength", "0,8" },
                { "MountainCaveMinDistance", "0.8" }
            }, out List<string> warnings);

            Assert.Single(overrides);
            Assert.Equal(0.8f, overrides["MountainCaveMinDistance"]);
            Assert.Equal(4, warnings.Count);
            foreach (string warning in warnings)
            {
                Assert.Contains("3 Custom - Generation", warning);
            }
        }

        [Fact]
        public void ParseOverrides_UsesInvariantCulture()
        {
            Dictionary<string, float> overrides = Parse(new Dictionary<string, string>
            {
                { "LandFraction", "0.8" }
            }, out List<string> warnings);

            Assert.Equal(0.8f, overrides["LandFraction"]);
            Assert.Empty(warnings);
        }

        [Fact]
        public void Resolve_FlagOff_IgnoresAllOverrides()
        {
            Dictionary<string, float> overrides = new Dictionary<string, float>
            {
                { "LandFraction", 0.9f },
                { "IslandMaskStrength", 0.9f }
            };

            GenerationTuning tuning = CustomTuning.Resolve(
                WorldSettings.MediumIslands, false, overrides);

            Assert.Equal(PresetTuning.Medium.LandFraction, tuning.LandFraction);
            Assert.Equal(PresetTuning.Medium.IslandMaskStrength, tuning.IslandMaskStrength);
        }

        [Fact]
        public void Resolve_VanillaBaseWithFlagOn_IgnoresAllOverrides()
        {
            Dictionary<string, float> overrides = new Dictionary<string, float>
            {
                { "LandFraction", 0.9f }
            };

            GenerationTuning tuning = CustomTuning.Resolve(
                WorldSettings.VanillaIslands, true, overrides);

            Assert.Equal(PresetTuning.Vanilla.LandFraction, tuning.LandFraction);
        }

        [Fact]
        public void Resolve_OverridesOnlyTheSetFields()
        {
            Dictionary<string, float> overrides = new Dictionary<string, float>
            {
                { "LandFraction", 0.9f }
            };

            GenerationTuning tuning = CustomTuning.Resolve(
                WorldSettings.LowIslands, true, overrides);

            Assert.Equal(0.9f, tuning.LandFraction);
            Assert.Equal(PresetTuning.Low.FrequencyScale, tuning.FrequencyScale);
            Assert.Equal(PresetTuning.Low.DetailDamping, tuning.DetailDamping);
            Assert.Equal(PresetTuning.Low.MountainCaveMinAltitude, tuning.MountainCaveMinAltitude);
            Assert.Equal(PresetTuning.Low.DragonqueenMinAltitude, tuning.DragonqueenMinAltitude);
            Assert.Equal(0.35f, PresetTuning.Low.LandFraction);
        }

        [Fact]
        public void Resolve_OverridesTheGlobalGenerationValues()
        {
            Dictionary<string, float> overrides = new Dictionary<string, float>
            {
                { "IslandMaskStrength", 0.6f },
                { "IslandMaskScale", 1.2f }
            };

            GenerationTuning tuning = CustomTuning.Resolve(
                WorldSettings.MediumIslands, true, overrides);

            Assert.Equal(0.6f, tuning.IslandMaskStrength);
            Assert.Equal(1.2f, tuning.IslandMaskScale);
            Assert.Equal(PresetTuning.Medium.LandFraction, tuning.LandFraction);
            Assert.Equal(PresetTuning.Medium.MountainCaveMinAltitude,
                tuning.MountainCaveMinAltitude);
        }

        [Fact]
        public void Fields_CoverTheTwoCustomSections()
        {
            Assert.Equal(10, CustomTuning.Fields.Length);
            Assert.Equal(5, CustomTuning.Fields.Count(
                field => field.Section == CustomTuning.GenerationSection));
            Assert.Equal(5, CustomTuning.Fields.Count(
                field => field.Section == CustomTuning.LocationsSection));
        }

        [Fact]
        public void Resolve_HighBaseInheritsHighDefaults()
        {
            GenerationTuning tuning = CustomTuning.Resolve(
                WorldSettings.HighIslands, true, new Dictionary<string, float>
                {
                    { "MountainCaveMinAltitude", 70f }
                });

            Assert.Equal(PresetTuning.High.LandFraction, tuning.LandFraction);
            Assert.Equal(70f, tuning.MountainCaveMinAltitude);
            Assert.Equal(PresetTuning.High.MountainCaveMinDistance, tuning.MountainCaveMinDistance);
        }
    }
}
