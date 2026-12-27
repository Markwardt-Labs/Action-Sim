namespace Markwardt.LingeringSky;

/// <summary>A place somebody lives or works in, with a lamp of its own that is lit when it gets dark: the hulk in the reeds, or the workshop below the water tower.</summary>
internal sealed partial class LampPiece : Node3D, IStagePiece
{
    /// <summary>Hangs up the lamp.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The place.</param>
    /// <param name="lamp">Where the lamp hangs.</param>
    /// <param name="reach">How far its light reaches.</param>
    public LampPiece(Fitter fitter, PaintedModel model, Vector3 lamp, float reach)
    {
        body = fitter.Fit(this, model);
        halo = fitter.Halo(this, glow, 0.55f, lamp);
        light = fitter.Lamp(this, glow, 1, reach, lamp - new Vector3(0, 0.3f, -0.2f));
    }

    private readonly MeshInstance3D body;
    private readonly MeshInstance3D halo;
    private readonly OmniLight3D light;
    private readonly Color glow = new(1, 0.78f, 0.45f);

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        // Somebody leaves it burning low by day, too, since it is dark under that roof.
        float dusk = state.Hour is < 8 or > 17 || state.Mood is TownMood.Broken or TownMood.Hollow ? 1 : 0.55f;
        float time = tick * SimTime.Delta;
        float flicker = dusk * (0.92f + (0.05f * MathF.Sin(time * 7.3f)) + (0.03f * MathF.Sin(time * 12.7f)));
        body.SetInstanceShaderParameter("lamps", flicker);
        halo.SetInstanceShaderParameter("strength", 0.4f * flicker);
        light.LightEnergy = 1.1f * flicker;
    }
}
