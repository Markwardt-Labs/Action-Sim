namespace Markwardt.LingeringSky;

/// <summary>A player's end of a match: it sends inputs to the host, predicts its own player and keeps what the host tells of everything else.</summary>
internal sealed class GameClient(ITransport transport, IPEndPoint host, IGameContent content, IInputSource input, string name, Appearance look, HeroRecord? hero = null, bool designs = false) : IDisposable
{
    private readonly SnapshotCodec snapshots = new();
    private readonly InputCodec inputs = new();
    private readonly EventCodec events = new();
    private readonly FragmentAssembler fragments = new();
    private readonly ClientClock clock = new();
    private readonly BodyReader bodies = new(content);
    private readonly Queue<GameEvent> pending = new();
    private readonly List<ClientCommand> commands = [];
    private readonly Dictionary<int, RosterName> roster = [];
    private readonly int maxStepsPerUpdate = 64;
    private readonly double stallSeconds = 0.1;
    private readonly double knockSeconds = 0.3;
    private double time;
    private double usualDelta;
    private double staleTime;
    private double heardTime;
    private double joinTime = double.NegativeInfinity;
    private double joinDelay;
    private ulong token;
    private uint session;
    private uint rosterVersion;
    private uint nextCommand;
    private int lastEvent;
    private int sentTick;
    private int arrivedTick;
    private bool isStalled;
    private IPEndPoint place = host;

    /// <summary>How far the connection has come.</summary>
    public ClientStatus Status { get; private set; } = ClientStatus.Connecting;

    /// <summary>Why the connection is over, once it is.</summary>
    public string CloseReason { get; private set; } = "";

    /// <summary>The entity this player controls, once let in.</summary>
    public int PlayerId { get; private set; }

    /// <summary>The prediction of this player, once the host has told of it.</summary>
    public ClientPrediction? Prediction { get; private set; }

    /// <summary>What the host has told of the world.</summary>
    public FrameBuffer Frames { get; } = new();

    /// <summary>Which moment of the host's past is shown.</summary>
    public ServerTimeline Timeline { get; } = new();

    /// <summary>The measurements of the connection.</summary>
    public NetStats Stats { get; } = new();

    /// <summary>The players in the match, by entity.</summary>
    public IReadOnlyDictionary<int, RosterName> Roster => roster;

    /// <summary>The moment this player is shown at, in ticks, between the two newest predicted ticks.</summary>
    public double PredictedTick => Prediction is null ? 0 : Prediction.Tick - 1 + clock.Fraction;

    /// <summary>Reads what arrived, predicts the ticks that are due and sends their inputs.</summary>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(double delta)
    {
        if (Status == ClientStatus.Closed)
        {
            return;
        }

        time += delta;

        // While a frame takes far longer than usual the host runs out of input, and says so in reports that are about a wait that is over.
        isStalled = delta > Math.Max(stallSeconds, usualDelta * 4);

        if (isStalled)
        {
            staleTime = time;
        }

        usualDelta += (Math.Min(delta, 1) - usualDelta) * 0.1;

        while (Status != ClientStatus.Closed && transport.TryReceive(out Datagram datagram))
        {
            if (Status == ClientStatus.Connecting && token == 0 && IsAnswer(datagram))
            {
                place = datagram.From;
            }

            if (datagram.From.Equals(place))
            {
                Receive(datagram.Data);
            }
        }

        Stats.Advance(delta);

        if (Status == ClientStatus.Connecting)
        {
            Knock();
        }
        else if (Status == ClientStatus.Playing)
        {
            Play(delta);
        }
    }

    /// <summary>Takes the events that are due to be shown.</summary>
    /// <returns>The events about this player as soon as they are known, and the others once the moment shown has reached them.</returns>
    public IReadOnlyList<GameEvent> TakeEvents()
    {
        List<GameEvent> due = [];
        int count = pending.Count;

        for (int index = 0; index < count; index++)
        {
            GameEvent happening = pending.Dequeue();

            if (happening.Source == PlayerId || happening.Target == PlayerId || happening.Tick <= Timeline.RenderTick)
            {
                due.Add(happening);
            }
            else
            {
                pending.Enqueue(happening);
            }
        }

        return due;
    }

    /// <summary>Asks the host to start the match, or to return to the lobby after one. The host only obeys the leader.</summary>
    public void Start()
        => commands.Add(new ClientCommand { Id = ++nextCommand, Start = new StartMatch() });

    /// <summary>Tells the host what the own hero is to look like, which it only listens to while the player makes that hero.</summary>
    /// <param name="wanted">The look.</param>
    public void Dress(Appearance wanted)
        => commands.Add(new ClientCommand { Id = ++nextCommand, Look = ByteString.CopyFrom(wanted.Bytes.Span) });

    /// <summary>Asks the host for something besides fighting.</summary>
    /// <param name="kind">What.</param>
    /// <param name="value">A number whose meaning depends on that.</param>
    public void Ask(RequestKind kind, int value)
        => commands.Add(new ClientCommand { Id = ++nextCommand, Request = new Request { Kind = (uint)kind, Value = (uint)value } });

    /// <inheritdoc />
    public void Dispose()
    {
        if (Status == ClientStatus.Playing)
        {
            for (int repeat = 0; repeat < 3; repeat++)
            {
                Send(new ClientPacket { Session = session, Leave = new Leave() });
            }
        }

        Close("Left the match.");
        transport.Dispose();
    }

    private void Knock()
    {
        if (time > NetConfig.TimeoutSeconds)
        {
            Close("The host did not answer.");
        }
        else if (time - joinTime >= knockSeconds)
        {
            joinTime = time;
            Send(new ClientPacket { Join = new JoinRequest { Version = NetConfig.Version, Token = token, Name = name, Look = ByteString.CopyFrom(look.Bytes.Span), Hero = ByteString.CopyFrom((hero ?? new HeroRecord()).Bytes.Span), Designs = designs } });
        }
    }

    private void Play(double delta)
    {
        if (time - heardTime > NetConfig.TimeoutSeconds)
        {
            Close("The connection to the host was lost.");
            return;
        }

        Timeline.Advance(time);

        if (Prediction is not { } prediction)
        {
            // The host tells of the world as soon as it hears anything, so this only keeps it from giving up.
            SendInput(0, []);
            return;
        }

        clock.Advance(delta);
        prediction.Settle((float)delta);

        // A snapshot read without delay tells the host's time well enough to see a clock that is far off.
        if (arrivedTick > 0 && !isStalled && clock.Anchor(arrivedTick + (Stats.Ping / 1000 * SimTime.TicksPerSecond) + 1))
        {
            staleTime = time;
        }

        arrivedTick = 0;

        // The oldest ticks of a long frame reach the host after it has played them with the input it had. They repeat that input here as well: a new one would only be corrected, and a button pressed meanwhile would be spent on a tick that is over.
        int late = clock.Tick - prediction.Tick - clock.Stock;

        for (int steps = 0; prediction.Tick < clock.Tick && steps < maxStepsPerUpdate; steps++)
        {
            prediction.Step(steps < late ? prediction.Last.Repeated : input.Sample());
        }

        if (prediction.Tick - sentTick >= NetConfig.InputInterval)
        {
            sentTick = prediction.Tick;
            (int firstTick, IReadOnlyList<PlayerInput> recent) = prediction.Unconfirmed(NetConfig.MaxInputs);
            SendInput(firstTick, recent);
        }
    }

    private void SendInput(int firstTick, IReadOnlyList<PlayerInput> recent)
    {
        InputBatch batch = new()
        {
            SnapshotAck = (uint)Frames.Latest.Tick,
            EventAck = (uint)lastEvent,
            RosterAck = rosterVersion,
            Clock = (uint)(time * 1000),
            Ping = (uint)Math.Clamp(MathF.Round(Stats.Ping), 0, 999)
        };
        inputs.Encode(batch, firstTick, recent);
        batch.Commands.AddRange(commands.Take(NetConfig.MaxCommands));
        Send(new ClientPacket { Session = session, Input = batch });
    }

    // A machine on more than one network may answer from another of its addresses than the one it was asked at, and is talked to there from then on.
    private bool IsAnswer(Datagram datagram)
    {
        if (datagram.From.Equals(place) || datagram.From.Port != place.Port)
        {
            return false;
        }

        try
        {
            return ServerPacket.Parser.ParseFrom(datagram.Data.Span).BodyCase is ServerPacket.BodyOneofCase.Challenge or ServerPacket.BodyOneofCase.Refused;
        }
        catch (InvalidProtocolBufferException)
        {
            return false;
        }
    }

    private void Receive(ReadOnlyMemory<byte> data)
    {
        Stats.Receive(data.Length);

        try
        {
            Handle(ServerPacket.Parser.ParseFrom(data.Span));
        }
        catch (InvalidProtocolBufferException)
        {
            // Not from a host of this game.
        }
    }

    private void Handle(ServerPacket packet)
    {
        if (Status == ClientStatus.Connecting)
        {
            HandleAnswer(packet);
        }
        else if (Status == ClientStatus.Playing && packet.Session == session)
        {
            heardTime = time;

            switch (packet.BodyCase)
            {
                case ServerPacket.BodyOneofCase.Snapshot:
                    TakeSnapshot(packet.Snapshot);
                    break;

                case ServerPacket.BodyOneofCase.Fragment when fragments.Join(packet.Fragment) is { } whole:
                    ServerPacket joined = ServerPacket.Parser.ParseFrom(whole.Span);

                    if (joined.BodyCase == ServerPacket.BodyOneofCase.Snapshot)
                    {
                        TakeSnapshot(joined.Snapshot);
                    }

                    break;

                case ServerPacket.BodyOneofCase.Closed:
                    Close(packet.Closed.IsForgotten ? "The host had not heard from you for too long." : "The host ended the match.");
                    break;
            }
        }
    }

    private void HandleAnswer(ServerPacket packet)
    {
        switch (packet.BodyCase)
        {
            case ServerPacket.BodyOneofCase.Challenge:
                token = packet.Challenge.Token;
                joinTime = double.NegativeInfinity;
                break;

            case ServerPacket.BodyOneofCase.Accepted:
                session = packet.Session;
                PlayerId = (int)packet.Accepted.Player;
                Status = ClientStatus.Playing;
                heardTime = time;
                joinDelay = time - joinTime;
                break;

            case ServerPacket.BodyOneofCase.Refused:
                Close(packet.Refused.Reason switch
                {
                    RefusalReason.Version => "The host runs a different version of the game.",
                    RefusalReason.Full => "The match is full.",
                    _ => "The host refused."
                });
                break;
        }
    }

    private void TakeSnapshot(Snapshot snapshot)
    {
        if (snapshot.Tick <= Frames.Latest.Tick)
        {
            return;
        }

        WorldFrame? baseline = snapshot.BaselineAge == 0 ? WorldFrame.Empty : Frames.Find((int)(snapshot.Tick - snapshot.BaselineAge));

        if (baseline is null || snapshots.Decode(snapshot, baseline) is not { } frame)
        {
            return;
        }

        Frames.Add(frame);
        arrivedTick = frame.Tick;
        Timeline.Arrive(frame.Tick, time);
        Stats.Snapshot(frame.Tick);
        commands.RemoveAll(command => command.Id <= snapshot.CommandAck);

        if (snapshot.ClockEcho > 0)
        {
            Stats.RoundTrip(MathF.Max(0, (float)(time * 1000) - snapshot.ClockEcho - snapshot.ClockAge));
        }

        TakeRoster(snapshot.Roster);

        foreach (EventMessage message in snapshot.Events)
        {
            if (message.Id > lastEvent)
            {
                lastEvent = (int)message.Id;
                pending.Enqueue(events.Decode(message, frame.Tick));
            }
        }

        if (frame.Entities.TryGetValue(PlayerId, out EntityRecord? own) && own.Type == EntityType.Player)
        {
            Correct(frame, own, snapshot);
        }
    }

    private void TakeRoster(Roster? names)
    {
        if (names is null)
        {
            return;
        }

        rosterVersion = names.Version;
        roster.Clear();

        foreach (RosterEntry entry in names.Entries)
        {
            roster[(int)entry.Id] = new RosterName(NetConfig.Clean(entry.Name, NetConfig.MaxName), Appearance.Read(entry.Look.Span));
        }
    }

    private void Correct(WorldFrame frame, EntityRecord own, Snapshot snapshot)
    {
        WorldFrame before = Frames.Around(frame.Tick - 0.5).From;

        if (Prediction is null)
        {
            Prediction = new ClientPrediction(new PlayerMotor(content));
            clock.Reset(frame.Tick + (int)(joinDelay * SimTime.TicksPerSecond) + 4);
            staleTime = time;
        }
        else if (snapshot.ClockEcho >= (uint)(staleTime * 1000))
        {
            clock.Steer(snapshot.InputLead);
        }

        Prediction.Reconcile(frame.Tick, own.Values, bodies.Read(frame, before, PlayerId));
    }

    private void Close(string reason)
    {
        if (Status != ClientStatus.Closed)
        {
            Status = ClientStatus.Closed;
            CloseReason = reason;
        }
    }

    private void Send(ClientPacket packet)
    {
        byte[] data = packet.ToByteArray();
        Stats.Send(data.Length);
        transport.Send(place, data);
    }
}
