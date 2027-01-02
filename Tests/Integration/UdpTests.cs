namespace Markwardt.LingeringSky;

/// <summary>The same protocol over real sockets.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class UdpTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A match hosted on a thread of its own is found, joined and started over UDP.</summary>
    [Test]
    public async Task AMatchIsJoinedOverUdp()
    {
        UdpTransport transport = new();
        using ServerRunner runner = new(new GameServer(transport, TestWorld.Content, new ServerOptions { Name = "Here" }), transport);
        IPEndPoint host = new(IPAddress.Loopback, runner.Port);
        using GameClient ada = new(new UdpTransport(), host, TestWorld.Content, new ScriptedInput(_ => PlayerInput.From(InputButtons.None, Vector3.Right)), "Ada", Appearance.Plain);
        using GameClient bob = new(new UdpTransport(), host, TestWorld.Content, new ScriptedInput(_ => default), "Bob", Appearance.Plain.With(LookPart.Outfit, 1));
        using LanBrowser browser = new(new UdpTransport(), [runner.Port], [IPAddress.Loopback]);
        Stopwatch watch = Stopwatch.StartNew();
        double last = 0;
        bool started = false;

        while (watch.Elapsed.TotalSeconds < 8 && (ada.Frames.Latest.Tick < 240 || bob.Frames.Latest.Tick < 240))
        {
            await Task.Delay(5);
            double lap = watch.Elapsed.TotalSeconds - last;
            last = watch.Elapsed.TotalSeconds;
            ada.Update(lap);
            bob.Update(lap);
            browser.Update(lap);

            if (!started && ada.Status == ClientStatus.Playing && bob.Status == ClientStatus.Playing && ada.Frames.Latest.Tick > 60)
            {
                started = true;
                (ada.PlayerId < bob.PlayerId ? ada : bob).Start();
            }
        }

        runner.Failure.ShouldBeNull();
        ada.Status.ShouldBe(ClientStatus.Playing);
        bob.Status.ShouldBe(ClientStatus.Playing);
        ada.Roster.Count.ShouldBe(2);
        ada.Roster[bob.PlayerId].ShouldBe(new RosterName("Bob", Appearance.Plain.With(LookPart.Outfit, 1)));
        bob.Roster.Values.Select(entry => entry.Name).Order().ShouldBe(["Ada", "Bob"]);
        StateCodec<MatchState>.Read(bob.Frames.Latest.Entities[World.MatchId].Values).Round.ShouldBe(1);
        StateCodec<PlayerState>.Read(bob.Frames.Latest.Entities[ada.PlayerId].Values).Position.X.ShouldBeGreaterThan(2);
        browser.Games.ShouldContain(game => game.Name == "Here" && game.Players == 2 && game.IsCompatible);
    }
}
