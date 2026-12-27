namespace Markwardt.LingeringSky;

/// <summary>Builds the windmill on the Rise: its tower, its sails and the works inside. Its foot is at the origin and its door looks along Z.</summary>
internal sealed class Millwright
{
    private readonly Finisher finish = new();
    private readonly Paint stone = new(new Color(0.7f, 0.63f, 0.55f));
    private readonly Paint[] stones = [new(new Color(0.62f, 0.6f, 0.6f)), new(new Color(0.75f, 0.64f, 0.52f)), new(new Color(0.6f, 0.53f, 0.5f))];
    private readonly Paint shingle = new(new Color(0.5f, 0.42f, 0.47f));
    private readonly Paint[] shingles = [new(new Color(0.43f, 0.42f, 0.53f)), new(new Color(0.58f, 0.44f, 0.42f)), new(new Color(0.46f, 0.47f, 0.45f))];
    private readonly Paint slate = new(new Color(0.36f, 0.38f, 0.52f));
    private readonly Paint[] slates = [new(new Color(0.3f, 0.34f, 0.48f)), new(new Color(0.44f, 0.4f, 0.55f)), new(new Color(0.34f, 0.44f, 0.5f))];
    private readonly Paint timber = new(new Color(0.55f, 0.41f, 0.3f));
    private readonly Paint pale = new(new Color(0.76f, 0.64f, 0.48f));
    private readonly Paint dark = new(new Color(0.36f, 0.27f, 0.24f));
    private readonly Paint iron = new(new Color(0.3f, 0.3f, 0.36f), 0.25f);
    private readonly Paint brass = new(new Color(0.86f, 0.64f, 0.3f), 0.45f);
    private readonly Paint moss = new(new Color(0.46f, 0.54f, 0.31f));
    private readonly Paint cream = new(new Color(0.93f, 0.86f, 0.7f));
    private readonly Paint madder = new(new Color(0.72f, 0.36f, 0.3f));
    private readonly Paint sky = new(new Color(0.48f, 0.6f, 0.68f));
    private readonly Paint door = new(new Color(0.4f, 0.56f, 0.53f));
    private readonly Paint lamplight = new(new Color(1, 0.8f, 0.46f), 0, 0.8f);

    /// <summary>Where the sails turn.</summary>
    public Vector3 Hub { get; } = new(0, 11.95f, 5.05f);

    /// <summary>How far the axis of the sails points upward, in radians.</summary>
    public float Rise { get; } = 0.13f;

    /// <summary>How long a sail is, from the hub to its tip.</summary>
    public float Reach { get; } = 8.3f;

    /// <summary>Builds the windmill.</summary>
    /// <param name="sculpt">What it is made of: part zero is the tower and part one the sails, laid out around the hub.</param>
    public void Windmill(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.05f };
        Bind tower = Bind.To(0);
        Foot(carpenter, tower);
        Walls(carpenter, tower);
        Room(carpenter, tower);
        Doorway(carpenter, tower);
        Gallery(carpenter, tower);
        Loft(carpenter, tower);
        Cap(carpenter, tower);
        Cross(carpenter, Bind.To(1));
    }

    /// <summary>Builds a single sail that has come loose, laid out around its middle.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Sail(Sculpt sculpt)
        => Arm(new Carpenter(sculpt) { Slight = 0.05f }, Bind.To(0), new Transform3D(Basis.Identity, new Vector3(-0.6f, Reach * -0.5f, 0)), 1, true);

    /// <summary>Builds the works of the mill.</summary>
    /// <param name="sculpt">What they are made of: part zero is what stands, part one the great shaft with its wheels, which turns around the Y axis, and part two the small wheel that turns beside it.</param>
    public void Gears(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.05f };
        Bind frame = Bind.To(0);
        Bind shaft = Bind.To(1);
        Bind pinion = Bind.To(2);
        carpenter.Lathed(stone, frame, new Vector3(0, -0.02f, 0), new Vector3(0, 0.62f, 0), new Profile((0, 0.58f), (0.1f, 0.6f), (0.25f, 0.56f), (0.8f, 0.5f), (0.9f, 0.53f), (1, 0.5f)), null, 1, 20).Light((across, along, _) => 0.25f * finish.Drift(across * 6, along * 5));
        Sheet drum = carpenter.Lathed(brass, frame, new Vector3(0, 0.6f, 0), new Vector3(0, 1.5f, 0), new Profile((0, 0.42f), (0.06f, 0.47f), (0.12f, 0.43f), (0.5f, 0.45f), (0.86f, 0.42f), (0.93f, 0.46f), (1, 0.34f)), null, 1, 28);
        finish.Rivets(finish.Rivets(drum, 0.18f, 0.14f), 0.8f, 0.14f).Polish(0.35f, 0.5f);
        finish.Weather(finish.Patches(drum, new Paint(new Color(0.42f, 0.6f, 0.53f)), (along, _) => 0.32f - (0.2f * along), 0.2f, 3), 0.25f);
        sculpt.Ball(iron, frame, new Vector3(0, 1.04f, 0.42f), new Vector3(0.17f, 0.21f, 0.06f), null, 18);
        sculpt.Hoop(brass.Lit(0.2f), frame, new Vector3(0, 1.04f, 0.45f), Vector3.Back, 0.17f, 0.026f, 1, 22, 6);

        for (int stay = 0; stay < 3; stay++)
        {
            float angle = (MathF.Tau * stay / 3) + MathF.PI;
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            finish.Timber(carpenter.Beam(timber, frame, (way * 0.52f) + new Vector3(0, 0.02f, 0), (way * 0.34f) + new Vector3(0, 2.36f, 0), 0.075f, 0.075f, way, 0.02f), 0.35f, stay);
        }

        sculpt.Hoop(iron, frame, new Vector3(0, 2.34f, 0), Vector3.Up, 0.33f, 0.06f, 1, 22, 6);
        Sheet post = finish.Timber(carpenter.Lathed(pale, shaft, new Vector3(0, 1.46f, 0), new Vector3(0, 5.1f, 0), new Profile((0, 0.15f), (0.02f, 0.19f), (0.3f, 0.2f), (1, 0.22f)), null, 1, 8), 0.4f);

        foreach (float height in new[] { 0.2f, 0.32f, 0.62f, 0.9f })
        {
            post.Band(iron, height, height + 0.022f).Shadow(height, height - 0.03f, 0.4f);
        }

        Cogwheel(carpenter, shaft, new Vector3(0, 4.35f, 0), 1.3f, 30, pale);
        Cogwheel(carpenter, shaft, new Vector3(0, 3.1f, 0), 0.62f, 16, timber);
        Cogwheel(carpenter, pinion, Vector3.Zero, 0.44f, 11, brass);
        carpenter.Lathed(iron, pinion, new Vector3(0, -1.5f, 0), new Vector3(0, 0.7f, 0), new Profile((0, 0.05f), (1, 0.05f)), null, 1, 8);
    }

    private Transform3D On(float angle, float height, float radius)
        => new(new Basis(Vector3.Up, angle), new Vector3(MathF.Sin(angle) * radius, height, MathF.Cos(angle) * radius));

    // A round wall between two heights, laid out from bottom to top.
    private Limb Round(Bind bind, Func<float, float> radius, Func<float, Vector2>? off = null)
        => new(
            (height, turn, ease) =>
            {
                Vector2 middle = off?.Invoke(height) ?? Vector2.Zero;
                float reach = radius(height) + ease;
                return new Vector3(middle.X + (MathF.Sin(turn * MathF.Tau) * reach), height, middle.Y + (MathF.Cos(turn * MathF.Tau) * reach));
            },
            (_, _) => bind);

    private float WallAt(float height)
        => new Profile((-2, 4.5f), (0, 4.26f), (2, 4.14f), (5.1f, 4))[height];

    private void Foot(Carpenter carpenter, Bind bind)
    {
        Profile radius = new((-2, 4.9f), (-0.5f, 4.72f), (-0.1f, 4.62f), (0.06f, 4.5f), (0.1f, 4.2f));
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(Round(bind, height => radius[height]), -2, 0.1f, 6, 48, stones[0]) { Rows = share => share < 0.5f ? share * 1.4f : 0.7f + ((share - 0.5f) * 0.6f) });
        finish.Weather(finish.Masonry(sheet, 0.42f, 34, stones, 0.9f, 0.03f), 0.2f);
        finish.Patches(sheet, moss, (_, _) => 0.42f, 0.7f, 4, 0.05f);

        // The step before the door, worn hollow in the middle.
        Sheet step = carpenter.Panel(stones[1], bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, 0.02f, 5.15f)), 1.1f, along => 1.25f + (0.12f * along), 0.3f, 4, 8, (across, _) => 0.045f * MathF.Pow(across / 1.3f, 2));
        finish.Weather(finish.Rimmed(step, 0.05f), 0.4f, 0, 1, 2);
    }

    private void Walls(Carpenter carpenter, Bind bind)
    {
        float half = 0.98f;
        float top = 2.3f;
        float rise = 0.72f;
        float[] rows = [0, 0.8f, 1.58f, 1.8f, 1.99f, 2.13f, 2.23f, 2.285f, 2.3f, 2.9f, 3.6f, 4.3f, 5.1f];
        float Gap(float height)
            => height >= top ? 0 : half * (height < top - rise ? 1 : MathF.Sqrt(MathF.Max(1 - MathF.Pow((height - top + rise) / rise, 2), 0)));
        Limb wall = Round(bind, WallAt);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(wall, 0, 5.1f, rows.Length - 1, 60, stone)
        {
            Thickness = 0.42f,
            Lining = new Paint(new Color(0.8f, 0.73f, 0.62f)),
            Rows = share => rows[(int)MathF.Round(share * (rows.Length - 1))] / 5.1f,
            Span = height => (Gap(height) / (WallAt(height) * MathF.Tau), 1 - (Gap(height) / (WallAt(height) * MathF.Tau))),
            Facing = (_, turn) => new Vector3(MathF.Sin(turn * MathF.Tau), 0, MathF.Cos(turn * MathF.Tau))
        });
        finish.Masonry(sheet, 0.36f, 40, stones);
        finish.Weather(sheet, 0.26f, 0.35f, 0.16f).Shadow(5.1f, 3.9f, 0.75f);
        finish.Patches(sheet, moss, (share, turn) => (0.44f * MathF.Pow(1 - share, 3)) + (0.14f * MathF.Cos((turn - 0.55f) * MathF.Tau)), 0.6f, 9, 0.04f);

        foreach ((float angle, float height) in new[] { (1.35f, 2.5f), (-1.35f, 2.9f), (2.75f, 2.7f) })
        {
            Window(carpenter, bind, On(angle, height, WallAt(height) - 0.02f), 0.36f, 1.05f, 0.36f);
        }
    }

    // What is seen by whoever steps in: a plastered wall, a floor of boards and the beams of the floor above.
    private void Room(Carpenter carpenter, Bind bind)
    {
        float radius = 3.9f;
        float Chord(float along)
            => radius * MathF.Sqrt(MathF.Max(1 - MathF.Pow((along * 2) - 1, 2), 0.0001f));
        float Even(float share)
            => 0.5f - (0.5f * MathF.Cos(share * MathF.PI));
        Sheet floor = carpenter.Panel(timber, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, 0.004f, radius)), radius * 2, Chord, 0.05f, 14, 6, null, Even);
        finish.Weather(finish.Boards(floor, 0.3f, false, 0.9f, 0.012f), 0.25f, 0, 1, 5).Light((across, along, _) => -0.4f * MathF.Exp(-MathF.Pow(MathF.Max(3.7f - new Vector2(across, (along - 0.5f) * radius * 2).Length(), 0) / 0.5f, 2)));
        Sheet ceiling = carpenter.Panel(dark, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 4.98f, -radius)), radius * 2, Chord, 0.05f, 14, 6, null, Even);
        finish.Boards(ceiling, 0.34f, true, 0.7f, 0.014f);

        foreach (float across in new[] { -2.4f, -1.25f, 1.25f, 2.4f })
        {
            float reach = MathF.Sqrt((3.86f * 3.86f) - (across * across));
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(across, 4.82f, -reach), new Vector3(across, 4.82f, reach), 0.12f, 0.15f, null, 0.03f), 0.4f, (int)(across * 3));
        }

        // The plaster has come off here and there, down to the stones.
        Limb inner = new((height, turn, ease) => new Vector3(MathF.Sin(turn * MathF.Tau) * (WallAt(height) - 0.44f - ease), height, MathF.Cos(turn * MathF.Tau) * (WallAt(height) - 0.44f - ease)), (_, _) => bind);
        Sheet plaster = carpenter.Sculpt.Wrap(new Shell(inner, 0, 4.98f, 6, 40, stone.Lit(-0.1f)) { Span = _ => (0.047f, 0.953f), Fineness = 0.6f });
        finish.Masonry(plaster, 0.34f, 44, stones, 0.7f);
        finish.Patches(plaster, new Paint(new Color(0.87f, 0.79f, 0.66f)), (share, _) => 0.66f + (0.5f * share), 1.3f, 5, 0.02f);
        finish.Weather(plaster, 0.14f, 0.35f, 0.16f, 5).Shadow(4.98f, 3.7f, 0.5f);
        plaster.Band(timber, 0, 0.2f).Light((_, along, _) => -0.7f * Bell((along - 0.2f) * 60));

        // A ladder leads up to a trap door that has not been open for years.
        foreach (int side in new[] { -1, 1 })
        {
            finish.Timber(carpenter.Beam(pale, bind, new Vector3(-2.9f + (side * 0.02f), 0, -1.6f + (side * 0.24f)), new Vector3(-2.15f + (side * 0.02f), 4.8f, -1.2f + (side * 0.24f)), 0.04f, 0.05f), 0.4f, side);
        }

        for (int rung = 0; rung < 11; rung++)
        {
            Vector3 middle = new Vector3(-2.9f, 0, -1.6f).Lerp(new Vector3(-2.15f, 4.8f, -1.2f), (rung + 0.7f) / 11.6f);
            carpenter.Stick(timber, bind, middle - new Vector3(0, 0, 0.25f), middle + new Vector3(0, 0, 0.25f), 0.026f, null, 6);
        }

        // Sacks nobody ever filled with flour from here, and a broom.
        foreach ((float x, float z, float size) in new[] { (2.75f, -1.7f, 1f), (3.05f, -0.95f, 0.86f), (2.3f, -2.4f, 0.8f) })
        {
            finish.Cloth(carpenter.Lathed(pale.Lit(0.15f), bind, new Vector3(x, 0, z), new Vector3(x - 0.08f, 0.85f * size, z + 0.05f), new Profile((0, 0.24f * size), (0.06f, 0.33f * size), (0.35f, 0.36f * size), (0.7f, 0.27f * size), (0.82f, 0.1f * size), (0.9f, 0.13f * size), (1, 0.16f * size)), null, 0.86f, 10), 0.5f, (int)(x * 9)).Gathers(0.82f, 0.45f, 0.07f, 0.5f);
        }
    }

    private void Doorway(Carpenter carpenter, Bind bind)
    {
        Transform3D front = On(0, 0, 4.2f);
        int stoneCount = 9;

        // The arch is made of cut stones, each standing out a little.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int course = 0; course < 4; course++)
            {
                float tall = 0.2f;
                float wide = course % 2 == 0 ? 0.2f : 0.14f;
                finish.Weather(carpenter.Block(stones[1].Lit(0.1f), bind, front * new Vector3(side * (0.96f + wide), 0.21f + (course * tall * 1.98f), -0.06f), new Vector3(wide, tall * 0.97f, 0.16f), 0.03f), 0.45f, 0, 1, course + (side * 4));
            }
        }

        for (int index = 0; index < stoneCount; index++)
        {
            float angle = MathF.PI * (index + 0.5f) / stoneCount;
            Vector3 way = new(MathF.Cos(angle), MathF.Sin(angle), 0);
            Vector3 middle = new Vector3(way.X * 1.13f, 1.58f + (way.Y * 0.88f), -0.05f);
            float large = index == stoneCount / 2 ? 1.25f : 1;
            finish.Weather(carpenter.Block(stones[1].Lit(0.1f), bind, front * middle, new Vector3(0.165f, 0.18f * large, 0.17f), 0.03f, front.Basis * new Basis(Vector3.Back, angle - (MathF.PI * 0.5f))), 0.45f, 0, 1, index + 20);
        }

        // The door stands open against the wall.
        Transform3D leaf = On(0.545f, 0.05f, 4.4f);
        leaf = leaf with { Basis = leaf.Basis * new Basis(Vector3.Up, -0.16f) };
        Sheet boards = carpenter.Arched(door, bind, leaf, 0.94f, 2.22f, 0.7f, 0.07f);
        finish.Weather(finish.Boards(boards, 0.27f, false, 0.9f, 0.012f, 9), 0.25f, 0.4f, 0.2f, 6);
        finish.Patches(boards, timber, (share, _) => 0.42f - (0.25f * share), 0.16f, 5, 0.01f);

        foreach (float height in new[] { 0.42f, 1.35f })
        {
            Sheet strap = carpenter.Panel(iron, bind, leaf * new Transform3D(new Basis(Vector3.Back, MathF.PI * -0.5f), new Vector3(-0.92f, height, 0.015f)), 1.5f, along => 0.055f * (along > 0.86f ? 1.6f * MathF.Sqrt(MathF.Max((1 - along) / 0.14f, 0.01f)) : 1 - (0.4f * along)), 0.02f, 10, 2);
            finish.Studs(strap, 0, 0.05f, 0.95f, 0.22f, 0.017f);
        }

        carpenter.Sculpt.Hoop(iron, bind, leaf * new Vector3(0.72f, 1.02f, 0.05f), leaf.Basis.Z, 0.075f, 0.014f, 1, 14, 5);
        carpenter.Stick(iron, bind, front * new Vector3(0, 2.62f, -0.1f), front * new Vector3(0, 2.72f, 0.46f), 0.022f, null, 6);
        Lantern(carpenter, bind, front * new Vector3(0, 2.36f, 0.42f), 0.8f);
    }

    private void Gallery(Carpenter carpenter, Bind bind)
    {
        float inner = 3.95f;
        float outer = 5.02f;
        float level = 5.06f;
        Section plank = new(new(inner, level - 0.12f), new(outer, level - 0.12f), new(outer + 0.03f, level - 0.06f), new(outer, level), new(inner, level));
        Limb ring = new(
            (along, turn, ease) =>
            {
                Vector2 at = plank.At(turn, ease);
                float angle = along * MathF.Tau;
                return new Vector3(MathF.Sin(angle) * at.X, at.Y + (0.03f * MathF.Sin(angle * 3)), MathF.Cos(angle) * at.X);
            },
            (_, _) => bind);
        Sheet deck = carpenter.Sculpt.Wrap(new Shell(ring, 0, 1, 48, plank.Count, timber) { Columns = plank.Column });
        finish.Boards(deck, 0.29f, true, 0.9f, 0.018f, 90);
        int posts = 20;
        Sheet? post = null;
        Sheet? strut = null;

        for (int index = 0; index < posts; index++)
        {
            float angle = MathF.Tau * (index + 0.5f) / posts;
            float lean = 0.05f * (finish.Roll(index + 40) - 0.5f);
            Transform3D foot = On(angle, level, 4.9f);
            post = carpenter.Beam(timber, bind, foot.Origin - new Vector3(0, 0.1f, 0), foot * new Vector3(lean, 0.98f, lean), 0.045f, 0.045f, null, 0.012f, post);

            if (index % 2 == 0)
            {
                strut = carpenter.Beam(dark, bind, On(angle, 3.95f, 3.98f).Origin, On(angle, level - 0.1f, 4.86f).Origin, 0.07f, 0.08f, null, 0.02f, strut);
            }
        }

        finish.Timber(post!, 0.4f, 2);
        finish.Timber(strut!, 0.4f, 3);

        foreach ((float height, float girth) in new[] { (0.96f, 0.05f), (0.52f, 0.032f) })
        {
            Vector3[] way = [.. Enumerable.Range(0, posts).Select(index => On(MathF.Tau * (index + 0.5f) / posts, level + height + (0.02f * finish.Roll(index + 70)), 4.9f).Origin)];
            finish.Timber(carpenter.Sweep(timber.Lit(0.1f), bind, way, Section.Box(girth * 0.8f, girth, 0.012f), Vector3.Up, true), 0.3f, 4);
        }
    }

    // The upper floors, clad in shingles, lean a little to one side.
    private Vector2 Lean(float height)
        => new Vector2(0.3f, -0.12f) * MathF.Pow(Math.Clamp((height - 5) / 6, 0, 1), 1.5f);

    private float LoftAt(float height)
        => new Profile((5, 4.38f), (5.4f, 4.14f), (6.4f, 3.84f), (8.5f, 3.42f), (10, 3.28f), (11.1f, 3.36f))[height];

    private void Loft(Carpenter carpenter, Bind bind)
    {
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(Round(bind, LoftAt, Lean), 5.02f, 11.1f, 14, 48, shingle));
        finish.Shingles(sheet, 0.34f, 62, shingles);
        finish.Weather(sheet, 0.3f, 0, 0.3f, 2).Shadow(11.1f, 10.1f, 0.8f).Shadow(5.02f, 5.5f, 0.35f);
        finish.Patches(sheet, moss, (share, turn) => 0.2f + (0.16f * MathF.Cos((turn - 0.5f) * MathF.Tau)) - (0.1f * share), 0.8f, 21, 0.05f);

        foreach ((float angle, float height) in new[] { (0.42f, 6.5f), (-1.5f, 7.6f), (1.75f, 8.3f), (MathF.PI, 6.6f) })
        {
            Vector2 off = Lean(height);
            Transform3D place = On(angle, height, LoftAt(height + 0.5f) + 0.03f);
            Window(carpenter, bind, place with { Origin = place.Origin + new Vector3(off.X, 0, off.Y) }, 0.38f, 1.1f, 0.38f);
        }

        // The door to the gallery.
        Transform3D exit = On(-0.62f, 5.08f, LoftAt(6) + 0.05f);
        finish.Boards(carpenter.Arched(door, bind, exit, 0.42f, 1.75f, 0.42f, 0.05f), 0.21f, false, 0.8f, 0.012f, 9);
        finish.Timber(carpenter.Frame(timber, bind, exit, 0.44f, 1.78f, 0.44f, Section.Box(0.06f, 0.07f, 0.02f), false), 0.3f, 8);
    }

    private void Cap(Carpenter carpenter, Bind bind)
    {
        Profile girth = new((0, 3.2f), (0.03f, 3.76f), (0.07f, 3.88f), (0.16f, 3.62f), (0.34f, 2.92f), (0.54f, 2.02f), (0.72f, 1.2f), (0.88f, 0.56f), (0.96f, 0.26f), (1, 0.05f));
        Vector3 Middle(float along)
            => new(Lean(11).X - (1.15f * MathF.Pow(along, 2.6f)), 10.86f + (4.7f * along) - (0.35f * MathF.Pow(along, 5)), Lean(11).Y - (0.75f * along * along));
        Limb cap = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float reach = girth[along] + ease;
                return Middle(along) + new Vector3(MathF.Sin(angle) * reach * 0.96f, 0, MathF.Cos(angle) * reach * 1.06f);
            },
            (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(cap, 0, 1, 20, 40, slate) { IsClosedAtEnd = true, IsClosedAtStart = true });
        finish.Shingles(sheet, 0.33f, 44, slates, 0.85f);
        finish.Weather(sheet, 0.3f, 0.3f, 0.08f, 7);
        finish.Patches(sheet, moss, (share, turn) => 0.26f + (0.16f * MathF.Cos((turn - 0.45f) * MathF.Tau)) - (0.3f * share), 0.7f, 33, 0.05f);

        // A rod with a brass fish on it that points wherever it likes.
        Vector3 tip = Middle(1);
        carpenter.Stick(iron, bind, tip - new Vector3(0, 0.3f, 0), tip + new Vector3(-0.05f, 1.15f, 0), 0.035f, 0.02f, 6);
        carpenter.Sculpt.Ball(brass, bind, tip + new Vector3(0, 0.12f, 0), Vector3.One * 0.11f, null, 12);
        Profile fish = new((0, 0.2f), (0.12f, 0.06f), (0.3f, 0.13f), (0.55f, 0.2f), (0.8f, 0.14f), (1, 0.01f));
        carpenter.Panel(brass, bind, new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f) * new Basis(Vector3.Up, 0.4f), tip + new Vector3(0.62f, 0.92f, 0)), 1.2f, along => fish[along], 0.03f, 12, 4, (across, _) => 0.05f - (0.6f * across * across)).Light((across, along, _) => (0.4f * MathF.Sin(along * 60) * Math.Clamp(1.6f - (along * 1.8f), 0, 1)) - (0.9f * Bell(new Vector2(across + 0.03f, (along - 0.86f) * 1.2f).Length() / 0.03f)));

        // The shaft of the sails comes out under a gable of its own.
        Vector3 way = new(0, MathF.Sin(Rise), MathF.Cos(Rise));
        finish.Timber(carpenter.Beam(pale, bind, Hub - (way * 3.2f), Hub - (way * 0.12f), 0.24f, 0.24f, null, 0.07f), 0.4f, 5).Band(iron, 0.9f, 0.96f).Band(iron, 0.7f, 0.74f);
        finish.Boards(carpenter.Block(timber, bind, new Vector3(0, 11.72f, 3.05f), new Vector3(0.78f, 0.74f, 0.72f), 0.04f), 0.24f, false, 0.8f, 0.014f, 9);

        foreach (int side in new[] { -1, 1 })
        {
            Basis slope = new(Vector3.Back, side * -0.72f);
            Sheet roof = carpenter.Block(slate, bind, new Vector3(side * 0.5f, 12.62f, 3.12f), new Vector3(0.74f, 0.06f, 0.98f), 0.02f, slope);
            finish.Shingles(roof, 0.3f, 10, slates, 0.7f);
        }

        finish.Timber(carpenter.Beam(timber, bind, new Vector3(0, 13.08f, 2.1f), new Vector3(0, 13.05f, 4.2f), 0.09f, 0.07f, null, 0.02f), 0.3f, 9);

        // The pole by which the cap is turned from the gallery, should the wind ever change.
        finish.Timber(carpenter.Beam(timber, bind, new Vector3(0, 11.35f, -3.3f), new Vector3(0.1f, 6, -4.7f), 0.11f, 0.12f, null, 0.03f, null, 0.3f), 0.4f, 11);

        foreach (int side in new[] { -1, 1 })
        {
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * 2, 11.2f, -2.7f), new Vector3(0.1f, 6.9f, -4.48f), 0.06f, 0.06f, null, 0.02f), 0.4f, 12 + side);
        }
    }

    private void Cross(Carpenter carpenter, Bind bind)
    {
        for (int arm = 0; arm < 4; arm++)
        {
            Arm(carpenter, bind, new Transform3D(new Basis(Vector3.Back, (arm * MathF.PI * 0.5f) + 0.38f), new Vector3(0, 0, arm % 2 == 0 ? 0 : -0.17f)), arm, false);
        }

        carpenter.Lathed(iron, bind, new Vector3(0, 0, -0.34f), new Vector3(0, 0, 0.34f), new Profile((0, 0.3f), (0.2f, 0.36f), (0.7f, 0.34f), (0.85f, 0.2f), (1, 0.05f)), Vector3.Up, 1, 14).Polish(0.3f, 0.4f);
        carpenter.Sculpt.Ball(brass, bind, new Vector3(0, 0, 0.36f), Vector3.One * 0.13f, null, 14);
    }

    // One sail: a long beam with a lattice on one side and a board on the other, and a canvas drawn over the lattice that has been mended often.
    private void Arm(Carpenter carpenter, Bind bind, Transform3D place, int number, bool isLoose)
    {
        float start = 1.55f;
        float end = Reach - 0.15f;
        float wide = 1.75f;
        float Pitch(float along)
            => Mathf.Lerp(0.42f, 0.12f, along / Reach);
        Vector3 On(float across, float along, float off = 0)
            => place * new Vector3(across, along, (across * Pitch(along)) + off);
        finish.Timber(carpenter.Beam(timber, bind, place * new Vector3(0, isLoose ? 0.5f : -0.02f, 0), place * new Vector3(0, Reach, 0), 0.13f, 0.11f, place.Basis.Z, 0.03f, null, 0.45f), 0.45f, number);
        Sheet? bar = null;
        int bars = 12;

        for (int index = 0; index < bars; index++)
        {
            float along = Mathf.Lerp(start, end, index / (bars - 1f));
            float broken = (isLoose || number == 3) && index is 4 or 9 ? 0.55f : 1;
            bar = carpenter.Beam(pale, bind, On(-0.34f, along, 0.05f), On(wide * broken, along + (0.03f * (finish.Roll(index + (number * 13)) - 0.5f)), 0.05f), 0.032f, 0.026f, place.Basis.Z, 0.01f, bar);
        }

        finish.Timber(bar!, 0.4f, number + 20);

        foreach (float across in new[] { 0.62f, 1.2f, wide })
        {
            finish.Timber(carpenter.Beam(pale, bind, On(across, start, 0.1f), On(across, end, 0.1f), 0.028f, 0.022f, place.Basis.Z, 0.01f), 0.4f, number + (int)(across * 10));
        }

        Transform3D board = place * new Transform3D(Basis.Identity, new Vector3(-0.27f, start, 0));
        finish.Boards(carpenter.Panel(timber, bind, board, end - start, _ => 0.13f, 0.025f, 4, 2, (across, up) => ((across - 0.27f) * Pitch(up + start)) + 0.04f), 0.9f, true, 0.8f, 0.02f, 9);

        // The canvas bellies out between the bars it is laced to.
        float from = 1.72f;
        float to = number switch { 0 => 7.9f, 1 => 7.7f, 2 => 6.5f, _ => 7.95f };
        Paint cloth = number switch { 1 => madder.Lit(0.25f), _ => cream };
        Transform3D cover = place * new Transform3D(Basis.Identity, new Vector3(0.9f, from, 0));
        Sheet canvas = carpenter.Panel(cloth, bind, cover, to - from, along => 0.78f + (0.02f * MathF.Sin(along * 40)) - (0.2f * MathF.Pow(along, 9)), 0.012f, 16, 5, (across, up) => ((across + 0.9f) * Pitch(up + from)) + 0.14f + (0.09f * (1 - MathF.Pow(across / 0.8f, 2)) * (0.6f + (0.4f * MathF.Sin(up * MathF.PI / 0.6f)))), null, cloth.Lit(-0.2f));
        finish.Cloth(canvas, 0.2f, number);
        canvas.Light((across, along, _) => (0.2f * MathF.Sin(along * canvas.Pace * MathF.PI / 0.6f)) - (0.16f * MathF.Pow(across / 0.8f, 2)));
        (Paint, float, float, Vector2)[] patches = number switch
        {
            0 => [(sky, -0.2f, 0.32f, new(0.34f, 0.055f)), (madder, 0.36f, 0.7f, new(0.26f, 0.04f))],
            1 => [(cream, 0.22f, 0.2f, new(0.3f, 0.05f)), (pale, -0.34f, 0.58f, new(0.22f, 0.045f))],
            2 => [(pale, 0.1f, 0.5f, new(0.36f, 0.07f)), (moss.Lit(0.2f), -0.35f, 0.8f, new(0.24f, 0.05f))],
            _ => [(madder, -0.16f, 0.18f, new(0.3f, 0.045f)), (sky, 0.24f, 0.46f, new(0.28f, 0.05f)), (pale, -0.3f, 0.84f, new(0.24f, 0.04f))]
        };

        foreach ((Paint patch, float across, float along, Vector2 size) in patches)
        {
            Vector2[] corners = [new(across - size.X, along - size.Y), new(across + (size.X * 0.92f), along - (size.Y * 0.9f)), new(across + size.X, along + size.Y), new(across - (size.X * 0.95f), along + (size.Y * 0.86f))];
            canvas.Area(patch, 0, corners).Follow(canvas.Draw(corners, false, true), 0, 0.09f, (aside, way) => (-0.55f * Bell(aside / 0.022f)) + (0.7f * Bell((MathF.Abs(aside) - 0.035f) / 0.012f) * (Mathf.PosMod(way, 0.09f) < 0.045f ? 1 : -0.4f)));
        }

        canvas.Trim(cloth.Lit(-0.18f), 0.05f, Edges.All, 0.6f);
    }

    private void Window(Carpenter carpenter, Bind bind, Transform3D place, float half, float height, float rise)
    {
        Sheet pane = carpenter.Arched(lamplight with { Glow = 0.5f, Color = new Color(0.93f, 0.74f, 0.44f) }, bind, place, half, height, rise, 0.04f);
        pane.Light((across, along, _) => (0.35f * Bell((across + (along * 0.4f) - 0.1f) / 0.09f)) - (0.5f * along) - (0.4f * Bell((MathF.Abs(across) - half) / 0.08f)));
        pane.Line(timber, 0, 0.045f, [new(0, 0), new(0, 1)], false).Line(timber, 0, 0.045f, [new(-half, 0.42f), new(half, 0.42f)], false);
        finish.Timber(carpenter.Frame(timber, bind, place, half + 0.02f, height + 0.02f, rise + 0.02f, Section.Box(0.055f, 0.07f, 0.02f)), 0.35f, (int)(height * 9));
        finish.Timber(carpenter.Block(timber.Lit(0.1f), bind, place * new Vector3(0, -0.07f, 0.07f), new Vector3(half + 0.13f, 0.045f, 0.13f), 0.02f, place.Basis), 0.3f, 3);
    }

    private void Lantern(Carpenter carpenter, Bind bind, Vector3 foot, float size)
    {
        carpenter.Lathed(iron, bind, foot, foot + new Vector3(0, 0.07f * size, 0), new Profile((0, 0.09f * size), (0.6f, 0.12f * size), (1, 0.09f * size)), null, 1, 8);
        carpenter.Lathed(lamplight with { Glow = 1 }, bind, foot + new Vector3(0, 0.06f * size, 0), foot + new Vector3(0, 0.27f * size, 0), new Profile((0, 0.075f * size), (0.5f, 0.095f * size), (1, 0.07f * size)), null, 1, 8);
        carpenter.Lathed(iron, bind, foot + new Vector3(0, 0.26f * size, 0), foot + new Vector3(0, 0.42f * size, 0), new Profile((0, 0.14f * size), (0.3f, 0.1f * size), (0.7f, 0.05f * size), (1, 0.02f * size)), null, 1, 8);
    }

    private void Cogwheel(Carpenter carpenter, Bind bind, Vector3 middle, float radius, int cogs, Paint paint)
    {
        Section rim = new(new(radius - 0.16f, -0.08f), new(radius - 0.02f, -0.08f), new(radius, -0.05f), new(radius, 0.05f), new(radius - 0.02f, 0.08f), new(radius - 0.16f, 0.08f));
        Limb ring = new(
            (along, turn, ease) =>
            {
                Vector2 at = rim.At(turn, ease);
                return middle + new Vector3(MathF.Sin(along * MathF.Tau) * at.X, at.Y, MathF.Cos(along * MathF.Tau) * at.X);
            },
            (_, _) => bind);
        Sheet felloe = carpenter.Sculpt.Wrap(new Shell(ring, 0, 1, Math.Max(cogs, 18), rim.Count, paint) { Columns = rim.Column });
        finish.Boards(felloe, radius * MathF.Tau / 6, true, 0.7f, 0.014f, 90);
        Sheet? cog = null;
        Sheet? spoke = null;

        for (int index = 0; index < cogs; index++)
        {
            Basis turn = new(Vector3.Up, MathF.Tau * index / cogs);
            cog = carpenter.Beam(paint.Lit(0.12f), bind, middle + (turn * new Vector3(0, 0, radius - 0.03f)), middle + (turn * new Vector3(0, 0, radius + 0.11f)), radius * 0.07f, 0.06f, null, 0.014f, cog, 0.3f);
        }

        for (int index = 0; index < 4; index++)
        {
            Basis turn = new(Vector3.Up, MathF.PI * 0.5f * index);
            spoke = carpenter.Beam(timber, bind, middle + (turn * new Vector3(0, 0, 0.12f)), middle + (turn * new Vector3(0, 0, radius - 0.1f)), 0.06f, 0.05f, null, 0.014f, spoke);
        }

        finish.Timber(cog!, 0.3f, cogs);
        finish.Timber(spoke!, 0.4f, cogs + 1);
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
