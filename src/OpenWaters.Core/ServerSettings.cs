using System;
using System.Collections.Generic;
using System.Globalization;

namespace OpenWaters
{
    internal sealed class ServerSettingsConfig
    {
        public bool UseCustomValues;
        public float StartIslandSizeScale = 1f;
        public Func<string, string> ReadCustomValue;
    }

    internal static class ServerSettings
    {
        public const string PresetFlag = "-owPreset";
        public const string StartBiomeLimitFlag = "-owStartBiomeLimit";
        public const string ExcludeMountainsFlag = "-owExcludeMountains";
        public const string SmallStartIslandFlag = "-owSmallStartIsland";
        private const string FlagPrefix = "-ow";
        private const float MinStartIslandSizeScale = 0.5f;
        private const float MaxStartIslandSizeScale = 2f;

        public static bool TryResolve(
            string[] args,
            ServerSettingsConfig config,
            string modVersion,
            string uid,
            out WorldSettings settings,
            out string error)
        {
            settings = null;
            error = null;
            config ??= new ServerSettingsConfig();
            Dictionary<string, string> values = ParseFlags(args, out error);
            if (values == null)
            {
                return false;
            }

            if (!TryGetRequired(values, PresetFlag, out string presetText, ref error) ||
                !TryParsePreset(presetText, out int islandAmount, ref error))
            {
                return false;
            }

            if (!TryGetRequired(values, StartBiomeLimitFlag, out string biomeText, ref error) ||
                !int.TryParse(
                    biomeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int startBiomeLimit) ||
                startBiomeLimit < 0 || startBiomeLimit > WorldSettings.MaxStartBiomeLimit)
            {
                error ??=
                    $"Invalid value '{biomeText}' for {StartBiomeLimitFlag} " +
                    "(expected 0, 1 or 2).";
                return false;
            }

            if (!TryGetRequired(values, ExcludeMountainsFlag, out string mountainsText, ref error) ||
                !bool.TryParse(mountainsText, out bool excludeMountains))
            {
                error ??=
                    $"Invalid value '{mountainsText}' for {ExcludeMountainsFlag} " +
                    "(expected true or false).";
                return false;
            }

            if (!TryGetRequired(values, SmallStartIslandFlag, out string smallText, ref error) ||
                !bool.TryParse(smallText, out bool smallStartIsland))
            {
                error ??=
                    $"Invalid value '{smallText}' for {SmallStartIslandFlag} " +
                    "(expected true or false).";
                return false;
            }

            float scale = config.StartIslandSizeScale;
            if (float.IsNaN(scale) || float.IsInfinity(scale) ||
                scale < MinStartIslandSizeScale || scale > MaxStartIslandSizeScale)
            {
                error =
                    $"Invalid StartIslandSizeScale value '{scale.ToString(CultureInfo.InvariantCulture)}' " +
                    "(expected 0.5 to 2).";
                return false;
            }

            GenerationTuning tuning;
            if (config.UseCustomValues)
            {
                if (islandAmount == WorldSettings.VanillaIslands)
                {
                    error = "UseCustomValues requires -owPreset Low, Medium or High.";
                    return false;
                }
                if (!TryReadCustomOverrides(
                        config.ReadCustomValue, out Dictionary<string, float> overrides, ref error))
                {
                    return false;
                }
                tuning = CustomTuning.Resolve(islandAmount, true, overrides);
            }
            else
            {
                tuning = CustomTuning.Resolve(islandAmount, false, null);
            }

            settings = new WorldSettings(
                islandAmount,
                WorldSettings.DefaultWorldRadius,
                0,
                startBiomeLimit,
                excludeMountains,
                modVersion,
                tuning,
                uid: uid,
                smallStartIsland: smallStartIsland,
                startIslandSizeScale: scale,
                useCustomValues: config.UseCustomValues);
            return true;
        }

        private static Dictionary<string, string> ParseFlags(string[] args, out string error)
        {
            error = null;
            Dictionary<string, string> values =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (args == null)
            {
                return values;
            }

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (string.IsNullOrEmpty(arg) ||
                    !arg.StartsWith(FlagPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (!IsKnownFlag(arg))
                {
                    error = $"Unknown Open Waters argument '{arg}'.";
                    return null;
                }
                if (values.ContainsKey(arg))
                {
                    error = $"Duplicate Open Waters argument '{arg}'.";
                    return null;
                }
                if (i + 1 >= args.Length ||
                    args[i + 1].StartsWith(FlagPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    error = $"Missing value for Open Waters argument '{arg}'.";
                    return null;
                }
                values[arg] = args[++i];
            }
            return values;
        }

        private static bool IsKnownFlag(string flag)
        {
            return flag.Equals(PresetFlag, StringComparison.OrdinalIgnoreCase) ||
                   flag.Equals(StartBiomeLimitFlag, StringComparison.OrdinalIgnoreCase) ||
                   flag.Equals(ExcludeMountainsFlag, StringComparison.OrdinalIgnoreCase) ||
                   flag.Equals(SmallStartIslandFlag, StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryGetRequired(
            Dictionary<string, string> values, string flag, out string value, ref string error)
        {
            if (values.TryGetValue(flag, out value))
            {
                return true;
            }
            error ??= $"Missing required Open Waters argument {flag}.";
            return false;
        }

        private static bool TryParsePreset(string text, out int islandAmount, ref string error)
        {
            if (text.Equals("Low", StringComparison.OrdinalIgnoreCase))
            {
                islandAmount = WorldSettings.LowIslands;
                return true;
            }
            if (text.Equals("Medium", StringComparison.OrdinalIgnoreCase))
            {
                islandAmount = WorldSettings.MediumIslands;
                return true;
            }
            if (text.Equals("High", StringComparison.OrdinalIgnoreCase))
            {
                islandAmount = WorldSettings.HighIslands;
                return true;
            }
            if (text.Equals("Vanilla", StringComparison.OrdinalIgnoreCase))
            {
                islandAmount = WorldSettings.VanillaIslands;
                return true;
            }
            islandAmount = 0;
            error = $"Invalid value '{text}' for {PresetFlag} (expected Low, Medium, High or Vanilla).";
            return false;
        }

        private static bool TryReadCustomOverrides(
            Func<string, string> read,
            out Dictionary<string, float> overrides,
            ref string error)
        {
            overrides = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            if (read == null)
            {
                return true;
            }
            foreach (CustomTuningField field in CustomTuning.Fields)
            {
                string raw = read(field.Key);
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }
                if (!float.TryParse(
                        raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ||
                    float.IsNaN(value) || float.IsInfinity(value) ||
                    value < field.Min || value > field.Max)
                {
                    error =
                        $"Invalid value '{raw}' for custom setting [{field.Section}] {field.Key} " +
                        $"(expected {field.RangeText}).";
                    return false;
                }
                overrides[field.Key] = value;
            }
            return true;
        }
    }
}
