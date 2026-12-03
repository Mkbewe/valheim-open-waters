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
        public const string PluginVersion = "0.3.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> EnabledConfig;
        internal static ConfigEntry<bool> DebugSelfTestConfig;
        internal static ConfigEntry<bool> LocalSidecarFallbackConfig;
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
                "1 General",
                "Enabled",
                true,
                "Enable Open Waters world generation and UI controls.");
            DebugSelfTestConfig = Config.Bind(
                "1 General",
                "DebugSelfTest",
                false,
                "Run built-in generation and network checks at startup and write results to the log.");
            LocalSidecarFallbackConfig = Config.Bind(
                "1 General",
                "LocalSidecarFallback",
                false,
                "Use a manually copied OpenWaters.worldSettings when the server does not provide compatible settings.");
            StartIslandSizeScaleConfig = BindFloat(
                "2 Generation",
                "StartIslandSizeScale",
                1f,
                0.5f,
                2f,
                "How much of the seed-shaped start-island outline becomes land: lower values leave more water and a thinner core, higher values fill the outline. Only used with Small island.");

            FewLandFractionConfig = BindFloat(
                "3 Few",
                "LandFraction",
                0.35f,
                0.01f,
                1f,
                "Target land fraction for Few (relative to vanilla land).");
            FewFrequencyScaleConfig = BindFloat(
                "3 Few",
                "FrequencyScale",
                0.60f,
                0.10f,
                2f,
                "Noise frequency multiplier for Few. Lower values create larger islands.");
            FewDetailDampingConfig = BindFloat(
                "3 Few",
                "DetailDamping",
                0.35f,
                0f,
                1f,
                "Detail noise multiplier for Few.");
            MediumLandFractionConfig = BindFloat(
                "4 Medium",
                "LandFraction",
                0.50f,
                0.01f,
                1f,
                "Target land fraction for Medium (relative to vanilla land).");
            MediumFrequencyScaleConfig = BindFloat(
                "4 Medium",
                "FrequencyScale",
                0.70f,
                0.10f,
                2f,
                "Noise frequency multiplier for Medium. Lower values create larger islands.");
            MediumDetailDampingConfig = BindFloat(
                "4 Medium",
                "DetailDamping",
                0.35f,
                0f,
                1f,
                "Detail noise multiplier for Medium.");
            NoisePowerOverrideConfig = BindFloat(
                "2 Generation",
                "NoisePowerOverride",
                0f,
                0f,
                4f,
                "Noise power exponent for land reduction. 0 derives it from the target land " +
                "fraction; higher values remove more land. Used by Few and Medium.");
            IslandMaskStrengthConfig = BindFloat(
                "2 Generation",
                "IslandMaskStrength",
                0.20f,
                0f,
                1f,
                "Strength of the slow island mask for Few and Medium. Higher values make a stronger " +
                "mix of large continents and small archipelagos.");
            IslandMaskScaleConfig = BindFloat(
                "2 Generation",
                "IslandMaskScale",
                0.7f,
                0.2f,
                2f,
                "Size of the mask regions for Few and Medium. Lower values create larger regions.");

            FewDragonqueenAltitudeConfig = BindFloat(
                "3 Few", "DragonqueenMinAltitude", 80f, 0f, 500f,
                "Minimum altitude for the Dragonqueen altar with the Few preset.");
            FewMountainCaveAltitudeConfig = BindFloat(
                "3 Few", "MountainCaveMinAltitude", 85f, 0f, 500f,
                "Minimum altitude for mountain caves with the Few preset.");
            FewMountainCaveDistanceConfig = BindFloat(
                "3 Few", "MountainCaveMinDistance", 150f, 0f, 1000f,
                "Minimum distance between mountain caves with the Few preset.");
            FewHildirCaveAltitudeConfig = BindFloat(
                "3 Few", "HildirCaveMinAltitude", 150f, 0f, 500f,
                "Minimum altitude for Hildir's cave with the Few preset.");
            FewMountainRunestoneAltitudeConfig = BindFloat(
                "3 Few", "MountainRunestoneMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain runestones with the Few preset.");
            MediumDragonqueenAltitudeConfig = BindFloat(
                "4 Medium", "DragonqueenMinAltitude", 80f, 0f, 500f,
                "Minimum altitude for the Dragonqueen altar with the Medium preset.");
            MediumMountainCaveAltitudeConfig = BindFloat(
                "4 Medium", "MountainCaveMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain caves with the Medium preset.");
            MediumMountainCaveDistanceConfig = BindFloat(
                "4 Medium", "MountainCaveMinDistance", 150f, 0f, 1000f,
                "Minimum distance between mountain caves with the Medium preset.");
            MediumHildirCaveAltitudeConfig = BindFloat(
                "4 Medium", "HildirCaveMinAltitude", 150f, 0f, 500f,
                "Minimum altitude for Hildir's cave with the Medium preset.");
            MediumMountainRunestoneAltitudeConfig = BindFloat(
                "4 Medium", "MountainRunestoneMinAltitude", 90f, 0f, 500f,
                "Minimum altitude for mountain runestones with the Medium preset.");

            OpenWatersSettings.Enabled = EnabledConfig.Value;
            OpenWatersSettings.DebugSelfTest = DebugSelfTestConfig.Value;
            OpenWatersSettings.LocalSidecarFallback = LocalSidecarFallbackConfig.Value;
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
