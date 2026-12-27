namespace Markwardt.LingeringSky;

/// <summary>
/// The path of a long thing held in both hands through an action. The animations hold nothing like it, so the body moves as they
/// say while the thing goes its own way, and the arms with it.
/// </summary>
/// <param name="Beats">Moments of the action, in rising order, between which it moves in one flowing line.</param>
internal sealed record Wield(params GraspBeat[] Beats)
{
    private readonly int[] ticks = [.. Beats.Select(beat => beat.Tick)];

    /// <summary>Gets how it is held at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth path through them in between.</returns>
    public Grasp At(float tick)
    {
        BeatSpan span = BeatSpan.At(ticks, tick);
        return Beats[span.From].Hold.Toward(Beats[span.To].Hold, span.Share) with
        {
            Grip = span.Mix(beat => Beats[beat].Hold.Grip),
            Way = span.Mix(beat => Beats[beat].Hold.Way.Normalized()),
            Face = span.Mix(beat => Beats[beat].Hold.Face.Normalized())
        };
    }
}
