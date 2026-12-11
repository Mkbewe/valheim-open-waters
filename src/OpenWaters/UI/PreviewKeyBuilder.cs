using System.Globalization;
using System.Text;

namespace OpenWaters
{
    internal static class PreviewKeyBuilder
    {
        public static string Build(WorldSettings settings, string seed)
        {
            // The key contains the data used to generate the preview. The
            // selected preset and the custom flag are diagnostics only: their
            // effect is already captured by the effective values below.
            StringBuilder key = new StringBuilder(seed);
            key.Append('|').Append(settings.WorldRadius);
            key.Append('|').Append(settings.BiomeLimit);
            key.Append('|').Append(settings.StartBiomeLimit);
            key.Append('|').Append(settings.ExcludeMountains ? 1 : 0);
            key.Append('|').Append(settings.SmallStartIsland ? 1 : 0);
            Append(key, settings.StartIslandSizeScale);
            GenerationTuning tuning = settings.Tuning;
            foreach (CustomTuningField field in CustomTuning.Fields)
            {
                Append(key, field.Get(tuning));
            }
            return key.ToString();
        }

        private static void Append(StringBuilder key, float value)
        {
            key.Append('|').Append(value.ToString("R", CultureInfo.InvariantCulture));
        }
    }
}
