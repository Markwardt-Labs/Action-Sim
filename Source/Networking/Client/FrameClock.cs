namespace Markwardt.LingeringSky;

/// <summary>Measures the real time between frames, which the engine's own frame delta hides when a frame runs long.</summary>
internal sealed class FrameClock
{
    private readonly double longest = 1;
    private ulong last;

    /// <summary>Takes the time since the last call.</summary>
    /// <returns>The seconds that passed, zero on the first call and never more than a second.</returns>
    public double Lap()
    {
        ulong now = Time.GetTicksUsec();
        double lap = last == 0 ? 0 : Math.Min((now - last) / 1e6, longest);
        last = now;
        return lap;
    }
}
