using System;
using System.Collections.Generic;
using System.Globalization;

namespace OpenWaters
{
    // The single set of values the generator uses. It is resolved when a world is
    // created and frozen in the sidecar; presets and config only supply the values.
    internal sealed class GenerationTuning
    {
        public float LandFraction;
        public float FrequencyScale;
        public float DetailDamping;
        public float DragonqueenMinAltitude;
        public float MountainCaveMinAltitude;
        public float MountainCaveMinDistance;
        public float HildirCaveMinAltitude;
        public float MountainRunestoneMinAltitude;
        public float IslandMaskStrength;
        public float IslandMaskScale;

        public GenerationTuning Copy()
        {
            return new GenerationTuning
            {
                LandFraction = LandFraction,
                FrequencyScale = FrequencyScale,
                DetailDamping = DetailDamping,
                DragonqueenMinAltitude = DragonqueenMinAltitude,
                MountainCaveMinAltitude = MountainCaveMinAltitude,
                MountainCaveMinDistance = MountainCaveMinDistance,
                HildirCaveMinAltitude = HildirCaveMinAltitude,
                MountainRunestoneMinAltitude = MountainRunestoneMinAltitude,
                IslandMaskStrength = IslandMaskStrength,
                IslandMaskScale = IslandMaskScale
            };
        }
    }

    internal sealed class CustomTuningField
    {
        public readonly string Key;
        public readonly float Min;
        public readonly float Max;
        public readonly string Description;
        public readonly string Group;
        private readonly Func<GenerationTuning, float> _get;
        private readonly Action<GenerationTuning, float> _set;

        public CustomTuningField(
            string key,
            float min,
            float max,
            string description,
            Func<GenerationTuning, float> get,
            Action<GenerationTuning, float> set,
            string group = "generation")
        {
            Key = key;
            Min = min;
            Max = max;
            Description = description;
            Group = group;
            _get = get;
            _set = set;
        }

        public void Set(GenerationTuning tuning, float value)
        {
            _set(tuning, value);
        }

        public float Get(GenerationTuning tuning)
        {
            return _get(tuning);
        }

        public string SidecarKey =>
            char.ToLowerInvariant(Key[0]) + Key.Substring(1);

        public string Section => Group == "generation"
            ? CustomTuning.GenerationSection
            : CustomTuning.LocationsSection;

        public string PresetValuesText =>
            "Low " + Format(Get(PresetTuning.Low)) +
            " / Medium " + Format(Get(PresetTuning.Medium)) +
            " / High " + Format(Get(PresetTuning.High)) +
            " / Vanilla " + Format(Get(PresetTuning.Vanilla));

        private static string Format(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        public string RangeText => $"{Min.ToString(CultureInfo.InvariantCulture)}–" +
                                  Max.ToString(CultureInfo.InvariantCulture);

        public bool TryParse(string text, out float value, out string warning)
        {
            value = 0f;
            warning = string.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            if (!float.TryParse(
                    text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                float.IsNaN(value) || float.IsInfinity(value) || value < Min || value > Max)
            {
                warning = $"[Config] [{Section}] {Key}='{text}' is not a number in " +
                          $"{RangeText}; ignoring it and inheriting the preset value.";
                return false;
            }
            return true;
        }
    }

    internal static class CustomTuning
    {
        public const string GenerationSection = "3 Custom - Generation";
        public const string LocationsSection = "4 Custom - Locations";

        public static readonly CustomTuningField[] Fields =
        {
            new CustomTuningField("LandFraction", 0.01f, 1f,
                "Target land share relative to vanilla land on the same seed, not a percentage of the map. Drives the automatic noise-power land reduction. Higher values mean more land.",
                t => t.LandFraction, (t, v) => t.LandFraction = v),
            new CustomTuningField("FrequencyScale", 0.10f, 2f,
                "Noise frequency multiplier. Lower values create fewer, larger islands; higher values create more, smaller islands.",
                t => t.FrequencyScale, (t, v) => t.FrequencyScale = v),
            new CustomTuningField("DetailDamping", 0f, 1f,
                "Multiplier for the fine detail octave. Lower values give smoother coastlines and terrain; 0 removes the fine detail, 1 keeps full detail.",
                t => t.DetailDamping, (t, v) => t.DetailDamping = v),
            new CustomTuningField("IslandMaskStrength", 0f, 1f,
                "Strength of the slow island mask. Higher values make a stronger mix of large continents and small archipelagos.",
                t => t.IslandMaskStrength, (t, v) => t.IslandMaskStrength = v),
            new CustomTuningField("IslandMaskScale", 0.2f, 2f,
                "Size of the mask regions. Lower values create larger regions.",
                t => t.IslandMaskScale, (t, v) => t.IslandMaskScale = v),
            new CustomTuningField("DragonqueenMinAltitude", 0f, 500f,
                "Minimum terrain height in metres for the Dragonqueen altar.",
                t => t.DragonqueenMinAltitude, (t, v) => t.DragonqueenMinAltitude = v,
                "location placement"),
            new CustomTuningField("MountainCaveMinAltitude", 0f, 500f,
                "Minimum terrain height in metres for MountainCave02.",
                t => t.MountainCaveMinAltitude, (t, v) => t.MountainCaveMinAltitude = v,
                "location placement"),
            new CustomTuningField("MountainCaveMinDistance", 0f, 1000f,
                "Minimum distance in metres between mountain caves.",
                t => t.MountainCaveMinDistance, (t, v) => t.MountainCaveMinDistance = v,
                "location placement"),
            new CustomTuningField("HildirCaveMinAltitude", 0f, 500f,
                "Minimum terrain height in metres for Hildir_cave.",
                t => t.HildirCaveMinAltitude, (t, v) => t.HildirCaveMinAltitude = v,
                "location placement"),
            new CustomTuningField("MountainRunestoneMinAltitude", 0f, 500f,
                "Minimum terrain height in metres for Runestone_Mountains.",
                t => t.MountainRunestoneMinAltitude, (t, v) => t.MountainRunestoneMinAltitude = v,
                "location placement")
        };

        // Appended to every custom key description, next to that key's own
        // preset defaults. General setup stays in the UseCustomValues comment.
        public const string FieldNotes =
            "Leave empty to inherit the selected preset. Invalid or out-of-range " +
            "values are ignored with a warning in the New World UI; on a dedicated " +
            "server they stop startup with an error.";

        public static Dictionary<string, float> ParseOverrides(
            Func<string, string> read, Action<string> warn)
        {
            Dictionary<string, float> values =
                new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            if (read == null)
            {
                return values;
            }
            foreach (CustomTuningField field in Fields)
            {
                if (field.TryParse(read(field.Key), out float value, out string warning))
                {
                    values[field.Key] = value;
                }
                else if (!string.IsNullOrEmpty(warning) && warn != null)
                {
                    warn(warning);
                }
            }
            return values;
        }

        public static GenerationTuning Resolve(
            int islandAmount, bool useCustomValues, Dictionary<string, float> overrides)
        {
            GenerationTuning tuning = PresetTuning.For(islandAmount).Copy();
            if (!useCustomValues || islandAmount == WorldSettings.VanillaIslands ||
                overrides == null)
            {
                return tuning;
            }
            foreach (CustomTuningField field in Fields)
            {
                if (overrides.TryGetValue(field.Key, out float value))
                {
                    field.Set(tuning, value);
                }
            }
            return tuning;
        }
    }

    internal static class PresetTuning
    {
        public static readonly GenerationTuning Low = new GenerationTuning
        {
            LandFraction = 0.35f,
            FrequencyScale = 0.70f,
            DetailDamping = 0.35f,
            DragonqueenMinAltitude = 80f,
            MountainCaveMinAltitude = 85f,
            MountainCaveMinDistance = 150f,
            HildirCaveMinAltitude = 150f,
            MountainRunestoneMinAltitude = 90f,
            IslandMaskStrength = 0.20f,
            IslandMaskScale = 0.7f
        };

        public static readonly GenerationTuning Medium = new GenerationTuning
        {
            LandFraction = 0.50f,
            FrequencyScale = 0.70f,
            DetailDamping = 0.35f,
            DragonqueenMinAltitude = 80f,
            MountainCaveMinAltitude = 90f,
            MountainCaveMinDistance = 150f,
            HildirCaveMinAltitude = 150f,
            MountainRunestoneMinAltitude = 90f,
            IslandMaskStrength = 0.20f,
            IslandMaskScale = 0.7f
        };

        public static readonly GenerationTuning High = new GenerationTuning
        {
            LandFraction = 0.70f,
            FrequencyScale = 0.70f,
            DetailDamping = 0.35f,
            DragonqueenMinAltitude = 80f,
            MountainCaveMinAltitude = 90f,
            MountainCaveMinDistance = 150f,
            HildirCaveMinAltitude = 150f,
            MountainRunestoneMinAltitude = 90f,
            IslandMaskStrength = 0.20f,
            IslandMaskScale = 0.7f
        };

        public static readonly GenerationTuning Vanilla = new GenerationTuning
        {
            LandFraction = 1f,
            FrequencyScale = 1f,
            DetailDamping = 1f,
            DragonqueenMinAltitude = 80f,
            MountainCaveMinAltitude = 90f,
            MountainCaveMinDistance = 150f,
            HildirCaveMinAltitude = 150f,
            MountainRunestoneMinAltitude = 90f,
            IslandMaskStrength = 0f,
            IslandMaskScale = 0.7f
        };

        public static GenerationTuning For(int islandAmount)
        {
            if (islandAmount == WorldSettings.LowIslands)
            {
                return Low;
            }
            if (islandAmount == WorldSettings.MediumIslands)
            {
                return Medium;
            }
            if (islandAmount == WorldSettings.HighIslands)
            {
                return High;
            }
            return Vanilla;
        }
    }
}
