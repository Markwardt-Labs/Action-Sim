namespace Markwardt.LingeringSky;

/// <summary>A memory: somebody made of light who does what they once did here. It gathers when it appears, and at stage one it comes apart again.</summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="pick">Gets the figure for a variant.</param>
internal sealed partial class MemoryView(Fitter fitter, Func<int, PaintedModel> pick) : PropView
{
    private readonly Color tint = new(1, 0.85f, 0.56f);
    private readonly Color cool = new(0.8f, 0.9f, 1);
    private int? variant;
    private MeshInstance3D? figure;
    private MeshInstance3D? pool;
    private MeshInstance3D? halo;
    private Motes? motes;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        if (motes is null)
        {
            motes = new Motes(fitter.Kit, 44, 4);
            AddChild(motes);
            pool = new MeshInstance3D { Mesh = fitter.Kit.Disc, MaterialOverride = fitter.Kit.Effect("Pool"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Position = new Vector3(0, 0.02f, 0) };
            AddChild(pool);
            halo = fitter.Halo(this, tint, 1.05f, new Vector3(0, 1.05f, -0.1f));
            pool.SetInstanceShaderParameter("tint", tint);
        }

        if (variant != state.Variant)
        {
            figure?.QueueFree();
            figure = new MeshInstance3D { Mesh = pick(state.Variant).Part(), MaterialOverride = fitter.Kit.Effect("Ghost"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(figure);
            figure.SetInstanceShaderParameter("tint", tint);
            variant = state.Variant;
        }

        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float gone = state.Stage > 0 ? Math.Clamp(age / 2.2f, 0, 1) : 0;
        float here = state.Stage > 0 ? 1 - gone : Math.Clamp(age / 1.6f, 0, 1);
        Visible = state.Shown && here > 0;
        figure!.SetInstanceShaderParameter("strength", here * (0.95f + (0.1f * MathF.Sin(time * 1.3f))));
        figure.Position = new Vector3(0, 0.02f * MathF.Sin(time * 0.8f), 0);
        pool!.SetInstanceShaderParameter("strength", 0.7f * here);
        halo!.SetInstanceShaderParameter("strength", 0.2f * here);
        pool.Scale = Vector3.One * (0.9f + (0.3f * here));
        motes.Clear();

        for (int index = 0; index < 44; index++)
        {
            float share = Mathf.PosMod((time * 0.2f) + (index / 44f), 1);
            float angle = (index * 2.4f) + (share * 1.4f);

            // While it gathers the motes come in from around it, and when it ends they carry it away.
            float reach = 0.24f + (0.16f * MathF.Sin(index * 1.7f)) + ((1 - here) * 0.9f);
            motes.Add(new Vector3(MathF.Sin(angle) * reach, (share * 1.9f) + (gone * 0.8f), MathF.Cos(angle) * reach), 0.02f + (0.012f * (index % 3)), tint.Lerp(cool, share) with { A = 0.75f * MathF.Sin(share * MathF.PI) * MathF.Min(here * 2, 1) }, index % 6 == 0 ? SparkShape.Star : SparkShape.Soft, angle);
        }

        motes.Finish();
    }
}
