namespace Markwardt.LingeringSky;

/// <summary>An effect that stays in a place for a while: rings of fire, storms, domes, whirlpools and waves.</summary>
internal sealed partial class ZoneView : Node3D
{
    /// <summary>Builds the zone.</summary>
    /// <param name="definition">What kind of zone it is.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go.</param>
    public ZoneView(ZoneDefinition definition, IModelKit kit, EffectLayer effects)
    {
        this.definition = definition;
        this.kit = kit;
        this.effects = effects;
        reach = definition.Hit?.Radius ?? definition.Range;
        Tint = definition.Kind switch
        {
            ZoneKind.FlareRing => new Color(1, 0.5f, 0.15f),
            ZoneKind.VoltStorm => new Color(1, 0.95f, 0.4f),
            ZoneKind.MendBloom => new Color(0.45f, 1, 0.55f),
            ZoneKind.PullVortex => new Color(0.6f, 0.35f, 1),
            ZoneKind.MirrorDome or ZoneKind.MirrorBurst => new Color(0.6f, 0.85f, 1),
            ZoneKind.SurgeBurst => new Color(1, 0.85f, 0.4f),
            ZoneKind.Crash => new Color(1, 0.75f, 0.45f),
            ZoneKind.ShineWave => new Color(0.72f, 0.9f, 1),
            ZoneKind.WingBurst => new Color(0.55f, 0.72f, 1),
            _ => new Color(1, 0.3f, 0.6f)
        };

        if (definition.Kind is ZoneKind.FlareRing or ZoneKind.VoltStorm or ZoneKind.MendBloom or ZoneKind.PullVortex or ZoneKind.Shockwave or ZoneKind.TollWave or ZoneKind.ShineWave)
        {
            disc = Shape(kit.Disc, "Ring");
            disc.Position = new Vector3(0, 0.06f, 0);
        }

        if (definition.Kind is ZoneKind.MirrorDome or ZoneKind.PullVortex)
        {
            shell = Shape(kit.Ball, "Aura");
        }

        if (definition.Kind is ZoneKind.TollWave or ZoneKind.ShineWave)
        {
            wall = Shape(kit.Tube(1, 1), "Beam");
            wall.SetInstanceShaderParameter("tint", Tint);
            wall.SetInstanceShaderParameter("jag", 0f);
        }

        if (definition.Kind == ZoneKind.FlareRing)
        {
            for (int index = 0; index < flames.Length; index++)
            {
                flames[index] = Shape(kit.Ball, "Aura");
                flames[index]?.SetInstanceShaderParameter("tint", Tint.Lerp(ember, 0.3f));
                flames[index]?.SetInstanceShaderParameter("fill", 0f);
                flames[index]?.SetInstanceShaderParameter("edge", -2f);
            }
        }
    }

    private readonly ZoneDefinition definition;
    private readonly IModelKit kit;
    private readonly EffectLayer effects;
    private readonly MeshInstance3D? disc;
    private readonly MeshInstance3D? shell;
    private readonly MeshInstance3D? wall;
    private readonly MeshInstance3D?[] flames = new MeshInstance3D?[3];
    private readonly Color ember = new(1, 0.8f, 0.4f);
    private readonly Color blaze = new(1, 0.25f, 0.08f);
    private readonly Color scrap = new(1, 0.82f, 0.4f);
    private readonly float reach;
    private float owed;
    private float clock;
    private int struck = -1;
    private bool isBegun;

    /// <summary>The color of the zone.</summary>
    public Color Tint { get; }

    /// <summary>Shows the zone as it is at this moment.</summary>
    /// <param name="state">What it does.</param>
    /// <param name="position">Where its middle is.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(ZoneState state, Vector3 position, double tick, float delta)
    {
        clock += delta;
        Position = position;
        float time = MathF.Max(0, (float)(tick - state.StartTick));
        float life = MathF.Max(1, state.EndTick - state.StartTick);
        float share = Math.Clamp(time / life, 0, 1);
        float swell = MathF.Sin(MathF.PI * MathF.Sqrt(share));
        Vector3 ground = position with { Y = 0.05f + (definition.Kind is ZoneKind.TollWave or ZoneKind.ShineWave or ZoneKind.WingBurst ? position.Y : 0) };
        owed += delta;

        if (!isBegun)
        {
            isBegun = true;
            Begin(position, ground);
        }

        switch (definition.Kind)
        {
            case ZoneKind.FlareRing:
                Ring(reach, 0.7f, swell, 0, 0);

                for (int index = 0; index < flames.Length; index++)
                {
                    flames[index]?.Position = Flame(index, clock);
                    flames[index]?.Scale = Vector3.One * 0.45f * swell;
                    Burn(position, index, 150);
                }

                owed = 0;
                break;

            case ZoneKind.VoltStorm:
                Ring(reach, 0.75f, swell, 0, 0);
                Strike(time, ground);
                break;

            case ZoneKind.MendBloom:
                Ring(Mathf.Lerp(0.6f, 3, share), 0.75f, (1 - share) * 1.2f, 0, 0);
                Scatter(position, 2.2f, new Vector3(0, 2.4f, 0), 0.8f, 0.1f, 60, SparkShape.Star);
                break;

            case ZoneKind.PullVortex:
                Ring(reach * 1.25f, 0.05f, swell, 5, clock * 7);
                shell?.Position = new Vector3(0, 1.1f, 0);
                shell?.Scale = Vector3.One * (0.75f + (0.1f * MathF.Sin(clock * 12))) * MathF.Min(1, swell * 3);
                shell?.SetInstanceShaderParameter("tint", Tint);
                shell?.SetInstanceShaderParameter("fill", 0f);
                shell?.SetInstanceShaderParameter("edge", -2f);
                Gather(position + new Vector3(0, 1.1f, 0), reach * 1.4f, 50);
                break;

            case ZoneKind.MirrorDome:
                shell?.Position = new Vector3(0, 0.9f, 0);
                shell?.Scale = Vector3.One * 1.55f * MathF.Min(1, time / 3);
                shell?.SetInstanceShaderParameter("tint", Tint);
                shell?.SetInstanceShaderParameter("fill", 0.1f);
                shell?.SetInstanceShaderParameter("edge", 2.4f);
                shell?.SetInstanceShaderParameter("strength", (0.9f + (0.25f * MathF.Sin(clock * 20))) * (1 - (share * share)));
                break;

            case ZoneKind.Shockwave:
                float radius = MathF.Max(definition.WaveSpeed * time * SimTime.Delta, 0.3f);
                Ring(radius + 0.5f, 1 - (1.1f / (radius + 0.5f)), 1.5f * (1 - (share * share)), 0, 0);
                Rim(ground, radius, 120);
                break;

            case ZoneKind.TollWave or ZoneKind.ShineWave:
                // A low wall of light, so that everybody sees that it has to be jumped and how high.
                float wide = MathF.Max(definition.WaveSpeed * time * SimTime.Delta, 0.3f);
                float left = 1 - (share * share);
                Ring(wide + 0.35f, 1 - (0.8f / (wide + 0.35f)), 1.6f * left, 0, 0);
                wall?.Scale = new Vector3(wide, 0.55f * MathF.Sqrt(left), wide);
                wall?.SetInstanceShaderParameter("strength", 2.2f * left);
                Rim(ground, wide, 50 + (wide * 22));
                break;
        }
    }

    // What happens once, at the moment the zone appears.
    private void Begin(Vector3 position, Vector3 ground)
    {
        Vector3 middle = position + new Vector3(0, 0.9f, 0);

        switch (definition.Kind)
        {
            case ZoneKind.FlareRing:
                effects.Ring(ground, Tint, 0.5f, reach, 0.35f);
                effects.Light(middle, Tint, 3, 9, 0.7f);
                break;

            case ZoneKind.MendBloom:
                effects.Shell(middle, Tint, 0.4f, 2.4f, 0.6f);
                effects.Pillar(ground, Tint, 0.9f, 5, 0.7f);
                effects.Light(middle, Tint, 2.5f, 8, 0.7f);
                break;

            case ZoneKind.MirrorBurst:
                effects.Shell(middle, Tint, 1.5f, reach, 0.4f);
                effects.Ring(ground, Tint, 1, reach, 0.4f);
                effects.Burst(middle, Tint, 30, 12, 0.5f, 0.16f, SparkShape.Star);
                effects.Light(middle, Tint, 4, 12, 0.4f);
                break;

            case ZoneKind.SurgeBurst:
                effects.Shell(middle, Tint, 0.6f, reach, 0.5f);
                effects.Ring(ground, Tint, 0.6f, reach, 0.5f);
                effects.Pillar(ground, Tint, 1.2f, 9, 0.6f);
                effects.Burst(middle, Tint, 40, 13, 0.7f, 0.17f, SparkShape.Star);
                effects.Light(middle, Tint, 5, 14, 0.5f);
                break;

            case ZoneKind.RevengeBurst:
                effects.Shell(middle, Tint, 0.4f, reach, 0.45f);
                effects.Ring(ground, Tint, 0.5f, reach, 0.45f);
                effects.Burst(middle, Tint, 36, 12, 0.6f, 0.18f);
                effects.Light(middle, Tint, 5, 14, 0.5f);
                break;

            case ZoneKind.Crash:
                effects.Ring(ground, Tint, 0.8f, reach, 0.5f, 0.6f);
                effects.Ring(ground, Colors.White, 0.4f, reach * 0.7f, 0.3f);
                effects.Burst(ground, Tint, 46, 11, 0.8f, 0.24f, SparkShape.Glow, 14, 1.2f);
                effects.Light(middle, Tint, 4, 14, 0.4f);
                break;

            case ZoneKind.Shockwave:
                effects.Burst(ground, Tint, 18, 7, 0.5f, 0.2f, SparkShape.Glow, 10, 1);
                break;

            case ZoneKind.TollWave:
                effects.Burst(ground, Tint, 22, 6, 0.6f, 0.2f, SparkShape.Glow, 9, 1);
                effects.Shell(middle, Tint, 0.4f, 2.2f, 0.35f);
                effects.Light(middle, Tint, 3, 9, 0.4f);
                break;

            case ZoneKind.ShineWave:
                effects.Pillar(ground, Tint, 1.1f, 8, 0.5f, 0.4f);
                effects.Burst(ground, Tint, 40, 9, 0.8f, 0.16f, SparkShape.Star, 8, 1);
                effects.Burst(ground, scrap, 14, 7, 0.9f, 0.13f, SparkShape.Star, 10, 1.2f);
                effects.Light(middle, Tint, 4, 12, 0.5f);
                break;

            case ZoneKind.WingBurst:
                effects.Ring(ground, Tint, 0.6f, reach, 0.45f, 0.6f);
                effects.Ring(middle, Colors.White, 0.5f, reach * 0.8f, 0.32f, 0.85f);
                effects.Shell(middle, Tint, 0.5f, reach, 0.4f);
                effects.Burst(middle, Tint, 34, 12, 0.6f, 0.16f, SparkShape.Star);
                effects.Light(middle, Tint, 4, 12, 0.4f);
                break;
        }
    }

    private void Ring(float radius, float inner, float strength, float arms, float spin)
    {
        if (disc is not null)
        {
            disc.Scale = Vector3.One * MathF.Max(radius, 0.01f);
            disc.SetInstanceShaderParameter("tint", Tint);
            disc.SetInstanceShaderParameter("inner", inner);
            disc.SetInstanceShaderParameter("strength", strength);
            disc.SetInstanceShaderParameter("arms", arms);
            disc.SetInstanceShaderParameter("spin", spin);
        }
    }

    // A bolt for each blow of the storm, a little off the middle so that no two fall on the same spot.
    private void Strike(float time, Vector3 ground)
    {
        int due = time < definition.FirstHit - 2 ? -1 : Math.Min((int)((time - definition.FirstHit + 2) / Math.Max(definition.Interval, 1)), definition.Count - 1);

        while (struck < due)
        {
            struck++;
            float angle = struck * 2.4f;
            Vector3 foot = ground + new Vector3(MathF.Sin(angle) * reach * 0.3f, 0, MathF.Cos(angle) * reach * 0.3f);
            effects.Pillar(foot, Tint, 0.75f, 16, 0.3f, 1.1f);
            effects.Pillar(ground, Colors.White, 0.3f, 16, 0.18f, 1.4f);
            effects.Ring(foot, Tint, 0.4f, reach, 0.3f, 0.7f);
            effects.Burst(foot + new Vector3(0, 0.3f, 0), Tint, 16, 9, 0.4f, 0.14f, SparkShape.Star, 12, 0.8f);
            effects.Light(foot + new Vector3(0, 1.5f, 0), Tint, 6, 13, 0.25f);
        }
    }

    // Where one of the flames of a ring of fire is, seen from its middle.
    private Vector3 Flame(int index, float time)
    {
        float angle = (time * 9) + (MathF.Tau * index / flames.Length);
        return new Vector3(MathF.Sin(angle) * reach * 0.8f, 0.95f + (MathF.Sin((time * 5) + index) * 0.2f), MathF.Cos(angle) * reach * 0.8f);
    }

    // The trail of one flame, spread over the way it came since the last frame. All of them burn at once, so what is owed is settled after the last one.
    private void Burn(Vector3 middle, int index, float rate)
    {
        for (float due = owed * rate; due >= 1 || effects.Between(0, 1) < due; due -= 1)
        {
            Vector3 from = middle + Flame(index, clock - (owed * effects.Between(0, 1)));
            effects.Emit(from, new Vector3(effects.Between(-0.5f, 0.5f), 1.4f, effects.Between(-0.5f, 0.5f)), Tint.Lerp(effects.Between(0, 1) < 0.4f ? ember : blaze, effects.Between(0, 0.8f)), effects.Between(0.24f, 0.46f), effects.Between(0.2f, 0.42f), SparkShape.Glow, -3);
        }
    }

    private void Scatter(Vector3 around, float spread, Vector3 velocity, float life, float size, float rate, SparkShape shape)
    {
        for (float due = owed * rate; due >= 1 || effects.Between(0, 1) < due; due -= 1)
        {
            float angle = effects.Between(0, MathF.Tau);
            float far = MathF.Sqrt(effects.Between(0, 1)) * spread;
            effects.Emit(around + new Vector3(MathF.Sin(angle) * far, effects.Between(0, 0.5f), MathF.Cos(angle) * far), velocity * effects.Between(0.5f, 1), Tint, life * effects.Between(0.6f, 1), size * effects.Between(0.6f, 1.2f), shape);
        }

        owed = 0;
    }

    private void Gather(Vector3 middle, float spread, float rate)
    {
        for (float due = owed * rate; due >= 1 || effects.Between(0, 1) < due; due -= 1)
        {
            float angle = effects.Between(0, MathF.Tau);
            Vector3 from = middle + new Vector3(MathF.Sin(angle) * spread, effects.Between(-0.8f, 1.2f), MathF.Cos(angle) * spread);
            effects.Emit(from, (middle - from) * 2.2f, Tint, 0.42f, 0.1f, SparkShape.Soft, 0, 0, 0, 2);
        }

        owed = 0;
    }

    private void Rim(Vector3 ground, float radius, float rate)
    {
        for (float due = owed * rate; due >= 1 || effects.Between(0, 1) < due; due -= 1)
        {
            float angle = effects.Between(0, MathF.Tau);
            Vector3 outward = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            effects.Emit(ground + (outward * radius), (outward * 3) + new Vector3(0, effects.Between(1, 3.5f), 0), Tint, 0.35f, 0.16f, SparkShape.Glow, 9);
        }

        owed = 0;
    }

    private MeshInstance3D Shape(Mesh mesh, string shader)
    {
        MeshInstance3D shape = new() { Mesh = mesh, MaterialOverride = kit.Effect(shader), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(shape);
        return shape;
    }
}
