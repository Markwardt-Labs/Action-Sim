namespace Markwardt.ActionSim;

/// <summary>A body made of rigid parts on joints that are moved by hand, for creatures that are no humans.</summary>
/// <param name="kit">The shapes and materials.</param>
internal sealed partial class Figure(IModelKit kit) : Node3D
{
    private readonly List<GeometryInstance3D> parts = [];
    private Color flash;
    private float fade = 1;

    /// <summary>The shapes and materials the parts are made of.</summary>
    public IModelKit Kit => kit;

    /// <summary>Adds a joint that other joints and parts hang on.</summary>
    /// <param name="parent">What it hangs on, or null for the figure itself.</param>
    /// <param name="position">Where it is, seen from its parent.</param>
    /// <returns>The joint.</returns>
    public Node3D Joint(Node3D? parent, Vector3 position)
    {
        Node3D joint = new() { Position = position };
        (parent ?? this).AddChild(joint);
        return joint;
    }

    /// <summary>Adds a part.</summary>
    /// <param name="parent">The joint that carries it, or null for the figure itself.</param>
    /// <param name="mesh">Its shape.</param>
    /// <param name="material">Its material.</param>
    /// <param name="place">Where it is, seen from its parent.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Add(Node3D? parent, Mesh mesh, Material material, Transform3D place)
    {
        MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = place };
        (parent ?? this).AddChild(part);
        parts.Add(part);
        return part;
    }

    /// <summary>Adds a ball.</summary>
    /// <param name="parent">The joint that carries it, or null for the figure itself.</param>
    /// <param name="center">Its middle.</param>
    /// <param name="radii">Its radius along each axis.</param>
    /// <param name="material">Its material.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Ball(Node3D? parent, Vector3 center, Vector3 radii, Material material)
        => Add(parent, kit.Ball, material, new Transform3D(Basis.FromScale(radii), center));

    /// <summary>Lights the whole figure up in a color.</summary>
    /// <param name="color">The color, whose alpha is the strength.</param>
    public void Flash(Color color)
    {
        if (color != flash)
        {
            flash = color;

            foreach (GeometryInstance3D part in parts)
            {
                part.SetInstanceShaderParameter("flash", color);
            }
        }
    }

    /// <summary>Makes the figure more or less see-through.</summary>
    /// <param name="amount">One for solid, zero for gone.</param>
    public void Fade(float amount)
    {
        if (!Mathf.IsEqualApprox(amount, fade))
        {
            fade = amount;

            foreach (GeometryInstance3D part in parts)
            {
                part.SetInstanceShaderParameter("fade", amount);
            }
        }
    }
}
