namespace Markwardt.LingeringSky;

/// <summary>A player as the host knows it over the network.</summary>
/// <param name="address">Where the player is reached.</param>
/// <param name="session">The number that marks the packets of this connection.</param>
/// <param name="player">The player in the world.</param>
/// <param name="view">What the player is told.</param>
internal sealed class ServerPeer(IPEndPoint address, uint session, Player player, PeerView view)
{
    private readonly Dictionary<int, PlayerInput> inputs = [];
    private readonly Queue<GameEvent> events = new();
    private readonly int maxEvents = 512;

    /// <summary>Where the player is reached.</summary>
    public IPEndPoint Address => address;

    /// <summary>The number that marks the packets of this connection.</summary>
    public uint Session => session;

    /// <summary>The player in the world.</summary>
    public Player Player => player;

    /// <summary>What the player is told of the world.</summary>
    public PeerView View => view;

    /// <summary>Splits the snapshots that are too long for one datagram.</summary>
    public FragmentAssembler Fragments { get; } = new();

    /// <summary>The tick at which the player was last heard.</summary>
    public int HeardTick { get; set; }

    /// <summary>The tick of the newest snapshot the player has confirmed.</summary>
    public int SnapshotAck { get; set; }

    /// <summary>The version of the roster the player has confirmed.</summary>
    public uint RosterAck { get; set; }

    /// <summary>The newest command of the player that was carried out.</summary>
    public uint CommandAck { get; set; }

    /// <summary>The newest tick the player has sent an input for.</summary>
    public int NewestInput { get; private set; }

    /// <summary>The player's clock as it was last told.</summary>
    public uint Clock { get; set; }

    /// <summary>The tick at which that clock was told.</summary>
    public int ClockTick { get; set; }

    /// <summary>The events the player has not confirmed, oldest first.</summary>
    public IEnumerable<GameEvent> Events => events;

    /// <summary>Keeps inputs for the ticks they are meant for.</summary>
    /// <param name="firstTick">The tick of the first input.</param>
    /// <param name="batch">The inputs of that tick and those after it.</param>
    /// <param name="currentTick">The tick simulated last. Inputs for it and for earlier ticks come too late and are dropped.</param>
    public void AddInputs(int firstTick, IReadOnlyList<PlayerInput> batch, int currentTick)
    {
        for (int index = 0; index < batch.Count; index++)
        {
            int tick = firstTick + index;

            if (tick > currentTick + SimTime.TicksPerSecond)
            {
                continue;
            }

            NewestInput = Math.Max(NewestInput, tick);

            if (tick > currentTick)
            {
                inputs[tick] = batch[index];
            }
        }
    }

    /// <summary>Takes the input for a tick.</summary>
    /// <param name="tick">The tick.</param>
    /// <returns>The input, or what the player held last when none arrived in time.</returns>
    public PlayerInput TakeInput(int tick)
        => inputs.Remove(tick, out PlayerInput input) ? input : player.Input.Repeated;

    /// <summary>Queues events to be told to the player, as far as they concern them.</summary>
    /// <param name="happenings">The events.</param>
    public void AddEvents(IReadOnlyList<GameEvent> happenings)
    {
        foreach (GameEvent happening in happenings.Where(view.Concerns))
        {
            if (events.Count >= maxEvents)
            {
                events.Dequeue();
            }

            events.Enqueue(happening);
        }
    }

    /// <summary>Forgets the events the player has confirmed.</summary>
    /// <param name="id">The newest event the player has.</param>
    public void AcknowledgeEvents(int id)
    {
        while (events.TryPeek(out GameEvent? oldest) && oldest.Id <= id)
        {
            events.Dequeue();
        }
    }
}
