namespace Markwardt.ActionSim;

/// <summary>Hosting on real sockets.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class HostingTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Hosting gives a ticket to the match on this machine, and the host stops with its runner.</summary>
    [Test]
    public void AHostGivesATicketToItself()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        MatchTicket ticket = matchmaker.Host("Ada", Appearance.Plain.With(LookPart.Outfit, 2), 0, 5, out string problem).ShouldNotBeNull();
        using ServerRunner runner = ticket.Runner.ShouldNotBeNull();
        problem.ShouldBeEmpty();
        ticket.Host.Address.ShouldBe(IPAddress.Loopback);
        ticket.Host.Port.ShouldBe(runner.Port);
        ticket.Host.Port.ShouldBeGreaterThan(0);
        ticket.Name.ShouldBe("Ada");
        ticket.Look[LookPart.Outfit].ShouldBe(2);
        runner.Failure.ShouldBeNull();
    }

    /// <summary>A port that is taken is reported in words instead of thrown.</summary>
    [Test]
    public void ATakenPortIsReported()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        using ServerRunner first = matchmaker.Serve("First", 0, 1, out string problem).ShouldNotBeNull();
        problem.ShouldBeEmpty();
        matchmaker.Serve("Second", first.Port, 1, out problem).ShouldBeNull();
        problem.ShouldContain(first.Port.ToString(CultureInfo.InvariantCulture));
        problem.ShouldContain("already in use");
    }
}
