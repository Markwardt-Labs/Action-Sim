namespace Markwardt.LingeringSky;

/// <summary>One end of a simulated network.</summary>
/// <param name="network">The network.</param>
/// <param name="port">The port of this end.</param>
internal sealed class SimulatedTransport(SimulatedNetwork network, int port) : ITransport
{
    private readonly Queue<Datagram> received = new();

    /// <inheritdoc />
    public int Port => port;

    /// <inheritdoc />
    public void Send(IPEndPoint to, ReadOnlySpan<byte> data)
        => network.Carry(new IPEndPoint(IPAddress.Loopback, port), to, data);

    /// <inheritdoc />
    public bool TryReceive(out Datagram datagram)
        => received.TryDequeue(out datagram);

    /// <summary>Hands this end a datagram that has arrived.</summary>
    /// <param name="datagram">The datagram.</param>
    public void Deliver(Datagram datagram)
        => received.Enqueue(datagram);

    /// <inheritdoc />
    public void Dispose()
        => network.Close(port);
}
