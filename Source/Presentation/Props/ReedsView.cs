namespace Markwardt.LingeringSky;

/// <summary>A stand of reeds that sways. Cut, which is stage one, it falls over and only its stumps stay.</summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="pick">Gets the model for a variant.</param>
/// <param name="height">How high above the ground it is cut.</param>
internal sealed partial class ReedsView(Fitter fitter, Func<int, PaintedModel> pick, float height) : PropView
{
    private readonly Node3D fall = new();
    private readonly float falling = 0.75f;
    private readonly float fading = 0.9f;
    private readonly Color chaff = new(0.93f, 0.88f, 0.6f);
    private MeshInstance3D? stand;
    private Motes? motes;
    private Glimmer? glimmer;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;

        if (stand is null || motes is null || glimmer is null)
        {
            PaintedModel model = pick(state.Variant);
            fall.Position = new Vector3(0, height, 0);
            AddChild(fall);
            fitter.Fit(this, model, 1);
            stand = fitter.Fit(fall, model, 0, new Vector3(0, -height, 0));
            stand.SetInstanceShaderParameter("sway", 0.035f);
            motes = new Motes(fitter.Kit, 14, 3);
            AddChild(motes);
            glimmer = new Glimmer(this, fitter, new Vector3(0, 1.2f, 0), new Vector3(0.6f, 0.7f, 0.6f), stand);
        }

        float age = state.Stage > 0 ? MathF.Max((tick - state.Since) * SimTime.Delta, 0) : 0;
        float share = Math.Clamp(age / falling, 0, 1);

        // It leans, slowly at first, and settles with a bounce.
        float lean = 1.5f * share * share * (1 - (0.08f * MathF.Sin(Math.Clamp((age - falling) * 9, 0, MathF.PI))));
        Vector3 way = new(MathF.Sin(state.Yaw + 0.8f + (state.Variant * 2.1f)), 0, MathF.Cos(state.Yaw + 0.8f + (state.Variant * 2.1f)));
        fall.Transform = new Transform3D(new Basis(way, lean), new Vector3(0, height - (0.24f * share * share), 0));
        fall.Visible = age < falling + fading;
        stand.SetInstanceShaderParameter("fade", 1 - Math.Clamp((age - falling) / fading, 0, 1));
        motes.Clear();

        for (int index = 0; index < 14 && age is > 0 and < 1.5f; index++)
        {
            float angle = index * 2.4f;
            float flight = age / 1.5f;
            motes.Add(new Vector3(MathF.Sin(angle) * (0.3f + (flight * 0.8f)), height + (flight * (1 + (0.1f * (index % 5)))) - (flight * flight * 0.7f), MathF.Cos(angle) * (0.3f + (flight * 0.8f))), 0.045f, chaff with { A = 0.8f * (1 - flight) }, SparkShape.Soft, 0, 0.8f);
        }

        motes.Finish();
        glimmer.Show(state.Verb != Verb.None && state.Stage == 0, state.Position, tick);
    }
}
