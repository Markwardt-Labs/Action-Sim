namespace Markwardt.LingeringSky;

/// <summary>Puts painted models, glows and lamps on nodes, for everything of the story that stands about or is used.</summary>
/// <param name="kit">The shapes and materials.</param>
internal sealed class Fitter(IModelKit kit)
{
    private readonly Dictionary<(PaintedModel Model, Color Coat), ShaderMaterial> glazes = [];

    /// <summary>The shapes and materials.</summary>
    public IModelKit Kit => kit;

    /// <summary>Gets the material that shows the picture of a model.</summary>
    /// <param name="model">The model.</param>
    /// <param name="coat">The color it was painted over with, or null for the paint it came with.</param>
    /// <returns>The material, shared by everything that asks for the same.</returns>
    public ShaderMaterial Glaze(PaintedModel model, Color? coat = null)
    {
        Color fresh = coat ?? Colors.Transparent;

        if (!glazes.TryGetValue((model, fresh), out ShaderMaterial? glaze))
        {
            glaze = new ShaderMaterial { Shader = kit.Shader("Piece") };
            glaze.SetShaderParameter("picture", model.Picture);
            glaze.SetShaderParameter("noise", kit.Noise);
            glaze.SetShaderParameter("coat", fresh);
            glazes.Add((model, fresh), glaze);
        }

        return glaze;
    }

    /// <summary>Hangs a part of a model on a node.</summary>
    /// <param name="parent">The node.</param>
    /// <param name="model">The model.</param>
    /// <param name="part">The number of the part.</param>
    /// <param name="place">Where it hangs.</param>
    /// <param name="coat">The color it was painted over with, or null for the paint it came with.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Fit(Node3D parent, PaintedModel model, int part = 0, Vector3 place = default, Color? coat = null)
    {
        MeshInstance3D fitted = new() { Mesh = model.Part(part), MaterialOverride = Glaze(model, coat), Position = place };
        parent.AddChild(fitted);
        return fitted;
    }

    /// <summary>Hangs a soft ball of light on a node.</summary>
    /// <param name="parent">The node.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="radius">How far it reaches.</param>
    /// <param name="place">Its middle.</param>
    /// <param name="strength">How bright it is.</param>
    /// <returns>The light.</returns>
    public MeshInstance3D Halo(Node3D parent, Color tint, float radius, Vector3 place, float strength = 0.5f)
    {
        MeshInstance3D halo = new() { Mesh = kit.Ball, MaterialOverride = kit.Effect("Aura"), Scale = Vector3.One * radius, Position = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        parent.AddChild(halo);
        halo.SetInstanceShaderParameter("tint", tint);
        halo.SetInstanceShaderParameter("fill", 0f);
        halo.SetInstanceShaderParameter("edge", -3f);
        halo.SetInstanceShaderParameter("strength", strength);
        return halo;
    }

    /// <summary>Hangs a lamp on a node that lights what is around it.</summary>
    /// <param name="parent">The node.</param>
    /// <param name="color">The color of its light.</param>
    /// <param name="energy">How bright it is.</param>
    /// <param name="range">How far it reaches.</param>
    /// <param name="place">Where it is.</param>
    /// <returns>The lamp.</returns>
    public OmniLight3D Lamp(Node3D parent, Color color, float energy, float range, Vector3 place)
    {
        OmniLight3D lamp = new() { LightColor = color, LightEnergy = energy, OmniRange = range, OmniAttenuation = 1.3f, ShadowEnabled = false, Position = place };
        parent.AddChild(lamp);
        return lamp;
    }
}
