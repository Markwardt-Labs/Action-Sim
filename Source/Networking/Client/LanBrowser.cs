namespace Markwardt.LingeringSky;

/// <summary>Finds matches by asking for them again and again, and lists those that answered lately.</summary>
/// <param name="transport">What the questions are sent with, which is closed along with the browser.</param>
/// <param name="ports">The ports hosts are asked on.</param>
/// <param name="asked">The addresses that are asked: a broadcast address reaches everyone on a local network.</param>
/// <param name="own">The addresses of this machine besides the loopback, or null when none is known.</param>
internal sealed class LanBrowser(ITransport transport, IReadOnlyList<int> ports, IReadOnlyList<IPAddress> asked, IReadOnlyList<IPAddress>? own = null) : IDisposable
{
    private readonly Dictionary<IPEndPoint, (FoundGame Game, double Time)> games = [];
    private readonly double askSeconds = 1;
    private readonly double forgetSeconds = 3.5;
    private double time;
    private double askTime = double.NegativeInfinity;

    /// <summary>The matches that answered lately, as the last update left them.</summary>
    public IReadOnlyList<FoundGame> Games { get; private set; } = [];

    /// <summary>Asks again when it is time, and reads the answers.</summary>
    /// <param name="delta">The seconds that passed.</param>
    public void Update(double delta)
    {
        time += delta;

        if (time - askTime >= askSeconds)
        {
            askTime = time;
            byte[] question = new ClientPacket { Discover = new Discover { Padding = ByteString.CopyFrom(new byte[64]) } }.ToByteArray();

            foreach (IPEndPoint host in asked.SelectMany(address => ports.Distinct().Select(port => new IPEndPoint(address, port))))
            {
                transport.Send(host, question);
            }
        }

        while (transport.TryReceive(out Datagram datagram))
        {
            TakeAnswer(datagram);
        }

        foreach (IPEndPoint silent in games.Where(entry => time - entry.Value.Time > forgetSeconds).Select(entry => entry.Key).ToArray())
        {
            games.Remove(silent);
        }

        Games = [.. games.Values.Select(entry => entry.Game).OrderBy(game => game.Name).ThenBy(game => game.Address.ToString())];
    }

    /// <inheritdoc />
    public void Dispose()
        => transport.Dispose();

    private void TakeAnswer(Datagram datagram)
    {
        try
        {
            if (ServerPacket.Parser.ParseFrom(datagram.Data.Span).Info is { } info)
            {
                // A host on this machine answers from every address it was asked at, and is listed once, under one that others can reach it at if there is any.
                bool isHere = IPAddress.IsLoopback(datagram.From.Address) || own?.Contains(datagram.From.Address) == true;
                IPEndPoint key = isHere ? new IPEndPoint(IPAddress.Loopback, datagram.From.Port) : datagram.From;
                IPEndPoint address = games.TryGetValue(key, out (FoundGame Game, double Time) known) && !IPAddress.IsLoopback(known.Game.Address.Address) ? known.Game.Address : datagram.From;
                FoundGame game = new(address, NetConfig.Clean(info.Name, NetConfig.MaxTitle), (int)info.Players, (int)info.Capacity, (int)info.Round, info.Version == NetConfig.Version, info.Beat == 0 ? null : (StoryBeat)(info.Beat - 1), (BattleKind)info.Battle, info.IsUnderway);
                games[key] = (game, time);
            }
        }
        catch (InvalidProtocolBufferException)
        {
            // Something else lives on that port.
        }
    }
}
