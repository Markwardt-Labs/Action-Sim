namespace Markwardt.LingeringSky;

/// <summary>A glint in a corner, which is a charm that somebody lost.</summary>
internal sealed partial class GlintView : PropView
{
    /// <summary>Drops the charm.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The charm.</param>
    public GlintView(Fitter fitter, PaintedModel model)
    {
        fitter.Fit(this, model);
        motes = new Motes(fitter.Kit, 10, 2);
        AddChild(motes);
    }

    private readonly Motes motes;
    private readonly Color glow = new(1, 0.93f, 0.66f);

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float time = (tick * SimTime.Delta) + Mathf.PosMod((state.Position.X * 0.7f) + (state.Position.Z * 0.3f), 10);
        float beat = MathF.Pow(0.5f + (0.5f * MathF.Sin(time * 2.6f)), 3);
        Vector3 top = new(0.02f, 0.2f, 0.05f);
        motes.Clear();
        motes.Add(top, 0.2f, glow with { A = 0.2f + (0.1f * beat) });
        motes.Add(top, 0.1f + (0.17f * beat), glow with { A = 0.35f + (0.65f * beat) }, SparkShape.Star, time * 0.25f);

        for (int index = 0; index < 5; index++)
        {
            float share = Mathf.PosMod((time * 0.4f) + (index * 0.2f), 1);
            motes.Add(top + new Vector3(0.13f * MathF.Sin(index * 2.4f), share * 0.55f, 0.13f * MathF.Cos(index * 2.4f)), 0.026f, glow with { A = 0.85f * MathF.Sin(share * MathF.PI) });
        }

        motes.Finish();
    }
}
