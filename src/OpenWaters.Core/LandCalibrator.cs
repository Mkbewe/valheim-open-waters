using System;

namespace OpenWaters
{
    internal sealed class LandCalibrator
    {
        private const int DefaultSamples = 512;
        private const float EdgeSize = 500f;
        // Valheim's visible land starts at 30 m; this is the matching normalized
        // height (base height is roughly height in metres / 200).
        public const float VisibleLandThreshold = 0.15f;
        private const float MountainThreshold = 0.4f;

        private readonly float _radius;
        private readonly int _samples;

        public float[] Modified { get; private set; }
        public int VanillaLand { get; private set; }
        public int ReportedTargetLand { get; private set; }
        public int ActualLand { get; private set; }
        public int ActualMountains { get; private set; }
        public LandCalibrator(float radius, int samples = DefaultSamples)
        {
            _radius = radius + EdgeSize;
            _samples = samples;
        }

        public void Run(NoiseField field, Func<float, float, bool> isVanillaLand)
        {
            int size = _samples;
            float cellSize = 2f * _radius / size;
            Modified = new float[size * size];
            VanillaLand = 0;

            for (int y = 0; y < size; y++)
            {
                float wy = -_radius + (y + 0.5f) * cellSize;
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;
                    float wx = -_radius + (x + 0.5f) * cellSize;
                    if (wx * wx + wy * wy > _radius * _radius)
                    {
                        Modified[index] = -1f;
                        continue;
                    }
                    if (isVanillaLand(wx, wy))
                    {
                        VanillaLand++;
                    }
                    Modified[index] = field.BaseHeight(wx, wy);
                }
            }

            ReportedTargetLand = (int)Math.Round(VanillaLand * (double)field.LandFraction);
            ActualLand = Count(VisibleLandThreshold);
            ActualMountains = Count(MountainThreshold);
        }

        private int Count(float threshold)
        {
            int count = 0;
            for (int i = 0; i < Modified.Length; i++)
            {
                if (Modified[i] >= 0f && Modified[i] > threshold)
                {
                    count++;
                }
            }
            return count;
        }

        public int CountAbove(float threshold)
        {
            if (Modified == null)
            {
                return 0;
            }
            int count = 0;
            for (int i = 0; i < Modified.Length; i++)
            {
                if (Modified[i] >= 0f && Modified[i] > threshold)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
