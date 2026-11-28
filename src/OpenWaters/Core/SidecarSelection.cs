using System.Collections.Generic;

namespace OpenWaters
{
    internal sealed class SidecarCandidate
    {
        public readonly string Path;
        public readonly int Version;
        public readonly int GeneratorVersion;
        public readonly string Uid;

        public SidecarCandidate(string path, int version, int generatorVersion, string uid)
        {
            Path = path;
            Version = version;
            GeneratorVersion = generatorVersion;
            Uid = uid;
        }

        public bool IsCompatible =>
            Version == WorldSettings.SidecarVersion &&
            GeneratorVersion == WorldSettings.GeneratorVersion;
    }

    internal static class SidecarSelection
    {
        public static string PickBest(IReadOnlyList<SidecarCandidate> candidates)
        {
            if (candidates == null)
            {
                return null;
            }
            foreach (SidecarCandidate candidate in candidates)
            {
                if (candidate.IsCompatible)
                {
                    return candidate.Path;
                }
            }
            return candidates.Count > 0 ? candidates[0].Path : null;
        }
    }
}
