namespace Markwardt.ActionSim;

/// <summary>
/// The airship. Whoever shows it puts it where it hovers and turns it the way it faces there, and leaves it there: how it comes through
/// the broken sky, lies in the air and leaves again is moved relative to that, from when its stage began.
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

        motes = new Motes(fitter.Kit, 60, 60);
        AddChild(motes);
    }

    private readonly Node3D ship = new();
    private readonly List<(MeshInstance3D Vane, int Side)> vanes = [];
    private readonly List<(MeshInstance3D Rope, MeshInstance3D Hook)> lines = [];
    private readonly MeshInstance3D tail;
    private readonly MeshInstance3D screw;
    private readonly IReadOnlyList<Vector3> winches;
    private readonly Motes motes;
    private readonly Color glow = new(0.62f, 0.95f, 0.85f);

    // Where the sky is broken, as seen from where the ship hovers, and where on the platform its hooks take hold, both along the axes of the world.
    private readonly Vector3 gap = new(-24, 27, -50);
    private readonly Vector3[] holds = [new(9.25f, -23.55f, 23.8f), new(2.43f, -23.55f, 22.2f)];
    private readonly float coming = 6.4f;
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

        // It shoots through the gap, much too fast, and has to brake; on its way out it goes slowly at first.
        float near = 1 - MathF.Pow(1 - come, 2.6f);
        float away = MathF.Pow(gone, 2.4f);
        Vector3 from = back * gap;
        Vector3 bow = back * new Vector3(14, -3, 8);
        Vector3 place = from.Lerp(Vector3.Zero, near) + (bow * MathF.Sin(near * MathF.PI) * 0.8f);
        Vector3 up = (back * new Vector3(6, 58, -30)) * away;
        Vector3 sway = new Vector3(0.35f * MathF.Sin(time * 0.31f), 0.45f * MathF.Sin(time * 0.47f), 0.3f * MathF.Sin(time * 0.23f)) * near;
        ship.Position = place + up + sway;
        float brake = MathF.Sin(MathF.Pow(come, 1.6f) * MathF.PI);
        Vector3 lean = new(
            (0.42f * (1 - near)) - (0.2f * brake) - (0.35f * MathF.Sin(MathF.Min(gone * 1.6f, 1) * MathF.PI * 0.5f)) + (0.018f * MathF.Sin(time * 0.53f)),
            (0.5f * (1 - near)) + (0.03f * MathF.Sin(time * 0.19f)) + (0.7f * away),
            (0.22f * brake) + (0.03f * MathF.Sin(time * 0.41f)));
        ship.Rotation = lean;
        ship.Scale = Vector3.One * (Mathf.Lerp(0.12f, 1, MathF.Min(near * 1.5f, 1)) * (1 - (0.75f * away)));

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
        Shed(age, state.Stage, near, from);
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

    // Splinters of the sky fall off it as it comes through.
    private void Shed(float age, int stage, float near, Vector3 from)
    {
        motes.Clear();

        for (int index = 0; index < 60 && stage == 0 && age is > 0 and < 6; index++)
        {
            float born = index * 0.035f;
            float life = (age - born) / 2.6f;

            if (life is <= 0 or >= 1)
            {
                continue;
            }

            float turn = index * 2.4f;
            Vector3 drift = new Vector3(MathF.Sin(turn), 0.4f - (life * 1.6f), MathF.Cos(turn)) * (3 + (index % 5)) * life * 1.6f;
            motes.Add(from + drift - (from * 0.3f * life), 0.5f + (0.3f * (index % 3)), new Color(0.86f, 0.8f, 1, MathF.Sin(life * MathF.PI) * 0.9f), index % 3 == 0 ? SparkShape.Star : SparkShape.Soft, turn);
        }

        motes.Finish();
    }
}
