namespace Markwardt.ActionSim;

/// <summary>Runs a host on a thread of its own, at its own steady pace, whatever the frame rate of the game that hosts it.</summary>
internal sealed class ServerRunner : IDisposable
{
    /// <summary>Starts the host.</summary>
    /// <param name="server">The host.</param>
    /// <param name="transport">What carries its datagrams, which is closed with it.</param>
    public ServerRunner(GameServer server, ITransport transport)
    {
        this.server = server;
        this.transport = transport;
        thread = new Thread(Run) { Name = "Game server", IsBackground = true, Priority = ThreadPriority.AboveNormal };
        thread.Start();
    }

    private readonly GameServer server;
    private readonly ITransport transport;
    private readonly Thread thread;
    private volatile bool stopping;

    /// <summary>The port the host listens on.</summary>
    public int Port => transport.Port;

    /// <summary>What ended the host, if anything went wrong.</summary>
    public Exception? Failure { get; private set; }

    /// <inheritdoc />
    public void Dispose()
    {
        stopping = true;
        thread.Join();
        transport.Dispose();
    }

    private void Run()
    {
        try
        {
            Stopwatch watch = Stopwatch.StartNew();
            long steps = 0;

            while (!stopping)
            {
                long due = (long)(watch.Elapsed.TotalSeconds * SimTime.TicksPerSecond);

                // After a long pause, such as a suspended machine, the lost time is skipped instead of played back in a rush.
                steps = Math.Max(steps, due - 30);

                if (steps < due)
                {
                    server.Step();
                    steps++;
                }
                else
                {
                    Thread.Sleep(1);
                }
            }

            server.Close();
        }
        catch (Exception exception)
        {
            Failure = exception;
        }
    }
}
