namespace Markwardt.LingeringSky;

/// <summary>A small thing that lies, stands or hangs where it is put: a basket, a tool, a slate, a doll.</summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="pick">Gets the model for a variant.</param>
/// <param name="middle">The middle of the thing.</param>
/// <param name="half">Half its size.</param>
/// <param name="lift">How far above its place it is drawn, for a thing that lies on its side.</param>
/// <param name="remembers">Whether it holds a memory. It then glows softly at stage one, until somebody has listened to it.</param>
internal sealed partial class ThingView(Fitter fitter, Func<int, PaintedModel> pick, Vector3 middle, Vector3 half, float lift = 0, bool remembers = false) : PropView
{
    private readonly Color glow = new(1, 0.88f, 0.6f);
    private int? variant;
    private Node3D? body;
    private Glimmer? glimmer;
    private MeshInstance3D? halo;
    private Motes? motes;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;

        if (!Visible)
        {
            return;
        }

        if (variant != state.Variant)
        {
            body?.QueueFree();
            body = new Node3D { Position = new Vector3(0, lift, 0) };
            AddChild(body);
            glimmer = new Glimmer(body, fitter, middle, half, fitter.Fit(body, pick(state.Variant)));
            variant = state.Variant;
        }

        glimmer!.Show(state.Verb != Verb.None, state.Position, tick);

        if (remembers)
        {
            Remember(state, tick);
        }
    }

    private void Remember(PropState state, float tick)
    {
        bool isWaiting = state.Stage == 1;

        if (isWaiting && halo is null)
        {
            halo = fitter.Halo(this, glow, half.Length() * 1.35f, middle);
            motes = new Motes(fitter.Kit, 16, 2);
            AddChild(motes);
        }

        if (halo is null || motes is null)
        {
            return;
        }

        float time = (tick * SimTime.Delta) + state.Position.Z;
        halo.Visible = isWaiting;
        halo.SetInstanceShaderParameter("strength", 0.24f + (0.07f * MathF.Sin(time * 1.7f)));
        motes.Clear();

        for (int index = 0; index < 14 && isWaiting; index++)
        {
            float share = Mathf.PosMod((time * 0.22f) + (index / 14f), 1);
            float angle = (index * 2.4f) + (share * 2.2f);
            float reach = (half.X + 0.05f) * (1 + (0.5f * share));
            motes.Add(middle + new Vector3(MathF.Sin(angle) * reach, (share * 0.75f) - half.Y, MathF.Cos(angle) * reach), 0.022f + (0.012f * (index % 3)), glow with { A = 0.75f * MathF.Sin(share * MathF.PI) }, index % 4 == 0 ? SparkShape.Star : SparkShape.Soft);
        }

        motes.Finish();
    }
}
