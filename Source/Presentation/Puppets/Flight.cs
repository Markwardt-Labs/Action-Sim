namespace Markwardt.LingeringSky;

/// <summary>
/// How a hero carries itself through an action in the air. The animations were made on the ground, with both feet planted, so in the
/// air only their upper body is kept and this says what the rest does.
/// </summary>
/// <param name="Beats">Moments of the action, in rising order, between which the body moves in one flowing line.</param>
internal sealed record Flight(params FlightBeat[] Beats)
{
    private readonly int[] ticks = [.. Beats.Select(beat => beat.Tick)];

    /// <summary>Gets how the body is held at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth path through them in between.</returns>
    public FlightBeat At(float tick)
    {
        BeatSpan span = BeatSpan.At(ticks, tick);
        return new FlightBeat(Beats[span.From].Tick, Leg(beat => beat.Left), Leg(beat => beat.Right), Read(beat => beat.Pitch), Read(beat => beat.Roll), Read(beat => beat.Yaw));

        float Read(Func<FlightBeat, float> value)
            => span.Mix(beat => value(Beats[beat]));

        LegPose Leg(Func<FlightBeat, LegPose> leg)
            => new(Read(beat => leg(beat).Lift), Read(beat => leg(beat).Knee), Read(beat => leg(beat).Toes), Read(beat => leg(beat).Spread));
    }
}
