namespace Markwardt.LingeringSky;

/// <summary>A paper lantern that got loose. It hangs in the air around its place, bobs, turns and glows.</summary>
internal sealed partial class LanternView : PropView
{
    /// <summary>Lets the lantern loose.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The lantern.</param>
    public LanternView(Fitter fitter, PaintedModel model)
    {
        AddChild(body);
        paper = fitter.Fit(body, model);
        fitter.Fit(body, model, 1);
        halo = fitter.Halo(body, glow, 0.95f, Vector3.Zero, 0.4f);
        lamp = fitter.Lamp(body, glow, 1.2f, 5, new Vector3(0, -0.1f, 0));
        motes = new Motes(fitter.Kit, 12, 3);
        AddChild(motes);
        glimmer = new Glimmer(body, fitter, Vector3.Zero, new Vector3(0.3f, 0.34f, 0.3f), paper);
    }

    private readonly Node3D body = new();
    private readonly MeshInstance3D paper;
    private readonly MeshInstance3D halo;
    private readonly OmniLight3D lamp;
    private readonly Motes motes;
    private readonly Glimmer glimmer;
    private readonly Color glow = new(1, 0.68f, 0.34f);

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float time = tick * SimTime.Delta;
        body.Position = new Vector3(0.09f * MathF.Sin(time * 0.7f), 0.11f * MathF.Sin(time * 1.3f), 0.07f * MathF.Cos(time * 0.9f));
        body.Rotation = new Vector3(0.09f * MathF.Sin((time * 1.1f) + 1), 0.6f * MathF.Sin(time * 0.31f), 0.11f * MathF.Sin(time * 0.9f));
        float flicker = 0.93f + (0.05f * MathF.Sin(time * 7.1f)) + (0.03f * MathF.Sin(time * 11.7f));
        paper.SetInstanceShaderParameter("lamps", flicker);
        halo.SetInstanceShaderParameter("strength", 0.26f * flicker);
        lamp.LightEnergy = 0.7f * flicker;
        motes.Clear();

        // A few sparks trail after it.
        for (int index = 0; index < 10; index++)
        {
            float share = Mathf.PosMod((time * 0.3f) + (index * 0.1f), 1);
            motes.Add(new Vector3(0.2f * MathF.Sin((index * 2.4f) + share), 0.35f + (share * 0.8f), 0.2f * MathF.Cos((index * 2.4f) - share)), 0.028f * (1 - (share * 0.5f)), glow with { A = 0.7f * MathF.Sin(share * MathF.PI) });
        }

        motes.Finish();
        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }
}
