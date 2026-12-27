namespace Markwardt.LingeringSky;

/// <summary>A turn of the whole body during an action, in full turns, for the spins and flips no animation holds.</summary>
/// <param name="Start">The tick at which it starts.</param>
/// <param name="End">The tick at which it is done.</param>
/// <param name="Yaw">Turns about the upright axis, positive toward the left.</param>
/// <param name="Pitch">Tumbles forward.</param>
/// <param name="Roll">Turns about the forward axis.</param>
internal sealed record Twirl(int Start, int End, float Yaw = 0, float Pitch = 0, float Roll = 0)
{
    /// <summary>Gets how much of the turn is done.</summary>
    /// <param name="tick">The tick of the action.</param>
    /// <returns>Zero before it, one after it, eased in between.</returns>
    public float Share(float tick)
    {
        float share = Math.Clamp((tick - Start) / Math.Max(End - Start, 1), 0, 1);
        return share * share * (3 - (2 * share));
    }
}
