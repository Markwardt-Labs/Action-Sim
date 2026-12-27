namespace Markwardt.LingeringSky;

/// <summary>An oar that leans on its post, and under its blade a drop of water that does not fall.</summary>
internal sealed partial class DropView : PropView
{
    /// <summary>Leans the oar on its post.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The drop and the oar.</param>
    /// <param name="place">Where the drop hangs.</param>
    public DropView(Fitter fitter, PaintedModel model, Vector3 place)
    {
        MeshInstance3D oar = fitter.Fit(this, model, 1);
        drop = fitter.Fit(this, model, 0, place);
        fitter.Halo(drop, new Color(0.7f, 0.92f, 1), 0.17f, new Vector3(0, -0.13f, 0), 0.5f);
        glimmer = new Glimmer(this, fitter, place - new Vector3(0, 0.1f, 0), new Vector3(0.1f, 0.12f, 0.1f), oar);
    }

    private readonly MeshInstance3D drop;
    private readonly Glimmer glimmer;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;

        // It gathers itself, grows long, and thinks better of it.
        float time = tick * SimTime.Delta;
        float reach = MathF.Pow(0.5f + (0.5f * MathF.Sin(time * 0.9f)), 4);
        float quiver = 0.02f * MathF.Sin(time * 13) * reach;
        drop.Scale = new Vector3(1 - (0.13f * reach) + quiver, 1 + (0.3f * reach) - quiver, 1 - (0.13f * reach) + quiver);
        drop.SetInstanceShaderParameter("lamps", 0.7f + (0.3f * reach));
        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }
}
