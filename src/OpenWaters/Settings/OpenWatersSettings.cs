using System;
using System.Collections.Generic;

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
        public static bool UseCustomValues;
        public static Dictionary<string, float> CustomOverrides =
            new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

        // The effective set for the currently selected form state. New worlds and
        // the preview resolve through this; the result is frozen in the sidecar.
        public static GenerationTuning Effective =>
            CustomTuning.Resolve(IslandAmount, UseCustomValues, CustomOverrides);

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

    }
}
