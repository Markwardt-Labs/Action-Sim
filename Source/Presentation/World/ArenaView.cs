namespace Markwardt.ActionSim;

/// <summary>The plaza matches are fought on and what floats around it. None of it is in anybody's way: the simulation only knows the round floor.</summary>
internal sealed partial class ArenaView : Node3D
{
    /// <summary>Builds the plaza.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public ArenaView(IModelKit kit)
    {
        this.kit = kit;
        float radius = Tuning.ArenaRadius;
        floor = new ShaderMaterial { Shader = kit.Shader("Floor") };
        floor.SetShaderParameter("radius", radius + 1);
        floor.SetShaderParameter("noise", kit.Noise);
        Add(new CylinderMesh { TopRadius = radius + 1, BottomRadius = radius + 1, Height = 0.8f, RadialSegments = 96, Rings = 1 }, floor, new Vector3(0, -0.4f, 0));
        Add(kit.Ring(new Vector2(radius + 1.9f, -0.8f), new Vector2(radius + 1.94f, -0.6f), new Vector2(radius + 1.94f, 0.24f), new Vector2(radius + 2.08f, 0.3f), new Vector2(radius + 2.08f, 0.48f), new Vector2(radius + 2, 0.54f), new Vector2(radius + 1.14f, 0.54f), new Vector2(radius + 1.06f, 0.48f), new Vector2(radius + 1.06f, 0.3f), new Vector2(radius + 1.16f, 0.24f), new Vector2(radius + 1.16f, -0.2f)), kit.Coat(stone, 0, 0, 0.5f, new Vector2(72, 0)), Vector3.Zero);
        Add(kit.Ring(new Vector2(radius + 1.12f, 0.12f), new Vector2(radius + 1.12f, 0.19f), new Vector2(radius + 1.18f, 0.2f), new Vector2(radius + 1.18f, 0.11f)), kit.Coat(brass, 0.4f, 0, 0.3f), Vector3.Zero);
        Add(kit.Boulder(0.09f, new Vector2(0.1f, -19), new Vector2(1.4f, -17), new Vector2(3, -15), new Vector2(4.4f, -12.6f), new Vector2(5.5f, -10.5f), new Vector2(8.6f, -8), new Vector2(11, -6), new Vector2(15, -3.6f), new Vector2(radius + 1.4f, -1.9f), new Vector2(radius + 1.9f, -0.8f)), kit.Coat(rock, 0, 0, 0.9f), Vector3.Zero);
        Posts(radius + 1.56f);
        Islands();
    }

    private readonly IModelKit kit;
    private readonly ShaderMaterial floor;
    private readonly Random random = new(5);
    private readonly List<(Node3D Node, Vector3 Home, float Phase)> drifting = [];
    private readonly Color stone = new(0.72f, 0.64f, 0.6f);
    private readonly Color rock = new(0.46f, 0.37f, 0.52f);
    private readonly Color grass = new(0.38f, 0.62f, 0.44f);
    private readonly Color crystal = new(0.34f, 0.9f, 0.88f);
    private readonly Color brass = new(0.86f, 0.64f, 0.3f);
    private readonly Color slate = new(0.44f, 0.32f, 0.56f);
    private readonly Color bark = new(0.44f, 0.31f, 0.28f);
    private readonly Color bloom = new(0.9f, 0.55f, 0.62f);
    private readonly Color lamp = new(1, 0.8f, 0.45f);
    private float clock;
    private float pulse;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        clock += (float)delta;
        pulse = MathF.Max(0, pulse - ((float)delta * 1.6f));
        floor.SetShaderParameter("pulse", pulse);

        foreach ((Node3D node, Vector3 home, float phase) in drifting)
        {
            node.Position = home + new Vector3(0, MathF.Sin((clock * 0.35f) + phase) * 0.9f, 0);
        }
    }

    /// <summary>Makes the channels in the floor flare up, for a round that starts or ends.</summary>
    public void Pulse()
        => pulse = 1;

    private MeshInstance3D Add(Mesh mesh, Material material, Vector3 position, Node3D? parent = null, Basis? basis = null)
    {
        MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = new Transform3D(basis ?? Basis.Identity, position) };
        (parent ?? this).AddChild(part);
        return part;
    }

    // Lantern posts on the wall, every fourth one a tall spire with a ring that turns around its crystal.
    private void Posts(float radius)
    {
        Material stoneWork = kit.Coat(stone, 0, 0, 0.45f);
        Material light = kit.Coat(crystal, 0.5f, 1.3f, 0.15f);
        Material metal = kit.Coat(brass, 0.6f, 0, 0.25f);
        int count = 24;

        for (int index = 0; index < count; index++)
        {
            float angle = MathF.Tau * index / count;
            Vector3 place = new(MathF.Cos(angle) * radius, 0.52f, MathF.Sin(angle) * radius);
            bool tall = index % 4 == 0;
            float height = tall ? 5.2f : 1.5f;
            float girth = tall ? 0.25f : 0.2f;
            Add(kit.Lathe(new Vector2(0.48f, 0), new Vector2(0.48f, 0.15f), new Vector2(0.4f, 0.2f), new Vector2(0.4f, 0.27f), new Vector2(0.3f, 0.34f), new Vector2(girth + 0.02f, 0.5f), new Vector2(girth, height - 0.3f), new Vector2(girth + 0.05f, height - 0.24f), new Vector2(girth + 0.05f, height - 0.17f), new Vector2(girth + 0.01f, height - 0.12f), new Vector2(0.38f, height + 0.06f), new Vector2(0.38f, height + 0.18f), new Vector2(0.26f, height + 0.24f)), stoneWork, place);
            Add(kit.Ring(new Vector2(0.385f, height + 0.08f), new Vector2(0.41f, height + 0.1f), new Vector2(0.41f, height + 0.14f), new Vector2(0.385f, height + 0.16f)), metal, place);
            Add(kit.Ring(new Vector2(girth + 0.03f, 0.52f), new Vector2(girth + 0.05f, 0.54f), new Vector2(girth + 0.05f, 0.6f), new Vector2(girth + 0.03f, 0.62f)), metal, place);
            Add(kit.Blade(tall ? 1.5f : 0.7f, tall ? 0.5f : 0.3f, tall ? 0.5f : 0.3f, 0.35f), light, place + new Vector3(0, height + 0.42f, 0));
            Add(kit.Blade(tall ? 0.45f : 0.22f, tall ? 0.5f : 0.3f, tall ? 0.5f : 0.3f, 0.01f), light, place + new Vector3(0, height + 0.42f, 0), null, new Basis(Vector3.Right, MathF.PI));

            for (int claw = 0; claw < 4; claw++)
            {
                Basis turned = new(Vector3.Up, claw * MathF.PI * 0.5f);
                Add(kit.Blade(tall ? 0.55f : 0.34f, 0.1f, 0.06f, 0.2f), metal, place + new Vector3(0, height + 0.2f, 0) + (turned * new Vector3(0, 0, tall ? 0.24f : 0.19f)), null, turned * new Basis(Vector3.Right, 0.16f));
            }

            if (tall)
            {
                Add(new TorusMesh { InnerRadius = 0.66f, OuterRadius = 0.76f, Rings = 40, RingSegments = 12 }, metal, place + new Vector3(0, height + 1.08f, 0), null, new Basis(new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)), 1.1f));
                AddChild(new OmniLight3D { Position = place + new Vector3(0, height + 0.98f, 0), LightColor = crystal, LightEnergy = 1.6f, OmniRange = 9, ShadowEnabled = false });
            }
        }
    }

    // Rocks that hang in the sky around the plaza, with grass on top and a few crystals, trees or towers each.
    private void Islands()
    {
        int count = 11;

        for (int index = 0; index < count; index++)
        {
            float angle = (MathF.Tau * index / count) + (random.NextSingle() * 0.3f);
            float distance = 42 + (random.NextSingle() * 50);
            float size = 5 + (random.NextSingle() * 9);
            Vector3 home = new(MathF.Cos(angle) * distance, -6 + (random.NextSingle() * 22), MathF.Sin(angle) * distance);
            Node3D island = new() { Position = home, Rotation = new Vector3(0, random.NextSingle() * MathF.Tau, 0) };
            AddChild(island);
            drifting.Add((island, home, random.NextSingle() * MathF.Tau));
            Ground(island, new Vector3(size, size * 0.9f, size));

            for (int piece = 0; piece < 2 + (index % 3); piece++)
            {
                float turn = random.NextSingle() * MathF.Tau;
                Vector3 spot = new(MathF.Cos(turn) * size * 0.5f * random.NextSingle(), size * 0.03f, MathF.Sin(turn) * size * 0.5f * random.NextSingle());
                float tall = size * (0.35f + (random.NextSingle() * 0.4f));

                if ((index + piece) % 3 == 0)
                {
                    Crystals(island, spot, tall);
                }
                else if ((index + piece) % 3 == 1)
                {
                    Tree(island, spot, tall);
                }
                else
                {
                    Tower(island, spot, tall * 1.2f, 1.1f);
                }
            }
        }

        // One landmark stands where the sun sets: a citadel of spires on the largest rock.
        Node3D citadel = new() { Position = new Vector3(62, -4, -124) };
        AddChild(citadel);
        Ground(citadel, new Vector3(34, 26, 34));

        for (int index = 0; index < 7; index++)
        {
            float angle = MathF.Tau * index / 7;
            float reach = index == 0 ? 0 : 13;
            Tower(citadel, new Vector3(MathF.Cos(angle) * reach, 1, MathF.Sin(angle) * reach), index == 0 ? 46 : 16 + (random.NextSingle() * 14), 1);
        }
    }

    private void Ground(Node3D island, Vector3 size)
    {
        Add(kit.Boulder(0.22f, new Vector2(0.05f, -2.4f), new Vector2(0.16f, -2.1f), new Vector2(0.3f, -1.7f), new Vector2(0.38f, -1.35f), new Vector2(0.52f, -1), new Vector2(0.7f, -0.7f), new Vector2(0.86f, -0.4f), new Vector2(0.96f, -0.2f), new Vector2(1, -0.06f)), kit.Coat(rock, 0, 0, 0.9f), Vector3.Zero, island, Basis.FromScale(size));
        Add(kit.Boulder(0.1f, new Vector2(0.98f, -0.2f), new Vector2(1.07f, -0.1f), new Vector2(1.05f, 0), new Vector2(0.9f, 0.06f), new Vector2(0.6f, 0.08f), new Vector2(0.3f, 0.11f), new Vector2(0.05f, 0.1f)), kit.Coat(grass, 0, 0, 0.8f), Vector3.Zero, island, Basis.FromScale(size with { Y = size.Y * 0.6f }));
    }

    private void Crystals(Node3D island, Vector3 spot, float tall)
    {
        foreach ((float share, float turn, float lean) in new[] { (1f, 0f, 0.08f), (0.62f, 2.2f, 0.42f), (0.5f, 4.1f, 0.5f) })
        {
            Add(kit.Blade(tall * 1.5f * share, tall * 0.3f * share, tall * 0.3f * share, 0.5f), kit.Coat(crystal, 0.5f, 1, 0.2f), spot, island, new Basis(Vector3.Up, turn) * new Basis(Vector3.Right, lean));
        }
    }

    private void Tree(Node3D island, Vector3 spot, float tall)
    {
        Add(kit.Boulder(0.08f, new Vector2(0.2f, 0), new Vector2(0.12f, 0.12f), new Vector2(0.09f, 0.5f), new Vector2(0.1f, 1)), kit.Coat(bark, 0, 0, 0.9f), spot, island, Basis.FromScale(new Vector3(tall * 0.6f, tall * 0.7f, tall * 0.6f)));

        foreach ((float aside, float up, float ahead, float girth, float tone) in new[] { (0f, 1f, 0f, 0.42f, 0f), (0.34f, 0.84f, 0.12f, 0.3f, -0.12f), (-0.32f, 0.88f, 0.1f, 0.32f, 0.06f), (0.06f, 0.8f, 0.34f, 0.28f, -0.06f), (-0.04f, 0.84f, -0.34f, 0.31f, -0.16f), (0.12f, 1.24f, 0.06f, 0.28f, 0.14f) })
        {
            Add(kit.Ball, kit.Coat(tone < 0 ? bloom.Darkened(-tone) : bloom.Lightened(tone), 0, 0, 1), spot + (new Vector3(aside, up, ahead) * tall), island, Basis.FromScale(new Vector3(girth, girth * 0.84f, girth) * tall));
        }
    }

    private void Tower(Node3D island, Vector3 spot, float tall, float girth)
    {
        Basis size = Basis.FromScale(new Vector3(tall * girth, tall, tall * girth));
        Add(kit.Lathe(new Vector2(0.17f, 0), new Vector2(0.17f, 0.05f), new Vector2(0.125f, 0.09f), new Vector2(0.11f, 0.62f), new Vector2(0.14f, 0.67f), new Vector2(0.14f, 0.73f), new Vector2(0.115f, 0.745f)), kit.Coat(stone, 0, 0, 0.5f, new Vector2(9, tall * 0.055f)), spot, island, size);
        Add(kit.Lathe(new Vector2(0.155f, 0.725f), new Vector2(0.15f, 0.745f), new Vector2(0.075f, 0.87f), new Vector2(0.022f, 0.985f), new Vector2(0, 1.02f)), kit.Coat(slate, 0.1f, 0, 0.5f, new Vector2(14, tall * 0.03f)), spot, island, size);
        Add(kit.Ring(new Vector2(0.142f, 0.688f), new Vector2(0.149f, 0.692f), new Vector2(0.149f, 0.708f), new Vector2(0.142f, 0.712f)), kit.Coat(brass, 0.4f, 0, 0.3f), spot, island, size);
        Add(kit.Blade(tall * 0.12f, tall * 0.03f, tall * 0.03f, 0.3f), kit.Coat(crystal, 0.5f, 1.2f, 0.1f), spot + new Vector3(0, tall * 1.01f, 0), island);

        for (int window = 0; window < 6; window++)
        {
            float turn = window * MathF.Tau / 6;
            float height = window % 2 == 0 ? 0.52f : 0.34f;
            Add(kit.Ball, kit.Coat(lamp, 0, 0.9f, 0.1f), spot + new Vector3(MathF.Sin(turn) * tall * girth * 0.112f, tall * height, MathF.Cos(turn) * tall * girth * 0.112f), island, new Basis(Vector3.Up, turn) * Basis.FromScale(new Vector3(0.016f * girth, 0.036f, 0.01f) * tall));
        }
    }
}
