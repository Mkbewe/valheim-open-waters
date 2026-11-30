using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace OpenWaters
{
    internal static class SpawnAligner
    {
        private static bool _done;
        private static FieldInfo _generatedField;

        public static void Reset()
        {
            _done = false;
            _generatedField = null;
        }

        public static void Tick()
        {
            if (_done || ZoneSystem.instance == null)
            {
                return;
            }

            WorldSettings settings = GenerationSession.Current.Settings;
            if (!settings.ExcludeMountains && settings.StartBiomeLimit == 0)
            {
                _done = true;
                StartTempleInjector.RestoreQuantity();
                return;
            }

            World world = GenerationSession.Current.World;
            if (world == null || world.m_menu ||
                world.m_worldName == OpenWatersSettings.PreviewWorldName ||
                !IslandAnalysis.Ready)
            {
                return;
            }

            if (_generatedField == null)
            {
                _generatedField = AccessTools.Field(typeof(ZoneSystem), "m_locationsGenerated");
            }
            if (_generatedField == null ||
                !(_generatedField.GetValue(ZoneSystem.instance) is bool generated) || !generated)
            {
                return;
            }

            _done = true;
            try
            {
                if (!TryGetStartTemple(out Vector3 spawn))
                {
                    OpenWatersPlugin.Log.LogWarning(
                        "[Gen] StartTemple not found; cannot verify the starting island.");
                    return;
                }

                bool onIsland = IslandAnalysis.IsStartIsland(spawn.x, spawn.z);
                IslandInfo island = IslandAnalysis.StartIsland;
                OpenWatersPlugin.Log.LogInfo(
                    $"[Gen] Start island verification: injected={(StartTempleInjector.Injected ? "yes" : "no")}, " +
                    $"StartTemple ({spawn.x:0},{spawn.z:0}) on selected island: {(onIsland ? "yes" : "no")}, " +
                    $"center={(island != null ? $"({island.CenterX:0},{island.CenterY:0})" : "none")}.");
                if (!onIsland)
                {
                    OpenWatersPlugin.Log.LogWarning(
                        "[Gen] StartTemple landed outside the selected island; keeping vanilla placement.");
                }
            }
            finally
            {
                StartTempleInjector.RestoreQuantity();
            }
        }

        private static bool IsStartTemple(object instance)
        {
            FieldInfo locationField = instance == null
                ? null
                : AccessTools.Field(instance.GetType(), "m_location");
            object location = locationField?.GetValue(instance);
            if (location == null)
            {
                return false;
            }
            FieldInfo prefabField = AccessTools.Field(location.GetType(), "m_prefabName");
            string prefab = prefabField?.GetValue(location) as string;
            return string.Equals(prefab, "StartTemple", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryGetStartTemple(out Vector3 position)
        {
            position = Vector3.zero;
            MethodInfo icon = AccessTools.Method(
                typeof(ZoneSystem), "GetLocationIcon",
                new[] { typeof(string), typeof(Vector3).MakeByRefType() });
            if (icon != null)
            {
                try
                {
                    object[] args = { "StartTemple", Vector3.zero };
                    if (icon.Invoke(ZoneSystem.instance, args) is bool found && found)
                    {
                        position = (Vector3)args[1];
                        return true;
                    }
                }
                catch (Exception exception)
                {
                    OpenWatersPlugin.Log.LogWarning(
                        $"[Gen] GetLocationIcon failed: {exception.Message}");
                }
            }

            FieldInfo instances = AccessTools.Field(typeof(ZoneSystem), "m_locationInstances");
            if (instances?.GetValue(ZoneSystem.instance) is not IDictionary entries)
            {
                return false;
            }
            foreach (DictionaryEntry entry in entries)
            {
                if (!IsStartTemple(entry.Value))
                {
                    continue;
                }
                FieldInfo positionField = AccessTools.Field(entry.Value.GetType(), "m_position");
                if (positionField?.GetValue(entry.Value) is Vector3 value)
                {
                    position = value;
                    return true;
                }
            }
            return false;
        }
    }
}
