namespace Markwardt.LingeringSky;

/// <summary>A matchmaker that looks for matches on this machine only, so that a test asks nothing of the network around it.</summary>
/// <param name="real">The matchmaker that does everything else.</param>
internal sealed class LocalMatchmaker(IMatchmaker real) : IMatchmaker
{
    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
        => real.Serve(title, port, seed, out problem, journey, battle, gathers);

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
        => real.Host(name, look, port, seed, out problem, journey, hero, battle, gathers);

    /// <inheritdoc />
    public MatchTicket Join(IPEndPoint host, string name, Appearance look, HeroRecord? hero = null, bool isStory = false, bool designs = false)
        => real.Join(host, name, look, hero, isStory, designs);

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => real.Connect(ticket, input);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
        => new(new UdpTransport(), [port], [IPAddress.Loopback]);

    /// <inheritdoc />
    public Task<(IPEndPoint? Host, string Problem)> Resolve(string address, CancellationToken cancellation = default)
        => real.Resolve(address, cancellation);
}
