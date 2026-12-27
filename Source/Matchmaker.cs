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
    /// <param name="address">Where the host is: an address or a name, with or without a port.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="problem">What went wrong, when there is no ticket.</param>
    /// <param name="hero">What the player's hero brings, or null for a new one.</param>
    /// <param name="isStory">Whether the story is expected there rather than a battle.</param>
    /// <param name="designs">Whether the player still has to make that hero, when the story there is under way already.</param>
    /// <returns>The ticket, or null when the address makes no sense.</returns>
    MatchTicket? Join(string address, string name, Appearance look, out string problem, HeroRecord? hero = null, bool isStory = false, bool designs = false);

    /// <summary>Opens the connection to the match a ticket is for.</summary>
    /// <param name="ticket">The ticket.</param>
    /// <param name="input">What the player's input is taken from.</param>
    /// <returns>The connection, which the caller disposes of.</returns>
    GameClient Connect(MatchTicket ticket, IInputSource input);

    /// <summary>Looks for the matches hosted on the local network and on this machine.</summary>
    /// <param name="port">The port hosts are asked on.</param>
    /// <returns>What finds the matches, which the caller disposes of.</returns>
    LanBrowser Browse(int port);

    /// <summary>Reads where a host is from what a player typed.</summary>
    /// <param name="address">An address or a name, with or without a port after a colon.</param>
    /// <returns>Where the host is, or null when the text makes no sense.</returns>
    IPEndPoint? Resolve(string address);
}

/// <inheritdoc cref="IMatchmaker" />
internal sealed class Matchmaker(IGameContent content) : IMatchmaker
{
    /// <inheritdoc />
    public ServerRunner? Serve(string title, int port, uint? seed, out string problem, JourneyRecord? journey = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        try
        {
            UdpTransport transport = new(port);
            ServerOptions options = new() { Name = NetConfig.Clean(title, NetConfig.MaxTitle), Seed = seed ?? (uint)RandomNumberGenerator.GetInt32(1, int.MaxValue), Journey = journey, Battle = battle, Gathers = gathers };
            problem = "";
            return new ServerRunner(new GameServer(transport, content, options), transport);
        }
        catch (SocketException exception)
        {
            problem = exception.SocketErrorCode == SocketError.AddressAlreadyInUse ? $"Port {port} is already in use. Is a match hosted on this machine already?" : $"Could not host on port {port}: {exception.Message}";
            return null;
        }
    }

    /// <inheritdoc />
    public MatchTicket? Host(string name, Appearance look, int port, uint? seed, out string problem, JourneyRecord? journey = null, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds, bool gathers = false)
    {
        string clean = Clean(name);
        return Serve($"{clean}'s {(journey is null ? "match" : "story")}", port, seed, out problem, journey, battle, gathers) is { } runner ? new MatchTicket(new IPEndPoint(IPAddress.Loopback, runner.Port), clean, look, runner, journey?.Hero ?? hero, journey is not null) : null;
    }

    /// <inheritdoc />
    public MatchTicket? Join(string address, string name, Appearance look, out string problem, HeroRecord? hero = null, bool isStory = false, bool designs = false)
    {
        IPEndPoint? host = Resolve(address);
        problem = host is null ? $"'{address.Trim()}' is not an address a match can be found at." : "";
        return host is null ? null : new MatchTicket(host, Clean(name), look, null, hero, isStory, designs);
    }

    /// <inheritdoc />
    public GameClient Connect(MatchTicket ticket, IInputSource input)
        => new(new UdpTransport(), ticket.Host, content, input, ticket.Name, ticket.Look, ticket.Hero, ticket.Designs);

    /// <inheritdoc />
    public LanBrowser Browse(int port)
        => new(new UdpTransport(), port, [IPAddress.Broadcast, IPAddress.Loopback]);

    /// <inheritdoc />
    public IPEndPoint? Resolve(string address)
    {
        string[] parts = address.Trim().Split(':');
        int port = NetConfig.DefaultPort;

        if (parts.Length > 2 || parts[0].Length == 0 || (parts.Length == 2 && (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out port) || port is < 1 or > 65535)))
        {
            return null;
        }

        if (IPAddress.TryParse(parts[0], out IPAddress? literal))
        {
            return literal.AddressFamily == AddressFamily.InterNetwork ? new IPEndPoint(literal, port) : null;
        }

        try
        {
            return Dns.GetHostAddresses(parts[0]).FirstOrDefault(found => found.AddressFamily == AddressFamily.InterNetwork) is { } found ? new IPEndPoint(found, port) : null;
        }
        catch (SocketException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private string Clean(string name)
    {
        string clean = NetConfig.Clean(name, NetConfig.MaxName);
        return clean.Length > 0 ? clean : "Warden";
    }
}
