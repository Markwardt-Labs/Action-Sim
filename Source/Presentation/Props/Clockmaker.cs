namespace Markwardt.LingeringSky;

/// <summary>Builds what holds light and time: the music box, the paper lantern, the core of the engine, the lamp by the way and the clock of the platform.</summary>
internal sealed class Clockmaker
{
    private readonly Finisher finish = new();
    private readonly Paint cherry = new(new Color(0.5f, 0.24f, 0.22f), 0.35f);
    private readonly Paint walnut = new(new Color(0.38f, 0.25f, 0.23f), 0.3f);
    private readonly Paint maple = new(new Color(0.9f, 0.74f, 0.5f), 0.2f);
    private readonly Paint pearl = new(new Color(0.84f, 0.9f, 0.88f), 0.6f);
    private readonly Paint velvet = new(new Color(0.2f, 0.36f, 0.42f));
    private readonly Paint brass = new(new Color(0.9f, 0.69f, 0.33f), 0.55f);
    private readonly Paint copper = new(new Color(0.78f, 0.47f, 0.31f), 0.45f);
    private readonly Paint steel = new(new Color(0.72f, 0.75f, 0.8f), 0.55f);
    private readonly Paint iron = new(new Color(0.31f, 0.33f, 0.4f), 0.3f);
    private readonly Paint leaf = new(new Color(0.27f, 0.42f, 0.41f), 0.25f);
    private readonly Paint soot = new(new Color(0.18f, 0.18f, 0.24f));
    private readonly Paint cream = new(new Color(0.96f, 0.9f, 0.76f));
    private readonly Paint ink = new(new Color(0.27f, 0.25f, 0.33f));
    private readonly Paint madder = new(new Color(0.77f, 0.33f, 0.29f));
    private readonly Paint sky = new(new Color(0.42f, 0.6f, 0.74f));
    private readonly Paint paper = new(new Color(1, 0.66f, 0.32f), 0, 0.42f);
    private readonly Paint rope = new(new Color(0.8f, 0.67f, 0.47f));
    private readonly Paint timber = new(new Color(0.55f, 0.4f, 0.29f));
    private readonly Paint stone = new(new Color(0.64f, 0.6f, 0.57f));
    private readonly Paint spark = new(new Color(1, 0.9f, 0.62f), 0, 1);

    /// <summary>The edge the lid of the music box turns on.</summary>
    public Vector3 Hinge { get; } = new(0, 0.172f, -0.128f);

    /// <summary>Where the figure in the music box stands.</summary>
    public Vector3 Figure { get; } = new(0.052f, 0.128f, 0.004f);

    /// <summary>Where the barrel of the music box turns, around the X axis.</summary>
    public Vector3 Barrel { get; } = new(-0.102f, 0.126f, 0.028f);

    /// <summary>Where the key of the music box sticks in its side, around the X axis.</summary>
    public Vector3 Winder { get; } = new(0.196f, 0.088f, 0);

    /// <summary>The middle of the core.</summary>
    public Vector3 Heart { get; } = new(0, 0.36f, 0);

    /// <summary>How large the glass of the core is.</summary>
    public float Globe { get; } = 0.235f;

    /// <summary>The middle of the light that hangs by the way.</summary>
    public Vector3 Wayside { get; } = new(0.24f, 1.02f, 0);

    /// <summary>The middle of the dial of the clock.</summary>
    public Vector3 Dial { get; } = new(0, 2.78f, 0);

    /// <summary>How far the dials of the clock are from its middle.</summary>
    public float DialDepth { get; } = 0.145f;

    /// <summary>Builds the music box.</summary>
    /// <param name="sculpt">What it is made of: part zero is the box with its works, part one the lid around the hinge, part two the figure with its feet at the origin, part three the barrel along the X axis and part four the winding key along the X axis.</param>
    public void MusicBox(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind box = Bind.To(0);

        // Most of its corners lie where the box is round.
        Section outline = new([.. Enumerable.Range(0, 48).Select(index => MathF.Tau * index / 48).Select(angle => new Vector2(Square(MathF.Sin(angle)) * 0.19f, Square(-MathF.Cos(angle)) * 0.13f))]);
        Limb walls = new(
            (y, turn, ease) =>
            {
                Vector2 at = outline.At(turn, ease) * new Profile((0.02f, 1.02f), (0.034f, 1.045f), (0.05f, 0.985f), (0.11f, 1), (0.158f, 0.985f), (0.17f, 1.02f), (0.176f, 1.01f))[y];
                return new Vector3(at.X, y, -at.Y);
            },
            (_, _) => box);
        float[] rows = [0.02f, 0.034f, 0.05f, 0.08f, 0.11f, 0.14f, 0.158f, 0.17f, 0.176f];
        Sheet wood = sculpt.Wrap(new Shell(walls, 0.02f, 0.176f, rows.Length - 1, outline.Count, cherry) { Columns = outline.Column, Rows = share => (rows[(int)MathF.Round(share * (rows.Length - 1))] - 0.02f) / 0.156f, Thickness = 0.014f, Lining = velvet, Fineness = 2.6f });
        wood.Light((across, y, _) => (0.16f * finish.Drift(across * 22, y * 160)) - (0.5f * Bell((y - 0.049f) / 0.004f)) - (0.45f * Bell((y - 0.159f) / 0.003f)) + (0.3f * Bell((y - 0.135f) / 0.016f)));
        wood.Band(walnut, 0.02f, 0.046f).Band(brass, 0.046f, 0.0505f).Band(brass, 0.1635f, 0.1665f);

        // On its front somebody laid a town of pearl and pale wood into it: roofs by the water, and a line of track that comes to them and goes on.
        Inlay(wood);
        carpenter.Lathed(walnut, box, new Vector3(0, 0.018f, 0), new Vector3(0, 0.03f, 0), new Profile((0, 0.1f), (1, 0.1f)), Vector3.Right, 1, 12);
        carpenter.Block(walnut, box, new Vector3(0, 0.026f, 0), new Vector3(0.17f, 0.008f, 0.11f), 0.004f);

        foreach (int x in new[] { -1, 1 })
        {
            foreach (int z in new[] { -1, 1 })
            {
                sculpt.Ball(brass, box, new Vector3(x * 0.155f, 0.014f, z * 0.1f), new Vector3(0.02f, 0.016f, 0.02f), null, 10).Light((_, along, turn) => (0.6f * Bell((turn - 0.1f) / 0.06f)) - (0.4f * (1 - along)));
            }
        }

        // The floor inside, set into velvet, with a plate of brass for the works.
        Limb tray = new((along, turn, ease) => new Vector3(turn * 0.35f, 0.112f + ease, (0.5f - along) * 0.232f), (_, _) => box);
        sculpt.Wrap(new Shell(tray, 0, 1, 10, 2, velvet) { Span = along => (-0.5f * Narrow(along), 0.5f * Narrow(along)), Fineness = 2, Rows = share => 0.5f - (0.5f * MathF.Cos(share * MathF.PI)) }).Light((across, along, turn) => (0.2f * finish.Drift(across * 60, along * 14)) - (0.9f * Bell((0.5f - MathF.Abs(turn)) / 0.05f)) - (0.8f * Bell((0.5f - MathF.Abs(along - 0.5f)) / 0.07f)));
        Sheet bed = carpenter.Block(brass, box, new Vector3(-0.098f, 0.114f, 0.004f), new Vector3(0.062f, 0.003f, 0.094f), 0.002f);
        bed.Light((across, along, _) => (0.35f * MathF.Sin((across * 90) + (along * 5))) - (0.2f * finish.Drift(across * 200, along * 3)));

        // The tray is as round at its corners as the box is.
        static float Narrow(float along)
            => MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs((along * 2) - 1), 4.4f), 0.001f), 1 / 4.4f);

        static float Square(float share)
            => MathF.Sign(share) * MathF.Pow(MathF.Abs(share), 2 / 4.4f);

        // The comb, tooth by tooth, the shortest for the highest note.
        carpenter.Block(steel.Toned(0.85f), box, new Vector3(-0.102f, 0.124f, -0.052f), new Vector3(0.054f, 0.006f, 0.014f), 0.002f);

        for (int tooth = 0; tooth < 13; tooth++)
        {
            float x = -0.151f + (tooth * 0.0082f);
            carpenter.Beam(steel, box, new Vector3(x, 0.13f, -0.05f), new Vector3(x, 0.131f, 0.008f), 0.0031f, 0.0011f, null, 0.0004f, null, 0.2f).Light((_, along, _) => 0.7f * along);
        }

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Block(brass, box, Barrel + new Vector3(side * 0.057f, -0.002f, 0), new Vector3(0.003f, 0.014f, 0.012f), 0.002f);
        }

        // The round stage on which the figure turns, with waves on its rim.
        Vector3 floor = Figure with { Y = 0.112f };
        carpenter.Lathed(brass, box, floor, floor + new Vector3(0, 0.014f, 0), new Profile((0, 0.068f), (0.5f, 0.066f), (0.55f, 0.06f), (1, 0.058f)), null, 1, 32).Light((_, _, turn) => 0.5f * MathF.Sin(turn * MathF.Tau * 18));
        Sheet plate = carpenter.Disc(leaf, box, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), floor + new Vector3(0, 0.0135f, 0)), 0.057f, 0.001f, 0.0005f);
        plate.Light((across, along, _) => 0.5f * MathF.Sin(((across * across) + MathF.Pow((along - 0.5f) * 0.114f, 2)) * 7000)).Trim(brass, 0.004f, Edges.All);

        Lid(carpenter, Bind.To(1), outline);
        Dancer(carpenter, Bind.To(2));
        Sheet barrel = carpenter.Lathed(brass, Bind.To(3), new Vector3(-0.054f, 0, 0), new Vector3(0.054f, 0, 0), new Profile((0, 0.0165f), (0.03f, 0.0185f), (0.97f, 0.0185f), (1, 0.0165f)), Vector3.Up, 1, 16);
        barrel.Light((_, along, turn) => (0.35f * MathF.Cos(turn * MathF.Tau * 2)) + (finish.Roll((int)(along * 26) + ((int)((turn + 0.5f) * 14) * 31)) > 0.72f ? 0.9f : -0.1f));

        // A key like a clover, worn bright by all the hands that wound it.
        Bind key = Bind.To(4);
        carpenter.Lathed(brass, key, new Vector3(-0.01f, 0, 0), new Vector3(0.034f, 0, 0), new Profile((0, 0.012f), (0.2f, 0.012f), (0.3f, 0.006f), (1, 0.0055f)), Vector3.Up, 1, 10);

        foreach (int side in new[] { -1, 1 })
        {
            sculpt.Hoop(brass, key, new Vector3(0.05f, side * 0.0185f, 0), Vector3.Back, 0.0145f, 0.0052f, 0.7f, 18, 7).Light((_, along, _) => 0.4f * MathF.Sin(along * MathF.Tau * 2));
        }
    }

    /// <summary>Builds a paper lantern that hangs on its string. Its middle is at the origin.</summary>
    /// <param name="sculpt">What it is made of: part zero is the lantern and part one the end of its string.</param>
    public void Lantern(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Profile girth = new((0, 0.12f), (0.08f, 0.185f), (0.3f, 0.25f), (0.55f, 0.265f), (0.8f, 0.215f), (0.94f, 0.14f), (1, 0.115f));
        int ribs = 11;
        Limb skin = new(
            (along, turn, ease) =>
            {
                // Between its hoops the paper sinks in a little.
                float sink = 0.011f * MathF.Pow(MathF.Abs(MathF.Sin(along * ribs * MathF.PI)), 0.8f);
                float angle = turn * MathF.Tau;
                float dent = 0.012f * Bell((along - 0.36f) / 0.12f) * Bell(MathF.IEEERemainder(angle - 2.2f, MathF.Tau) / 0.4f);
                return new Vector3(MathF.Sin(angle) * (girth[along] - sink - dent + ease), (along * 0.6f) - 0.3f, MathF.Cos(angle) * (girth[along] - sink - dent + ease));
            },
            (_, _) => bind);
        Sheet sheet = sculpt.Wrap(new Shell(skin, 0, 1, ribs * 2, 20, paper));
        sheet.Light((across, along, _) => (0.55f * Bell((along - 0.42f) / 0.2f)) - (0.5f * MathF.Pow(MathF.Abs((along * 2) - 1), 3)) - (0.4f * Bell((Mathf.PosMod((along * ribs) + 0.5f, 1) - 0.5f) / 0.06f)) + (0.1f * finish.Drift(across * 14, along * 7)));
        sheet.Band(madder with { Glow = 0.2f }, 0, 0.1f).Band(madder with { Glow = 0.2f }, 0.9f, 1);

        // A heron among reeds goes around it, painted with a few strokes.
        Paint brush = new(new Color(0.5f, 0.2f, 0.2f), 0, 0.12f);

        foreach (float anchor in new[] { 0.02f, 0.52f })
        {
            sheet.Area(brush, anchor, [new(-0.045f, 0.43f), new(0, 0.5f), new(0.05f, 0.47f), new(0.02f, 0.4f)], true).Line(brush, anchor, 0.013f, [new(0.035f, 0.46f), new(0.062f, 0.55f), new(0.03f, 0.64f), new(0.055f, 0.71f)], true, 0.3f).Line(brush, anchor, 0.008f, [new(0.05f, 0.71f), new(0.1f, 0.69f)], false, 0.8f).Line(brush, anchor, 0.005f, [new(0, 0.42f), new(0.005f, 0.17f)], false).Line(brush, anchor, 0.005f, [new(0.018f, 0.42f), new(0.032f, 0.3f), new(0.012f, 0.26f)], false);
        }

        for (int stalk = 0; stalk < 15; stalk++)
        {
            float anchor = (stalk / 15f) + (0.03f * finish.Roll(stalk));

            if (MathF.Abs(Mathf.PosMod(anchor + 0.23f, 0.5f) - 0.25f) > 0.06f)
            {
                float tall = 0.4f + (0.3f * finish.Roll(stalk + 20));
                sheet.Line(brush, anchor, 0.008f, [new(0, 0.1f), new(0.012f, tall * 0.6f), new(0.03f * (finish.Roll(stalk + 40) - 0.3f), tall)], true, 0.5f).Line(brush, anchor, 0.018f, [new(0.03f * (finish.Roll(stalk + 40) - 0.3f), tall - 0.02f), new(0.035f * (finish.Roll(stalk + 40) - 0.3f), tall + 0.1f)], false);
            }
        }

        foreach (int end in new[] { -1, 1 })
        {
            sculpt.Hoop(timber, bind, new Vector3(0, end * 0.3f, 0), Vector3.Up, 0.118f, 0.015f, 1, 20, 5);
        }

        carpenter.Beam(timber, bind, new Vector3(-0.115f, 0.3f, 0), new Vector3(0.115f, 0.3f, 0), 0.009f, 0.006f, null, 0.003f);
        sculpt.Ball(spark, bind, new Vector3(0, -0.26f, 0), new Vector3(0.035f, 0.05f, 0.035f), null, 8);

        // The string it broke loose from, and a tassel that keeps it upright.
        carpenter.Rope(rope, Bind.To(1), [new(0, 0.3f, 0), new(0.01f, 0.42f, 0.01f), new(-0.03f, 0.56f, 0.02f), new(0.05f, 0.66f, 0), new(0.03f, 0.78f, -0.03f)], 0.006f, 14, 5);
        sculpt.Ball(madder, bind, new Vector3(0, -0.36f, 0), new Vector3(0.024f, 0.028f, 0.024f), null, 9);
        carpenter.Stick(rope, bind, new Vector3(0, -0.3f, 0), new Vector3(0, -0.35f, 0), 0.004f, null, 4);
        carpenter.Lathed(madder, bind, new Vector3(0, -0.375f, 0), new Vector3(0.012f, -0.54f, 0.008f), new Profile((0, 0.014f), (0.1f, 0.022f), (1, 0.033f)), null, 1, 14).Light((_, along, turn) => (0.6f * MathF.Sin(turn * MathF.Tau * 14)) - (0.3f * along));
    }

    /// <summary>Builds the core of the engine, around the place where it comes out of the floor.</summary>
    /// <param name="sculpt">
    /// What it is made of. Part zero is its cradle and part one the frame as it broke, part two the frame once it is mended, part three
    /// the cracked glass and part four the gold in the seams of the mended one, both around the origin, part five the heart in it and part six one of the
    /// rings that turn around it.
    /// </param>
    public void Core(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind cradle = Bind.To(0);

        // It rises out of the hollow in the floor on a foot like the calyx of a flower.
        carpenter.Lathed(iron, cradle, new Vector3(0, -0.06f, 0), new Vector3(0, 0.1f, 0), new Profile((0, 0.36f), (0.4f, 0.35f), (0.55f, 0.27f), (0.8f, 0.2f), (1, 0.16f)), null, 1, 28).Light((_, along, turn) => (0.35f * MathF.Cos(turn * MathF.Tau * 2)) - (0.4f * Bell((along - 0.52f) / 0.06f)));
        sculpt.Hoop(brass, cradle, new Vector3(0, 0.012f, 0), Vector3.Up, 0.345f, 0.018f, 1, 34, 7);

        for (int bolt = 0; bolt < 10; bolt++)
        {
            float angle = MathF.Tau * bolt / 10;
            carpenter.Knob(brass.Toned(0.9f), cradle, new Vector3(MathF.Sin(angle) * 0.305f, 0.018f, MathF.Cos(angle) * 0.305f), new Vector3(0.016f, 0.012f, 0.016f), null, 5);
        }

        // Pipes of copper that lead light away to the wheels.
        foreach (float angle in new[] { 0.7f, 2.8f, 4.9f })
        {
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            sculpt.Horn(copper, cradle, [(way * 0.1f) + new Vector3(0, 0.07f, 0), (way * 0.24f) + new Vector3(0, 0.12f, 0), (way * 0.33f) + new Vector3(0, 0.08f, 0), (way * 0.38f) + new Vector3(0, -0.04f, 0)], new Profile((0, 0.026f), (1, 0.026f)), Vector3.Up, 1, 12, 8).Light((_, along, turn) => (0.45f * MathF.Cos(turn * MathF.Tau)) - (0.5f * Bell((along - 0.62f) / 0.04f)));
        }

        for (int claw = 0; claw < 5; claw++)
        {
            float angle = MathF.Tau * (claw + 0.5f) / 5;

            // One of the five claws broke when the engine did, another is bent aside. New ones are of bright iron with fresh rivets.
            Claw(carpenter, claw is 1 or 3 ? Bind.To(2) : cradle, angle, 1, claw is 1 or 3 ? steel : brass, claw is 1 or 3);

            if (claw is 1 or 3)
            {
                Claw(carpenter, Bind.To(1), angle + (claw == 3 ? 0.16f : 0), claw == 1 ? 0.42f : 0.82f, brass.Toned(0.72f), false);
            }
        }

        float globe = Globe;
        sculpt.Hoop(brass, Bind.To(2), Heart + new Vector3(0, 0.245f, 0), Vector3.Up, 0.105f, 0.02f, 1, 26, 8).Light((_, along, _) => 0.4f * MathF.Sin(along * MathF.Tau * 3));
        sculpt.Ball(brass, Bind.To(2), Heart + new Vector3(0, 0.262f, 0), new Vector3(0.05f, 0.036f, 0.05f), null, 12);

        // The glass, cracked from the flight that brought it here. A piece of it is gone.
        Vector2[][] cracks =
        [
            [new(-0.015f, 0.97f), new(0.012f, 0.86f), new(-0.02f, 0.79f), new(0.03f, 0.7f), new(0.004f, 0.61f), new(0.05f, 0.5f), new(0.022f, 0.42f), new(0.07f, 0.3f), new(0.05f, 0.2f), new(0.085f, 0.1f)],
            [new(0.03f, 0.7f), new(0.07f, 0.73f), new(0.1f, 0.69f), new(0.15f, 0.74f), new(0.2f, 0.71f)],
            [new(0.05f, 0.5f), new(0.1f, 0.47f), new(0.13f, 0.51f), new(0.19f, 0.45f), new(0.22f, 0.47f), new(0.29f, 0.4f)],
            [new(-0.02f, 0.79f), new(-0.07f, 0.72f), new(-0.09f, 0.74f), new(-0.15f, 0.64f), new(-0.17f, 0.55f)],
            [new(0.022f, 0.42f), new(-0.03f, 0.37f), new(-0.04f, 0.31f), new(-0.1f, 0.27f), new(-0.11f, 0.2f)],
            [new(-0.15f, 0.64f), new(-0.21f, 0.66f)],
            [new(0.19f, 0.45f), new(0.2f, 0.34f), new(0.24f, 0.29f)]
        ];
        Vector2[] hole = [new(-0.02f, 0.79f), new(0.03f, 0.7f), new(0.004f, 0.61f), new(0.05f, 0.5f), new(0.024f, 0.54f), new(-0.025f, 0.575f), new(-0.018f, 0.64f), new(-0.055f, 0.69f), new(-0.035f, 0.73f)];
        Paint dull = new(new Color(0.42f, 0.55f, 0.62f), 0.6f, 0.15f);
        Sheet broken = sculpt.Ball(dull, Bind.To(3), Vector3.Zero, Vector3.One * globe, null, 22);
        Shine(broken);

        foreach (float anchor in new[] { 0.04f, 0.36f, 0.71f })
        {
            foreach (Vector2[] crack in cracks)
            {
                broken.Line(soot, anchor, 0.012f, crack, false, 0.7f).Follow(broken.Draw(crack), anchor, 0.03f, (aside, _) => 0.4f * Bell((aside - 0.01f) / 0.004f));
            }
        }

        broken.Area(soot, 0.04f, hole).Area(soot, 0.71f, hole);

        // Mended with lamp glass from the mere it is clear again, and gold holds the seams. The glass itself is nothing but light, which is not made here.
        Paint gold = new(new Color(1, 0.8f, 0.4f), 0.6f, 0.8f);
        Vector3 On(float anchor, Vector2 at)
        {
            float level = at.Y * MathF.PI;
            float angle = (anchor * MathF.Tau) + (at.X / (globe * MathF.Max(MathF.Sin(level), 0.2f)));
            return new Vector3(MathF.Sin(angle) * MathF.Sin(level), -MathF.Cos(level), MathF.Cos(angle) * MathF.Sin(level)) * globe;
        }

        foreach (float anchor in new[] { 0.04f, 0.36f, 0.71f })
        {
            foreach (Vector2[] crack in cracks)
            {
                List<Vector3> seam = [];

                for (int from = 0; from + 1 < crack.Length; from++)
                {
                    seam.Add(On(anchor, crack[from]));
                    seam.Add(On(anchor, crack[from].Lerp(crack[from + 1], 0.5f)));
                }

                seam.Add(On(anchor, crack[^1]));
                sculpt.Horn(gold, Bind.To(4), seam, new Profile((0, 0.0075f), (0.6f, 0.006f), (1, 0.002f)), null, 1, seam.Count, 3);
            }
        }

        // What burns in it: a bud of light.
        Sheet heart = carpenter.Lathed(spark, Bind.To(5), new Vector3(0, -0.13f, 0), new Vector3(0, 0.17f, 0), new Profile((0, 0.01f), (0.2f, 0.06f), (0.42f, 0.09f), (0.65f, 0.062f), (0.85f, 0.022f), (1, 0.002f)), null, 1, 14);
        heart.Light((_, along, turn) => 0.3f * MathF.Sin((turn * MathF.Tau * 5) + (along * 7)));
        sculpt.Hoop(brass, Bind.To(6), Vector3.Zero, Vector3.Up, 0.315f, 0.012f, 1, 36, 5).Light((_, along, _) => 0.5f * MathF.Sin(along * MathF.Tau * 4));

        foreach (float angle in new[] { 0, 2.1f, 4.2f })
        {
            carpenter.Knob(copper, Bind.To(6), new Vector3(MathF.Sin(angle) * 0.315f, 0, MathF.Cos(angle) * 0.315f), Vector3.One * 0.026f, null, 8);
        }
    }

    /// <summary>Builds a small light by the way: a crook of iron on a stone, from which a lamp hangs.</summary>
    /// <param name="sculpt">What it is made of: part zero is the crook and part one the lamp, which hangs from the origin.</param>
    public void Lamp(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet rock = sculpt.Ball(stone, bind, new Vector3(0, 0.02f, 0), new Vector3(0.24f, 0.12f, 0.2f), new Basis(Vector3.Up, 0.4f), 14);
        finish.Weather(rock, 0.45f, 0.4f, 0.4f, 2).Light((across, along, _) => 0.35f * finish.Drift(across * 12, along * 5));
        finish.Patches(rock, new Paint(new Color(0.47f, 0.56f, 0.32f)), (share, _) => 0.15f + (0.45f * share), 0.09f, 4, 0.01f);
        Vector3[] crook = [new(0, 0.05f, 0), new(-0.02f, 0.5f, 0), new(0, 0.98f, 0), new(0.03f, 1.26f, 0), new(0.13f, 1.4f, 0), new(0.24f, 1.34f, 0), new(0.25f, 1.27f, 0)];
        sculpt.Horn(iron, bind, crook, new Profile((0, 0.026f), (0.6f, 0.02f), (1, 0.012f)), Vector3.Back, 1, 26, 8).Light((_, along, turn) => (0.45f * Bell((turn - 0.12f) / 0.07f)) + (0.14f * MathF.Sin(along * 60)));
        sculpt.Horn(iron, bind, [new(0.005f, 1.06f, 0), new(0.09f, 1.1f, 0), new(0.13f, 1.18f, 0), new(0.08f, 1.22f, 0), new(0.06f, 1.17f, 0)], new Profile((0, 0.011f), (1, 0.006f)), Vector3.Back, 1, 14, 6);
        carpenter.Lathed(brass, bind, new Vector3(0, 0.1f, 0), new Vector3(-0.005f, 0.17f, 0), new Profile((0, 0.05f), (0.5f, 0.04f), (1, 0.028f)), null, 1, 12);

        Bind hung = Bind.To(1);
        sculpt.Hoop(brass, hung, new Vector3(0, -0.03f, 0), Vector3.Back, 0.03f, 0.006f, 1, 16, 6);
        carpenter.Lathed(brass, hung, new Vector3(0, -0.15f, 0), new Vector3(0, -0.055f, 0), new Profile((0, 0.105f), (0.12f, 0.1f), (0.5f, 0.055f), (0.8f, 0.03f), (1, 0.014f)), null, 1, 18).Light((_, _, turn) => 0.5f * Bell((turn - 0.1f) / 0.06f));
        Sheet light = carpenter.Lathed(spark, hung, new Vector3(0, -0.34f, 0), new Vector3(0, -0.145f, 0), new Profile((0, 0.055f), (0.25f, 0.084f), (0.6f, 0.086f), (1, 0.062f)), null, 1, 16);
        light.Light((_, along, _) => 0.2f - (0.9f * MathF.Abs(along - 0.4f)));
        carpenter.Lathed(brass, hung, new Vector3(0, -0.385f, 0), new Vector3(0, -0.335f, 0), new Profile((0, 0.03f), (0.3f, 0.062f), (1, 0.066f)), null, 1, 14);

        for (int bar = 0; bar < 4; bar++)
        {
            float angle = (MathF.Tau * bar / 4) + 0.4f;
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            sculpt.Horn(brass, hung, [(way * 0.066f) + new Vector3(0, -0.34f, 0), (way * 0.096f) + new Vector3(0, -0.25f, 0), (way * 0.088f) + new Vector3(0, -0.145f, 0)], new Profile((0, 0.006f), (1, 0.006f)), null, 1, 6, 5);
        }
    }

    /// <summary>Builds a charm that somebody lost, lying on the ground.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Charm(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Transform3D lie = new(new Basis(Vector3.Up, 0.5f) * new Basis(Vector3.Right, (MathF.PI * -0.5f) + 0.22f), new Vector3(0, 0.035f, 0));
        Sheet coin = carpenter.Disc(sky.Toned(0.85f), bind, lie, 0.085f, 0.014f, 0.012f, 10);
        coin.Trim(brass, 0.014f, Edges.All);

        // A star with a tail, in pale enamel.
        Vector2[] star = [.. Enumerable.Range(0, 10).Select(corner => (Angle: MathF.PI * corner / 5, Reach: corner % 2 == 0 ? 0.044f : 0.018f)).Select(corner => new Vector2((MathF.Sin(corner.Angle) * corner.Reach) + 0.012f, 0.55f + (MathF.Cos(corner.Angle) * corner.Reach / 0.17f)))];
        coin.Area(cream with { Glow = 0.3f }, 0, star).Line(cream, 0, 0.007f, [new(-0.012f, 0.42f), new(-0.05f, 0.24f)], true, 0.8f).Line(cream, 0, 0.006f, [new(0.008f, 0.38f), new(-0.016f, 0.2f)], true, 0.8f);
        sculpt.Hoop(brass, bind, lie * new Vector3(0, 0, 0.006f), lie.Basis.Z, 0.086f, 0.009f, 1, 28, 7);
        sculpt.Hoop(brass, bind, lie * new Vector3(0, 0.105f, 0.004f), lie.Basis.Y.Lerp(lie.Basis.Z, 0.7f), 0.018f, 0.005f, 1, 14, 6);
        carpenter.Rope(madder, bind, [lie * new Vector3(0, 0.12f, 0.004f), new(-0.13f, 0.014f, -0.1f), new(-0.19f, 0.008f, -0.02f), new(-0.13f, 0.008f, 0.06f), new(-0.17f, 0.008f, 0.12f)], 0.006f, 18, 5);
    }

    /// <summary>Builds the clock of the platform without its hands.</summary>
    /// <param name="sculpt">What it is made of: part zero is the clock, part one the hand for the hours and part two the one for the minutes, both of which point upward from the origin and face along Z.</param>
    public void Clock(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Vector3 middle = Dial;

        // A post like a stalk, that leans a little and hopes nobody has noticed.
        Vector3 Post(float y)
            => new((0.028f * MathF.Sin(y * 1.35f)) - (0.01f * y * MathF.Sin(1.35f * 2.6f)), y, 0);
        finish.Weather(carpenter.Block(stone, bind, new Vector3(0, 0.03f, 0), new Vector3(0.24f, 0.07f, 0.24f), 0.03f), 0.4f, 0.3f, 0.4f, 3);
        Limb stalk = new(
            (y, turn, ease) =>
            {
                float girth = new Profile((0.08f, 0.16f), (0.2f, 0.15f), (0.26f, 0.115f), (0.34f, 0.12f), (0.42f, 0.085f), (0.9f, 0.068f), (1.2f, 0.066f), (1.24f, 0.092f), (1.3f, 0.092f), (1.34f, 0.064f), (2.1f, 0.054f), (2.18f, 0.085f), (2.26f, 0.06f), (2.4f, 0.075f))[y];
                float flute = y is > 0.42f and < 2.1f ? 0.006f * MathF.Cos(turn * MathF.Tau * 8) : 0;
                return Post(y) + new Vector3(MathF.Sin(turn * MathF.Tau) * (girth + flute + ease), 0, MathF.Cos(turn * MathF.Tau) * (girth + flute + ease));
            },
            (_, _) => bind);
        float[] rows = [0.08f, 0.2f, 0.26f, 0.34f, 0.42f, 0.65f, 0.9f, 1.2f, 1.24f, 1.3f, 1.34f, 1.6f, 1.85f, 2.1f, 2.18f, 2.26f, 2.4f];
        Sheet post = sculpt.Wrap(new Shell(stalk, 0.08f, 2.4f, rows.Length - 1, 16, leaf) { Rows = share => (rows[(int)MathF.Round(share * (rows.Length - 1))] - 0.08f) / 2.32f });
        post.Light((_, y, turn) => (0.3f * MathF.Cos(turn * MathF.Tau * 8)) + (0.35f * Bell((turn - 0.1f) / 0.06f)) - (0.3f * Bell((MathF.Abs(turn) - 0.5f) / 0.12f)) - (0.4f * Bell((y - 0.4f) / 0.03f)));
        post.Band(brass, 1.235f, 1.305f).Band(brass, 2.15f, 2.21f);
        finish.Patches(post, new Paint(new Color(0.6f, 0.4f, 0.3f)), (_, _) => 0.2f, 0.12f, 5, 0.004f);

        // Two scrolls carry the case, and a little bell hangs in one of them.
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 root = Post(2.05f);
            sculpt.Horn(leaf, bind, [root, root + new Vector3(side * 0.16f, 0.1f, 0), root + new Vector3(side * 0.28f, 0.28f, 0), root + new Vector3(side * 0.24f, 0.4f, 0)], new Profile((0, 0.026f), (0.7f, 0.02f), (1, 0.016f)), Vector3.Back, 1, 14, 7).Light((_, _, turn) => 0.35f * MathF.Cos(turn * MathF.Tau));
            sculpt.Horn(leaf, bind, [root + new Vector3(side * 0.17f, 0.11f, 0), root + new Vector3(side * 0.27f, 0.06f, 0), root + new Vector3(side * 0.27f, -0.04f, 0), root + new Vector3(side * 0.19f, -0.04f, 0), root + new Vector3(side * 0.2f, 0.02f, 0)], new Profile((0, 0.017f), (1, 0.009f)), Vector3.Back, 1, 16, 6);
        }

        Vector3 bell = Post(2.05f) + new Vector3(0.235f, -0.05f, 0);
        carpenter.Lathed(brass, bind, bell - new Vector3(0, 0.12f, 0), bell, new Profile((0, 0.052f), (0.15f, 0.044f), (0.6f, 0.032f), (1, 0.008f)), null, 1, 12).Light((_, _, turn) => 0.5f * Bell((turn - 0.1f) / 0.06f));

        // The case is round, with a dial on either side.
        Vector3 deep = new(0, 0, DialDepth);
        Sheet case_ = carpenter.Lathed(leaf, bind, middle - deep, middle + deep, new Profile((0, 0.4f), (0.04f, 0.43f), (0.14f, 0.43f), (0.2f, 0.395f), (0.5f, 0.405f), (0.8f, 0.395f), (0.86f, 0.43f), (0.96f, 0.43f), (1, 0.4f)), Vector3.Up, 1, 36);
        case_.Light((_, along, turn) => (0.45f * MathF.Cos(turn * MathF.Tau)) - (0.4f * (Bell((along - 0.17f) / 0.02f) + Bell((along - 0.83f) / 0.02f)))).Band(brass, 0.03f, 0.15f).Band(brass, 0.85f, 0.97f);

        foreach (int side in new[] { -1, 1 })
        {
            Transform3D place = new(new Basis(Vector3.Up, side > 0 ? 0 : MathF.PI), middle + new Vector3(0, 0, side * (DialDepth - 0.004f)));
            Face(carpenter.Disc(cream with { Glow = 0.4f }, bind, place, 0.385f, 0.006f, 0.012f, 12), side > 0);
        }

        // A roof of its own with a bird on it, for it stands in all weathers.
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 ridge = middle + new Vector3(0, 0.59f, 0);
            Vector3 eave = middle + new Vector3(side * 0.44f, 0.27f, 0);
            Sheet slope = carpenter.Beam(new Paint(new Color(0.4f, 0.43f, 0.57f)), bind, ridge + new Vector3(side * -0.02f, 0.008f, 0), eave, 0.21f, 0.017f, new Vector3(side * 0.5f, 1, 0), 0.008f);
            finish.Shingles(slope, 0.085f, 15, [new Paint(new Color(0.34f, 0.39f, 0.53f)), new Paint(new Color(0.48f, 0.45f, 0.58f))], 0.7f, true);
        }

        carpenter.Stick(brass, bind, middle + new Vector3(0, 0.605f, -0.22f), middle + new Vector3(0, 0.605f, 0.22f), 0.024f, null, 8);
        Vector3 perch = middle + new Vector3(0, 0.65f, 0.03f);
        sculpt.Ball(sky, bind, perch + new Vector3(0, 0.035f, 0), new Vector3(0.042f, 0.045f, 0.06f), new Basis(Vector3.Right, -0.35f), 12).Cover(cream, (_, along, turn) => (0.45f - along) * 0.1f * (MathF.Abs(turn) < 0.5f ? 1 : 0), 0.01f);
        sculpt.Ball(sky.Lit(0.1f), bind, perch + new Vector3(0, 0.088f, 0.034f), Vector3.One * 0.032f, null, 10);
        sculpt.Horn(brass, bind, [perch + new Vector3(0, 0.088f, 0.06f), perch + new Vector3(0, 0.084f, 0.088f)], new Profile((0, 0.01f), (1, 0.001f)), Vector3.Up, 1, 2, 6);
        sculpt.Horn(sky.Lit(-0.25f), bind, [perch + new Vector3(0, 0.03f, -0.04f), perch + new Vector3(0, 0.045f, -0.12f)], new Profile((0, 0.022f), (1, 0.016f)), Vector3.Up, 0.35f, 3, 7);

        Hand(carpenter, Bind.To(1), 0.21f, 0.026f);
        Hand(carpenter, Bind.To(2), 0.325f, 0.018f);
    }

    // Roofs and masts by the water in pearl and pale wood, with a track that comes to them and goes on.
    private void Inlay(Sheet wood)
    {
        // Distances on the sheet are doubled with its fineness, so that everything is given in shares of the front.
        Vector2 At(float x, float y)
            => new(x * 0.15f, 0.058f + (y * 0.095f));
        Paint night = new(new Color(0.24f, 0.27f, 0.4f), 0.4f);
        float anchor = 0.5f;
        List<Vector2> field = [.. Enumerable.Range(0, 24).Select(step => MathF.Tau * step / 24).Select(angle => At(MathF.CopySign(MathF.Pow(MathF.Abs(MathF.Cos(angle)), 0.55f), MathF.Cos(angle)) * 0.86f, 0.5f + (MathF.CopySign(MathF.Pow(MathF.Abs(MathF.Sin(angle)), 0.55f), MathF.Sin(angle)) * 0.42f)))];

        foreach (float turn in new[] { anchor, 0 })
        {
            wood.Area(brass, turn, [.. field.Select(point => new Vector2(point.X * 1.035f, 0.1055f + ((point.Y - 0.1055f) * 1.07f)))]).Area(night, turn, field);

            foreach ((float x, float wide, float tall, bool isPale) in new[] { (-0.62f, 0.09f, 0.2f, true), (-0.45f, 0.08f, 0.31f, false), (-0.27f, 0.1f, 0.24f, true), (-0.08f, 0.07f, 0.4f, false), (0.1f, 0.1f, 0.22f, true), (0.28f, 0.08f, 0.32f, false), (0.44f, 0.08f, 0.19f, true) })
            {
                wood.Area(isPale ? maple : pearl, turn, [At(x - wide, 0.34f), At(x - wide, 0.34f + tall - 0.09f), At(x, 0.34f + tall), At(x + wide, 0.34f + tall - 0.09f), At(x + wide, 0.34f)]).Area(spark with { Glow = 0.5f }, turn, [At(x - 0.02f, 0.39f), At(x - 0.02f, 0.46f), At(x + 0.02f, 0.46f), At(x + 0.02f, 0.39f)]);
            }

            wood.Line(maple, turn, 0.0036f, [At(-0.86f, 0.3f), At(0.86f, 0.3f)], false);

            for (int wave = 0; wave < 3; wave++)
            {
                float y = 0.235f - (wave * 0.05f);
                wood.Line(pearl.Toned(0.9f - (wave * 0.15f)), turn, 0.0022f, [.. Enumerable.Range(0, 15).Select(step => At((step - 7) / 7f * (0.72f - (wave * 0.12f)), y + (0.012f * MathF.Sin((step * 1.9f) + wave))))]);
            }

            // The moon and five stars.
            wood.Cover(pearl, (across, y, _) => 0.0072f - new Vector2(across - (0.62f * 0.15f), y - 0.133f).Length(), 0, turn);

            foreach ((float x, float y) in new[] { (-0.7f, 0.76f), (-0.3f, 0.82f), (0.12f, 0.78f), (0.34f, 0.84f), (0.72f, 0.6f) })
            {
                wood.Area(maple, turn, [At(x, y + 0.045f), At(x + 0.009f, y + 0.009f), At(x + 0.03f, y), At(x + 0.009f, y - 0.009f), At(x, y - 0.045f), At(x - 0.009f, y - 0.009f), At(x - 0.03f, y), At(x - 0.009f, y + 0.009f)]);
            }
        }
    }

    // The lid is a shallow vault, laid out from its rim to its crown, with velvet inside.
    private void Lid(Carpenter carpenter, Bind bind, Section outline)
    {
        Profile rise = new((0, 0), (0.05f, 0.014f), (0.12f, 0.02f), (0.2f, 0.03f), (0.45f, 0.045f), (0.75f, 0.054f), (1, 0.056f));
        Profile reach = new((0, 1.03f), (0.05f, 1.03f), (0.12f, 0.985f), (0.2f, 0.95f), (0.45f, 0.62f), (0.75f, 0.28f), (1, 0.004f));
        float[] rows = [0, 0.05f, 0.12f, 0.2f, 0.32f, 0.45f, 0.6f, 0.75f, 0.9f, 1];
        Limb vault = new(
            (along, turn, ease) =>
            {
                Vector2 at = outline.At(turn, ease * (1 - along)) * reach[along];
                return new Vector3(at.X, 0.0045f + rise[along] + (ease * along), 0.128f - at.Y);
            },
            (_, _) => bind);
        Sheet lid = carpenter.Sculpt.Wrap(new Shell(vault, 0, 1, rows.Length - 1, outline.Count, cherry) { Columns = outline.Column, Rows = share => rows[(int)MathF.Round(share * (rows.Length - 1))], Thickness = 0.01f, Lining = velvet, Fineness = 2.2f });
        lid.Light((across, along, turn) => (0.16f * finish.Drift(across * 26, along * 9)) + (0.3f * Bell((along - 0.22f) / 0.04f) * (0.6f + (0.4f * MathF.Cos((turn - 0.5f) * MathF.Tau)))) - (0.45f * Bell((along - 0.115f) / 0.02f))).Band(brass, 0.045f, 0.075f);

        // On its crown a rose of the winds, whose needle points nowhere in particular.
        Vector3 crown = new(0, 0.0045f + 0.0555f, 0.128f);
        Sheet rose = carpenter.Disc(new Paint(new Color(0.24f, 0.27f, 0.4f), 0.4f), bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), crown - new Vector3(0, 0.0012f, 0)), 0.062f, 0.004f, 0.0035f, 12);
        rose.Trim(brass, 0.005f, Edges.All);

        for (int point = 0; point < 8; point++)
        {
            float angle = (MathF.PI * point / 4) + 0.12f;
            float length = point % 2 == 0 ? 0.049f : 0.031f;
            Vector2 In(float along, float aside)
                => new((MathF.Sin(angle) * along) + (MathF.Cos(angle) * aside), 0.5f + (((MathF.Cos(angle) * along) - (MathF.Sin(angle) * aside)) / 0.124f));
            rose.Area(point % 2 == 0 ? pearl : maple, 0, [In(0, 0), In(length * 0.26f, 0.0072f), In(length, 0)]).Area((point % 2 == 0 ? pearl : maple).Toned(0.72f), 0, [In(0, 0), In(length * 0.26f, -0.0072f), In(length, 0)]);
        }

        // The catch, and two hinges.
        carpenter.Block(brass, bind, new Vector3(0, 0.002f, 0.261f), new Vector3(0.016f, 0.016f, 0.003f), 0.002f).Light((_, along, _) => 0.7f * Bell((along - 0.5f) / 0.2f));

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Stick(brass, bind, new Vector3((side * 0.1f) - 0.018f, 0, -0.004f), new Vector3((side * 0.1f) + 0.018f, 0, -0.004f), 0.005f, null, 8);
        }
    }

    // A small figure in a long coat that holds up a light, a little worn at the shoulders.
    private void Dancer(Carpenter carpenter, Bind bind)
    {
        Sculpt sculpt = carpenter.Sculpt;
        Paint ivory = new(new Color(0.97f, 0.9f, 0.76f), 0.3f);
        Sheet coat = carpenter.Lathed(madder, bind, Vector3.Zero, new Vector3(0, 0.086f, 0), new Profile((0, 0.034f), (0.06f, 0.0355f), (0.3f, 0.026f), (0.6f, 0.0145f), (0.72f, 0.0135f), (0.88f, 0.0165f), (0.96f, 0.013f), (1, 0.006f)), null, 1, 20);
        coat.Light((_, along, turn) => (0.45f * MathF.Sin(turn * MathF.Tau * 7) * (1 - along)) + (0.3f * Bell((turn - 0.12f) / 0.08f)) - (0.3f * Bell((along - 0.62f) / 0.06f))).Band(brass, 0, 0.05f).Band(brass, 0.6f, 0.65f).Line(brass, 0, 0.0022f, [new(0, 0.05f), new(0, 0.95f)], false);
        sculpt.Ball(ivory, bind, new Vector3(0, 0.099f, 0.001f), new Vector3(0.0125f, 0.0145f, 0.013f), new Basis(Vector3.Right, -0.25f), 12);

        // A hat with a wide brim.
        carpenter.Lathed(walnut, bind, new Vector3(0, 0.104f, -0.001f), new Vector3(-0.002f, 0.124f, -0.005f), new Profile((0, 0.022f), (0.1f, 0.0215f), (0.18f, 0.0125f), (0.7f, 0.0115f), (1, 0.006f)), null, 1, 16).Band(brass, 0.2f, 0.36f);
        sculpt.Horn(madder, bind, [new(0.012f, 0.077f, 0), new(0.027f, 0.088f, 0.008f), new(0.032f, 0.11f, 0.012f)], new Profile((0, 0.0062f), (1, 0.0044f)), Vector3.Back, 1, 7, 8);
        sculpt.Ball(ivory, bind, new Vector3(0.0325f, 0.114f, 0.0125f), Vector3.One * 0.0052f, null, 7);
        sculpt.Horn(madder, bind, [new(-0.012f, 0.077f, 0), new(-0.026f, 0.066f, 0.004f), new(-0.031f, 0.05f, 0.012f)], new Profile((0, 0.0062f), (1, 0.0044f)), Vector3.Back, 1, 7, 8);
        sculpt.Ball(ivory, bind, new Vector3(-0.0315f, 0.047f, 0.0135f), Vector3.One * 0.0052f, null, 7);
        sculpt.Ball(spark, bind, new Vector3(0.033f, 0.1265f, 0.013f), Vector3.One * 0.0088f, null, 10);
        carpenter.Lathed(brass, bind, new Vector3(0, -0.006f, 0), new Vector3(0, 0.001f, 0), new Profile((0, 0.02f), (1, 0.02f)), null, 1, 14);
    }

    private void Claw(Carpenter carpenter, Bind bind, float angle, float share, Paint paint, bool isNew)
    {
        Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
        Vector3[] full = [(way * 0.17f) + new Vector3(0, 0.07f, 0), (way * 0.265f) + new Vector3(0, 0.2f, 0), (way * 0.285f) + new Vector3(0, 0.36f, 0), (way * 0.235f) + new Vector3(0, 0.52f, 0), (way * 0.12f) + new Vector3(0, 0.605f, 0)];
        int kept = Math.Max((int)MathF.Ceiling(full.Length * share), 2);
        Vector3[] line = [.. full.Take(kept)];
        Vector3 aside = way.Cross(Vector3.Up);
        Sheet claw = carpenter.Sculpt.Horn(paint, bind, line, new Profile((0, 0.034f), (0.5f, 0.026f), (0.93f, 0.02f), (1, share < 1 ? 0.012f : 0.018f)), aside, 0.6f, 9, 7);
        claw.Light((_, along, turn) => (0.45f * MathF.Cos(turn * MathF.Tau)) + (0.15f * MathF.Sin(along * 21)) - (share < 1 ? 0.7f * Bell((1 - along) / 0.1f) : 0));

        if (isNew)
        {
            foreach (int at in new[] { 1, 2, 3 })
            {
                Vector3 out_ = (line[at] - Heart).Normalized();
                carpenter.Knob(brass, bind, line[at] + (out_ * 0.026f), Vector3.One * 0.017f);
            }
        }
    }

    // Light in thick glass: a window high on one side, its reflection low on the other.
    private void Shine(Sheet globe)
        => globe.Light((_, along, turn) => (1.1f * Bell(new Vector2((turn - 0.07f) * 7, (along - 0.78f) * 8).Length() / 0.8f)) + (0.5f * Bell(new Vector2((turn + 0.13f) * 5, (along - 0.24f) * 8).Length() / 0.9f)) - (0.5f * Bell((along - 0.02f) / 0.2f)) - (0.3f * Bell((along - 0.55f) / 0.2f)) + (0.12f * finish.Drift(turn * 9, along * 5)));

    private void Face(Sheet dial, bool isFront)
    {
        float size = 0.77f;
        Vector2 In(float angle, float reach, float aside = 0)
            => new((MathF.Sin(angle) * reach) + (MathF.Cos(angle) * aside), 0.5f + (((MathF.Cos(angle) * reach) - (MathF.Sin(angle) * aside)) / size));
        finish.Weather(dial, 0.12f, 0, 1, isFront ? 4 : 9).Light((_, along, turn) => -0.4f * Bell(dial.Inside(turn, along, Edges.All) / 0.035f));
        dial.Cover(ink, (across, along, _) => 0.003f - MathF.Abs(new Vector2(across, (along - 0.5f) * size).Length() - 0.352f)).Cover(ink, (across, along, _) => 0.002f - MathF.Abs(new Vector2(across, (along - 0.5f) * size).Length() - 0.24f));

        // A sun in the middle, whose rays are not all of the same length.
        for (int ray = 0; ray < 12; ray++)
        {
            float angle = (MathF.Tau * ray / 12) + 0.13f;
            dial.Area(ray % 2 == 0 ? new Paint(new Color(0.93f, 0.68f, 0.33f)) : madder.Lit(0.25f), 0, [In(angle, 0.05f, -0.018f), In(angle, 0.128f + (0.03f * finish.Roll(ray))), In(angle, 0.05f, 0.018f)]);
        }

        dial.Cover(new Paint(new Color(0.95f, 0.73f, 0.38f)), (across, along, _) => 0.062f - new Vector2(across, (along - 0.5f) * size).Length()).Cover(cream, (across, along, _) => 0.046f - new Vector2(across, (along - 0.5f) * size).Length());

        for (int mark = 0; mark < 60; mark++)
        {
            if (mark % 5 != 0)
            {
                dial.Line(ink, 0, 0.004f, [In(MathF.Tau * mark / 60, 0.332f), In(MathF.Tau * mark / 60, 0.345f)], false);
            }
        }

        // Its painter ran out of room and fitted thirteen strokes in, one of them in red.
        for (int hour = 0; hour < 12; hour++)
        {
            float angle = MathF.Tau * hour / 12;
            bool isGreat = hour % 3 == 0;
            dial.Line(ink, 0, isGreat ? 0.026f : 0.015f, [In(angle, 0.262f), In(angle, 0.328f)], false, isGreat ? 0 : 0.3f);

            if (isGreat)
            {
                dial.Cover(brass, (across, along, _) => 0.012f - new Vector2(across - In(angle, 0.295f).X, (along - In(angle, 0.295f).Y) * size).Length());
            }
        }

        dial.Line(madder, 0, 0.013f, [In(MathF.Tau * 0.96f, 0.266f), In(MathF.Tau * 0.96f, 0.324f)], false, 0.3f);
        dial.Cover(ink, (across, along, _) => 0.011f - new Vector2(across, (along - 0.5f) * size).Length());
    }

    private void Hand(Carpenter carpenter, Bind bind, float length, float half)
    {
        Sheet hand = carpenter.Panel(ink, bind, new Transform3D(Basis.Identity, new Vector3(0, length * -0.22f, 0)), length * 1.22f, along => half * new Profile((0, 0.7f), (0.1f, 0.9f), (0.18f, 0.42f), (0.6f, 0.36f), (0.72f, 1), (0.8f, 0.9f), (1, 0.06f))[along], 0.008f, 14, 2);
        finish.Rimmed(hand, 0.006f, 0.6f);
        carpenter.Lathed(brass, bind, new Vector3(0, 0, -0.004f), new Vector3(0, 0, 0.018f), new Profile((0, 0.028f), (0.6f, 0.026f), (1, 0.012f)), Vector3.Up, 1, 12);
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
