using System;

namespace OpenWaters
{
    /// <summary>
    /// Identifies the Valheim dedicated server process using the same process-name
    /// rule BepInEx applies to BepInProcess filters. Pure C# so the rule can be
    /// tested without Unity or a running game.
    /// </summary>
    internal static class ServerEnvironment
    {
        public const string ClientProcessFilter = "valheim.exe";
        public const string ServerProcessFilter = "valheim_server.exe";

        private const string ServerProcessName = "valheim_server";

        /// <summary>
        /// BepInEx Chainloader strips ".exe" from a BepInProcess filter and compares
        /// it with Paths.ProcessName, which is the executable name without its
        /// extension. Both valheim_server.exe (Windows) and valheim_server.x86_64
        /// (Linux) reduce to "valheim_server", so one filter covers both.
        /// </summary>
        public static bool IsDedicatedServer(string processName)
        {
            return string.Equals(
                NormalizeProcessName(processName),
                ServerProcessName,
                StringComparison.OrdinalIgnoreCase);
        }

        public static string NormalizeProcessName(string processName)
        {
            if (string.IsNullOrEmpty(processName))
            {
                return string.Empty;
            }

            string name = processName;
            int separator = name.LastIndexOfAny(new[] { '/', '\\' });
            if (separator >= 0)
            {
                name = name.Substring(separator + 1);
            }

            int extension = name.LastIndexOf('.');
            return extension > 0 ? name.Substring(0, extension) : name;
        }
    }
}
