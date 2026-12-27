namespace Markwardt.LingeringSky;

/// <summary>A place where there is nothing to be seen but that something can be done there, such as looking at a wall without a door. All it shows is a faint flash now and then.</summary>
internal sealed partial class BlankView : PropView
{
    /// <summary>Makes it.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    public BlankView(Fitter fitter)
        => glimmer = new Glimmer(this, fitter, new Vector3(0, 1, 0), new Vector3(0.3f, 0.5f, 0.15f));

    private readonly Glimmer glimmer;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        glimmer.Show(state.Shown && state.Verb != Verb.None, state.Position, tick);
    }
}
