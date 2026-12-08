using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OpenWaters
{
    internal sealed class WorldSettings
    {
        public const int SidecarVersion = 3;
        public const int GeneratorVersion = 3;
        private static readonly int[] _supportedGeneratorVersions = { GeneratorVersion };
        public static string SupportedVersionsText => string.Join(", ", _supportedGeneratorVersions);

        public const int LowIslands = 0;
        public const int MediumIslands = 1;
        public const int VanillaIslands = 2;
        public const int HighIslands = 3;
        public const float HighLandFractionDefault = 0.70f;
        public const float HighFrequencyScaleDefault = 0.70f;
        public const float HighDetailDampingDefault = 0.35f;
        public const float HighDragonqueenAltitudeDefault = 80f;
        public const float HighMountainCaveAltitudeDefault = 90f;
        public const float HighHildirCaveAltitudeDefault = 150f;
        public const float HighMountainRunestoneAltitudeDefault = 90f;
        public const float HighMountainCaveDistanceDefault = 150f;
        public const int MinWorldRadius = 6000;
        public const int MaxWorldRadius = 10000;
        public const int DefaultWorldRadius = 10000;
        public const int MaxBiomeLimit = 3;

        public readonly int IslandAmount;
        public readonly int WorldRadius;
        public readonly int BiomeLimit;
        public readonly int StartBiomeLimit;
        public readonly bool ExcludeMountains;
        public readonly bool SmallStartIsland;
        public readonly float StartIslandSizeScale;
        public readonly int SidecarFormatVersion;
        public readonly int GeneratorVersionValue;
        public readonly string Uid;
        public readonly string ModVersion;
        public readonly float LowLandFraction;
        public readonly float LowFrequencyScale;
        public readonly float LowDetailDamping;
        public readonly float MediumLandFraction;
        public readonly float MediumFrequencyScale;
        public readonly float MediumDetailDamping;
        public readonly float HighLandFraction;
        public readonly float HighFrequencyScale;
        public readonly float HighDetailDamping;
        public readonly float NoisePowerOverride;
        public readonly float IslandMaskStrength;
        public readonly float IslandMaskScale;
        public readonly float LowDragonqueenAltitude;
        public readonly float LowMountainCaveAltitude;
        public readonly float LowHildirCaveAltitude;
        public readonly float LowMountainRunestoneAltitude;
        public readonly float MediumDragonqueenAltitude;
        public readonly float MediumMountainCaveAltitude;
        public readonly float MediumHildirCaveAltitude;
        public readonly float MediumMountainRunestoneAltitude;
        public readonly float LowMountainCaveDistance;
        public readonly float MediumMountainCaveDistance;
        public readonly float HighDragonqueenAltitude;
        public readonly float HighMountainCaveAltitude;
        public readonly float HighHildirCaveAltitude;
        public readonly float HighMountainRunestoneAltitude;
        public readonly float HighMountainCaveDistance;

        public WorldSettings(
            int islandAmount,
            int worldRadius,
            int biomeLimit,
            int startBiomeLimit,
            bool excludeMountains,
            string modVersion = "0.1.0",
            float lowLandFraction = 0.35f,
            float lowFrequencyScale = 0.70f,
            float lowDetailDamping = 0.35f,
            float mediumLandFraction = 0.50f,
            float mediumFrequencyScale = 0.70f,
            float mediumDetailDamping = 0.35f,
            int sidecarFormatVersion = SidecarVersion,
            int generatorVersion = GeneratorVersion,
            string uid = null,
            float noisePowerOverride = 0f,
            float islandMaskStrength = 0.20f,
            float islandMaskScale = 0.7f,
            float lowDragonqueenAltitude = 80f,
            float lowMountainCaveAltitude = 85f,
            float lowHildirCaveAltitude = 150f,
            float lowMountainRunestoneAltitude = 90f,
            float mediumDragonqueenAltitude = 80f,
            float mediumMountainCaveAltitude = 90f,
            float mediumHildirCaveAltitude = 150f,
            float mediumMountainRunestoneAltitude = 90f,
            float lowMountainCaveDistance = 150f,
            float mediumMountainCaveDistance = 150f,
            bool smallStartIsland = false,
            float startIslandSizeScale = 1f,
            float highLandFraction = HighLandFractionDefault,
            float highFrequencyScale = HighFrequencyScaleDefault,
            float highDetailDamping = HighDetailDampingDefault,
            float highDragonqueenAltitude = HighDragonqueenAltitudeDefault,
            float highMountainCaveAltitude = HighMountainCaveAltitudeDefault,
            float highHildirCaveAltitude = HighHildirCaveAltitudeDefault,
            float highMountainRunestoneAltitude = HighMountainRunestoneAltitudeDefault,
            float highMountainCaveDistance = HighMountainCaveDistanceDefault)
        {
            IslandAmount = islandAmount;
            WorldRadius = worldRadius;
            BiomeLimit = biomeLimit;
            StartBiomeLimit = startBiomeLimit;
            ExcludeMountains = excludeMountains;
            SmallStartIsland = smallStartIsland;
            StartIslandSizeScale = startIslandSizeScale;
            ModVersion = modVersion;
            LowLandFraction = lowLandFraction;
            LowFrequencyScale = lowFrequencyScale;
            LowDetailDamping = lowDetailDamping;
            MediumLandFraction = mediumLandFraction;
            MediumFrequencyScale = mediumFrequencyScale;
            MediumDetailDamping = mediumDetailDamping;
            HighLandFraction = highLandFraction;
            HighFrequencyScale = highFrequencyScale;
            HighDetailDamping = highDetailDamping;
            SidecarFormatVersion = sidecarFormatVersion;
            GeneratorVersionValue = generatorVersion;
            Uid = uid;
            NoisePowerOverride = LandReduction.NormalizePower(noisePowerOverride);
            IslandMaskStrength = islandMaskStrength;
            IslandMaskScale = islandMaskScale;
            LowDragonqueenAltitude = lowDragonqueenAltitude;
            LowMountainCaveAltitude = lowMountainCaveAltitude;
            LowHildirCaveAltitude = lowHildirCaveAltitude;
            LowMountainRunestoneAltitude = lowMountainRunestoneAltitude;
            MediumDragonqueenAltitude = mediumDragonqueenAltitude;
            MediumMountainCaveAltitude = mediumMountainCaveAltitude;
            MediumHildirCaveAltitude = mediumHildirCaveAltitude;
            MediumMountainRunestoneAltitude = mediumMountainRunestoneAltitude;
            LowMountainCaveDistance = lowMountainCaveDistance;
            MediumMountainCaveDistance = mediumMountainCaveDistance;
            HighDragonqueenAltitude = highDragonqueenAltitude;
            HighMountainCaveAltitude = highMountainCaveAltitude;
            HighHildirCaveAltitude = highHildirCaveAltitude;
            HighMountainRunestoneAltitude = highMountainRunestoneAltitude;
            HighMountainCaveDistance = highMountainCaveDistance;
        }

        public static WorldSettings Vanilla => new WorldSettings(VanillaIslands, DefaultWorldRadius, 0, 0, false);

        public bool AffectsGeneration =>
            IslandAmount != VanillaIslands || ExcludeMountains || StartBiomeLimit != 0 ||
            SmallStartIsland;

        public bool IsGeneratorCompatible
        {
            get
            {
                foreach (int version in _supportedGeneratorVersions)
                {
                    if (version == GeneratorVersionValue)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public float LandFraction =>
            IslandAmount == LowIslands ? LowLandFraction :
            IslandAmount == MediumIslands ? MediumLandFraction :
            IslandAmount == HighIslands ? HighLandFraction : 1f;

        public float FrequencyScale =>
            IslandAmount == LowIslands ? LowFrequencyScale :
            IslandAmount == MediumIslands ? MediumFrequencyScale :
            IslandAmount == HighIslands ? HighFrequencyScale : 1f;

        public float DetailDamping =>
            IslandAmount == LowIslands ? LowDetailDamping :
            IslandAmount == MediumIslands ? MediumDetailDamping :
            IslandAmount == HighIslands ? HighDetailDamping : 1f;

        // Vanilla must stay vanilla outside the start area: the preset noise,
        // the advanced island mask and the power override apply only to the
        // reduced presets. The start island itself has its own fixed field.
        public float EffectiveIslandMaskStrength =>
            IslandAmount == VanillaIslands ? 0f : IslandMaskStrength;

        public float EffectiveNoisePowerOverride =>
            IslandAmount == VanillaIslands ? 0f : NoisePowerOverride;

        public float MountainCaveMinAltitude =>
            IslandAmount == LowIslands ? LowMountainCaveAltitude :
            IslandAmount == HighIslands ? HighMountainCaveAltitude :
            MediumMountainCaveAltitude;
        public float MountainCaveMinDistance =>
            IslandAmount == LowIslands ? LowMountainCaveDistance :
            IslandAmount == HighIslands ? HighMountainCaveDistance :
            MediumMountainCaveDistance;

        public float DragonqueenMinAltitude =>
            IslandAmount == LowIslands ? LowDragonqueenAltitude :
            IslandAmount == HighIslands ? HighDragonqueenAltitude :
            MediumDragonqueenAltitude;

        public float HildirCaveMinAltitude =>
            IslandAmount == LowIslands ? LowHildirCaveAltitude :
            IslandAmount == HighIslands ? HighHildirCaveAltitude :
            MediumHildirCaveAltitude;

        public float MountainRunestoneMinAltitude =>
            IslandAmount == LowIslands ? LowMountainRunestoneAltitude :
            IslandAmount == HighIslands ? HighMountainRunestoneAltitude :
            MediumMountainRunestoneAltitude;
    }

    internal static class WorldSettingsCodec
    {
        public static string IncompatibleSidecarMessage(
            string path, int fileVersion, int generatorVersion)
        {
            return $"Sidecar '{path}' uses file version {fileVersion} and generator version " +
                   $"{generatorVersion}; this mod requires file version {WorldSettings.SidecarVersion} " +
                   $"and generator version {WorldSettings.GeneratorVersion}. Create a new world, or install " +
                   "an Open Waters version that matches this world's generator version.";
        }

        public static string Serialize(WorldSettings settings, string seed, bool includeUid = true)
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("# Open Waters world settings");
            WriteInt(text, "version", settings.SidecarFormatVersion);
            WriteInt(text, "generatorVersion", settings.GeneratorVersionValue);
            if (includeUid && !string.IsNullOrEmpty(settings.Uid))
            {
                WriteString(text, "uid", settings.Uid);
            }
            WriteString(text, "modVersion", settings.ModVersion);
            WriteString(text, "seed", Encode(seed));
            WriteInt(text, "islandAmount", settings.IslandAmount);
            WriteInt(text, "worldRadius", settings.WorldRadius);
            WriteInt(text, "biomeLimit", settings.BiomeLimit);
            WriteInt(text, "startBiomeLimit", settings.StartBiomeLimit);
            WriteBool(text, "excludeMountains", settings.ExcludeMountains);
            WriteBool(text, "smallStartIsland", settings.SmallStartIsland);
            WriteFloat(text, "startIslandSizeScale", settings.StartIslandSizeScale);
            WriteFloat(text, "noisePowerOverride", settings.NoisePowerOverride);
            WriteFloat(text, "islandMaskStrength", settings.IslandMaskStrength);
            WriteFloat(text, "islandMaskScale", settings.IslandMaskScale);
            WriteFloat(text, "lowDragonqueenAltitude", settings.LowDragonqueenAltitude);
            WriteFloat(text, "lowMountainCaveAltitude", settings.LowMountainCaveAltitude);
            WriteFloat(text, "lowHildirCaveAltitude", settings.LowHildirCaveAltitude);
            WriteFloat(text, "lowMountainRunestoneAltitude", settings.LowMountainRunestoneAltitude);
            WriteFloat(text, "mediumDragonqueenAltitude", settings.MediumDragonqueenAltitude);
            WriteFloat(text, "mediumMountainCaveAltitude", settings.MediumMountainCaveAltitude);
            WriteFloat(text, "mediumHildirCaveAltitude", settings.MediumHildirCaveAltitude);
            WriteFloat(text, "mediumMountainRunestoneAltitude", settings.MediumMountainRunestoneAltitude);
            WriteFloat(text, "lowMountainCaveDistance", settings.LowMountainCaveDistance);
            WriteFloat(text, "mediumMountainCaveDistance", settings.MediumMountainCaveDistance);
            WriteFloat(text, "lowLandFraction", settings.LowLandFraction);
            WriteFloat(text, "lowFrequencyScale", settings.LowFrequencyScale);
            WriteFloat(text, "lowDetailDamping", settings.LowDetailDamping);
            WriteFloat(text, "mediumLandFraction", settings.MediumLandFraction);
            WriteFloat(text, "mediumFrequencyScale", settings.MediumFrequencyScale);
            WriteFloat(text, "mediumDetailDamping", settings.MediumDetailDamping);
            WriteFloat(text, "highLandFraction", settings.HighLandFraction);
            WriteFloat(text, "highFrequencyScale", settings.HighFrequencyScale);
            WriteFloat(text, "highDetailDamping", settings.HighDetailDamping);
            WriteFloat(text, "highDragonqueenAltitude", settings.HighDragonqueenAltitude);
            WriteFloat(text, "highMountainCaveAltitude", settings.HighMountainCaveAltitude);
            WriteFloat(text, "highHildirCaveAltitude", settings.HighHildirCaveAltitude);
            WriteFloat(text, "highMountainRunestoneAltitude", settings.HighMountainRunestoneAltitude);
            WriteFloat(text, "highMountainCaveDistance", settings.HighMountainCaveDistance);
            return text.ToString();
        }

        public static bool TryParse(string text, out WorldSettings settings)
        {
            return TryParseCore(text, out settings);
        }

        public static bool TryParseByUid(string text, string uid, out WorldSettings settings)
        {
            settings = null;
            if (string.IsNullOrEmpty(uid))
            {
                return false;
            }
            return TryParseCore(text, out settings) &&
                   string.Equals(settings.Uid, uid, StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryReadVersionInfo(
            string text, out int sidecarVersion, out int generatorVersion, out string uid)
        {
            sidecarVersion = 0;
            generatorVersion = 0;
            uid = null;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            bool hasVersion = false;
            bool hasGeneratorVersion = false;
            foreach (string rawLine in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }
                int separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    continue;
                }
                string key = line.Substring(0, separator).Trim();
                string value = line.Substring(separator + 1).Trim();
                if (key.Equals("version", StringComparison.OrdinalIgnoreCase))
                {
                    hasVersion = int.TryParse(
                        value, NumberStyles.Integer, CultureInfo.InvariantCulture, out sidecarVersion);
                }
                else if (key.Equals("generatorVersion", StringComparison.OrdinalIgnoreCase))
                {
                    hasGeneratorVersion = int.TryParse(
                        value, NumberStyles.Integer, CultureInfo.InvariantCulture, out generatorVersion);
                }
                else if (key.Equals("uid", StringComparison.OrdinalIgnoreCase) &&
                         !string.IsNullOrEmpty(value))
                {
                    uid = value;
                }
            }
            return hasVersion && hasGeneratorVersion;
        }

        private static bool TryParseCore(string text, out WorldSettings settings)
        {
            settings = null;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string rawLine in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }
                int separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    return false;
                }
                string key = line.Substring(0, separator).Trim();
                if (values.ContainsKey(key))
                {
                    return false;
                }
                values[key] = line.Substring(separator + 1).Trim();
            }

            string uid = null;
            if (values.TryGetValue("uid", out string storedUid) && !string.IsNullOrEmpty(storedUid))
            {
                uid = storedUid;
            }

            bool smallStartIsland = false;
            if (values.TryGetValue("smallStartIsland", out string smallStartText) &&
                !bool.TryParse(smallStartText, out smallStartIsland))
            {
                return false;
            }

            float startIslandSizeScale = 1f;
            if (values.TryGetValue("startIslandSizeScale", out string sizeScaleText) &&
                (!float.TryParse(
                    sizeScaleText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out startIslandSizeScale) ||
                 !IsInRange(startIslandSizeScale, 0.5f, 2f)))
            {
                return false;
            }

            if (!TryGetInt(values, "version", out int version) ||
                version != WorldSettings.SidecarVersion ||
                !TryGetInt(values, "generatorVersion", out int generatorVersion) ||
                !TryGetString(values, "modVersion", out string modVersion) ||
                !values.TryGetValue("seed", out string encodedSeed) ||
                !TryDecode(encodedSeed, out _) ||
                !TryGetInt(values, "islandAmount", out int islandAmount) ||
                !TryGetInt(values, "worldRadius", out int worldRadius) ||
                !TryGetInt(values, "biomeLimit", out int biomeLimit) ||
                !TryGetInt(values, "startBiomeLimit", out int startBiomeLimit) ||
                !TryGetBool(values, "excludeMountains", out bool excludeMountains) ||
                !TryGetFloat(values, "lowLandFraction", out float lowLandFraction) ||
                !TryGetFloat(values, "lowFrequencyScale", out float lowFrequencyScale) ||
                !TryGetFloat(values, "lowDetailDamping", out float lowDetailDamping) ||
                !TryGetFloat(values, "mediumLandFraction", out float mediumLandFraction) ||
                !TryGetFloat(values, "mediumFrequencyScale", out float mediumFrequencyScale) ||
                !TryGetFloat(values, "mediumDetailDamping", out float mediumDetailDamping))
            {
                return false;
            }

            float highLandFraction = WorldSettings.HighLandFractionDefault;
            float highFrequencyScale = WorldSettings.HighFrequencyScaleDefault;
            float highDetailDamping = WorldSettings.HighDetailDampingDefault;
            if (values.TryGetValue("highLandFraction", out string highLandText) &&
                (!float.TryParse(
                    highLandText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out highLandFraction) ||
                 !IsInRange(highLandFraction, 0.01f, 1f)))
            {
                return false;
            }
            if (values.TryGetValue("highFrequencyScale", out string highFrequencyText) &&
                (!float.TryParse(
                    highFrequencyText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out highFrequencyScale) ||
                 !IsInRange(highFrequencyScale, 0.10f, 2f)))
            {
                return false;
            }
            if (values.TryGetValue("highDetailDamping", out string highDetailText) &&
                (!float.TryParse(
                    highDetailText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out highDetailDamping) ||
                 !IsInRange(highDetailDamping, 0f, 1f)))
            {
                return false;
            }

            float noisePowerOverride = 0f;
            float islandMaskStrength = 0.20f;
            float islandMaskScale = 0.7f;
            if (values.TryGetValue("noisePowerOverride", out string powerText) &&
                (!float.TryParse(
                    powerText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out noisePowerOverride) ||
                 !IsInRange(noisePowerOverride, 0f, 4f)))
            {
                return false;
            }
            if (values.TryGetValue("islandMaskStrength", out string strengthText) &&
                (!float.TryParse(
                    strengthText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out islandMaskStrength) ||
                 !IsInRange(islandMaskStrength, 0f, 1f)))
            {
                return false;
            }
            if (values.TryGetValue("islandMaskScale", out string scaleText) &&
                (!float.TryParse(
                    scaleText, NumberStyles.Float, CultureInfo.InvariantCulture,
                    out islandMaskScale) ||
                 !IsInRange(islandMaskScale, 0.2f, 2f)))
            {
                return false;
            }

            Dictionary<string, (float Fallback, float Min, float Max)> floatFields =
                new Dictionary<string, (float, float, float)>
                {
                    { "lowDragonqueenAltitude", (80f, 0f, 500f) },
                    { "lowMountainCaveAltitude", (85f, 0f, 500f) },
                    { "lowHildirCaveAltitude", (150f, 0f, 500f) },
                    { "lowMountainRunestoneAltitude", (90f, 0f, 500f) },
                    { "mediumDragonqueenAltitude", (80f, 0f, 500f) },
                    { "mediumMountainCaveAltitude", (90f, 0f, 500f) },
                    { "mediumHildirCaveAltitude", (150f, 0f, 500f) },
                    { "mediumMountainRunestoneAltitude", (90f, 0f, 500f) },
                    { "lowMountainCaveDistance", (150f, 0f, 1000f) },
                    { "mediumMountainCaveDistance", (150f, 0f, 1000f) },
                    { "highDragonqueenAltitude", (WorldSettings.HighDragonqueenAltitudeDefault, 0f, 500f) },
                    { "highMountainCaveAltitude", (WorldSettings.HighMountainCaveAltitudeDefault, 0f, 500f) },
                    { "highHildirCaveAltitude", (WorldSettings.HighHildirCaveAltitudeDefault, 0f, 500f) },
                    { "highMountainRunestoneAltitude", (WorldSettings.HighMountainRunestoneAltitudeDefault, 0f, 500f) },
                    { "highMountainCaveDistance", (WorldSettings.HighMountainCaveDistanceDefault, 0f, 1000f) }
                };
            Dictionary<string, float> floatValues = new Dictionary<string, float>();
            foreach (KeyValuePair<string, (float Fallback, float Min, float Max)> entry in floatFields)
            {
                float value = entry.Value.Fallback;
                if (values.TryGetValue(entry.Key, out string fieldText) &&
                    (!float.TryParse(
                        fieldText, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                     !IsInRange(value, entry.Value.Min, entry.Value.Max)))
                {
                    return false;
                }
                floatValues[entry.Key] = value;
            }

            if (islandAmount < WorldSettings.LowIslands ||
                islandAmount > WorldSettings.HighIslands ||
                worldRadius < WorldSettings.MinWorldRadius ||
                worldRadius > WorldSettings.MaxWorldRadius ||
                biomeLimit < 0 || biomeLimit > WorldSettings.MaxBiomeLimit ||
                startBiomeLimit < 0 || startBiomeLimit > WorldSettings.MaxBiomeLimit ||
                !IsInRange(lowLandFraction, 0.01f, 1f) ||
                !IsInRange(lowFrequencyScale, 0.10f, 2f) ||
                !IsInRange(lowDetailDamping, 0f, 1f) ||
                !IsInRange(mediumLandFraction, 0.01f, 1f) ||
                !IsInRange(mediumFrequencyScale, 0.10f, 2f) ||
                !IsInRange(mediumDetailDamping, 0f, 1f) ||
                !IsInRange(highLandFraction, 0.01f, 1f) ||
                !IsInRange(highFrequencyScale, 0.10f, 2f) ||
                !IsInRange(highDetailDamping, 0f, 1f))
            {
                return false;
            }

            settings = new WorldSettings(
                islandAmount, worldRadius, biomeLimit, startBiomeLimit, excludeMountains,
                modVersion, lowLandFraction, lowFrequencyScale, lowDetailDamping,
                mediumLandFraction, mediumFrequencyScale, mediumDetailDamping,
                version, generatorVersion, uid,
                noisePowerOverride, islandMaskStrength, islandMaskScale,
                floatValues["lowDragonqueenAltitude"], floatValues["lowMountainCaveAltitude"],
                floatValues["lowHildirCaveAltitude"], floatValues["lowMountainRunestoneAltitude"],
                floatValues["mediumDragonqueenAltitude"], floatValues["mediumMountainCaveAltitude"],
                floatValues["mediumHildirCaveAltitude"], floatValues["mediumMountainRunestoneAltitude"],
                floatValues["lowMountainCaveDistance"],
                floatValues["mediumMountainCaveDistance"], smallStartIsland,
                startIslandSizeScale,
                highLandFraction, highFrequencyScale, highDetailDamping,
                floatValues["highDragonqueenAltitude"],
                floatValues["highMountainCaveAltitude"],
                floatValues["highHildirCaveAltitude"],
                floatValues["highMountainRunestoneAltitude"],
                floatValues["highMountainCaveDistance"]);
            return true;
        }

        private static bool IsInRange(float value, float min, float max)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) &&
                   value >= min && value <= max;
        }

        private static string Encode(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        }

        private static bool TryDecode(string value, out string decoded)
        {
            decoded = null;
            try
            {
                decoded = Encoding.UTF8.GetString(Convert.FromBase64String(value));
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static void WriteInt(StringBuilder text, string key, int value)
        {
            text.Append(key).Append('=').Append(value.ToString(CultureInfo.InvariantCulture)).Append('\n');
        }

        private static void WriteBool(StringBuilder text, string key, bool value)
        {
            text.Append(key).Append('=').Append(value ? "true" : "false").Append('\n');
        }

        private static void WriteFloat(StringBuilder text, string key, float value)
        {
            text.Append(key).Append('=').Append(value.ToString("R", CultureInfo.InvariantCulture)).Append('\n');
        }

        private static void WriteString(StringBuilder text, string key, string value)
        {
            text.Append(key).Append('=').Append(value).Append('\n');
        }

        private static bool TryGetString(Dictionary<string, string> values, string key, out string value)
        {
            return values.TryGetValue(key, out value) && !string.IsNullOrEmpty(value);
        }

        private static bool TryGetInt(Dictionary<string, string> values, string key, out int value)
        {
            value = 0;
            return values.TryGetValue(key, out string text) &&
                int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryGetBool(Dictionary<string, string> values, string key, out bool value)
        {
            value = false;
            return values.TryGetValue(key, out string text) && bool.TryParse(text, out value);
        }

        private static bool TryGetFloat(Dictionary<string, string> values, string key, out float value)
        {
            value = 0f;
            return values.TryGetValue(key, out string text) &&
                float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }

    internal static class SidecarLocator
    {
        public static List<SidecarCandidate> FindCandidates(
            string[] directories,
            string uid,
            System.Func<string, string> read,
            System.Func<string, string> toSidecarPath)
        {
            List<SidecarCandidate> candidates = new List<SidecarCandidate>();
            if (directories == null || string.IsNullOrEmpty(uid))
            {
                return candidates;
            }
            foreach (string directory in directories)
            {
                string path = toSidecarPath(directory);
                try
                {
                    if (WorldSettingsCodec.TryReadVersionInfo(
                            read(path), out int version, out int generatorVersion,
                            out string fileUid) &&
                        string.Equals(fileUid, uid, StringComparison.OrdinalIgnoreCase))
                    {
                        candidates.Add(new SidecarCandidate(path, version, generatorVersion, fileUid));
                    }
                }
                catch (System.Exception)
                {
                }
            }
            return candidates;
        }

        public static string FindByUid(
            string[] directories,
            string uid,
            System.Func<string, string> read,
            System.Func<string, string> toSidecarPath)
        {
            return SidecarSelection.PickBest(
                FindCandidates(directories, uid, read, toSidecarPath), uid);
        }

    }

    internal interface ISidecarStorage
    {
        bool Exists(string path);
        string Read(string path);
        void Write(string path, string text);
        void Delete(string path);
        void Move(string source, string destination);
        string[] GetDirectories(string path);
    }

    internal sealed class FileSidecarStorage : ISidecarStorage
    {
        public bool Exists(string path) => System.IO.File.Exists(path);
        public string Read(string path) => System.IO.File.ReadAllText(path);
        public void Write(string path, string text) => System.IO.File.WriteAllText(path, text);
        public void Delete(string path) => System.IO.File.Delete(path);
        public void Move(string source, string destination) => System.IO.File.Move(source, destination);
        public string[] GetDirectories(string path) => System.IO.Directory.GetDirectories(path);
    }
}
