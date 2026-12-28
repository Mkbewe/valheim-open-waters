namespace OpenWaters.Core.Tests;

public class ServerEnvironmentTests
{
    [Theory]
    [InlineData("valheim_server")]
    [InlineData("valheim_server.exe")]
    [InlineData("valheim_server.x86_64")]
    [InlineData("VALHEIM_SERVER.EXE")]
    [InlineData(@"C:\games\Valheim\valheim_server.exe")]
    [InlineData("/srv/valheim/valheim_server.x86_64")]
    public void RecognizesDedicatedServerProcess(string processName)
    {
        Assert.True(ServerEnvironment.IsDedicatedServer(processName));
    }

    [Theory]
    [InlineData("valheim")]
    [InlineData("valheim.exe")]
    [InlineData("valheim.x86_64")]
    [InlineData("Valheim.Server")]
    [InlineData("valheim_server_test")]
    [InlineData("")]
    [InlineData(null)]
    public void TreatsEverythingElseAsClient(string? processName)
    {
        Assert.False(ServerEnvironment.IsDedicatedServer(processName!));
    }

    [Theory]
    [InlineData("valheim.exe", "valheim")]
    [InlineData("valheim_server.exe", "valheim_server")]
    [InlineData("valheim_server.x86_64", "valheim_server")]
    [InlineData("/srv/valheim/valheim_server.x86_64", "valheim_server")]
    [InlineData(@"C:\games\Valheim\valheim.exe", "valheim")]
    public void NormalizesToTheNameBepInExCompares(string processName, string expected)
    {
        Assert.Equal(expected, ServerEnvironment.NormalizeProcessName(processName));
    }

    [Fact]
    public void BepInProcessFiltersMatchTheDetectedServerName()
    {
        Assert.Equal(
            ServerEnvironment.NormalizeProcessName(ServerEnvironment.ServerProcessFilter),
            ServerEnvironment.NormalizeProcessName("valheim_server.x86_64"));
        Assert.NotEqual(
            ServerEnvironment.ClientProcessFilter,
            ServerEnvironment.ServerProcessFilter);
    }
}
