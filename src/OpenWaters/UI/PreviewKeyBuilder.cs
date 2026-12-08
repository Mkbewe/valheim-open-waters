using System.Globalization;
using System.Text;

namespace OpenWaters
{
    internal static class PreviewKeyBuilder
    {
        public static string Build(WorldSettings settings, string seed)
        {
            StringBuilder key = new StringBuilder(seed);
            key.Append('|').Append(settings.IslandAmount);
            key.Append('|').Append(settings.WorldRadius);
            key.Append('|').Append(settings.BiomeLimit);
            key.Append('|').Append(settings.StartBiomeLimit);
            key.Append('|').Append(settings.ExcludeMountains ? 1 : 0);
            key.Append('|').Append(settings.SmallStartIsland ? 1 : 0);
            Append(key, settings.StartIslandSizeScale);
            Append(key, settings.NoisePowerOverride);
            Append(key, settings.IslandMaskStrength);
            Append(key, settings.IslandMaskScale);
            Append(key, settings.LowLandFraction);
            Append(key, settings.LowFrequencyScale);
            Append(key, settings.LowDetailDamping);
            Append(key, settings.MediumLandFraction);
            Append(key, settings.MediumFrequencyScale);
            Append(key, settings.MediumDetailDamping);
            Append(key, settings.HighLandFraction);
            Append(key, settings.HighFrequencyScale);
            Append(key, settings.HighDetailDamping);
            return key.ToString();
        }

        private static void Append(StringBuilder key, float value)
        {
            key.Append('|').Append(value.ToString("R", CultureInfo.InvariantCulture));
        }
    }
}
