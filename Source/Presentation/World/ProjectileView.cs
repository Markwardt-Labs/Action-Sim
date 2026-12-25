namespace Markwardt.ActionSim;

/// <summary>Something that flies: a bright core, a halo and the sparks it leaves behind.</summary>
internal sealed partial class ProjectileView : Node3D
{
    /// <summary>Builds the projectile.</summary>
    /// <param name="kind">What flies.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go.</param>
    public ProjectileView(ProjectileKind kind, IModelKit kit, EffectLayer effects)
    {
        this.kind = kind;
        this.effects = effects;
        (tint, size, shape) = kind switch
        {
            ProjectileKind.FrostShard => (new Color(0.55f, 0.9f, 1), 0.3f, SparkShape.Star),
            ProjectileKind.TideBolt => (new Color(0.3f, 0.85f, 1), 0.2f, SparkShape.Soft),
            ProjectileKind.TideBurst => (new Color(0.35f, 0.9f, 1), 0.46f, SparkShape.Soft),
            ProjectileKind.WispBolt => (new Color(1, 0.35f, 0.75f), 0.26f, SparkShape.Soft),
            _ => (new Color(0.8f, 0.3f, 1), 0.34f, SparkShape.Star)
        };
        spin = new Node3D();
        AddChild(spin);
        Material core = kit.Toon(Colors.White.Lerp(tint, 0.35f), 0, 2.6f, false);
        halo = new MeshInstance3D { Mesh = kit.Ball, MaterialOverride = kit.Effect("Aura"), Scale = Vector3.One * size * 1.9f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(halo);
        halo.SetInstanceShaderParameter("tint", tint);
        halo.SetInstanceShaderParameter("fill", 0.3f);
        halo.SetInstanceShaderParameter("edge", 1.4f);

        if (kind == ProjectileKind.FrostShard)
        {
            Part(kit.Lathe(new Vector2(0, -0.5f), new Vector2(0.16f, -0.15f), new Vector2(0.1f, 0.3f), new Vector2(0, 0.9f)), core, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), Vector3.Zero));
        }
        else if (kind == ProjectileKind.RegentStar)
        {
            Part(kit.Ball, kit.Toon(new Color(0.12f, 0.05f, 0.25f), 0, 0, false), new Transform3D(Basis.FromScale(Vector3.One * size * 0.8f), Vector3.Zero));

            for (int point = 0; point < 4; point++)
            {
                Part(kit.Lathe(new Vector2(0.07f, 0), new Vector2(0, 0.42f)), core, new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f * point), Vector3.Zero));
            }
        }
        else
        {
            Part(kit.Ball, core, new Transform3D(Basis.FromScale(Vector3.One * size), Vector3.Zero));
        }
    }

    private readonly ProjectileKind kind;
    private readonly EffectLayer effects;
    private readonly Node3D spin;
    private readonly MeshInstance3D halo;
    private readonly Color tint;
    private readonly Color turned = new(1, 0.9f, 0.5f);
    private readonly float size;
    private readonly SparkShape shape;
    private float owed;
    private float clock;

    /// <summary>The color of the projectile.</summary>
    public Color Tint { get; private set; }

    /// <summary>Shows the projectile as it is at this moment.</summary>
    /// <param name="state">What it does.</param>
    /// <param name="position">Where it is.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(ProjectileState state, Vector3 position, float delta)
    {
        clock += delta;
        Position = position;
        Tint = state.IsReflected ? turned : tint;
        halo.SetInstanceShaderParameter("tint", Tint);
        halo.SetInstanceShaderParameter("strength", 1.1f + (0.3f * MathF.Sin(clock * 30)));

        if (state.Velocity.LengthSquared() > 0.01f)
        {
            Vector3 ahead = state.Velocity.Normalized();
            spin.Basis = Basis.LookingAt(-ahead, MathF.Abs(ahead.Y) > 0.95f ? Vector3.Right : Vector3.Up) * new Basis(Vector3.Back, clock * (kind == ProjectileKind.RegentStar ? 7 : 0));
        }

        owed += delta * 70;

        while (owed >= 1)
        {
            owed -= 1;
            Vector3 drift = new(effects.Between(-0.6f, 0.6f), effects.Between(-0.6f, 0.6f), effects.Between(-0.6f, 0.6f));
            effects.Emit(position + (drift * size * 0.5f), (drift * 0.8f) - (state.Velocity * 0.06f), Tint, effects.Between(0.18f, 0.42f), size * effects.Between(0.35f, 0.7f), shape);
        }
    }

    /// <summary>Lets the projectile burst where it ends.</summary>
    public void Burst()
    {
        effects.Burst(Position, Tint, 12, 5, 0.4f, size * 0.6f, SparkShape.Star);
        effects.Shell(Position, Tint, size, size * 3.5f, 0.22f);
    }

    private void Part(Mesh mesh, Material material, Transform3D place)
        => spin.AddChild(new MeshInstance3D { Mesh = mesh, MaterialOverride = material, Transform = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
}
