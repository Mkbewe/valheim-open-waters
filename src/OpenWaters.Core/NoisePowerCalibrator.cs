using System;

namespace OpenWaters
{
    // LandFraction is a target. Bisect on the same LandCalibrator the generator
    // audits with, so the selected power matches the measured land share instead
    // of simulating only a part of BaseHeight.
    internal static class NoisePowerCalibrator
    {
        private const int CalibrationSteps = 6;
        // Calibration is a search, not the final preview/audit. 128 samples keep
        // it cheap; the final LandCalibrator still audits at its default 512.
        private const int CalibrationSamples = 128;

        // ShapeHeight runs before the small start island block in BaseHeight,
        // so that block must not be part of the calibration field. Clone the
        // config, disable the start island and keep the noise itself intact.
        public static NoiseFieldConfig CreateCalibrationConfig(NoiseFieldConfig source)
        {
            NoiseFieldConfig clone = source.Clone();
            clone.NoisePower = LandReduction.MinPower;
            clone.SmallStartIsland = false;
            return clone;
        }

        public static float Calibrate(
            NoiseFieldConfig source,
            INoise noise,
            float radius,
            Func<float, float, bool> isVanillaLand,
            float landFraction)
        {
            NoiseFieldConfig calibration = CreateCalibrationConfig(source);
            calibration.LandFraction = MathUtil.Clamp01(landFraction);
            float low = LandReduction.MinPower;
            float high = LandReduction.MaxPower;
            for (int step = 0; step < CalibrationSteps; step++)
            {
                float power = (low + high) * 0.5f;
                calibration.NoisePower = power;
                LandCalibrator calibrator = new LandCalibrator(radius, CalibrationSamples);
                calibrator.Run(new NoiseField(noise, calibration), isVanillaLand);
                if (calibrator.ActualLand > calibrator.ReportedTargetLand)
                {
                    low = power;
                }
                else
                {
                    high = power;
                }
            }
            return (low + high) * 0.5f;
        }
    }
}
