namespace Markwardt.LingeringSky;

/// <summary>Hosting on real sockets.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class HostingTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Hosting gives a ticket to the match on this machine, and the host stops with its runner.</summary>
    [Test]
    public void AHostGivesATicketToItself()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        MatchTicket ticket = matchmaker.Host("Ada", Appearance.Plain.With(LookPart.Outfit, 2), 0, 5, out string problem, battle: BattleKind.Tournament).ShouldNotBeNull();
        using ServerRunner runner = ticket.Runner.ShouldNotBeNull();
        problem.ShouldBeEmpty();
        ticket.Host.Address.ShouldBe(IPAddress.Loopback);
        ticket.Host.Port.ShouldBe(runner.Port);
        ticket.Host.Port.ShouldBeGreaterThan(0);
        ticket.Name.ShouldBe("Ada");
        ticket.Look[LookPart.Outfit].ShouldBe(2);
        runner.Failure.ShouldBeNull();
        ticket.IsStory.ShouldBeFalse();
        BattleKind battle = BattleKind.Rounds;
        using ManualResetEventSlim isSeen = new();
        runner.Change(server =>
        {
            battle = server.World.Match.Kind;
            isSeen.Set();
        });
        isSeen.Wait(5000).ShouldBeTrue();
        battle.ShouldBe(BattleKind.Tournament);
    }

    /// <summary>What is to be changed about a running host is changed between two of its steps, in the order it was asked for.</summary>
    [Test]
    public async Task ARunningHostCanBeChanged()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        using ServerRunner runner = matchmaker.Serve("Here", 0, 5, out string problem).ShouldNotBeNull(problem);
        TaskCompletionSource<int> found = new(TaskCreationOptions.RunContinuationsAsynchronously);
        runner.Change(server => server.World.SpawnEnemy(EnemyKind.Darter, new Vector3(0, 0, 9)));
        runner.Change(server => found.SetResult(server.World.Enemies.Count(enemy => enemy.Definition.Kind == EnemyKind.Darter)));
        (await found.Task.WaitAsync(TimeSpan.FromSeconds(5))).ShouldBe(1);
        runner.Failure.ShouldBeNull();
    }

    /// <summary>When something goes wrong in the host, the players are told at once instead of playing on alone until they give up.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFailureIsToldToEverybody()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        using ServerRunner runner = matchmaker.Serve("Here", 0, 5, out string problem).ShouldNotBeNull(problem);
        using GameClient client = matchmaker.Connect(matchmaker.Join(new IPEndPoint(IPAddress.Loopback, runner.Port), "Ada", Appearance.Plain), new ScriptedInput(_ => default));
        await Until(() => client.Status == ClientStatus.Playing && client.Prediction is not null);
        runner.Change(_ => throw new InvalidOperationException("Something went wrong."));
        await Until(() => client.Status == ClientStatus.Closed);
        client.CloseReason.ShouldBe("The host ended the match.");
        runner.Failure.ShouldNotBeNull().Message.ShouldBe("Something went wrong.");

        async Task Until(Func<bool> condition)
        {
            for (int lap = 0; lap < 1000 && !condition(); lap++)
            {
                await Task.Delay(5);
                client.Update(0.005);
            }

            condition().ShouldBeTrue();
        }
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
