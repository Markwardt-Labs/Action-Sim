namespace Markwardt.LingeringSky;

/// <summary>The music box on its shelf, which plays while its stage is one.</summary>
internal sealed partial class MusicBoxView : PropView
{
    /// <summary>Puts the box on its shelf.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="body">The box.</param>
    public MusicBoxView(Fitter fitter, MusicBoxBody body)
    {
        this.body = body;
        AddChild(body);
        glimmer = new Glimmer(this, fitter, new Vector3(0, 0.12f, 0), new Vector3(0.22f, 0.13f, 0.16f), body.Shell);
    }

    private readonly MusicBoxBody body;
    private readonly Glimmer glimmer;
    private bool wasOpen;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float open = 0;

        if (state.Stage > 0)
        {
            // The lid swings a little too far and comes to rest.
            float share = Math.Clamp(age / 1.5f, 0, 1);
            open = (1 - MathF.Pow(1 - share, 3)) * (1 + (0.12f * MathF.Sin(share * MathF.PI)));
            wasOpen = true;
        }
        else if (wasOpen)
        {
            open = 1 - Math.Clamp(age / 0.28f, 0, 1);
            wasOpen = open > 0;
        }

        body.Play(open, state.Stage > 0 ? age : 0);
        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }
}
