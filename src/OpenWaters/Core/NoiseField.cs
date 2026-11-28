using System;

namespace OpenWaters
{
    internal interface INoise
    {
        float Perlin(double x, double y);
    }

    internal sealed class NoiseFieldConfig
    {
        public float FrequencyScale = 1f;
        public float LandFraction = 1f;
        public float DetailDamping = 1f;
        public float Offset0;
        public float Offset1;
        public float MinMountainDistance = 1000f;
        public float NoisePower = 1f;
        public float IslandMaskStrength;
        public float IslandMaskScale = 1f;

        public NoiseFieldConfig Clone()
        {
            return (NoiseFieldConfig)MemberwiseClone();
        }
    }

    internal static class MathUtil
    {
        public static float Clamp01(float value)
        {
            return value < 0f ? 0f : value > 1f ? 1f : value;
        }

        public static float Lerp(float from, float to, float t)
        {
            return from + (to - from) * Clamp01(t);
        }

        public static float LerpStep(float from, float to, float value)
        {
            return Clamp01((value - from) / (to - from));
        }

        public static float SmoothStep(float from, float to, float value)
        {
            float t = Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static float Sqrt(float value)
        {
            return (float)Math.Sqrt(value);
        }
    }

    internal sealed class NoiseField
    {
        private const float OceanEdgeStart = 10000f;
        private const float OceanEdgeEnd = 10500f;
        private const float OceanEdgeInner = 10490f;
        private const float StartFadeInner = 400f;
        private const float StartFadeOuter = 1000f;
        private const float MaskFrequency = 0.00035f;
        private const float MountainProtectStart = 0.28f;
        private const float MountainProtectSpan = 0.1f;
        private const float MountainProtectCap = 0.38f;
        private const float HeightRestoreStart = 0.40f;
        private const float HeightRestoreEnd = 0.65f;

        private readonly INoise _noise;
        private readonly NoiseFieldConfig _config;

        public NoiseField(INoise noise, NoiseFieldConfig config)
        {
            _noise = noise;
            _config = config;
        }

        public float LandFraction => _config.LandFraction;
        public float FrequencyScale => _config.FrequencyScale;
        public float DetailDamping => _config.DetailDamping;
        public string LandReductionDescription => LandReduction.Describe(_config);

        public float Fade(float wx, float wy)
        {
            return MathUtil.SmoothStep(
                StartFadeInner, StartFadeOuter, MathUtil.Sqrt(wx * wx + wy * wy));
        }

        public static float ShapeHeight(float value, float power, float fade)
        {
            float shaped = value > 1f
                ? value
                : (float)Math.Pow(Math.Max(value, 0f), power);
            // Fade the reduction out above the mountain band so ranges stay wide
            // and slopes keep the vanilla shape. The land threshold is below
            // HeightRestoreStart, so this does not change the land fraction.
            shaped = MathUtil.Lerp(
                shaped, value,
                MathUtil.SmoothStep(HeightRestoreStart, HeightRestoreEnd, value));
            return MathUtil.Lerp(value, shaped, fade);
        }

        public float BaseHeight(float wx, float wy)
        {
            float frequency = _config.FrequencyScale;
            float distance = MathUtil.Sqrt(wx * wx + wy * wy);
            double nx = wx + 100000.0 + _config.Offset0;
            double ny = wy + 100000.0 + _config.Offset1;

            float value = 0f;
            value += _noise.Perlin(nx * 0.002 * 0.5 * frequency, ny * 0.002 * 0.5 * frequency)
                * _noise.Perlin(nx * 0.003 * 0.5 * frequency, ny * 0.003 * 0.5 * frequency);
            value += _noise.Perlin(nx * 0.002 * frequency, ny * 0.002 * frequency)
                * _noise.Perlin(nx * 0.003 * frequency, ny * 0.003 * frequency)
                * value * 0.9f;
            value += _noise.Perlin(nx * 0.005 * frequency, ny * 0.005 * frequency)
                * _noise.Perlin(nx * 0.01 * frequency, ny * 0.01 * frequency)
                * 0.5f * _config.DetailDamping * value;

            float fade = Fade(wx, wy);
            if (_config.IslandMaskStrength > 0f)
            {
                // Slow mask modulates land density around 1: large continents in
                // high areas, small islets and archipelagos in low areas. It never
                // changes the heightfield directly and fades out near spawn.
                // Mirroring Y keeps the north and south halves equally land-rich.
                double mx = nx * MaskFrequency * _config.IslandMaskScale;
                double my = Math.Abs(wy) * MaskFrequency * _config.IslandMaskScale;
                float mask = 0.7f * _noise.Perlin(mx, my) +
                    0.3f * _noise.Perlin(mx * 2.1 + 7.3, my * 2.1 - 4.1);
                float factor = 1f + _config.IslandMaskStrength * (mask - 0.5f) * 2f;
                value *= MathUtil.Lerp(1f, factor, fade);
            }

            if (_config.NoisePower > 1f)
            {
                value = ShapeHeight(value, _config.NoisePower, fade);
            }

            value -= 0.07f;

            float firstBand = _noise.Perlin(
                nx * 0.002 * 0.25 * frequency + 0.123,
                ny * 0.002 * 0.25 * frequency + 0.15123);
            float secondBand = _noise.Perlin(
                nx * 0.002 * 0.25 * frequency + 0.321,
                ny * 0.002 * 0.25 * frequency + 0.231);
            float band = 1f - MathUtil.LerpStep(
                0.02f, 0.12f, Math.Abs(firstBand - secondBand));
            band *= MathUtil.SmoothStep(744f, 1000f, distance);
            value *= 1f - band;

            if (distance > OceanEdgeStart)
            {
                float t = MathUtil.LerpStep(OceanEdgeStart, OceanEdgeEnd, distance);
                value = MathUtil.Lerp(value, -0.2f, t);
                if (distance > OceanEdgeInner)
                {
                    float t2 = MathUtil.LerpStep(OceanEdgeInner, OceanEdgeEnd, distance);
                    value = MathUtil.Lerp(value, -2f, t2);
                }
                return value;
            }

            if (distance < _config.MinMountainDistance && value > MountainProtectStart)
            {
                float t = MathUtil.Clamp01(
                    (value - MountainProtectStart) / MountainProtectSpan);
                value = MathUtil.Lerp(
                    MathUtil.Lerp(MountainProtectStart, MountainProtectCap, t),
                    value,
                    MathUtil.LerpStep(
                        _config.MinMountainDistance - 400f,
                        _config.MinMountainDistance,
                        distance));
            }

            return value;
        }
    }
}
