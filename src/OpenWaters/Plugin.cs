using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace OpenWaters
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInProcess("valheim.exe")]
    public class OpenWatersPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "valheim.openwaters";
        public const string PluginName = "Open Waters";
        public const string PluginVersion = "0.2.1";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> EnabledConfig;
        internal static ConfigEntry<bool> DebugSelfTestConfig;
        internal static ConfigEntry<bool> LocalSidecarFallbackConfig;
        internal static ConfigEntry<bool> SmallStartIslandConfig;
        internal static ConfigEntry<float> StartIslandSizeScaleConfig;
        internal static ConfigEntry<float> FewLandFractionConfig;
        internal static ConfigEntry<float> FewFrequencyScaleConfig;
        internal static ConfigEntry<float> FewDetailDampingConfig;
        internal static ConfigEntry<float> MediumLandFractionConfig;
        internal static ConfigEntry<float> MediumFrequencyScaleConfig;
        internal static ConfigEntry<float> MediumDetailDampingConfig;
        internal static ConfigEntry<float> NoisePowerOverrideConfig;
        internal static ConfigEntry<float> IslandMaskStrengthConfig;
        internal static ConfigEntry<float> IslandMaskScaleConfig;
        internal static ConfigEntry<float> FewDragonqueenAltitudeConfig;
        internal static ConfigEntry<float> FewMountainCaveAltitudeConfig;
        internal static ConfigEntry<float> FewMountainCaveDistanceConfig;
        internal static ConfigEntry<float> FewHildirCaveAltitudeConfig;
        internal static ConfigEntry<float> FewMountainRunestoneAltitudeConfig;
        internal static ConfigEntry<float> MediumDragonqueenAltitudeConfig;
        internal static ConfigEntry<float> MediumMountainCaveAltitudeConfig;
        internal static ConfigEntry<float> MediumMountainCaveDistanceConfig;
        internal static ConfigEntry<float> MediumHildirCaveAltitudeConfig;
        internal static ConfigEntry<float> MediumMountainRunestoneAltitudeConfig;

        private void Awake()
        {
            Log = Logger;
            EnabledConfig = Config.Bind(
                "General",
                "Enabled",
                true,
                "Enable Open Waters world generation and UI controls.");
            DebugSelfTestConfig = Config.Bind(
                "General",
                "DebugSelfTest",
                false,
                "Run built-in generation and network checks at startup and write results to the log.");
            LocalSidecarFallbackConfig = Config.Bind(
                "General",
                "LocalSidecarFallback",
                false,
                "Use a manually copied OpenWaters.worldSettings when the server does not provide compatible settings.");
            SmallStartIslandConfig = Config.Bind(
                "General",
                "SmallStartIsland",
                false,
                "Generate a small starting island or cluster near the world centre.");
            StartIslandSizeScaleConfig = BindFloat(
                "General",
                "StartIslandSizeScale",
                1f,
                0.5f,
                2f,
                "Size multiplier for the generated starting island: 0.5 halves it, 2 doubles it.");

            FewLandFractionConfig = BindFloat(
                "Few",
                "LandFraction",
                0.35f,
                0.01f,
                1f,
                "Target land fraction for Few (relative to vanilla land).");
            FewFrequencyScaleConfig = BindFloat(
                "Few",
                "FrequencyScale",
                0.60f,
                0.10f,
                2f,
                "Noise frequency multiplier for Few. Lower values create larger islands.");
            FewDetailDampingConfig = BindFloat(
                "Few",
                "DetailDamping",
                0.35f,
                0f,
                1f,
                "Detail noise multiplier for Few.");
            MediumLandFractionConfig = BindFloat(
                "Medium",
                "LandFraction",
                0.50f,
                0.01f,
                1f,
                "Target land fraction for Medium (relative to vanilla land).");
            MediumFrequencyScaleConfig = BindFloat(
                "Medium",
                "FrequencyScale",
                0.70f,
                0.10f,
                2f,
                "Noise frequency multiplier for Medium. Lower values create larger islands.");
            MediumDetailDampingConfig = BindFloat(
                "Medium",
                "DetailDamping",
                0.35f,
                0f,
                1f,
                "Detail noise multiplier for Medium.");
            NoisePowerOverrideConfig = BindFloat(
                "Generation",
                "NoisePowerOverride",
                0f,
                0f,
                4f,
                "Noise power exponent for land reduction. 0 derives it from the target land " +
                "fraction; higher values remove more land. Used by mode 1.");
            IslandMaskStrengthConfig = BindFloat(
                "Generation",
                "IslandMaskStrength",
                0.20f,
                0f,
                1f,
                "Strength of the slow island mask in mode 1. Higher values make a stronger " +
                "mix of large continents and small archipelagos.");
            IslandMaskScaleConfig = BindFloat(
                "Generation",
                "IslandMaskScale",
                0.7f,
                0.2f,
                2f,
                "Size of the mask regions in mode 1. Lower values create larger regions.");

            FewDragonqueenAltitudeConfig = BindFloat(
                "Few", "DragonqueenMinAltitude", 80f, 0f, 500f,
                "Minimum altitude for the Dragonqueen altar with the Few preset.");
            FewMountainCaveAltitudeConfig = BindFloat(
                "Few", "MountainCaveMinAltitude", 85f, 0f, 500f,
                "Minimum altitude for mountain caves with the Few preset.");
            FewMountainCaveDistanceConfig = BindFloat(
                "Few", "MountainCaveMinDistance", 150f, 0f, 1000f,
                "Minimum distance between mountain caves with the Few preset.");
            FewHildirCaveAltitudeConfig = BindFloat(
                "Few", "HildirCaveMinAltitude", 150f, 0f, 500f,
                "Minimum altitude for Hildir's cave with the Few preset.");
            FewMountainRunestoneAltitudeConfig = BindFloat(
                "Few", "MountainRunestoneMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain runestones with the Few preset.");
            MediumDragonqueenAltitudeConfig = BindFloat(
                "Medium", "DragonqueenMinAltitude", 80f, 0f, 500f,
                "Minimum altitude for the Dragonqueen altar with the Medium preset.");
            MediumMountainCaveAltitudeConfig = BindFloat(
                "Medium", "MountainCaveMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain caves with the Medium preset.");
            MediumMountainCaveDistanceConfig = BindFloat(
                "Medium", "MountainCaveMinDistance", 150f, 0f, 1000f,
                "Minimum distance between mountain caves with the Medium preset.");
            MediumHildirCaveAltitudeConfig = BindFloat(
                "Medium", "HildirCaveMinAltitude", 150f, 0f, 500f,
                "Minimum altitude for Hildir's cave with the Medium preset.");
            MediumMountainRunestoneAltitudeConfig = BindFloat(
                "Medium", "MountainRunestoneMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain runestones with the Medium preset.");

            OpenWatersSettings.Enabled = EnabledConfig.Value;
            OpenWatersSettings.DebugSelfTest = DebugSelfTestConfig.Value;
            OpenWatersSettings.LocalSidecarFallback = LocalSidecarFallbackConfig.Value;
            OpenWatersSettings.SmallStartIsland = SmallStartIslandConfig.Value;
            OpenWatersSettings.StartIslandSizeScale = StartIslandSizeScaleConfig.Value;

            new Harmony(PluginGuid).PatchAll();
            if (OpenWatersSettings.DebugSelfTest)
            {
                SelfTest.Run(message => Log.LogInfo(message));
            }
            gameObject.AddComponent<WorldCreationUI>();
            Log.LogInfo($"Open Waters plugin loaded (enabled={OpenWatersSettings.Enabled}).");
        }

        private void Update()
        {
            LocationAudit.Tick();
            SpawnAligner.Tick();
        }

        private ConfigEntry<float> BindFloat(
            string section,
            string key,
            float defaultValue,
            float min,
            float max,
            string description)
        {
            return Config.Bind(
                section,
                key,
                defaultValue,
                new ConfigDescription(description, new AcceptableValueRange<float>(min, max)));
        }

        internal static void SetEnabled(bool enabled)
        {
            OpenWatersSettings.Enabled = enabled;
            if (EnabledConfig != null)
            {
                EnabledConfig.Value = enabled;
                EnabledConfig.ConfigFile.Save();
            }
            Log.LogInfo($"Open Waters enabled={enabled}");
        }
    }
}
