using UnityEngine;

namespace OpenWaters
{
    internal static class OpenWatersSettings
    {
        public const int MinWorldRadius = 6000;
        public const int MaxWorldRadius = 10000;
        public const int DefaultWorldRadius = 10000;
        public const int FewIslands = 0;
        public const int MediumIslands = 1;
        public const int VanillaIslandAmount = 2;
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

        public static float FewLandFraction =>
            Clamp(OpenWatersPlugin.FewLandFractionConfig?.Value, 0.35f, 0.01f, 1f);
        public static float MediumLandFraction =>
            Clamp(OpenWatersPlugin.MediumLandFractionConfig?.Value, 0.50f, 0.01f, 1f);
        public static float FewFrequencyScale =>
            Clamp(OpenWatersPlugin.FewFrequencyScaleConfig?.Value, 0.60f, 0.10f, 2f);
        public static float MediumFrequencyScale =>
            Clamp(OpenWatersPlugin.MediumFrequencyScaleConfig?.Value, 0.70f, 0.10f, 2f);
        public static float FewDetailDamping =>
            Clamp(OpenWatersPlugin.FewDetailDampingConfig?.Value, 0.35f, 0f, 1f);
        public static float MediumDetailDamping =>
            Clamp(OpenWatersPlugin.MediumDetailDampingConfig?.Value, 0.35f, 0f, 1f);
        public static float NoisePowerOverride =>
            LandReduction.NormalizePower(
                Clamp(OpenWatersPlugin.NoisePowerOverrideConfig?.Value, 0f, 0f, 4f));
        public static float IslandMaskStrength =>
            Clamp(OpenWatersPlugin.IslandMaskStrengthConfig?.Value, 0.20f, 0f, 1f);
        public static float IslandMaskScale =>
            Clamp(OpenWatersPlugin.IslandMaskScaleConfig?.Value, 0.7f, 0.2f, 2f);
        public static float FewDragonqueenAltitude =>
            Clamp(OpenWatersPlugin.FewDragonqueenAltitudeConfig?.Value, 80f, 0f, 500f);
        public static float FewMountainCaveAltitude =>
            Clamp(OpenWatersPlugin.FewMountainCaveAltitudeConfig?.Value, 85f, 0f, 500f);
        public static float FewMountainCaveDistance =>
            Clamp(OpenWatersPlugin.FewMountainCaveDistanceConfig?.Value, 150f, 0f, 1000f);
        public static float FewHildirCaveAltitude =>
            Clamp(OpenWatersPlugin.FewHildirCaveAltitudeConfig?.Value, 150f, 0f, 500f);
        public static float FewMountainRunestoneAltitude =>
            Clamp(OpenWatersPlugin.FewMountainRunestoneAltitudeConfig?.Value, 90f, 0f, 500f);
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

        public static bool AffectsGeneration => Enabled &&
            (IslandAmount != VanillaIslandAmount || ExcludeMountains || StartBiomeLimit != 0 ||
             SmallStartIsland);

        public static string IslandAmountName
        {
            get
            {
                if (IslandAmount == FewIslands)
                {
                    return "Few";
                }
                if (IslandAmount == MediumIslands)
                {
                    return "Medium";
                }
                if (IslandAmount == VanillaIslandAmount)
                {
                    return "Vanilla";
                }
                return "Unknown";
            }
        }

        public static float LandFraction
        {
            get
            {
                if (IslandAmount == FewIslands)
                {
                    return FewLandFraction;
                }
                if (IslandAmount == MediumIslands)
                {
                    return MediumLandFraction;
                }
                return 1f;
            }
        }

        private static float Clamp(float? value, float fallback, float min, float max)
        {
            return Mathf.Clamp(value ?? fallback, min, max);
        }
    }
}
