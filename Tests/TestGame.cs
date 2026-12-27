namespace Markwardt.LingeringSky;

/// <summary>A host and its players on a simulated network, all advanced together.</summary>
internal sealed class TestGame
{
    /// <summary>Opens a match, or a story.</summary>
    /// <param name="journey">How far the story has come, or null for a match.</param>
    /// <param name="battle">The kind of battle the match begins with.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    public TestGame(JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        transport = Network.Open();
        Server = new GameServer(transport, TestWorld.Content, new ServerOptions { Name = "Test Match", Seed = 3, Journey = journey, Battle = battle, Gathers = gathers });
    }

    private readonly List<GameClient> clients = [];
    private readonly ITransport transport;
    private readonly Stopwatch pace = new();
    private readonly int mostAtOnce = 30;
    private int paced;

    /// <summary>The network.</summary>
    public SimulatedNetwork Network { get; } = new();

    /// <summary>The host.</summary>
    public GameServer Server { get; }

    /// <summary>Where the host is reached.</summary>
    public IPEndPoint Host => new(IPAddress.Loopback, transport.Port);

    /// <summary>Lets a player ask to join.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="script">The player's input by tick.</param>
    /// <returns>The player's client.</returns>
    public GameClient Join(string name, Func<int, PlayerInput>? script = null)
        => Join(name, new ScriptedInput(script ?? (_ => default)));

    /// <summary>Lets a player ask to join whose input comes from something that plays by itself.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="pilot">What plays.</param>
    /// <param name="hero">What the hero brings into a story, or null.</param>
    /// <param name="designs">Whether the player still has to make that hero.</param>
    /// <returns>The player's client.</returns>
    public GameClient Join(string name, IInputSource pilot, HeroRecord? hero = null, bool designs = false)
    {
        GameClient client = new(Network.Open(), Host, TestWorld.Content, pilot, name, Appearance.Plain.With(LookPart.Outfit, clients.Count), hero, designs);
        clients.Add(client);
        return client;
    }

    /// <summary>Makes the connection of a player whose own game updates it, as a screen does.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="input">What the player's input is taken from.</param>
    /// <param name="look">What the player's hero looks like, or null for the plainest one.</param>
    /// <param name="hero">What the player's hero brings to a story, or null for a new one.</param>
    /// <param name="designs">Whether the player still has to make that hero.</param>
    /// <returns>The player's client.</returns>
    public GameClient Connect(string name, IInputSource input, Appearance? look = null, HeroRecord? hero = null, bool designs = false)
        => new(Network.Open(), Host, TestWorld.Content, input, name, look ?? Appearance.Plain, hero, designs);

    /// <summary>Finds the player a client controls, as the host has it.</summary>
    /// <param name="client">The client.</param>
    /// <returns>The player.</returns>
    public Player PlayerOf(GameClient client)
        => Server.World.FindPlayer(client.PlayerId) ?? throw new InvalidOperationException("The client has no player.");

    /// <summary>Sets everyone who is there against everyone else, as a battle does in which everybody fights for themselves.</summary>
    public void Feud()
    {
        for (int index = 0; index < Server.World.Players.Count; index++)
        {
            Server.World.Players[index].State.Side = new Side(1, index + 1).Code;
        }
    }

    /// <summary>Lets time pass for everyone.</summary>
    /// <param name="ticks">The number of ticks.</param>
    public void Run(int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            Network.Advance(SimTime.Delta);
            Server.Step();

            foreach (GameClient client in clients)
            {
                client.Update(SimTime.Delta);
            }
        }
    }

    /// <summary>Lets as much time pass as really has since the last call, for a match that is shown while it runs.</summary>
    public void KeepPace()
    {
        pace.Start();
        int due = (int)(pace.Elapsed.TotalSeconds * SimTime.TicksPerSecond);
        Run(Math.Min(due - paced, mostAtOnce));
        paced = due;
    }

    /// <summary>Lets time pass while one player's game hangs, which then gets all of it in a single frame.</summary>
    /// <param name="stalled">The client that hangs.</param>
    /// <param name="ticks">The number of ticks.</param>
    public void Stall(GameClient stalled, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            Network.Advance(SimTime.Delta);
            Server.Step();

            foreach (GameClient client in clients.Where(client => client != stalled))
            {
                client.Update(SimTime.Delta);
            }
        }

        stalled.Update(ticks * SimTime.Delta);
    }

    /// <summary>Lets time pass until something is true.</summary>
    /// <param name="condition">What to wait for.</param>
    /// <param name="limit">The most ticks to wait.</param>
    /// <returns>Whether it became true in time.</returns>
    public bool RunUntil(Func<bool> condition, int limit = 3000)
    {
        for (int tick = 0; tick < limit && !condition(); tick++)
        {
            Run(1);
        }

        return condition();
    }
}
