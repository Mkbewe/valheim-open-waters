using UnityEngine;

namespace OpenWaters
{
    internal static class OpenWatersSettings
    {
        public const int MinWorldRadius = 6000;
        public const int MaxWorldRadius = 10000;
        public const int DefaultWorldRadius = 10000;
        public const int LowIslands = 0;
        public const int MediumIslands = 1;
        public const int VanillaIslandAmount = 2;
        public const int HighIslandAmount = 3;
        public const string PreviewWorldName = "OpenWatersPreview";

        public static int WorldRadius = DefaultWorldRadius;
        public static int IslandAmount = VanillaIslandAmount;
        public static int BiomeLimit;
        public static int StartBiomeLimit;
        public static bool ExcludeMountains = false;
        public static bool SmallStartIsland = false;
        public static float StartIslandSizeScale = 1f;
        public static bool Enabled = true;
        public static bool DebugSelfTest;
        public static bool LocalSidecarFallback;
        public static bool PreviewEnabled;

        public static float LowLandFraction =>
            Clamp(OpenWatersPlugin.LowLandFractionConfig?.Value, 0.35f, 0.01f, 1f);
        public static float MediumLandFraction =>
            Clamp(OpenWatersPlugin.MediumLandFractionConfig?.Value, 0.50f, 0.01f, 1f);
        public static float LowFrequencyScale =>
            Clamp(OpenWatersPlugin.LowFrequencyScaleConfig?.Value, 0.70f, 0.10f, 2f);
        public static float MediumFrequencyScale =>
            Clamp(OpenWatersPlugin.MediumFrequencyScaleConfig?.Value, 0.70f, 0.10f, 2f);
        public static float LowDetailDamping =>
            Clamp(OpenWatersPlugin.LowDetailDampingConfig?.Value, 0.35f, 0f, 1f);
        public static float MediumDetailDamping =>
            Clamp(OpenWatersPlugin.MediumDetailDampingConfig?.Value, 0.35f, 0f, 1f);
        public static float NoisePowerOverride =>
            LandReduction.NormalizePower(
                Clamp(OpenWatersPlugin.NoisePowerOverrideConfig?.Value, 0f, 0f, 4f));
        public static float IslandMaskStrength =>
            Clamp(OpenWatersPlugin.IslandMaskStrengthConfig?.Value, 0.20f, 0f, 1f);
        public static float IslandMaskScale =>
            Clamp(OpenWatersPlugin.IslandMaskScaleConfig?.Value, 0.7f, 0.2f, 2f);
        public static float LowDragonqueenAltitude =>
            Clamp(OpenWatersPlugin.LowDragonqueenAltitudeConfig?.Value, 80f, 0f, 500f);
        public static float LowMountainCaveAltitude =>
            Clamp(OpenWatersPlugin.LowMountainCaveAltitudeConfig?.Value, 85f, 0f, 500f);
        public static float LowMountainCaveDistance =>
            Clamp(OpenWatersPlugin.LowMountainCaveDistanceConfig?.Value, 150f, 0f, 1000f);
        public static float LowHildirCaveAltitude =>
            Clamp(OpenWatersPlugin.LowHildirCaveAltitudeConfig?.Value, 150f, 0f, 500f);
        public static float LowMountainRunestoneAltitude =>
            Clamp(OpenWatersPlugin.LowMountainRunestoneAltitudeConfig?.Value, 90f, 0f, 500f);
        public static float MediumDragonqueenAltitude =>
            Clamp(OpenWatersPlugin.MediumDragonqueenAltitudeConfig?.Value, 80f, 0f, 500f);
        public static float MediumMountainCaveAltitude =>
            Clamp(OpenWatersPlugin.MediumMountainCaveAltitudeConfig?.Value, 90f, 0f, 500f);
        public static float MediumMountainCaveDistance =>
            Clamp(OpenWatersPlugin.MediumMountainCaveDistanceConfig?.Value, 150f, 0f, 1000f);
        public static float MediumHildirCaveAltitude =>
            Clamp(OpenWatersPlugin.MediumHildirCaveAltitudeConfig?.Value, 150f, 0f, 500f);
        public static float MediumMountainRunestoneAltitude =>
            Clamp(OpenWatersPlugin.MediumMountainRunestoneAltitudeConfig?.Value, 90f, 0f, 500f);

        public static string IslandAmountName
        {
            get
            {
                if (IslandAmount == LowIslands)
                {
                    return "Low";
                }
                if (IslandAmount == MediumIslands)
                {
                    return "Medium";
                }
                if (IslandAmount == HighIslandAmount)
                {
                    return "High";
                }
                if (IslandAmount == VanillaIslandAmount)
                {
                    return "Vanilla";
                }
                return "Unknown";
            }
        }

        private static float Clamp(float? value, float fallback, float min, float max)
        {
            return Mathf.Clamp(value ?? fallback, min, max);
        }
    }
}
