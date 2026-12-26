namespace Markwardt.ActionSim;

/// <summary>
/// A part of the train under way. Whoever shows it may put it anywhere: it takes its place in the world by itself, from the course of
/// the rails and from when it began to move, as long as what it hangs on stands at the origin. Off the rails it lays rails of light
/// for itself.
/// </summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="run">The way the train takes.</param>
/// <param name="build">Builds a part of the train.</param>
internal sealed partial class TrainView(Fitter fitter, TrainRun run, Func<TrainPart, TrainBody> build) : PropView
{
    private readonly List<MeshInstance3D> rings = [];
    private readonly float[] gates = [0, 1.9f, 4.4f];
    private readonly ImmediateMesh ribbon = new();
    private readonly Color glow = new(1, 0.83f, 0.5f);
    private readonly Color mist = new(0.86f, 0.88f, 1);
    private readonly float gauge = 0.98f;
    private readonly float pitch = 1.3f;
    private TrainBody? body;
    private ShaderMaterial? light;
    private Motes? motes;

    /// <summary>Where this part of the train is now, which is what a camera that follows it looks at.</summary>
    public Vector3 Place { get; private set; }

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        float seconds = (tick - state.Since) * SimTime.Delta;
        float behind = state.Kind == PropKind.Engine ? 0 : state.Variant == 0 ? 10 : 20;
        TrainBody shown = body ?? Build(state);
        Visible = state.Shown;
        Transform3D back = Transform.AffineInverse();
        Transform3D at = run.At(seconds, behind);
        Place = at.Origin;

        // Rails have joints, over which each part rocks in its turn. In the air it sways like a boat.
        float gone = run.Gone(seconds);
        float aloft = Math.Clamp((seconds - run.RailTime - (behind / 14)) / 1.5f, 0, 1);
        float haste = Math.Clamp(gone / 20, 0, 1);
        float rock = haste * (1 - aloft) * 0.006f * MathF.Sin((gone - behind) * 1.1f);
        float roll = aloft * 0.035f * MathF.Sin((seconds * 1.1f) - (behind * 0.12f));
        at.Basis *= new Basis(Vector3.Back, rock + roll) * new Basis(Vector3.Right, aloft * 0.02f * MathF.Sin((seconds * 1.4f) - (behind * 0.15f)));
        shown.Transform = back * at;
        shown.Dress(story.TrainColor, story.TrainName);
        shown.Shine(1, tick);
        shown.Roll(gone);

        if (state.Kind == PropKind.Engine)
        {
            Lay(back, seconds);
            Break(back, seconds);
        }
    }

    private TrainBody Build(PropState state)
    {
        body = build(state.Kind == PropKind.Engine ? TrainPart.Engine : state.Variant == 0 ? TrainPart.Coach : TrainPart.Van);
        AddChild(body);

        if (state.Kind == PropKind.Engine)
        {
            light = new ShaderMaterial { Shader = fitter.Kit.Shader("Trail") };
            light.SetShaderParameter("tint", glow);
            AddChild(new MeshInstance3D { Mesh = ribbon, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(Vector3.One * -400, Vector3.One * 800) });
            motes = new Motes(fitter.Kit, 270, 400);
            AddChild(motes);

            foreach (float _ in gates)
            {
                MeshInstance3D ring = new() { Mesh = fitter.Kit.Disc, MaterialOverride = fitter.Kit.Effect("Ring"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                AddChild(ring);
                ring.SetInstanceShaderParameter("tint", mist);
                ring.SetInstanceShaderParameter("inner", 0.4f);
                rings.Add(ring);
            }
        }

        return body;
    }

    // Two rails of light that begin where the iron ones are left, reach a little ahead of the engine and fade away behind the last car.
    private void Lay(Transform3D back, float seconds)
    {
        ribbon.ClearSurfaces();
        motes!.Clear();
        float lead = 0.6f;
        float first = run.RailTime - 0.3f;
        float last = seconds + lead;
        float tail = MathF.Max(first, seconds - 5.2f);

        if (last <= first)
        {
            return;
        }

        int count = 56;

        foreach (int side in new[] { -1, 1 })
        {
            foreach (float turn in new[] { 0, MathF.PI * 0.5f })
            {
                ribbon.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip, light);

                for (int index = 0; index <= count; index++)
                {
                    float share = (float)index / count;
                    float then = Mathf.Lerp(tail, last, share);
                    Transform3D at = back * run.At(then);
                    float bright = MathF.Pow(MathF.Min(share * 1.8f, 1), 1.5f) * Math.Clamp((1 - share) * 9, 0, 1) * Math.Clamp((then - first) * 2, 0, 1);
                    Vector3 half = at.Basis * new Vector3(MathF.Cos(turn) * 0.14f, MathF.Sin(turn) * 0.14f, 0);
                    Vector3 middle = at * new Vector3(side * gauge, 0.02f, 0);
                    ribbon.SurfaceSetColor(new Color(1, 1, 1, bright * 0.9f));
                    ribbon.SurfaceSetUV(new Vector2(share, 0.25f));
                    ribbon.SurfaceAddVertex(middle - half);
                    ribbon.SurfaceSetUV(new Vector2(share, 0.92f));
                    ribbon.SurfaceAddVertex(middle + half);
                }

                ribbon.SurfaceEnd();
            }
        }

        // Between them lie ties of light, one by one, which let go and drift off once the train has passed.
        float speed = 14;
        int newest = (int)MathF.Floor((last - first) * speed / pitch);

        for (int tie = newest; tie > newest - 60 && tie >= 0; tie--)
        {
            float then = first + (tie * pitch / speed);
            float age = last - then;
            float fade = Math.Clamp(age * 5, 0, 1) * MathF.Pow(Math.Clamp(1 - (age / 5.4f), 0, 1), 1.2f);
            Transform3D at = back * run.At(then);
            float loose = MathF.Max(age - 2.3f, 0);
            float phase = tie * 2.4f;

            foreach (float across in new[] { -0.6f, 0, 0.6f })
            {
                Vector3 drift = new Vector3(MathF.Sin(phase + across), -0.6f - (0.4f * MathF.Cos(phase)), MathF.Cos(phase * 1.7f)) * loose * loose * 0.3f;
                motes.Add(at * new Vector3(across, -0.05f, 0) + drift, 0.13f + (loose * 0.06f), glow with { A = fade * 0.3f * (1 + MathF.Min(loose, 1)) }, tie % 5 == 0 && loose > 0 ? SparkShape.Star : SparkShape.Soft);
            }
        }
    }

    // Where it leaves the rails, and twice more on its way up, it goes through the mist, which opens before it in rings.
    private void Break(Transform3D back, float seconds)
    {
        for (int gate = 0; gate < gates.Length; gate++)
        {
            float then = run.RailTime + gates[gate];
            float age = seconds - then + 0.25f;
            float share = Math.Clamp(age / 2.6f, 0, 1);
            MeshInstance3D ring = rings[gate];
            ring.Visible = share is > 0 and < 1;
            Transform3D at = back * run.At(then);
            Vector3 middle = at * new Vector3(0, 1.9f, 3.5f);

            if (ring.Visible)
            {
                float size = Mathf.Lerp(1.6f, 8 + (gate * 1.5f), 1 - MathF.Pow(1 - share, 2.6f));
                ring.Transform = new Transform3D(at.Basis * new Basis(Vector3.Right, MathF.PI * 0.5f) * Basis.FromScale(Vector3.One * size), middle);
                ring.SetInstanceShaderParameter("strength", 0.75f * (1 - share));
            }

            for (int puff = 0; puff < 26 && share is > 0 and < 1; puff++)
            {
                float angle = (MathF.Tau * puff / 26) + (gate * 0.4f);
                float reach = Mathf.Lerp(1.8f, 6.5f + (puff % 3), 1 - MathF.Pow(1 - share, 2));
                Vector3 place = middle + (at.Basis * new Vector3(MathF.Sin(angle) * reach, MathF.Cos(angle) * reach * 0.9f, -share * 2.5f * (puff % 2)));
                motes!.Add(place, 1.1f + (share * 2.3f), mist with { A = 0.36f * MathF.Sin(MathF.Sqrt(share) * MathF.PI) }, SparkShape.Glow);
            }
        }

        motes!.Finish();
    }
}
