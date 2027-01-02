namespace Markwardt.LingeringSky;

/// <summary>Starts hosts, finds those of others and connects to them. Every socket of the game is opened here.</summary>
internal interface IMatchmaker
{
    /// <summary>Starts a host on this machine.</summary>
    /// <param name="title">The name the match is found under.</param>
    /// <param name="port">The port to listen on.</param>
    /// <param name="seed">The seed of the match, or null for a random one.</param>
    /// <param name="problem">What went wrong, when nothing was started.</param>
    /// <param name="journey">How far the story has come, or null to host a match.</param>
    /// <param name="battle">The kind of battle a match is set up for at first.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    /// <returns>The host, or null when it could not be started.</returns>
    ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false);

    /// <summary>Starts a host on this machine and gets a ticket to play in its match.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="port">The port to listen on.</param>
    /// <param name="seed">The seed of the match, or null for a random one.</param>
    /// <param name="problem">What went wrong, when there is no ticket.</param>
    /// <param name="journey">How far the story has come, or null to host a match.</param>
    /// <param name="hero">What the player's hero brings to a match, or null for a new one. To the story it brings what the journey holds.</param>
    /// <param name="battle">The kind of battle a match is set up for at first.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    /// <returns>The ticket, or null when the host could not be started.</returns>
    MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds, bool gathers = false);

    /// <summary>Gets a ticket to play in someone else's match.</summary>
    /// <param name="host">Where the host is.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="hero">What the player's hero brings, or null for a new one.</param>
    /// <param name="isStory">Whether the story is expected there rather than a battle.</param>
    /// <param name="designs">Whether the player still has to make that hero, when the story there is under way already.</param>
    /// <returns>The ticket.</returns>
    MatchTicket Join(IPEndPoint host, string name, Appearance look, HeroRecord? hero = null, bool isStory = false, bool designs = false);

    /// <summary>Opens the connection to the match a ticket is for.</summary>
    /// <param name="ticket">The ticket.</param>
    /// <param name="input">What the player's input is taken from.</param>
    /// <returns>The connection, which the caller disposes of.</returns>
    GameClient Connect(MatchTicket ticket, IInputSource input);

    /// <summary>Looks for the matches hosted on the networks around and on this machine.</summary>
    /// <param name="port">The port hosts are asked on, besides the one a match is hosted on unless its host chose another.</param>
    /// <returns>What finds the matches, which the caller disposes of.</returns>
    LanBrowser Browse(int port);

    /// <summary>Reads where a host is from what a player typed. A name has to be looked up, which can take seconds.</summary>
    /// <param name="address">An address or a name, with or without a port after a colon.</param>
    /// <param name="cancellation">Ends the wait.</param>
    /// <returns>Where the host is, or null and what went wrong.</returns>
    Task<(IPEndPoint? Host, string Problem)> Resolve(string address, CancellationToken cancellation = default);
}

/// <inheritdoc cref="IMatchmaker" />
internal sealed class Matchmaker(IGameContent content) : IMatchmaker
{
    private readonly TimeSpan patience = TimeSpan.FromSeconds(8);

    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
        => Open(title, port, seed, out problem, journey, battle, gathers, false);

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        string clean = Clean(name);
        return Open($"{clean}'s {(journey is null ? "match" : "story")}", port, seed, out problem, journey, battle, gathers, true) is { } runner ? new MatchTicket(new IPEndPoint(IPAddress.Loopback, runner.Port), clean, look, runner, journey?.Hero ?? hero, journey is not null) : null;
    }

    /// <inheritdoc />
    public MatchTicket Join(IPEndPoint host, string name, Appearance look, HeroRecord? hero = null, bool isStory = false, bool designs = false)
        => new(host, Clean(name), look, null, hero, isStory, designs);

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => new(new UdpTransport(), ticket.Host, content, input, ticket.Name, ticket.Look, ticket.Hero, ticket.Designs);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
    {
        Surroundings around = new();
        return new LanBrowser(new UdpTransport(), [port, NetConfig.DefaultPort, .. NetConfig.SparePorts], around.Asked, around.Own);
    }

    /// <inheritdoc />
    public async Task<(IPEndPoint? Host, string Problem)> Resolve(string address, CancellationToken cancellation = default)
    {
        string[] parts = address.Trim().Split(':');
        int port = NetConfig.DefaultPort;
        IPAddress? literal = null;

        if (parts.Length > 2 || parts[0].Length == 0 || (parts.Length == 2 && (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out port) || port is < 1 or > 65535)) || (IPAddress.TryParse(parts[0], out literal) && literal.AddressFamily != AddressFamily.InterNetwork))
        {
            return (null, $"'{address.Trim()}' is not an address a match can be found at.");
        }

        if (literal is not null)
        {
            return (new IPEndPoint(literal, port), "");
        }

        try
        {
            IPAddress[] found = await Dns.GetHostAddressesAsync(parts[0], AddressFamily.InterNetwork, cancellation).WaitAsync(patience, cancellation);
            return found.Length > 0 ? (new IPEndPoint(found[0], port), "") : (null, Unknown(parts[0]));
        }
        catch (Exception exception) when (exception is SocketException or ArgumentException or TimeoutException)
        {
            return (null, Unknown(parts[0]));
        }
    }

    private string Unknown(string name)
        => $"Nothing was found under the name '{name}'.";

    private ServerRunner? Open(string title, int port, uint? seed, out string problem, JourneyRecord? journey, BattleKind battle, bool gathers, bool isPlayedHere)
    {
        if (port is < 0 or > 65535)
        {
            problem = $"There is no port {port}. The highest is 65535.";
            return null;
        }

        try
        {
            UdpTransport transport = new(port);
            ServerOptions options = new() { Name = NetConfig.Clean(title, NetConfig.MaxTitle), Seed = seed ?? (uint)RandomNumberGenerator.GetInt32(1, int.MaxValue), Journey = journey, Battle = battle, Gathers = gathers, IsPlayedHere = isPlayedHere };
            problem = "";
            return new ServerRunner(new GameServer(transport, content, options), transport);
        }
        catch (SocketException exception)
        {
            problem = exception.SocketErrorCode == SocketError.AddressAlreadyInUse ? $"Port {port} is already in use. Is a match hosted on this machine already?" : $"Could not host on port {port}: {exception.Message}";
            return null;
        }
    }

    private string Clean(string name)
    {
        string clean = NetConfig.Clean(name, NetConfig.MaxName);
        return clean.Length > 0 ? clean : "Warden";
    }
}
