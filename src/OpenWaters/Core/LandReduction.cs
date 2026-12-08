using System;

namespace OpenWaters
{
    internal static class LandReduction
    {
        private const float PowerExponent = 1.85f;
        private const float LowSlope = 1.12f;
        private const float MediumSlope = 1.08f;
        // Tuned down from 1.04: the old value landed well below the 70% land
        // target on real seeds. 0.85 derives a power near 1.09, landing just
        // under the target on average (prefer slightly too little land).
        private const float HighSlope = 0.85f;

        public static float NormalizePower(float value)
        {
            return value > 0f && value < 1f ? 0f : value;
        }

        public static float SlopeFor(int islandAmount)
        {
            return islandAmount == WorldSettings.LowIslands ? LowSlope :
                islandAmount == WorldSettings.HighIslands ? HighSlope : MediumSlope;
        }

        public static void Configure(
            NoiseFieldConfig config, float landFraction, int islandAmount,
            float powerOverride = 0f)
        {
            float fraction = MathUtil.Clamp01(landFraction);
            float missing = 1f - fraction;
            float overridePower = NormalizePower(powerOverride);
            config.NoisePower = overridePower > 0f
                ? overridePower
                : 1f + (float)Math.Pow(missing, PowerExponent) * SlopeFor(islandAmount);
        }

        public static string Describe(NoiseFieldConfig config)
        {
            return $"noisePower={config.NoisePower:0.000}";
        }
    }
}
