namespace Markwardt.LingeringSky;

/// <summary>A loose peg. Each stage up to three it sits deeper, and it shakes from the blow that drove it there.</summary>
internal sealed partial class PegView : PropView
{
    /// <summary>Sets the peg.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The peg.</param>
    public PegView(Fitter fitter, PaintedModel model)
    {
        AddChild(body);
        motes = new Motes(fitter.Kit, 12, 2);
        AddChild(motes);
        glimmer = new Glimmer(body, fitter, new Vector3(0, 0.3f, 0), new Vector3(0.18f, 0.25f, 0.18f), fitter.Fit(body, model));
    }

    private readonly Node3D body = new();
    private readonly Motes motes;
    private readonly Glimmer glimmer;
    private readonly float[] depths = [0, 0.13f, 0.27f, 0.41f];
    private readonly float[] leans = [0.17f, 0.1f, 0.04f, 0];
    private readonly Color dust = new(0.93f, 0.86f, 0.7f);

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        int stage = Math.Clamp(state.Stage, 0, depths.Length - 1);
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float sunk = stage == 0 ? 1 : Math.Clamp(age / 0.09f, 0, 1);
        float before = depths[Math.Max(stage - 1, 0)];
        float shake = stage == 0 ? 0 : 0.16f * MathF.Exp(-age * 8) * MathF.Sin(age * 46);
        float lean = Mathf.Lerp(leans[Math.Max(stage - 1, 0)], leans[stage], sunk);
        body.Position = new Vector3(0, -Mathf.Lerp(before, depths[stage], sunk), 0);
        body.Rotation = new Vector3(lean + shake, 0, (lean * 0.6f) + (shake * 0.7f));
        motes.Clear();

        for (int index = 0; index < 12 && stage > 0 && age < 0.6f; index++)
        {
            float angle = index * MathF.Tau / 12;
            float share = age / 0.6f;
            float reach = 0.14f + (0.45f * MathF.Sqrt(share));
            motes.Add(new Vector3(MathF.Sin(angle) * reach, 0.05f + (0.16f * share), MathF.Cos(angle) * reach), 0.07f + (0.1f * share), dust with { A = 0.55f * (1 - share) }, SparkShape.Glow);
        }

        motes.Finish();
        glimmer.Show(state.Verb != Verb.None && stage < 3, state.Position, tick);
    }
}
