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
        public static string PickBest(
            IReadOnlyList<SidecarCandidate> candidates, string expectedUid = null)
        {
            if (candidates == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(expectedUid))
            {
                // A compatible file for the wrong world must not shadow the
                // correct file. Prefer the UID match even when it is an older
                // format, so the resolver can report the real incompatibility.
                foreach (SidecarCandidate candidate in candidates)
                {
                    if (candidate.IsCompatible &&
                        string.Equals(candidate.Uid, expectedUid, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return candidate.Path;
                    }
                }
                foreach (SidecarCandidate candidate in candidates)
                {
                    if (string.Equals(candidate.Uid, expectedUid, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return candidate.Path;
                    }
                }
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
