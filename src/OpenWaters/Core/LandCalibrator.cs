using System;

namespace OpenWaters
{
    internal sealed class LandCalibrator
    {
        private const int Samples = 512;
        private const float EdgeSize = 500f;
        // Valheim's visible land starts at 30 m; this is the matching normalized
        // height (base height is roughly height in metres / 200).
        public const float VisibleLandThreshold = 0.15f;
        private const float MountainThreshold = 0.4f;

        private readonly float _radius;

        public float[] Modified { get; private set; }
        public int VanillaLand { get; private set; }
        public int ReportedTargetLand { get; private set; }
        public int ActualLand { get; private set; }
        public int ActualMountains { get; private set; }
        public float[] Heights { get; private set; }

        public LandCalibrator(float radius)
        {
            _radius = radius + EdgeSize;
        }

        public void Run(NoiseField field, Func<float, float, bool> isVanillaLand)
        {
            int size = Samples;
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

        public void CacheHeights(NoiseField field)
        {
            int size = Samples;
            float cellSize = 2f * _radius / size;
            Heights = new float[Modified == null ? 0 : Modified.Length];
            if (Modified == null)
            {
                return;
            }
            for (int y = 0; y < size; y++)
            {
                float wy = -_radius + (y + 0.5f) * cellSize;
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;
                    if (Modified[index] < 0f)
                    {
                        continue;
                    }
                    float wx = -_radius + (x + 0.5f) * cellSize;
                    Heights[index] = field.BaseHeight(wx, wy);
                }
            }
        }

        public int CountAbove(float threshold)
        {
            if (Heights == null)
            {
                return 0;
            }
            int count = 0;
            for (int i = 0; i < Heights.Length; i++)
            {
                if (Modified[i] >= 0f && Heights[i] > threshold)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
