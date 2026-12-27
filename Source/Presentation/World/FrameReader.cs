namespace Markwardt.LingeringSky;

/// <summary>Reads frames into states and remembers the newest ones, since each is shown for several pictures.</summary>
internal sealed class FrameReader
{
    private readonly Dictionary<int, DecodedFrame> known = [];
    private readonly int kept = 90;

    /// <summary>Reads a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <returns>Its states.</returns>
    public DecodedFrame Read(WorldFrame frame)
    {
        if (!known.TryGetValue(frame.Tick, out DecodedFrame? decoded))
        {
            decoded = new DecodedFrame(frame);
            known[frame.Tick] = decoded;

            foreach (int old in known.Keys.Where(tick => tick < frame.Tick - kept || tick > frame.Tick).ToArray())
            {
                known.Remove(old);
            }
        }

        return decoded;
    }
}
