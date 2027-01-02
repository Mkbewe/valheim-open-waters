using System;
using System.Collections.Generic;
using System.Text;

namespace OpenWaters
{
    internal sealed class LocationAuditReport
    {
        private sealed class KeyTarget
        {
            public string Name;
            public Func<int, int> Minimum;
        }

        private static readonly KeyTarget[] KeyTargets =
        {
            new KeyTarget { Name = "Eikthyrnir", Minimum = _ => 1 },
            new KeyTarget { Name = "GDKing", Minimum = _ => 1 },
            new KeyTarget { Name = "Bonemass", Minimum = _ => 1 },
            new KeyTarget { Name = "Dragonqueen", Minimum = _ => 1 },
            new KeyTarget { Name = "GoblinKing", Minimum = _ => 1 },
            new KeyTarget { Name = "Queen", Minimum = _ => 1 },
            new KeyTarget { Name = "Fader", Minimum = _ => 1 },
            new KeyTarget { Name = "Hildir_cave", Minimum = _ => 1 },
            new KeyTarget { Name = "MountainCave02", Minimum = MountainCaveMinimum },
            new KeyTarget { Name = "Crypt2", Minimum = _ => 1 },
            new KeyTarget { Name = "Crypt3", Minimum = _ => 1 },
            new KeyTarget { Name = "SunkenCrypt4", Minimum = _ => 1 },
            new KeyTarget { Name = "TrollCave02", Minimum = _ => 1 }
        };

        private static readonly HashSet<string> KeyNames = BuildKeyNames();
        private readonly Dictionary<string, int> _possible =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _placed =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public bool HasDefinitions => _possible.Count > 0;

        // Frost caves scale with land, so denser presets get a higher warning
        // floor. Diagnostics-only exception: this uses the preset stored in the
        // sidecar, not a generation decision (see #93).
        private static int MountainCaveMinimum(int islandAmount)
        {
            return islandAmount switch
            {
                WorldSettings.HighIslands => 60,
                WorldSettings.MediumIslands => 40,
                _ => 20
            };
        }

        private static HashSet<string> BuildKeyNames()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyTarget target in KeyTargets)
            {
                names.Add(target.Name);
            }
            return names;
        }

        public void AddDefinition(string rawName, int quantity)
        {
            if (string.IsNullOrEmpty(rawName) || quantity <= 0)
            {
                return;
            }
            Add(_possible, LocationNames.Canonical(rawName), quantity);
        }

        public void AddInstance(string rawName)
        {
            if (string.IsNullOrEmpty(rawName))
            {
                return;
            }
            Add(_placed, LocationNames.Canonical(rawName), 1);
        }

        public string BuildKeySummary(int islandAmount)
        {
            StringBuilder text = new StringBuilder("[Loc] Locations:");
            foreach (KeyTarget entry in KeyTargets)
            {
                int minimum = entry.Minimum(islandAmount);
                text.Append(
                    $" {entry.Name} {Count(entry.Name, _placed)}/{Count(entry.Name, _possible)} " +
                    $"(min {minimum});");
            }
            return text.ToString();
        }

        public string BuildOtherSummary()
        {
            List<string> names = OtherNames();
            if (names.Count == 0)
            {
                return null;
            }

            StringBuilder text = new StringBuilder("[Loc] Other locations:");
            foreach (string name in names)
            {
                text.Append($" {name} {Count(name, _placed)}/{Count(name, _possible)};");
            }
            return text.ToString();
        }

        public List<string> BuildWarnings(int islandAmount)
        {
            List<string> warnings = new List<string>();
            foreach (KeyTarget entry in KeyTargets)
            {
                int minimum = entry.Minimum(islandAmount);
                int placed = Count(entry.Name, _placed);
                if (placed < minimum)
                {
                    warnings.Add(
                        $"[Loc] BELOW MINIMUM: {entry.Name} {placed}/{Count(entry.Name, _possible)} " +
                        $"(min {minimum}).");
                }
            }

            // Partial non-key placements are normal in Valheim (the game logs
            // its own "Failed to place all" warnings), so only flag locations
            // that produced nothing at all to avoid flooding the log.
            foreach (string name in OtherNames())
            {
                int possible = Count(name, _possible);
                if (possible > 0 && Count(name, _placed) == 0)
                {
                    warnings.Add($"[Loc] NOT PLACED: {name} 0/{possible}.");
                }
            }
            return warnings;
        }

        private List<string> OtherNames()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string name in _possible.Keys)
            {
                if (!KeyNames.Contains(name))
                {
                    names.Add(name);
                }
            }
            foreach (string name in _placed.Keys)
            {
                if (!KeyNames.Contains(name))
                {
                    names.Add(name);
                }
            }
            List<string> sorted = new List<string>(names);
            sorted.Sort(StringComparer.OrdinalIgnoreCase);
            return sorted;
        }

        private static void Add(Dictionary<string, int> target, string name, int value)
        {
            target.TryGetValue(name, out int current);
            target[name] = current + value;
        }

        private static int Count(string name, Dictionary<string, int> source)
        {
            return source.TryGetValue(name, out int value) ? value : 0;
        }
    }
}
