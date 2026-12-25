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
        Add(new CylinderMesh { TopRadius = radius + 1, BottomRadius = radius + 1, Height = 0.8f, RadialSegments = 96, Rings = 1 }, floor, new Vector3(0, -0.4f, 0));
        Add(kit.Lathe(new Vector2(radius + 1.9f, -0.8f), new Vector2(radius + 2, -0.6f), new Vector2(radius + 2, 0.34f), new Vector2(radius + 1.85f, 0.5f), new Vector2(radius + 1.15f, 0.5f), new Vector2(radius + 1, 0.36f), new Vector2(radius + 1, -0.2f)), kit.Toon(stone), Vector3.Zero);
        Add(kit.Lathe(new Vector2(0.1f, -19), new Vector2(3, -15), new Vector2(5.5f, -10.5f), new Vector2(11, -6), new Vector2(15, -3.6f), new Vector2(radius + 1.4f, -1.9f), new Vector2(radius + 2.2f, -0.7f)), kit.Toon(rock), Vector3.Zero);
        Posts(radius + 1.5f);
        Islands();
    }

    private readonly IModelKit kit;
    private readonly ShaderMaterial floor;
    private readonly Random random = new(5);
    private readonly List<(Node3D Node, Vector3 Home, float Phase)> drifting = [];
    private readonly Color stone = new(0.82f, 0.77f, 0.72f);
    private readonly Color rock = new(0.46f, 0.36f, 0.56f);
    private readonly Color grass = new(0.36f, 0.78f, 0.62f);
    private readonly Color crystal = new(0.3f, 0.95f, 0.9f);
    private readonly Color brass = new(0.98f, 0.76f, 0.32f);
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
        Material stoneWork = kit.Toon(stone.Darkened(0.08f));
        Material light = kit.Toon(crystal, 0, 2.2f, false);
        Material metal = kit.Toon(brass, 0.8f);
        int count = 24;

        for (int index = 0; index < count; index++)
        {
            float angle = MathF.Tau * index / count;
            Vector3 place = new(MathF.Cos(angle) * radius, 0.5f, MathF.Sin(angle) * radius);
            bool tall = index % 4 == 0;
            float height = tall ? 5.2f : 1.5f;
            Add(kit.Lathe(new Vector2(0.48f, 0), new Vector2(0.5f, 0.12f), new Vector2(0.34f, 0.24f), new Vector2(tall ? 0.24f : 0.2f, height), new Vector2(0.36f, height + 0.08f), new Vector2(0.36f, height + 0.2f), new Vector2(0, height + 0.24f)), stoneWork, place);
            Add(kit.Blade(tall ? 1.5f : 0.7f, tall ? 0.5f : 0.3f, tall ? 0.5f : 0.3f, 0.35f), light, place + new Vector3(0, height + 0.34f, 0));
            Add(kit.Blade(tall ? 0.45f : 0.22f, tall ? 0.5f : 0.3f, tall ? 0.5f : 0.3f, 0.01f), light, place + new Vector3(0, height + 0.34f, 0), null, new Basis(Vector3.Right, MathF.PI));

            if (tall)
            {
                Add(new TorusMesh { InnerRadius = 0.66f, OuterRadius = 0.76f, Rings = 24, RingSegments = 8 }, metal, place + new Vector3(0, height + 1, 0), null, new Basis(new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)), 1.1f));
                AddChild(new OmniLight3D { Position = place + new Vector3(0, height + 0.9f, 0), LightColor = crystal, LightEnergy = 1.6f, OmniRange = 9, ShadowEnabled = false });
            }
        }
    }

    // Rocks that hang in the sky around the plaza, with grass on top and a few spires or trees each.
    private void Islands()
    {
        Material stoneWork = kit.Toon(rock);
        Material green = kit.Toon(grass);
        Material trunk = kit.Toon(new Color(0.5f, 0.34f, 0.3f));
        Material leaf = kit.Toon(new Color(0.98f, 0.62f, 0.66f));
        Material light = kit.Toon(crystal, 0, 1.8f, false);
        Material pale = kit.Toon(stone);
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
            Add(kit.Lathe(new Vector2(0.05f, -2.4f), new Vector2(0.3f, -1.7f), new Vector2(0.52f, -1), new Vector2(0.86f, -0.4f), new Vector2(1, -0.06f)), stoneWork, Vector3.Zero, island, Basis.FromScale(new Vector3(size, size * 0.9f, size)));
            Add(kit.Lathe(new Vector2(1.03f, -0.1f), new Vector2(1.04f, 0), new Vector2(0.9f, 0.06f), new Vector2(0, 0.1f)), green, Vector3.Zero, island, Basis.FromScale(new Vector3(size, size * 0.55f, size)));

            for (int piece = 0; piece < 2 + (index % 3); piece++)
            {
                float turn = random.NextSingle() * MathF.Tau;
                Vector3 spot = new(MathF.Cos(turn) * size * 0.5f * random.NextSingle(), size * 0.04f, MathF.Sin(turn) * size * 0.5f * random.NextSingle());
                float tall = size * (0.35f + (random.NextSingle() * 0.4f));

                if ((index + piece) % 3 == 0)
                {
                    Add(kit.Blade(tall * 1.5f, tall * 0.3f, tall * 0.3f, 0.5f), light, spot, island, new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.5f));
                }
                else if ((index + piece) % 3 == 1)
                {
                    Add(kit.Lathe(new Vector2(0.14f, 0), new Vector2(0.09f, 1)), trunk, spot, island, Basis.FromScale(new Vector3(tall * 0.6f, tall * 0.7f, tall * 0.6f)));
                    Add(kit.Ball, leaf, spot + new Vector3(0, tall * 0.95f, 0), island, Basis.FromScale(new Vector3(tall * 0.5f, tall * 0.42f, tall * 0.5f)));
                }
                else
                {
                    Add(kit.Lathe(new Vector2(0.2f, 0), new Vector2(0.16f, 1.6f), new Vector2(0.24f, 1.7f), new Vector2(0, 2.1f)), pale, spot, island, Basis.FromScale(Vector3.One * tall * 0.6f));
                }
            }
        }

        // One landmark stands where the sun sets: a citadel of spires on the largest rock.
        Node3D citadel = new() { Position = new Vector3(62, -4, -124) };
        AddChild(citadel);
        Add(kit.Lathe(new Vector2(0.05f, -2.4f), new Vector2(0.3f, -1.7f), new Vector2(0.52f, -1), new Vector2(0.86f, -0.4f), new Vector2(1, -0.06f)), stoneWork, Vector3.Zero, citadel, Basis.FromScale(new Vector3(34, 26, 34)));
        Add(kit.Lathe(new Vector2(1.03f, -0.1f), new Vector2(1.04f, 0), new Vector2(0.9f, 0.06f), new Vector2(0, 0.1f)), green, Vector3.Zero, citadel, Basis.FromScale(new Vector3(34, 16, 34)));

        for (int index = 0; index < 7; index++)
        {
            float angle = MathF.Tau * index / 7;
            float reach = index == 0 ? 0 : 13;
            float tall = index == 0 ? 46 : 16 + (random.NextSingle() * 14);
            Vector3 spot = new(MathF.Cos(angle) * reach, 1, MathF.Sin(angle) * reach);
            Add(kit.Lathe(new Vector2(0.14f, 0), new Vector2(0.1f, 0.74f), new Vector2(0.15f, 0.76f), new Vector2(0.15f, 0.8f), new Vector2(0, 1)), pale, spot, citadel, Basis.FromScale(new Vector3(tall * 0.9f, tall, tall * 0.9f)));
            Add(kit.Ball, light, spot + new Vector3(0, tall * 1.02f, 0), citadel, Basis.FromScale(Vector3.One * (index == 0 ? 2.4f : 0.9f)));
        }
    }
}
