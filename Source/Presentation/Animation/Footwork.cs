namespace Markwardt.LingeringSky;

/// <summary>The way of a body through an action that is written by hand: hips and chest move in one flowing line, and a foot stays where it is set down until it takes a step.</summary>
/// <param name="Beats">Moments of the action, in rising order.</param>
internal sealed record Footwork(params StanceBeat[] Beats)
{
    private readonly int[] ticks = [.. Beats.Select(beat => beat.Tick)];
    private readonly float stepLift = 0.32f;
    private readonly float highestStep = 0.13f;
    private readonly float longestStep = 13;
    private readonly float shortestPair = 8;

    /// <summary>Gets how the body stands at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth way through them in between.</returns>
    public Stance At(float tick)
    {
        BeatSpan span = BeatSpan.At(ticks, tick);
        Stance from = Beats[span.From].Stance;
        Stance to = Beats[span.To].Stance;

        // Two feet that both have to go somewhere take turns, unless there is only time for a hop.
        bool isSliding = Beats[span.To].IsSliding;
        bool isPair = !isSliding && span.Span >= shortestPair && from.Left != to.Left && from.Right != to.Right;
        bool isLeftFirst = isPair && to.Right.Z - from.Right.Z > to.Left.Z - from.Left.Z;
        return new Stance(
            span.Mix(beat => Beats[beat].Stance.Place),
            span.Mix(beat => Beats[beat].Stance.Hips),
            span.Mix(beat => Beats[beat].Stance.Chest),
            isSliding ? from.Left.Lerp(to.Left, span.Eased) : Step(from.Left, to.Left, Share(span, isPair, isLeftFirst)),
            isSliding ? from.Right.Lerp(to.Right, span.Eased) : Step(from.Right, to.Right, Share(span, isPair, !isLeftFirst)),
            Mathf.Lerp(from.LeftOut, to.LeftOut, span.Eased),
            Mathf.Lerp(from.RightOut, to.RightOut, span.Eased),
            Mathf.Lerp(from.Nod, to.Nod, span.Eased));
    }

    // How much of a step is done. In a long pause a foot does not hang in the air all the while: it stands, steps, and stands again.
    private float Share(BeatSpan span, bool isPair, bool isFirst)
    {
        float room = isPair ? span.Span / 2 : span.Span;
        float length = MathF.Min(room, longestStep);
        float start = ((room - length) / 2) + (isPair && !isFirst ? room : 0);
        return Math.Clamp(((span.Share * span.Span) - start) / length, 0, 1);
    }

    // A foot that goes from one place to another is lifted on the way, the more the further it goes.
    private Vector3 Step(Vector3 from, Vector3 to, float share)
        => from.Lerp(to, share * share * (3 - (2 * share))) + (Vector3.Up * (MathF.Min(Heading.FlatDistance(from, to) * stepLift, highestStep) * MathF.Sin(MathF.PI * share)));
}
