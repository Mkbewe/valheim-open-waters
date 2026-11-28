using System;
using HarmonyLib;

namespace OpenWaters
{
    [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.GenerateLocations))]
    internal static class ZoneSystemGenerateLocationsPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ZoneSystem __instance)
        {
            WorldSettings settings = GenerationSession.Current.Settings;
            if (!settings.AffectsGeneration ||
                settings.IslandAmount == WorldSettings.VanillaIslands)
            {
                return;
            }

            foreach (ZoneSystem.ZoneLocation location in __instance.m_locations)
            {
                if (location == null)
                {
                    continue;
                }

                string name = string.IsNullOrEmpty(location.m_prefabName)
                    ? location.m_name
                    : location.m_prefabName;
                if (!LocationRules.TryGet(name, out LocationRule rule))
                {
                    continue;
                }

                float target = rule.Altitude(settings);
                if (location.m_minAltitude > target)
                {
                    OpenWatersPlugin.Log.LogInfo(
                        $"[Gen] {WorldSettingsStore.GetDisplayName(settings)}: {name} " +
                        $"m_minAltitude {location.m_minAltitude:0} -> {target:0}");
                    location.m_minAltitude = target;
                }
                if (rule.SetDistance)
                {
                    float distance = settings.MountainCaveMinDistance;
                    if (Math.Abs(location.m_minDistanceFromSimilar - distance) > 0.01f)
                    {
                        OpenWatersPlugin.Log.LogInfo(
                            $"[Gen] {WorldSettingsStore.GetDisplayName(settings)}: {name} " +
                            $"m_minDistanceFromSimilar {location.m_minDistanceFromSimilar:0} -> {distance:0}");
                        location.m_minDistanceFromSimilar = distance;
                    }
                }
            }
        }
    }
}
