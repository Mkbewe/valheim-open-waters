using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace OpenWaters
{
    internal static class LocationAudit
    {
        private static LocationAuditReport _report = new LocationAuditReport();
        private static FieldInfo _generatedField;
        private static FieldInfo _definitionsField;
        private static FieldInfo _instancesField;
        private static readonly Dictionary<Type, FieldInfo> _locationFields =
            new Dictionary<Type, FieldInfo>();
        private static bool _summaryLogged;
        private static bool _counted;

        public static void Reset()
        {
            _report = new LocationAuditReport();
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
                if (_report.HasDefinitions)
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
                _report.AddDefinition(name, quantity);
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
                _report.AddInstance(name);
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

        private static void LogSummary()
        {
            _summaryLogged = true;
            int islandAmount = GenerationSession.Current.Settings.IslandAmount;

            OpenWatersPlugin.Log.LogInfo(_report.BuildKeySummary(islandAmount));
            string other = _report.BuildOtherSummary();
            if (other != null)
            {
                OpenWatersPlugin.Log.LogInfo(other);
            }
            foreach (string warning in _report.BuildWarnings(islandAmount))
            {
                OpenWatersPlugin.Log.LogWarning(warning);
            }
        }
    }
}
