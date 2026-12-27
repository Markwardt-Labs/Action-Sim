namespace Markwardt.LingeringSky;

/// <summary>
/// Everything that flashes and fades: sparks, rings on the ground, shells of light, pillars and short lived lights. All of it is
/// drawn from pools that are made once, so that a busy fight allocates nothing.
/// </summary>
internal sealed partial class EffectLayer : Node3D
{
    /// <summary>Builds the pools.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public EffectLayer(IModelKit kit)
    {
        mesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            UseCustomData = true,
            Mesh = kit.Card,
            InstanceCount = sparks.Length,
            VisibleInstanceCount = 0
        };
        AddChild(new MultiMeshInstance3D
        {
            Multimesh = mesh,
            MaterialOverride = kit.Effect("Spark"),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            CustomAabb = new Aabb(new Vector3(-80, -20, -80), new Vector3(160, 120, 160))
        });
        rings = Pool(28, kit.Disc, kit.Effect("Ring"));
        shells = Pool(14, kit.Ball, kit.Effect("Aura"));
        pillars = Pool(14, kit.Tube(1, 1), kit.Effect("Beam"));

        for (int index = 0; index < lights.Length; index++)
        {
            lights[index] = new OmniLight3D { Visible = false, ShadowEnabled = false, OmniAttenuation = 1.4f };
            AddChild(lights[index]);
        }
    }

    private readonly MultiMesh mesh;
    private readonly Spark[] sparks = new Spark[1600];
    private readonly EffectShape[] rings;
    private readonly EffectShape[] shells;
    private readonly EffectShape[] pillars;
    private readonly OmniLight3D[] lights = new OmniLight3D[6];
    private readonly (float Age, float Life, float Energy)[] glows = new (float, float, float)[6];
    private readonly Random random = new(5);
    private int count;
    private int nextLight;

    /// <summary>Lets a single spark fly.</summary>
    /// <param name="position">Where it starts.</param>
    /// <param name="velocity">Where it flies.</param>
    /// <param name="color">Its color.</param>
    /// <param name="life">How many seconds it lasts.</param>
    /// <param name="size">Its radius.</param>
    /// <param name="shape">What it looks like.</param>
    /// <param name="gravity">How fast it falls faster.</param>
    /// <param name="drag">How fast it slows down.</param>
    /// <param name="grow">How much its radius grows every second.</param>
    /// <param name="stretch">How much longer than wide it is.</param>
    public void Emit(Vector3 position, Vector3 velocity, Color color, float life, float size, SparkShape shape = SparkShape.Soft, float gravity = 0, float drag = 0, float grow = 0, float stretch = 0)
    {
        if (count < sparks.Length)
        {
            sparks[count++] = new Spark(position, velocity, color, life, size, (float)shape, gravity, drag, grow, stretch, Between(0, MathF.Tau), Between(-3, 3));
        }
    }

    /// <summary>Scatters sparks in every direction.</summary>
    /// <param name="position">Where they start.</param>
    /// <param name="color">Their color.</param>
    /// <param name="amount">How many.</param>
    /// <param name="speed">How fast the fastest fly.</param>
    /// <param name="life">How many seconds the longest last.</param>
    /// <param name="size">Their radius.</param>
    /// <param name="shape">What they look like.</param>
    /// <param name="gravity">How fast they fall faster.</param>
    /// <param name="lift">How much they favor flying upward.</param>
    public void Burst(Vector3 position, Color color, int amount, float speed, float life, float size, SparkShape shape = SparkShape.Soft, float gravity = 0, float lift = 0)
    {
        for (int index = 0; index < amount; index++)
        {
            Vector3 way = new Vector3(Between(-1, 1), Between(-1, 1) + lift, Between(-1, 1)).Normalized();
            Emit(position + (way * size), way * speed * Between(0.35f, 1), color, life * Between(0.5f, 1), size * Between(0.6f, 1.2f), shape, gravity, 2.5f);
        }
    }

    /// <summary>Shows one large sprite that swells and fades, for the moment a blow lands. A flash that still shines close by gives way, since several on one spot would hide who fights there.</summary>
    /// <param name="position">Where.</param>
    /// <param name="color">Its color.</param>
    /// <param name="size">Its radius.</param>
    /// <param name="life">How many seconds it lasts.</param>
    /// <param name="shape">What it looks like.</param>
    public void Flash(Vector3 position, Color color, float size, float life, SparkShape shape = SparkShape.Star)
    {
        // Of all sparks only a flash grows.
        for (int index = count - 1; index >= 0; index--)
        {
            if (sparks[index].Grow > 0 && sparks[index].Position.DistanceTo(position) < 1)
            {
                sparks[index] = sparks[--count];
            }
        }

        Emit(position, Vector3.Zero, color, life, size * 0.6f, shape, 0, 0, size * 0.8f / MathF.Max(life, 0.01f));
    }

    /// <summary>Lets a ring spread.</summary>
    /// <param name="position">Its middle.</param>
    /// <param name="color">Its color.</param>
    /// <param name="from">The radius it starts with.</param>
    /// <param name="to">The radius it ends with.</param>
    /// <param name="life">How many seconds it lasts.</param>
    /// <param name="inner">Where its inner edge is, as a share of its radius.</param>
    /// <param name="facing">The direction it faces, or nothing for one that lies on the ground.</param>
    public void Ring(Vector3 position, Color color, float from, float to, float life, float inner = 0.8f, Vector3? facing = null)
    {
        EffectShape ring = Take(rings);
        ring.Start(position, color, from, to, life, facing is { } normal && normal.LengthSquared() > 0.0001f ? Facing(normal.Normalized()) : null);
        ring.Node.SetInstanceShaderParameter("inner", inner);
        ring.Node.SetInstanceShaderParameter("arms", 0f);
    }

    /// <summary>Lets a shell of light swell.</summary>
    /// <param name="position">Its middle.</param>
    /// <param name="color">Its color.</param>
    /// <param name="from">The radius it starts with.</param>
    /// <param name="to">The radius it ends with.</param>
    /// <param name="life">How many seconds it lasts.</param>
    /// <param name="fill">How bright its face is against its rim.</param>
    public void Shell(Vector3 position, Color color, float from, float to, float life, float fill = 0.12f)
    {
        EffectShape shell = Take(shells);
        shell.Start(position, color, from, to, life);
        shell.Node.SetInstanceShaderParameter("fill", fill);
        shell.Node.SetInstanceShaderParameter("edge", 2.2f);
    }

    /// <summary>Lets a pillar of light stand for a moment.</summary>
    /// <param name="position">Its foot.</param>
    /// <param name="color">Its color.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="height">Its height.</param>
    /// <param name="life">How many seconds it lasts.</param>
    /// <param name="jag">How jagged its core is.</param>
    public void Pillar(Vector3 position, Color color, float radius, float height, float life, float jag = 0)
    {
        EffectShape pillar = Take(pillars);
        pillar.Start(position, color, radius, radius * 0.5f, life, null, height);
        pillar.Node.SetInstanceShaderParameter("jag", jag);
    }

    /// <summary>Lights the surroundings up for a moment. A light that still shines close by gives way, since several at one place would burn it white.</summary>
    /// <param name="position">Where.</param>
    /// <param name="color">The color of the light.</param>
    /// <param name="energy">How bright it is.</param>
    /// <param name="range">How far it reaches.</param>
    /// <param name="life">How many seconds it lasts.</param>
    public void Light(Vector3 position, Color color, float energy, float range, float life)
    {
        int index = 0;

        while (index < lights.Length && !(lights[index].Visible && lights[index].Position.DistanceTo(position) < 2.5f))
        {
            index++;
        }

        index = index < lights.Length ? index : nextLight++ % lights.Length;
        lights[index].Position = position;
        lights[index].LightColor = color;
        lights[index].OmniRange = range;
        lights[index].LightEnergy = energy;
        lights[index].Visible = true;
        glows[index] = (0, life, energy);
    }

    /// <summary>Gets a random number for effects, which need not be the same for everyone.</summary>
    /// <param name="low">The least it can be.</param>
    /// <param name="high">The most it can be.</param>
    /// <returns>The number.</returns>
    public float Between(float low, float high)
        => low + ((float)random.NextDouble() * (high - low));

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float step = (float)delta;
        int index = 0;

        while (index < count)
        {
            ref Spark spark = ref sparks[index];
            spark.Age += step;

            if (spark.Age >= spark.Life)
            {
                sparks[index] = sparks[--count];
                continue;
            }

            spark.Velocity = (spark.Velocity * MathF.Exp(-spark.Drag * step)) - new Vector3(0, spark.Gravity * step, 0);
            spark.Position += spark.Velocity * step;
            float share = spark.Age / spark.Life;
            float size = MathF.Max(spark.Size + (spark.Grow * spark.Age), 0.001f);
            mesh.SetInstanceTransform(index, new Transform3D(Basis.FromScale(Vector3.One * size), spark.Position));
            mesh.SetInstanceColor(index, spark.Color with { A = spark.Color.A * (1 - (share * share)) });
            mesh.SetInstanceCustomData(index, new Color(spark.Turn + (spark.Spin * spark.Age), spark.Shape, spark.Stretch, 0));
            index++;
        }

        mesh.VisibleInstanceCount = count;
        Advance(rings, step);
        Advance(shells, step);
        Advance(pillars, step);

        for (int light = 0; light < lights.Length; light++)
        {
            if (lights[light].Visible)
            {
                glows[light].Age += step;
                float left = 1 - (glows[light].Age / MathF.Max(glows[light].Life, 0.01f));
                lights[light].Visible = left > 0;
                lights[light].LightEnergy = glows[light].Energy * MathF.Max(left, 0);
            }
        }
    }

    private EffectShape[] Pool(int size, Mesh shape, Material material)
    {
        EffectShape[] pool = new EffectShape[size];

        for (int index = 0; index < size; index++)
        {
            MeshInstance3D node = new() { Mesh = shape, MaterialOverride = material, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(node);
            pool[index] = new EffectShape(node);
        }

        return pool;
    }

    // The one that is free, or else the one that has the least left to show.
    private EffectShape Take(EffectShape[] pool)
    {
        EffectShape best = pool[0];

        foreach (EffectShape shape in pool)
        {
            if (!shape.Node.Visible)
            {
                return shape;
            }

            if (shape.Life - shape.Age < best.Life - best.Age)
            {
                best = shape;
            }
        }

        return best;
    }

    private void Advance(EffectShape[] pool, float step)
    {
        foreach (EffectShape shape in pool)
        {
            shape.Advance(step);
        }
    }

    // A basis whose Y axis, which a disc faces along, points in a direction.
    private Basis Facing(Vector3 normal)
    {
        Vector3 side = MathF.Abs(normal.Y) > 0.95f ? normal.Cross(Vector3.Right).Normalized() : normal.Cross(Vector3.Up).Normalized();
        return new Basis(side, normal, side.Cross(normal));
    }
}
