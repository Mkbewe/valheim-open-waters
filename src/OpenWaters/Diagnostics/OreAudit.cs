using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace OpenWaters
{
    [HarmonyPatch(typeof(ZoneSystem), "PlaceVegetation")]
    internal static class ZoneSystemPlaceVegetationPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Vector2s zoneID, ZoneSystem.SpawnMode mode)
        {
            OreAudit.BeginPlacement(zoneID, mode == ZoneSystem.SpawnMode.Full);
        }

        [HarmonyFinalizer]
        private static void Finalizer()
        {
            OreAudit.EndPlacement();
        }
    }

    [HarmonyPatch(typeof(ZNetView), "Awake")]
    internal static class ZNetViewAwakePatch
    {
        [HarmonyPostfix]
        private static void Postfix(ZNetView __instance)
        {
            OreAudit.Record(__instance);
        }
    }

    internal static class OreAudit
    {
        private static readonly string[] TrackedNames =
        {
            "silvervein",
            "rock4_copper",
            "MineRock_Tin",
            "MineRock_Obsidian"
        };

        private static readonly Dictionary<string, int> Totals =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, int> ZoneCounts =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static bool _active;
        private static Vector2s _zone;

        public static void Reset()
        {
            Totals.Clear();
            ZoneCounts.Clear();
            _active = false;
        }

        public static void BeginPlacement(Vector2s zoneID, bool fullMode)
        {
            ZoneCounts.Clear();
            _zone = zoneID;
            _active = fullMode;
        }

        public static void EndPlacement()
        {
            try
            {
                if (!_active || ZoneCounts.Count == 0)
                {
                    return;
                }

                StringBuilder text = new StringBuilder(
                    $"[Loc] Ores: zone ({_zone.x},{_zone.y}):");
                foreach (string name in TrackedNames)
                {
                    if (ZoneCounts.TryGetValue(name, out int count))
                    {
                        text.Append($" {name}={count};");
                    }
                }
                text.Append(" totals:");
                foreach (string name in TrackedNames)
                {
                    if (Totals.TryGetValue(name, out int total))
                    {
                        text.Append($" {name}={total};");
                    }
                }
                OpenWatersPlugin.Log.LogInfo(text.ToString());
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogWarning(
                    $"[Loc] Could not report spawned ores: {exception.Message}");
            }
            finally
            {
                _active = false;
                ZoneCounts.Clear();
            }
        }

        public static void Record(ZNetView view)
        {
            if (!_active || view == null)
            {
                return;
            }

            try
            {
                string name = NormalizeName(view.gameObject.name);
                if (!IsTracked(name))
                {
                    return;
                }
                ZoneCounts.TryGetValue(name, out int count);
                ZoneCounts[name] = count + 1;
                Totals.TryGetValue(name, out int total);
                Totals[name] = total + 1;
            }
            catch (Exception exception)
            {
                OpenWatersPlugin.Log.LogWarning(
                    $"[Loc] Could not read spawned vegetation: {exception.Message}");
            }
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return name;
            }
            return name.Replace("(Clone)", string.Empty).Trim();
        }

        private static bool IsTracked(string name)
        {
            foreach (string tracked in TrackedNames)
            {
                if (string.Equals(tracked, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
