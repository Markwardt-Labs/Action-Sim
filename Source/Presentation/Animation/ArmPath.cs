namespace Markwardt.LingeringSky;

/// <summary>The way of one arm, and of the blade in its hand, through an action.</summary>
/// <param name="Beats">Moments of the action, in rising order, between which the arm moves in one flowing line.</param>
internal sealed record ArmPath(params ArmBeat[] Beats)
{
    private readonly int[] ticks = [.. Beats.Select(beat => beat.Tick)];

    /// <summary>Gets how the arm is held at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth path through them in between.</returns>
    public ArmPose At(float tick)
    {
        BeatSpan span = BeatSpan.At(ticks, tick);
        return new ArmPose(
            span.Mix(beat => Beats[beat].Pose.Upper.Normalized()),
            span.Mix(beat => Beats[beat].Pose.Lower.Normalized()),
            span.Mix(beat => Beats[beat].Pose.Blade.Normalized()),
            Mathf.Lerp(Beats[span.From].Pose.Follow, Beats[span.To].Pose.Follow, span.Share));
    }
}
