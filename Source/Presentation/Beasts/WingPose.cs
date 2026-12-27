namespace Markwardt.LingeringSky;

/// <summary>How a wing is held.</summary>
/// <param name="Open">How far it is unfolded, from zero for one that lies on the body to one for one that is spread.</param>
/// <param name="Lift">How far it is raised above level while it is unfolded, in radians.</param>
/// <param name="Sweep">How far it is brought ahead.</param>
/// <param name="Tilt">How far its front edge is turned down.</param>
/// <param name="Bend">How far its tip is raised above the rest of it, which lags behind every beat.</param>
internal readonly record struct WingPose(float Open, float Lift = 0, float Sweep = 0, float Tilt = 0, float Bend = 0)
{
    /// <summary>Goes over from this pose into another one.</summary>
    /// <param name="to">The other one.</param>
    /// <param name="share">How far, from zero to one.</param>
    /// <returns>The pose between the two.</returns>
    public WingPose Toward(WingPose to, float share)
        => new(Mathf.Lerp(Open, to.Open, share), Mathf.Lerp(Lift, to.Lift, share), Mathf.Lerp(Sweep, to.Sweep, share), Mathf.Lerp(Tilt, to.Tilt, share), Mathf.Lerp(Bend, to.Bend, share));
}
