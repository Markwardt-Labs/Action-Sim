namespace Markwardt.LingeringSky;

/// <summary>A door in what is left of a wall. At stage one it stands open, and behind it there is wall again.</summary>
internal sealed partial class DoorView : PropView
{
    /// <summary>Hangs the door.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The wall and the door.</param>
    /// <param name="hinge">Where the door turns.</param>
    public DoorView(Fitter fitter, PaintedModel model, Vector3 hinge)
    {
        fitter.Fit(this, model);
        leaf = fitter.Fit(this, model, 1, hinge);
        glimmer = new Glimmer(this, fitter, new Vector3(0, 1.1f, 0.1f), new Vector3(0.5f, 0.9f, 0.1f), leaf);
    }

    private readonly MeshInstance3D leaf;
    private readonly Glimmer glimmer;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float share = Math.Clamp((tick - state.Since) * SimTime.Delta / 1.1f, 0, 1);
        float eased = share * share * (3 - (2 * share));
        leaf.Rotation = new Vector3(0, -1.85f * (state.Stage > 0 ? eased : 0), 0);
        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }
}
