using System;

namespace OpenWaters
{
    internal sealed class LocationRule
    {
        public string Name;
        public Func<WorldSettings, float> Altitude;
        public bool SetDistance;
    }

    internal static class LocationRules
    {
        private static readonly LocationRule[] Rules =
        {
            new LocationRule
            {
                Name = "Dragonqueen",
                Altitude = settings => settings.IslandAmount == WorldSettings.FewIslands
                    ? settings.FewDragonqueenAltitude
                    : settings.MediumDragonqueenAltitude
            },
            new LocationRule
            {
                Name = "Hildir_cave",
                Altitude = settings => settings.IslandAmount == WorldSettings.FewIslands
                    ? settings.FewHildirCaveAltitude
                    : settings.MediumHildirCaveAltitude
            },
            new LocationRule
            {
                Name = "MountainCave02",
                Altitude = settings => settings.MountainCaveMinAltitude,
                SetDistance = true
            },
            new LocationRule
            {
                Name = "Runestone_Mountains",
                Altitude = settings => settings.IslandAmount == WorldSettings.FewIslands
                    ? settings.FewMountainRunestoneAltitude
                    : settings.MediumMountainRunestoneAltitude
            }
        };

        public static bool TryGet(string name, out LocationRule rule)
        {
            foreach (LocationRule candidate in Rules)
            {
                if (string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    rule = candidate;
                    return true;
                }
            }
            rule = null;
            return false;
        }
    }
}
