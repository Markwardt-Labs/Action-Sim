namespace Markwardt.LingeringSky;

/// <summary>Builds the water tower of the Halt, under which Posy has a workshop, and the inside of a car of the train.</summary>
internal sealed class Haltwright
{
    private readonly Finisher finish = new();
    private readonly Paint timber = new(new Color(0.6f, 0.43f, 0.3f));
    private readonly Paint pale = new(new Color(0.78f, 0.62f, 0.44f));
    private readonly Paint dark = new(new Color(0.34f, 0.25f, 0.24f));
    private readonly Paint stave = new(new Color(0.62f, 0.42f, 0.33f));
    private readonly Paint slate = new(new Color(0.36f, 0.4f, 0.53f));
    private readonly Paint[] slates = [new(new Color(0.3f, 0.35f, 0.49f)), new(new Color(0.45f, 0.42f, 0.55f)), new(new Color(0.35f, 0.46f, 0.51f))];
    private readonly Paint iron = new(new Color(0.31f, 0.31f, 0.38f), 0.3f);
    private readonly Paint brass = new(new Color(0.88f, 0.66f, 0.31f), 0.5f);
    private readonly Paint copper = new(new Color(0.77f, 0.47f, 0.31f), 0.45f);
    private readonly Paint moss = new(new Color(0.46f, 0.55f, 0.31f));
    private readonly Paint cream = new(new Color(0.95f, 0.88f, 0.72f));
    private readonly Paint wine = new(new Color(0.62f, 0.26f, 0.28f));
    private readonly Paint ocher = new(new Color(0.92f, 0.69f, 0.34f));
    private readonly Paint sky = new(new Color(0.46f, 0.63f, 0.74f));
    private readonly Paint plush = new(new Color(0.24f, 0.45f, 0.44f));
    private readonly Paint rope = new(new Color(0.79f, 0.66f, 0.46f));
    private readonly Paint leather = new(new Color(0.58f, 0.37f, 0.25f), 0.15f);
    private readonly Paint lamp = new(new Color(1, 0.84f, 0.52f), 0, 1);

    // What is painted with this takes on the color of the train, as its outside does.
    private readonly Paint coat = new(new Color(0.56f, 0.59f, 0.5f), 0.25f, 0, 0.5f, 1);

    /// <summary>Where the lamp of the workshop hangs.</summary>
    public Vector3 WorkshopLamp { get; } = new(0.35f, 2.72f, 0.4f);

    /// <summary>Where the lamps hang from the ceiling of the car.</summary>
    public IReadOnlyList<Vector3> CarLamps { get; } = [new(0, 3.05f, -4.3f), new(0, 3.05f, -1.45f), new(0, 3.05f, 4.3f)];

    /// <summary>Where straps to hold on to hang in the car.</summary>
    public IReadOnlyList<Vector3> Straps { get; } = [.. new[] { -1, 1 }.SelectMany(side => new[] { -2.5f, -0.5f, 0.5f, 1.5f, 2.5f }.Select(z => new Vector3(side * 1.12f, 2.62f, z)))];

    /// <summary>The middle of the lower edge of each window of the car, on its left side; those on its right side are across from them.</summary>
    public IReadOnlyList<float> Windows { get; } = [-4.3f, -1.45f, 1.45f, 4.3f];

    /// <summary>How far the wall of the car is from its middle.</summary>
    public float Wall { get; } = 2.17f;

    /// <summary>Half the width, the lower and the upper edge of a window of the car.</summary>
    public Vector3 Window { get; } = new(0.92f, 1, 2.2f);

    /// <summary>Builds the water tower.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void WaterTower(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.035f };
        Bind bind = Bind.To(0);
        Trestle(carpenter, bind);
        Tank(carpenter, bind);
        Workshop(carpenter, bind);
    }

    /// <summary>Builds the inside of a car.</summary>
    /// <param name="sculpt">What it is made of: part zero is the car, part one a lamp and part two a strap, both of which hang from the origin.</param>
    public void Cabin(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.035f };
        Bind bind = Bind.To(0);
        Floor(carpenter, bind);

        foreach (int side in new[] { -1, 1 })
        {
            Side(carpenter, bind, side);
            End(carpenter, bind, side);
            Net(carpenter, bind, side);

            foreach (float z in new[] { -5.2f, -3.4f, 3.4f, 5.2f })
            {
                Seat(carpenter, bind, new Vector3(side * 1.72f, 0, z), z is -5.2f or 3.4f ? 1 : -1);
            }
        }

        Ceiling(carpenter, bind);
        Bench(carpenter, bind);
        Baggage(carpenter, bind);
        Stove(carpenter, bind);

        Bind hung = Bind.To(1);
        carpenter.Stick(brass, hung, new Vector3(0, -0.02f, 0), new Vector3(0, -0.24f, 0), 0.014f, null, 6);
        carpenter.Lathed(brass, hung, new Vector3(0, -0.33f, 0), new Vector3(0, -0.2f, 0), new Profile((0, 0.19f), (0.1f, 0.185f), (0.5f, 0.09f), (1, 0.03f)), null, 1, 14).Light((_, _, turn) => 0.5f * Bell((turn - 0.1f) / 0.07f));
        carpenter.Lathed(lamp, hung, new Vector3(0, -0.5f, 0), new Vector3(0, -0.31f, 0), new Profile((0, 0.02f), (0.15f, 0.075f), (0.5f, 0.115f), (0.85f, 0.095f), (1, 0.07f)), null, 1, 12).Light((_, along, _) => 0.2f - (0.7f * MathF.Pow(MathF.Abs((along * 2) - 0.9f), 2)));

        Bind strap = Bind.To(2);
        carpenter.Beam(leather, strap, new Vector3(0, 0.04f, 0), new Vector3(0, -0.24f, 0), 0.018f, 0.005f, Vector3.Right, 0.002f);
        sculpt.Hoop(pale, strap, new Vector3(0, -0.315f, 0), Vector3.Right, 0.078f, 0.014f, 1, 18, 6).Light((_, along, _) => 0.2f * MathF.Sin(along * 30));
    }

    private void Trestle(Carpenter carpenter, Bind bind)
    {
        foreach (int x in new[] { -1, 1 })
        {
            foreach (int z in new[] { -1, 1 })
            {
                Vector3 foot = new(x * 1.7f, 0, z * 1.7f);
                finish.Weather(carpenter.Block(new Paint(new Color(0.6f, 0.57f, 0.56f)), bind, foot + new Vector3(0, 0.05f, 0), new Vector3(0.25f, 0.1f, 0.25f), 0.04f), 0.4f, 0.3f, 0.5f, x + (z * 2));
                Sheet leg = carpenter.Beam(timber, bind, foot, foot + new Vector3(0, 4.25f, 0), 0.155f, 0.155f, null, 0.035f);
                finish.Weather(finish.Timber(leg, 0.5f, (x * 3) + z), 0.3f, 0.45f, 0.2f, x + (z * 5));
                finish.Patches(leg, moss, (share, _) => 0.42f - (1.5f * share), 0.25f, x + (z * 3), 0.02f);

                // Iron shoes with bolts where the braces meet the leg.
                foreach (float height in new[] { 2.55f, 3.95f })
                {
                    finish.Rivets(carpenter.Beam(iron, bind, foot + new Vector3(0, height - 0.09f, 0), foot + new Vector3(0, height + 0.09f, 0), 0.17f, 0.17f, null, 0.035f), 0.5f, 0.11f, 0.018f);
                }
            }
        }

        // Braces cross above the heads of whoever goes in and out.
        for (int wall = 0; wall < 4; wall++)
        {
            Basis turn = new(Vector3.Up, MathF.PI * 0.5f * wall);

            foreach (int side in new[] { -1, 1 })
            {
                finish.Timber(carpenter.Beam(timber.Toned(0.9f), bind, turn * new Vector3(side * 1.62f, 2.55f, 1.7f + (side * 0.045f)), turn * new Vector3(side * -1.62f, 3.92f, 1.7f + (side * 0.045f)), 0.075f, 0.045f, turn * Vector3.Back, 0.015f), 0.5f, wall + side);
            }

            carpenter.Lathed(iron, bind, turn * new Vector3(0, 3.235f, 1.62f), turn * new Vector3(0, 3.235f, 1.82f), new Profile((0, 0.05f), (0.8f, 0.05f), (1, 0.03f)), Vector3.Up, 1, 8);
            finish.Timber(carpenter.Beam(timber, bind, turn * new Vector3(-2.25f, 4.06f, 1.7f), turn * new Vector3(2.25f, 4.06f, 1.7f), 0.12f, wall % 2 == 0 ? 0.13f : 0.1f, null, 0.03f), 0.5f, wall + 9);
        }

        for (int joist = -3; joist <= 3; joist++)
        {
            float half = MathF.Sqrt((2.62f * 2.62f) - (joist * joist * 0.49f));
            finish.Timber(carpenter.Beam(timber.Toned(0.85f), bind, new Vector3(joist * 0.7f, 4.18f, -half), new Vector3(joist * 0.7f, 4.18f, half), 0.06f, 0.05f, null, 0.015f), 0.4f, joist);
        }
    }

    private void Tank(Carpenter carpenter, Bind bind)
    {
        Sculpt sculpt = carpenter.Sculpt;
        int staves = 34;
        Profile belly = new((4.2f, 2.5f), (4.3f, 2.56f), (5.6f, 2.63f), (6.9f, 2.56f), (7.4f, 2.48f));
        Limb tank = new(
            (y, turn, ease) =>
            {
                // Each stave is a flat board, and none of them is quite as long or as straight as its neighbor.
                float place = (turn + 0.5f) * staves;
                float within = Mathf.PosMod(place, 1) - 0.5f;
                float round = belly[y] * MathF.Cos(MathF.PI / staves) / MathF.Cos(within * MathF.Tau / staves);
                return new Vector3(MathF.Sin(turn * MathF.Tau) * (round + ease), y, MathF.Cos(turn * MathF.Tau) * (round + ease));
            },
            (_, _) => bind);
        Sheet wood = sculpt.Wrap(new Shell(tank, 4.2f, 7.42f, 6, staves, stave) { IsClosedAtStart = true });
        wood.Light((across, y, turn) =>
        {
            float place = (turn + 0.5f) * staves;
            float within = Mathf.PosMod(place, 1);
            int number = Mathf.PosMod((int)MathF.Floor(place), staves);
            return (0.5f * (finish.Roll(number) - 0.5f)) + (0.16f * finish.Drift(across * 30, y * 1.3f)) - (0.8f * Bell((0.5f - MathF.Abs(within - 0.5f)) / 0.035f)) + (0.2f * Bell((within - 0.12f) / 0.06f));
        });
        finish.Weather(wood, 0.35f, 0.3f, 0.25f, 6);
        finish.Patches(wood, moss.Toned(0.86f), (share, turn) => 0.62f - (2.6f * share) - (0.16f * MathF.Cos((turn * MathF.Tau) + 0.6f)), 0.34f, 5, 0.05f);

        // It leaks at one seam, and has for years.
        foreach (float turn in new[] { 0.09f, -0.22f, 0.4f })
        {
            wood.Follow(wood.Draw([new(0, 5.3f), new(0.02f, 4.6f), new(-0.01f, 4.2f)], true), turn, 0.14f, (aside, _) => -0.6f * Bell(aside / 0.06f));
        }

        foreach (float height in new[] { 4.45f, 5.15f, 5.95f, 6.7f, 7.2f })
        {
            finish.Rivets(carpenter.Lathed(iron, bind, new Vector3(0, height - 0.05f, 0), new Vector3(0, height + 0.05f, 0), new Profile((0, belly[height] + 0.012f), (0.2f, belly[height] + 0.03f), (0.8f, belly[height] + 0.03f), (1, belly[height] + 0.012f)), null, 1, 40), 0.5f, 0.42f, 0.02f).Light((_, _, turn) => 0.25f * Bell((turn - 0.1f) / 0.08f));
        }

        // A hat of shingles that has slipped a little to one side, with a hatch and a fish that shows the wind.
        Basis slip = new(new Vector3(1, 0, 0.5f).Normalized(), 0.035f);
        Vector3 brim = new(0, 7.36f, 0);
        Limb hat = new(
            (along, turn, ease) =>
            {
                float reach = Mathf.Lerp(2.95f, 0.16f, along) + (0.12f * MathF.Sin(along * MathF.PI) * -1);
                float angle = turn * MathF.Tau;
                float sag = 0.05f * MathF.Sin((angle * 3) + 1) * (1 - along);
                return brim + (slip * new Vector3(MathF.Sin(angle) * (reach + (ease * 0.5f)), (1.62f * along) + sag + (ease * 0.9f), MathF.Cos(angle) * (reach + (ease * 0.5f))));
            },
            (_, _) => bind);
        Sheet roof = sculpt.Wrap(new Shell(hat, 0, 1, 7, 30, slate) { Thickness = 0.09f, Lining = dark });
        finish.Weather(finish.Shingles(roof, 0.3f, 34, slates, 0.8f), 0.25f, 0.2f, 0.2f, 3);
        finish.Patches(roof, moss.Toned(0.92f), (share, turn) => 0.24f + (0.3f * Bell((turn + 0.3f) / 0.16f)) - (0.3f * share), 0.42f, 8, 0.05f);
        Vector3 top = brim + (slip * new Vector3(0, 1.6f, 0));
        carpenter.Lathed(copper, bind, top - new Vector3(0, 0.06f, 0), top + new Vector3(0, 0.22f, 0), new Profile((0, 0.27f), (0.2f, 0.24f), (0.5f, 0.1f), (0.8f, 0.09f), (1, 0.03f)), null, 1, 12);
        carpenter.Stick(iron, bind, top + new Vector3(0, 0.15f, 0), top + new Vector3(0, 1.05f, 0), 0.025f, 0.016f, 6);
        Transform3D wind = new(new Basis(Vector3.Up, 0.9f), top + new Vector3(0, 0.62f, 0));
        Sheet fish = carpenter.Panel(copper, bind, wind * new Transform3D(new Basis(Vector3.Back, MathF.PI * -0.5f), new Vector3(-0.45f, 0.1f, 0)), 0.92f, along => new Profile((0, 0.17f), (0.1f, 0.1f), (0.2f, 0.045f), (0.45f, 0.15f), (0.7f, 0.16f), (0.9f, 0.08f), (1, 0.02f))[along], 0.025f, 14, 2);
        fish.Cover(cream, (across, along, _) => 0.022f - new Vector2(across - 0.04f, (along - 0.84f) * 0.92f).Length()).Light((across, along, _) => (0.5f * MathF.Sin((along * 34) + (MathF.Cos(across * 30) * 2))) - (0.3f * Bell((along - 0.76f) / 0.012f)));
        Transform3D hatch = new(slip * new Basis(Vector3.Up, 0.5f) * new Basis(Vector3.Right, -1.02f), brim + (slip * new Vector3(0.62f, 0.93f, 1.12f)));
        finish.Boards(carpenter.Block(timber, bind, hatch * new Vector3(0, 0, 0.04f), new Vector3(0.34f, 0.32f, 0.045f), 0.02f, hatch.Basis), 0.16f, false, 0.7f, 0.01f, 9);

        // The spout that nobody has pulled down since the engines stopped needing it, with a nest in its mouth.
        Vector3 root = new(2.45f, 4.9f, 0.6f);
        Vector3[] spout = [root, root + new Vector3(0.55f, 0.06f, 0.1f), root + new Vector3(1, 0.42f, 0.18f), root + new Vector3(1.22f, 1, 0.22f)];
        sculpt.Horn(copper, bind, spout, new Profile((0, 0.17f), (0.1f, 0.13f), (0.85f, 0.13f), (0.93f, 0.17f), (1, 0.19f)), Vector3.Back, 1, 18, 12).Light((_, along, turn) => (0.4f * MathF.Cos(turn * MathF.Tau)) - (0.5f * Bell((Mathf.PosMod(along * 5, 1) - 0.5f) / 0.06f)));
        sculpt.Hoop(rope.Toned(0.75f), bind, spout[3] + new Vector3(0, 0.02f, 0), Vector3.Up, 0.15f, 0.07f, 0.8f, 14, 6).Light((across, along, _) => 0.6f * MathF.Sin((along * 170) + (across * 70)));
        sculpt.Ball(sky.Toned(0.95f), bind, spout[3] + new Vector3(0, 0.12f, 0), new Vector3(0.09f, 0.08f, 0.12f), null, 10);
        sculpt.Ball(sky, bind, spout[3] + new Vector3(0.02f, 0.21f, 0.09f), Vector3.One * 0.06f, null, 9);
        sculpt.Horn(ocher, bind, [spout[3] + new Vector3(0.03f, 0.21f, 0.14f), spout[3] + new Vector3(0.035f, 0.2f, 0.19f)], new Profile((0, 0.018f), (1, 0.002f)), Vector3.Up, 1, 2, 5);
        carpenter.Rope(iron, bind, carpenter.Hang(spout[2] + new Vector3(0, 0.12f, 0), new Vector3(2.55f, 6.6f, 0.6f), 0.08f), 0.02f, 8, 5);

        // A ladder up the back.
        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Beam(pale, bind, new Vector3(side * 0.24f, 2.5f, -2.72f), new Vector3(side * 0.24f, 7.65f, -2.78f), 0.035f, 0.05f, Vector3.Back, 0.012f);
        }

        for (int rung = 0; rung < 15; rung++)
        {
            carpenter.Stick(pale.Toned(0.92f), bind, new Vector3(-0.24f, 2.7f + (rung * 0.335f), -2.725f - (rung * 0.004f)), new Vector3(0.24f, 2.7f + (rung * 0.335f) + (rung == 6 ? 0.06f : 0), -2.725f - (rung * 0.004f)), 0.022f, null, 6);
        }
    }

    // What Posy has made of the place below: an awning of old sails, tools on strings, drawings on a leg and a line with washing.
    private void Workshop(Carpenter carpenter, Bind bind)
    {
        Sculpt sculpt = carpenter.Sculpt;
        Paint canvas = cream.Toned(0.96f);

        Limb awning = new(
            (along, turn, ease) =>
            {
                float across = turn * 4.1f;
                float sag = 0.16f * MathF.Sin(along * MathF.PI) * (1 - (0.3f * MathF.Cos(turn * MathF.Tau * 2)));
                return new Vector3(across, 3.72f - (along * 0.98f) - sag + (0.07f * MathF.Cos(turn * MathF.Tau * 2) * along) + ease, 1.76f + (along * 1.75f));
            },
            (_, _) => bind);
        Sheet cloth = sculpt.Wrap(new Shell(awning, 0, 1, 7, 14, canvas) { Span = _ => (-0.5f, 0.5f), Thickness = 0.02f });
        finish.Cloth(cloth.Cover(wine.Lit(0.12f), (across, _, _) => 0.17f - MathF.Abs(Mathf.PosMod(across + 0.34f, 0.68f) - 0.34f)), 0.4f, 4);
        cloth.Area(sky, 0.21f, [new(-0.24f, 0.42f), new(0.2f, 0.36f), new(0.26f, 0.72f), new(-0.2f, 0.78f)]).Stitches(cream, 0.21f, 0.03f, [new(-0.24f, 0.42f), new(0.2f, 0.36f), new(0.26f, 0.72f), new(-0.2f, 0.78f), new(-0.24f, 0.42f)], false);

        // Its hem hangs down in scallops.
        Limb hem = new(
            (along, turn, ease) => awning.At(1, turn) + new Vector3(0, -along * (0.1f + (0.13f * MathF.Abs(MathF.Sin(turn * MathF.PI * 6)))), 0.012f + (0.03f * along) + ease),
            (_, _) => bind);
        Sheet scallops = sculpt.Wrap(new Shell(hem, 0, 1, 2, 48, wine.Lit(0.12f)) { Span = _ => (-0.5f, 0.5f), Thickness = 0.012f });
        scallops.Trim(cream, 0.02f, Edges.End, 0.7f);

        foreach (int side in new[] { -1, 1 })
        {
            finish.Timber(carpenter.Stick(pale, bind, new Vector3(side * 1.72f, 2.5f, 1.8f), awning.At(1, side * 0.47f) - new Vector3(0, 0.03f, 0.03f), 0.035f, 0.026f, 7), 0.4f, side);
        }

        // Things hang from the beams on hooks and strings.
        carpenter.Rope(rope, bind, [WorkshopLamp + new Vector3(0, 0.3f, 0), new(WorkshopLamp.X, 3.5f, WorkshopLamp.Z), new(WorkshopLamp.X, 4.15f, WorkshopLamp.Z)], 0.012f, 6, 5);
        carpenter.Lathed(copper, bind, WorkshopLamp + new Vector3(0, 0.08f, 0), WorkshopLamp + new Vector3(0, 0.34f, 0), new Profile((0, 0.32f), (0.06f, 0.31f), (0.5f, 0.12f), (0.7f, 0.06f), (1, 0.03f)), null, 1, 22).Light((_, _, turn) => 0.5f * Bell((turn - 0.1f) / 0.07f));
        sculpt.Ball(lamp, bind, WorkshopLamp + new Vector3(0, 0.04f, 0), new Vector3(0.1f, 0.12f, 0.1f), null, 12);
        finish.Timber(carpenter.Beam(pale, bind, new Vector3(-1.62f, 2.86f, -1.7f), new Vector3(1.62f, 2.8f, -1.7f), 0.04f, 0.05f, null, 0.012f), 0.4f, 3);

        for (int thing = 0; thing < 9; thing++)
        {
            float x = -1.32f + (thing * 0.33f);
            Vector3 hook = new(x, 2.81f - (thing * 0.006f), -1.66f);
            float down = 0.12f + (0.1f * finish.Roll(thing));
            carpenter.Rope(rope, bind, [hook, hook - new Vector3(0, down * 0.5f, 0), hook - new Vector3(0, down, 0)], 0.008f, 3, 4);
            Vector3 at = hook - new Vector3(0, down, 0);

            switch (thing % 5)
            {
                case 0:
                    carpenter.Stick(iron.Lit(0.2f), bind, at, at - new Vector3(0, 0.26f, 0), 0.016f, null, 6);
                    sculpt.Hoop(iron.Lit(0.2f), bind, at - new Vector3(0, 0.3f, 0), Vector3.Back, 0.04f, 0.015f, 1, 12, 5);
                    break;

                case 1:
                    // A gear.
                    sculpt.Hoop(brass, bind, at - new Vector3(0, 0.14f, 0), Vector3.Back, 0.115f, 0.026f, 0.8f, 18, 5).Light((_, along, _) => 0.6f * MathF.Sin(along * MathF.Tau * 11));
                    carpenter.Stick(brass, bind, at - new Vector3(0, 0.03f, 0), at - new Vector3(0, 0.25f, 0), 0.013f, null, 5);
                    break;

                case 2:
                    carpenter.Stick(pale, bind, at, at - new Vector3(0, 0.24f, 0), 0.018f, null, 6);
                    carpenter.Block(iron, bind, at - new Vector3(0, 0.27f, 0), new Vector3(0.075f, 0.03f, 0.03f), 0.01f);
                    break;

                case 3:
                    carpenter.Lathed(copper, bind, at - new Vector3(0, 0.22f, 0), at, new Profile((0, 0.09f), (0.1f, 0.1f), (0.7f, 0.105f), (0.75f, 0.04f), (1, 0.02f)), null, 1, 10);
                    break;

                default:
                    // A small paper fish, for luck.
                    carpenter.Panel(wine.Lit(0.25f), bind, new Transform3D(new Basis(Vector3.Back, MathF.PI * -0.5f), at + new Vector3(-0.13f, -0.06f, 0)), 0.28f, along => new Profile((0, 0.06f), (0.16f, 0.018f), (0.5f, 0.055f), (1, 0.008f))[along], 0.012f, 8, 2).Light((_, along, _) => 0.5f * MathF.Sin(along * 40));
                    break;
            }
        }

        // Drawings are pinned to a leg, all of them of the same engine.
        Transform3D wall = new(new Basis(Vector3.Up, MathF.PI * 0.5f), new Vector3(-1.535f, 0, 1.7f));

        foreach ((float y, float lean, int kind) in new[] { (1.72f, 0.06f, 0), (1.28f, -0.09f, 1) })
        {
            Transform3D pin = wall * new Transform3D(new Basis(Vector3.Back, lean), new Vector3(0, y, 0.006f));
            Sheet sheet = carpenter.Panel(kind == 0 ? cream : sky.Lit(-0.15f), bind, pin, 0.34f, _ => 0.135f, 0.004f, 2, 2, (across, up) => 0.012f * up * MathF.Abs(across) * 9);
            Paint chalk = kind == 0 ? dark : cream;
            sheet.Cover(chalk, (across, along, _) => 0.0028f - MathF.Abs(new Vector2(across + 0.03f, (along - 0.55f) * 0.34f).Length() - 0.052f)).Line(chalk, 0, 0.006f, [new(-0.1f, 0.3f), new(0.1f, 0.3f), new(0.1f, 0.5f), new(0.03f, 0.52f)], false).Line(chalk, 0, 0.005f, [new(0.06f, 0.72f), new(0.1f, 0.84f)], false).Line(chalk, 0, 0.004f, [new(-0.09f, 0.14f), new(0.02f, 0.16f)]).Stud(brass, 0, new(0, 0.95f), 0.009f);
        }

        // Pails under the leak, and a rug.
        Vector3 drip = new(1.35f, 0, 2.25f);
        finish.Boards(carpenter.Lathed(timber.Lit(0.15f), bind, drip, drip + new Vector3(0, 0.3f, 0), new Profile((0, 0.14f), (1, 0.185f)), null, 1, 12), 0.09f, false, 0.7f, 0.008f, 9).Band(iron, 0.14f, 0.24f).Band(iron, 0.72f, 0.82f);
        carpenter.Disc(sky.Lit(-0.3f), bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), drip + new Vector3(0, 0.297f, 0)), 0.165f, 0.002f, 0).Light((across, along, _) => 0.6f * Bell((new Vector2(across + 0.03f, (along - 0.55f) * 0.33f).Length() - 0.06f) / 0.012f));
        Limb rug = new((along, turn, ease) => new Vector3(0.1f, 0.018f, 0.1f) + (new Basis(Vector3.Up, 0.2f) * new Vector3(turn * 2.1f, (0.01f * MathF.Sin((along * 9) + (turn * 7))) + ease, (along - 0.5f) * -1.5f)), (_, _) => bind);
        Sheet mat = sculpt.Wrap(new Shell(rug, 0, 1, 6, 6, wine) { Span = _ => (-0.5f, 0.5f), Thickness = 0.012f });
        finish.Cloth(mat.Cover(ocher, (_, along, _) => 0.05f - MathF.Abs(Mathf.PosMod(along * 1.5f, 0.3f) - 0.15f)).Cover(plush, (across, along, _) => 0.13f - (MathF.Abs(across) * 0.5f) - (MathF.Abs(along - 0.5f) * 0.75f)), 0.4f, 6).Trim(cream, 0.05f, Edges.Start | Edges.End);
    }

    private void Floor(Carpenter carpenter, Bind bind)
    {
        // Four sheets of boards, so that each gets enough of the picture.
        for (int part = 0; part < 4; part++)
        {
            float from = -6.8f + (part * 3.4f);
            Limb floor = new((along, turn, ease) => new Vector3(turn * 4.5f, ease, from + (along * 3.4f)), (_, _) => bind);
            Limb laid = new((along, turn, ease) => floor.At(along, -turn, ease), (_, _) => bind);
            Sheet boards = carpenter.Sculpt.Wrap(new Shell(laid, 0, 1, 1, 2, timber) { Span = _ => (-0.5f, 0.5f), Fineness = 0.8f });
            finish.Weather(finish.Boards(boards, 0.2f, false, 0.8f, 0.012f, 1.9f, part), 0.2f, 0, 1, part);
            boards.Light((across, _, _) => -0.4f * Bell((2.2f - MathF.Abs(across)) / 0.25f));

            // A carpet runs down the aisle.
            Limb runner = new((along, turn, ease) => new Vector3(turn * -1.35f, 0.012f + ease, from + (along * 3.4f)), (_, _) => bind);
            Sheet carpet = carpenter.Sculpt.Wrap(new Shell(runner, 0, 1, 1, 2, wine) { Span = _ => (-0.5f, 0.5f), Fineness = 0.8f });
            carpet.Cover(ocher, (across, along, _) => 0.05f - MathF.Abs((MathF.Abs(across) + MathF.Abs((Mathf.PosMod(along * 3.4f, 0.68f) - 0.34f) * 0.8f)) - 0.24f)).Cover(plush, (across, along, _) => 0.13f - MathF.Abs(across) - MathF.Abs((Mathf.PosMod(along * 3.4f, 0.68f) - 0.34f) * 0.8f)).Cover(ocher, (across, along, _) => 0.045f - MathF.Abs(across) - MathF.Abs((Mathf.PosMod(along * 3.4f, 0.68f) - 0.34f) * 0.8f));
            carpet.Cover(plush, (across, _, _) => MathF.Abs(across) - 0.55f).Cover(ocher, (across, _, _) => 0.012f - MathF.Abs(MathF.Abs(across) - 0.55f)).Cover(ocher, (across, _, _) => MathF.Abs(across) - 0.655f);
            finish.Cloth(carpet, 0.3f, part).Light((across, along, _) => -0.12f + (0.14f * Bell(across / 0.3f) * finish.Drift(along * 9, 3)));
        }
    }

    private void Side(Carpenter carpenter, Bind bind, int side)
    {
        // Seen from inside, the wall looks toward the middle. Its lower part takes on the color of the train.
        Transform3D At(float y, float z)
            => new(new Basis(Vector3.Up, side * MathF.PI * -0.5f), new Vector3(side * Wall, y, z));
        float half = 3.35f;

        foreach (float middle in new[] { -half, half })
        {
            Sheet low = carpenter.Panel(coat, bind, At(0, middle), Window.Y, _ => half + 0.02f, 0.05f, 1, 2);
            low.Light((across, along, _) => (0.13f * finish.Drift(across * 34, along * 5)) - (0.75f * Bell((Mathf.PosMod(across, 0.19f) - 0.095f) / 0.008f)) + (0.3f * Bell((Mathf.PosMod(across, 0.19f) - 0.108f) / 0.008f)) - (0.5f * Bell(along / 0.12f)));
            finish.Weather(low, 0.15f, 0.2f, 0.3f, side + (int)middle);
            low.Band(timber, 0, 0.13f).Band(brass, 0.13f, 0.145f);

            Sheet high = carpenter.Panel(cream, bind, At(Window.Z, middle), 0.6f, _ => half + 0.02f, 0.05f, 1, 2);
            finish.Weather(high, 0.14f, 0, 1, side + 3).Light((_, along, _) => -0.35f * along);
            high.Band(coat, 0.18f, 0.24f);
        }

        // Between the windows stand panels with a painted border, a pilaster on each and a small lamp.
        float[] edges = [-6.7f, .. Windows.SelectMany(z => new[] { z - Window.X, z + Window.X }), 6.7f];

        for (int post = 0; post < edges.Length / 2; post++)
        {
            float from = edges[post * 2];
            float to = edges[(post * 2) + 1];
            float middle = (from + to) * 0.5f;
            float wide = (to - from) * 0.5f;
            Sheet panel = carpenter.Panel(cream, bind, At(Window.Y, middle), Window.Z - Window.Y, _ => wide, 0.05f, 1, 2);
            finish.Weather(panel, 0.14f, 0, 1, post);
            float inner = wide - 0.13f;

            if (inner > 0.15f)
            {
                panel.Line(coat, 0, 0.022f, [new(-inner, 0.12f), new(inner, 0.12f), new(inner, 0.88f), new(-inner, 0.88f), new(-inner, 0.12f)], false);
                Vine(panel, inner * 0.7f, post + side);
            }
        }

        foreach (float z in Windows)
        {
            Pane(carpenter, bind, At(Window.Y, z), z > 0);
        }

        foreach (float z in new[] { -2.88f, 2.88f, 0 })
        {
            Sconce(carpenter, bind, At(1.86f, z) * new Transform3D(Basis.Identity, new Vector3(0, 0, 0.03f)));
        }

        // Rails of wood along the sill and below the ceiling hold it all together.
        finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * (Wall - 0.05f), Window.Y - 0.02f, -6.7f), new Vector3(side * (Wall - 0.05f), Window.Y - 0.02f, 6.7f), 0.07f, 0.03f, null, 0.014f), 0.4f, side).Light((_, along, _) => 0.12f * finish.Drift(along * 70, 1));
        finish.Timber(carpenter.Beam(timber, bind, new Vector3(side * (Wall - 0.04f), 2.76f, -6.7f), new Vector3(side * (Wall - 0.04f), 2.76f, 6.7f), 0.06f, 0.05f, null, 0.02f), 0.4f, side + 4);
    }

    // The window itself is a hole: what goes by outside is not made here.
    private void Pane(Carpenter carpenter, Bind bind, Transform3D place, bool isTied)
    {
        float half = Window.X;
        float tall = Window.Z - Window.Y;
        float round = 0.17f;
        List<Vector3> way = [];

        foreach ((float x, float y, float from) in new[] { (half - round, tall - round, 0f), (round - half, tall - round, MathF.PI * 0.5f), (round - half, round, MathF.PI), (half - round, round, MathF.PI * 1.5f) })
        {
            for (int step = 0; step <= 4; step++)
            {
                float angle = from + (MathF.PI * step / 8);
                way.Add(place * new Vector3(x + (MathF.Cos(angle) * round), y + (MathF.Sin(angle) * round), 0));
            }
        }

        finish.Timber(carpenter.Sweep(brass.Toned(0.95f), bind, way, Section.Molding(0.08f, 0.075f), place.Basis.Z, true), 0.12f).Polish(0.15f);
        carpenter.Beam(brass, bind, place * new Vector3(-half, tall * 0.68f, 0), place * new Vector3(half, tall * 0.68f, 0), 0.018f, 0.022f, place.Basis.Z, 0.006f);

        // Curtains hang on both sides from a rod with knobs.
        Vector3 rod = new(0, tall + 0.1f, 0.13f);
        carpenter.Stick(brass, bind, place * (rod - new Vector3(half + 0.24f, 0, 0)), place * (rod + new Vector3(half + 0.24f, 0, 0)), 0.016f, null, 7);

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Knob(brass, bind, place * (rod + new Vector3(side * (half + 0.25f), 0, 0)), Vector3.One * 0.032f);
            bool isLoose = !isTied && side < 0;
            Limb curtain = new(
                (along, turn, ease) =>
                {
                    float gather = isLoose ? 0.4f : new Profile((0, 0.44f), (0.35f, 0.34f), (0.6f, 0.13f), (0.68f, 0.13f), (0.8f, 0.22f), (1, 0.27f))[along];
                    float fold = 0.028f * MathF.Cos(turn * MathF.Tau * 5) * (isLoose ? 0.7f + (0.3f * along) : 1);
                    float outer = half + 0.2f - ((turn + 0.5f) * gather);
                    return place * new Vector3(side * outer, rod.Y - (along * 1.32f), rod.Z + ((fold + ease) * 1));
                },
                (_, _) => bind);
            Sheet cloth = carpenter.Sculpt.Wrap(new Shell(curtain, 0, 1, 7, 20, wine) { Span = _ => (-0.5f, 0.5f) });
            cloth.Light((_, along, turn) => (0.42f * MathF.Cos(turn * MathF.Tau * 5)) - (isLoose ? 0 : 0.4f * Bell((along - 0.64f) / 0.05f))).Band(ocher, 0.955f, 0.985f);

            if (!isLoose)
            {
                cloth.Band(brass, 0.615f, 0.665f);
            }
        }
    }

    private void Vine(Sheet panel, float half, int seed)
    {
        // Each panel has a painted reed with a few leaves, never the same twice.
        Paint green = new(new Color(0.5f, 0.58f, 0.42f));
        float lean = 0.08f * MathF.Sin(seed * 2.1f);
        panel.Line(green, 0, 0.012f, [new(0, 0.2f), new(lean, 0.45f), new(-lean, 0.75f)], true, 0.4f);

        for (int leaf_ = 0; leaf_ < 6; leaf_++)
        {
            float y = 0.27f + (leaf_ * 0.075f);
            float way = leaf_ % 2 == 0 ? 1 : -1;
            panel.Line(green.Lit(0.1f * way), 0, 0.03f, [new(lean * MathF.Sin(y * 5), y), new(way * half * 0.45f, y + 0.045f), new(way * half * 0.8f, y + 0.03f)], true, 0.9f);
        }

        panel.Cover(wine.Lit(0.3f), (across, along, _) => 0.036f - new Vector2(across + lean, (along - 0.78f) * 1.2f).Length()).Cover(ocher, (across, along, _) => 0.015f - new Vector2(across + lean, (along - 0.78f) * 1.2f).Length());
    }

    private void Sconce(Carpenter carpenter, Bind bind, Transform3D place)
    {
        carpenter.Lathed(brass, bind, place * new Vector3(0, 0, -0.01f), place * new Vector3(0, 0, 0.025f), new Profile((0, 0.075f), (0.6f, 0.07f), (1, 0.04f)), Vector3.Up, 1, 10);
        carpenter.Sculpt.Horn(brass, bind, [place * new Vector3(0, 0, 0.02f), place * new Vector3(0, -0.05f, 0.08f), place * new Vector3(0, 0.02f, 0.13f)], new Profile((0, 0.012f), (1, 0.014f)), Vector3.Right, 1, 5, 5);
        carpenter.Lathed(lamp, bind, place * new Vector3(0, 0.02f, 0.13f), place * new Vector3(0, 0.17f, 0.13f), new Profile((0, 0.024f), (0.25f, 0.05f), (0.6f, 0.054f), (1, 0.066f)), null, 1, 10).Light((_, along, _) => 0.25f - (0.6f * along));
    }

    private void End(Carpenter carpenter, Bind bind, int end)
    {
        Transform3D place = new(new Basis(Vector3.Up, end > 0 ? MathF.PI : 0), new Vector3(0, 0, end * 6.67f));
        Sheet wall = carpenter.Panel(cream, bind, place, 3.12f, along => along < 0.89f ? 2.2f : 2.2f * MathF.Sqrt(MathF.Max(1 - MathF.Pow((along - 0.89f) / 0.115f, 2), 0.05f)), 0.05f, 9, 2);
        finish.Weather(wall, 0.15f, 0, 1, end).Cover(coat, (_, along, _) => (0.32f - along) * 3.12f);
        wall.Light((across, along, _) => along < 0.32f ? (0.13f * finish.Drift(across * 34, along * 15)) - (0.75f * Bell((Mathf.PosMod(across, 0.19f) - 0.095f) / 0.008f)) + (0.3f * Bell((Mathf.PosMod(across, 0.19f) - 0.108f) / 0.008f)) : -0.25f * Bell((along - 1) / 0.12f)).Band(brass, 0.317f, 0.325f);

        // The door to the next car, with a pane one can look through.
        Transform3D entry = place * new Transform3D(Basis.Identity, new Vector3(0, 0.02f, 0.03f));
        Sheet door = carpenter.Arched(timber, bind, entry, 0.47f, 2.15f, 0.42f, 0.05f);
        finish.Timber(door, 0.4f, end + 2);
        door.Line(coat, 0, 0.024f, [new(-0.34f, 0.07f), new(0.34f, 0.07f), new(0.34f, 0.38f), new(-0.34f, 0.38f), new(-0.34f, 0.07f)], false).Light((_, along, turn) => -0.5f * Bell(door.Inside(turn, along, Edges.All) / 0.03f));
        Transform3D pane = entry * new Transform3D(Basis.Identity, new Vector3(0, 0.96f, 0.045f));
        Sheet glass = carpenter.Arched(new Paint(new Color(0.42f, 0.52f, 0.68f), 0.5f, 0.35f), bind, pane, 0.29f, 0.98f, 0.28f, 0.012f);
        glass.Light((across, along, _) => (0.5f * Bell((across + (along * 0.5f) - 0.26f) / 0.05f)) + (0.3f * Bell((across + (along * 0.5f) - 0.12f) / 0.025f)) - (0.4f * along));
        finish.Timber(carpenter.Frame(brass, bind, pane, 0.3f, 0.99f, 0.29f, Section.Molding(0.032f, 0.035f)), 0.1f);
        finish.Timber(carpenter.Frame(timber.Toned(0.8f), bind, entry, 0.52f, 2.21f, 0.46f, Section.Molding(0.062f, 0.07f), false), 0.4f, end);
        carpenter.Sculpt.Ball(brass, bind, entry * new Vector3(0.36f, 0.98f, 0.09f), Vector3.One * 0.042f, null, 10);

        // On either side hangs something to look at on a long way: a map, a picture of a lake, a clock that stands.
        foreach (int side in new[] { -1, 1 })
        {
            Transform3D frame = place * new Transform3D(new Basis(Vector3.Back, 0.025f * side), new Vector3(side * 1.32f, 1.32f, 0.035f));
            Sheet picture = carpenter.Panel(end * side > 0 ? cream.Toned(0.94f) : sky, bind, frame, 0.66f, _ => 0.42f, 0.012f);

            if (end * side > 0)
            {
                // A map with a line that nobody has finished.
                picture.Area(sky.Lit(0.2f), 0, [new(-0.42f, 0), new(-0.42f, 0.5f), new(-0.2f, 0.62f), new(-0.05f, 0.4f), new(0.12f, 0.3f), new(0.1f, 0)], true).Line(wine, 0, 0.012f, [new(-0.34f, 0.8f), new(-0.1f, 0.72f), new(0.05f, 0.5f), new(0.24f, 0.42f), new(0.32f, 0.2f)], true, 0.4f);

                foreach (Vector2 stop in new Vector2[] { new(-0.34f, 0.8f), new(-0.04f, 0.65f), new(0.15f, 0.45f) })
                {
                    picture.Stud(wine, 0, stop, 0.02f);
                }
            }
            else
            {
                picture.Cover(new Paint(new Color(0.98f, 0.8f, 0.58f)), (_, along, _) => (0.62f - along) * 0.3f, 0.12f).Cover(sky.Lit(-0.35f), (across, along, _) => (0.4f + (0.05f * MathF.Sin(across * 14)) - along) * 0.66f).Cover(sky.Lit(-0.1f), (_, along, _) => (0.3f - along) * 0.66f).Cover(cream, (across, along, _) => 0.04f - new Vector2(across - 0.13f, (along - 0.66f) * 0.66f).Length()).Line(cream, 0, 0.008f, [new(0.06f, 0.2f), new(0.2f, 0.2f)], false).Line(cream, 0, 0.006f, [new(0.09f, 0.12f), new(0.17f, 0.12f)], false);
            }

            picture.Light((_, along, turn) => -0.3f * Bell(picture.Inside(turn, along, Edges.All) / 0.02f));
            finish.Timber(carpenter.Sweep(side > 0 ? brass : timber, bind, [frame * new Vector3(0.43f, 0, 0), frame * new Vector3(0.43f, 0.66f, 0), frame * new Vector3(-0.43f, 0.66f, 0), frame * new Vector3(-0.43f, 0, 0)], Section.Box(0.035f, 0.028f, 0.01f), frame.Basis.Z, true), 0.3f, side);
        }
    }

    private void Ceiling(Carpenter carpenter, Bind bind)
    {
        // Boards bent into a shallow vault, with a rib over each post.
        float Rise(float turn)
            => 2.78f + (0.3f * MathF.Sqrt(MathF.Max(1 - MathF.Pow(turn * 2, 2), 0)));

        for (int part = 0; part < 2; part++)
        {
            float from = part == 0 ? -6.72f : 0;
            Limb vault = new((along, turn, ease) => new Vector3(turn * 4.36f, Rise(turn) - ease, from + (along * 6.72f)), (_, _) => bind);
            Sheet boards = carpenter.Sculpt.Wrap(new Shell(vault, 0, 1, 1, 16, cream.Toned(0.95f)) { Span = _ => (-0.5f, 0.5f), Fineness = 0.6f, Columns = share => 0.5f - (0.5f * MathF.Cos(share * MathF.PI)) });
            finish.Weather(finish.Boards(boards, 0.24f, false, 0.5f, 0.012f, 3.3f, part), 0.2f, 0, 1, part).Light((_, _, turn) => 0.1f - (0.45f * Bell((0.5f - MathF.Abs(turn)) / 0.06f)));
        }

        foreach (float z in new[] { -6.5f, -5.75f, -2.88f, 0, 2.88f, 5.75f, 6.5f })
        {
            Vector3[] way = [.. Enumerable.Range(0, 13).Select(step => (step / 12f) - 0.5f).Select(turn => new Vector3(MathF.Sin(turn * MathF.PI) * 2.16f, 2.76f + (0.3f * MathF.Cos(turn * MathF.PI)), z))];
            finish.Timber(carpenter.Sweep(timber, bind, way, Section.Molding(0.05f, 0.03f), Vector3.Down), 0.4f, (int)z);
        }

        // Rails for the straps, for whoever has to stand.
        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Stick(brass, bind, new Vector3(side * 1.12f, 2.64f, -2.95f), new Vector3(side * 1.12f, 2.64f, 2.95f), 0.019f, null, 7);

            foreach (float z in new[] { -2.88f, 0, 2.88f })
            {
                carpenter.Stick(brass, bind, new Vector3(side * 1.12f, 2.63f, z), new Vector3(side * 1.12f, 3.04f, z), 0.014f, null, 6);
                carpenter.Knob(brass, bind, new Vector3(side * 1.12f, 2.64f, z), Vector3.One * 0.03f);
            }
        }

        // The hook: an anchor would hold on it.
        Vector3 root = new(0, 3.04f, 0.4f);
        carpenter.Beam(timber, bind, root + new Vector3(0, 0, -0.4f), root + new Vector3(0, 0, 0.4f), 0.11f, 0.04f, null, 0.015f);
        carpenter.Lathed(iron, bind, root - new Vector3(0, 0.07f, 0), root - new Vector3(0, 0.02f, 0), new Profile((0, 0.05f), (0.4f, 0.09f), (1, 0.1f)), null, 1, 12);
        carpenter.Sculpt.Horn(iron.Lit(0.25f), bind, [root - new Vector3(0, 0.05f, 0), root - new Vector3(0, 0.16f, 0), root + new Vector3(0.055f, -0.21f, 0), root + new Vector3(0.05f, -0.3f, 0), root + new Vector3(-0.02f, -0.325f, 0), root + new Vector3(-0.075f, -0.27f, 0), root + new Vector3(-0.07f, -0.215f, 0)], new Profile((0, 0.022f), (0.6f, 0.026f), (1, 0.008f)), Vector3.Back, 1, 24, 8).Light((_, along, turn) => (0.5f * Bell((turn - 0.1f) / 0.07f)) + (0.3f * Bell((along - 0.66f) / 0.08f)));
    }

    private void Seat(Carpenter carpenter, Bind bind, Vector3 foot, int facing)
    {
        // Two seats look at each other, each with a high back that is buttoned and a rail one can hold on to.
        Transform3D place = new(new Basis(Vector3.Up, facing > 0 ? 0 : MathF.PI), foot);
        finish.Rimmed(carpenter.Block(timber, bind, place * new Vector3(0, 0.2f, 0.02f), new Vector3(0.44f, 0.17f, 0.29f), 0.02f), 0.05f, 0.7f);
        carpenter.Beam(brass, bind, place * new Vector3(-0.45f, 0.06f, 0.3f), place * new Vector3(0.45f, 0.06f, 0.3f), 0.02f, 0.03f, null, 0.008f);
        Sheet cushion = carpenter.Block(plush, bind, place * new Vector3(0, 0.425f, 0.03f), new Vector3(0.455f, 0.075f, 0.325f), 0.045f);
        finish.Cloth(cushion, 0.3f, (int)(foot.Z * 3)).Light((_, along, turn) => 0.25f * MathF.Cos((turn - 0.1f) * MathF.Tau) * (1 - (0.6f * Bell((along - 0.5f) / 0.02f))));

        Transform3D rest = place * new Transform3D(new Basis(Vector3.Right, -0.09f), new Vector3(0, 0.48f, -0.27f));
        Sheet back = carpenter.Panel(plush, bind, rest, 0.78f, along => 0.455f - (0.05f * MathF.Pow(MathF.Max((along - 0.8f) / 0.2f, 0), 2)), 0.07f, 6, 8, (across, up) => 0.035f - (0.02f * MathF.Pow(MathF.Abs(across) / 0.45f, 4)) + (0.012f * MathF.Cos(across * 21) * MathF.Cos(up * 21)));

        // Its back is a board with a painted field, since most of it is seen from behind.
        Sheet board = carpenter.Panel(timber, bind, rest * new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(0, -0.02f, -0.075f)), 0.8f, along => 0.462f - (0.05f * MathF.Pow(MathF.Max((along - 0.8f) / 0.2f, 0), 2)), 0.025f, 5, 2);
        finish.Timber(board, 0.4f, (int)(foot.Z * 2)).Area(coat, 0, [new(-0.33f, 0.16f), new(0.33f, 0.16f), new(0.33f, 0.82f), new(-0.33f, 0.82f)]).Line(brass, 0, 0.012f, [new(-0.33f, 0.16f), new(0.33f, 0.16f), new(0.33f, 0.82f), new(-0.33f, 0.82f), new(-0.33f, 0.16f)], false);
        finish.Cloth(back, 0.25f, (int)(foot.Z * 5)).Light((across, along, _) =>
        {
            // Buttons pull the plush into diamonds.
            float x = across * 6.4f;
            float y = along * 0.78f * 6.4f;
            float fold = MathF.Min(MathF.Abs(Mathf.PosMod(x + y, 1) - 0.5f), MathF.Abs(Mathf.PosMod(x - y, 1) - 0.5f));
            return along is > 0.1f and < 0.9f ? 0.18f - (0.7f * Bell(fold / 0.09f)) : 0;
        });
        back.Trim(brass, 0.018f, Edges.All);
        finish.Timber(carpenter.Beam(timber, bind, rest * new Vector3(-0.47f, 0.8f, -0.03f), rest * new Vector3(0.47f, 0.8f, -0.03f), 0.055f, 0.035f, null, 0.018f), 0.4f, 2);

        // A white cloth for the head, and an arm toward the aisle.
        Sheet doily = carpenter.Panel(cream.Lit(0.2f), bind, rest * new Transform3D(Basis.Identity, new Vector3(0, 0.5f, 0.05f)), 0.26f, _ => 0.2f, 0.004f, 1, 2);
        doily.Light((across, along, _) => 0.2f * MathF.Sin(across * 120) * (along < 0.12f ? 1 : 0)).Line(sky, 0, 0.008f, [new(-0.17f, 0.18f), new(0.17f, 0.18f)], false);
        float aisle = foot.X > 0 ? -facing : facing;
        Vector3 arm = new(aisle * 0.48f, 0.72f, 0);
        finish.Timber(carpenter.Beam(timber, bind, place * (arm + new Vector3(0, 0, -0.3f)), place * (arm + new Vector3(0, 0, 0.26f)), 0.035f, 0.022f, null, 0.012f), 0.4f, 5);
        carpenter.Sculpt.Horn(brass, bind, [place * (arm + new Vector3(0, -0.02f, 0.2f)), place * (arm + new Vector3(0, -0.2f, 0.24f)), place * (arm + new Vector3(0, -0.36f, 0.16f))], new Profile((0, 0.016f), (1, 0.016f)), Vector3.Right, 1, 5, 5);
    }

    // Under the second window on the right there is a bench along the wall instead.
    private void Bench(Carpenter carpenter, Bind bind)
    {
        Vector3 middle = new(1.76f, 0, -1.45f);
        finish.Rimmed(carpenter.Block(timber, bind, middle + new Vector3(0.04f, 0.19f, 0), new Vector3(0.33f, 0.18f, 0.96f), 0.02f), 0.05f, 0.7f);
        Sheet cushion = carpenter.Block(plush, bind, middle + new Vector3(0, 0.415f, 0), new Vector3(0.37f, 0.07f, 1), 0.045f);
        finish.Cloth(cushion, 0.3f, 8).Light((_, along, _) => -0.6f * Bell((along - 0.5f) / 0.008f));

        foreach ((float z, float lean, Paint paint) in new[] { (-2.2f, 0.35f, ocher), (-0.72f, -0.3f, wine) })
        {
            // A pillow with four corners, plump in the middle.
            Transform3D lie = new(new Basis(Vector3.Up, MathF.PI * -0.5f) * new Basis(Vector3.Back, lean) * new Basis(Vector3.Right, -0.28f), new Vector3(1.98f, 0.47f, z));
            Sheet pillow = carpenter.Panel(paint, bind, lie, 0.38f, along => 0.19f - (0.022f * MathF.Sin(along * MathF.PI)), 0.05f, 8, 8, (across, up) => 0.085f * MathF.Pow(MathF.Max(1 - MathF.Pow(across / 0.19f, 2), 0) * MathF.Max(1 - MathF.Pow((up / 0.19f) - 1, 2), 0), 0.4f));
            finish.Cloth(pillow, 0.35f, 4).Trim(cream, 0.012f, Edges.All);
        }

        // Somebody's knitting, or the beginnings of it.
        carpenter.Sculpt.Ball(sky, bind, new Vector3(1.6f, 0.54f, -2.1f), Vector3.One * 0.065f, null, 10).Light((across, along, _) => 0.5f * MathF.Sin((across * 160) + (along * 22)));
    }

    // Trunks and boxes along the left side. On three of them something small is put down.
    private void Baggage(Carpenter carpenter, Bind bind)
    {
        Trunk(carpenter, bind, new Vector3(-1.66f, 0, -1.7f), new Vector3(0.36f, 0.31f, 0.5f), wine, 0.05f);
        Trunk(carpenter, bind, new Vector3(-1.66f, 0, 0), new Vector3(0.36f, 0.2f, 0.44f), leather, -0.04f);
        Trunk(carpenter, bind, new Vector3(-1.64f, 0.4f, 0.01f), new Vector3(0.32f, 0.11f, 0.37f), sky.Toned(0.85f), 0.07f);

        // A crate of apples with a cloth over it.
        Vector3 crate = new(-1.66f, 0, 1.7f);

        for (int slat = 0; slat < 4; slat++)
        {
            float y = 0.08f + (slat * 0.152f);

            foreach (int side in new[] { -1, 1 })
            {
                finish.Timber(carpenter.Block(pale, bind, crate + new Vector3(side * 0.33f, y, 0), new Vector3(0.014f, 0.062f, 0.42f), 0.006f), 0.5f, slat + side);
                finish.Timber(carpenter.Block(pale, bind, crate + new Vector3(0, y, side * 0.42f), new Vector3(0.33f, 0.062f, 0.014f), 0.006f), 0.5f, slat + side + 7);
            }
        }

        carpenter.Block(dark, bind, crate + new Vector3(0, 0.28f, 0), new Vector3(0.31f, 0.27f, 0.4f), 0.01f);
        Sheet lid = carpenter.Block(pale, bind, crate + new Vector3(0, 0.6f, 0), new Vector3(0.36f, 0.018f, 0.45f), 0.008f);
        finish.Boards(lid, 0.17f, false, 0.7f, 0.01f, 9);
    }

    private void Trunk(Carpenter carpenter, Bind bind, Vector3 foot, Vector3 half, Paint paint, float turn)
    {
        Basis basis = new(Vector3.Up, turn);
        Vector3 middle = foot + new Vector3(0, half.Y, 0);
        Sheet hide = carpenter.Block(paint, bind, middle, half, 0.03f, basis);
        finish.Weather(hide, 0.35f, 0, 1, (int)(foot.Z * 7));

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 at = middle + (basis * new Vector3(0, 0, side * half.Z * 0.55f));
            Vector3 x = basis * new Vector3(half.X + 0.004f, 0, 0);
            Vector3 y = new(0, half.Y - 0.003f, 0);
            carpenter.Sweep(leather.Toned(0.72f), bind, [at + x + y, at + x - y, at - x - y, at - x + y], Section.Box(0.007f, 0.03f, 0.003f), basis.Z, true);
            carpenter.Block(brass, bind, at + x + new Vector3(0, half.Y * 0.35f, 0), new Vector3(0.012f, 0.035f, 0.04f), 0.004f, basis);
        }

        carpenter.Block(brass, bind, middle + (basis * new Vector3(half.X, half.Y * 0.3f, 0)), new Vector3(0.012f, 0.05f, 0.045f), 0.006f, basis);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                carpenter.Knob(brass, bind, middle + (basis * new Vector3(side * (half.X - 0.022f), half.Y - 0.022f, end * (half.Z - 0.022f))), Vector3.One * 0.026f);
            }
        }
    }

    // Nets for luggage hang above the windows on both sides, with what people left in them.
    private void Net(Carpenter carpenter, Bind bind, int side)
    {
        float wall = Wall - 0.04f;
        float rim = 1.62f;
        carpenter.Stick(brass, bind, new Vector3(side * rim, 2.46f, -6.5f), new Vector3(side * rim, 2.46f, 6.5f), 0.02f, null, 7);

        foreach (float z in new[] { -6.5f, -5.75f, -2.88f, 0, 2.88f, 5.75f, 6.5f })
        {
            carpenter.Sculpt.Horn(brass, bind, [new(side * wall, 2.36f, z), new(side * (wall - 0.1f), 2.3f, z), new(side * (rim + 0.12f), 2.36f, z), new(side * rim, 2.46f, z), new(side * (rim - 0.01f), 2.54f, z)], new Profile((0, 0.018f), (1, 0.013f)), Vector3.Back, 1, 7, 5);
        }

        Vector3 Hung(float share, float z)
            => new(side * Mathf.Lerp(wall, rim, share), Mathf.Lerp(2.42f, 2.46f, share) - (0.13f * MathF.Sin(share * MathF.PI)), z);
        Sheet? cord = null;

        for (int thread = 0; thread < 52; thread++)
        {
            float z = -6.4f + (thread * 0.25f);
            float way = thread % 2 == 0 ? 0.12f : -0.12f;
            cord = carpenter.Sculpt.Horn(rope, bind, [Hung(0, z - way), Hung(0.33f, z - (way * 0.3f)), Hung(0.67f, z + (way * 0.3f)), Hung(1, z + way)], new Profile((0, 0.0075f), (1, 0.0075f)), Vector3.Back, 1, 2, 3, cord);
        }

        foreach (float share in new[] { 0.25f, 0.5f, 0.75f })
        {
            carpenter.Sculpt.Horn(rope, bind, [Hung(share, -6.4f), Hung(share, 0), Hung(share, 6.4f)], new Profile((0, 0.0075f), (1, 0.0075f)), Vector3.Up, 1, 4, 4);
        }

        // Bags, a rolled blanket, a hat box and an umbrella.
        foreach ((float z, int kind) in side > 0 ? new[] { (-4.7f, 0), (-3.6f, 1), (0.9f, 2), (3.7f, 0), (4.9f, 3) } : [(-5, 2), (-1.7f, 3), (-0.5f, 1), (2.1f, 0), (4.4f, 2)])
        {
            Vector3 at = new(side * 1.89f, 2.33f, z);

            switch (kind)
            {
                case 0:
                    Sheet bag = carpenter.Block(z > 0 ? leather : plush, bind, at + new Vector3(0, 0.13f, 0), new Vector3(0.15f, 0.13f, 0.27f), 0.05f, new Basis(Vector3.Up, 0.08f));
                    finish.Weather(bag, 0.3f, 0, 1, (int)z).Light((_, along, _) => -0.6f * (Bell((along - 0.25f) / 0.015f) + Bell((along - 0.75f) / 0.015f)));
                    carpenter.Sculpt.Horn(leather.Toned(0.75f), bind, [at + new Vector3(side * -0.1f, 0.25f, -0.09f), at + new Vector3(side * -0.12f, 0.33f, 0), at + new Vector3(side * -0.1f, 0.25f, 0.09f)], new Profile((0, 0.013f), (1, 0.013f)), Vector3.Right, 1, 8, 6);
                    break;

                case 1:
                    Sheet roll = carpenter.Lathed(ocher, bind, at + new Vector3(0, 0.12f, -0.36f), at + new Vector3(0, 0.12f, 0.36f), new Profile((0, 0.1f), (0.04f, 0.13f), (0.96f, 0.13f), (1, 0.1f)), Vector3.Up, 1, 12);
                    roll.Cover(wine, (_, along, _) => 0.02f - MathF.Abs(MathF.Abs(along - 0.5f) - 0.36f)).Band(leather, 0.28f, 0.33f).Band(leather, 0.67f, 0.72f);
                    finish.Cloth(roll, 0.35f, 3);
                    break;

                case 2:
                    Sheet box = carpenter.Lathed(sky, bind, at + new Vector3(0, 0.01f, 0), at + new Vector3(0, 0.27f, 0), new Profile((0, 0.17f), (0.02f, 0.19f), (0.68f, 0.19f), (0.7f, 0.205f), (0.97f, 0.205f), (1, 0.18f)), null, 1, 22);
                    box.Cover(cream, (across, along, _) => MathF.Abs(Mathf.PosMod(across, 0.12f) - 0.06f) - 0.036f).Band(wine, 0.7f, 0.97f);
                    break;

                default:
                    carpenter.Stick(wine, bind, at + new Vector3(0, 0.03f, -0.42f), at + new Vector3(0, 0.03f, 0.2f), 0.045f, 0.02f, 9).Light((_, along, turn) => 0.5f * MathF.Sin((turn * MathF.Tau * 4) + (along * 5)));
                    carpenter.Sculpt.Horn(pale, bind, [at + new Vector3(0, 0.03f, -0.42f), at + new Vector3(0, 0.03f, -0.56f), at + new Vector3(0, 0.09f, -0.6f), at + new Vector3(0, 0.12f, -0.55f)], new Profile((0, 0.013f), (1, 0.013f)), Vector3.Right, 1, 10, 6);
                    break;
            }
        }
    }

    private void Stove(Carpenter carpenter, Bind bind)
    {
        // There is always tea.
        Vector3 foot = new(1.86f, 0, 6.3f);
        Sculpt sculpt = carpenter.Sculpt;
        carpenter.Block(copper.Toned(0.8f), bind, foot + new Vector3(0, 0.012f, 0), new Vector3(0.28f, 0.012f, 0.3f), 0.006f);
        Sheet belly = carpenter.Lathed(iron, bind, foot + new Vector3(0, 0.1f, 0), foot + new Vector3(0, 0.82f, 0), new Profile((0, 0.15f), (0.08f, 0.2f), (0.35f, 0.235f), (0.7f, 0.2f), (0.9f, 0.19f), (0.93f, 0.23f), (1, 0.22f)), null, 1, 22);
        belly.Light((_, _, turn) => 0.35f * Bell((MathF.Abs(turn + 0.3f) - 0.1f) / 0.05f)).Band(brass, 0.1f, 0.14f).Band(brass, 0.92f, 0.97f).Area(lamp, -0.375f, [new(-0.09f, 0.24f), new(0.09f, 0.24f), new(0.1f, 0.44f), new(0, 0.5f), new(-0.1f, 0.44f)], true);

        foreach (float across in new[] { -0.05f, 0, 0.05f })
        {
            belly.Line(iron, -0.375f, 0.016f, [new(across, 0.22f), new(across, 0.52f)], false);
        }

        foreach (float angle in new[] { 0.6f, 2.7f, 4.8f })
        {
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            sculpt.Horn(iron, bind, [foot + (way * 0.15f) + new Vector3(0, 0.14f, 0), foot + (way * 0.2f) + new Vector3(0, 0.06f, 0), foot + (way * 0.24f) + new Vector3(0, 0.02f, 0)], new Profile((0, 0.03f), (1, 0.022f)), null, 1, 4, 7);
        }

        carpenter.Stick(iron, bind, foot + new Vector3(0.08f, 0.8f, 0.1f), new Vector3(1.94f, 2.98f, 6.4f), 0.055f, null, 10);
        Vector3 kettle = foot + new Vector3(-0.05f, 0.82f, -0.05f);
        Sheet pot = carpenter.Lathed(sky, bind, kettle, kettle + new Vector3(0, 0.2f, 0), new Profile((0, 0.08f), (0.08f, 0.1f), (0.45f, 0.105f), (0.75f, 0.075f), (0.84f, 0.05f), (0.9f, 0.018f), (1, 0.014f)), null, 1, 12);
        pot.Light((_, _, turn) => 0.6f * Bell((turn + 0.32f) / 0.05f)).Band(cream, 0.3f, 0.36f);
        sculpt.Horn(sky, bind, [kettle + new Vector3(-0.07f, 0.06f, -0.05f), kettle + new Vector3(-0.13f, 0.1f, -0.09f), kettle + new Vector3(-0.15f, 0.16f, -0.11f)], new Profile((0, 0.024f), (1, 0.011f)), Vector3.Up, 1, 6, 7);
        sculpt.Horn(timber, bind, [kettle + new Vector3(-0.07f, 0.15f, 0.06f), kettle + new Vector3(0, 0.27f, 0), kettle + new Vector3(0.07f, 0.15f, -0.06f)], new Profile((0, 0.01f), (1, 0.01f)), Vector3.Right, 1, 10, 6);

        // At the other end a shelf with cups that lean together.
        Vector3 shelf = new(1.45f, 2.12f, -6.56f);
        finish.Timber(carpenter.Block(timber, bind, shelf, new Vector3(0.44f, 0.018f, 0.1f), 0.008f), 0.4f, 7);
        carpenter.Beam(brass, bind, shelf + new Vector3(-0.44f, 0.07f, 0.09f), shelf + new Vector3(0.44f, 0.07f, 0.09f), 0.007f, 0.007f, null, 0.002f);

        for (int cup = 0; cup < 5; cup++)
        {
            Vector3 at = shelf + new Vector3(-0.34f + (cup * 0.165f), 0.018f, 0);
            Paint glaze = (cup % 3) switch { 0 => cream, 1 => sky, _ => ocher };
            carpenter.Lathed(glaze, bind, at, at + new Vector3(0, 0.1f, 0), new Profile((0, 0.03f), (0.15f, 0.042f), (1, 0.048f)), null, 1, 10).Band(wine, 0.72f, 0.82f);
        }
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
