namespace Markwardt.LingeringSky;

/// <summary>The host of a match: it alone simulates the world, takes the inputs of the players and tells them what happens.</summary>
internal sealed class GameServer
{
    /// <summary>Makes a host.</summary>
    /// <param name="transport">What carries the datagrams.</param>
    /// <param name="content">The game content.</param>
    /// <param name="options">How the host is set up.</param>
    public GameServer(ITransport transport, IGameContent content, ServerOptions options)
    {
        this.transport = transport;
        this.options = options;
        isAwaiting = options.IsPlayedHere;
        World = new World(content, options.Seed, options.Journey, options.Gathers);
        World.Director.Prepare(options.Battle);
    }

    private readonly ITransport transport;
    private readonly ServerOptions options;
    private readonly JoinGate gate = new();
    private readonly SnapshotCodec snapshots = new();
    private readonly InputCodec inputs = new();
    private readonly EventCodec events = new();
    private readonly Dictionary<IPEndPoint, ServerPeer> peers = [];
    private readonly int eventsPerSnapshot = 48;
    private readonly int discoverPadding = 48;
    private uint rosterVersion = 1;
    private string rosterKey = "";
    private Roster roster = new();
    private bool isAwaiting;

    /// <summary>The world the host simulates.</summary>
    public World World { get; }

    /// <summary>The players connected.</summary>
    public IReadOnlyCollection<ServerPeer> Peers => peers.Values;

    /// <summary>Reads what arrived, advances the world by one tick and sends what is due.</summary>
    public void Step()
    {
        while (transport.TryReceive(out Datagram datagram))
        {
            Receive(datagram);
        }

        DropSilent();

        foreach (ServerPeer peer in peers.Values)
        {
            peer.Player.Input = peer.TakeInput(World.Tick + 1);
        }

        World.Step();
        IReadOnlyList<GameEvent> happenings = World.TakeEvents();

        foreach (ServerPeer peer in peers.Values)
        {
            peer.AddEvents(happenings);
        }

        if (World.Tick % NetConfig.SnapshotInterval == 0)
        {
            SendSnapshots();
        }
    }

    /// <summary>Tells every player that the match is over.</summary>
    public void Close()
    {
        for (int repeat = 0; repeat < 3; repeat++)
        {
            foreach (ServerPeer peer in peers.Values)
            {
                Send(peer.Address, new ServerPacket { Session = peer.Session, Closed = new Closed() });
            }
        }

        peers.Clear();
    }

    private void Receive(Datagram datagram)
    {
        ClientPacket packet;

        // No client sends anything as long, so nobody has to read it.
        if (datagram.Data.Length > NetConfig.MaxDatagram)
        {
            return;
        }

        try
        {
            packet = ClientPacket.Parser.ParseFrom(datagram.Data.Span);
        }
        catch (InvalidProtocolBufferException)
        {
            return;
        }

        ServerPeer? peer = peers.GetValueOrDefault(datagram.From);

        switch (packet.BodyCase)
        {
            case ClientPacket.BodyOneofCase.Join:
                Join(datagram.From, packet.Join, peer);
                break;

            case ClientPacket.BodyOneofCase.Input when peer is not null && packet.Session == peer.Session:
                TakeInput(peer, packet.Input);
                break;

            case ClientPacket.BodyOneofCase.Input:
                // Somebody who was given up, or who plays with a host that was here before this one, would otherwise only find out by waiting.
                Send(datagram.From, new ServerPacket { Session = packet.Session, Closed = new Closed { IsForgotten = true } });
                break;

            case ClientPacket.BodyOneofCase.Leave when peer is not null && packet.Session == peer.Session:
                Drop(peer);
                break;

            case ClientPacket.BodyOneofCase.Discover when packet.Discover.Padding.Length >= discoverPadding:
                Send(datagram.From, new ServerPacket
                {
                    Info = new ServerInfo
                    {
                        Version = NetConfig.Version,
                        Name = NetConfig.Clean(options.Name, NetConfig.MaxTitle),
                        Players = (uint)World.Players.Count,
                        Capacity = (uint)World.Capacity,
                        Round = (uint)World.Match.Round,
                        Beat = World.Story is null ? 0 : (uint)World.Story.State.Beat + 1,
                        Battle = (uint)World.Match.Kind,
                        IsUnderway = World.Story is { } story ? !story.State.IsGathering : World.Match.Phase != MatchPhase.Lobby
                    }
                });
                break;
        }
    }

    private void Join(IPEndPoint from, JoinRequest request, ServerPeer? peer)
    {
        // Whoever knocks too early knocks again.
        if (isAwaiting && !IPAddress.IsLoopback(from.Address))
        {
            return;
        }

        ulong token = gate.Issue(from);

        if (request.Version != NetConfig.Version)
        {
            Send(from, new ServerPacket { Refused = new JoinRefused { Reason = RefusalReason.Version } });
        }
        else if (request.Token != token)
        {
            Send(from, new ServerPacket { Challenge = new Challenge { Token = token } });
        }
        else if ((peer ?? Admit(from, request)) is { } admitted)
        {
            // The answer may have been lost, so a player who asks again is told again.
            Send(from, new ServerPacket { Session = admitted.Session, Accepted = new JoinAccepted { Player = (uint)admitted.Player.Id } });
        }
        else
        {
            Send(from, new ServerPacket { Refused = new JoinRefused { Reason = RefusalReason.Full } });
        }
    }

    private ServerPeer? Admit(IPEndPoint from, JoinRequest request)
    {
        string name = NetConfig.Clean(request.Name, NetConfig.MaxName);

        if (World.Add(name.Length == 0 ? "Wanderer" : name, Appearance.Read(request.Look.Span), HeroRecord.Read(request.Hero.Span), request.Designs) is not { } player)
        {
            return null;
        }

        ServerPeer peer = new(from, gate.NewSession(), player, new PeerView(World, player)) { HeardTick = World.Tick };
        peers.Add(from, peer);
        isAwaiting = false;
        return peer;
    }

    private void TakeInput(ServerPeer peer, InputBatch batch)
    {
        peer.HeardTick = World.Tick;
        peer.RosterAck = batch.RosterAck;
        peer.AcknowledgeEvents((int)batch.EventAck);

        // Packets can overtake each other, so only a newer acknowledgement counts.
        if (batch.SnapshotAck >= peer.SnapshotAck && batch.SnapshotAck <= World.Tick)
        {
            peer.SnapshotAck = (int)batch.SnapshotAck;
            peer.Clock = batch.Clock;
            peer.ClockTick = World.Tick;
        }

        peer.Player.State.Ping = (int)Math.Min(batch.Ping, 999);

        if (batch.FirstTick < int.MaxValue - 1000)
        {
            peer.AddInputs((int)batch.FirstTick, inputs.Decode(batch), World.Tick);
        }

        foreach (ClientCommand command in batch.Commands.Take(NetConfig.MaxCommands).OrderBy(command => command.Id))
        {
            if (command.Id == peer.CommandAck + 1)
            {
                peer.CommandAck = command.Id;

                if (command.BodyCase == ClientCommand.BodyOneofCase.Start && World.Story is null)
                {
                    World.Director.Start(peer.Player.Id);
                }
                else if (command.BodyCase == ClientCommand.BodyOneofCase.Look)
                {
                    World.Story?.Dress(peer.Player, Appearance.Read(command.Look.Span));
                }
                else if (command.BodyCase == ClientCommand.BodyOneofCase.Request)
                {
                    Obey(peer.Player, (RequestKind)command.Request.Kind, (int)Math.Min(command.Request.Value, int.MaxValue));
                }
            }
        }
    }

    private void Obey(Player player, RequestKind kind, int value)
    {
        if (World.Story is { } story)
        {
            story.Obey(player, kind, value);
        }
        else
        {
            World.Director.Obey(player, kind, value);
        }
    }

    private void DropSilent()
    {
        foreach (ServerPeer peer in peers.Values.Where(peer => World.Tick - peer.HeardTick > SimTime.Ticks(NetConfig.TimeoutSeconds)).ToArray())
        {
            Drop(peer);
        }
    }

    private void Drop(ServerPeer peer)
    {
        peers.Remove(peer.Address);
        World.Remove(peer.Player.Id);
    }

    private void SendSnapshots()
    {
        WorldFrame frame = World.Capture();
        UpdateRoster();

        foreach (ServerPeer peer in peers.Values)
        {
            Send(peer.Address, new ServerPacket { Session = peer.Session, Snapshot = BuildSnapshot(peer, peer.View.Tell(frame)) }, peer.Fragments);
        }
    }

    private Snapshot BuildSnapshot(ServerPeer peer, WorldFrame frame)
    {
        WorldFrame baseline = peer.View.Find(peer.SnapshotAck);
        Snapshot snapshot = new()
        {
            Tick = (uint)frame.Tick,
            BaselineAge = (uint)(baseline.Tick == 0 ? 0 : frame.Tick - baseline.Tick),
            InputLead = Math.Max(peer.NewestInput - frame.Tick, -SimTime.TicksPerSecond),
            CommandAck = peer.CommandAck,
            ClockEcho = peer.Clock,
            ClockAge = (uint)((World.Tick - peer.ClockTick) * 1000 / SimTime.TicksPerSecond),
            Roster = peer.RosterAck == rosterVersion ? null : roster
        };
        snapshots.Encode(snapshot, frame, baseline, peer.Player.Id);
        snapshot.Events.AddRange(peer.Events.Take(eventsPerSnapshot).Select(happening => events.Encode(happening, frame.Tick)));
        return snapshot;
    }

    private void UpdateRoster()
    {
        string key = string.Join('\n', World.Players.Select(player => $"{player.Id} {player.Look.Code} {player.Name}"));

        if (key == rosterKey)
        {
            return;
        }

        rosterKey = key;
        rosterVersion++;
        roster = new Roster { Version = rosterVersion };
        roster.Entries.AddRange(World.Players.Select(player => new RosterEntry { Id = (uint)player.Id, Name = player.Name, Look = ByteString.CopyFrom(player.Look.Bytes.Span) }));
    }

    private void Send(IPEndPoint to, ServerPacket packet, FragmentAssembler? fragments = null)
    {
        byte[] data = packet.ToByteArray();

        if (fragments is null || data.Length <= NetConfig.MaxDatagram)
        {
            transport.Send(to, data);
            return;
        }

        foreach (Fragment fragment in fragments.Split(data))
        {
            transport.Send(to, new ServerPacket { Session = packet.Session, Fragment = fragment }.ToByteArray());
        }
    }
}
