namespace Markwardt.LingeringSky;

/// <summary>
/// The airship. Whoever shows it puts it where it hovers and turns it the way it faces there, and leaves it there: how it bursts through
/// the sky, lies in the air and leaves again is moved relative to that, from when its stage began.
/// </summary>
internal sealed partial class AirshipView : PropView
{
    /// <summary>Puts the airship together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The ship and its moving parts.</param>
    /// <param name="hooks">The hook at the end of a line.</param>
    /// <param name="builder">Knows where on the ship everything belongs.</param>
    public AirshipView(Fitter fitter, PaintedModel model, PaintedModel hooks, Skywright builder)
    {
        AddChild(ship);
        fitter.Fit(ship, model);

        foreach (Vector3 vane in builder.Vanes)
        {
            foreach (int side in new[] { 1, -1 })
            {
                vanes.Add((fitter.Fit(ship, model, side > 0 ? 1 : 2, vane with { X = vane.X * side }), side));
            }
        }

        tail = fitter.Fit(ship, model, 3, builder.Tail);
        screw = fitter.Fit(ship, model, 4, builder.Screw);
        winches = builder.Winches;

        foreach (Vector3 lamp in builder.Lamps)
        {
            fitter.Halo(ship, glow, 1.5f, lamp + new Vector3(0, 0, 0.35f), 0.55f);
            MeshInstance3D beam = new() { Mesh = fitter.Kit.Tube(0.5f, 9), MaterialOverride = fitter.Kit.Effect("Beam"), Position = lamp, Rotation = new Vector3((MathF.PI * 0.5f) + 0.5f, 0, MathF.Sign(lamp.X) * -0.12f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            ship.AddChild(beam);
            beam.SetInstanceShaderParameter("tint", glow);
            beam.SetInstanceShaderParameter("strength", 0.5f);
        }

        fitter.Lamp(ship, glow, 2.2f, 12, new Vector3(0, -1.4f, 9));

        for (int line = 0; line < winches.Count; line++)
        {
            MeshInstance3D rope = new() { Mesh = fitter.Kit.Tube(0.045f, 1), MaterialOverride = fitter.Kit.Coat(new Color(0.5f, 0.42f, 0.36f)) };
            AddChild(rope);
            lines.Add((rope, fitter.Fit(this, hooks)));
        }

        MeshInstance3D[] parts = [.. ship.GetChildren().OfType<MeshInstance3D>()];
        hull = [.. parts.Where(part => part.MaterialOverride is ShaderMaterial paint && paint.Shader == fitter.Kit.Shader("Piece"))];
        shine = [.. parts.Except(hull)];
        way = ((bow * MathF.PI) - gap).Normalized();
        AddChild(around);
        shards = new ShardFall(fitter.Kit, breaking, way, gap.Y + height) { Position = gap };
        around.AddChild(shards);
        motes = new Motes(fitter.Kit, 170, 160);
        around.AddChild(motes);
    }

    private readonly Node3D ship = new();
    private readonly Node3D around = new();
    private readonly SkyBreak breaking = new();
    private readonly List<(MeshInstance3D Vane, int Side)> vanes = [];
    private readonly List<(MeshInstance3D Rope, MeshInstance3D Hook)> lines = [];
    private readonly MeshInstance3D[] hull;
    private readonly MeshInstance3D[] shine;
    private readonly MeshInstance3D tail;
    private readonly MeshInstance3D screw;
    private readonly ShardFall shards;
    private readonly IReadOnlyList<Vector3> winches;
    private readonly Motes motes;
    private readonly Color glow = new(0.62f, 0.95f, 0.85f);

    // Where it bursts through the sky, as seen from where it hovers, how far it swoops toward the town on its way, and where on the platform its hooks take hold, all along the axes of the world. The first lies on the line from the camera to the hole that the sky has.
    private readonly Vector3 gap = new(-21.8f, 26.2f, -48.3f);
    private readonly Vector3 bow = new(-23, -8, 25);
    private readonly Vector3[] holds = [new(9.25f, -23.55f, 23.8f), new(2.43f, -23.55f, 22.2f)];
    private readonly Vector3 way;
    private readonly float height = 27;
    private readonly float length = 25;
    private readonly float looming = 1.05f;
    private readonly float coming = 6.4f;
    private readonly float through = 2.2f;
    private readonly float leaving = 9;
    private float? moored;

    /// <summary>Where the ship is now.</summary>
    public Vector3 Place => ToGlobal(ship.Position);

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        float time = tick * SimTime.Delta;
        float age = (tick - state.Since) * SimTime.Delta;
        Basis back = new(Vector3.Up, -state.Yaw);
        float come = state.Stage == 0 ? Math.Clamp(age / coming, 0, 1) : 1;
        float gone = state.Stage >= 2 ? Math.Clamp(age / leaving, 0, 1) : 0;
        Visible = state.Shown && (state.Stage != 0 || age >= 0) && gone < 1;
        around.Basis = back;

        // It shoots through the gap, much too fast, swoops down at the town and has to brake; on its way out it goes slowly at first.
        float near = Nearness(come);
        float away = MathF.Pow(gone, 2.4f);
        Vector3 up = (back * new Vector3(6, 58, -30)) * away;
        Vector3 sway = new Vector3(0.35f * MathF.Sin(time * 0.31f), 0.45f * MathF.Sin(time * 0.47f), 0.3f * MathF.Sin(time * 0.23f)) * near;

        // So far off it would look no larger than a bird, so it looms as it breaks in and has its own size by the time it is near. Its bag is far above its middle, and lies in the middle of the hole at first.
        float looms = 1 - Mathf.SmoothStep(0, 0.9f, near);
        ship.Position = (back * Course(near)) + up + sway - new Vector3(0, 8 * looms, 0);

        // Its prow follows its way until it turns to where it wants to lie.
        Vector3 pace = back * ((bow * MathF.PI * MathF.Cos(near * MathF.PI)) - gap);
        float steers = 1 - Mathf.SmoothStep(0.1f, 0.85f, near);
        float brake = MathF.Sin(MathF.Pow(come, 1.6f) * MathF.PI);
        float jolt = state.Stage == 0 ? MathF.Exp(-age * 1.6f) * 0.07f : 0;
        Vector3 lean = new(
            (steers * -MathF.Atan2(pace.Y, Heading.Flat(pace).Length())) - (0.16f * brake) - (0.35f * MathF.Sin(MathF.Min(gone * 1.6f, 1) * MathF.PI * 0.5f)) + (0.018f * MathF.Sin(time * 0.53f)) + (jolt * MathF.Sin(time * 31)),
            (steers * Heading.Of(pace)) + (0.03f * MathF.Sin(time * 0.19f)) + (0.7f * away),
            (0.14f * brake) - (0.4f * MathF.Sin(near * MathF.PI)) + (0.03f * MathF.Sin(time * 0.41f)) + (jolt * MathF.Sin(time * 23)));
        ship.Rotation = lean;
        ship.Scale = Vector3.One * (1 + (looming * looms)) * (1 - (0.75f * away));

        // The vanes scull, harder when it has somewhere to be.
        float haste = 1 + (1.6f * MathF.Max(1 - come, MathF.Min(gone * 4, 1)));

        for (int index = 0; index < vanes.Count; index++)
        {
            (MeshInstance3D vane, int side) = vanes[index];
            float beat = (time * 1.15f * haste) - (index / 2 * 1.1f);
            vane.Rotation = new Vector3(0.22f * MathF.Cos(beat), side * 0.24f * MathF.Sin(beat * 0.5f), side * (0.1f + (0.3f * MathF.Sin(beat))));
        }

        tail.Rotation = new Vector3(0, 0.3f * MathF.Sin(time * 0.7f), 0);
        screw.Rotation = new Vector3(0, 0, time * 2.4f * haste % MathF.Tau);
        Moor(state, back, time);
        Burst(state.Stage == 0 ? age : -1);
    }

    // The lines run down when it has come to rest. Whoever comes later finds them down.
    private void Moor(PropState state, Basis back, float time)
    {
        if (state.Stage == 0)
        {
            moored = 0;
        }
        else if (state.Stage == 1)
        {
            moored = moored switch { null => -100, 0 => time, _ => moored };
        }

        for (int index = 0; index < lines.Count; index++)
        {
            (MeshInstance3D rope, MeshInstance3D hook) = lines[index];
            float reach = state.Stage == 1 && moored is { } began ? Math.Clamp((time - began - (index * 0.35f)) / 1.1f, 0, 1) : 0;
            rope.Visible = hook.Visible = reach > 0;

            if (reach <= 0)
            {
                continue;
            }

            Vector3 top = ship.Transform * (winches[index] + new Vector3(0.55f, 0.72f, 0));
            Vector3 end = top.Lerp(back * holds[index], reach * reach);
            Vector3 way = end - top;
            Vector3 down = way.Normalized();
            Vector3 side = down.Cross(Vector3.Back).Normalized();
            rope.Transform = new Transform3D(new Basis(side, down, side.Cross(down)) * Basis.FromScale(new Vector3(1, way.Length(), 1)), top);
            hook.Transform = new Transform3D(new Basis(side, -down, side.Cross(-down)), end + (down * -0.55f));
        }
    }

    // How far it has come after a share of the time it takes, and where that is.
    private float Nearness(float come)
        => 1 - MathF.Pow(1 - come, 2.6f);

    private Vector3 Course(float near)
        => ((gap - (way * length)) * (1 - near)) + (bow * MathF.Sin(near * MathF.PI));

    // The sky bursts: only what is through it already is seen of the ship, and glass and mist fly ahead of it.
    private void Burst(float age)
    {
        bool isPassing = age >= 0 && age < through;
        Vector3 hole = isPassing ? GlobalPosition + gap : Vector3.Zero;
        Vector4 veil = isPassing ? new Vector4(way.X, way.Y, way.Z, way.Dot(hole)) : Vector4.Zero;
        Array.ForEach(hull, part => part.SetInstanceShaderParameter("veil", veil));
        Array.ForEach(shine, part => part.Visible = !isPassing || age > 0.4f);
        shards.Show(age);
        motes.Clear();

        if (age is >= 0 and < 8)
        {
            Spray(age);
        }

        motes.Finish();
    }

    private void Spray(float age)
    {
        float flash = breaking.Flash(age);
        motes.Add(gap, 30, new Color(0.92f, 0.78f, 1, flash * flash * 0.8f));
        motes.Add(gap, 40 + (age * 60), new Color(0.8f, 0.58f, 1, flash * 0.6f), SparkShape.Star, 0.3f);

        // Mist is torn along from outside, out through the hole and then behind the ship.
        for (int index = 0; index < 44; index++)
        {
            float life = age / (1.6f + (index % 5 * 0.4f));
            float turn = index * 2.4f;
            Vector3 outward = new Vector3(MathF.Sin(turn), MathF.Cos(turn), 0.3f * MathF.Sin(turn * 1.7f)) * (9 + (index % 7 * 3));
            Puff(gap + (((way * (10 + (index % 4 * 7))) + outward) * (1 - MathF.Exp(-age * 2.2f))), 5 + (life * 9), life, 0.2f, turn);
        }

        for (int index = 0; index < 56; index++)
        {
            float born = 0.12f + (index * 0.055f);
            float life = (age - born) / 2.2f;
            float turn = index * 2.4f;
            Vector3 aside = new Vector3(MathF.Sin(turn), MathF.Cos(turn), MathF.Sin(turn * 1.7f)) * (2 + (index % 3) + (life * 3));
            Puff(Course(Nearness(born / coming)) - (way * 12) + aside, 3 + (life * 6), life, 0.22f, turn);
        }

        for (int index = 0; index < 64; index++)
        {
            float life = (age - (index * 0.05f)) / 3.2f;
            float turn = index * 2.4f;
            Vector3 drift = new Vector3(MathF.Sin(turn) * 1.4f, 0.5f - (life * 2.2f), MathF.Cos(turn)) * (5 + (index % 6 * 2)) * life * 2;
            float gleam = MathF.Sin(Math.Clamp(life, 0, 1) * MathF.PI) * (0.55f + (0.45f * MathF.Sin((age * 9) + index)));
            motes.Add(gap + (way * (index % 8 * 4 * life)) + drift, 0.6f + (0.35f * (index % 3)), new Color(1, 0.92f, 1, gleam), SparkShape.Star, turn);
        }
    }

    private void Puff(Vector3 place, float size, float life, float strength, float turn)
        => motes.Add(place, size, new Color(0.42f, 0.27f, 0.58f, life is > 0 and < 1 ? strength * MathF.Pow(1 - life, 1.5f) * MathF.Min(1, life * 12) : 0), SparkShape.Soft, turn);
}
