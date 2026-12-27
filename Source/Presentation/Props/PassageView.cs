namespace Markwardt.LingeringSky;

/// <summary>
/// A way that leads elsewhere. For variants zero to two it is an arch of mist through which one sees where it goes, and at stage one,
/// when nothing is left to do there, only a thin haze stays. Variant three is the step of the train: a warm light from the door of a
/// car, which is behind it.
/// </summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="pick">Gets what one sees through a passage for a variant.</param>
internal sealed partial class PassageView(Fitter fitter, Func<int, PaintedModel> pick) : PropView
{
    private readonly Color[] tints = [new(0.7f, 0.87f, 0.88f), new(0.93f, 0.88f, 0.66f), new(0.86f, 0.74f, 0.92f), new(1, 0.82f, 0.5f)];
    private int? variant;
    private Node3D? body;
    private MeshInstance3D? view;
    private MeshInstance3D? pool;
    private MeshInstance3D? halo;
    private OmniLight3D? lamp;
    private Motes? motes;
    private Glimmer? glimmer;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;

        if (variant != state.Variant)
        {
            Build(Math.Clamp(state.Variant, 0, tints.Length - 1));
            variant = state.Variant;
        }

        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float share = Math.Clamp(age / 1.6f, 0, 1);
        share = share * share * (3 - (2 * share));
        motes!.Clear();

        if (state.Variant >= 3)
        {
            Invite(time, state.Stage == 0 ? share : 1 - share);
        }
        else
        {
            Loom(time, state.Stage == 0 ? share : 1, state.Stage == 0 ? 1 : 1 - share);
        }

        motes.Finish();
        glimmer!.Show(state.Verb != Verb.None, state.Position, tick);
    }

    private void Build(int look)
    {
        body?.QueueFree();
        body = new Node3D();
        AddChild(body);
        Color tint = tints[look];
        view = null;

        if (look < 3)
        {
            PaintedModel model = pick(look);
            ShaderMaterial mist = new() { Shader = fitter.Kit.Shader("Passage") };
            mist.SetShaderParameter("picture", model.Picture);
            mist.SetShaderParameter("noise", fitter.Kit.Noise);
            view = new MeshInstance3D { Mesh = model.Part(), MaterialOverride = mist, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            body.AddChild(view);
            view.SetInstanceShaderParameter("tint", tint);
        }

        pool = new MeshInstance3D { Mesh = fitter.Kit.Disc, MaterialOverride = fitter.Kit.Effect("Pool"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Position = new Vector3(0, 0.025f, look < 3 ? 0 : 0.15f), Scale = new Vector3(look < 3 ? 2.4f : 1.6f, 1, look < 3 ? 1.6f : 1.3f) };
        body.AddChild(pool);
        pool.SetInstanceShaderParameter("tint", tint);
        halo = fitter.Halo(body, tint, look < 3 ? 2 : 1.15f, look < 3 ? new Vector3(0, 1.5f, -0.2f) : new Vector3(0, 1.35f, -0.42f), 0.2f);
        lamp = fitter.Lamp(body, tint, 1, look < 3 ? 5 : 4, look < 3 ? new Vector3(0, 1.4f, 0.8f) : new Vector3(0, 1.5f, 0.1f));
        motes = new Motes(fitter.Kit, 100, 6);
        body.AddChild(motes);
        glimmer = new Glimmer(body, fitter, new Vector3(0, 1.3f, 0.1f), look < 3 ? new Vector3(1, 1.2f, 0.1f) : new Vector3(0.45f, 0.9f, 0.1f));
    }

    // Mist stands in an arch and rolls slowly up along both its sides, and out over the ground at its feet.
    private void Loom(float time, float here, float open)
    {
        Color tint = tints[Math.Clamp(variant ?? 0, 0, 2)];
        view!.SetInstanceShaderParameter("strength", here * Mathf.Lerp(0.34f, 1, open));
        view.SetInstanceShaderParameter("open", open);
        view.Scale = new Vector3(0.55f + (0.45f * here), 0.75f + (0.25f * here), 1);
        pool!.SetInstanceShaderParameter("strength", here * open * 0.9f);
        halo!.SetInstanceShaderParameter("strength", here * open * 0.16f);
        lamp!.LightEnergy = here * open * 0.9f;
        int puffs = 44;

        for (int puff = 0; puff < puffs; puff++)
        {
            int side = puff % 2 == 0 ? -1 : 1;
            float share = Mathf.PosMod((time * 0.035f) + ((float)puff / puffs), 1);
            float angle = share * MathF.PI * 0.5f;
            float wander = 0.09f * MathF.Sin((time * 0.6f) + (puff * 1.9f));
            Vector3 place = new(side * ((MathF.Cos(angle * angle * 0.64f) * 1.33f) + wander), (MathF.Sin(angle) * 2.95f) + 0.05f + wander, 0.16f * MathF.Sin(puff * 2.7f));
            float fade = Math.Clamp(share * 8, 0, 1) * Math.Clamp((1 - share) * 5, 0, 1);
            Color shade = tint.Lerp(Colors.White, 0.35f * (puff % 3) / 2f).Darkened(0.1f * (puff % 4));
            motes!.Add(place, 0.38f + (0.17f * (puff % 4)), shade with { A = here * fade * (0.2f + (0.36f * open)) }, SparkShape.Glow, 0, 0.2f);
        }

        for (int wisp = 0; wisp < 14; wisp++)
        {
            float share = Mathf.PosMod((time * 0.08f) + (wisp / 14f), 1);
            float angle = wisp * 2.4f;
            Vector3 place = new(MathF.Sin(angle) * (0.5f + (share * 1.5f)), 0.12f, (MathF.Cos(angle) * (0.2f + (share * 1.1f))) + 0.1f);
            motes!.Add(place, 0.3f + (0.4f * share), tint with { A = here * (0.12f + (0.2f * open)) * MathF.Sin(share * MathF.PI) }, SparkShape.Glow, 0, 0.8f);
        }

        // What is on the other side lets a few lights through.
        for (int light = 0; light < 18 && open > 0; light++)
        {
            float share = Mathf.PosMod((time * 0.16f) + (light * 0.381f), 1);
            float across = MathF.Sin(light * 2.4f) * 0.95f;
            motes!.Add(new Vector3(across, 0.3f + (2.2f * (light % 7) / 6f) + (share * 0.4f), 0.1f + (share * 1.2f)), 0.032f, Colors.White.Lerp(tint, 0.4f) with { A = here * open * 0.85f * MathF.Sin(share * MathF.PI) }, light % 4 == 0 ? SparkShape.Star : SparkShape.Soft);
        }
    }

    // The door of the car stands open for whoever wants to come along, and light falls out onto the platform.
    private void Invite(float time, float here)
    {
        float breath = here * (0.9f + (0.1f * MathF.Sin(time * 1.7f)));
        pool!.SetInstanceShaderParameter("strength", breath * 1.1f);
        halo!.SetInstanceShaderParameter("strength", breath * 0.42f);
        lamp!.LightEnergy = breath * 1.4f;

        for (int light = 0; light < 26; light++)
        {
            // Motes drift from the platform up into the door.
            float share = Mathf.PosMod((time * 0.2f) + (light * 0.381f), 1);
            float angle = light * 2.4f;
            Vector3 from = new(MathF.Sin(angle) * 0.85f, 0.08f, 0.35f + (0.6f * MathF.Cos(angle)));
            Vector3 to = new(0.22f * MathF.Sin(angle * 2), 1.2f + (0.5f * MathF.Cos(angle * 3)), -0.45f);
            Vector3 place = from.Lerp(to, share * share) + new Vector3(0, 0.35f * MathF.Sin(share * MathF.PI), 0);
            motes!.Add(place, 0.026f + (0.01f * (light % 3)), tints[3] with { A = here * 0.9f * MathF.Sin(share * MathF.PI) }, light % 5 == 0 ? SparkShape.Star : SparkShape.Soft, angle);
        }
    }
}
