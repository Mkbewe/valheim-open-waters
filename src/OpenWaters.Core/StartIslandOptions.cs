namespace OpenWaters
{
    internal static class StartIslandOptions
    {
        public static bool Apply(WorldSettings settings)
        {
            return settings.ExcludeMountains ||
                   settings.StartBiomeLimit != 0 ||
                   settings.SmallStartIsland;
        }

        public static bool ForceMeadows(WorldSettings settings)
        {
            return settings.SmallStartIsland;
        }
    }
}
