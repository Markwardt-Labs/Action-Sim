namespace Markwardt.ActionSim;

/// <summary>A matchmaker that looks for matches on this machine only, so that a test asks nothing of the network around it.</summary>
/// <param name="real">The matchmaker that does everything else.</param>
internal sealed class LocalMatchmaker(IMatchmaker real) : IMatchmaker
{
    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null)
        => real.Serve(title, port, seed, out problem, journey);

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null)
        => real.Host(name, look, port, seed, out problem, journey);

    /// <inheritdoc />
    public MatchTicket? Join(string address, string name, Appearance look, out string problem, HeroRecord? hero = null)
        => real.Join(address, name, look, out problem, hero);

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => real.Connect(ticket, input);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
        => new(new UdpTransport(), port, [IPAddress.Loopback]);

    /// <inheritdoc />
    public IPEndPoint? Resolve(string address)
        => real.Resolve(address);
}
