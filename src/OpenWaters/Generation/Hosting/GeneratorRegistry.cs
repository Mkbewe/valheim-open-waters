#nullable disable
using System;
using System.Collections.Generic;

namespace OpenWaters
{
    /// <summary>
    /// Host-side registry of generator providers. Exactly one provider and
    /// session is active at a time.
    /// </summary>
    public static class GeneratorRegistry
    {
        public const string VanillaId = "vanilla";
        public const string OpenWatersId = "openwaters";
        public const string DefaultId = OpenWatersId;

        private static readonly Dictionary<string, IGeneratorProvider> ProvidersById =
            new Dictionary<string, IGeneratorProvider>(StringComparer.OrdinalIgnoreCase);

        private static IGeneratorProvider _activeProvider;
        private static IGeneratorSession _activeSession;

        public static IGeneratorProvider ActiveProvider => _activeProvider;

        public static IGeneratorSession ActiveSession => _activeSession;

        public static string ActiveId => _activeProvider != null ? _activeProvider.Id : null;

        public static IReadOnlyCollection<IGeneratorProvider> Providers => ProvidersById.Values;

        public static void Register(IGeneratorProvider provider)
        {
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider));
            }
            if (string.IsNullOrWhiteSpace(provider.Id))
            {
                throw new ArgumentException("Generator id is required.", nameof(provider));
            }
            if (ProvidersById.ContainsKey(provider.Id))
            {
                throw new InvalidOperationException(
                    $"Generator '{provider.Id}' is already registered.");
            }

            ProvidersById.Add(provider.Id, provider);
        }

        public static bool IsRegistered(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && ProvidersById.ContainsKey(id);
        }

        public static bool TryGetProvider(string id, out IGeneratorProvider provider)
        {
            provider = null;
            return !string.IsNullOrWhiteSpace(id) &&
                   ProvidersById.TryGetValue(id, out provider);
        }

        public static bool Activate(
            string id, GeneratorContext context, out IGeneratorSession session)
        {
            session = null;
            if (string.IsNullOrWhiteSpace(id) || context == null)
            {
                return false;
            }
            if (!ProvidersById.TryGetValue(id, out IGeneratorProvider provider) ||
                !provider.IsAvailable)
            {
                return false;
            }

            IGeneratorSession created = provider.CreateSession(context);
            if (created == null)
            {
                return false;
            }

            IGeneratorSession previous = _activeSession;
            _activeProvider = provider;
            _activeSession = created;
            session = created;
            if (previous != null && !ReferenceEquals(previous, created))
            {
                previous.Reset();
            }
            return true;
        }

        public static void Reset()
        {
            IGeneratorSession active = _activeSession;
            _activeProvider = null;
            _activeSession = null;
            active?.Reset();
        }

        internal static void ClearForTests()
        {
            _activeProvider = null;
            _activeSession = null;
            ProvidersById.Clear();
        }
    }
}
