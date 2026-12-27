namespace Markwardt.LingeringSky;

/// <summary>Finds matches by asking for them again and again, and lists those that answered lately.</summary>
/// <param name="transport">What the questions are sent with, which is closed along with the browser.</param>
/// <param name="port">The port hosts are asked on.</param>
/// <param name="asked">The addresses that are asked: the broadcast address reaches everyone on the local network.</param>
internal sealed class LanBrowser(ITransport transport, int port, IReadOnlyList<IPAddress> asked) : IDisposable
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

            foreach (IPAddress address in asked)
            {
                transport.Send(new IPEndPoint(address, port), question);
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
                FoundGame game = new(datagram.From, NetConfig.Clean(info.Name, NetConfig.MaxTitle), (int)info.Players, (int)info.Capacity, (int)info.Round, info.Version == NetConfig.Version, info.Beat == 0 ? null : (StoryBeat)(info.Beat - 1), (BattleKind)info.Battle, info.IsUnderway);

                // A host on this machine answers both the broadcast and the loopback question, and is listed once.
                foreach (IPEndPoint same in games.Keys.Where(known => known.Port == datagram.From.Port && known.Address.Equals(IPAddress.Loopback) != datagram.From.Address.Equals(IPAddress.Loopback) && games[known].Game.Name == game.Name).ToArray())
                {
                    if (IPAddress.IsLoopback(same.Address))
                    {
                        games.Remove(same);
                    }
                    else
                    {
                        return;
                    }
                }

                games[datagram.From] = (game, time);
            }
        }
        catch (InvalidProtocolBufferException)
        {
            // Something else lives on that port.
        }
    }
}
