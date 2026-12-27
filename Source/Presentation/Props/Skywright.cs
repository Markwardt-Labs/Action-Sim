namespace Markwardt.LingeringSky;

/// <summary>Builds the airship of those who hunt the box: a long, patched bag of dark cloth between bent ribs, a boat that hangs below it by too many ropes, and a harpoon for a prow. Its middle is at the origin and it flies along Z.</summary>
internal sealed class Skywright
{
    private readonly Finisher finish = new();
    private readonly Paint cloth = new(new Color(0.43f, 0.37f, 0.5f));
    private readonly Paint[] cloths = [new(new Color(0.37f, 0.39f, 0.55f)), new(new Color(0.57f, 0.38f, 0.45f)), new(new Color(0.51f, 0.49f, 0.44f)), new(new Color(0.37f, 0.33f, 0.47f))];
    private readonly Paint patch = new(new Color(0.62f, 0.5f, 0.42f));
    private readonly Paint rust = new(new Color(0.47f, 0.32f, 0.29f), 0.1f);
    private readonly Paint iron = new(new Color(0.27f, 0.27f, 0.33f), 0.3f);
    private readonly Paint timber = new(new Color(0.5f, 0.38f, 0.33f));
    private readonly Paint gray = new(new Color(0.5f, 0.44f, 0.42f));
    private readonly Paint rope = new(new Color(0.6f, 0.51f, 0.42f));
    private readonly Paint bone = new(new Color(0.8f, 0.74f, 0.63f));
    private readonly Paint tar = new(new Color(0.2f, 0.19f, 0.25f));
    private readonly Paint lamplight = new(new Color(0.72f, 0.96f, 0.86f), 0, 1);
    private readonly Paint window = new(new Color(0.86f, 0.84f, 0.5f), 0, 0.85f);
    private readonly float level = 5.4f;

    /// <summary>Where its two great lamps are.</summary>
    public IReadOnlyList<Vector3> Lamps { get; } = [new(1.5f, -0.75f, 7.35f), new(-1.5f, -0.75f, 7.35f)];

    /// <summary>Where the vanes are held, those in front first, on its left side. The ones on its right side are across from them.</summary>
    public IReadOnlyList<Vector3> Vanes { get; } = [new(2.15f, -0.9f, 3.4f), new(2.05f, -0.8f, -5.2f)];

    /// <summary>Where the tail turns.</summary>
    public Vector3 Tail { get; } = new(0, 6.45f, -14.3f);

    /// <summary>Where the screw at the stern turns.</summary>
    public Vector3 Screw { get; } = new(0, -0.9f, -9.7f);

    /// <summary>Where the lines are let down from.</summary>
    public IReadOnlyList<Vector3> Winches { get; } = [new(1.95f, -0.3f, 5.6f), new(1.95f, -0.3f, 1.2f)];

    /// <summary>Builds the airship.</summary>
    /// <param name="sculpt">What it is made of: part zero is the ship, part one a vane that reaches to the left, part two one that reaches to the right, part three the tail and part four the screw.</param>
    public void Airship(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.055f };
        Bind bind = Bind.To(0);
        Bag(carpenter, bind);
        Hull(carpenter, bind);
        Castle(carpenter, bind);
        Prow(carpenter, bind);
        Rigging(carpenter, bind);
        Vane(carpenter, Bind.To(1), 1);
        Vane(carpenter, Bind.To(2), -1);
        Fin(carpenter, Bind.To(3));
        Blades(carpenter, Bind.To(4));
    }

    /// <summary>Builds the hook at the end of a line, which hangs from the origin.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Hook(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.055f };
        Bind bind = Bind.To(0);
        carpenter.Sculpt.Hoop(iron, bind, new Vector3(0, -0.06f, 0), Vector3.Back, 0.07f, 0.018f, 1, 14, 5);
        carpenter.Stick(iron, bind, new Vector3(0, -0.12f, 0), new Vector3(0, -0.72f, 0), 0.03f, 0.045f, 8);

        for (int claw = 0; claw < 4; claw++)
        {
            Basis turn = new(Vector3.Up, (claw * MathF.PI * 0.5f) + 0.4f);
            carpenter.Sculpt.Horn(iron, bind, [new Vector3(0, -0.68f, 0), turn * new Vector3(0.16f, -0.78f, 0), turn * new Vector3(0.3f, -0.66f, 0), turn * new Vector3(0.34f, -0.46f, 0)], new Profile((0, 0.04f), (0.6f, 0.03f), (0.8f, 0.034f), (1, 0.004f)), Vector3.Up, 1, 10, 6);
        }

        for (int turn = 0; turn < 4; turn++)
        {
            carpenter.Sculpt.Hoop(rope, bind, new Vector3(0, -0.15f - (turn * 0.04f), 0), Vector3.Up, 0.045f, 0.02f, 1, 10, 5);
        }
    }

    // How thick the bag is along it, from its tail to its nose, and where its middle runs: it has the build of an old, tired fish.
    private float Girth(float along)
        => new Profile((0, 0.32f), (0.04f, 0.95f), (0.14f, 2), (0.3f, 3.25f), (0.5f, 3.95f), (0.68f, 3.85f), (0.82f, 3.05f), (0.92f, 1.95f), (0.98f, 0.85f), (1, 0.25f))[along];

    private Vector3 Spine(float along)
        => new(0.25f * MathF.Sin(along * 5), level + (1.15f * MathF.Pow(1 - along, 3)) - (0.35f * MathF.Pow(along, 4)), Mathf.Lerp(-14.6f, 14.2f, along));

    private Vector3 OnBag(float along, float turn, float ease = 0)
    {
        float angle = turn * MathF.Tau;
        float girth = Girth(along);

        // Between its ribs the cloth swells, and where it has lost air it sags and wrinkles.
        float swell = 0.16f * MathF.Pow(MathF.Abs(MathF.Sin(along * MathF.PI * 7)), 0.7f) * MathF.Min(girth / 2, 1);
        float slack = 0.22f * MathF.Exp(-MathF.Pow((along - 0.36f) / 0.12f, 2)) * MathF.Exp(-MathF.Pow((turn - 0.17f) / 0.09f, 2));
        float lump = 0.12f * MathF.Sin((along * 23) + (angle * 2)) * MathF.Sin((angle * 3) + (along * 9));
        float reach = girth + swell - slack + (lump * MathF.Min(girth / 3, 1)) + ease;
        float up = MathF.Cos(angle);
        return Spine(along) + new Vector3(MathF.Sin(angle) * reach * 0.94f, up * reach * (up < 0 ? 1.06f : 0.98f), 0);
    }

    private void Bag(Carpenter carpenter, Bind bind)
    {
        Limb bag = new((along, turn, ease) => OnBag(along, turn, ease), (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(bag, 0, 1, 50, 36, cloth) { IsClosedAtStart = true, IsClosedAtEnd = true, Fineness = 0.7f });
        finish.Masonry(sheet, 2.05f, 11, cloths, 0.35f, 0.05f);

        // Seams with stitches nobody took much trouble over.
        sheet.Light((across, along, _) => 0.12f * MathF.Sin(across * 26) * Bell((Mathf.PosMod(along * sheet.Pace, 2.05f) - 1.02f) / 0.7f));

        for (int index = 0; index < 15; index++)
        {
            float along = 0.14f + (0.72f * finish.Roll(index + 11));
            float turn = finish.Roll(index + 31) - 0.5f;
            Vector2 size = new(0.35f + (0.6f * finish.Roll(index + 51)), (0.3f + (0.5f * finish.Roll(index + 71))) / sheet.Pace);
            Paint paint = (index % 4) switch { 0 => patch, 1 => rust.Lit(0.2f), 2 => gray, _ => patch.Toned(0.8f) };
            Vector2[] corners = [new(-size.X, along - (size.Y * 0.9f)), new(size.X * 0.85f, along - size.Y), new(size.X, along + (size.Y * 0.8f)), new(-size.X * 0.9f, along + size.Y)];
            sheet.Area(paint, turn, corners).Follow(sheet.Draw(corners, false, true), turn, 0.22f, (aside, way) => (-0.6f * Bell(aside / 0.05f)) + (0.8f * Bell((MathF.Abs(aside) - 0.08f) / 0.03f) * (Mathf.PosMod(way, 0.24f) < 0.11f ? 1 : -0.3f)));
        }

        finish.Cloth(sheet, 0.3f, 3);
        finish.Weather(sheet, 0.25f, 0, 1, 9);

        // It is mostly seen from below, where the light of the ground reaches it.
        sheet.Light((_, _, turn) => (0.22f * MathF.Cos(turn * MathF.Tau)) - (0.2f * Bell((MathF.Abs(turn) - 0.31f) / 0.08f)) + (0.55f * Mathf.SmoothStep(0.33f, 0.5f, MathF.Abs(turn))));

        // Its ribs are bent, and one was mended with a plank.
        for (int rib = 1; rib < 7; rib++)
        {
            float along = rib / 7f;
            float girth = 0.13f - (0.01f * rib % 0.03f);
            Vector3[] way = [.. Enumerable.Range(0, 29).Select(step => OnBag(along + (0.004f * MathF.Sin(step * 1.7f)), (step / 28f) - 0.5f, 0.06f + (0.05f * MathF.Sin((step * 0.9f) + rib))))];
            Sheet hoop = carpenter.Sculpt.Horn(rib % 3 == 0 ? timber : iron, bind, way, new Profile((0, girth), (1, girth)), Vector3.Back, 1.3f, 26, 5);
            finish.Patches(hoop, rust, (_, _) => 0.44f, 0.5f, rib, 0.02f);
        }

        finish.Timber(carpenter.Beam(gray, bind, OnBag(0.43f, 0.12f, 0.2f), OnBag(0.43f, 0.24f, 0.26f), 0.16f, 0.07f, Vector3.Right, 0.02f), 0.4f, 3);

        // The nose is an iron cap with a ring, riveted on like a thimble.
        Limb cap = new((along, turn, ease) => OnBag(along, turn, 0.05f + ease), (_, _) => bind);
        Sheet nose = carpenter.Sculpt.Wrap(new Shell(cap, 0.925f, 1, 6, 24, iron) { IsClosedAtEnd = true });
        finish.Patches(finish.Rivets(finish.Rivets(nose, 0.931f, 0.4f, 0.045f), 0.965f, 0.4f, 0.045f), rust, (_, _) => 0.42f, 0.6f, 6, 0.02f);
        nose.Light((_, _, turn) => 0.45f * Bell((MathF.Abs(turn) - 0.09f) / 0.05f));
        carpenter.Sculpt.Horn(iron, bind, [Spine(0.99f), Spine(1) + new Vector3(0, -0.02f, 0.7f), Spine(1) + new Vector3(0, 0.1f, 1.5f)], new Profile((0, 0.3f), (0.5f, 0.13f), (1, 0.01f)), Vector3.Up, 1, 8, 10);
    }

    // The outline of the boat below the bag.
    private float Broad(float z)
        => new Profile((-9.2f, 1.55f), (-7, 1.95f), (-2, 2.05f), (3, 1.98f), (5.6f, 1.55f), (7.2f, 0.95f), (8.4f, 0.22f))[z];

    private float Sheer(float z)
        => new Profile((-9.2f, 0.65f), (-6, 0.1f), (0, -0.2f), (5, 0), (8.4f, 0.75f))[z];

    private void Hull(Carpenter carpenter, Bind bind)
    {
        Limb hull = new(
            (z, turn, ease) =>
            {
                float angle = turn * MathF.PI;
                float keel = new Profile((-9.2f, -1.5f), (-6, -2.35f), (2, -2.5f), (6, -1.8f), (8.4f, 0.1f))[z];
                float deep = MathF.Pow(MathF.Abs(MathF.Cos(angle)), 0.9f);
                Vector2 outward = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * ease;
                return new Vector3((MathF.Sign(angle) * Broad(z) * MathF.Pow(MathF.Abs(MathF.Sin(angle)), 0.75f)) + outward.X, Mathf.Lerp(Sheer(z), keel, deep) + outward.Y, z);
            },
            (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(hull, -9.2f, 8.4f, 22, 18, timber) { Span = _ => (-0.5f, 0.5f), Thickness = 0.12f, Lining = timber.Lit(-0.3f) });
        sheet.Light((across, z, turn) =>
        {
            float place = (0.5f - MathF.Abs(turn)) * 24;
            float number = MathF.Floor(place);
            float within = place - number;
            return ((finish.Roll((int)number + (int)MathF.Floor(z / 3.8f) + 600) - 0.5f) * 0.4f) + (0.2f * finish.Drift(across * 22, z * 1.4f)) + (0.35f * Bell((within - 0.24f) / 0.1f)) - (0.9f * Bell(within / 0.08f)) - (0.9f * Bell((within - 1) / 0.08f));
        });
        finish.Weather(sheet, 0.3f, 0, 1, 6).Light((_, _, turn) => 0.15f * Mathf.SmoothStep(0.36f, 0.1f, MathF.Abs(turn)));

        // Plates of iron over the holes, and one of something that used to be a sign.
        foreach ((float turn, float z, float x, float y, Paint paint) in new[] { (0.36f, 1.4f, 0.55f, 0.5f, iron), (0.4f, -4.3f, 0.7f, 0.42f, rust), (-0.37f, 3.1f, 0.6f, 0.5f, rust), (-0.4f, -2.2f, 0.75f, 0.45f, iron), (0.38f, 4.4f, 0.4f, 0.42f, patch), (-0.34f, -6.4f, 0.5f, 0.5f, patch) })
        {
            Vector2[] corners = [new(-x, z - y), new(x * 0.9f, z - (y * 0.95f)), new(x, z + y), new(-x * 0.95f, z + (y * 0.9f))];
            sheet.Area(paint, turn, corners).Follow(sheet.Draw(corners, false, true), turn, 0.2f, (aside, way) => (-0.8f * Bell(aside / 0.03f)) + (Mathf.PosMod(way, 0.22f) is { } at ? 0.8f * Bell(new Vector2(MathF.Abs(aside) - 0.075f, at - 0.11f).Length() / 0.025f) : 0));
        }

        // The deck, the keel and a rail that has been broken and tied together again.
        Sheet deck = carpenter.Panel(gray, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, -0.45f, 7.4f)), 16.4f, along => MathF.Max(Broad(7.4f - (along * 16.4f)) - 0.14f, 0.1f), 0.08f, 10, 2);
        finish.Weather(finish.Boards(deck, 0.26f, false, 0.8f, 0.014f, 4), 0.3f);
        carpenter.Sculpt.Horn(tar, bind, [.. new[] { -9.4f, -6, 0, 5, 7.4f, 8.7f }.Select(z => new Vector3(0, new Profile((-9.4f, -1.4f), (-6, -2.4f), (2, -2.55f), (6, -1.85f), (8.7f, 0.9f))[z], z))], new Profile((0, 0.16f), (1, 0.14f)), Vector3.Up, 1.6f, 16, 7);

        foreach (int side in new[] { -1, 1 })
        {
            Vector3[] edge = [.. Enumerable.Range(0, 13).Select(step => Mathf.Lerp(-9.1f, 8.2f, step / 12f)).Select(z => new Vector3(side * Broad(z), Sheer(z) + 0.03f, z))];
            finish.Timber(carpenter.Sweep(timber.Lit(0.12f), bind, edge, Section.Box(0.13f, 0.07f, 0.02f), Vector3.Up), 0.4f, side);
            Sheet? post = null;

            for (int index = 0; index < 11; index++)
            {
                float z = -4.6f + (index * 0.98f);
                Vector3 foot = new(side * Broad(z), Sheer(z), z);
                float tall = index is 4 or 9 ? 0.4f : 0.72f;
                post = carpenter.Beam(timber, bind, foot, foot + new Vector3(side * 0.05f, tall, 0.05f * (finish.Roll(index + 5) - 0.5f)), 0.05f, 0.05f, null, 0.014f, post);
            }

            finish.Timber(post!, 0.4f, 4);
            carpenter.Rope(rope, bind, [.. Enumerable.Range(0, 12).Select(index => -4.6f + (index * 0.89f)).Select(z => new Vector3(side * (Broad(z) + 0.05f), Sheer(z) + 0.62f - (0.12f * MathF.Abs(MathF.Sin(z * 3.2f))), z))], 0.045f, 26, 5);
        }

        // Drums for the lines, sacks for ballast and a few barrels.
        foreach (Vector3 winch in Winches)
        {
            carpenter.Lathed(rope, bind, winch + new Vector3(-0.55f, 0.35f, -0.4f), winch + new Vector3(-0.55f, 0.35f, 0.4f), new Profile((0, 0.36f), (0.08f, 0.36f), (0.1f, 0.24f), (0.9f, 0.24f), (0.92f, 0.36f), (1, 0.36f)), Vector3.Up, 1, 10).Light((_, along, _) => 0.4f * MathF.Sin(along * 90));
            finish.Timber(carpenter.Beam(timber, bind, winch + new Vector3(-0.7f, 0.42f, 0), winch + new Vector3(0.55f, 0.72f, 0), 0.08f, 0.09f, null, 0.02f), 0.4f, 6);
        }

        for (int sack = 0; sack < 12; sack++)
        {
            int side = sack % 2 == 0 ? 1 : -1;
            float z = -5.8f + (sack / 2 * 1.9f) + (0.5f * finish.Roll(sack + 9));
            Vector3 top = new(side * (Broad(z) + 0.18f), Sheer(z) - 0.1f, z);
            carpenter.Rope(rope, bind, [top + new Vector3(side * -0.15f, 0.15f, 0), top - new Vector3(0, 0.3f, 0)], 0.022f, 2, 4);
            finish.Cloth(carpenter.Lathed(sack % 3 == 0 ? patch : gray, bind, top - new Vector3(0, 1.05f + (0.2f * finish.Roll(sack)), 0), top - new Vector3(0, 0.22f, 0), new Profile((0, 0.14f), (0.15f, 0.24f), (0.5f, 0.25f), (0.8f, 0.12f), (0.88f, 0.07f), (1, 0.13f)), null, 1, 7), 0.4f, sack);
        }
    }

    // A crooked house at the stern with windows that are lit at any hour.
    private void Castle(Carpenter carpenter, Bind bind)
    {
        float front = -4.9f;
        float back = -9;

        foreach (int side in new[] { -1, 1 })
        {
            float low = -0.45f;
            Limb wall = new((along, turn, ease) => new Vector3(side * ((Broad(Mathf.Lerp(back, front, along)) * 0.92f) + (0.22f * turn) + ease), Mathf.Lerp(low, 2.1f + (0.22f * MathF.Sin(along * 5)), turn + 0.5f), Mathf.Lerp(back, front, along)), (_, _) => bind);
            Sheet boards = carpenter.Sculpt.Wrap(new Shell(wall, 0, 1, 5, 3, timber) { Span = _ => (-0.5f, 0.5f), Thickness = 0.1f });
            finish.Weather(finish.Boards(boards, 0.3f, true, 0.8f, 0.016f, 8, side + 3), 0.3f, 0, 1, side + 3);
            finish.Patches(boards, rust, (_, _) => 0.26f, 0.5f, side + 8, 0.02f);

            foreach (float z in new[] { -8, -6.9f, -5.8f })
            {
                Transform3D place = new(new Basis(Vector3.Up, side * MathF.PI * 0.5f) * new Basis(Vector3.Back, 0.05f * MathF.Sin(z * 7)), new Vector3(side * ((Broad(z) * 0.92f) + 0.07f), 0.7f, z));
                Pane(carpenter, bind, place, 0.33f, 0.95f, 0.33f);
            }
        }

        foreach ((float z, float turn) in new[] { (front, 0f), (back, MathF.PI) })
        {
            Transform3D place = new(new Basis(Vector3.Up, turn), new Vector3(0, -0.45f, z));
            float half = Broad(z) * 0.92f;
            Sheet boards = carpenter.Panel(timber, bind, place, 2.75f, along => half + (0.22f * (along - 0.4f)), 0.1f, 2, 2);
            finish.Weather(finish.Boards(boards, 0.3f, false, 0.8f, 0.016f, 8, 6), 0.3f, 0, 1, 7);

            foreach (float x in turn == 0 ? new[] { 0.95f } : [-0.75f, 0, 0.75f])
            {
                Pane(carpenter, bind, place * new Transform3D(Basis.Identity, new Vector3(x, 1.15f, 0.03f)), 0.3f, 0.95f, 0.3f);
            }

            if (turn == 0)
            {
                Sheet door = carpenter.Arched(tar.Lit(0.2f), bind, place * new Transform3D(Basis.Identity, new Vector3(-0.35f, 0.02f, 0.05f)), 0.46f, 1.95f, 0.4f, 0.05f);
                finish.Boards(door, 0.18f, false, 0.7f, 0.01f, 9);
            }
        }

        // Its roof was a boat once, laid keel up.
        Limb roof = new(
            (along, turn, ease) =>
            {
                float z = Mathf.Lerp(back - 0.55f, front + 0.7f, along);
                float share = MathF.Abs((along * 2) - 1);
                float half = (Broad(Math.Clamp(z, back, front)) + 0.38f) * (1 - (0.35f * MathF.Pow(share, 4)));
                float angle = turn * MathF.PI;
                return new Vector3(MathF.Sin(angle) * (half + ease), 2.05f + (MathF.Cos(angle) * (1 - (0.3f * share * share)) * 0.85f) + (0.12f * MathF.Sin(along * 6)) + (MathF.Cos(angle) * ease), z);
            },
            (_, _) => bind);
        Sheet top = carpenter.Sculpt.Wrap(new Shell(roof, 0, 1, 10, 12, gray) { Span = _ => (-0.5f, 0.5f), Thickness = 0.09f, Lining = timber.Lit(-0.4f) });
        top.Light((across, along, turn) =>
        {
            float place = (turn + 0.5f) * 14;
            float within = Mathf.PosMod(place, 1);
            return ((finish.Roll((int)place + 50) - 0.5f) * 0.4f) - (0.9f * Bell(within / 0.08f)) - (0.9f * Bell((within - 1) / 0.08f)) + (0.2f * finish.Drift(across * 20, along * 9));
        });
        finish.Weather(top, 0.3f, 0, 1, 12);
        finish.Timber(carpenter.Beam(timber, bind, new Vector3(0, 2.9f, back - 0.4f), new Vector3(0, 2.95f, front + 0.6f), 0.08f, 0.1f, null, 0.02f), 0.4f, 9);

        // A stove pipe with a crook in it.
        carpenter.Sculpt.Horn(iron, bind, [new(0.9f, 2.4f, -7.6f), new(1.35f, 2.9f, -7.6f), new(1.95f, 3.05f, -7.7f), new(2.35f, 3.3f, -7.75f)], new Profile((0, 0.13f), (0.94f, 0.13f), (1, 0.19f)), Vector3.Back, 1, 12, 9);
    }

    private void Prow(Carpenter carpenter, Bind bind)
    {
        // The harpoon lies on a carriage at the bow, longer than any whale would need.
        Vector3 butt = new(0, 0.55f, 4.2f);
        Vector3 tip = new(0, 1.25f, 13.8f);
        Vector3 way = (tip - butt).Normalized();
        finish.Timber(carpenter.Lathed(timber, bind, butt, tip, new Profile((0, 0.13f), (0.06f, 0.2f), (0.5f, 0.16f), (1, 0.11f)), Vector3.Up, 1, 7), 0.5f, 3);

        foreach (float share in new[] { 0.14f, 0.36f, 0.4f, 0.44f, 0.72f, 0.94f })
        {
            carpenter.Sculpt.Hoop(share is > 0.3f and < 0.5f ? rope : iron, bind, butt.Lerp(tip, share), way, 0.19f - (0.06f * share), 0.045f, 1, 14, 5);
        }

        // Its head: a long blade with barbs, bright where it was ground.
        Vector3 point = tip + (way * 2.6f);
        carpenter.Sculpt.Horn(iron.Lit(0.3f), bind, [tip - (way * 0.2f), tip + (way * 0.5f), tip + (way * 1.4f), point], new Profile((0, 0.14f), (0.3f, 0.2f), (0.55f, 0.34f), (0.75f, 0.24f), (1, 0.005f)), Vector3.Up, 0.36f, 14, 8).Light((_, along, turn) => (0.6f * Bell((MathF.Abs(turn) - 0.22f) / 0.05f)) - (0.3f * Bell(along / 0.2f)));

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 root = tip + (way * 1.15f) + new Vector3(side * 0.12f, 0, 0);
            carpenter.Sculpt.Horn(iron.Lit(0.25f), bind, [root, root + new Vector3(side * 0.42f, 0, -0.25f), root + new Vector3(side * 0.6f, -0.05f, -0.95f)], new Profile((0, 0.13f), (0.5f, 0.1f), (1, 0.005f)), Vector3.Up, 0.5f, 9, 6);

            // The carriage, and tusks of iron below that hold on to what it hits.
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * 0.62f, -0.4f, 5.2f), new Vector3(side * 0.16f, 0.75f, 6.2f), 0.09f, 0.12f, null, 0.02f), 0.4f, side + 6);
            carpenter.Sculpt.Horn(iron, bind, [new(side * 0.65f, -0.55f, 7.4f), new(side * 1.05f, -0.75f, 8.7f), new(side * 0.95f, -0.6f, 9.9f), new(side * 0.5f, -0.15f, 10.7f)], new Profile((0, 0.2f), (0.5f, 0.16f), (1, 0.005f)), Vector3.Up, 1, 14, 8).Light((_, along, _) => 0.5f * Bell((along - 0.85f) / 0.1f));
        }

        // Two lamps like the eyes of something that lives deep down.
        foreach (Vector3 lamp in Lamps)
        {
            float side = MathF.Sign(lamp.X);
            Vector3 facing = new Vector3(side * 0.28f, -0.12f, 1).Normalized();
            carpenter.Lathed(iron, bind, lamp - (facing * 0.75f), lamp, new Profile((0, 0.14f), (0.25f, 0.34f), (0.8f, 0.46f), (0.9f, 0.52f), (1, 0.5f)), Vector3.Up, 1, 12).Light((_, _, turn) => 0.4f * MathF.Cos(turn * MathF.Tau));
            Basis look = Basis.LookingAt(-facing, Vector3.Up);
            carpenter.Disc(lamplight, bind, new Transform3D(look, lamp - (facing * 0.03f)), 0.47f, 0.02f, 0.16f, 8).Light((across, along, _) => -0.7f * MathF.Pow(new Vector2(across / 0.47f, (along * 2) - 1).Length(), 4));
            carpenter.Stick(iron, bind, lamp - (facing * 0.02f) + (look.X * -0.48f) + (facing * 0.12f), lamp - (facing * 0.02f) + (look.X * 0.48f) + (facing * 0.12f), 0.035f, null, 6);
            finish.Timber(carpenter.Beam(iron, bind, lamp - (facing * 0.6f), new Vector3(side * 0.7f, -0.6f, 6.3f), 0.09f, 0.09f, null, 0.02f), 0.2f);
        }

        // A skull of some great fish is lashed below the harpoon. It is made of wood, if one looks closely.
        carpenter.Sculpt.Ball(bone, bind, new Vector3(0, 0.25f, 8.75f), new Vector3(0.42f, 0.34f, 0.62f), new Basis(Vector3.Right, 0.3f), 14).Light((_, along, turn) => -1.1f * Bell(new Vector2((MathF.Abs(turn) - 0.13f) * 9, (along - 0.58f) * 7).Length() / 0.8f));

        for (int tooth = -2; tooth <= 2; tooth++)
        {
            carpenter.Sculpt.Horn(bone, bind, [new(tooth * 0.13f, 0.05f, 9.2f - (0.05f * tooth * tooth)), new(tooth * 0.14f, -0.12f, 9.28f - (0.05f * tooth * tooth))], new Profile((0, 0.05f), (1, 0.004f)), null, 1, 3, 5);
        }
    }

    private void Rigging(Carpenter carpenter, Bind bind)
    {
        foreach (int side in new[] { -1, 1 })
        {
            for (int index = 0; index < 11; index++)
            {
                float z = -8.4f + (index * 1.56f);
                float along = Math.Clamp((z * 1.16f + 14.8f) / 28.8f, 0.1f, 0.9f);
                Vector3 low = new(side * Broad(z), Sheer(z) + 0.05f, z);
                Vector3 high = OnBag(along, side * 0.29f, 0.05f);
                Vector3 over = OnBag(along, side * 0.16f, 0.06f);
                Vector3 crest = OnBag(along, side * 0.05f, 0.08f);

                // Each goes over the bag, from which it hangs straight down, and some of them cross.
                carpenter.Rope(rope, bind, [low, high], 0.045f, 2, 5);
                carpenter.Rope(rope, bind, [high, OnBag(along, side * 0.225f, 0.07f), over, OnBag(along, side * 0.1f, 0.08f), crest], 0.045f, 8, 4);

                if (index % 3 == 1)
                {
                    carpenter.Rope(rope, bind, [low, OnBag(Math.Clamp(along + 0.07f, 0, 0.9f), side * 0.3f, 0.05f)], 0.035f, 2, 4);
                }
            }

            carpenter.Rope(rope, bind, [.. Enumerable.Range(0, 13).Select(step => OnBag(0.12f + (step / 12f * 0.78f), side * 0.29f, 0.07f))], 0.07f, 24, 5);
            carpenter.Rope(rope, bind, [.. Enumerable.Range(0, 13).Select(step => OnBag(0.12f + (step / 12f * 0.78f), side * 0.13f, 0.09f))], 0.05f, 24, 4);
        }

        // A ragged pennant on a pole. Nobody has ever made out what it shows.
        carpenter.Stick(iron, bind, OnBag(0.6f, 0, -0.1f), OnBag(0.6f, 0, 2), 0.06f, 0.03f, 6);
        Vector3 mast = OnBag(0.6f, 0, 1.9f);
        Transform3D flown = new(new Basis(Vector3.Down * -1, Vector3.Forward, Vector3.Left), mast + new Vector3(0, -0.45f, 0));
        Sheet pennant = carpenter.Panel(cloths[1].Lit(0.2f), bind, flown, 3.1f, along => (0.42f * (1 - (along * 0.75f))) + 0.02f, 0.02f, 12, 2, (_, up) => 0.24f * MathF.Sin(up * 2.6f) * MathF.Min(up, 1));
        pennant.Cover(bone, (across, along, _) => 0.17f - (MathF.Abs(across) * 0.8f) - (MathF.Abs(along - 0.24f) * 1.6f)).Cover(cloths[3], (across, along, _) => 0.05f - new Vector2(MathF.Abs(across) - 0.07f, (along - 0.24f) * 3.1f).Length());
        finish.Cloth(pennant, 0.4f, 8);
    }

    // A vane like the fin of a fish: spars with torn cloth between them. It is held at the origin and reaches out along X.
    private void Vane(Carpenter carpenter, Bind bind, int side)
    {
        Vector2[] tips = [new(3.4f, 1.9f), new(5, 0.75f), new(5.5f, -0.75f), new(4.7f, -2.1f), new(3, -2.7f)];
        Limb web = new(
            (along, turn, ease) =>
            {
                float place = Math.Clamp(turn + 0.5f, 0, 1) * (tips.Length - 1);
                int from = Math.Min((int)place, tips.Length - 2);
                float within = place - from;
                Vector2 end = tips[from].Lerp(tips[from + 1], within);

                // The edge hangs in arcs from spar to spar, and is torn deeper in places.
                float torn = (0.2f * MathF.Sin(within * MathF.PI)) + (from == 1 ? 0.26f * Bell((within - 0.6f) / 0.16f) : 0) + (from == 3 ? 0.18f * Bell((within - 0.35f) / 0.13f) : 0);
                Vector2 at = end * along * (1 - torn);
                return new Vector3(side * at.X, (0.25f * MathF.Sin(along * 2.4f)) - (0.2f * MathF.Sin(within * MathF.PI) * along) + ease, at.Y);
            },
            (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(web, 0.05f, 1, 5, 24, cloth) { Span = _ => (-0.5f, 0.5f), Thickness = 0.03f, Lining = cloths[0] });
        sheet.Cover(cloths[1], (_, _, turn) => turn is > -0.25f and < 0 ? 1 : -1).Cover(cloths[2], (_, _, turn) => turn > 0.25f ? 1 : -1);
        finish.Weather(finish.Cloth(sheet, 0.35f, 4), 0.25f, 0, 1, side + 2);
        sheet.Light((_, along, turn) => (0.3f * Bell((Mathf.PosMod((turn + 0.5f) * 4, 1) - 0.5f) / 0.25f)) - (0.4f * along * Bell((Mathf.PosMod(((turn + 0.5f) * 4) + 0.5f, 1) - 0.5f) / 0.12f)));

        foreach (Vector2 tip in tips)
        {
            Vector3 At(float along)
                => new(side * tip.X * along, (0.25f * MathF.Sin(along * 2.4f)) + 0.03f, tip.Y * along);
            finish.Timber(carpenter.Sculpt.Horn(timber, bind, [Vector3.Zero, At(0.35f), At(0.7f), At(1.04f)], new Profile((0, 0.13f), (1, 0.045f)), Vector3.Up, 1, 8, 6), 0.4f, (int)(tip.X * 3));
        }

        carpenter.Sculpt.Ball(iron, bind, Vector3.Zero, Vector3.One * 0.3f, null, 12);
    }

    // The tail, which hangs on its hinge at the origin and reaches backward.
    private void Fin(Carpenter carpenter, Bind bind)
    {
        foreach ((int up, float scale) in new[] { (1, 1f), (-1, 0.72f) })
        {
            Vector2[] tips = [new(-0.6f, 3.6f), new(-2.6f, 4.2f), new(-3.9f, 2.7f), new(-3.4f, 0.6f)];
            Limb web = new(
                (along, turn, ease) =>
                {
                    float place = Math.Clamp(turn + 0.5f, 0, 1) * (tips.Length - 1);
                    int from = Math.Min((int)place, tips.Length - 2);
                    float within = place - from;
                    Vector2 at = tips[from].Lerp(tips[from + 1], within) * along * scale * (1 - (0.2f * MathF.Sin(within * MathF.PI)) - (from == 1 ? 0.2f * Bell((within - 0.45f) / 0.14f) : 0));
                    return new Vector3(ease + (0.12f * MathF.Sin(along * 3)), up * at.Y, at.X);
                },
                (_, _) => bind);
            Sheet sheet = carpenter.Sculpt.Wrap(new Shell(web, 0.05f, 1, 5, 18, cloths[1]) { Span = _ => (-0.5f, 0.5f), Thickness = 0.03f, Lining = cloths[1].Lit(-0.1f) });
            finish.Weather(finish.Cloth(sheet, 0.4f, up + 4), 0.25f, 0, 1, up + 4);

            foreach (Vector2 tip in tips)
            {
                Vector3 At(float along)
                    => new((0.12f * MathF.Sin(along * 3)) + 0.02f, up * tip.Y * along * scale, tip.X * along * scale);
                carpenter.Sculpt.Horn(timber, bind, [Vector3.Zero, At(0.5f), At(1.04f)], new Profile((0, 0.13f), (1, 0.04f)), Vector3.Right, 1, 7, 6);
            }
        }

        carpenter.Sculpt.Ball(iron, bind, Vector3.Zero, new Vector3(0.36f, 0.42f, 0.4f), null, 12);
    }

    // The screw at the stern is made of four oars.
    private void Blades(Carpenter carpenter, Bind bind)
    {
        carpenter.Lathed(iron, bind, new Vector3(0, 0, -0.45f), new Vector3(0, 0, 0.6f), new Profile((0, 0.06f), (0.2f, 0.24f), (0.6f, 0.22f), (1, 0.1f)), Vector3.Up, 1, 10);

        for (int blade = 0; blade < 4; blade++)
        {
            Basis turn = new Basis(Vector3.Back, (blade * MathF.PI * 0.5f) + 0.3f) * new Basis(Vector3.Up, 0.5f);
            carpenter.Stick(timber, bind, turn * new Vector3(0, 0.1f, 0), turn * new Vector3(0, 1.2f, 0), 0.06f, 0.05f, 7);
            finish.Weather(carpenter.Panel(blade == 2 ? patch : gray, bind, new Transform3D(turn, turn * new Vector3(0, 1, 0)), blade == 1 ? 0.75f : 1.15f, along => 0.12f + (0.13f * MathF.Sin(MathF.Min(along * 1.5f, 1.4f))), 0.04f, 6, 2), 0.4f, 0, 1, blade);
        }
    }

    private void Pane(Carpenter carpenter, Bind bind, Transform3D place, float half, float height, float rise)
    {
        Sheet pane = carpenter.Arched(window, bind, place, half, height, rise, 0, 4);
        pane.Light((across, along, _) => 0.2f - (0.5f * along) - (0.35f * Bell((MathF.Abs(across) - half) / 0.1f)));
        pane.Line(tar, 0, 0.045f, [new(0, 0), new(0, 1)], false).Line(tar, 0, 0.045f, [new(-half, 0.45f), new(half, 0.45f)], false);
        carpenter.Frame(iron, bind, place, half + 0.02f, height + 0.02f, rise, Section.Molding(0.065f, 0.06f), true, 4);
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
