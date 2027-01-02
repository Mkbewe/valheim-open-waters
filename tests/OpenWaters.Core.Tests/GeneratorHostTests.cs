using System;
using System.Collections.Generic;

namespace OpenWaters.Core.Tests;

public sealed class GeneratorHostTests : IDisposable
{
    public GeneratorHostTests()
    {
        GeneratorRegistry.ClearForTests();
    }

    public void Dispose()
    {
        GeneratorRegistry.ClearForTests();
    }

    private static GeneratorContext Context() =>
        new GeneratorContext(new World(), "seed", 42L, isPreview: false, isDedicatedServer: false);

    private static FakeProvider RegisterFake(
        string id,
        bool available = true,
        FakeSession? session = null)
    {
        var provider = new FakeProvider(id, available, session ?? new FakeSession());
        GeneratorRegistry.Register(provider);
        return provider;
    }

    [Fact]
    public void DefaultIdIsOpenWaters()
    {
        Assert.Equal("openwaters", GeneratorRegistry.DefaultId);
        Assert.Equal("openwaters", GeneratorRegistry.OpenWatersId);
        Assert.Equal("vanilla", GeneratorRegistry.VanillaId);
    }

    [Fact]
    public void RegisterMakesProviderSelectable()
    {
        var provider = RegisterFake("test");

        Assert.True(GeneratorRegistry.IsRegistered("test"));
        Assert.True(GeneratorRegistry.IsRegistered("TEST"));
        Assert.True(GeneratorRegistry.TryGetProvider("test", out IGeneratorProvider found));
        Assert.Same(provider, found);
        Assert.Contains(provider, GeneratorRegistry.Providers);
    }

    [Fact]
    public void RegisterRejectsInvalidAndDuplicateProviders()
    {
        Assert.Throws<ArgumentNullException>(() => GeneratorRegistry.Register(null!));
        Assert.Throws<ArgumentException>(() =>
            GeneratorRegistry.Register(new FakeProvider("", available: true, new FakeSession())));

        RegisterFake("duplicate");
        Assert.Throws<InvalidOperationException>(() =>
            GeneratorRegistry.Register(new FakeProvider("DUPLICATE", available: true, new FakeSession())));
    }

    [Fact]
    public void ActivateRejectsUnknownAndUnavailableProviders()
    {
        Assert.False(GeneratorRegistry.Activate("missing", Context(), out IGeneratorSession? session));
        Assert.Null(session);
        Assert.Null(GeneratorRegistry.ActiveSession);

        RegisterFake("disabled", available: false);
        Assert.False(GeneratorRegistry.Activate("disabled", Context(), out session));
        Assert.Null(session);
        Assert.Null(GeneratorRegistry.ActiveProvider);
        Assert.Null(GeneratorRegistry.ActiveId);
    }

    [Fact]
    public void ActivateSelectsExactlyOneProviderAndSession()
    {
        RegisterFake("first");
        RegisterFake("second");

        Assert.True(GeneratorRegistry.Activate("first", Context(), out IGeneratorSession? firstSession));
        Assert.Equal("first", GeneratorRegistry.ActiveId);
        Assert.Same(firstSession, GeneratorRegistry.ActiveSession);

        Assert.True(GeneratorRegistry.Activate("second", Context(), out IGeneratorSession? secondSession));
        Assert.Equal("second", GeneratorRegistry.ActiveId);
        Assert.Same(secondSession, GeneratorRegistry.ActiveSession);
        Assert.NotSame(firstSession, GeneratorRegistry.ActiveSession);
    }

    [Fact]
    public void ActivateResetsPreviousSessionWhenSwitching()
    {
        var firstSession = new FakeSession();
        var secondSession = new FakeSession();
        RegisterFake("first", session: firstSession);
        RegisterFake("second", session: secondSession);

        Assert.True(GeneratorRegistry.Activate("first", Context(), out _));
        Assert.True(GeneratorRegistry.Activate("second", Context(), out _));

        Assert.Equal(1, firstSession.ResetCalls);
        Assert.Equal(0, secondSession.ResetCalls);
    }

    [Fact]
    public void FailedSessionCreationKeepsPreviousActive()
    {
        var firstSession = new FakeSession();
        RegisterFake("first", session: firstSession);
        GeneratorRegistry.Register(new BrokenProvider("broken"));

        Assert.True(GeneratorRegistry.Activate("first", Context(), out _));
        Assert.False(GeneratorRegistry.Activate("broken", Context(), out IGeneratorSession? session));
        Assert.Null(session);
        Assert.Equal("first", GeneratorRegistry.ActiveId);
        Assert.Same(firstSession, GeneratorRegistry.ActiveSession);
    }

    [Fact]
    public void DispatcherInitializeRoutesToActiveSession()
    {
        var session = new FakeSession();
        RegisterFake("test", session: session);

        Assert.True(GeneratorDispatcher.Initialize("test", Context()));
        Assert.Equal(1, session.InitializeCalls);

        Assert.False(GeneratorDispatcher.Initialize("missing", Context()));
    }

    [Fact]
    public void DispatcherRoutesHeightBiomeAndLocationHooks()
    {
        var session = new FakeSession
        {
            TryGetBaseHeightResult = true,
            BaseHeightValue = 123f,
            TryGetBiomeResult = true,
            BiomeValue = Heightmap.Biome.Swamp,
            BaseHeightDelta = 5f,
            BiomeHeightDelta = 4f,
        };
        RegisterFake("test", session: session);
        GeneratorDispatcher.Initialize("test", Context());

        Assert.True(GeneratorDispatcher.TryGetBaseHeight(1f, 2f, false, out float height));
        Assert.Equal(123f, height);
        Assert.Equal((1f, 2f, false), session.LastBaseHeightArgs);

        float adjustedHeight = 5f;
        GeneratorDispatcher.AdjustBaseHeight(3f, 4f, false, ref adjustedHeight);
        Assert.Equal(10f, adjustedHeight);

        Assert.True(GeneratorDispatcher.TryGetBiome(
            1f, 2f, 30f, false, Heightmap.Biome.Meadows, out Heightmap.Biome biome));
        Assert.Equal(Heightmap.Biome.Swamp, biome);
        Assert.Equal(Heightmap.Biome.Meadows, session.LastBiomeOriginal);

        float adjustedBiomeHeight = 7f;
        GeneratorDispatcher.AdjustBiomeHeight(
            Heightmap.Biome.Meadows, 1f, 2f, ref adjustedBiomeHeight);
        Assert.Equal(11f, adjustedBiomeHeight);

        var rivers = new List<WorldGenerator.River> { new(), new() };
        GeneratorDispatcher.FilterRivers(rivers);
        Assert.Equal(1, session.FilterRiversCalls);

        var zoneSystem = new ZoneSystem();
        GeneratorDispatcher.GenerateLocations(zoneSystem);
        Assert.Same(zoneSystem, session.LastZoneSystem);

        GeneratorDispatcher.OnLocationsCleared();
        GeneratorDispatcher.Tick();
        GeneratorDispatcher.Cancel();
        GeneratorDispatcher.Reset();
        Assert.Equal(1, session.OnLocationsClearedCalls);
        Assert.Equal(1, session.TickCalls);
        Assert.Equal(1, session.CancelCalls);
        Assert.Equal(1, session.ResetCalls);
    }

    [Fact]
    public void NoOpSessionLeavesVanillaResultsUntouched()
    {
        RegisterFake("vanilla-like", session: new FakeSession());
        GeneratorDispatcher.Initialize("vanilla-like", Context());

        Assert.False(GeneratorDispatcher.TryGetBaseHeight(1f, 2f, false, out float height));
        Assert.Equal(0f, height);

        float baseHeight = 5f;
        GeneratorDispatcher.AdjustBaseHeight(1f, 2f, false, ref baseHeight);
        Assert.Equal(5f, baseHeight);

        Assert.False(GeneratorDispatcher.TryGetBiome(
            1f, 2f, 30f, false, Heightmap.Biome.Meadows, out Heightmap.Biome biome));
        Assert.Equal(Heightmap.Biome.Meadows, biome);

        float biomeHeight = 7f;
        GeneratorDispatcher.AdjustBiomeHeight(
            Heightmap.Biome.Meadows, 1f, 2f, ref biomeHeight);
        Assert.Equal(7f, biomeHeight);

        Assert.NotNull(GeneratorRegistry.ActiveSession);
    }

    [Fact]
    public void DispatcherDoesNothingWithoutActiveSession()
    {
        Assert.False(GeneratorDispatcher.TryGetBaseHeight(1f, 2f, false, out float height));
        Assert.Equal(0f, height);
        Assert.False(GeneratorDispatcher.TryGetBiome(
            1f, 2f, 30f, false, Heightmap.Biome.Meadows, out Heightmap.Biome biome));
        Assert.Equal(Heightmap.Biome.Meadows, biome);

        float value = 3f;
        GeneratorDispatcher.AdjustBaseHeight(1f, 2f, false, ref value);
        GeneratorDispatcher.AdjustBiomeHeight(Heightmap.Biome.Meadows, 1f, 2f, ref value);
        Assert.Equal(3f, value);
        GeneratorDispatcher.Build(new WorldGenerator());
        GeneratorDispatcher.FilterRivers(new List<WorldGenerator.River>());
        GeneratorDispatcher.GenerateLocations(new ZoneSystem());
        GeneratorDispatcher.OnLocationsCleared();
        GeneratorDispatcher.Tick();
        GeneratorDispatcher.Cancel();
        GeneratorDispatcher.Reset();
    }

    private sealed class FakeProvider : IGeneratorProvider
    {
        private readonly FakeSession _session;

        public FakeProvider(string id, bool available, FakeSession session)
        {
            Id = id;
            IsAvailable = available;
            _session = session;
        }

        public string Id { get; }
        public string DisplayName => Id;
        public int Version => 1;
        public bool IsAvailable { get; }
        public IGeneratorSession CreateSession(GeneratorContext context) => _session;
    }

    private sealed class BrokenProvider : IGeneratorProvider
    {
        public BrokenProvider(string id)
        {
            Id = id;
        }

        public string Id { get; }
        public string DisplayName => Id;
        public int Version => 1;
        public bool IsAvailable => true;
        public IGeneratorSession CreateSession(GeneratorContext context) => null!;
    }

    private sealed class FakeSession : IGeneratorSession
    {
        public int InitializeCalls;
        public int FilterRiversCalls;
        public int OnLocationsClearedCalls;
        public int TickCalls;
        public int CancelCalls;
        public int ResetCalls;

        public bool TryGetBaseHeightResult;
        public float BaseHeightValue;
        public (float, float, bool) LastBaseHeightArgs;

        public bool TryGetBiomeResult;
        public Heightmap.Biome BiomeValue;
        public Heightmap.Biome LastBiomeOriginal;
        public float BaseHeightDelta;
        public float BiomeHeightDelta;

        public ZoneSystem? LastZoneSystem;

        public void Initialize() => InitializeCalls++;

        public void Build(WorldGenerator generator)
        {
        }

        public bool TryGetBaseHeight(
            float wx, float wy, bool menuTerrain, out float value)
        {
            LastBaseHeightArgs = (wx, wy, menuTerrain);
            value = BaseHeightValue;
            return TryGetBaseHeightResult;
        }

        public void AdjustBaseHeight(
            float wx, float wy, bool menuTerrain, ref float value)
        {
            value += BaseHeightDelta;
        }

        public bool TryGetBiome(
            float wx,
            float wy,
            float oceanLevel,
            bool waterAlwaysOcean,
            Heightmap.Biome original,
            out Heightmap.Biome biome)
        {
            LastBiomeOriginal = original;
            biome = TryGetBiomeResult ? BiomeValue : original;
            return TryGetBiomeResult;
        }

        public void AdjustBiomeHeight(
            Heightmap.Biome biome, float wx, float wy, ref float value)
        {
            value += BiomeHeightDelta;
        }

        public void FilterRivers(List<WorldGenerator.River> rivers) => FilterRiversCalls++;

        public void GenerateLocations(ZoneSystem zoneSystem) => LastZoneSystem = zoneSystem;

        public void OnLocationsCleared() => OnLocationsClearedCalls++;

        public void Tick() => TickCalls++;

        public void Cancel() => CancelCalls++;

        public void Reset() => ResetCalls++;
    }
}
