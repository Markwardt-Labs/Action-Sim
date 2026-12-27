namespace Markwardt.LingeringSky;

/// <summary>The low wall of light that stands around a court for as long as a bout is fought on it, and keeps those who fight inside.</summary>
internal sealed partial class CourtFence : Node3D
{
    /// <summary>Lays out a fence that is not lit.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="court">The court it stands around.</param>
    /// <param name="color">The color of its light.</param>
    public CourtFence(IModelKit kit, Court court, Color color)
    {
        Position = court.Center;
        this.color = color;
        reach = court.Radius;
        wall = new MeshInstance3D { Mesh = kit.Tube(1, 1), MaterialOverride = kit.Effect("Fence"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Scale = new Vector3(reach, 1.5f, reach) };
        wall.SetInstanceShaderParameter("tint", color);
        ring = new GroundRing(kit) { Position = new Vector3(0, 0.02f, 0) };
        AddChild(wall);
        AddChild(ring);
        Shine();
    }

    private readonly MeshInstance3D wall;
    private readonly GroundRing ring;
    private readonly Color color;
    private readonly float reach;
    private readonly float speed = 1.8f;
    private float light;

    /// <summary>Whether a bout is fought on the court.</summary>
    public bool IsLit { get; set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float wanted = IsLit ? 1 : 0;

        if (light != wanted)
        {
            light = Mathf.MoveToward(light, wanted, (float)delta * speed);
            Shine();
        }
    }

    private void Shine()
    {
        wall.Visible = light > 0;
        wall.SetInstanceShaderParameter("strength", light);
        ring.Shine(color, reach, 0.93f, light);
    }
}
