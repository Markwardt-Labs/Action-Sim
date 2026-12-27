namespace Markwardt.LingeringSky;

/// <summary>
/// A stretch of an animation played during an action. Its beats tie ticks of the action to moments of the clip, so that the blade
/// is where the simulation strikes no matter how fast the clip was made.
/// </summary>
/// <param name="Tick">The tick of the action at which the step takes over.</param>
/// <param name="Clip">The animation.</param>
/// <param name="Beats">Ticks of the action and the moments of the clip that belong to them, in rising order.</param>
/// <param name="IsMirrored">Whether left and right are swapped.</param>
/// <param name="IsUpper">Whether only the upper body takes it, while the legs go on walking.</param>
/// <param name="Couch">How much the weapon is laid in line with the forearm, the way a lance is held to thrust.</param>
internal sealed record ClipStep(int Tick, string Clip, (int Tick, float Time)[] Beats, bool IsMirrored = false, bool IsUpper = false, float Couch = 0)
{
    /// <summary>Gets the moment of the clip that belongs to a tick of the action.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The moment in seconds.</returns>
    public float TimeAt(float tick)
    {
        if (tick <= Beats[0].Tick)
        {
            return Beats[0].Time;
        }

        for (int index = 1; index < Beats.Length; index++)
        {
            if (tick <= Beats[index].Tick)
            {
                (int fromTick, float fromTime) = Beats[index - 1];
                (int toTick, float toTime) = Beats[index];
                return Mathf.Lerp(fromTime, toTime, (tick - fromTick) / Math.Max(toTick - fromTick, 1));
            }
        }

        return Beats[^1].Time + ((tick - Beats[^1].Tick) * SimTime.Delta * 0.5f);
    }
}
