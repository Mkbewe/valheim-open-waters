using System;

namespace OpenWaters
{
    internal static class LandReduction
    {
        public const float MinPower = 1f;
        public const float MaxPower = 4f;

        // Power is derived from the seed's noise distribution by
        // NoisePowerCalibrator; the generator only applies it here.
        public static void Configure(NoiseFieldConfig config, float power)
        {
            if (float.IsNaN(power))
            {
                power = MinPower;
            }
            config.NoisePower = power < MinPower ? MinPower : power > MaxPower ? MaxPower : power;
        }

        public static string Describe(NoiseFieldConfig config)
        {
            return $"noisePower={config.NoisePower:0.000}";
        }
    }
}
