namespace Markwardt.LingeringSky;

/// <summary>Decides which moment of the host's past a client shows, so that there are always two snapshots to blend between.</summary>
internal sealed class ServerTimeline
{
    private double offset;
    private double jitter = 0.5;
    private double shown;
    private bool isStarted;

    /// <summary>The moment shown, in ticks.</summary>
    public double RenderTick => shown;

    /// <summary>How many ticks behind the newest snapshot the moment shown is. It grows with an unsteady connection.</summary>
    public double Delay => Math.Clamp(NetConfig.SnapshotInterval + 1.5 + (jitter * 3), 4, 14);

    /// <summary>Takes note of a snapshot that arrived.</summary>
    /// <param name="tick">Its tick.</param>
    /// <param name="time">The client's time when it arrived, in seconds.</param>
    public void Arrive(int tick, double time)
    {
        double measured = tick - (time * SimTime.TicksPerSecond);

        if (!isStarted || Math.Abs(measured - offset) > 45)
        {
            offset = measured;
            shown = tick - Delay;
            isStarted = true;
        }

        jitter += (Math.Abs(measured - offset) - jitter) * 0.05;
        offset += (measured - offset) * 0.08;
    }

    /// <summary>Moves the moment shown along with time. It never goes backward.</summary>
    /// <param name="time">The client's time, in seconds.</param>
    public void Advance(double time)
        => shown = Math.Max(shown, (time * SimTime.TicksPerSecond) + offset - Delay);
}
