namespace Markwardt.LingeringSky;

/// <summary>A matchmaker whose only match is the one of a <see cref="TestGame" />, reached without a socket.</summary>
internal sealed class SimulatedMatchmaker : IMatchmaker
{
    /// <summary>The match everyone is sent to.</summary>
    public TestGame Game { get; set; } = new();

    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        problem = "A simulated match has no host of its own.";
        return null;
    }

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        problem = "";
        return Join(Game.Host, name, look, journey?.Hero ?? hero, journey is not null);
    }

    /// <inheritdoc />
    public MatchTicket Join(IPEndPoint host, string name, Appearance look, HeroRecord? hero = null, bool isStory = false, bool designs = false)
        => new(host, name, look, null, hero, isStory, designs);

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => Game.Connect(ticket.Name, input, ticket.Look, ticket.Hero, ticket.Designs);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
        => new(Game.Network.Open(), [port], [IPAddress.Loopback]);

    /// <inheritdoc />
    public Task<(IPEndPoint? Host, string Problem)> Resolve(string address, CancellationToken cancellation = default)
        => Task.FromResult<(IPEndPoint?, string)>((Game.Host, ""));
}
