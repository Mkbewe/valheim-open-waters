using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace OpenWaters
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInProcess(ServerEnvironment.ClientProcessFilter)]
    [BepInProcess(ServerEnvironment.ServerProcessFilter)]
    public class OpenWatersPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "valheim.openwaters";
        public const string PluginName = "Open Waters";
        public const string PluginVersion = "0.5.0";

        internal static ManualLogSource Log;
        internal static bool IsDedicatedServer { get; private set; }

        internal static ServerSettingsConfig CreateServerSettingsConfig()
        {
            return new ServerSettingsConfig
            {
                UseCustomValues = OpenWatersSettings.UseCustomValues,
                StartIslandSizeScale = OpenWatersSettings.StartIslandSizeScale,
                ReadCustomValue = key => CustomValueConfigs.TryGetValue(key, out ConfigEntry<string> entry)
                    ? entry.Value
                    : null
            };
        }

        internal static ConfigEntry<bool> EnabledConfig;
        internal static ConfigEntry<bool> DebugSelfTestConfig;
        internal static ConfigEntry<bool> LocalSidecarFallbackConfig;
        internal static ConfigEntry<bool> UseCustomValuesConfig;
        internal static ConfigEntry<float> StartIslandSizeScaleConfig;
        internal static readonly Dictionary<string, ConfigEntry<string>> CustomValueConfigs =
            new Dictionary<string, ConfigEntry<string>>(StringComparer.OrdinalIgnoreCase);

        private void Awake()
        {
            Log = Logger;
            IsDedicatedServer = ServerEnvironment.IsDedicatedServer(Paths.ProcessName);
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
            UseCustomValuesConfig = Config.Bind(
                "1 General",
                "UseCustomValues",
                false,
                "Generate new worlds from the custom overrides in [3 Custom - Generation] and " +
                "[4 Custom - Locations] instead of the fixed preset values. " +
                "Off by default. Vanilla worlds never use custom values.\n" +
                "Config is a template for new worlds: existing worlds keep the values saved with " +
                "them. Old [3 Low] / [4 Medium] sections are ignored; deleting the cfg file to " +
                "recreate it is optional. Downgrading a custom world to an older Open Waters " +
                "build is not supported.");
            StartIslandSizeScaleConfig = BindFloat(
                "2 Generation",
                "StartIslandSizeScale",
                1f,
                0.5f,
                2f,
                "How much of the seed-shaped start-island outline becomes land: lower values leave more water and a thinner core, higher values fill the outline. Only used with Small island.");

            foreach (CustomTuningField field in CustomTuning.Fields)
            {
                string description = field.Description +
                    $"\nRange: {field.RangeText}. Preset defaults: {field.PresetValuesText}." +
                    "\n" + CustomTuning.FieldNotes;
                CustomValueConfigs[field.Key] = Config.Bind(
                    field.Section, field.Key, "", new ConfigDescription(description));
            }

            OpenWatersSettings.Enabled = EnabledConfig.Value;
            OpenWatersSettings.DebugSelfTest = DebugSelfTestConfig.Value;
            OpenWatersSettings.LocalSidecarFallback = LocalSidecarFallbackConfig.Value;
            OpenWatersSettings.StartIslandSizeScale = StartIslandSizeScaleConfig.Value;
            OpenWatersSettings.UseCustomValues = UseCustomValuesConfig.Value;
            OpenWatersSettings.CustomOverrides = CustomTuning.ParseOverrides(
                key => CustomValueConfigs.TryGetValue(key, out ConfigEntry<string> entry)
                    ? entry.Value
                    : null,
                message =>
                {
                    // Values are inert while the flag is off; do not warn about
                    // overrides the player is not using.
                    if (OpenWatersSettings.UseCustomValues)
                    {
                        Log.LogWarning(message);
                    }
                });

            GeneratorRegistry.Reset();
            GeneratorRegistry.Register(new VanillaGeneratorProvider());
            GeneratorRegistry.Register(new OpenWatersGeneratorProvider());

            new Harmony(PluginGuid).PatchAll();
            if (OpenWatersSettings.DebugSelfTest)
            {
                SelfTest.Run(message => Log.LogInfo(message));
            }
            // A dedicated server has no FejdStartup scene: the new-world UI and
            // its preview window must never be created there.
            if (!IsDedicatedServer)
            {
                gameObject.AddComponent<WorldCreationUI>();
            }
            Log.LogInfo(
                $"Open Waters plugin loaded (enabled={OpenWatersSettings.Enabled}, " +
                $"dedicatedServer={IsDedicatedServer}).");
        }

        private void Update()
        {
            GeneratorDispatcher.Tick();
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
