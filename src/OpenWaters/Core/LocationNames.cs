using System;

namespace OpenWaters
{
    internal static class LocationNames
    {
        public static string Canonical(string rawName)
        {
            if (string.IsNullOrEmpty(rawName))
            {
                return rawName;
            }
            if (rawName.StartsWith("StoneSpawner:", StringComparison.OrdinalIgnoreCase))
            {
                string spawned = rawName.Substring("StoneSpawner:".Length);
                if (spawned.Equals("TheQueen", StringComparison.OrdinalIgnoreCase))
                {
                    return "Queen";
                }
                if (spawned.Equals("Fader", StringComparison.OrdinalIgnoreCase))
                {
                    return "Fader";
                }
            }
            if (rawName.Equals("FaderLocation", StringComparison.OrdinalIgnoreCase))
            {
                return "Fader";
            }
            if (rawName.Equals("Mistlands_DvergrBossEntrance1", StringComparison.OrdinalIgnoreCase))
            {
                return "Queen";
            }
            return rawName;
        }
    }
}
