namespace Markwardt.LingeringSky;

/// <summary>A ring of light on the ground that says where something is about to come down.</summary>
internal sealed partial class GroundRing : MeshInstance3D
{
    /// <summary>Lays out a ring that is not lit.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public GroundRing(IModelKit kit)
    {
        Mesh = kit.Disc;
        MaterialOverride = kit.Effect("Ring");
        CastShadow = ShadowCastingSetting.Off;
        Visible = false;
        SetInstanceShaderParameter("arms", 0f);
    }

    /// <summary>Lets it shine.</summary>
    /// <param name="color">The color.</param>
    /// <param name="radius">How far it reaches, in meters.</param>
    /// <param name="inner">Where its inner edge is, as a share of its radius.</param>
    /// <param name="strength">How bright it is, where nothing is left at zero.</param>
    public void Shine(Color color, float radius, float inner, float strength)
    {
        Visible = strength > 0.01f;

        if (Visible)
        {
            Scale = Vector3.One * radius;
            SetInstanceShaderParameter("tint", color);
            SetInstanceShaderParameter("inner", inner);
            SetInstanceShaderParameter("strength", strength);
        }
    }
}
