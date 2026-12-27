namespace Markwardt.LingeringSky;

/// <summary>A ring, shell or pillar of the effect layer, which is taken from a pool, swells, fades and is free again.</summary>
/// <param name="node">The mesh that shows it.</param>
internal sealed class EffectShape(MeshInstance3D node)
{
    /// <summary>The mesh that shows it, which is visible for as long as the shape is in use.</summary>
    public MeshInstance3D Node => node;

    /// <summary>How many seconds it has been shown for.</summary>
    public float Age { get; private set; }

    /// <summary>How many seconds it is shown for.</summary>
    public float Life { get; private set; }

    /// <summary>The radius it starts with.</summary>
    public float From { get; private set; }

    /// <summary>The radius it ends with.</summary>
    public float To { get; private set; }

    /// <summary>How tall it is, for a shape that stands upright, or zero for one that swells evenly.</summary>
    public float Height { get; private set; }

    /// <summary>Puts the shape to use, at once in the size and the direction it starts with.</summary>
    /// <param name="position">Where.</param>
    /// <param name="color">Its color.</param>
    /// <param name="from">The radius it starts with.</param>
    /// <param name="to">The radius it ends with.</param>
    /// <param name="life">How many seconds it is shown for.</param>
    /// <param name="facing">How it is turned, or nothing for upright.</param>
    /// <param name="height">How tall it is, for a shape that stands upright, or zero for one that swells evenly.</param>
    public void Start(Vector3 position, Color color, float from, float to, float life, Basis? facing = null, float height = 0)
    {
        Age = 0;
        Life = life;
        From = from;
        To = to;
        Height = height;
        node.Position = position;
        node.Basis = facing ?? Basis.Identity;
        node.Scale = Size(MathF.Max(from, 0.001f));
        node.Visible = true;
        node.SetInstanceShaderParameter("tint", color);
        node.SetInstanceShaderParameter("strength", 1.6f);
    }

    /// <summary>Lets time pass for a shape in use, which is free again once its time is over.</summary>
    /// <param name="step">The seconds that pass.</param>
    public void Advance(float step)
    {
        if (!node.Visible)
        {
            return;
        }

        Age += step;
        float share = Age / MathF.Max(Life, 0.01f);

        if (share >= 1)
        {
            node.Visible = false;
            return;
        }

        float eased = 1 - ((1 - share) * (1 - share));
        node.Scale = Size(Mathf.Lerp(From, To, eased));
        node.SetInstanceShaderParameter("strength", (1 - share) * (1 - share) * 1.6f);
    }

    private Vector3 Size(float radius)
        => Height > 0 ? new Vector3(radius, Height, radius) : Vector3.One * radius;
}
