using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace OpenWaters
{
    [HarmonyPatch(typeof(ZoneSystem), "ClearNonPlacedLocations")]
    internal static class ZoneSystemClearNonPlacedLocationsPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            StartTempleInjector.TryInject();
        }
    }

    internal static class StartTempleInjector
    {
        private const int CandidateCount = 256;
        private const float SeaLevel = 30f;
        private const float InjectedTerrainDeltaCap = 20f;

        private static bool _done;
        private static ZoneSystem.ZoneLocation _temple;
        private static int _originalQuantity;
        private static bool _quantityChanged;

        public static bool Injected { get; private set; }

        public static void Reset()
        {
            RestoreQuantity();
            _done = false;
            _temple = null;
            Injected = false;
        }

        public static void RestoreQuantity()
        {
            if (!_quantityChanged || _temple == null)
            {
                return;
            }
            _temple.m_quantity = _originalQuantity;
            _quantityChanged = false;
        }

        public static void TryInject()
        {
            if (_done)
            {
                return;
            }

            WorldSettings settings = GenerationSession.Current.Settings;
            if (!settings.ExcludeMountains && settings.StartBiomeLimit == 0)
            {
                _done = true;
                return;
            }
            World world = GenerationSession.Current.World;
            if (world == null || world.m_menu ||
                world.m_worldName == OpenWatersSettings.PreviewWorldName ||
                !IslandAnalysis.Ready)
            {
                return;
            }

            FieldInfo instancesField = AccessTools.Field(typeof(ZoneSystem), "m_locationInstances");
            if (instancesField?.GetValue(ZoneSystem.instance) is not IDictionary entries)
            {
                OpenWatersPlugin.Log.LogWarning("[Gen] StartTemple injection: location dictionary unavailable.");
                _done = true;
                return;
            }

            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] StartTemple injection: after clear, locations={entries.Count}.");
            if (HasStartTemple(entries))
            {
                OpenWatersPlugin.Log.LogInfo(
                    "[Gen] StartTemple injection: already present, keeping the existing entry.");
                _done = true;
                return;
            }

            _temple = null;
            foreach (ZoneSystem.ZoneLocation candidate in ZoneSystem.instance.m_locations)
            {
                if (candidate != null && string.Equals(
                        candidate.m_prefabName, "StartTemple", StringComparison.OrdinalIgnoreCase))
                {
                    _temple = candidate;
                    break;
                }
            }
            if (_temple == null)
            {
                OpenWatersPlugin.Log.LogWarning("[Gen] StartTemple injection: definition not found.");
                _done = true;
                return;
            }
            _originalQuantity = _temple.m_quantity;

            MethodInfo register = AccessTools.Method(
                typeof(ZoneSystem), "RegisterLocation",
                new[] { typeof(ZoneSystem.ZoneLocation), typeof(Vector3), typeof(bool) });
            MethodInfo getZone = AccessTools.Method(
                typeof(ZoneSystem), "GetZone", new[] { typeof(Vector3) });
            MethodInfo forest = AccessTools.Method(
                typeof(WorldGenerator), "GetForestFactor", new[] { typeof(Vector3) });
            if (register == null || getZone == null)
            {
                OpenWatersPlugin.Log.LogWarning(
                    "[Gen] StartTemple injection: RegisterLocation/GetZone not available.");
                _done = true;
                return;
            }

            float strictCap = _temple.m_maxTerrainDelta;
            float relaxedCap = Mathf.Max(strictCap, InjectedTerrainDeltaCap);
            OpenWatersPlugin.Log.LogInfo(
                $"[Gen] StartTemple definition: biome={_temple.m_biome}, area={_temple.m_biomeArea}, " +
                $"quantity={_originalQuantity}, unique={_temple.m_unique}, group='{_temple.m_group}', " +
                $"altitude={_temple.m_minAltitude:0}-{_temple.m_maxAltitude:0}, " +
                $"terrainDelta={strictCap:0} (injection cap {relaxedCap:0}), " +
                $"radius={_temple.m_exteriorRadius:0}, clearArea={_temple.m_clearArea}, " +
                $"distance={_temple.m_minDistance:0}-{_temple.m_maxDistance:0}/" +
                $"{_temple.m_minDistanceFromCenter:0}-{_temple.m_maxDistanceFromCenter:0}, " +
                $"forest={_temple.m_inForest} ({_temple.m_forestTresholdMin:0}-" +
                $"{_temple.m_forestTresholdMax:0}), " +
                $"vegetation={_temple.m_minimumVegetation:0}-{_temple.m_maximumVegetation:0} " +
                "(vegetation check not available).");

            System.Collections.Generic.List<Vector3> candidates =
                IslandAnalysis.SpawnCandidates(CandidateCount);
            for (int pass = 0; pass < 2; pass++)
            {
                float cap = pass == 0 ? strictCap : relaxedCap;
                int biomeRejected = 0;
                int areaRejected = 0;
                int altitudeRejected = 0;
                int distanceRejected = 0;
                int forestRejected = 0;
                int groupRejected = 0;
                int terrainRejected = 0;
                int occupiedRejected = 0;

                foreach (Vector3 point in candidates)
                {
                    if (!Validate(point, cap, forest, out string reason))
                    {
                        switch (reason)
                        {
                            case "biome": biomeRejected++; break;
                            case "area": areaRejected++; break;
                            case "altitude": altitudeRejected++; break;
                            case "distance": distanceRejected++; break;
                            case "forest": forestRejected++; break;
                            case "group": groupRejected++; break;
                            default: terrainRejected++; break;
                        }
                        continue;
                    }

                    object zone = getZone.Invoke(null, new object[] { point });
                    if (zone == null)
                    {
                        continue;
                    }
                    if (entries.Contains(zone))
                    {
                        occupiedRejected++;
                        continue;
                    }

                    _temple.m_quantity = 0;
                    _quantityChanged = true;
                    try
                    {
                        register.Invoke(
                            ZoneSystem.instance, new object[] { _temple, point, false });
                    }
                    catch (Exception exception)
                    {
                        RestoreQuantity();
                        OpenWatersPlugin.Log.LogWarning(
                            $"[Gen] StartTemple injection: RegisterLocation failed: {exception.Message}");
                        _done = true;
                        return;
                    }

                    Injected = true;
                    _done = true;
                    OpenWatersPlugin.Log.LogInfo(
                        $"[Gen] StartTemple injected at ({point.x:0},{point.y:0},{point.z:0}), " +
                        $"quantity {_originalQuantity} -> 0, terrainDeltaCap={cap:0}, " +
                        $"locations={entries.Count}. Rejected: biome={biomeRejected}, " +
                        $"area={areaRejected}, altitude={altitudeRejected}, " +
                        $"distance={distanceRejected}, forest={forestRejected}, " +
                        $"group={groupRejected}, terrain={terrainRejected}, " +
                        $"occupied={occupiedRejected}.");
                    if (pass == 1)
                    {
                        OpenWatersPlugin.Log.LogWarning(
                            $"[Gen] StartTemple injection used relaxed terrain delta {relaxedCap:0} " +
                            $"instead of the vanilla limit {strictCap:0}.");
                    }
                    return;
                }

                OpenWatersPlugin.Log.LogInfo(
                    $"[Gen] StartTemple injection pass {pass + 1} (cap {cap:0}) found no candidate. " +
                    $"Rejected: biome={biomeRejected}, area={areaRejected}, " +
                    $"altitude={altitudeRejected}, distance={distanceRejected}, " +
                    $"forest={forestRejected}, group={groupRejected}, " +
                    $"terrain={terrainRejected}, occupied={occupiedRejected}.");
            }

            _done = true;
            OpenWatersPlugin.Log.LogWarning(
                "[Gen] StartTemple injection: no valid candidate. Leaving vanilla placement intact.");
        }

        private static bool Validate(
            Vector3 point, float terrainCap, MethodInfo forest, out string reason)
        {
            reason = "terrain";
            float altitude = point.y - SeaLevel;
            Heightmap.Biome biome = IslandAnalysis.BiomeAt(point.x, point.z);
            if ((_temple.m_biome & biome) == 0)
            {
                reason = "biome";
                return false;
            }
            if (altitude < _temple.m_minAltitude || altitude > _temple.m_maxAltitude)
            {
                reason = "altitude";
                return false;
            }
            float distance = Mathf.Sqrt(point.x * point.x + point.z * point.z);
            if (!DistanceAllowed(distance, _temple.m_minDistance, _temple.m_maxDistance) ||
                !DistanceAllowed(
                    distance, _temple.m_minDistanceFromCenter, _temple.m_maxDistanceFromCenter))
            {
                reason = "distance";
                return false;
            }
            if (_temple.m_inForest && forest != null)
            {
                object value = forest.Invoke(
                    WorldGenerator.instance, new object[] { point });
                if (value is float factor &&
                    (factor < _temple.m_forestTresholdMin ||
                     factor > _temple.m_forestTresholdMax))
                {
                    reason = "forest";
                    return false;
                }
            }
            if (!string.IsNullOrEmpty(_temple.m_group) && HasGroupConflict(point))
            {
                reason = "group";
                return false;
            }
            bool median = StartTempleValidator.IsMedianBiome(
                (x, z) => (int)IslandAnalysis.BiomeAt(x, z),
                (int)biome, point.x, point.z, _temple.m_exteriorRadius);
            Heightmap.BiomeArea area = median
                ? Heightmap.BiomeArea.Median
                : Heightmap.BiomeArea.Edge;
            if ((_temple.m_biomeArea & area) == 0)
            {
                reason = "area";
                return false;
            }
            float delta = StartTempleValidator.TerrainDelta(
                IslandAnalysis.HeightAt, point.x, point.z, _temple.m_exteriorRadius);
            return delta <= terrainCap;
        }

        private static bool DistanceAllowed(float distance, float min, float max)
        {
            return (min <= 0f || distance >= min) && (max <= 0f || distance <= max);
        }

        private static bool HasGroupConflict(Vector3 point)
        {
            FieldInfo instances = AccessTools.Field(typeof(ZoneSystem), "m_locationInstances");
            if (instances?.GetValue(ZoneSystem.instance) is not IDictionary entries)
            {
                return false;
            }
            foreach (DictionaryEntry entry in entries)
            {
                FieldInfo locationField = entry.Value == null
                    ? null
                    : AccessTools.Field(entry.Value.GetType(), "m_location");
                object location = locationField?.GetValue(entry.Value);
                if (location == null)
                {
                    continue;
                }
                FieldInfo groupField = AccessTools.Field(location.GetType(), "m_group");
                if (string.Equals(groupField?.GetValue(location) as string, _temple.m_group,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasStartTemple(IDictionary entries)
        {
            foreach (DictionaryEntry entry in entries)
            {
                FieldInfo locationField = entry.Value == null
                    ? null
                    : AccessTools.Field(entry.Value.GetType(), "m_location");
                object location = locationField?.GetValue(entry.Value);
                if (location == null)
                {
                    continue;
                }
                FieldInfo prefabField = AccessTools.Field(location.GetType(), "m_prefabName");
                string prefab = prefabField?.GetValue(location) as string;
                if (string.Equals(prefab, "StartTemple", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
