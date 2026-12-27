namespace Markwardt.LingeringSky;

/// <summary>Measures a connection.</summary>
internal sealed class NetStats
{
    private double window;
    private int received;
    private int sent;
    private int snapshots;
    private int firstTick;
    private int lastTick;

    /// <summary>The round trip to the host in milliseconds.</summary>
    public float Ping { get; private set; }

    /// <summary>Kilobytes received per second.</summary>
    public float DownRate { get; private set; }

    /// <summary>Kilobytes sent per second.</summary>
    public float UpRate { get; private set; }

    /// <summary>The share of snapshots that never arrived, from zero to one.</summary>
    public float Loss { get; private set; }

    /// <summary>Counts a datagram that arrived.</summary>
    /// <param name="bytes">Its length.</param>
    public void Receive(int bytes)
        => received += bytes;

    /// <summary>Counts a datagram that was sent.</summary>
    /// <param name="bytes">Its length.</param>
    public void Send(int bytes)
        => sent += bytes;

    /// <summary>Counts a snapshot that arrived.</summary>
    /// <param name="tick">Its tick.</param>
    public void Snapshot(int tick)
    {
        snapshots++;
        lastTick = tick;
    }

    /// <summary>Takes a measured round trip.</summary>
    /// <param name="milliseconds">How long it took.</param>
    public void RoundTrip(float milliseconds)
        => Ping = Ping == 0 ? milliseconds : Mathf.Lerp(Ping, milliseconds, 0.1f);

    /// <summary>Lets time pass and works out the rates once a second.</summary>
    /// <param name="delta">The seconds that passed.</param>
    public void Advance(double delta)
    {
        window += delta;

        if (window < 1)
        {
            return;
        }

        int expected = (lastTick - firstTick) / NetConfig.SnapshotInterval;
        DownRate = (float)(received / window / 1024);
        UpRate = (float)(sent / window / 1024);
        Loss = firstTick > 0 && expected > 0 ? Math.Clamp(1 - ((float)snapshots / expected), 0, 1) : 0;
        firstTick = lastTick;
        window = 0;
        received = sent = snapshots = 0;
    }
}
