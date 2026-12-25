namespace Markwardt.ActionSim;

/// <summary>A matchmaker whose only match is the one of a <see cref="TestGame" />, reached without a socket.</summary>
internal sealed class SimulatedMatchmaker : IMatchmaker
{
    /// <summary>The match everyone is sent to.</summary>
    public TestGame Game { get; set; } = new();

    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem)
    {
        problem = "A simulated match has no host of its own.";
        return null;
    }

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem)
        => Join("", name, look, out problem);

    /// <inheritdoc />
    public MatchTicket? Join(string address, string name, Appearance look, out string problem)
    {
        problem = "";
        return new MatchTicket(Game.Host, name, look, null);
    }

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => Game.Connect(ticket.Name, input, ticket.Look);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
        => new(Game.Network.Open(), port, [IPAddress.Loopback]);

    /// <inheritdoc />
    public IPEndPoint? Resolve(string address)
        => Game.Host;
}
