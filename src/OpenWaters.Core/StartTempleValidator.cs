using System;

namespace OpenWaters
{
    internal static class StartTempleValidator
    {
        public static float TerrainDelta(
            Func<float, float, float> height, float x, float z, float radius)
        {
            float min = float.MaxValue;
            float max = float.MinValue;
            for (int i = 0; i < 10; i++)
            {
                double angle = i * Math.PI * 2d / 10d;
                float sampleX = x + (float)Math.Cos(angle) * radius;
                float sampleZ = z + (float)Math.Sin(angle) * radius;
                float value = height(sampleX, sampleZ);
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }
            return max - min;
        }

        public static bool IsMedianBiome(
            Func<float, float, int> biome, int centerBiome, float x, float z, float radius)
        {
            int matches = 0;
            for (int i = 0; i < 8; i++)
            {
                double angle = i * Math.PI * 2d / 8d;
                float sampleX = x + (float)Math.Cos(angle) * radius;
                float sampleZ = z + (float)Math.Sin(angle) * radius;
                if (biome(sampleX, sampleZ) == centerBiome)
                {
                    matches++;
                }
            }
            // A strict 8/8 check turns any shoreline sample into an Edge site.
            // The median area only needs a clear majority of the circle.
            return matches >= 5;
        }
    }
}
