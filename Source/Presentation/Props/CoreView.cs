namespace Markwardt.LingeringSky;

/// <summary>
/// The core of the engine, seen through the open hatch in the floor of its cab. Its place is on the platform beside the engine, where
/// whoever mends it stands, and it is turned as the engine is; the core itself is drawn where it lies in the engine. At stage zero it
/// is broken and dark. Then its frame is mended, then its glass, then it gets its key and begins to glow, and at stage four it is awake.
/// </summary>
internal sealed partial class CoreView : PropView
{
    /// <summary>Lays the core in its hollow.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The core in all its parts.</param>
    /// <param name="keys">The key of the mill.</param>
    /// <param name="builder">Knows where in the core everything belongs.</param>
    public CoreView(Fitter fitter, PaintedModel model, PaintedModel keys, Clockmaker builder)
    {
        AddChild(body);
        MeshInstance3D cradle = fitter.Fit(body, model);
        bent = fitter.Fit(body, model, 1);
        mended = fitter.Fit(body, model, 2);
        cracked = fitter.Fit(body, model, 3, builder.Heart);
        gold = fitter.Fit(body, model, 4, builder.Heart);
        heart = fitter.Fit(body, model, 5, builder.Heart);
        rings = [fitter.Fit(body, model, 6, builder.Heart), fitter.Fit(body, model, 6, builder.Heart)];
        rings[1].Scale = Vector3.One * 0.88f;
        key = fitter.Fit(body, keys, 0, new Vector3(0, 0.115f, 0.42f));
        key.Scale = Vector3.One * 0.5f;
        glass = new MeshInstance3D { Mesh = fitter.Kit.Ball, MaterialOverride = fitter.Kit.Effect("Aura"), Position = builder.Heart, Scale = Vector3.One * builder.Globe, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        body.AddChild(glass);
        glass.SetInstanceShaderParameter("tint", water);
        glass.SetInstanceShaderParameter("edge", 1.6f);
        glass.SetInstanceShaderParameter("fill", 0.12f);
        halo = fitter.Halo(body, glow, 0.95f, builder.Heart);
        lamp = fitter.Lamp(body, glow, 1, 4.5f, builder.Heart + new Vector3(0, 0.95f, 0));
        motes = new Motes(fitter.Kit, 50, 4) { Position = builder.Heart };
        body.AddChild(motes);
        glimmer = new Glimmer(body, fitter, builder.Heart, new Vector3(0.34f, 0.3f, 0.34f), cradle, mended, bent);
    }

    private readonly Node3D body = new() { Position = new Vector3(2.6f, 0.44f, -0.74f) };
    private readonly MeshInstance3D bent;
    private readonly MeshInstance3D mended;
    private readonly MeshInstance3D cracked;
    private readonly MeshInstance3D gold;
    private readonly MeshInstance3D heart;
    private readonly MeshInstance3D[] rings;
    private readonly MeshInstance3D key;
    private readonly MeshInstance3D glass;
    private readonly MeshInstance3D halo;
    private readonly OmniLight3D lamp;
    private readonly Motes motes;
    private readonly Glimmer glimmer;
    private readonly Color glow = new(1, 0.83f, 0.48f);
    private readonly Color water = new(0.66f, 0.92f, 0.95f);
    private readonly float[] lights = [0, 0, 0.22f, 0.6f, 1];
    private readonly float[] paces = [0, 0, 0, 0.35f, 1.5f];

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        int stage = Math.Clamp(state.Stage, 0, lights.Length - 1);
        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float share = Math.Clamp(age / 1.4f, 0, 1);

        // It hums: awake it breathes quickly, and just after its key is fitted it flutters like a lamp that has not caught yet.
        float breath = stage switch { 4 => 0.93f + (0.07f * MathF.Sin(time * 5.2f)), 3 => 0.8f + (0.2f * MathF.Sin(time * 1.9f) * MathF.Sin(time * 7.7f)), _ => 0.92f + (0.08f * MathF.Sin(time * 1.4f)) };
        float lit = Mathf.Lerp(lights[Math.Max(stage - 1, 0)], lights[stage], share) * breath;
        bent.Visible = stage < 1;
        mended.Visible = stage >= 1;
        cracked.Visible = stage < 2;
        gold.Visible = glass.Visible = heart.Visible = stage >= 2;
        key.Visible = stage >= 3;
        cracked.Rotation = new Vector3(stage == 0 ? 0.24f : 0, 0.5f, stage == 0 ? -0.2f : 0);
        gold.SetInstanceShaderParameter("lamps", 0.35f + (0.65f * lit));
        heart.SetInstanceShaderParameter("lamps", 0.1f + (0.9f * lit));
        heart.Scale = Vector3.One * (0.55f + (0.45f * lit));
        heart.Rotation = new Vector3(0, time * 0.8f % MathF.Tau, 0);
        glass.SetInstanceShaderParameter("strength", 0.5f + (0.2f * lit));
        halo.Visible = lamp.Visible = lit > 0.01f;
        halo.SetInstanceShaderParameter("strength", 0.36f * lit);
        lamp.LightEnergy = 1.1f * lit;

        // Broken, one of its rings has slid down over the claws. Mended they stand crosswise, and they turn once there is a key.
        float turn = time * paces[stage] % MathF.Tau;
        rings[1].Visible = stage >= 1;
        rings[0].Basis = stage == 0 ? new Basis(new Vector3(1, 0, 0.6f).Normalized(), 0.62f) : new Basis(Vector3.Up, turn) * new Basis(Vector3.Right, 1.12f);
        rings[1].Basis = (new Basis(Vector3.Up, -turn * 1.3f) * new Basis(Vector3.Back, 1.25f)).Scaled(Vector3.One * 0.88f);
        rings[0].Position = heart.Position - new Vector3(0, stage == 0 ? 0.13f : 0, 0);
        Draw(stage, time, lit);
        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }

    // It draws loose light toward itself from all around, as an engine does.
    private void Draw(int stage, float time, float lit)
    {
        motes.Clear();
        int count = stage switch { 4 => 48, 3 => 14, _ => 0 };

        for (int index = 0; index < count; index++)
        {
            float share = Mathf.PosMod((time * (stage == 4 ? 0.55f : 0.25f)) + (index * 0.381f), 1);
            float angle = (index * 2.4f) + (share * share * 5);
            float reach = Mathf.Lerp(1.5f, 0.2f, MathF.Pow(share, 0.7f));
            float level = 0.25f + (0.75f * (index % 7) / 6f);
            Vector3 place = new(MathF.Sin(angle) * reach, reach * level * 0.8f, MathF.Cos(angle) * reach);
            motes.Add(place, 0.03f + (0.012f * (index % 3)), (index % 3 == 0 ? water : glow) with { A = lit * 0.9f * MathF.Sin(share * MathF.PI) }, index % 6 == 0 ? SparkShape.Star : SparkShape.Soft, angle);
        }

        motes.Finish();
    }
}
