namespace Markwardt.ActionSim;

/// <summary>
/// The path of a long thing held in both hands through an action. The animations hold nothing like it, so the body moves as they
/// say while the thing goes its own way, and the arms with it.
/// </summary>
/// <param name="Beats">Moments of the action, in rising order, between which it moves in one flowing line.</param>
internal sealed record Wield(params GraspBeat[] Beats)
{
    /// <summary>Gets how it is held at a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The first beat before it, the last one after it, and a smooth path through them in between.</returns>
    public Grasp At(float tick)
    {
        if (tick <= Beats[0].Tick)
        {
            return Beats[0].Hold;
        }

        if (tick >= Beats[^1].Tick)
        {
            return Beats[^1].Hold;
        }

        int index = 0;

        while (Beats[index + 1].Tick <= tick)
        {
            index++;
        }

        GraspBeat before = Beats[Math.Max(index - 1, 0)];
        GraspBeat from = Beats[index];
        GraspBeat to = Beats[index + 1];
        GraspBeat after = Beats[Math.Min(index + 2, Beats.Length - 1)];
        float span = to.Tick - from.Tick;
        float share = (tick - from.Tick) / span;

        Vector3 Path(Func<Grasp, Vector3> place)
            => place(from.Hold).CubicInterpolateInTime(place(to.Hold), place(before.Hold), place(after.Hold), share, span, before.Tick - from.Tick, after.Tick - from.Tick);

        Grasp hold = from.Hold.Toward(to.Hold, share);
        return hold with { Grip = Path(hold => hold.Grip), Way = Path(hold => hold.Way.Normalized()), Face = Path(hold => hold.Face.Normalized()) };
    }
}
