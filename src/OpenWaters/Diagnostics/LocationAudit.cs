using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace OpenWaters
{
    internal static class LocationAudit
    {
        private sealed class LocationTarget
        {
            public string Name;
            public Func<int, int> Minimum;
        }

        private static readonly LocationTarget[] Targets =
        {
            new LocationTarget { Name = "Eikthyrnir", Minimum = _ => 1 },
            new LocationTarget { Name = "GDKing", Minimum = _ => 1 },
            new LocationTarget { Name = "Bonemass", Minimum = _ => 1 },
            new LocationTarget { Name = "Dragonqueen", Minimum = _ => 1 },
            new LocationTarget { Name = "GoblinKing", Minimum = _ => 1 },
            new LocationTarget { Name = "Queen", Minimum = _ => 1 },
            new LocationTarget { Name = "Fader", Minimum = _ => 1 },
            new LocationTarget { Name = "Hildir_cave", Minimum = _ => 1 },
            new LocationTarget { Name = "MountainCave02", Minimum = MountainCaveMinimum },
            new LocationTarget { Name = "Crypt2", Minimum = _ => 1 },
            new LocationTarget { Name = "Crypt3", Minimum = _ => 1 },
            new LocationTarget { Name = "SunkenCrypt4", Minimum = _ => 1 },
            new LocationTarget { Name = "TrollCave02", Minimum = _ => 1 }
        };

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

        private static readonly Dictionary<string, int> _possible =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, int> _placed =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static FieldInfo _generatedField;
        private static FieldInfo _definitionsField;
        private static FieldInfo _instancesField;
        private static readonly Dictionary<Type, FieldInfo> _locationFields =
            new Dictionary<Type, FieldInfo>();
        private static bool _summaryLogged;
        private static bool _counted;

        public static void Reset()
        {
            _possible.Clear();
            _placed.Clear();
            _summaryLogged = false;
            _counted = false;
        }

        public static void Tick()
        {
            if (_summaryLogged || _counted || ZoneSystem.instance == null)
            {
                return;
            }

            try
            {
                if (_generatedField == null)
                {
                    _generatedField = AccessTools.Field(
                        typeof(ZoneSystem), "m_locationsGenerated");
                    _definitionsField = AccessTools.Field(typeof(ZoneSystem), "m_locations");
                    _instancesField = AccessTools.Field(
                        typeof(ZoneSystem), "m_locationInstances");
                }
                if (_generatedField == null ||
                    !(bool)_generatedField.GetValue(ZoneSystem.instance) ||
                    _definitionsField == null || _instancesField == null)
                {
                    return;
                }

                CountDefinitions(_definitionsField.GetValue(ZoneSystem.instance) as IEnumerable);
                CountInstances(_instancesField.GetValue(ZoneSystem.instance) as IDictionary);
                if (_possible.Count > 0)
                {
                    _counted = true;
                    LogSummary();
                }
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogWarning(
                    $"[Loc] Could not read generated locations: {exception.Message}");
            }
        }

        private static void CountDefinitions(IEnumerable definitions)
        {
            if (definitions == null)
            {
                return;
            }
            foreach (object definition in definitions)
            {
                string name = ReadName(definition);
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }
                int quantity = ReadInt(definition, "m_quantity");
                if (quantity <= 0 || !ReadBool(definition, "m_enable", true))
                {
                    continue;
                }
                Add(_possible, LocationNames.Canonical(name), quantity);
            }
        }

        private static void CountInstances(IDictionary instances)
        {
            if (instances == null)
            {
                return;
            }
            foreach (DictionaryEntry entry in instances)
            {
                object instance = entry.Value;
                if (instance == null)
                {
                    continue;
                }
                Type instanceType = instance.GetType();
                if (!_locationFields.TryGetValue(instanceType, out FieldInfo locationField))
                {
                    locationField = AccessTools.Field(instanceType, "m_location");
                    _locationFields[instanceType] = locationField;
                }
                object location = locationField == null ? null : locationField.GetValue(instance);
                string name = ReadName(location);
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }
                Add(_placed, LocationNames.Canonical(name), 1);
            }
        }

        private static string ReadName(object location)
        {
            if (location == null)
            {
                return null;
            }
            string prefab = ReadString(location, "m_prefabName");
            if (!string.IsNullOrEmpty(prefab))
            {
                return prefab;
            }
            return ReadString(location, "m_name");
        }

        private static string ReadString(object target, string field)
        {
            FieldInfo info = AccessTools.Field(target.GetType(), field);
            return info == null ? null : info.GetValue(target) as string;
        }

        private static int ReadInt(object target, string field)
        {
            FieldInfo info = AccessTools.Field(target.GetType(), field);
            return info == null || !(info.GetValue(target) is int value) ? 0 : value;
        }

        private static bool ReadBool(object target, string field, bool fallback)
        {
            FieldInfo info = AccessTools.Field(target.GetType(), field);
            return info == null || !(info.GetValue(target) is bool value) ? fallback : value;
        }

        private static void Add(Dictionary<string, int> target, string name, int value)
        {
            if (!target.TryGetValue(name, out int current))
            {
                current = 0;
            }
            target[name] = current + value;
        }

        private static int Count(string name, Dictionary<string, int> source)
        {
            int total = 0;
            foreach (KeyValuePair<string, int> pair in source)
            {
                if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    total += pair.Value;
                }
            }
            return total;
        }

        private static void LogSummary()
        {
            _summaryLogged = true;
            int islandAmount = GenerationSession.Current.Settings.IslandAmount;

            StringBuilder text = new StringBuilder("[Loc] Locations:");
            foreach (LocationTarget entry in Targets)
            {
                int minimum = entry.Minimum(islandAmount);
                int possible = Count(entry.Name, _possible);
                int placed = Count(entry.Name, _placed);
                text.Append($" {entry.Name} {placed}/{possible} (min {minimum});");
            }
            OpenWatersPlugin.Log.LogInfo(text.ToString());

            foreach (LocationTarget entry in Targets)
            {
                int minimum = entry.Minimum(islandAmount);
                int placed = Count(entry.Name, _placed);
                if (placed < minimum)
                {
                    OpenWatersPlugin.Log.LogWarning(
                        $"[Loc] BELOW MINIMUM: {entry.Name} {placed}/{Count(entry.Name, _possible)} " +
                        $"(min {minimum}).");
                }
            }
        }
    }
}
