namespace Markwardt.LingeringSky;

/// <summary>A network that exists only in memory, with whatever delay and loss a test asks for.</summary>
internal sealed class SimulatedNetwork
{
    private readonly Random random = new(5);
    private readonly Dictionary<int, SimulatedTransport> transports = [];
    private readonly List<(double Time, IPEndPoint From, IPEndPoint To, byte[] Data)> travelling = [];
    private double time;
    private int lastPort = 1000;

    /// <summary>How long every datagram travels, in seconds.</summary>
    public double Delay { get; set; }

    /// <summary>How much longer a datagram may travel, in seconds.</summary>
    public double Jitter { get; set; }

    /// <summary>The share of datagrams that never arrive, from zero to one.</summary>
    public double Loss { get; set; }

    /// <summary>The longest datagram sent so far.</summary>
    public int Longest { get; private set; }

    /// <summary>All bytes sent so far.</summary>
    public long Sent { get; private set; }

    /// <summary>Opens an end of the network.</summary>
    /// <returns>The transport of that end.</returns>
    public ITransport Open()
    {
        SimulatedTransport transport = new(this, ++lastPort);
        transports.Add(transport.Port, transport);
        return transport;
    }

    /// <summary>Lets time pass and delivers what has arrived.</summary>
    /// <param name="delta">The seconds that pass.</param>
    public void Advance(double delta)
    {
        time += delta;

        foreach ((double Time, IPEndPoint From, IPEndPoint To, byte[] Data) item in travelling.Where(item => item.Time <= time).OrderBy(item => item.Time).ToArray())
        {
            travelling.Remove(item);
            transports.GetValueOrDefault(item.To.Port)?.Deliver(new Datagram(item.From, item.Data));
        }
    }

    /// <summary>Takes a datagram from one end and lets it travel to another, unless it is lost.</summary>
    /// <param name="from">The end it comes from.</param>
    /// <param name="to">The end it goes to.</param>
    /// <param name="data">What it holds.</param>
    public void Carry(IPEndPoint from, IPEndPoint to, ReadOnlySpan<byte> data)
    {
        Longest = Math.Max(Longest, data.Length);
        Sent += data.Length;

        // A bad network also delivers some datagrams twice.
        for (int copy = random.NextDouble() < Loss / 4 ? 2 : 1; copy > 0; copy--)
        {
            if (random.NextDouble() >= Loss)
            {
                travelling.Add((time + Delay + (random.NextDouble() * Jitter), from, to, data.ToArray()));
            }
        }
    }

    /// <summary>Closes an end of the network, which nothing reaches from then on.</summary>
    /// <param name="port">The port of that end.</param>
    public void Close(int port)
        => transports.Remove(port);
}
