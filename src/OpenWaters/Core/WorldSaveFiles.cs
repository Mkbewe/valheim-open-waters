using System;
using System.IO;

namespace OpenWaters
{
    /// <summary>
    /// Inspects the Valheim save directory to tell a brand-new world apart from
    /// an existing one. Pure C# so it can be tested without Unity.
    /// </summary>
    internal static class WorldSaveFiles
    {
        /// <summary>
        /// On a dedicated server Valheim creates the world folder and the
        /// header file (fwl2) before WorldGenerator.Initialize runs, so
        /// World.HaveWorld is already true for a new world. The world database
        /// (db2) only exists once the world has actually been generated and
        /// saved, which makes it the reliable existing-world marker.
        /// </summary>
        public static bool IsNewWorld(string saveRoot, string worldName)
        {
            if (string.IsNullOrEmpty(saveRoot) || string.IsNullOrEmpty(worldName) ||
                worldName == "." || worldName == "..")
            {
                return false;
            }

            string directory = Path.Combine(saveRoot, worldName);
            if (!Directory.Exists(directory))
            {
                return true;
            }

            foreach (string file in Directory.EnumerateFiles(directory))
            {
                string extension = Path.GetExtension(file);
                if (string.Equals(extension, ".db2", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(extension, ".db", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
