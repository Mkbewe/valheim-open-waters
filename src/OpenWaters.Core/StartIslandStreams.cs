namespace OpenWaters
{
    internal static class StartIslandStreams
    {
        // Gorges are part of the terrain, but on a small start island they
        // crowd every islet. Keep one in three segments near the centre.
        public const int KeepEvery = 3;

        // Ordinal 1 is always kept, so at least one gorge survives whenever
        // any river or stream is placed near the start island.
        public static bool Keep(int ordinal)
        {
            return ordinal % KeepEvery == 1;
        }

        public static bool NearIsland(
            float p0x, float p0y, float p1x, float p1y, float radius)
        {
            float dx = p1x - p0x;
            float dy = p1y - p0y;
            float lengthSqr = dx * dx + dy * dy;
            float t = lengthSqr > 0f
                ? MathUtil.Clamp01(-(p0x * dx + p0y * dy) / lengthSqr)
                : 0f;
            float cx = p0x + dx * t;
            float cy = p0y + dy * t;
            return cx * cx + cy * cy <= radius * radius;
        }
    }
}
