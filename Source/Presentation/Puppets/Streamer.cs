namespace Markwardt.LingeringSky;

/// <summary>A piece of cloth that hangs from a hinge and trails behind when its wearer moves.</summary>
/// <param name="hinge">The node it turns about, whose X axis is the hinge.</param>
/// <param name="rest">The angle it hangs at when nothing moves.</param>
/// <param name="reach">How much it lifts for every meter per second.</param>
/// <param name="sway">How fast it sways by itself.</param>
internal sealed class Streamer(Node3D hinge, float rest, float reach, float sway)
{
    private readonly Basis start = hinge.Basis;
    private float angle;
    private float speed;
    private bool isHanging;

    /// <summary>Lets the cloth follow its wearer.</summary>
    /// <param name="pace">How fast the wearer moves forward in meters per second.</param>
    /// <param name="rise">How fast the wearer rises.</param>
    /// <param name="time">The time, for the sway.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(float pace, float rise, float time, float delta)
    {
        float goal = rest + Math.Clamp((MathF.Abs(pace) * reach) - (rise * 0.05f), -0.15f, 1.3f) + (MathF.Sin(time * sway) * 0.05f);
        float step = MathF.Min(delta, 0.05f);

        if (!isHanging)
        {
            isHanging = true;
            angle = rest;
        }

        speed += (((goal - angle) * 90) - (speed * 11)) * step;
        angle += speed * step;
        hinge.Basis = start * new Basis(Vector3.Right, angle);
    }
}
