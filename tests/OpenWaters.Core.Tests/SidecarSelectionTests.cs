namespace OpenWaters.Core.Tests;

public class SidecarSelectionTests
{
    [Fact]
    public void PrefersCompatibleCandidateOverOlderMatch()
    {
        SidecarCandidate old = new SidecarCandidate("worlds/old", 1, 1, "uid-a");
        SidecarCandidate current = new SidecarCandidate("worlds/current", 2, 2, "uid-a");

        Assert.Equal(
            "worlds/current",
            SidecarSelection.PickBest(new[] { old, current }));
    }

    [Fact]
    public void PrefersMatchingUidOverEarlierCompatibleCandidate()
    {
        SidecarCandidate stale = new SidecarCandidate("worlds/stale", 2, 2, "uid-b");
        SidecarCandidate correct = new SidecarCandidate("worlds/correct", 2, 2, "uid-a");

        Assert.Equal(
            "worlds/correct",
            SidecarSelection.PickBest(new[] { stale, correct }, "uid-a"));
    }

    [Fact]
    public void MatchingOlderUidWinsOverCompatibleWrongUid()
    {
        SidecarCandidate compatibleWrongUid = new SidecarCandidate("worlds/stale", 2, 2, "uid-b");
        SidecarCandidate olderCorrectUid = new SidecarCandidate("worlds/correct", 1, 1, "uid-a");

        Assert.Equal(
            "worlds/correct",
            SidecarSelection.PickBest(
                new[] { compatibleWrongUid, olderCorrectUid }, "uid-a"));
    }

    [Fact]
    public void FallsBackToFirstCandidateWhenNoneIsCompatible()
    {
        SidecarCandidate first = new SidecarCandidate("worlds/first", 1, 1, "uid-a");
        SidecarCandidate second = new SidecarCandidate("worlds/second", 2, 1, "uid-a");

        Assert.Equal(
            "worlds/first",
            SidecarSelection.PickBest(new[] { first, second }));
    }

    [Fact]
    public void EmptySelection_ReturnsNull()
    {
        Assert.Null(SidecarSelection.PickBest(new SidecarCandidate[0]));
    }
}
