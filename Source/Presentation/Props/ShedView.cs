namespace Markwardt.LingeringSky;

/// <summary>Light that a great creature sheds. It hangs in the air around its place in a slow whirl, and streams into the heroes who stand near.</summary>
internal sealed partial class ShedView : PropView
{
    /// <summary>Lets the light go.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    public ShedView(Fitter fitter)
    {
        motes = new Motes(fitter.Kit, whirl + (streams * stream), 16);
        AddChild(motes);
        halo = fitter.Halo(this, glow, 1.3f, new Vector3(0, 1, 0), 0.3f);
        lamp = fitter.Lamp(this, glow, 1, 5, new Vector3(0, 1, 0));
    }

    private readonly Motes motes;
    private readonly MeshInstance3D halo;
    private readonly OmniLight3D lamp;
    private readonly int whirl = 80;
    private readonly int stream = 44;
    private readonly int streams = 4;
    private readonly Color glow = new(0.6f, 0.86f, 1);
    private readonly Color gold = new(1, 0.88f, 0.56f);

    /// <summary>Where the heroes are who stand near enough to be given some of it: the middle of the chest of each, in the world. Whoever shows it sets this every frame.</summary>
    public IReadOnlyList<Vector3> Near { get; set; } = [];

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float here = state.Stage > 0 ? 1 - Math.Clamp(age / 1.2f, 0, 1) : Math.Clamp(age / 0.6f, 0, 1);
        Visible = state.Shown && here > 0;
        halo.SetInstanceShaderParameter("strength", 0.3f * here * (1 + (0.15f * MathF.Sin(time * 2.1f))));
        lamp.LightEnergy = here;
        motes.Clear();

        for (int index = 0; index < whirl; index++)
        {
            // It spreads from where it was shed and stays in a loose whirl.
            float level = (index + 0.5f) / whirl;
            float angle = (index * 2.4f) + (time * (0.5f + (0.5f * (1 - level))));
            float reach = (0.35f + (0.75f * MathF.Sin(level * MathF.PI)) + (0.12f * MathF.Sin((time * 1.3f) + index))) * MathF.Min(age * 2, 1);
            Vector3 place = new(MathF.Sin(angle) * reach, 0.15f + (level * 1.9f) + (0.08f * MathF.Sin((time * 0.9f) + (index * 0.7f))), MathF.Cos(angle) * reach);
            float twinkle = 0.55f + (0.45f * MathF.Sin((time * 3) + (index * 1.9f)));
            motes.Add(place, 0.05f + (0.03f * (index % 4)), glow.Lerp(gold, index % 5 == 0 ? 0.8f : 0.1f) with { A = here * twinkle }, index % 7 == 0 ? SparkShape.Star : SparkShape.Soft, angle);
        }

        Transform3D back = GlobalTransform.AffineInverse();

        for (int hero = 0; hero < Math.Min(Near.Count, streams); hero++)
        {
            Vector3 goal = back * Near[hero];

            for (int index = 0; index < stream; index++)
            {
                float share = Mathf.PosMod((time * 0.85f) + ((float)index / stream) + (hero * 0.13f), 1);
                float angle = (index * 2.4f) + (share * 4);
                float loose = 0.5f * MathF.Sin(share * MathF.PI) * (1 - (0.6f * share));
                Vector3 from = new(MathF.Sin(index * 2.4f) * 0.5f, 1 + (0.6f * MathF.Cos(index * 1.7f)), MathF.Cos(index * 2.4f) * 0.5f);
                Vector3 place = from.Lerp(goal, share * share * (3 - (2 * share))) + (new Vector3(MathF.Sin(angle), 0.8f + MathF.Cos(angle), MathF.Cos(angle * 0.7f)) * loose * 0.6f);
                motes.Add(place, (index % 4 == 0 ? 0.17f : 0.09f) * (1.15f - (0.6f * share)), glow.Lerp(gold, share) with { A = here * (index % 4 == 0 ? 0.5f : 1) * MathF.Min(MathF.Min(share * 6, (1 - share) * 8), 1) }, index % 4 == 0 ? SparkShape.Glow : SparkShape.Soft);
            }
        }

        motes.Finish();
    }
}
