namespace OpenWaters
{
    internal enum GenerationStage
    {
        Idle,
        Calibrating,
        Analyzing,
        Ready
    }

    internal sealed class GenerationSession
    {
        public static GenerationSession Current { get; private set; } =
            new GenerationSession(null, WorldSettings.Vanilla);
        private static bool _deferNextSession;

        public readonly World World;
        public readonly WorldSettings Settings;
        public float Offset0;
        public float Offset1;
        public float MinMountainDistance = 1000f;
        public float LandVsVanilla;
        public float SmallStartBiomeRadius;
        public bool Active;
        public bool UsesGlobalNoise;
        public NoiseField Field;
        public GenerationStage Stage { get; private set; } = GenerationStage.Idle;
        public bool DeferIslandAnalysis { get; set; }

        public GenerationSession(World world, WorldSettings settings)
        {
            World = world;
            Settings = settings ?? WorldSettings.Vanilla;
        }

        public static void DeferNextSession()
        {
            _deferNextSession = true;
        }

        public static void ClearDeferredSession()
        {
            _deferNextSession = false;
        }

        public static void Begin(World world, WorldSettings settings)
        {
            Current = new GenerationSession(world, settings)
            {
                DeferIslandAnalysis = _deferNextSession
            };
            _deferNextSession = false;
            IslandAnalysis.Clear();
        }

        public void BeginBuild()
        {
            Stage = GenerationStage.Calibrating;
            Active = false;
            LandVsVanilla = 0f;
            SmallStartBiomeRadius = 0f;
            Field = null;
        }

        public void BeginAnalysis()
        {
            Stage = GenerationStage.Analyzing;
        }

        public void MarkReady()
        {
            Stage = GenerationStage.Ready;
            Active = true;
        }

        public void Cancel()
        {
            Stage = GenerationStage.Idle;
            Active = false;
            LandVsVanilla = 0f;
            SmallStartBiomeRadius = 0f;
            UsesGlobalNoise = false;
            Field = null;
            DeferIslandAnalysis = false;
            IslandAnalysis.Clear();
        }
    }
}
