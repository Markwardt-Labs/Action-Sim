namespace Markwardt.LingeringSky;

/// <summary>A small light by the way that a hero is brought back to. At stage zero it only smolders, and at stage one somebody has touched it and it burns.</summary>
internal sealed partial class LampView : PropView
{
    /// <summary>Hangs the lamp up.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The crook and the lamp.</param>
    /// <param name="place">The middle of the lamp.</param>
    public LampView(Fitter fitter, PaintedModel model, Vector3 place)
    {
        this.place = place;
        MeshInstance3D crook = fitter.Fit(this, model);
        lamp = fitter.Fit(this, model, 1, place + new Vector3(0, 0.25f, 0));
        halo = fitter.Halo(lamp, glow, 0.6f, new Vector3(0, -0.25f, 0));
        light = fitter.Lamp(lamp, glow, 1, 5, new Vector3(0, -0.25f, 0));
        motes = new Motes(fitter.Kit, 22, 3);
        AddChild(motes);
        glimmer = new Glimmer(this, fitter, new Vector3(0.1f, 0.8f, 0), new Vector3(0.25f, 0.6f, 0.15f), crook, lamp);
    }

    private readonly Vector3 place;
    private readonly MeshInstance3D lamp;
    private readonly MeshInstance3D halo;
    private readonly OmniLight3D light;
    private readonly Motes motes;
    private readonly Glimmer glimmer;
    private readonly Color glow = new(1, 0.86f, 0.5f);

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float lit = state.Stage > 0 ? Mathf.Lerp(0.25f, 1, Math.Clamp(age / 0.5f, 0, 1)) : 0.25f;
        float flicker = lit * (0.94f + (0.04f * MathF.Sin(time * 6.7f)) + (0.02f * MathF.Sin(time * 13.1f)));
        lamp.Rotation = new Vector3(0.05f * MathF.Sin(time * 1.1f), 0, 0.07f * MathF.Sin(time * 1.5f));
        lamp.SetInstanceShaderParameter("lamps", flicker);
        halo.SetInstanceShaderParameter("strength", 0.42f * flicker);
        light.LightEnergy = 0.75f * flicker;
        motes.Clear();

        for (int index = 0; index < 20 && state.Stage > 0; index++)
        {
            // Once touched it sends a burst of light outward, and after that a few motes keep circling it.
            float share = index < 8 ? Mathf.PosMod((time * 0.25f) + (index / 8f), 1) : age / 0.9f;
            float angle = (index * 2.4f) + (time * 0.4f);
            float reach = index < 8 ? 0.16f + (0.1f * share) : 0.1f + (0.9f * MathF.Sqrt(MathF.Min(share, 1)));
            float rise = index < 8 ? (share * 0.7f) - 0.2f : 0.25f * MathF.Sin(index * 1.7f);

            if (share < 1)
            {
                motes.Add(place + new Vector3(MathF.Sin(angle) * reach, rise, MathF.Cos(angle) * reach), 0.032f, glow with { A = 0.85f * MathF.Sin(share * MathF.PI) }, index % 3 == 0 ? SparkShape.Star : SparkShape.Soft, angle);
            }
        }

        motes.Finish();
        glimmer.Show(state.Verb != Verb.None && state.Stage == 0, state.Position, tick);
    }
}
