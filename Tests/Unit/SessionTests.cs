namespace Markwardt.LingeringSky;

/// <summary>A host and its players, talking over a network that may be bad.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SessionTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Players who join are let in, told who is there and shown each other, but not each other's private state.</summary>
    [Test]
    public void PlayersJoinAndSeeEachOther()
    {
        TestGame game = new();
        GameClient ada = game.Join("Ada");
        GameClient bob = game.Join("  Bob\n ");
        game.Run(120);
        ada.Status.ShouldBe(ClientStatus.Playing);
        bob.Status.ShouldBe(ClientStatus.Playing);
        ada.PlayerId.ShouldNotBe(bob.PlayerId);
        game.Server.World.Players.Count.ShouldBe(2);
        game.Server.World.Match.Leader.ShouldBe(ada.PlayerId);
        ada.Roster[bob.PlayerId].ShouldBe(new RosterName("Bob", Appearance.Plain.With(LookPart.Outfit, 1)));
        bob.Roster[ada.PlayerId].ShouldBe(new RosterName("Ada", Appearance.Plain));
        WorldFrame frame = ada.Frames.Latest;
        frame.Entities[World.MatchId].Type.ShouldBe(EntityType.Match);
        frame.Entities.Values.Count(record => record.Type == EntityType.Enemy).ShouldBe(1);
        StateCodec<PlayerState>.Read(frame.Entities[ada.PlayerId].Values).Tonics.ShouldBe(Tuning.Tonics);
        PlayerState other = StateCodec<PlayerState>.Read(frame.Entities[bob.PlayerId].Values);
        other.Tonics.ShouldBe(0);
        other.Health.ShouldBe(Tuning.MaxHealth);
        other.Position.ShouldBe(game.PlayerOf(bob).State.Position);
        ada.Prediction.ShouldNotBeNull().State.Position.ShouldBe(game.PlayerOf(ada).State.Position);
    }

    /// <summary>What a client predicts for its own player is exactly what the host works out, even with a slow connection.</summary>
    [Test]
    public void PredictionMatchesTheHost()
    {
        TestGame game = new();
        game.Network.Delay = 0.06;
        GameClient client = game.Join("Ada", Flail(8, 1500, 90));
        game.Run(40);
        game.Server.World.Match.Phase = MatchPhase.Intro;
        game.Server.World.Match.PhaseEnd = int.MaxValue;
        game.Server.World.Clear();
        game.Run(1800);
        ClientPrediction prediction = client.Prediction.ShouldNotBeNull();
        prediction.Corrections.ShouldBe(0);
        prediction.Error.ShouldBe(Vector3.Zero);
        PlayerState hosted = game.PlayerOf(client).State;
        hosted.Position.DistanceTo(new Vector3(0, 0, -4)).ShouldBeGreaterThan(1);
        hosted.Magic.ShouldBeLessThan(Tuning.MaxMagic);
        StateCodec<PlayerState>.Write(prediction.State).ShouldBe(StateCodec<PlayerState>.Write(hosted));
        client.Stats.Ping.ShouldBeInRange(100, 160);
        prediction.Tick.ShouldBeGreaterThan(game.Server.World.Tick);
    }

    /// <summary>
    /// The host moves a player by how the tick before left the others. A client therefore predicts the tick after the one it was told
    /// of with the others exactly where it was told they are, and only reckons them onward for the ticks after that.
    /// </summary>
    [Test]
    public void OthersAreReckonedFromWhereTheyWereTold()
    {
        ClientPrediction prediction = new(new PlayerMotor(TestWorld.Content));
        PlayerState told = new() { Yaw = Heading.Of(Vector3.Right) };
        StateCodec<PlayerState>.Round(told);
        float reach = 0.6f + Tuning.PlayerRadius;
        BodyInfo mover = new(40, BodyKind.Enemy, new Vector3(reach - 0.05f, 0, 0), 0.6f, 2, Drift: new Vector3(6, 0, 0));
        prediction.Reconcile(100, StateCodec<PlayerState>.Write(told), [mover]);
        prediction.Tick.ShouldBe(100);

        // The body overlaps the player by five centimeters where it was told to be, and no longer would a tick later.
        prediction.Step(PlayerInput.From(InputButtons.None, Vector3.Right));
        prediction.Tick.ShouldBe(101);
        prediction.State.Position.X.ShouldBe(-0.05f, 0.011f);

        // By the next tick it is reckoned to have moved on, out of the player's way.
        prediction.Step(PlayerInput.From(InputButtons.None, Vector3.Right));
        prediction.State.Position.X.ShouldBeGreaterThan(-0.035f);
    }

    /// <summary>Where the host knows more than the client, as when a struck monster is thrown back, the client is put right and ends up where the host says.</summary>
    [Test]
    public void PredictionIsPutRight()
    {
        TestGame game = new();
        game.Network.Delay = 0.06;
        GameClient client = game.Join("Ada", Flail(8, 1500));
        game.Run(1800);
        ClientPrediction prediction = client.Prediction.ShouldNotBeNull();
        prediction.Corrections.ShouldBeLessThan(90);
        prediction.Error.ShouldBe(Vector3.Zero);
        PlayerState hosted = game.PlayerOf(client).State;
        hosted.Damage.ShouldBeGreaterThan(0);
        prediction.State.Position.ShouldBe(hosted.Position);
        prediction.State.Surge.ShouldBe(hosted.Surge);
    }

    /// <summary>Lost, late and doubled datagrams cost a little smoothness and nothing else.</summary>
    [Test]
    public void ABadConnectionIsRiddenOut()
    {
        TestGame game = new();
        game.Network.Delay = 0.05;
        game.Network.Jitter = 0.04;
        game.Network.Loss = 0.2;
        GameClient client = game.Join("Ada", tick => tick is > 200 and < 800 ? PlayerInput.From(tick % 40 < 3 ? InputButtons.Attack : InputButtons.None, new Vector3(MathF.Sin(tick * 0.02f), 0, MathF.Cos(tick * 0.02f))) : default);
        game.RunUntil(() => client.Status == ClientStatus.Playing, 600).ShouldBeTrue();
        GameClient watcher = game.Join("Bob");
        List<GameEvent> seen = [];

        for (int tick = 0; tick < 1500; tick++)
        {
            game.Run(1);
            seen.AddRange(client.TakeEvents());
        }

        client.Status.ShouldBe(ClientStatus.Playing);
        watcher.Status.ShouldBe(ClientStatus.Playing);
        client.Stats.Loss.ShouldBeGreaterThan(0);
        PlayerState hosted = game.PlayerOf(client).State;
        client.Prediction.ShouldNotBeNull().State.Position.ShouldBe(hosted.Position);
        StateCodec<PlayerState>.Read(watcher.Frames.Latest.Entities[client.PlayerId].Values).Position.ShouldBe(hosted.Position);
        seen.Select(happened => happened.Id).ShouldBeUnique();
        seen.Count(happened => happened.Kind == GameEventKind.Joined).ShouldBe(2);
        game.Network.Longest.ShouldBeLessThanOrEqualTo(NetConfig.MaxDatagram);
    }

    /// <summary>A frame that takes very long is caught up with, without the player ending up somewhere else.</summary>
    [Test]
    public void ALongFrameIsRiddenOut()
    {
        TestGame game = new();
        game.Network.Delay = 0.03;
        GameClient client = game.Join("Ada", tick => tick < 260 ? PlayerInput.From(InputButtons.None, Vector3.Right) : default);
        game.Run(120);
        game.Stall(client, 45);
        game.Run(300);
        client.Status.ShouldBe(ClientStatus.Playing);
        ClientPrediction prediction = client.Prediction.ShouldNotBeNull();
        prediction.Tick.ShouldBeGreaterThan(game.Server.World.Tick);
        prediction.Tick.ShouldBeLessThan(game.Server.World.Tick + 20);
        prediction.State.Position.ShouldBe(game.PlayerOf(client).State.Position);
    }

    /// <summary>The leader starts the match from its client, and nobody else does.</summary>
    [Test]
    public void TheLeaderStartsTheMatch()
    {
        TestGame game = new();
        game.Network.Loss = 0.3;
        GameClient leader = game.Join("Ada");
        game.RunUntil(() => leader.Status == ClientStatus.Playing, 600).ShouldBeTrue();
        GameClient other = game.Join("Bob");
        game.RunUntil(() => other.Status == ClientStatus.Playing, 600).ShouldBeTrue();
        game.Run(60);
        other.Start();
        game.Run(120);
        game.Server.World.Match.Phase.ShouldBe(MatchPhase.Lobby);
        leader.Start();
        game.RunUntil(() => game.Server.World.Match.Phase == MatchPhase.Fight, 600).ShouldBeTrue();
        game.Server.World.Match.Round.ShouldBe(1);
        game.RunUntil(() => StateCodec<MatchState>.Read(other.Frames.Latest.Entities[World.MatchId].Values).Phase == MatchPhase.Fight, 120).ShouldBeTrue();
        other.Frames.Latest.Entities.Values.Count(record => record.Type == EntityType.Enemy).ShouldBe(game.Server.World.Enemies.Count);
    }

    /// <summary>One player strikes another across the network, and both are told.</summary>
    [Test]
    public void PlayersFightAcrossTheNetwork()
    {
        TestGame game = new();
        game.Network.Delay = 0.04;
        GameClient attacker = game.Join("Ada", tick => tick is > 200 and < 420 && tick % 20 < 2 ? PlayerInput.From(InputButtons.Attack, default) : default);
        GameClient victim = game.Join("Bob");
        game.Run(150);
        game.Server.World.Match.Phase = MatchPhase.Intro;
        game.Server.World.Match.PhaseEnd = int.MaxValue;
        game.Feud();
        Player struck = game.PlayerOf(victim);
        Player striker = game.PlayerOf(attacker);
        striker.State.Position = new Vector3(0, 0, -15);
        struck.State.Position = new Vector3(0, 0, -13.2f);
        List<GameEvent> told = [];

        for (int tick = 0; tick < 500; tick++)
        {
            game.Run(1);
            told.AddRange(victim.TakeEvents());
        }

        struck.State.Health.ShouldBeLessThan(Tuning.MaxHealth);
        victim.Prediction.ShouldNotBeNull().State.Health.ShouldBe(struck.State.Health);
        victim.Prediction.ShouldNotBeNull().State.Position.ShouldBe(struck.State.Position);
        attacker.Prediction.ShouldNotBeNull().State.Position.ShouldBe(striker.State.Position);
        told.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Source == attacker.PlayerId && happened.Target == victim.PlayerId);
        StateCodec<PlayerState>.Read(attacker.Frames.Latest.Entities[victim.PlayerId].Values).Health.ShouldBe(struck.State.Health);
    }

    /// <summary>A fight with everything in it stays small on the wire.</summary>
    [Test]
    public void AFullFightIsCheap()
    {
        TestGame game = new();
        List<GameClient> clients = [];
        Random random = new(2);

        for (int index = 0; index < Tuning.MaxPlayers; index++)
        {
            PlayerInput held = default;
            clients.Add(game.Join($"Player {index}", tick =>
            {
                if (tick % 7 == 0)
                {
                    held = PlayerInput.From((InputButtons)random.Next(32), new Vector3(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f) * 3, 0, random.Next(20) == 0 ? (CommandCode)random.Next(1, 7) : CommandCode.None);
                }

                return tick % 7 == 0 ? held : held.Repeated;
            }));
        }

        game.Run(120);
        clients[0].Start();
        game.RunUntil(() => game.Server.World.Match.Phase == MatchPhase.Fight, 600).ShouldBeTrue();
        long before = game.Network.Sent;
        int seconds = 20;
        game.Run(seconds * SimTime.TicksPerSecond);
        double perPlayer = (game.Network.Sent - before) / (double)seconds / Tuning.MaxPlayers / 1024;
        perPlayer.ShouldBeLessThan(24);
        game.Network.Longest.ShouldBeLessThanOrEqualTo(NetConfig.MaxDatagram);
        clients.ShouldAllBe(client => client.Status == ClientStatus.Playing);
    }

    /// <summary>A world too big for one datagram reaches a player who has nothing yet, in parts.</summary>
    [Test]
    public void ABigWorldArrivesInParts()
    {
        TestGame game = new();

        for (int index = 0; index < 150; index++)
        {
            game.Server.World.SpawnOrb(OrbKind.Health, new Vector3((index % 12) - 6, 1, 6 + (index / 12 * 0.7f)));
        }

        GameClient client = game.Join("Ada");
        game.Run(60);
        client.Frames.Latest.Entities.Values.Count(record => record.Type == EntityType.Orb).ShouldBe(150);
        game.Network.Longest.ShouldBeLessThanOrEqualTo(NetConfig.MaxDatagram);
    }

    /// <summary>A player who leaves is taken out at once, one who goes silent after a while, and a closing host tells everyone.</summary>
    [Test]
    public void EndingsAreNoticed()
    {
        TestGame game = new();
        GameClient leaver = game.Join("Ada");
        GameClient silent = game.Join("Bob");
        GameClient stayer = game.Join("Cyd");
        game.Run(90);
        game.Server.World.Players.Count.ShouldBe(3);
        leaver.Dispose();
        leaver.Status.ShouldBe(ClientStatus.Closed);
        game.Run(10);
        game.Server.World.Players.Count.ShouldBe(2);
        game.Server.World.Match.Leader.ShouldBe(silent.PlayerId);
        game.Stall(silent, SimTime.Ticks(NetConfig.TimeoutSeconds) + 20);
        game.Server.World.Players.Select(player => player.Id).ShouldBe([stayer.PlayerId]);
        game.Run(10);
        silent.Status.ShouldBe(ClientStatus.Closed);
        silent.CloseReason.ShouldContain("not heard from you");
        game.RunUntil(() => stayer.Roster.Count == 1, 120).ShouldBeTrue();
        game.Server.Close();
        game.Run(5);
        stayer.Status.ShouldBe(ClientStatus.Closed);
        stayer.CloseReason.ShouldBe("The host ended the match.");
    }

    /// <summary>A host that falls silent is given up after a while.</summary>
    [Test]
    public void ASilentHostIsGivenUp()
    {
        TestGame game = new();
        GameClient client = game.Join("Ada");
        game.Run(60);
        game.Network.Loss = 1;
        game.Run(SimTime.Ticks(NetConfig.TimeoutSeconds) - 60);
        client.Status.ShouldBe(ClientStatus.Playing);
        game.Run(90);
        client.Status.ShouldBe(ClientStatus.Closed);
        client.CloseReason.ShouldBe("The connection to the host was lost.");
    }

    /// <summary>A match that is full or of another version refuses, and nobody answers where there is no host.</summary>
    [Test]
    public void SomeAreRefused()
    {
        TestGame game = new();
        List<GameClient> clients = [.. Enumerable.Range(0, Tuning.MaxPlayers + 1).Select(index => game.Join($"Player {index}"))];
        game.Run(120);
        clients.Count(client => client.Status == ClientStatus.Playing).ShouldBe(Tuning.MaxPlayers);
        clients[^1].Status.ShouldBe(ClientStatus.Closed);
        clients[^1].CloseReason.ShouldContain("full");
        ITransport raw = game.Network.Open();
        raw.Send(game.Host, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version + 1, Name = "Old" } }.ToByteArray());
        game.Run(3);
        raw.TryReceive(out Datagram answer).ShouldBeTrue();
        ServerPacket.Parser.ParseFrom(answer.Data.Span).Refused.Reason.ShouldBe(RefusalReason.Version);
        GameClient lost = new(game.Network.Open(), new IPEndPoint(IPAddress.Loopback, 9), TestWorld.Content, new ScriptedInput(_ => default), "Lost", Appearance.Plain);

        for (int tick = 0; tick < SimTime.Ticks(NetConfig.TimeoutSeconds) + 10; tick++)
        {
            lost.Update(SimTime.Delta);
        }

        lost.Status.ShouldBe(ClientStatus.Closed);
        lost.CloseReason.ShouldContain("did not answer");
    }

    /// <summary>A player cannot join from an address it cannot be reached at, nor act on another's session.</summary>
    [Test]
    public void JoiningNeedsTheChallenge()
    {
        TestGame game = new();
        ITransport raw = game.Network.Open();
        raw.Send(game.Host, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = 12345, Name = "Guess" } }.ToByteArray());
        game.Run(3);
        raw.TryReceive(out Datagram first).ShouldBeTrue();
        ulong token = ServerPacket.Parser.ParseFrom(first.Data.Span).Challenge.Token;
        token.ShouldNotBe(0ul);
        game.Server.World.Players.ShouldBeEmpty();
        raw.Send(game.Host, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = token, Name = "Real" } }.ToByteArray());
        game.Run(3);
        raw.TryReceive(out Datagram second).ShouldBeTrue();
        ServerPacket accepted = ServerPacket.Parser.ParseFrom(second.Data.Span);
        accepted.Accepted.Player.ShouldBe((uint)World.FirstPlayerId);
        accepted.Session.ShouldNotBe(0u);
        raw.Send(game.Host, new ClientPacket { Session = accepted.Session + 2, Leave = new Leave() }.ToByteArray());
        game.Run(3);
        game.Server.World.Players.Count.ShouldBe(1);
        raw.Send(game.Host, new ClientPacket { Session = accepted.Session, Leave = new Leave() }.ToByteArray());
        game.Run(3);
        game.Server.World.Players.ShouldBeEmpty();
    }

    /// <summary>
    /// What a hero looks like is passed on to everyone as it came, whatever was sent for it: too many bytes are cut off, too few
    /// are filled up, and numbers beyond the end of a list are left to whoever shows the hero, who goes around it.
    /// </summary>
    [Test]
    public void ALookIsPassedOnAsItCame()
    {
        TestGame game = new();
        GameClient ada = game.Join("Ada");
        Appearance chosen = new Wardrobe().Shuffle(new Random(4));
        using GameClient cy = game.Connect("Cy", new ScriptedInput(_ => default), chosen);
        byte[] loud = [.. Enumerable.Repeat((byte)255, 300)];
        ITransport[] raws = [game.Network.Open(), game.Network.Open()];
        ByteString[] looks = [ByteString.CopyFrom(loud), ByteString.CopyFrom(7, 9)];

        for (int index = 0; index < raws.Length; index++)
        {
            raws[index].Send(game.Host, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Name = $"Raw {index}" } }.ToByteArray());
        }

        game.Run(3);

        for (int index = 0; index < raws.Length; index++)
        {
            raws[index].TryReceive(out Datagram challenge).ShouldBeTrue();
            ulong token = ServerPacket.Parser.ParseFrom(challenge.Data.Span).Challenge.Token;
            raws[index].Send(game.Host, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = token, Name = $"Raw {index}", Look = looks[index] } }.ToByteArray());
        }

        for (int tick = 0; tick < 90; tick++)
        {
            game.Run(1);
            cy.Update(SimTime.Delta);
        }

        Appearance cut = Appearance.Read(loud);
        cut.Bytes.Length.ShouldBe(Appearance.Size);
        Appearance filled = Appearance.Plain.With(LookPart.Body, 7).With(LookPart.Face, 9);
        game.Server.World.Players.Select(player => player.Look).ShouldBe([Appearance.Plain, chosen, cut, filled], ignoreOrder: true);
        ada.Roster.Values.Select(entry => entry.Look).ShouldBe([Appearance.Plain, chosen, cut, filled], ignoreOrder: true);
        cy.Roster.Values.ShouldContain(new RosterName("Raw 0", cut));
        cy.Roster.Values.ShouldContain(new RosterName("Raw 1", filled));
        cy.Roster[cy.PlayerId].ShouldBe(new RosterName("Cy", chosen));
    }

    /// <summary>Garbage on the wire is ignored by both ends.</summary>
    [Test]
    public void GarbageIsIgnored()
    {
        TestGame game = new();
        GameClient client = game.Join("Ada");
        game.Run(60);
        ITransport raw = game.Network.Open();
        Random random = new(9);

        for (int index = 0; index < 200; index++)
        {
            byte[] junk = new byte[random.Next(1, 300)];
            random.NextBytes(junk);
            raw.Send(game.Host, junk);
            raw.Send(new IPEndPoint(IPAddress.Loopback, game.Host.Port + 1), junk);
        }

        raw.Send(game.Host, new ClientPacket { Input = new InputBatch { FirstTick = uint.MaxValue, Buttons = { 1 }, MoveX = { 1 }, MoveZ = { 1 }, Target = { 1 }, Command = { 1 } } }.ToByteArray());
        game.Run(60);
        client.Status.ShouldBe(ClientStatus.Playing);
        game.Server.World.Players.Count.ShouldBe(1);
    }

    /// <summary>Whoever plays on the machine that hosts is let in first and leads, however early a friend knocked, who comes in right after.</summary>
    [Test]
    public void TheMatchIsLedByItsHost()
    {
        SimulatedNetwork network = new();
        SimulatedTransport door = (SimulatedTransport)network.Open();
        GameServer server = new(door, TestWorld.Content, new ServerOptions { IsPlayedHere = true });
        ITransport away = network.Open();
        IPEndPoint afar = new(IPAddress.Parse("192.168.7.31"), away.Port);
        Knock(0).ShouldBeNull();
        server.Peers.ShouldBeEmpty();

        GameClient own = new(network.Open(), new IPEndPoint(IPAddress.Loopback, door.Port), TestWorld.Content, new ScriptedInput(_ => default), "Ada", Appearance.Plain);

        for (int tick = 0; tick < 30; tick++)
        {
            Pass();
            own.Update(SimTime.Delta);
        }

        own.Status.ShouldBe(ClientStatus.Playing);
        server.World.Match.Leader.ShouldBe(own.PlayerId);
        ulong token = Knock(0).ShouldNotBeNull().Challenge.Token;
        Knock(token).ShouldNotBeNull().Accepted.ShouldNotBeNull();
        server.Peers.Count.ShouldBe(2);
        server.World.Match.Leader.ShouldBe(own.PlayerId);

        void Pass()
        {
            network.Advance(SimTime.Delta);
            server.Step();
        }

        ServerPacket? Knock(ulong token)
        {
            door.Deliver(new Datagram(afar, new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = token, Name = "Bo" } }.ToByteArray()));
            Pass();
            Pass();
            return away.TryReceive(out Datagram answer) ? ServerPacket.Parser.ParseFrom(answer.Data.Span) : null;
        }
    }

    /// <summary>A player whom the host has given up, or who plays with a host that was started anew, is told at once instead of playing on by themselves.</summary>
    [Test]
    public void WhoeverIsForgottenIsTold()
    {
        TestGame game = new();
        GameClient client = game.Join("Ada");
        game.Run(60);
        client.Status.ShouldBe(ClientStatus.Playing);
        game.Network.Loss = 1;
        game.Server.Close();
        game.Network.Loss = 0;
        game.Run(10);
        client.Status.ShouldBe(ClientStatus.Closed);
        client.CloseReason.ShouldBe("The host had not heard from you for too long.");
    }

    /// <summary>A machine on more than one network answers from whichever address it likes, and is joined all the same.</summary>
    [Test]
    public void AHostMayAnswerFromAnotherAddress()
    {
        TestGame game = new();
        using GameClient client = new(game.Network.Open(), new IPEndPoint(IPAddress.Parse("192.168.7.20"), game.Host.Port), TestWorld.Content, new ScriptedInput(_ => default), "Ada", Appearance.Plain);

        for (int tick = 0; tick < 60; tick++)
        {
            game.Run(1);
            client.Update(SimTime.Delta);
        }

        client.Status.ShouldBe(ClientStatus.Playing);
        game.Server.Peers.Count.ShouldBe(1);
    }

    /// <summary>Nobody keeps the host busy with a datagram longer than any client sends, or with more commands than fit into one.</summary>
    [Test]
    public void AFloodIsCutShort()
    {
        TestGame game = new();
        ITransport raw = game.Network.Open();
        Say(new ClientPacket { Discover = new Discover { Padding = ByteString.CopyFrom(new byte[NetConfig.MaxDatagram]) } }).ShouldBeNull();
        ulong token = Say(new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Name = "Ada" } }).ShouldNotBeNull().Challenge.Token;
        uint session = Say(new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = token, Name = "Ada" } }).ShouldNotBeNull().Session;
        InputBatch batch = new();
        batch.Commands.AddRange(Enumerable.Range(1, 40).Select(id => new ClientCommand { Id = (uint)id, Request = new Request { Kind = (uint)RequestKind.Team, Value = 1 } }));
        Say(new ClientPacket { Session = session, Input = batch });
        game.Server.Peers.ShouldHaveSingleItem().CommandAck.ShouldBe((uint)NetConfig.MaxCommands);

        ServerPacket? Say(ClientPacket packet)
        {
            raw.Send(game.Host, packet.ToByteArray());
            game.Run(2);
            return raw.TryReceive(out Datagram answer) ? ServerPacket.Parser.ParseFrom(answer.Data.Span) : null;
        }
    }

    /// <summary>A host tells whoever asks about its match, if the question is long enough not to be worth forging.</summary>
    [Test]
    public void AHostCanBeFound()
    {
        TestGame game = new();
        game.Join("Ada");
        game.Run(60);
        ITransport asking = game.Network.Open();
        asking.Send(game.Host, new ClientPacket { Discover = new Discover { Padding = ByteString.CopyFrom(new byte[8]) } }.ToByteArray());
        game.Run(3);
        asking.TryReceive(out _).ShouldBeFalse();
        LanBrowser browser = new(asking, [game.Host.Port], [IPAddress.Broadcast, IPAddress.Loopback]);
        browser.Update(0.1);
        game.Run(3);
        browser.Update(0.1);
        FoundGame found = browser.Games.ShouldHaveSingleItem();
        found.Name.ShouldBe("Test Match");
        found.Players.ShouldBe(1);
        found.Capacity.ShouldBe(Tuning.MaxPlayers);
        found.Round.ShouldBe(0);
        found.IsCompatible.ShouldBeTrue();
        browser.Update(5);
        browser.Games.ShouldBeEmpty();
    }

    /// <summary>A host on this machine answers from each of its addresses and is listed once, under one that others reach it at, and what is no answer is passed over.</summary>
    [Test]
    public void AHostThatAnswersTwiceIsListedOnce()
    {
        SimulatedNetwork network = new();
        SimulatedTransport asking = (SimulatedTransport)network.Open();
        byte[] answer = new ServerPacket { Info = new ServerInfo { Name = "Here", Players = 2, Capacity = 4, Round = 3, Version = NetConfig.Version } }.ToByteArray();
        byte[] other = new ServerPacket { Info = new ServerInfo { Name = "There", Players = 1, Capacity = 4, Version = NetConfig.Version + 1 } }.ToByteArray();
        IPEndPoint near = new(IPAddress.Loopback, 5000);
        IPEndPoint reachable = new(IPAddress.Parse("192.168.7.20"), 5000);
        IPEndPoint tunnel = new(IPAddress.Parse("10.2.0.2"), 5000);
        IPEndPoint elsewhere = new(IPAddress.Parse("192.168.7.31"), 5000);

        using LanBrowser first = new(asking, [5000], [], [reachable.Address, tunnel.Address]);
        asking.Deliver(new Datagram(near, answer));
        asking.Deliver(new Datagram(reachable, answer));
        asking.Deliver(new Datagram(elsewhere, other));
        asking.Deliver(new Datagram(elsewhere, new byte[] { 255, 255, 255 }));
        first.Update(0.1);
        first.Games.Select(game => (game.Address, game.Name)).ShouldBe([(reachable, "Here"), (elsewhere, "There")]);
        first.Games[0].Players.ShouldBe(2);
        first.Games[0].Round.ShouldBe(3);
        first.Games[0].IsCompatible.ShouldBeTrue();
        first.Games[1].IsCompatible.ShouldBeFalse();

        asking.Deliver(new Datagram(tunnel, answer));
        asking.Deliver(new Datagram(near, answer));
        first.Update(0.1);
        first.Games.Select(game => game.Address).ShouldBe([reachable, elsewhere]);
    }

    /// <summary>Everybody near is asked network by network, so that a VPN, which everything else goes out through, does not hide the ones at home. A line with nobody but its two ends has no address for everybody.</summary>
    [Test]
    public void EveryNetworkIsAsked()
    {
        Surroundings around = new();
        around.Asked.ShouldContain(IPAddress.Broadcast);
        around.Asked.ShouldContain(IPAddress.Loopback);
        around.Asked.ShouldBeUnique();
        around.Own.ShouldContain(IPAddress.Loopback);
        Of("192.168.7.20", "255.255.255.0").ShouldBe("192.168.7.255");
        Of("172.16.9.1", "255.255.240.0").ShouldBe("172.16.15.255");
        Of("10.2.0.2", "255.255.255.255").ShouldBeNull();
        Of("10.2.0.2", "255.255.255.254").ShouldBeNull();
        Of("10.2.0.2", "0.0.0.0").ShouldBeNull();

        string? Of(string address, string mask)
            => around.BroadcastOf(IPAddress.Parse(address), IPAddress.Parse(mask))?.ToString();
    }

    /// <summary>A question goes to every address on every port, and once for a port that is named twice.</summary>
    [Test]
    public void EveryPortIsAsked()
    {
        TestGame game = new();
        game.Join("Ada");
        using LanBrowser browser = new(game.Network.Open(), [game.Host.Port + 7, game.Host.Port, game.Host.Port], [IPAddress.Loopback]);
        long before = game.Network.Sent;
        browser.Update(0.1);
        int question = new ClientPacket { Discover = new Discover { Padding = ByteString.CopyFrom(new byte[64]) } }.CalculateSize();
        (game.Network.Sent - before).ShouldBe(question * 2);
        game.Run(3);
        browser.Update(0.1);
        browser.Games.ShouldHaveSingleItem().Name.ShouldBe("Test Match");
    }

    /// <summary>
    /// A game that was frozen for a while, without the time being counted, finds its clock far behind the host's and sets it anew
    /// instead of slowly making up for it.
    /// </summary>
    [Test]
    public void AClockThatIsFarOffIsSetAnew()
    {
        TestGame game = new();
        GameClient client = game.Join("Ada", tick => tick < 150 ? PlayerInput.From(InputButtons.None, Vector3.Right) : default);
        game.Run(120);
        ClientPrediction prediction = client.Prediction.ShouldNotBeNull();
        (prediction.Tick - game.Server.World.Tick).ShouldBeInRange(1, 12);

        for (int tick = 0; tick < 300; tick++)
        {
            game.Network.Advance(SimTime.Delta);
            game.Server.Step();
        }

        (game.Server.World.Tick - prediction.Tick).ShouldBeGreaterThan(250);
        game.Run(90);
        client.Status.ShouldBe(ClientStatus.Playing);
        (prediction.Tick - game.Server.World.Tick).ShouldBeInRange(1, 15);
        game.Run(120);
        prediction.State.Position.ShouldBe(game.PlayerOf(client).State.Position);
    }

    // Presses buttons, pushes directions and casts spells at random for a while, then lets go of everything.
    private Func<int, PlayerInput> Flail(int seed, int until, int since = 0)
    {
        Random random = new(seed);
        PlayerInput held = default;
        return tick =>
        {
            if (tick % 9 != 0)
            {
                return held.Repeated;
            }

            held = tick > until || tick < since
                ? default
                : PlayerInput.From((InputButtons)random.Next(32), new Vector3(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f) * 3, 0, random.Next(12) == 0 ? (CommandCode)random.Next(1, 7) : CommandCode.None);
            return held;
        };
    }
}
