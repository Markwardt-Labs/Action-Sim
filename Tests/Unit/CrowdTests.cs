namespace Markwardt.LingeringSky;

/// <summary>What the network carries when an arena is full.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CrowdTests(Node testScene) : TestClass(testScene)
{
    /// <summary>In a crowd whoever is far off is told of every third time and everybody near every time, and so is the one who is aimed at, however far away. With few players everything is always told.</summary>
    [Test]
    public void WhatIsFarIsToldLessOften()
    {
        foreach (int count in new[] { 8, 9 })
        {
            TestWorld test = new(false);
            IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, count, (RequestKind.Arena, 2));
            Player viewer = players[0];
            Player near = players[1];
            Player far = players[2];
            Player aimed = players[3];
            PeerView view = new(test.World, viewer);
            Dictionary<int, int> changes = [];
            WorldFrame before = WorldFrame.Empty;

            for (int frame = 0; frame < 30; frame++)
            {
                foreach (Player player in players)
                {
                    player.State.Position = new Vector3(frame * 0.1f, 0, player == viewer ? -30 : player == near ? -25 : 25);
                }

                viewer.State.Target = aimed.Id;
                WorldFrame told = view.Tell(test.World.Capture());
                test.Run();
                told.Entities.Count.ShouldBe(test.World.Capture().Entities.Count, "nothing is ever left out");
                view.Find(told.Tick).ShouldBeSameAs(told);

                foreach (Player player in players.Where(player => !before.Entities.TryGetValue(player.Id, out EntityRecord? known) || !known.Values.SequenceEqual(told.Entities[player.Id].Values)))
                {
                    changes[player.Id] = changes.GetValueOrDefault(player.Id) + 1;
                }

                before = told;
            }

            changes[viewer.Id].ShouldBe(30);
            changes[near.Id].ShouldBe(30);
            changes[aimed.Id].ShouldBe(30);
            changes[far.Id].ShouldBeInRange(count == 8 ? 30 : 9, count == 8 ? 30 : 12);
            view.Find(-5).ShouldBeSameAs(WorldFrame.Empty);
        }
    }

    /// <summary>Whoever looks on is told most about where the one they follow is.</summary>
    [Test]
    public void TheOneWhoIsFollowedIsToldOfInFull()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 10, (RequestKind.Arena, 2));
        test.RunToFight();
        Player late = test.Join("Late");
        late.State.Position = new Vector3(0, 0, -30);
        Player followed = players[4];
        late.Input = PlayerInput.From(InputButtons.None, default, followed.Id);
        PeerView view = new(test.World, late);
        GameEvent beside = new() { Id = 1, Tick = 1, Kind = GameEventKind.Hit, Source = players[6].Id, Target = players[7].Id, Position = new Vector3(0, 0, 28) };
        followed.State.Position = new Vector3(0, 0, -28);
        view.Concerns(beside).ShouldBeFalse();

        for (int frame = 0; frame < 6; frame++)
        {
            followed.State.Position = new Vector3(frame, 0, 20);
            WorldFrame told = view.Tell(test.World.Capture());
            StateCodec<PlayerState>.Read(told.Entities[followed.Id].Values).Position.X.ShouldBe(frame);
        }

        view.Concerns(beside).ShouldBeTrue();
    }

    /// <summary>Small things that happen far away are not told in a crowd. Whatever the player has a part in, a fall, and who comes and goes, always is.</summary>
    [Test]
    public void SmallThingsFarAwayAreNotTold()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 9, (RequestKind.Arena, 2));
        players[0].State.Position = new Vector3(0, 0, -30);
        PeerView view = new(test.World, players[0]);
        GameEvent hit = new() { Id = 1, Tick = 1, Kind = GameEventKind.Hit, Source = players[1].Id, Target = players[2].Id, Position = new Vector3(0, 0, 25) };
        view.Concerns(hit).ShouldBeFalse();
        view.Concerns(hit with { Position = new Vector3(0, 0, -20) }).ShouldBeTrue();
        view.Concerns(hit with { Target = players[0].Id }).ShouldBeTrue();
        view.Concerns(hit with { Source = players[0].Id }).ShouldBeTrue();
        view.Concerns(hit with { Kind = GameEventKind.Downed }).ShouldBeTrue();
        view.Concerns(hit with { Kind = GameEventKind.Left }).ShouldBeTrue();
        test.World.Remove(players[8].Id);
        view.Concerns(hit).ShouldBeTrue("with eight there is no crowd");
    }

    /// <summary>
    /// A free for all with everything in it, from 32 players who never stand still, stays small on the wire even on a connection that
    /// loses and delays, and every client ends up with its own hero exactly where the host has it.
    /// </summary>
    [Test]
    public void AFullArenaIsCheap()
    {
        TestGame game = new(battle: BattleKind.FreeForAll);
        game.Network.Delay = 0.03;
        game.Network.Loss = 0.02;
        int still = int.MaxValue;
        List<GameClient> clients = [];
        Random random = new(4);

        for (int index = 0; index < Tuning.MaxPlayers; index++)
        {
            PlayerInput held = default;
            clients.Add(game.Join($"Player {index}", tick =>
            {
                held = game.Server.World.Tick > still ? default
                    : tick % 7 == 0 ? PlayerInput.From((InputButtons)random.Next(16), new Vector3(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f) * 3, 0, random.Next(20) == 0 ? (CommandCode)random.Next(1, 7) : CommandCode.None)
                    : held.Repeated;
                return held;
            }));
        }

        game.RunUntil(() => clients.All(client => client.Status == ClientStatus.Playing), 600).ShouldBeTrue();
        clients[0].Start();
        game.RunUntil(() => game.Server.World.Match.Phase == MatchPhase.Fight, 900).ShouldBeTrue();
        long before = game.Network.Sent;
        int seconds = 12;
        game.Run(seconds * SimTime.TicksPerSecond);
        double perPlayer = (game.Network.Sent - before) / (double)seconds / Tuning.MaxPlayers / 1024;
        perPlayer.ShouldBeLessThan(20);
        game.Network.Longest.ShouldBeLessThanOrEqualTo(NetConfig.MaxDatagram);
        clients.ShouldAllBe(client => client.Status == ClientStatus.Playing);
        game.Server.World.Players.Sum(player => player.State.Damage).ShouldBeGreaterThan(0);
        still = game.Server.World.Tick;
        game.Run(360);

        foreach (GameClient client in clients)
        {
            client.Prediction.ShouldNotBeNull().State.Position.ShouldBe(game.PlayerOf(client).State.Position, game.PlayerOf(client).Name);
        }
    }

    /// <summary>What a client asks for while it is in the lobby comes to the host over a bad connection, and the host is found as what it is set up for.</summary>
    [Test]
    public void ALobbyIsSetUpFromAfar()
    {
        TestGame game = new();
        game.Network.Loss = 0.3;
        GameClient leader = game.Join("Ada");
        game.RunUntil(() => leader.Status == ClientStatus.Playing, 600).ShouldBeTrue();
        GameClient other = game.Join("Bo");
        game.RunUntil(() => other.Status == ClientStatus.Playing, 600).ShouldBeTrue();
        MatchState match = game.Server.World.Match;
        other.Ask(RequestKind.Battle, (int)BattleKind.Tournament);
        leader.Ask(RequestKind.Battle, (int)BattleKind.Teams);
        leader.Ask(RequestKind.Teams, 3);
        leader.Ask(RequestKind.Goal, 4000);
        leader.Ask(RequestKind.Goal, -4000);
        leader.Ask(RequestKind.Time, int.MaxValue);
        game.RunUntil(() => match.Goal == 4000, 600).ShouldBeTrue();
        other.Ask(RequestKind.Team, 3);
        game.RunUntil(() => Side.Of(game.PlayerOf(other).State.Side).Team == 3, 600).ShouldBeTrue();
        game.Run(120);
        (match.Kind, match.Teams, match.Goal, match.Time).ShouldBe((BattleKind.Teams, 3, 4000, 300));
        FoundGame found = Look(game);
        found.Battle.ShouldBe(BattleKind.Teams);
        found.IsUnderway.ShouldBeFalse();
        found.Players.ShouldBe(2);
        found.Capacity.ShouldBe(32);
        leader.Start();
        game.RunUntil(() => match.Phase == MatchPhase.Fight, 900).ShouldBeTrue();
        Look(game).IsUnderway.ShouldBeTrue();
        leader.Ask(RequestKind.Stop, 0);
        game.RunUntil(() => match.Phase == MatchPhase.Lobby, 600).ShouldBeTrue();
    }

    private FoundGame Look(TestGame game)
    {
        using LanBrowser browser = new(game.Network.Open(), [game.Host.Port], [IPAddress.Loopback]);

        for (int tick = 0; tick < 600 && browser.Games.Count == 0; tick++)
        {
            browser.Update(SimTime.Delta);
            game.Run(1);
        }

        return browser.Games.ShouldHaveSingleItem();
    }
}
