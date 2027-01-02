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
        public const int MinWorldRadius = 6000;
        public const int MaxWorldRadius = 10000;
        public const int DefaultWorldRadius = 10000;
        public const int MaxBiomeLimit = 3;
        public const int MaxStartBiomeLimit = 2;

        // Form snapshot: what the player selected. Only IslandAmount is used by
        // generation, as the on/off gate; the rest is UI/diagnostic state or
        // start-island options.
        public readonly int IslandAmount;
        public readonly int WorldRadius;
        public readonly int BiomeLimit;
        public readonly int StartBiomeLimit;
        public readonly bool ExcludeMountains;
        public readonly bool SmallStartIsland;
        public readonly float StartIslandSizeScale;
        public readonly bool UseCustomValues;
        public readonly int SidecarFormatVersion;
        public readonly int GeneratorVersionValue;
        public readonly string Uid;
        public readonly string ModVersion;

        // Generation data: one set of effective values, resolved when the world
        // was created. Nothing here depends on which preset or flag was chosen.
        private readonly GenerationTuning _tuning;

        public WorldSettings(
            int islandAmount,
            int worldRadius,
            int biomeLimit,
            int startBiomeLimit,
            bool excludeMountains,
            string modVersion = "0.1.0",
            GenerationTuning tuning = null,
            int sidecarFormatVersion = SidecarVersion,
            int generatorVersion = GeneratorVersion,
            string uid = null,
            bool smallStartIsland = false,
            float startIslandSizeScale = 1f,
            bool useCustomValues = false)
        {
            IslandAmount = islandAmount;
            WorldRadius = worldRadius;
            BiomeLimit = biomeLimit;
            StartBiomeLimit = startBiomeLimit;
            ExcludeMountains = excludeMountains;
            SmallStartIsland = smallStartIsland;
            StartIslandSizeScale = startIslandSizeScale;
            UseCustomValues = useCustomValues && islandAmount != VanillaIslands;
            SidecarFormatVersion = sidecarFormatVersion;
            GeneratorVersionValue = generatorVersion;
            Uid = uid;
            ModVersion = modVersion;
            // Vanilla keeps the untouched vanilla field, even if a hand-built
            // tuning or a stale sidecar contains other effective values.
            _tuning = islandAmount == VanillaIslands
                ? PresetTuning.Vanilla.Copy()
                : tuning != null
                    ? tuning.Copy()
                    : PresetTuning.For(islandAmount).Copy();
        }

        public static WorldSettings Vanilla => new WorldSettings(VanillaIslands, DefaultWorldRadius, 0, 0, false);

        // The stored preset is the only generation decision that still uses
        // IslandAmount: it gates whether the generator's tuning is applied.
        public bool AppliesTuning => IslandAmount != VanillaIslands;

        public bool AffectsGeneration =>
            AppliesTuning || ExcludeMountains || StartBiomeLimit != 0 ||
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

        public GenerationTuning Tuning => _tuning.Copy();

        public float LandFraction => _tuning.LandFraction;
        public float FrequencyScale => _tuning.FrequencyScale;
        public float DetailDamping => _tuning.DetailDamping;
        public float IslandMaskStrength => _tuning.IslandMaskStrength;
        public float IslandMaskScale => _tuning.IslandMaskScale;
        public float DragonqueenMinAltitude => _tuning.DragonqueenMinAltitude;
        public float MountainCaveMinAltitude => _tuning.MountainCaveMinAltitude;
        public float MountainCaveMinDistance => _tuning.MountainCaveMinDistance;
        public float HildirCaveMinAltitude => _tuning.HildirCaveMinAltitude;
        public float MountainRunestoneMinAltitude => _tuning.MountainRunestoneMinAltitude;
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
            WriteBool(text, "useCustomValues", settings.UseCustomValues);
            WriteFloat(text, "startIslandSizeScale", settings.StartIslandSizeScale);
            GenerationTuning tuning = settings.Tuning;
            foreach (CustomTuningField field in CustomTuning.Fields)
            {
                WriteFloat(text, field.SidecarKey, field.Get(tuning));
            }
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

            bool useCustomValues = false;
            if (values.TryGetValue("useCustomValues", out string customText) &&
                !bool.TryParse(customText, out useCustomValues))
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
                !TryGetBool(values, "excludeMountains", out bool excludeMountains))
            {
                return false;
            }

            GenerationTuning tuning = new GenerationTuning();
            foreach (CustomTuningField field in CustomTuning.Fields)
            {
                if (!TryGetFloat(values, field.SidecarKey, out float value) ||
                    !IsInRange(value, field.Min, field.Max))
                {
                    return false;
                }
                field.Set(tuning, value);
            }

            if (islandAmount < WorldSettings.LowIslands ||
                islandAmount > WorldSettings.HighIslands ||
                worldRadius < WorldSettings.MinWorldRadius ||
                worldRadius > WorldSettings.MaxWorldRadius ||
                biomeLimit < 0 || biomeLimit > WorldSettings.MaxBiomeLimit ||
                startBiomeLimit < 0 || startBiomeLimit > WorldSettings.MaxStartBiomeLimit)
            {
                return false;
            }

            settings = new WorldSettings(
                islandAmount, worldRadius, biomeLimit, startBiomeLimit, excludeMountains,
                modVersion, tuning, version, generatorVersion, uid,
                smallStartIsland, startIslandSizeScale, useCustomValues);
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
