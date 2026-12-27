namespace Markwardt.LingeringSky;

/// <summary>Builds what floats, what once did and what will one day: the hulk, the punts, the raft, a boat on trestles and a wreck. Each has its bow along Z.</summary>
internal sealed class Shipwright
{
    private readonly Finisher finish = new();
    private readonly Paint timber = new(new Color(0.6f, 0.46f, 0.34f));
    private readonly Paint gray = new(new Color(0.55f, 0.48f, 0.42f));
    private readonly Paint pale = new(new Color(0.82f, 0.67f, 0.47f));
    private readonly Paint dark = new(new Color(0.36f, 0.28f, 0.25f));
    private readonly Paint tar = new(new Color(0.27f, 0.25f, 0.29f));
    private readonly Paint teal = new(new Color(0.36f, 0.56f, 0.56f));
    private readonly Paint cream = new(new Color(0.93f, 0.86f, 0.7f));
    private readonly Paint madder = new(new Color(0.75f, 0.37f, 0.31f));
    private readonly Paint ocher = new(new Color(0.9f, 0.68f, 0.34f));
    private readonly Paint sky = new(new Color(0.48f, 0.64f, 0.74f));
    private readonly Paint leaf = new(new Color(0.52f, 0.64f, 0.4f));
    private readonly Paint moss = new(new Color(0.46f, 0.54f, 0.31f));
    private readonly Paint weed = new(new Color(0.34f, 0.42f, 0.31f));
    private readonly Paint rope = new(new Color(0.78f, 0.66f, 0.46f));
    private readonly Paint iron = new(new Color(0.3f, 0.3f, 0.36f), 0.25f);
    private readonly Paint brass = new(new Color(0.86f, 0.64f, 0.3f), 0.45f);
    private readonly Paint lamplight = new(new Color(1, 0.82f, 0.48f), 0, 1);

    /// <summary>Where the lamp hangs in the cabin of the hulk.</summary>
    public Vector3 HulkLamp { get; } = new(0.35f, 3.42f, -7);

    /// <summary>Builds the hulk, a small ship that ran aground long ago and is somebody's own place now.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Hulk(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.03f };
        Bind bind = Bind.To(0);
        Hull(carpenter, bind);
        Decks(carpenter, bind);
        Bulwarks(carpenter, bind);
        Mast(carpenter, bind);
        Cabin(carpenter, bind);
        Den(carpenter, bind);
        Bow(carpenter, bind);
        Bunting(carpenter, bind);
    }

    /// <summary>Builds a punt, whose floor lies a hand above the water at the origin.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Punt(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.03f };
        Bind bind = Bind.To(0);
        Trough(carpenter, bind, Transform3D.Identity, 2.5f, 0.62f, -0.14f, 0.46f, teal, 1);
        Sheet floor = carpenter.Panel(timber, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, 0.27f, 1.95f)), 3.9f, along => 0.55f - (0.1f * MathF.Pow(MathF.Abs((along * 2) - 1), 6)), 0.02f, 8, 2);
        finish.Weather(finish.Boards(floor, 0.155f, false, 0.8f, 0.009f, 4), 0.25f, 0, 1, 2);

        // A deck at each end, a bench in the middle and a coil of rope.
        foreach (int end in new[] { -1, 1 })
        {
            finish.Boards(carpenter.Block(pale, bind, new Vector3(0, 0.43f, end * 2.02f), new Vector3(0.6f, 0.022f, 0.3f), 0.012f), 0.15f, true, 0.8f, 0.008f, 4, end + 2);
        }

        carpenter.Sculpt.Hoop(rope, bind, new Vector3(0.12f, 0.48f, 2), Vector3.Up, 0.15f, 0.028f, 1, 21, 5);
        carpenter.Sculpt.Hoop(rope.Toned(0.92f), bind, new Vector3(0.13f, 0.52f, 2), Vector3.Up, 0.12f, 0.026f, 1, 19, 5);
        carpenter.Rope(rope, bind, carpenter.Hang(new Vector3(0.12f, 0.5f, 2.12f), new Vector3(0, 0.47f, 2.62f), 0.05f, 5), 0.018f, 8);

        // A lantern on a bent rod at the bow, which is out by day.
        sculpt.Horn(iron, bind, [new(-0.42f, 0.42f, 2.1f), new(-0.44f, 0.95f, 2.14f), new(-0.4f, 1.26f, 2.24f), new(-0.34f, 1.24f, 2.42f)], new Profile((0, 0.018f), (1, 0.012f)), null, 1, 12, 6);
        Lantern(carpenter, bind, new Vector3(-0.34f, 0.9f, 2.42f), 0.8f);
    }

    /// <summary>Builds two punts lashed together under one floor of planks, which lies at the origin.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Raft(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.03f };
        Bind bind = Bind.To(0);

        foreach (int side in new[] { -1, 1 })
        {
            Trough(carpenter, bind, new Transform3D(new Basis(Vector3.Up, side * 0.015f), new Vector3(side * 0.94f, -0.5f, 0.05f * side)), 3.05f, 0.76f, -0.1f, 0.47f, side < 0 ? teal : madder, side + 4);
        }

        int count = 19;

        for (int index = 0; index < count; index++)
        {
            float along = Mathf.Lerp(-2.6f, 2.6f, index / (count - 1f));
            float wide = 1.73f + (0.07f * (finish.Roll(index + 20) - 0.5f));
            float slant = 0.03f * (finish.Roll(index + 50) - 0.5f);
            Paint tone = finish.Roll(index + 80) switch { < 0.18f => pale, < 0.3f => gray, _ => timber };
            finish.Weather(finish.Timber(carpenter.Block(tone, bind, new Vector3(0.03f * finish.Roll(index), -0.033f, along), new Vector3(wide, 0.032f, 0.133f), 0.012f, new Basis(Vector3.Up, slant)), 0.4f, index), 0.2f, 0, 1, index);
        }

        // Ropes hold it all together, more or less.
        foreach (float along in new[] { -2.05f, 2.1f })
        {
            foreach (int side in new[] { -1, 1 })
            {
                for (int turn = 0; turn < 3; turn++)
                {
                    float z = along + (turn * 0.055f);
                    float x = side * 1.7f;
                    carpenter.Rope(rope, bind, [new(x - (side * 0.5f), -0.012f, z), new(x - (side * 0.1f), 0.004f, z), new(x + (side * 0.075f), -0.05f, z), new(x + (side * 0.06f), -0.2f, z), new(x - (side * 0.05f), -0.34f, z)], 0.022f, 10);
                }
            }
        }
    }

    /// <summary>Builds a boat that is half finished and stands on trestles.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Boat(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.03f };
        Bind bind = Bind.To(0);
        float foot = 0.46f;

        foreach (float z in new[] { -1.45f, 1.35f })
        {
            finish.Timber(carpenter.Block(timber, bind, new Vector3(0, foot - 0.02f, z), new Vector3(0.72f, 0.05f, 0.06f), 0.012f), 0.4f, 1);

            foreach (int side in new[] { -1, 1 })
            {
                foreach (int lean in new[] { -1, 1 })
                {
                    finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * 0.52f, foot - 0.03f, z), new Vector3(side * 0.62f, 0, z + (lean * 0.28f)), 0.035f, 0.035f, null, 0.01f), 0.4f, side + lean);
                }

                carpenter.Beam(timber, bind, new Vector3(side * 0.58f, 0.17f, z - 0.2f), new Vector3(side * 0.58f, 0.17f, z + 0.2f), 0.02f, 0.03f, null, 0.008f);
            }
        }

        // Only the lower planks are on, more of them on one side than on the other.
        Skiff(carpenter, bind, new Transform3D(Basis.Identity, new Vector3(0, foot + 0.05f, 0)), pale, [(1, 0, -1, 1), (1, 1, -1, 1), (1, 2, -1, 0.35f), (-1, 0, -1, 1), (-1, 1, -0.6f, 1)], 9, 0.74f, 2);

        // The next plank lies beside it, with shavings below and a pot of pitch.
        finish.Timber(carpenter.Beam(pale, bind, new Vector3(1.02f, 0.02f, -1.3f), new Vector3(0.9f, 0.03f, 1.15f), 0.09f, 0.018f, Vector3.Up, 0.008f), 0.4f, 7);

        for (int curl = 0; curl < 9; curl++)
        {
            Vector3 place = new((finish.Roll(curl) - 0.5f) * 1.3f, 0.03f, (finish.Roll(curl + 9) - 0.5f) * 2.6f);
            sculpt.Hoop(pale.Lit(0.2f), bind, place, new Vector3(finish.Roll(curl + 3) - 0.5f, 0.4f, finish.Roll(curl + 6) - 0.5f), 0.035f, 0.012f, 0.3f, 9, 4);
        }

        carpenter.Lathed(iron, bind, new Vector3(-0.45f, 0, 0.35f), new Vector3(-0.45f, 0.2f, 0.35f), new Profile((0, 0.1f), (0.3f, 0.13f), (0.8f, 0.11f), (1, 0.13f)), null, 1, 10);
    }

    /// <summary>Builds the wreck of a small boat that lies half sunk in dry ground.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Wreck(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.03f };
        Bind bind = Bind.To(0);
        Transform3D place = new(new Basis(Vector3.Back, -0.26f) * new Basis(Vector3.Right, 0.06f), new Vector3(-0.06f, -0.13f, 0));
        Skiff(carpenter, bind, place, gray, [(1, 0, -1, 1), (1, 1, -1, 1), (1, 2, -0.75f, 0.2f), (1, 3, -0.95f, -0.2f), (-1, 0, -1, 1), (-1, 1, -1, 0.9f), (-1, 2, -1, 0.4f), (-1, 2, 0.66f, 1), (-1, 3, -0.96f, 0.1f)], 7, 0.72f, 5, weed);

        // One oar was never taken along. Something has begun to grow over it.
        finish.Timber(carpenter.Stick(gray, bind, new Vector3(-0.2f, 0.42f, -1.2f), new Vector3(0.78f, 0.02f, 0.9f), 0.028f, 0.024f, 7), 0.4f, 4);
        finish.Weather(carpenter.Panel(gray, bind, new Transform3D(new Basis(Vector3.Up, 0.43f) * new Basis(Vector3.Right, 1.72f), new Vector3(0.76f, 0.03f, 0.86f)), 0.62f, along => 0.05f + (0.05f * MathF.Sqrt(along)), 0.02f, 5, 2), 0.4f, 0, 1, 3);

        for (int strand = 0; strand < 14; strand++)
        {
            float z = (finish.Roll(strand + 70) - 0.5f) * 3.6f;
            Vector3 root = place * new Vector3((finish.Roll(strand + 90) - 0.5f) * 0.9f, 0.2f, z);
            sculpt.Horn(weed, bind, [root, root + new Vector3(0.04f, 0.2f, 0.03f), root + new Vector3(0.12f * (finish.Roll(strand) - 0.3f), 0.36f + (0.2f * finish.Roll(strand + 5)), 0.08f)], new Profile((0, 0.022f), (0.6f, 0.016f), (1, 0.002f)), null, 0.4f, 5, 4);
        }
    }

    // The outline of the hulk as seen from above: half its width at a place along it.
    private float Broad(float z)
        => new Profile((-9.35f, 2.86f), (-8, 3.02f), (-5, 3.12f), (4, 3.12f), (6.6f, 3.05f), (7.4f, 2.74f), (8.4f, 2.22f), (9.3f, 1.62f), (9.95f, 0.86f), (10.3f, 0.12f))[z];

    private float Sheer(float z)
        => new Profile((-9.35f, 1.72f), (-7, 1.5f), (0, 1.44f), (6.7f, 1.5f), (8.5f, 1.68f), (10.3f, 1.95f))[z];

    private void Hull(Carpenter carpenter, Bind bind)
    {
        Limb hull = new(
            (z, turn, ease) =>
            {
                float angle = turn * MathF.PI;
                float keel = new Profile((-9.35f, -0.9f), (-7, -1.7f), (6, -1.7f), (9, -0.7f), (10.3f, 0.9f))[z];
                float wide = Broad(z) * MathF.Pow(MathF.Abs(MathF.Sin(angle)), 0.62f);
                float deep = MathF.Pow(MathF.Abs(MathF.Cos(angle)), 0.72f);
                Vector2 outward = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * ease;
                return new Vector3((MathF.Sign(angle) * wide) + outward.X, Mathf.Lerp(Sheer(z), keel, deep) + outward.Y, z + (0.5f * (1 - deep) * Mathf.SmoothStep(8, 10.3f, z)));
            },
            (_, _) => bind);
        float[] rows = [-9.35f, -8.4f, -7, -5, -2.5f, 0, 2.5f, 5, 6.6f, 7.4f, 8.2f, 8.9f, 9.4f, 9.8f, 10.1f, 10.3f];
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(hull, -9.35f, 10.3f, rows.Length - 1, 22, timber) { Span = _ => (-0.5f, 0.5f), Rows = share => (rows[(int)MathF.Round(share * (rows.Length - 1))] + 9.35f) / 19.65f, Fineness = 0.8f });

        // Planks run from end to end, and the topmost ones were painted once.
        sheet.Light((across, z, turn) =>
        {
            float place = (MathF.Abs(turn) - 0.5f) * -26;
            float number = MathF.Floor(place);
            float within = place - number;
            float joint = Mathf.PosMod(z + (finish.Roll((int)number + (turn < 0 ? 60 : 30)) * 5), 4.6f);
            return ((finish.Roll((int)number + (int)MathF.Floor(z / 4.6f) + 300) - 0.5f) * 0.3f) + (0.2f * finish.Drift(across * 26, z * 1.6f)) + (0.35f * Bell((within - 0.22f) / 0.1f)) - (0.85f * Bell(within / 0.07f)) - (0.85f * Bell((within - 1) / 0.07f)) - (0.6f * Bell(joint / 0.03f));
        });
        sheet.Cover(teal, (_, z, turn) => (0.09f + (0.07f * finish.Drift(z * 0.8f, turn * 60)) + (0.05f * finish.Drift(z * 5, turn * 90)) - (0.5f - MathF.Abs(turn))) * 4, 0.012f);
        sheet.Cover(cream, (_, z, turn) => (0.012f - MathF.Abs(0.115f - (0.5f - MathF.Abs(turn))) + (0.012f * finish.Drift(z * 3, turn * 40))) * 4, 0.006f);
        finish.Patches(sheet, moss, (_, turn) => 0.52f - (1.3f * MathF.Abs(MathF.Abs(turn) - 0.27f)), 0.8f, 3, 0.05f);
        finish.Patches(sheet, weed, (_, turn) => 1.1f - (3.6f * MathF.Abs(turn)), 0.6f, 6, 0.05f);
        finish.Weather(sheet, 0.24f, 0, 1, 7);
        sheet.Light((_, _, turn) => -0.6f * Mathf.SmoothStep(0.36f, 0.14f, MathF.Abs(turn)));

        // The stern is flat. A name was carved into it once, of which two letters are left.
        float keel = -0.9f;
        float tall = Sheer(-9.35f) - keel;
        float Across(float along)
            => Broad(-9.35f) * MathF.Pow(MathF.Max(1 - MathF.Pow(1 - along, 2 / 0.72f), 0.0001f), 0.31f);
        Sheet stern = carpenter.Panel(timber, bind, new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(0, keel, -9.34f)), tall, Across, 0.03f, 10, 4, null, share => MathF.Pow(share, 1.8f));
        finish.Weather(finish.Boards(stern, 0.24f, true, 0.85f, 0.012f, 3.4f, 5), 0.24f, 0.6f, 0.5f, 4);
        stern.Cover(teal, (across, along, _) => ((along - 0.82f) * tall) + (0.12f * finish.Drift(across * 3, along * 20)), 0.01f);
        finish.Patches(stern, moss, (share, _) => 0.4f - (0.2f * share), 0.7f, 8, 0.05f);
        stern.Line(cream, 0, 0.05f, [new(-0.75f, 0.68f), new(-0.75f, 0.79f), new(-0.42f, 0.69f), new(-0.42f, 0.8f)], false).Line(cream, 0, 0.05f, [new(0.5f, 0.68f), new(0.7f, 0.79f), new(0.9f, 0.68f)], false).Trim(timber.Lit(0.1f), 0.09f, Edges.End | Edges.Sides, 0.8f);

        // Where the mere broke her side, somebody nailed boards over the hole.
        foreach ((float y, float z, float half, float slant) in new[] { (0.95f, 1.1f, 0.62f, 0.05f), (0.74f, 1.2f, 0.72f, -0.03f), (0.52f, 1.05f, 0.6f, 0.08f), (0.75f, 1.2f, 0.42f, 1.5f) })
        {
            finish.Timber(carpenter.Block(pale, bind, new Vector3(3.09f, y, z), new Vector3(0.025f, 0.1f, half), 0.01f, new Basis(Vector3.Right, slant)), 0.4f, (int)(y * 20)).Stud(iron, 0.25f, new(0, 0.06f), 0.014f).Stud(iron, 0.25f, new(0, 0.94f), 0.014f);
        }
    }

    private void Decks(Carpenter carpenter, Bind bind)
    {
        Transform3D flat = new(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, 1.5f, 7.1f));
        Sheet deck = carpenter.Panel(gray, bind, flat, 16.4f, along => Broad(7.1f - (along * 16.4f)) - 0.04f, 0.04f, 10, 6);
        finish.Weather(finish.Boards(deck, 0.24f, false, 0.85f, 0.012f, 5), 0.26f, 0, 1, 4);
        finish.Patches(deck, moss, (_, turn) => MathF.Max(MathF.Abs(turn) - 0.32f, 0) * 3.2f, 0.7f, 5, 0.06f);
        deck.Light((_, _, turn) => -0.6f * Bell((0.5f - MathF.Abs(turn)) / 0.03f));

        // The bow deck lies a step higher.
        Transform3D fore = new(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, 1.7f, 10.1f));
        Sheet bow = carpenter.Panel(gray, bind, fore, 3.42f, along => Broad(10.1f - (along * 3.42f)) - 0.03f, 0.04f, 9, 6);
        finish.Weather(finish.Boards(bow, 0.24f, false, 0.85f, 0.012f, 5, 2), 0.24f, 0, 1, 5);
        finish.Timber(carpenter.Block(timber, bind, new Vector3(0, 1.59f, 6.68f), new Vector3(3, 0.1f, 0.03f), 0.012f), 0.4f, 3);

        // A hatch, which is nailed shut because of the crab.
        Sheet hatch = carpenter.Block(timber, bind, new Vector3(1.55f, 1.53f, 4.9f), new Vector3(0.6f, 0.05f, 0.6f), 0.02f);
        finish.Rimmed(finish.Boards(hatch, 0.2f, false, 0.8f, 0.01f, 9), 0.05f, 0.5f);
    }

    private void Bulwarks(Carpenter carpenter, Bind bind)
    {
        // The right side is open where one climbs aboard.
        foreach ((int side, float from, float to) in new[] { (-1, -5.55f, 7.1f), (1, -1.8f, 7.1f), (1, -5.55f, -3.6f) })
        {
            int count = Math.Max((int)MathF.Ceiling((to - from) / 1.6f), 1) + 1;
            Vector3[] way = [.. Enumerable.Range(0, count).Select(index => Mathf.Lerp(from, to, index / (count - 1f))).Select(z => new Vector3(side * (Broad(z) - 0.06f), 1.84f, z))];
            Sheet wall = carpenter.Sweep(teal, bind, way, Section.Box(0.055f, 0.36f, 0.015f), Vector3.Up);
            finish.Weather(wall, 0.28f, 0, 1, side + 5);
            finish.Patches(wall, gray, (_, _) => 0.42f, 0.4f, side + 6, 0.01f);
            wall.Light((across, z, _) => 0.14f * finish.Drift(across * 30, z * wall.Pace * 1.4f));
            finish.Timber(carpenter.Sweep(timber.Lit(0.12f), bind, [.. way.Select(point => point with { Y = 2.21f })], Section.Box(0.12f, 0.035f, 0.014f), Vector3.Up), 0.4f, side);

            foreach (Vector3 post in new[] { way[0], way[^1] })
            {
                finish.Timber(carpenter.Beam(timber, bind, post with { Y = 1.4f }, post with { Y = 2.4f }, 0.085f, 0.085f, null, 0.025f), 0.4f, 9);
                carpenter.Sculpt.Ball(timber.Lit(0.15f), bind, post with { Y = 2.45f }, Vector3.One * 0.09f, null, 10);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            Vector3[] low = [.. new[] { 7.1f, 7.6f, 8.3f, 9, 9.5f, 9.95f, 10.25f }.Select(z => new Vector3(side * (Broad(z) - 0.05f), 1.78f, z + (0.4f * Mathf.SmoothStep(8, 10.3f, z))))];
            finish.Timber(carpenter.Sweep(timber, bind, low, Section.Box(0.06f, 0.09f, 0.02f), Vector3.Up), 0.4f, 12);
        }
    }

    private void Mast(Carpenter carpenter, Bind bind)
    {
        Vector3 foot = new(0, 1.45f, 3.2f);
        Vector3 top = new(0.06f, 8.05f, 3.12f);
        Sheet mast = carpenter.Lathed(timber, bind, foot, top, new Profile((0, 0.31f), (0.03f, 0.31f), (0.05f, 0.24f), (0.7f, 0.2f), (0.97f, 0.16f), (1, 0.12f)), null, 1, 10);
        finish.Timber(mast, 0.5f, 5);

        foreach (float height in new[] { 0.2f, 0.22f, 0.24f, 0.72f, 0.74f })
        {
            mast.Band(rope, height, height + 0.014f).Light((across, along, _) => MathF.Abs(along - height - 0.007f) < 0.008f ? 0.4f * MathF.Sin((across * 60) + (along * 900)) : 0);
        }

        carpenter.Sculpt.Ball(brass, bind, top + new Vector3(0, 0.07f, 0), Vector3.One * 0.14f, null, 12);

        // The yard is left, and on it a roll of canvas that nobody unrolls.
        Vector3 left = new(-2.3f, 6.5f, 3.42f);
        Vector3 right = new(2.3f, 6.72f, 3.3f);
        finish.Timber(carpenter.Lathed(timber, bind, left, right, new Profile((0, 0.05f), (0.5f, 0.1f), (1, 0.05f)), Vector3.Up, 1, 7), 0.5f, 2);
        Vector3[] roll = [.. Enumerable.Range(0, 10).Select(index => index / 9f).Select(share => left.Lerp(right, 0.12f + (share * 0.76f)) + new Vector3(0, -0.16f - (0.05f * MathF.Sin(share * 9)), 0.02f))];
        carpenter.Sculpt.Horn(cream.Toned(0.92f), bind, roll, new Profile((0, 0.05f), (0.1f, 0.12f), (0.3f, 0.14f), (0.5f, 0.11f), (0.7f, 0.15f), (0.9f, 0.12f), (1, 0.05f)), Vector3.Up, 1.1f, 24, 10).Light((across, along, turn) => (0.2f * MathF.Cos(turn * MathF.Tau)) + (0.25f * MathF.Sin((across * 24) + (along * 30))));

        foreach (float share in new[] { 0.24f, 0.42f, 0.6f, 0.78f })
        {
            carpenter.Sculpt.Hoop(rope, bind, left.Lerp(right, share) - new Vector3(0, 0.09f, 0), right - left, 0.17f, 0.018f, 1, 14, 5);
        }

        // A barrel to look out from, reached by a ladder of ropes.
        Vector3 nest = new(0.04f, 7.02f, 3.14f);
        Sheet barrel = carpenter.Sculpt.Wrap(new Shell(new Limb((along, turn, ease) => nest + new Vector3(MathF.Sin(turn * MathF.Tau) * (0.5f + (0.07f * MathF.Sin(along * MathF.PI)) + ease), along * 0.72f, MathF.Cos(turn * MathF.Tau) * (0.5f + (0.07f * MathF.Sin(along * MathF.PI)) + ease)), (_, _) => bind), 0, 1, 5, 16, timber) { Thickness = 0.05f });
        finish.Boards(barrel, 0.2f, false, 0.8f, 0.012f, 9).Band(iron, 0.12f, 0.2f).Band(iron, 0.8f, 0.88f);
        carpenter.Lathed(dark, bind, nest + new Vector3(0, 0.02f, 0), nest + new Vector3(0, 0.07f, 0), new Profile((0, 0.48f), (1, 0.48f)), null, 1, 12);

        foreach (int side in new[] { -1, 1 })
        {
            Vector3[] feet = [new(side * 3, 2.2f, 2.35f), new(side * 3, 2.2f, 3.1f), new(side * 3, 2.2f, 3.85f)];
            Vector3 high = new(side * 0.2f, 6.9f, 3.14f);

            foreach (Vector3 end in feet)
            {
                carpenter.Rope(rope, bind, [end, end.Lerp(high, 0.5f), high], 0.026f, 3, 5);
            }

            for (int rung = 1; rung < 9; rung++)
            {
                float share = rung / 10.5f;
                carpenter.Rope(rope, bind, [feet[0].Lerp(high, share), feet[1].Lerp(high, share) - new Vector3(0, 0.03f, 0), feet[2].Lerp(high, share)], 0.018f, 2, 4);
            }
        }

        carpenter.Rope(rope, bind, carpenter.Hang(top - new Vector3(0, 0.4f, 0), new Vector3(0, 2.2f, 11.1f), 0.12f, 5), 0.022f, 8, 5);
    }

    private void Cabin(Carpenter carpenter, Bind bind)
    {
        // Walls of boards that were once doors, crates and other boats.
        Paint[] boards = [timber, gray, pale, teal, madder.Toned(0.95f), cream.Toned(0.85f)];

        void Wall(Transform3D place, float width, int count, int seed)
        {
            for (int index = 0; index < count; index++)
            {
                float across = ((index + 0.5f) / count * width) - (width * 0.5f);
                Paint paint = boards[(int)(MathF.Pow(finish.Roll(seed + index), 1.5f) * boards.Length)];
                Sheet board = carpenter.Block(paint, bind, place * new Vector3(across, 1.3f + (0.02f * finish.Roll(seed + index + 40)), 0.02f * finish.Roll(seed + index + 80)), new Vector3((width / count * 0.5f) - 0.006f, 1.31f, 0.07f), 0.014f, place.Basis);
                finish.Weather(finish.Timber(board, 0.35f, seed + index), 0.25f, 0.3f, 0.2f, index);

                if (paint != timber && paint != gray)
                {
                    finish.Patches(board, gray, (_, _) => 0.36f, 0.25f, seed + index, 0.01f);
                }
            }
        }

        Wall(new Transform3D(Basis.Identity, new Vector3(0, 1.48f, -9.12f)), 6, 17, 100);

        foreach (int side in new[] { -1, 1 })
        {
            Wall(new Transform3D(new Basis(Vector3.Up, side * MathF.PI * 0.5f), new Vector3(side * 3.02f, 1.48f, -7.4f)), 3.6f, 10, 200 + (side * 30));
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * 2.98f, 1.45f, -5.55f), new Vector3(side * 2.98f, 4.12f, -5.55f), 0.12f, 0.12f, null, 0.03f), 0.45f, side + 2);
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * 2.9f, 3.35f, -5.55f), new Vector3(side * 2.2f, 4.02f, -5.55f), 0.05f, 0.07f, Vector3.Back, 0.015f), 0.4f, side + 4);

            // A round window on each side, taken from who knows where.
            foreach (float turn in new[] { 0, MathF.PI })
            {
                Transform3D port = new(new Basis(Vector3.Up, (side * MathF.PI * 0.5f) + turn), new Vector3(side * (turn == 0 ? 3.1f : 2.94f), 3.05f, -7.2f));
                carpenter.Disc(lamplight with { Glow = 0.4f, Color = new Color(0.9f, 0.78f, 0.55f) }, bind, port, 0.34f, 0.015f).Light((across, along, _) => (0.4f * Bell((across + (along * 0.5f) - 0.2f) / 0.05f)) - (0.3f * along)).Line(brass, 0, 0.03f, [new(0, 0), new(0, 1)], false).Line(brass, 0, 0.03f, [new(-0.34f, 0.5f), new(0.34f, 0.5f)], false);
                carpenter.Sculpt.Hoop(brass, bind, port.Origin, port.Basis.Z, 0.36f, 0.05f, 1, 22, 6);
            }
        }

        finish.Timber(carpenter.Beam(timber, bind, new Vector3(-3.1f, 4.05f, -5.5f), new Vector3(3.1f, 4.05f, -5.5f), 0.1f, 0.1f, null, 0.03f), 0.45f, 8);

        foreach (float z in new[] { -6.4f, -7.4f, -8.4f })
        {
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(-3, 4.04f, z), new Vector3(3, 4.04f, z), 0.06f, 0.07f, null, 0.02f), 0.4f, (int)(z * -4));
        }

        // The roof is tarred canvas over boards, with moss on it and a chimney from a stove that was never carried in.
        Limb roof = new((along, turn, ease) => new Vector3(turn * 6.44f, 4.31f + (0.05f * MathF.Cos(turn * MathF.PI)) + ease, Mathf.Lerp(-9.34f, -5.02f, along)), (_, _) => bind);
        Sheet top = carpenter.Sculpt.Wrap(new Shell(roof, 0, 1, 2, 8, tar.Lit(0.25f)) { Span = _ => (-0.5f, 0.5f), Thickness = 0.2f, Lining = timber.Lit(-0.3f) });
        finish.Weather(finish.Boards(top, 0.86f, true, 0.6f, 0.02f, 30), 0.35f, 0, 1, 3);
        finish.Patches(top, moss, (share, turn) => 0.34f + (0.2f * MathF.Abs(turn)) - (0.2f * share), 0.9f, 12, 0.07f);
        top.Trim(timber, 0.07f, Edges.All, 0.8f);

        // The painted plank: three figures, a sun and more stars than they could count.
        Transform3D sign = new(new Basis(Vector3.Right, -0.12f) * new Basis(Vector3.Back, 0.035f), new Vector3(0, 4.28f, -4.98f));
        Sheet plank = carpenter.Panel(sky, bind, sign, 0.62f, along => 1.72f + (0.03f * MathF.Sin(along * 9)), 0.05f, 2, 4);
        plank.Cover(leaf, (across, along, _) => 0.2f + (0.03f * MathF.Sin(across * 7)) - along);
        plank.Cover(ocher, (across, along, _) => 0.12f - new Vector2(across + 1.2f, (along - 0.66f) * 0.62f).Length());

        for (int ray = 0; ray < 9; ray++)
        {
            float angle = MathF.Tau * ray / 9;
            plank.Line(ocher, 0, 0.02f, [new(-1.2f + (MathF.Cos(angle) * 0.15f), 0.66f + (MathF.Sin(angle) * 0.24f)), new(-1.2f + (MathF.Cos(angle) * 0.21f), 0.66f + (MathF.Sin(angle) * 0.34f))], false);
        }

        foreach ((float x, float tall, Paint coat) in new[] { (-0.42f, 0.66f, madder), (0f, 0.78f, cream), (0.42f, 0.6f, ocher) })
        {
            plank.Area(coat, 0, [new(x - 0.1f, 0.2f), new(x - 0.05f, tall - 0.2f), new(x + 0.05f, tall - 0.2f), new(x + 0.1f, 0.2f)], false).Cover(pale.Lit(0.2f), (across, along, _) => 0.058f - new Vector2(across - x, (along - tall + 0.12f) * 0.62f).Length());
            plank.Line(coat, 0, 0.022f, [new(x - 0.05f, tall - 0.28f), new(x - 0.2f, tall - 0.42f)], false).Line(coat, 0, 0.022f, [new(x + 0.05f, tall - 0.28f), new(x + 0.2f, tall - 0.42f)], false);
        }

        for (int star = 0; star < 13; star++)
        {
            Vector2 at = new(0.72f + (finish.Roll(star + 5) * 0.88f), 0.36f + (finish.Roll(star + 25) * 0.52f));
            plank.Cover(cream, (across, along, _) => 0.028f - (MathF.Abs(across - at.X) + (MathF.Abs(along - at.Y) * 0.62f)));
        }

        finish.Timber(plank, 0.3f, 6);
        finish.Weather(finish.Patches(plank, gray, (_, _) => 0.24f, 0.2f, 14, 0.008f), 0.2f, 0, 1, 8).Trim(timber, 0.03f, Edges.All, 0.7f);
    }

    // What makes the cabin theirs.
    private void Den(Carpenter carpenter, Bind bind)
    {
        // The shelf for three small things, a cloth under each.
        finish.Weather(finish.Timber(carpenter.Block(pale, bind, new Vector3(0, 2.757f, -8.82f), new Vector3(1.5f, 0.038f, 0.2f), 0.014f), 0.4f, 3), 0.15f);

        foreach (float x in new[] { -1.25f, 1.25f })
        {
            finish.Timber(carpenter.Beam(timber, bind, new Vector3(x, 2.4f, -9), new Vector3(x, 2.74f, -8.72f), 0.03f, 0.04f, null, 0.01f), 0.4f, 5);
        }

        foreach ((float x, Paint cloth) in new[] { (-0.95f, madder), (0f, sky), (0.95f, ocher) })
        {
            Sheet mat = carpenter.Panel(cloth, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(x, 2.799f, -8.62f)), 0.36f, _ => 0.2f, 0.003f);
            mat.Trim(cream, 0.02f, Edges.All, 0.4f);
            Sheet fall = carpenter.Panel(cloth, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI), new Vector3(x, 2.797f, -8.612f)), 0.16f, along => 0.2f * (1 - along) + 0.004f, 0.004f, 2, 2);
            fall.Trim(cream, 0.018f, Edges.Sides, 0.4f);
        }

        // The lamp, on a chain that is a little too long.
        carpenter.Rope(iron, bind, [new(HulkLamp.X, 4.05f, HulkLamp.Z), HulkLamp + new Vector3(0, 0.2f, 0)], 0.012f, 2, 5);
        Lantern(carpenter, bind, HulkLamp - new Vector3(0, 0.22f, 0), 1.25f);

        // A hammock across a corner, with a blanket that hangs out of it.
        Limb hammock = new(
            (along, turn, ease) =>
            {
                float sag = 4 * along * (1 - along);
                float bow = turn * 2;
                return new Vector3(-2.85f + (0.35f * sag) + (bow * 0.42f * sag), 3.3f - (0.62f * sag) + (0.3f * bow * bow * sag) - ease, Mathf.Lerp(-8.95f, -5.75f, along));
            },
            (_, _) => bind);
        Sheet net = carpenter.Sculpt.Wrap(new Shell(hammock, 0.06f, 0.94f, 12, 8, cream.Toned(0.9f)) { Span = _ => (-0.5f, 0.5f), Thickness = 0.02f });
        net.Light((across, along, _) => 0.3f * MathF.Sin(along * net.Pace * 40) * MathF.Cos(across * 40)).Trim(madder, 0.05f, Edges.Sides);

        foreach (float end in new[] { 0f, 1f })
        {
            float z = Mathf.Lerp(-8.95f, -5.75f, end);
            carpenter.Rope(rope, bind, [new(-2.92f, 3.42f, z + (end > 0 ? 0.12f : -0.08f)), new(-2.84f, 3.18f, Mathf.Lerp(z, -7.35f, 0.08f))], 0.022f, 3, 5);
        }

        // A rug of many colors, cushions, drawings on the wall and a string of shells.
        Limb rug = new((along, turn, ease) => new Vector3(0.5f + (MathF.Sin(turn * MathF.Tau) * 1.15f * along), 1.507f + ease, -6.9f + (MathF.Cos(turn * MathF.Tau) * 0.95f * along)), (_, _) => bind);
        Sheet round = carpenter.Sculpt.Wrap(new Shell(rug, 0.02f, 1, 5, 28, madder) { IsClosedAtStart = true, Facing = (_, _) => Vector3.Up });

        foreach ((float from, float to, Paint paint) in new[] { (0f, 0.16f, ocher), (0.28f, 0.42f, cream), (0.42f, 0.56f, sky), (0.7f, 0.8f, ocher), (0.88f, 1.02f, teal) })
        {
            round.Band(paint, from, to);
        }

        round.Light((across, along, _) => 0.25f * MathF.Sin((along * 90) + MathF.Sin(across * 30)));

        foreach ((Vector3 place, Paint paint, float turn) in new[] { (new Vector3(2.3f, 1.62f, -8.35f), sky, 0.3f), (new Vector3(1.75f, 1.6f, -8.5f), ocher, -0.4f), (new Vector3(2.45f, 1.62f, -7.6f), madder, 1.2f) })
        {
            carpenter.Sculpt.Ball(paint, bind, place, new Vector3(0.32f, 0.13f, 0.3f), new Basis(Vector3.Up, turn), 14).Light((_, along, turn) => (0.25f * MathF.Cos(turn * MathF.Tau * 4)) - (0.4f * Bell((along - 0.5f) / 0.05f)));
        }

        foreach ((float x, float y, float tilt, Paint ink) in new[] { (-1.9f, 3.25f, 0.1f, sky), (-1.45f, 3.5f, -0.07f, madder), (1.75f, 3.4f, 0.06f, leaf), (2.2f, 3.1f, -0.12f, ocher) })
        {
            Sheet drawing = carpenter.Panel(cream.Lit(0.2f), bind, new Transform3D(new Basis(Vector3.Back, tilt), new Vector3(x, y, -9.025f)), 0.34f, _ => 0.15f, 0.004f);
            drawing.Line(ink, 0, 0.014f, [new(-0.1f, 0.25f), new(-0.03f, 0.6f), new(0.03f, 0.35f), new(0.1f, 0.72f)]).Line(dark, 0, 0.008f, [new(-0.1f, 0.18f), new(0.1f, 0.2f)]).Stud(iron, 0, new(0, 0.95f), 0.01f);
        }

        IReadOnlyList<Vector3> line = carpenter.Hang(new Vector3(-2.85f, 3.95f, -5.42f), new Vector3(2.85f, 3.95f, -5.42f), 0.32f, 15);
        carpenter.Rope(rope, bind, line, 0.01f, 24, 4);

        for (int shell = 1; shell < 14; shell++)
        {
            Paint paint = (shell % 3) switch { 0 => cream.Lit(0.2f), 1 => sky.Lit(0.2f), _ => madder.Lit(0.4f) };
            carpenter.Knob(paint, bind, line[shell] - new Vector3(0, 0.07f, 0), new Vector3(0.045f, 0.06f, 0.03f), new Basis(Vector3.Up, shell));
        }

        // Crates to sit on along the right wall.
        finish.Rimmed(finish.Boards(carpenter.Block(pale, bind, new Vector3(2.55f, 1.72f, -6.35f), new Vector3(0.3f, 0.22f, 0.36f), 0.02f), 0.14f, false, 0.7f, 0.01f, 9), 0.03f, 0.5f);
    }

    private void Bow(Carpenter carpenter, Bind bind)
    {
        // The stem post ends in a bird that lost its beak and was given a wooden spoon for it.
        finish.Timber(carpenter.Sculpt.Horn(timber, bind, [new(0, -0.4f, 9.7f), new(0, 0.9f, 10.42f), new(0, 1.9f, 10.86f), new(0, 2.42f, 10.98f), new(0, 2.82f, 10.82f), new(0, 3.06f, 10.98f)], new Profile((0, 0.2f), (0.5f, 0.19f), (0.7f, 0.15f), (0.84f, 0.17f), (0.95f, 0.17f), (1, 0.08f)), Vector3.Back, 1, 22, 12), 0.5f, 6);
        carpenter.Sculpt.Horn(pale, bind, [new(0, 3, 11.05f), new(0, 2.98f, 11.3f), new(0, 2.9f, 11.62f)], new Profile((0, 0.05f), (0.6f, 0.035f), (0.8f, 0.08f), (1, 0.02f)), Vector3.Up, 0.5f, 10, 8);

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Sculpt.Ball(cream, bind, new Vector3(side * 0.13f, 3.03f, 10.98f), Vector3.One * 0.05f, null, 9);
            carpenter.Knob(tar, bind, new Vector3(side * 0.165f, 3.035f, 11), Vector3.One * 0.026f);
        }

        // An anchor hangs at the bow and has a small tree growing through its ring.
        Vector3 ring = new(2.72f, 1.35f, 8.05f);
        carpenter.Sculpt.Hoop(iron, bind, ring, new Vector3(1, 0, 0.6f), 0.09f, 0.022f, 1, 16, 5);
        carpenter.Stick(iron, bind, ring - new Vector3(0, 0.08f, 0), ring - new Vector3(0, 0.95f, 0), 0.035f, 0.045f, 8);
        Vector3 aside = new Vector3(-0.51f, 0, 0.86f) * 0.42f;
        carpenter.Sculpt.Horn(iron, bind, [ring + new Vector3(0, -0.6f, 0) - aside, ring + new Vector3(0, -0.88f, 0) - (aside * 0.6f), ring - new Vector3(0, 0.98f, 0), ring + new Vector3(0, -0.88f, 0) + (aside * 0.6f), ring + new Vector3(0, -0.6f, 0) + aside], new Profile((0, 0.012f), (0.12f, 0.05f), (0.5f, 0.05f), (0.88f, 0.05f), (1, 0.012f)), new Vector3(0.86f, 0, 0.51f), 1, 16, 7);
        carpenter.Rope(rope, bind, [ring + new Vector3(0, 0.08f, 0), new(2.5f, 1.72f, 7.9f), new(1.4f, 1.78f, 8)], 0.026f, 6);
    }

    private void Bunting(Carpenter carpenter, Bind bind)
    {
        Paint[] colors = [madder, ocher, sky, cream, leaf];
        int number = 0;

        foreach ((Vector3 from, Vector3 to, float sag, int count) in new[] { (new Vector3(0, 6.9f, 2.9f), new Vector3(-2.9f, 4.42f, -5.15f), 0.75f, 15), (new Vector3(0, 6.9f, 2.9f), new Vector3(2.9f, 4.42f, -5.15f), 0.6f, 15), (new Vector3(0, 6.9f, 3.4f), new Vector3(0, 3.1f, 10.85f), 0.7f, 13) })
        {
            IReadOnlyList<Vector3> line = carpenter.Hang(from, to, sag, count + 1);
            carpenter.Rope(rope, bind, line, 0.012f, 18, 4);
            Vector3 way = ((to - from) with { Y = 0 }).Normalized();

            for (int flag = 0; flag < count; flag++)
            {
                Vector3 middle = line[flag].Lerp(line[flag + 1], 0.5f);
                Vector3 along = (line[flag + 1] - line[flag]).Normalized();
                Basis turn = new(along, along.Cross(way.Cross(Vector3.Up)).Normalized() * -1, way.Cross(Vector3.Up));
                turn = new Basis(turn.X, Vector3.Down.Lerp(turn.Y, 0.3f).Normalized(), turn.X.Cross(Vector3.Down.Lerp(turn.Y, 0.3f).Normalized()).Normalized());
                Paint paint = colors[(number * 3) % colors.Length];
                Sheet cloth = carpenter.Panel(paint, bind, new Transform3D(turn, middle), 0.36f + (0.05f * finish.Roll(number)), along => (0.17f * (1 - along)) + 0.004f, 0.006f, 2, 2, (across, up) => 0.05f * MathF.Sin((up * 7) + number));

                if (number % 3 == 0)
                {
                    cloth.Trim(cream, 0.022f, Edges.Sides, 0.4f);
                }

                cloth.Light((across, along, _) => (0.2f * MathF.Sin((across * 24) + number)) - (0.3f * Bell(along / 0.08f)));
                number++;
            }
        }
    }

    // A flat boat with raked ends whose sides lean outward.
    private void Trough(Carpenter carpenter, Bind bind, Transform3D place, float half, float wide, float bottom, float rim, Paint trim, int seed)
    {
        Section across = new(new(0, 0), new(0.4f, 0), new(0.82f, 0.02f), new(0.9f, 0.4f), new(1, 1), new(0.95f, 1), new(0.84f, 0.42f), new(0.76f, 0.1f), new(0, 0.1f), new(-0.76f, 0.1f), new(-0.84f, 0.42f), new(-0.95f, 1), new(-1, 1), new(-0.9f, 0.4f), new(-0.82f, 0.02f), new(-0.4f, 0));
        Limb hull = new(
            (along, turn, ease) =>
            {
                float share = MathF.Abs((along * 2) - 1);
                float lift = MathF.Pow(Math.Clamp((share - 0.6f) / 0.4f, 0, 1), 1.7f);
                float low = Mathf.Lerp(bottom, rim - 0.08f, lift);
                Vector2 at = across.At(turn, ease);
                return place * new Vector3(at.X * wide * (1 - (0.24f * share * share * share)), low + (at.Y * (rim - low)) + (0.05f * lift), ((along * 2) - 1) * half);
            },
            (_, _) => bind);
        float[] rows = [0, 0.03f, 0.09f, 0.16f, 0.24f, 0.4f, 0.6f, 0.76f, 0.84f, 0.91f, 0.97f, 1];
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(hull, 0, 1, rows.Length - 1, across.Count, timber) { Columns = across.Column, Rows = share => rows[(int)MathF.Round(share * (rows.Length - 1))], IsClosedAtStart = true, IsClosedAtEnd = true });
        finish.Weather(finish.Boards(sheet, 0.19f, false, 0.7f, 0.009f, 6, seed), 0.24f, 0, 1, seed);

        foreach (int side in new[] { -1, 1 })
        {
            Vector3[] way = [.. Enumerable.Range(0, 11).Select(index => index / 10f).Select(share => hull.At(share, side * 0.262f) with { }).Select(point => point + (place.Basis.Y * 0.015f))];
            Sheet rail = carpenter.Sweep(trim, bind, way, Section.Box(0.05f, 0.032f, 0.012f), Vector3.Up);
            finish.Patches(rail, timber, (_, _) => 0.34f, 0.2f, seed + side, 0.008f);
        }

        foreach (int end in new[] { 0, 1 })
        {
            Vector3 left = hull.At(end, -0.262f);
            Vector3 right = hull.At(end, 0.262f);
            finish.Timber(carpenter.Beam(trim, bind, left, right, 0.05f, 0.05f, null, 0.015f), 0.3f, seed + end);
        }
    }

    // A small boat with a pointed bow and stern, built plank over plank: each is given by its side, its number from the keel and how far along the boat it reaches.
    private void Skiff(Carpenter carpenter, Bind bind, Transform3D place, Paint paint, IReadOnlyList<(int Side, int Number, float From, float To)> planks, int ribs, float wide, int seed, Paint? growth = null)
    {
        float half = 2.25f;
        float tall = 0.62f;
        int strakes = 4;

        Vector3 At(float along, float up, int side, float ease = 0)
        {
            float full = MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs(along), 2.4f), 0), 0.75f);
            float keel = 0.34f * MathF.Pow(MathF.Abs(along), 5);
            float x = (wide * full * MathF.Pow(up, 0.55f)) + 0.03f;
            float y = keel + ((tall + (0.16f * along * along) - keel) * MathF.Pow(up, 1.35f));
            return place * new Vector3(side * (x + ease), y - (ease * 0.4f), along * half * (0.94f + (0.06f * up)));
        }

        foreach ((int side, int number, float from, float to) in planks)
        {
            Limb plank = new((along, turn, ease) => At(along, (number + 0.5f + (turn * 1.12f)) / strakes, side, 0.012f + (0.016f * (0.5f - turn)) + ease), (_, _) => bind);
            Sheet sheet = carpenter.Sculpt.Wrap(new Shell(plank, from, to, 12, 2, number == strakes - 1 ? teal : paint) { Span = _ => (MathF.Max(-0.5f, -(number + 0.5f) / 1.12f), 0.5f), Thickness = 0.026f, Lining = paint.Lit(-0.35f) });
            finish.Weather(finish.Timber(sheet, 0.4f, seed + number), 0.2f, 0, 1, seed + number).Light((_, _, turn) => (-0.6f * Bell((turn + 0.5f) / 0.09f)) + (0.2f * Bell((turn - 0.3f) / 0.2f)));

            if (growth is { } green)
            {
                finish.Patches(sheet, green, (_, _) => 0.52f - (0.12f * number), 0.5f, seed + number, 0.03f);
                finish.Patches(sheet, gray, (_, _) => 0.4f, 0.3f, seed + number + 9, 0.02f);
            }
        }

        for (int rib = 0; rib < ribs; rib++)
        {
            float along = Mathf.Lerp(-0.8f, 0.8f, rib / (ribs - 1f));

            foreach (int side in new[] { -1, 1 })
            {
                float reach = growth is not null && finish.Roll(rib + (side * 5) + seed) < 0.4f ? 0.72f : 1.03f;
                finish.Timber(carpenter.Sculpt.Horn(paint.Toned(0.95f), bind, [.. Enumerable.Range(0, 7).Select(step => At(along, step / 6f * reach, side, -0.03f))], new Profile((0, 0.032f), (0.9f, 0.028f), (1, 0.02f)), Vector3.Back, 1, 8, 5), 0.4f, rib);
            }
        }

        // The keel, and posts at both ends.
        finish.Timber(carpenter.Sculpt.Horn(paint.Toned(0.9f), bind, [.. Enumerable.Range(0, 13).Select(step => (step / 6f) - 1).Select(along => At(along, 0, 1) - (place.Basis.X * 0.03f) - (place.Basis.Y * 0.02f))], new Profile((0, 0.05f), (1, 0.05f)), Vector3.Up, 1, 18, 6), 0.4f, seed);

        foreach (int end in new[] { -1, 1 })
        {
            Vector3 foot = place * new Vector3(0, 0.3f, end * half * 0.95f);
            finish.Timber(carpenter.Beam(paint.Toned(0.9f), bind, foot, place * new Vector3(0, tall + 0.24f, end * half * 1.02f), 0.05f, 0.05f, null, 0.015f), 0.4f, seed + end);
        }

        // A bench across the middle holds the sides apart.
        finish.Timber(carpenter.Beam(paint, bind, place * new Vector3(-wide * 0.86f, tall * 0.62f, -0.5f), place * new Vector3(wide * 0.86f, tall * 0.62f, -0.5f), 0.12f, 0.018f, place.Basis.Y, 0.008f), 0.4f, seed + 8);
    }

    private void Lantern(Carpenter carpenter, Bind bind, Vector3 foot, float size)
    {
        carpenter.Lathed(iron, bind, foot, foot + new Vector3(0, 0.07f * size, 0), new Profile((0, 0.09f * size), (0.6f, 0.12f * size), (1, 0.09f * size)), null, 1, 8);
        carpenter.Lathed(lamplight, bind, foot + new Vector3(0, 0.06f * size, 0), foot + new Vector3(0, 0.27f * size, 0), new Profile((0, 0.075f * size), (0.5f, 0.1f * size), (1, 0.07f * size)), null, 1, 8);
        carpenter.Lathed(brass, bind, foot + new Vector3(0, 0.26f * size, 0), foot + new Vector3(0, 0.42f * size, 0), new Profile((0, 0.14f * size), (0.3f, 0.1f * size), (0.7f, 0.05f * size), (1, 0.02f * size)), null, 1, 8);
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
