namespace Markwardt.LingeringSky;

/// <summary>A measure that changes along a body, given at a few places and rounded between them.</summary>
/// <param name="keys">The places and the measure at each, in rising order of place.</param>
internal sealed class Profile(params (float At, float Value)[] keys)
{
    /// <summary>The places the measure was given at.</summary>
    public IEnumerable<float> Places => keys.Select(key => key.At);

    /// <summary>Gets the measure at a place.</summary>
    /// <param name="at">The place, which is held to the first and the last one given.</param>
    public float this[float at]
    {
        get
        {
            if (at <= keys[0].At)
            {
                return keys[0].Value;
            }

            if (at >= keys[^1].At)
            {
                return keys[^1].Value;
            }

            int next = 1;

            while (keys[next].At < at)
            {
                next++;
            }

            (float from, float low) = keys[next - 1];
            (float to, float high) = keys[next];
            float span = to - from;
            float share = (at - from) / span;
            float square = share * share;
            float cube = square * share;
            float leaving = Slope(Math.Max(next - 2, 0), next) * span;
            float arriving = Slope(next - 1, Math.Min(next + 1, keys.Length - 1)) * span;
            return (((2 * cube) - (3 * square) + 1) * low) + ((cube - (2 * square) + share) * leaving) + (((-2 * cube) + (3 * square)) * high) + ((cube - square) * arriving);
        }
    }

    private float Slope(int from, int to)
        => (keys[to].Value - keys[from].Value) / (keys[to].At - keys[from].At);
}
