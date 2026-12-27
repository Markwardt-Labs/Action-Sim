namespace Markwardt.LingeringSky;

/// <summary>Where a moment lies among the beats of a movement, for paths that run through all of them in one flowing line.</summary>
/// <param name="Before">The beat before the last one.</param>
/// <param name="From">The last beat.</param>
/// <param name="To">The next beat.</param>
/// <param name="After">The beat after the next one.</param>
/// <param name="Share">How much of the way from the last beat to the next is done.</param>
/// <param name="Span">How many ticks lie between the two.</param>
/// <param name="Lead">How many ticks the beat before the last one lies behind it, as a number less than zero.</param>
/// <param name="Trail">How many ticks the beat after the next one lies ahead of the last.</param>
internal readonly record struct BeatSpan(int Before, int From, int To, int After, float Share, float Span, float Lead, float Trail)
{
    /// <summary>How much of the way is done for what starts and stops at every beat.</summary>
    public float Eased => Share * Share * (3 - (2 * Share));

    /// <summary>Finds a moment.</summary>
    /// <param name="beats">The ticks of the beats, in rising order.</param>
    /// <param name="tick">The moment, which may lie between two whole ticks.</param>
    /// <returns>Where it lies, which is on the first beat for whatever is before it and on the last for whatever is after it.</returns>
    public static BeatSpan At(IReadOnlyList<int> beats, float tick)
    {
        int last = beats.Count - 1;

        if (tick <= beats[0] || tick >= beats[last])
        {
            int end = tick <= beats[0] ? 0 : last;
            return new BeatSpan(end, end, end, end, 0, 1, -1, 2);
        }

        int index = 0;

        while (beats[index + 1] <= tick)
        {
            index++;
        }

        int before = Math.Max(index - 1, 0);
        int after = Math.Min(index + 2, last);
        float span = beats[index + 1] - beats[index];
        return new BeatSpan(before, index, index + 1, after, (tick - beats[index]) / span, span, beats[before] - beats[index], beats[after] - beats[index]);
    }

    /// <summary>Gets a number on its way through the beats.</summary>
    /// <param name="value">The number at a beat.</param>
    /// <returns>The number at the moment.</returns>
    public float Mix(Func<int, float> value)
        => Mathf.CubicInterpolateInTime(value(From), value(To), value(Before), value(After), Share, Span, Lead, Trail);

    /// <summary>Gets a place or a direction on its way through the beats.</summary>
    /// <param name="value">The place at a beat.</param>
    /// <returns>The place at the moment.</returns>
    public Vector3 Mix(Func<int, Vector3> value)
        => value(From).CubicInterpolateInTime(value(To), value(Before), value(After), Share, Span, Lead, Trail);
}
