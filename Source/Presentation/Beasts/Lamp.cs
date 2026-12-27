namespace Markwardt.LingeringSky;

/// <summary>A light that hangs on a body: an eye that flares up, a glow behind a crack.</summary>
internal sealed partial class Lamp : MeshInstance3D
{
    /// <summary>Hangs up a lamp that is out.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public Lamp(IModelKit kit)
    {
        Mesh = kit.Ball;
        MaterialOverride = kit.Effect("Aura");
        CastShadow = ShadowCastingSetting.Off;
        Visible = false;
        SetInstanceShaderParameter("fill", 0f);
        SetInstanceShaderParameter("edge", -4f);
    }

    /// <summary>Lets it shine.</summary>
    /// <param name="color">The color.</param>
    /// <param name="radius">How far it reaches, in meters.</param>
    /// <param name="strength">How bright it is, where nothing is left at zero.</param>
    public void Shine(Color color, float radius, float strength)
    {
        Visible = strength > 0.01f && radius > 0.01f;

        if (Visible)
        {
            Basis = Basis.FromScale(Vector3.One * radius);
            SetInstanceShaderParameter("tint", color);
            SetInstanceShaderParameter("strength", strength);
        }
    }
}
