namespace Markwardt.ActionSim;

/// <summary>
/// How a hero carries itself through an action in the air. The animations were made on the ground, with both feet planted, so in the
/// air only their upper body is kept and this says what the rest does.
/// </summary>
/// <param name="Beats">Moments of the action, in rising order, between which the body moves in one flowing line.</param>
internal sealed record Flight(params FlightBeat[] Beats)
{
    /// <summary>Gets how the body is held at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth path through them in between.</returns>
    public FlightBeat At(float tick)
    {
        if (tick <= Beats[0].Tick)
        {
            return Beats[0];
        }

        if (tick >= Beats[^1].Tick)
        {
            return Beats[^1];
        }

        int index = 0;

        while (Beats[index + 1].Tick <= tick)
        {
            index++;
        }

        FlightBeat before = Beats[Math.Max(index - 1, 0)];
        FlightBeat from = Beats[index];
        FlightBeat to = Beats[index + 1];
        FlightBeat after = Beats[Math.Min(index + 2, Beats.Length - 1)];
        float span = to.Tick - from.Tick;

        float Read(Func<FlightBeat, float> value)
            => Mathf.CubicInterpolateInTime(value(from), value(to), value(before), value(after), (tick - from.Tick) / span, span, before.Tick - from.Tick, after.Tick - from.Tick);

        LegPose Leg(Func<FlightBeat, LegPose> leg)
            => new(Read(beat => leg(beat).Lift), Read(beat => leg(beat).Knee), Read(beat => leg(beat).Toes), Read(beat => leg(beat).Spread));

        return new FlightBeat(from.Tick, Leg(beat => beat.Left), Leg(beat => beat.Right), Read(beat => beat.Pitch), Read(beat => beat.Roll), Read(beat => beat.Yaw));
    }
}
