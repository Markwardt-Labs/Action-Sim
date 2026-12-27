namespace Markwardt.LingeringSky;

/// <summary>A body made of the rigid parts of a painted model on joints that are moved by hand, for creatures that are no humans.</summary>
/// <param name="model">The model.</param>
internal sealed partial class Figure(PaintedModel model) : Node3D
{
    private readonly List<GeometryInstance3D> parts = [];
    private Color flash;
    private float fade = 1;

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

    /// <summary>Hangs a part of the model on a joint.</summary>
    /// <param name="parent">The joint that carries it, or null for the figure itself.</param>
    /// <param name="number">The number of the part.</param>
    public void Add(Node3D? parent, int number)
    {
        MeshInstance3D part = new() { Mesh = model.Part(number), MaterialOverride = model.Material };
        (parent ?? this).AddChild(part);
        parts.Add(part);
    }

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
