namespace Markwardt.LingeringSky;

/// <summary>Builds the small things of the story, those that are carried, struck, painted with, eaten or kept on a shelf.</summary>
internal sealed class Handyman
{
    private readonly Finisher finish = new();
    private readonly Paint timber = new(new Color(0.62f, 0.45f, 0.31f));
    private readonly Paint pale = new(new Color(0.84f, 0.68f, 0.47f));
    private readonly Paint dark = new(new Color(0.35f, 0.26f, 0.24f));
    private readonly Paint wicker = new(new Color(0.78f, 0.58f, 0.34f));
    private readonly Paint crust = new(new Color(0.82f, 0.54f, 0.27f));
    private readonly Paint crumb = new(new Color(0.97f, 0.88f, 0.68f));
    private readonly Paint paper = new(new Color(0.9f, 0.82f, 0.65f));
    private readonly Paint cream = new(new Color(0.95f, 0.89f, 0.74f));
    private readonly Paint madder = new(new Color(0.77f, 0.35f, 0.3f));
    private readonly Paint ocher = new(new Color(0.93f, 0.7f, 0.34f));
    private readonly Paint sky = new(new Color(0.46f, 0.64f, 0.76f));
    private readonly Paint leaf = new(new Color(0.5f, 0.63f, 0.38f));
    private readonly Paint plum = new(new Color(0.52f, 0.36f, 0.52f));
    private readonly Paint heron = new(new Color(0.62f, 0.67f, 0.73f));
    private readonly Paint rope = new(new Color(0.8f, 0.67f, 0.47f));
    private readonly Paint iron = new(new Color(0.32f, 0.32f, 0.39f), 0.3f);
    private readonly Paint steel = new(new Color(0.72f, 0.75f, 0.8f), 0.5f);
    private readonly Paint brass = new(new Color(0.88f, 0.67f, 0.31f), 0.5f);
    private readonly Paint copper = new(new Color(0.78f, 0.47f, 0.31f), 0.45f);
    private readonly Paint slate = new(new Color(0.27f, 0.31f, 0.36f));
    private readonly Paint chalk = new(new Color(0.93f, 0.93f, 0.9f));
    private readonly Paint leather = new(new Color(0.6f, 0.38f, 0.25f), 0.15f);
    private readonly Paint straw = new(new Color(0.92f, 0.78f, 0.42f));
    private readonly Paint cork = new(new Color(0.8f, 0.58f, 0.38f));
    private readonly Paint reed = new(new Color(0.6f, 0.66f, 0.37f));
    private readonly Paint husk = new(new Color(0.83f, 0.74f, 0.47f));
    private readonly Paint shine = new(new Color(1, 0.84f, 0.5f), 0, 1);

    /// <summary>Where the drop of water hangs, as seen from the foot of the post on which its oar leans.</summary>
    public Vector3 DropPlace { get; } = new(0.517f, 1.915f, 0.035f);

    /// <summary>How high above the ground reeds are cut.</summary>
    public float CutHeight { get; } = 0.36f;

    /// <summary>Where the hook on the post is that a float hangs from.</summary>
    public Vector3 FloatHook { get; } = new(0, 1.9f, 0.245f);

    /// <summary>Where a door is hinged, as seen from the middle of its threshold.</summary>
    public Vector3 DoorHinge { get; } = new(-0.5f, 0, 0);

    /// <summary>Builds a basket of warm bread.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Basket(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Profile girth = new((0, 0.19f), (0.1f, 0.21f), (0.6f, 0.26f), (1, 0.28f));
        Limb round = new((along, turn, ease) => new Vector3(MathF.Sin(turn * MathF.Tau) * ((girth[along] * 1.14f) + ease), along * 0.19f, MathF.Cos(turn * MathF.Tau) * ((girth[along] * 0.86f) + ease)), (_, _) => bind);
        Sheet weave = sculpt.Wrap(new Shell(round, 0, 1, 5, 24, wicker) { Thickness = 0.018f, Lining = wicker.Lit(-0.4f) });
        weave.Light((_, along, turn) =>
        {
            float row = along * 7;
            float post = turn * 34;
            bool isOver = ((int)MathF.Floor(row) + (int)MathF.Floor(post + 40)) % 2 == 0;
            float x = Mathf.PosMod(post, 1) - 0.5f;
            float y = Mathf.PosMod(row, 1) - 0.5f;
            return (isOver ? 0.4f - (2.6f * x * x) : -0.3f - (0.5f * x * x)) - (2.6f * y * y) + 0.15f;
        });
        Vector3[] rim = [.. Enumerable.Range(0, 24).Select(index => round.At(1, index / 24f, -0.008f))];
        carpenter.Sweep(wicker.Lit(0.15f), bind, rim, Section.Loaf(0.022f, 0.02f, 2, 6), Vector3.Up, true).Light((across, along, _) => 0.35f * MathF.Sin((along * 160) + (across * 40)));
        carpenter.Lathed(wicker.Lit(-0.3f), bind, new Vector3(0, 0.004f, 0), new Vector3(0, 0.03f, 0), new Profile((0, 0.17f), (1, 0.18f)), null, 1, 12);
        Vector3[] handle = [.. Enumerable.Range(0, 9).Select(index => MathF.PI * index / 8).Select(angle => new Vector3(0, 0.16f + (MathF.Sin(angle) * 0.27f), MathF.Cos(angle) * 0.24f))];
        sculpt.Horn(wicker, bind, handle, new Profile((0, 0.017f), (1, 0.017f)), Vector3.Right, 1, 16, 5).Light((across, along, _) => 0.4f * MathF.Sin((along * 120) + (across * 50)));

        // A checked cloth hangs over the rim, and the loaves lie on it.
        Limb cloth = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float corner = MathF.Pow(MathF.Abs(MathF.Cos(angle * 2)), 3);
                float reach = along < 0.6f ? along / 0.6f : 1 + (0.05f * MathF.Sin(angle * 7)) + ((along - 0.6f) * 0.14f);
                float height = along < 0.6f ? 0.12f + (0.09f * along / 0.6f) : 0.212f - ((along - 0.6f) * (0.14f + (0.2f * corner)));
                return new Vector3(MathF.Sin(angle) * ((reach * 0.312f) + ease), height + (ease * 0.5f), MathF.Cos(angle) * ((reach * 0.237f) + ease));
            },
            (_, _) => bind);
        Sheet checks = sculpt.Wrap(new Shell(cloth, 0.1f, 1, 4, 26, cream) { Thickness = 0.006f, Lining = cream.Lit(-0.2f) });
        checks.Cover(madder.Lit(0.3f), (_, _, turn) => Mathf.PosMod(turn * 20, 1) < 0.5f ? 1 : -1).Cover(madder, (_, along, turn) => Mathf.PosMod(along * 9, 1) < 0.5f && Mathf.PosMod(turn * 20, 1) < 0.5f ? 1 : -1).Cover(madder.Lit(0.3f), (_, along, turn) => Mathf.PosMod(along * 9, 1) < 0.5f && Mathf.PosMod(turn * 20, 1) >= 0.5f ? 1 : -1);
        finish.Cloth(checks, 0.3f, 3).Light((_, along, turn) => (0.2f * MathF.Sin(turn * MathF.Tau * 7)) - (0.4f * Bell((along - 0.6f) / 0.06f)));

        foreach ((Vector3 place, float turn, float size) in new[] { (new Vector3(-0.11f, 0.235f, 0.03f), 0.3f, 1f), (new Vector3(0.09f, 0.24f, -0.06f), -0.5f, 0.95f), (new Vector3(0.12f, 0.245f, 0.09f), 0.9f, 0.86f), (new Vector3(-0.03f, 0.3f, -0.02f), 1.5f, 0.9f) })
        {
            Bread(carpenter, bind, new Transform3D(new Basis(Vector3.Up, turn), place), size);
        }
    }

    /// <summary>Builds a loaf that is wrapped in paper with string around it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Loaf(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Bread(carpenter, bind, new Transform3D(Basis.Identity, new Vector3(0, 0.075f, 0)), 1.15f);
        Limb wrap = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float x = Mathf.Lerp(-0.135f, 0.075f, along);
                float reach = (along < 0.12f ? 0.62f : 1) + (0.05f * MathF.Sin((angle * 5) + (along * 9)));
                return new Vector3(x + (0.012f * MathF.Sin(angle * 6)), 0.078f - (MathF.Cos(angle) * ((0.075f * reach) + ease)), MathF.Sin(angle) * ((0.095f * reach) + ease));
            },
            (_, _) => bind);
        Sheet sheet = sculpt.Wrap(new Shell(wrap, 0, 1, 8, 18, paper) { IsClosedAtStart = true });
        finish.Cloth(sheet, 0.4f, 2).Light((across, along, _) => 0.2f * MathF.Sin((across * 70) + (along * 14)));
        sculpt.Hoop(rope, bind, new Vector3(-0.02f, 0.078f, 0), Vector3.Right, 0.094f, 0.006f, 1, 18, 5);
        Bow(carpenter, bind, new Vector3(-0.02f, 0.172f, 0), 0.05f, rope);
    }

    /// <summary>Builds a parcel tied with string.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Parcel(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet box = carpenter.Block(paper, bind, new Vector3(0, 0.14f, 0), new Vector3(0.24f, 0.14f, 0.18f), 0.02f);
        finish.Cloth(box, 0.3f, 5).Light((across, along, _) => 0.14f * MathF.Sin((across * 21) + (along * 9)));

        // A second one, smaller and blue, sits on top. The chandler never sends only one.
        finish.Cloth(carpenter.Block(sky.Toned(0.95f), bind, new Vector3(0.03f, 0.35f, -0.01f), new Vector3(0.15f, 0.07f, 0.12f), 0.014f, new Basis(Vector3.Up, 0.25f)), 0.3f, 7);

        foreach ((Vector3 middle, Vector3 half, float turn) in new[] { (new Vector3(0, 0.14f, 0), new Vector3(0.245f, 0.145f, 0.185f), 0f), (new Vector3(0.03f, 0.35f, -0.01f), new Vector3(0.154f, 0.074f, 0.124f), 0.25f) })
        {
            Basis basis = new(Vector3.Up, turn);
            Section string_ = Section.Loaf(0.007f, 0.006f, 2, 5);
            carpenter.Sweep(rope, bind, [.. new Vector3[] { new(half.X, half.Y, 0), new(half.X, -half.Y, 0), new(-half.X, -half.Y, 0), new(-half.X, half.Y, 0) }.Select(point => middle + (basis * point))], string_, basis.Z, true);
            carpenter.Sweep(rope, bind, [.. new Vector3[] { new(0.02f, half.Y, half.Z), new(0.02f, -half.Y, half.Z), new(0.02f, -half.Y, -half.Z), new(0.02f, half.Y, -half.Z) }.Select(point => middle + (basis * point))], string_, basis.X, true);
        }

        Bow(carpenter, bind, new Vector3(0.03f, 0.43f, -0.01f), 0.07f, rope);
        Sheet label = carpenter.Panel(cream.Lit(0.2f), bind, new Transform3D(new Basis(Vector3.Up, 0.06f), new Vector3(-0.1f, 0.1f, 0.182f)), 0.09f, _ => 0.07f, 0.002f);
        label.Line(dark, 0, 0.005f, [new(-0.05f, 0.7f), new(-0.02f, 0.76f), new(0.01f, 0.66f), new(0.05f, 0.74f)]).Line(dark, 0, 0.004f, [new(-0.05f, 0.4f), new(0.03f, 0.44f)]).Stud(madder, 0, new(0.045f, 0.25f), 0.012f);
    }

    /// <summary>Builds a tray with food for the fair.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Tray(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        finish.Boards(carpenter.Block(timber, bind, new Vector3(0, 0.012f, 0), new Vector3(0.31f, 0.012f, 0.2f), 0.006f), 0.1f, false, 0.6f, 0.005f, 9);
        carpenter.Sweep(timber.Lit(0.15f), bind, [new(0.31f, 0.03f, 0.2f), new(0.31f, 0.03f, -0.2f), new(-0.31f, 0.03f, -0.2f), new(-0.31f, 0.03f, 0.2f)], Section.Box(0.011f, 0.026f, 0.005f), Vector3.Up, true);

        foreach (int side in new[] { -1, 1 })
        {
            sculpt.Horn(brass, bind, [new(side * 0.315f, 0.045f, 0.07f), new(side * 0.36f, 0.065f, 0.045f), new(side * 0.36f, 0.065f, -0.045f), new(side * 0.315f, 0.045f, -0.07f)], new Profile((0, 0.009f), (1, 0.009f)), Vector3.Up, 1, 12, 6);
        }

        // Buns in rows, a pie with a slice cut from it and a pot of jam.
        for (int bun = 0; bun < 6; bun++)
        {
            Vector3 place = new(-0.225f + (bun % 3 * 0.105f), 0.055f, bun < 3 ? 0.1f : -0.01f);
            sculpt.Ball(crust.Lit(0.1f * (bun % 2)), bind, place, new Vector3(0.05f, 0.04f, 0.05f), null, 10).Light((_, along, _) => 0.5f * Bell((along - 0.9f) / 0.1f)).Cover(cream, (across, along, turn) => (along - 0.84f + (0.03f * MathF.Sin(turn * MathF.Tau * 3))) * 0.1f, 0.003f);
        }

        Sheet pie = carpenter.Lathed(crust, bind, new Vector3(0.17f, 0.024f, 0.01f), new Vector3(0.17f, 0.085f, 0.01f), new Profile((0, 0.085f), (0.55f, 0.115f), (0.7f, 0.12f), (0.85f, 0.108f), (1, 0.085f)), null, 1, 20);
        pie.Light((across, along, turn) => (along is > 0.55f and < 0.88f ? 0.4f * MathF.Sin(turn * MathF.Tau * 20) : 0) + (0.1f * MathF.Sin(across * 90)));
        carpenter.Disc(plum.Toned(0.9f), bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0.17f, 0.082f, 0.01f)), 0.092f, 0.004f, 0.012f).Cover(crust.Lit(0.2f), (across, along, _) => 0.009f - MathF.Min(MathF.Abs(Mathf.PosMod(across + ((along - 0.5f) * 0.18f), 0.045f) - 0.0225f), MathF.Abs(Mathf.PosMod(across - ((along - 0.5f) * 0.18f), 0.045f) - 0.0225f)));
        carpenter.Lathed(madder, bind, new Vector3(-0.2f, 0.024f, -0.125f), new Vector3(-0.2f, 0.1f, -0.125f), new Profile((0, 0.032f), (0.2f, 0.042f), (0.8f, 0.042f), (1, 0.034f)), null, 1, 10).Light((_, _, turn) => 0.6f * Bell((turn + 0.1f) / 0.05f));
        sculpt.Ball(cream, bind, new Vector3(-0.2f, 0.103f, -0.125f), new Vector3(0.045f, 0.018f, 0.045f), null, 12).Cover(madder, (_, _, turn) => Mathf.PosMod(turn * 8, 1) < 0.4f ? 1 : -1);

        foreach (int cup in new[] { 0, 1, 2 })
        {
            Vector3 foot = new(-0.07f + (cup * 0.085f), 0.024f, -0.13f);
            carpenter.Lathed(cup == 1 ? sky : ocher, bind, foot, foot + new Vector3(0, 0.06f, 0), new Profile((0, 0.02f), (0.2f, 0.026f), (1, 0.034f)), null, 1, 8).Band(cream, 0.7f, 0.85f);
        }
    }

    /// <summary>Builds a reed knife, whose blade is bent like the moon. It lies on its side, pointing along Z.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Knife(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Vector3[] way = [.. Enumerable.Range(0, 9).Select(step => step / 8f).Select(share => new Vector3((0.23f * MathF.Sin(share * 2.5f)) - (0.02f * share), 0, 0.02f + (0.47f * share) - (0.14f * share * share)))];
        Sheet blade = sculpt.Horn(steel, bind, way, new Profile((0, 0.028f), (0.25f, 0.045f), (0.7f, 0.042f), (0.92f, 0.022f), (1, 0.002f)), Vector3.Up, 0.18f, 22, 8);
        blade.Light((_, along, turn) => (0.55f * Bell((turn - 0.22f) / 0.05f)) - (0.4f * Bell((turn - 0.08f) / 0.07f)) + (0.2f * MathF.Sin(along * 17)));
        finish.Timber(carpenter.Lathed(timber, bind, new Vector3(-0.015f, 0, -0.3f), new Vector3(0, 0, 0.02f), new Profile((0, 0.022f), (0.08f, 0.03f), (0.3f, 0.024f), (0.6f, 0.028f), (0.9f, 0.022f), (1, 0.026f)), Vector3.Up, 1, 8), 0.4f, 3).Band(madder, 0.44f, 0.6f).Band(brass, 0.92f, 1);
        carpenter.Rope(rope, bind, [new(-0.015f, 0, -0.29f), new(-0.06f, 0.005f, -0.36f), new(-0.02f, 0.01f, -0.42f), new(0.03f, 0.005f, -0.36f), new(-0.01f, 0, -0.29f)], 0.007f, 14, 5);
    }

    /// <summary>Builds a punt pole with an iron shoe. It lies on its side, pointing along Z.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Pole(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet shaft = carpenter.Lathed(pale, bind, new Vector3(0, 0, -1.15f), new Vector3(0, 0, 1.05f), new Profile((0, 0.02f), (0.02f, 0.03f), (0.5f, 0.032f), (0.98f, 0.03f), (1, 0.03f)), Vector3.Up, 1, 7);
        finish.Timber(shaft, 0.5f, 6).Band(madder, 0.1f, 0.16f).Band(cream, 0.17f, 0.19f).Band(madder, 0.2f, 0.22f).Band(rope, 0.48f, 0.58f).Light((across, along, _) => along is > 0.48f and < 0.58f ? 0.4f * MathF.Sin((along * 420) + (across * 40)) : 0);
        carpenter.Lathed(iron, bind, new Vector3(0, 0, 1), new Vector3(0, 0, 1.24f), new Profile((0, 0.036f), (0.5f, 0.034f), (0.8f, 0.016f), (1, 0.003f)), Vector3.Up, 1, 8);

        foreach (int side in new[] { -1, 1 })
        {
            sculpt.Horn(iron, bind, [new(0, 0, 1.08f), new(side * 0.06f, 0, 1.12f), new(side * 0.085f, 0, 1.22f)], new Profile((0, 0.018f), (1, 0.004f)), Vector3.Up, 1, 7, 6);
        }
    }

    /// <summary>Builds a boat mallet. It lies on its side, with its head along Z.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Mallet(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        finish.Timber(carpenter.Lathed(pale, bind, new Vector3(0, 0, -0.52f), new Vector3(0, 0, 0.36f), new Profile((0, 0.024f), (0.03f, 0.032f), (0.3f, 0.022f), (0.8f, 0.026f), (1, 0.026f)), Vector3.Up, 1, 7), 0.5f, 2).Band(leather, 0.08f, 0.3f);
        Sheet head = carpenter.Lathed(timber, bind, new Vector3(-0.2f, 0, 0.34f), new Vector3(0.2f, 0, 0.34f), new Profile((0, 0.09f), (0.04f, 0.105f), (0.3f, 0.095f), (0.5f, 0.092f), (0.7f, 0.095f), (0.96f, 0.105f), (1, 0.09f)), Vector3.Up, 1, 12);
        finish.Timber(head, 0.5f, 7).Band(iron, 0.12f, 0.2f).Band(iron, 0.8f, 0.88f);
    }

    /// <summary>Builds a barrel that stands on its end. Its lid lies a little below its rim.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Barrel(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Profile girth = new((0, 0.31f), (0.27f, 0.37f), (0.5f, 0.385f), (0.73f, 0.37f), (1, 0.32f));
        float tall = 0.95f;
        Sheet staves = carpenter.Lathed(timber, bind, Vector3.Zero, new Vector3(0, tall - 0.05f, 0), new Profile((0, 0.31f), (0.28f, 0.37f), (0.53f, 0.385f), (0.77f, 0.366f), (1, 0.325f)), null, 1, 20, 0.14f);
        finish.Timber(staves, 0.45f, 9).Light((_, along, turn) => (0.18f * MathF.Sin(MathF.Floor(turn * 16) * 2.4f)) - (0.55f * Bell((Mathf.PosMod(turn * 16, 1) - 0.5f) / 0.09f)) - (0.25f * Bell(along / 0.12f)));
        carpenter.Sweep(timber.Lit(0.1f), bind, Ring(0.306f, tall - 0.028f), Section.Loaf(0.02f, 0.03f, 2, 6), Vector3.Up, true);

        foreach (float at in new[] { 0.12f, 0.31f, 0.69f, 0.88f })
        {
            carpenter.Lathed(iron, bind, new Vector3(0, (at * tall) - 0.03f, 0), new Vector3(0, (at * tall) + 0.03f, 0), new Profile((0, girth[at - 0.03f] + 0.004f), (0.15f, girth[at - 0.02f] + 0.011f), (0.85f, girth[at + 0.02f] + 0.011f), (1, girth[at + 0.03f] + 0.004f)), null, 1, 20, 1).Light((_, _, turn) => 0.35f * Bell((turn - 0.1f) / 0.08f));
        }

        // The lid is of five boards, each of a shade of its own.
        Sheet lid = carpenter.Disc(pale, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), new Vector3(0, tall - 0.045f, 0)), 0.302f, 0, 0, 12);
        finish.Timber(lid, 0.3f, 3).Light((across, _, _) => (0.22f * MathF.Sin(MathF.Floor((across + 0.3f) / 0.12f) * 2.6f)) - (0.8f * Bell((0.06f - MathF.Abs(Mathf.PosMod(across + 0.3f, 0.12f) - 0.06f)) / 0.006f)));
    }

    /// <summary>Builds the spinning top. It stands on its point.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Top(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet body = carpenter.Lathed(madder, bind, Vector3.Zero, new Vector3(0, 0.2f, 0), new Profile((0, 0.006f), (0.1f, 0.024f), (0.4f, 0.095f), (0.58f, 0.125f), (0.72f, 0.12f), (0.88f, 0.07f), (1, 0.022f)), null, 1, 22, 0.07f);
        body.Band(brass, 0, 0.12f).Band(cream, 0.48f, 0.54f).Band(sky, 0.54f, 0.64f).Band(cream, 0.64f, 0.68f).Band(ocher, 0.8f, 0.9f);
        body.Cover(cream, (_, along, turn) => along is > 0.54f and < 0.64f ? 0.3f - MathF.Abs(Mathf.PosMod(turn * 13, 1) - 0.5f) - (MathF.Abs(along - 0.59f) * 6) : -1);
        finish.Weather(finish.Patches(body, pale, (_, _) => 0.24f, 0.05f, 3, 0.002f), 0.2f).Light((_, along, turn) => (0.5f * Bell((turn - 0.1f) / 0.05f)) - (0.3f * Bell((along - 0.3f) / 0.15f)));
        finish.Timber(carpenter.Lathed(pale, bind, new Vector3(0, 0.195f, 0), new Vector3(0, 0.29f, 0), new Profile((0, 0.02f), (0.1f, 0.012f), (0.7f, 0.011f), (0.8f, 0.02f), (1, 0.014f)), null, 1, 8), 0.4f, 3);
    }

    /// <summary>Builds the blade of an oar that split and was bound with cord. It leans back a little, as against a wall behind it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void OarBlade(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Transform3D place = new(new Basis(Vector3.Right, -0.17f) * new Basis(Vector3.Back, 0.06f), new Vector3(0, 0, 0.03f));
        Sheet blade = carpenter.Panel(sky, bind, place, 0.4f, along => new Profile((0, 0.06f), (0.06f, 0.082f), (0.5f, 0.078f), (0.82f, 0.05f), (1, 0.022f))[along], 0.022f, 10, 4, (across, _) => 0.012f - (1.4f * across * across));
        blade.Cover(cream, (_, along, _) => (0.3f - along) * 0.4f).Cover(madder, (across, along, _) => 0.035f - new Vector2(across, (along - 0.58f) * 0.4f).Length()).Cover(sky, (across, along, _) => 0.02f - new Vector2(across, (along - 0.58f) * 0.4f).Length());
        finish.Timber(finish.Patches(blade, timber, (share, _) => 0.42f - (0.2f * share), 0.09f, 4, 0.003f), 0.35f, 4);

        // The split runs from its lower edge up to the cord.
        blade.Line(dark, 0, 0.009f, [new(0.012f, 0), new(0.004f, 0.2f), new(0.016f, 0.38f), new(0.006f, 0.55f)], true, 0.8f);
        finish.Timber(carpenter.Stick(timber, bind, place * new Vector3(0, 0.36f, 0.004f), place * new Vector3(0, 0.55f, 0), 0.02f, 0.021f, 9), 0.5f, 6);

        foreach (float height in new[] { 0.27f, 0.285f, 0.3f })
        {
            Vector3[] around = [.. new Vector3[] { new(0.078f, height, 0.004f), new(0.05f, height, 0.017f), new(0, height, 0.022f), new(-0.05f, height, 0.017f), new(-0.078f, height, 0.004f), new(-0.05f, height, -0.021f), new(0.05f, height, -0.021f) }.Select(point => place * point)];
            carpenter.Sweep(rope, bind, around, Section.Loaf(0.007f, 0.006f, 2, 5), place.Basis.Y, true);
        }
    }

    /// <summary>Builds the tumbling doll, which is heavy below and always stands up again.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Doll(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet body = carpenter.Lathed(leaf, bind, Vector3.Zero, new Vector3(0, 0.34f, 0), new Profile((0, 0.02f), (0.03f, 0.055f), (0.12f, 0.098f), (0.28f, 0.115f), (0.46f, 0.094f), (0.56f, 0.066f), (0.62f, 0.074f), (0.74f, 0.088f), (0.88f, 0.072f), (0.97f, 0.035f), (1, 0.008f)), null, 1, 22, 0.07f);
        body.Band(plum, 0.57f, 1).Band(ocher, 0.55f, 0.59f);

        // A round face in a hood, with one eye worn off.
        Paint skin = new(new Color(0.98f, 0.84f, 0.68f));
        body.Cover(skin, (across, along, _) => 0.054f - new Vector2(across, (along - 0.755f) * 0.34f).Length());
        body.Cover(dark, (across, along, _) => 0.0085f - new Vector2(across - 0.021f, (along - 0.765f) * 0.34f).Length()).Cover(dark, (across, along, _) => 0.0032f - new Vector2(across + 0.021f, (along - 0.765f) * 0.34f).Length());
        body.Line(dark, 0, 0.005f, [new(-0.017f, 0.715f), new(0, 0.7f), new(0.019f, 0.722f)]).Dab(-0.3f, 0, new(0.036f, 0.728f), new(0.02f, 0.05f)).Dab(-0.3f, 0, new(-0.036f, 0.728f), new(0.02f, 0.05f));
        body.Cover(madder.Lit(0.4f), (across, along, _) => 0.009f - new Vector2(MathF.Abs(across) - 0.034f, (along - 0.728f) * 0.34f).Length(), 0.008f);

        // An apron with a flower.
        body.Area(cream, 0, [new(-0.045f, 0.5f), new(0.045f, 0.5f), new(0.07f, 0.16f), new(0, 0.11f), new(-0.07f, 0.16f)], false);

        for (int petal = 0; petal < 6; petal++)
        {
            float angle = MathF.Tau * petal / 6;
            Vector2 at = new(MathF.Cos(angle) * 0.017f, 0.31f + (MathF.Sin(angle) * 0.017f / 0.34f));
            body.Cover(madder, (across, along, _) => 0.0105f - new Vector2(across - at.X, (along - at.Y) * 0.34f).Length());
        }

        body.Cover(ocher, (across, along, _) => 0.01f - new Vector2(across, (along - 0.31f) * 0.34f).Length());
        finish.Weather(finish.Patches(body, pale, (share, turn) => MathF.Abs(turn) < 0.12f ? 0 : 0.27f, 0.05f, 9, 0.002f), 0.15f).Light((_, along, turn) => (0.4f * Bell((turn - 0.13f) / 0.05f)) - (0.35f * Bell((along - 0.56f) / 0.03f)));
    }

    /// <summary>Builds the bag with the tools of the chandler, some of which look out of it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void ToolBag(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Limb bag = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float narrow = new Profile((0, 0.9f), (0.1f, 1), (0.5f, 0.95f), (0.85f, 0.72f), (1, 0.62f))[along];
                Vector2 at = new Vector2(MathF.Sin(angle), MathF.Cos(angle)) / MathF.Pow(MathF.Pow(MathF.Abs(MathF.Sin(angle)), 3) + MathF.Pow(MathF.Abs(MathF.Cos(angle)), 3), 1 / 3f);
                return new Vector3(at.X * ((0.27f * (0.85f + (0.15f * narrow))) + ease), along * 0.26f, at.Y * ((0.15f * narrow) + ease));
            },
            (_, _) => bind);
        Sheet hide = sculpt.Wrap(new Shell(bag, 0, 1, 8, 24, leather) { Thickness = 0.014f, IsClosedAtStart = true, Lining = leather.Lit(-0.5f) });
        finish.Weather(hide, 0.35f, 0.4f, 0.2f, 2).Ring(0.12f).Ring(0.86f).Trim(leather.Lit(-0.25f), 0.018f, Edges.End);
        hide.Pocket(0, new(0, 0.42f), new(0.2f, -0.4f), leather.Lit(-0.15f)).Buckle(brass, 0, new(0, 0.44f), new(0.03f, 0.03f));
        carpenter.Lathed(leather.Lit(-0.3f), bind, new Vector3(0, 0.003f, 0), new Vector3(0, 0.02f, 0), new Profile((0, 0.12f), (1, 0.13f)), null, 1, 10);

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Sweep(leather.Lit(-0.2f), bind, [.. Enumerable.Range(0, 9).Select(step => MathF.PI * step / 8).Select(angle => new Vector3(MathF.Cos(angle) * 0.13f, 0.22f + (MathF.Sin(angle) * 0.17f), side * (0.115f - (0.05f * MathF.Sin(angle)))))], Section.Box(0.006f, 0.014f, 0.003f), new Vector3(0, 0, side));
        }

        // A hammer, a chisel, a saw and a coil of wire.
        carpenter.Stick(pale, bind, new Vector3(-0.15f, 0.12f, 0.02f), new Vector3(-0.2f, 0.4f, 0.03f), 0.014f, null, 7);
        finish.Rimmed(carpenter.Block(iron, bind, new Vector3(-0.205f, 0.42f, 0.03f), new Vector3(0.065f, 0.025f, 0.025f), 0.008f, new Basis(Vector3.Back, 0.16f)), 0.01f);
        carpenter.Stick(madder, bind, new Vector3(0.05f, 0.15f, -0.02f), new Vector3(0.07f, 0.37f, -0.03f), 0.017f, 0.02f, 8);
        Transform3D saw = new(new Basis(Vector3.Back, -0.35f), new Vector3(0.14f, 0.12f, 0.03f));
        carpenter.Panel(steel, bind, saw, 0.3f, along => 0.045f - (0.02f * along), 0.004f, 3, 2).Light((across, along, _) => 0.4f * MathF.Sin((along * 9) + (across * 12)));
        carpenter.Block(timber, bind, saw * new Vector3(0, 0.32f, 0), new Vector3(0.05f, 0.032f, 0.014f), 0.01f, saw.Basis);
        sculpt.Hoop(copper, bind, new Vector3(-0.03f, 0.29f, 0.05f), new Vector3(0.2f, 0.3f, 1), 0.06f, 0.012f, 1, 16, 5);
    }

    /// <summary>Builds the glass of a lamp, bedded in straw in half a crate.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void LampGlass(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);

        foreach ((Vector3 middle, Vector3 half) in new[] { (new Vector3(0, 0.09f, 0.2f), new Vector3(0.27f, 0.08f, 0.012f)), (new Vector3(0, 0.09f, -0.2f), new Vector3(0.27f, 0.08f, 0.012f)), (new Vector3(0.262f, 0.09f, 0), new Vector3(0.012f, 0.08f, 0.2f)), (new Vector3(-0.262f, 0.09f, 0), new Vector3(0.012f, 0.08f, 0.2f)), (new Vector3(0, 0.02f, 0), new Vector3(0.26f, 0.014f, 0.19f)) })
        {
            finish.Timber(carpenter.Block(pale, bind, middle, half, 0.006f), 0.5f, (int)(middle.X * 40) + (int)(middle.Z * 70));
        }

        Sheet nest = sculpt.Ball(straw, bind, new Vector3(0, 0.12f, 0), new Vector3(0.24f, 0.07f, 0.175f), null, 14);
        nest.Light((across, along, _) => 0.55f * finish.Drift(across * 60, along * 9));

        for (int stalk = 0; stalk < 26; stalk++)
        {
            float angle = stalk * 2.4f;
            Vector3 root = new(MathF.Sin(angle) * 0.17f, 0.15f, MathF.Cos(angle) * 0.12f);
            Vector3 way = new(MathF.Sin(angle + 0.9f) * 0.13f, 0.02f + (0.07f * finish.Roll(stalk)), MathF.Cos(angle + 0.9f) * 0.1f);
            sculpt.Horn(stalk % 3 == 0 ? straw.Lit(0.3f) : straw, bind, [root, root + (way * 0.6f) + new Vector3(0, 0.02f, 0), root + way], new Profile((0, 0.006f), (1, 0.004f)), null, 1, 3, 4);
        }

        // The glass is round and thick, and the light of the mere is still in it.
        Paint glass = new(new Color(0.72f, 0.9f, 0.9f), 0.8f, 0.35f);
        Transform3D lie = new(new Basis(Vector3.Back, -1.15f), new Vector3(-0.13f, 0.2f, 0.01f));
        Sheet bulb = carpenter.Lathed(glass, bind, lie * new Vector3(0, -0.02f, 0), lie * new Vector3(0, 0.36f, 0), new Profile((0, 0.055f), (0.05f, 0.062f), (0.14f, 0.058f), (0.36f, 0.106f), (0.5f, 0.112f), (0.68f, 0.08f), (0.84f, 0.055f), (0.97f, 0.06f), (1, 0.052f)), Vector3.Back, 1, 20, 0.07f);
        bulb.Light((_, along, turn) => (1.1f * Bell((turn - 0.16f + (0.05f * MathF.Sin(along * 6))) / 0.035f)) + (0.5f * Bell((turn + 0.22f) / 0.05f)) - (0.45f * Bell((turn + 0.05f) / 0.12f)));
        bulb.Band(brass, 0, 0.1f);
    }

    /// <summary>Builds the key of the mill, with a crack across its bow. Its middle is at the origin, its bit points backward and its bow forward along Z.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Key(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Vector3 bow = new(0, 0, 0.14f);
        Sheet stem = carpenter.Lathed(brass, bind, new Vector3(0, 0, -0.53f), new Vector3(0, 0, 0.02f), new Profile((0, 0.02f), (0.03f, 0.028f), (0.75f, 0.03f), (0.78f, 0.05f), (0.84f, 0.05f), (0.87f, 0.034f), (0.93f, 0.055f), (1, 0.04f)), Vector3.Up, 1, 10);
        stem.Light((_, _, turn) => (0.55f * Bell((turn - 0.05f) / 0.06f)) - (0.4f * Mathf.SmoothStep(0.2f, 0.5f, MathF.Abs(turn))));

        // The bow is a wheel with four sails, like the mill itself.
        Sheet ring = sculpt.Hoop(brass, bind, bow, Vector3.Right, 0.13f, 0.026f, 0.8f, 29, 9);
        ring.Cover(dark, (across, along, _) => 0.0035f - MathF.Abs(((along - 0.09f) * ring.Pace) + (0.012f * MathF.Sin(across * 150))));

        for (int sail = 0; sail < 4; sail++)
        {
            Basis turn = new(Vector3.Right, (sail * MathF.PI * 0.5f) + 0.5f);
            finish.Rimmed(carpenter.Beam(brass, bind, bow, bow + (turn * new Vector3(0, 0.125f, 0)), 0.018f, 0.011f, Vector3.Right, 0.004f), 0.006f);
        }

        sculpt.Ball(madder, bind, bow, new Vector3(0.034f, 0.03f, 0.03f), null, 10);

        foreach ((float z, float deep, float half) in new[] { (-0.5f, 0.15f, 0.022f), (-0.44f, 0.11f, 0.02f), (-0.385f, 0.16f, 0.02f) })
        {
            carpenter.Block(brass, bind, new Vector3(0, -deep * 0.5f, z), new Vector3(0.014f, deep * 0.5f, half), 0.005f);
        }

        // Where it is cracked, light finds its way out.
        ring.Follow(ring.Draw([new(-0.08f, 0.09f), new(0.08f, 0.093f)]), 0, 0.03f, (aside, _) => 0.7f * Bell(aside / 0.012f));
        sculpt.Horn(shine, bind, [new(0.021f, 0.108f, 0.21f), new(0.026f, 0.118f, 0.216f), new(0.02f, 0.134f, 0.222f)], new Profile((0, 0.004f), (0.5f, 0.0065f), (1, 0.002f)), Vector3.Right, 1, 5, 5);
    }

    /// <summary>Builds bread and jam on a board.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Food(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        finish.Timber(carpenter.Block(timber, bind, new Vector3(0, 0.014f, 0), new Vector3(0.24f, 0.014f, 0.15f), 0.007f), 0.5f, 4);
        Bread(carpenter, bind, new Transform3D(new Basis(Vector3.Up, 0.2f), new Vector3(-0.09f, 0.075f, -0.04f)), 0.95f);

        foreach ((float x, float z, float turn) in new[] { (0.07f, 0.06f, 0.3f), (0.13f, 0.02f, -0.2f) })
        {
            Transform3D place = new(new Basis(Vector3.Up, turn) * new Basis(Vector3.Right, -1.45f), new Vector3(x, 0.034f + (x * 0.06f), z + 0.05f));
            Sheet slice = carpenter.Arched(crumb, bind, place, 0.05f, 0.1f, 0.04f, 0.014f, 5);
            slice.Cover(madder, (across, along, _) => 0.036f - new Vector2(across, (along - 0.5f) * 0.1f).Length() + (0.006f * MathF.Sin(across * 200)), 0.002f).Trim(crust, 0.007f, Edges.All);
        }

        carpenter.Lathed(madder.Lit(0.1f), bind, new Vector3(0.18f, 0.028f, -0.08f), new Vector3(0.18f, 0.12f, -0.08f), new Profile((0, 0.034f), (0.2f, 0.046f), (0.8f, 0.046f), (0.9f, 0.036f), (1, 0.038f)), null, 1, 10).Light((_, _, turn) => 0.8f * Bell((turn - 0.1f) / 0.04f)).Band(cream, 0.35f, 0.65f);
        carpenter.Stick(timber, bind, new Vector3(0.185f, 0.1f, -0.08f), new Vector3(0.24f, 0.21f, -0.06f), 0.006f, null, 6);
    }

    /// <summary>Builds a slate in a frame, which hangs on a wall behind it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="variant">Zero for the one with the chores and one for the plate with the number of a house.</param>
    public void Slate(Sculpt sculpt, int variant)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);

        if (variant == 1)
        {
            Sheet plate = carpenter.Disc(sky.Toned(0.8f), bind, new Transform3D(Basis.Identity, new Vector3(0, 0, 0.03f)), 0.17f, 0.02f, 0.02f, 10);
            plate.Cover(cream, (across, along, _) => 0.018f - MathF.Abs(new Vector2(across, (along - 0.605f) * 0.34f).Length() - 0.042f)).Cover(cream, (across, along, _) => 0.02f - MathF.Abs(new Vector2(across, (along - 0.365f) * 0.34f).Length() - 0.05f)).Trim(cream, 0.012f, Edges.All);
            plate.Light((across, along, _) => 0.6f * Bell((across + ((along - 0.8f) * 0.34f) + 0.03f) / 0.02f));
            finish.Patches(plate, new Paint(new Color(0.55f, 0.37f, 0.29f)), (share, _) => 0.26f - (0.1f * share), 0.09f, 6, 0.004f);
            sculpt.Hoop(brass, bind, new Vector3(0, 0, 0.025f), Vector3.Back, 0.172f, 0.014f, 1, 24, 6);
            return;
        }

        Transform3D place = new(new Basis(Vector3.Back, 0.03f), new Vector3(0, -0.36f, 0.03f));
        Sheet board = carpenter.Panel(slate, bind, place, 0.72f, _ => 0.27f, 0.02f);
        finish.Cloth(board, 0.2f, 4).Cover(chalk with { Color = new Color(0.42f, 0.46f, 0.5f) }, (across, along, _) => (finish.Drift(across * 9, along * 5) - 0.35f) * 0.06f, 0.05f);

        // Four chores, each with a picture for whoever cannot read Orrin's hand.
        void Draw(float x, float y, params Vector2[] points)
            => board.Line(chalk, 0, 0.0085f, [.. points.Select(point => new Vector2(x + (point.X * 0.05f), y + (point.Y * 0.05f / 0.72f)))]);

        for (int row = 0; row < 4; row++)
        {
            float y = 0.83f - (row * 0.215f);
            float wave = row * 1.7f;
            board.Line(chalk, 0, 0.007f, [.. Enumerable.Range(0, 11).Select(step => new Vector2(-0.07f + (step * (0.026f - (0.003f * (row % 2)))), y + (0.02f * MathF.Sin((step * 2.3f) + wave)) + (0.008f * MathF.Sin(step * 5.1f))))]);
            board.Line(chalk, 0, 0.006f, [new(0.235f, y - 0.035f), new(0.205f, y - 0.035f), new(0.205f, y + 0.035f), new(0.235f, y + 0.035f), new(0.235f, y - 0.035f)], false);

            if (row < 2)
            {
                board.Line(ocher, 0, 0.009f, [new(0.208f, y), new(0.218f, y - 0.025f), new(0.246f, y + 0.055f)], false);
            }

            switch (row)
            {
                case 0:
                    Draw(-0.19f, y, new(-1, -0.6f), new(-1.1f, 0.2f), new(-0.4f, 0.8f), new(0.4f, 0.8f), new(1.1f, 0.2f), new(1, -0.6f), new(-1, -0.6f));
                    Draw(-0.19f, y, new(-0.4f, 0.1f), new(-0.1f, 0.6f));
                    Draw(-0.19f, y, new(0.2f, 0.1f), new(0.5f, 0.6f));
                    break;

                case 1:
                    Draw(-0.19f, y, new(-0.6f, -0.9f), new(-0.5f, 0.2f), new(-0.7f, 1));
                    Draw(-0.19f, y, new(0, -0.9f), new(0, 0.4f), new(0.1f, 1.1f));
                    Draw(-0.19f, y, new(0.6f, -0.9f), new(0.5f, 0.2f), new(0.8f, 0.9f));
                    break;

                case 2:
                    Draw(-0.19f, y, new(-0.7f, 0.9f), new(0.7f, 0.9f));
                    Draw(-0.19f, y, new(-0.3f, 0.8f), new(-0.2f, -0.4f), new(0, -1), new(0.2f, -0.4f), new(0.3f, 0.8f));
                    break;

                default:
                    Draw(-0.19f, y, new(-0.9f, -0.7f), new(-0.9f, 0.3f), new(0.9f, 0.3f), new(0.9f, -0.7f), new(-0.9f, -0.7f));
                    Draw(-0.19f, y, new(-0.9f, 0.3f), new(-0.5f, 1), new(1.2f, 1), new(0.9f, 0.3f));
                    break;
            }
        }

        finish.Timber(carpenter.Sweep(timber, bind, [.. new Vector3[] { new(0.28f, 0, 0), new(0.28f, 0.72f, 0), new(-0.28f, 0.72f, 0), new(-0.28f, 0, 0) }.Select(point => place * point)], Section.Box(0.03f, 0.02f, 0.007f), Vector3.Back, true), 0.5f, 3);
        carpenter.Rope(rope, bind, [place * new Vector3(-0.2f, 0.74f, 0), place * new Vector3(0, 0.86f, -0.015f), place * new Vector3(0.2f, 0.74f, 0)], 0.007f, 8, 5);
        carpenter.Rope(rope, bind, [place * new Vector3(0.29f, 0.05f, 0.02f), place * new Vector3(0.33f, -0.1f, 0.02f), place * new Vector3(0.31f, -0.17f, 0.02f)], 0.004f, 6, 4);
        carpenter.Stick(chalk, bind, place * new Vector3(0.31f, -0.17f, 0.02f), place * new Vector3(0.315f, -0.23f, 0.022f), 0.009f, null, 6);
    }

    /// <summary>Builds pots of paint with brushes on a board.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="variant">Zero for the six colors the train can be given and one for what a name is painted with.</param>
    public void Paints(Sculpt sculpt, int variant)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Paint[] colors = variant == 0 ? [leaf, sky, madder, ocher, heron, plum] : [ocher, cream];

        // A board on two bricks, with rings where other pots have stood.
        float half = variant == 0 ? 0.52f : 0.36f;

        foreach (int side in new[] { -1, 1 })
        {
            finish.Weather(carpenter.Block(new Paint(new Color(0.7f, 0.42f, 0.34f)), bind, new Vector3(side * half * 0.7f, 0.06f, 0), new Vector3(0.06f, 0.06f, 0.13f), 0.012f), 0.4f, 0, 1, side);
        }

        Sheet board = carpenter.Block(timber, bind, new Vector3(0, 0.14f, 0), new Vector3(half, 0.02f, 0.21f), 0.008f);
        finish.Boards(board, 0.14f, false, 0.7f, 0.006f, 9);

        for (int pot = 0; pot < colors.Length; pot++)
        {
            Vector3 foot = variant == 0 ? new(-0.4f + (pot % 3 * 0.3f) + (pot / 3 * 0.12f), 0.16f, pot < 3 ? -0.1f : 0.1f) : new(-0.2f + (pot * 0.22f), 0.16f, -0.05f + (pot * 0.08f));
            Pot(carpenter, bind, foot, colors[pot], pot);
            Vector2 drip = new(foot.X + 0.1f, foot.Z + 0.04f);
            carpenter.Knob(colors[pot], bind, new Vector3(drip.X, 0.161f, drip.Y), new Vector3(0.03f, 0.004f, 0.022f));
        }

        // One brush lies across a pot, another stands in one.
        Paint wet = variant == 0 ? madder : ocher;
        Vector3 rest = variant == 0 ? new Vector3(0.02f, 0.325f, 0.02f) : new Vector3(-0.2f, 0.325f, -0.05f);
        Brush(carpenter, bind, rest + new Vector3(0.18f, 0.01f, 0.12f), rest - new Vector3(0.12f, 0, 0.09f), wet);
        Brush(carpenter, bind, new Vector3(variant == 0 ? -0.36f : 0.06f, 0.5f, -0.02f), new Vector3(variant == 0 ? -0.4f : 0.02f, 0.25f, variant == 0 ? -0.1f : 0.03f), pale);

        if (variant == 1)
        {
            // Letters somebody practised on a shingle.
            Sheet trial = carpenter.Panel(pale, bind, new Transform3D(new Basis(Vector3.Up, 0.2f) * new Basis(Vector3.Right, -0.3f), new Vector3(0.24f, 0, 0.3f)), 0.34f, _ => 0.2f, 0.02f);
            finish.Timber(trial, 0.4f, 4);
            trial.Line(ocher, 0, 0.02f, [new(-0.14f, 0.75f), new(-0.02f, 0.78f)], false).Line(ocher, 0, 0.02f, [new(-0.08f, 0.76f), new(-0.08f, 0.45f)], false).Line(ocher, 0, 0.018f, [new(0.02f, 0.8f), new(0.03f, 0.45f)], false).Line(ocher, 0, 0.018f, [new(0.03f, 0.58f), new(0.09f, 0.64f), new(0.1f, 0.45f)]).Line(sky, 0, 0.012f, [new(-0.14f, 0.3f), new(-0.05f, 0.2f), new(0.05f, 0.32f), new(0.15f, 0.22f)]);
        }
    }

    /// <summary>Builds an oar that leans on its post, and the drop of water under its blade.</summary>
    /// <param name="sculpt">What it is made of: part zero is the drop, which hangs from the origin, and part one the post with the oar.</param>
    public void Drop(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Paint water = new(new Color(0.55f, 0.82f, 0.95f), 0.9f, 0.45f);
        carpenter.Lathed(water, Bind.To(0), new Vector3(0, -0.2f, 0), new Vector3(0, 0.01f, 0), new Profile((0, 0.012f), (0.06f, 0.04f), (0.25f, 0.068f), (0.45f, 0.06f), (0.7f, 0.03f), (0.9f, 0.011f), (1, 0.006f)), null, 1, 12)
            .Light((_, along, turn) => (1.1f * Bell(new Vector2((turn - 0.1f) * 6, (along - 0.42f) * 5).Length() / 0.5f)) - (0.6f * Bell((along - 0.62f) / 0.16f)) + (0.7f * Bell(new Vector2((turn + 0.12f) * 5, (along - 0.16f) * 8).Length() / 0.6f)));

        Bind bind = Bind.To(1);
        Vector3 fork = new(0, 1.3f, 0);
        finish.Weather(finish.Timber(carpenter.Lathed(timber, bind, new Vector3(0.02f, -0.4f, 0), fork + new Vector3(0, 0.02f, 0), new Profile((0, 0.085f), (0.6f, 0.07f), (1, 0.06f)), null, 1, 9), 0.6f, 4), 0.3f, 0.4f, 0.4f, 2);

        foreach (int side in new[] { -1, 1 })
        {
            finish.Timber(sculpt.Horn(timber, bind, [fork - new Vector3(0, 0.06f, 0), fork + new Vector3(0, 0.08f, side * 0.07f), fork + new Vector3(-0.01f, 0.24f, side * 0.09f)], new Profile((0, 0.052f), (1, 0.03f)), Vector3.Right, 1, 7, 8), 0.5f, side);
        }

        // The grip stands on the ground and the blade reaches out over the fork, wet and shining.
        Vector3 grip = new(-1.02f, 0.03f, 0.03f);
        Vector3 way = (fork + new Vector3(0, 0.075f, 0) - grip).Normalized();
        Vector3 end = grip + (way * 1.86f);
        finish.Timber(carpenter.Lathed(pale, bind, grip, end, new Profile((0, 0.024f), (0.03f, 0.03f), (0.1f, 0.026f), (0.13f, 0.034f), (1, 0.03f)), Vector3.Back, 1, 7), 0.5f, 7).Band(madder, 0.14f, 0.18f).Band(leather, 0.8f, 0.9f);
        Transform3D place = new(new Basis(way.Cross(Vector3.Back).Normalized(), way, Vector3.Back), end - (way * 0.05f));
        Sheet blade = carpenter.Panel(sky, bind, place, 0.66f, along => new Profile((0, 0.03f), (0.3f, 0.075f), (0.7f, 0.098f), (0.94f, 0.09f), (1, 0.05f))[along], 0.024f, 10, 4, (across, _) => 0.012f - (1.3f * across * across));
        blade.Cover(cream, (_, along, _) => (along - 0.74f) * 0.6f).Cover(madder, (across, along, _) => 0.036f - new Vector2(across, (along - 0.5f) * 0.66f).Length());
        finish.Timber(finish.Patches(blade, timber, (_, _) => 0.24f, 0.09f, 7, 0.003f), 0.35f, 2).Light((across, along, _) => 0.8f * Bell((across + ((along - 0.55f) * 0.3f)) / 0.018f));
    }

    /// <summary>Builds a stand of reeds that grows out of the origin.</summary>
    /// <param name="sculpt">What it is made of: part zero is what stands until it is cut and part one the stumps that stay.</param>
    /// <param name="variant">A number that tells one stand from another.</param>
    public void Reeds(Sculpt sculpt, int variant)
    {
        Carpenter carpenter = new(sculpt);
        int count = 26;

        for (int stalk = 0; stalk < count; stalk++)
        {
            float Roll(int number)
                => finish.Roll((variant * 400) + (stalk * 7) + number);
            float angle = stalk * 2.4f;
            float reach = 0.62f * MathF.Sqrt((stalk + 0.5f) / count);
            Vector3 root = new(MathF.Sin(angle) * reach, -0.3f, MathF.Cos(angle) * reach);
            float tall = (1.5f + (0.8f * Roll(1))) * (1 - (0.2f * reach));
            Vector3 lean = new((MathF.Sin(angle) * (0.1f + (0.22f * reach))) + (0.2f * (Roll(2) - 0.5f)), 0, (MathF.Cos(angle) * (0.1f + (0.22f * reach))) + (0.2f * (Roll(3) - 0.5f)));
            Vector3 low = root + new Vector3(lean.X * 0.12f, 0.62f + (0.12f * Roll(4)), lean.Z * 0.12f);
            Vector3 top = root + new Vector3(lean.X, 0.3f + tall, lean.Z);
            Vector3 mid = low.Lerp(top, 0.5f) - (lean * 0.12f);
            Paint green = Roll(5) < 0.3f ? husk : Roll(5) < 0.6f ? reed.Lit(0.15f) : reed;
            Bind standing = Bind.To(0);
            sculpt.Horn(green, standing, [low, mid, top], new Profile((0, 0.017f), (0.7f, 0.012f), (1, 0.005f)), null, 1, 4, 4).Light((_, along, _) => -0.35f * Bell((Mathf.PosMod(along * 3, 1) - 0.5f) / 0.05f));
            sculpt.Horn(green.Toned(0.92f), Bind.To(1), [root, low], new Profile((0, 0.02f), (1, 0.017f)), null, 1, 1, 4);

            if (stalk % 3 == 0)
            {
                // A brown cob, or a plume that has gone to seed.
                Vector3 tip = top + new Vector3(lean.X * 0.12f, 0.24f, lean.Z * 0.12f);
                carpenter.Lathed(stalk % 2 == 0 ? new Paint(new Color(0.52f, 0.34f, 0.24f)) : husk.Lit(0.25f), standing, top - new Vector3(0, 0.03f, 0), tip, new Profile((0, 0.012f), (0.12f, 0.034f), (0.8f, 0.032f), (0.9f, 0.012f), (1, 0.003f)), null, 1, 5).Light((across, along, _) => 0.3f * finish.Drift(across * 80, along * 14));
            }

            // Leaves like ribbons, which bend over at their tips.
            for (int blade = 0; blade < 2; blade++)
            {
                float turn = angle + (blade * 2.6f) + Roll(6);
                Vector3 out_ = new(MathF.Sin(turn), 0, MathF.Cos(turn));
                float from = 0.12f + (0.4f * Roll(7 + blade));
                Vector3 hold = low.Lerp(top, from);
                float length = 0.4f + (0.35f * Roll(9 + blade));
                sculpt.Horn(blade == 0 ? green.Lit(0.12f) : green, standing, [hold, hold + (out_ * length * 0.22f) + new Vector3(0, length * 0.5f, 0), hold + (out_ * length * 0.55f) + new Vector3(0, length * 0.72f, 0), hold + (out_ * length) + new Vector3(0, length * 0.5f, 0)], new Profile((0, 0.01f), (0.3f, 0.026f), (0.7f, 0.018f), (1, 0.001f)), Vector3.Up, 0.16f, 5, 3).Light((_, along, turn) => (0.3f * along) - (0.3f * Bell(turn / 0.06f)));
            }
        }
    }

    /// <summary>Builds a peg as it stands when no blow has fallen on it, half a meter out of the ground.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Peg(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind bind = Bind.To(0);
        Sheet peg = carpenter.Lathed(timber, bind, new Vector3(0, -0.6f, 0), new Vector3(0, 0.5f, 0), new Profile((0, 0.02f), (0.2f, 0.08f), (0.5f, 0.1f), (0.9f, 0.12f), (0.94f, 0.145f), (0.98f, 0.145f), (1, 0.12f)), null, 1, 10);
        finish.Timber(peg, 0.55f, 5).Band(iron, 0.87f, 0.915f);
        finish.Weather(peg, 0.3f, 0.4f, 0.55f, 3);

        // Its head has been struck before, and splinters stand off it.
        carpenter.Lathed(pale, bind, new Vector3(0, 0.495f, 0), new Vector3(0, 0.512f, 0), new Profile((0, 0.125f), (1, 0.105f)), null, 1, 10).Light((across, _, _) => 0.3f * MathF.Sin(across * 80));

        for (int splinter = 0; splinter < 7; splinter++)
        {
            float angle = splinter * 2.4f;
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            sculpt.Horn(pale, bind, [(way * 0.13f) + new Vector3(0, 0.465f, 0), (way * 0.148f) + new Vector3(0, 0.49f, 0), (way * 0.16f) + new Vector3(0, 0.503f + (0.008f * (splinter % 3)), 0)], new Profile((0, 0.018f), (1, 0.002f)), null, 0.45f, 3, 4);
        }

        // The rope it holds.
        carpenter.Rope(rope, bind, [.. Enumerable.Range(0, 16).Select(step => new Vector3(MathF.Sin(step * 0.84f) * 0.135f, 0.2f + (step * 0.0042f), MathF.Cos(step * 0.84f) * 0.135f))], 0.02f, 30, 4);
    }

    /// <summary>Builds a post with a cork float hooked over it.</summary>
    /// <param name="sculpt">What it is made of: part zero is the post and part one the float around the origin.</param>
    public void Float(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind post = Bind.To(0);
        finish.Weather(finish.Timber(carpenter.Lathed(timber, post, new Vector3(0, -0.5f, 0), new Vector3(0, 2.05f, 0), new Profile((0, 0.1f), (0.5f, 0.09f), (0.96f, 0.082f), (0.98f, 0.1f), (1, 0.06f)), null, 1, 10), 0.55f, 6), 0.25f, 0.3f, 0.4f, 6).Band(madder, 0.8f, 0.85f).Band(cream, 0.85f, 0.88f);
        sculpt.Horn(iron, post, [new(0, 1.86f, 0.06f), new(0, 1.82f, 0.18f), new(0, 1.88f, 0.27f), new(0, 1.96f, 0.25f)], new Profile((0, 0.018f), (1, 0.009f)), Vector3.Up, 1, 10, 6);
        Bind ball = Bind.To(1);
        Sheet float_ = sculpt.Ball(cork, ball, new Vector3(0, -0.3f, 0), new Vector3(0.2f, 0.19f, 0.2f), null, 18);
        float_.Cover(madder, (_, along, _) => (0.16f - MathF.Abs(along - 0.5f)) * 0.4f).Cover(cream, (_, along, _) => (0.025f - MathF.Abs(MathF.Abs(along - 0.5f) - 0.17f)) * 0.4f);
        finish.Weather(float_, 0.3f).Light((across, along, _) => 0.18f * finish.Drift(across * 40, along * 24));

        // A net of cord holds it, by a loop that goes over the hook.
        for (int cord = 0; cord < 3; cord++)
        {
            Vector3 facing = new(MathF.Cos(cord * MathF.PI / 3), 0, MathF.Sin(cord * MathF.PI / 3));
            sculpt.Hoop(rope, ball, new Vector3(0, -0.3f, 0), facing, 0.203f, 0.009f, 1, 19, 5);
        }

        sculpt.Hoop(rope, ball, new Vector3(0, -0.055f, 0), Vector3.Right, 0.06f, 0.011f, 1, 16, 5);
        carpenter.Rope(rope, ball, [new(0, -0.49f, 0), new(0.02f, -0.6f, 0.01f), new(-0.01f, -0.7f, 0)], 0.012f, 6, 5);
    }

    /// <summary>Builds a short piece of the line that hangs down from the airship, one meter long below the origin.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Line(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        carpenter.Rope(rope.Toned(0.86f), Bind.To(0), [new(0, 0, 0), new(0, -0.5f, 0), new(0, -1, 0)], 0.035f, 4, 7);

        // A knot to climb by.
        sculpt.Ball(rope.Toned(0.8f), Bind.To(0), new Vector3(0, -0.5f, 0), new Vector3(0.075f, 0.06f, 0.07f), new Basis(Vector3.Back, 0.4f), 10).Light((across, along, _) => 0.5f * MathF.Sin((across * 60) + (along * 24)));
    }

    /// <summary>Builds a door in its frame, with the piece of wall that it is set in.</summary>
    /// <param name="sculpt">What it is made of: part zero is the wall with the frame and part one the door, which turns on the origin and reaches to the right.</param>
    public void Door(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt);
        Bind wall = Bind.To(0);
        Bind leaf_ = Bind.To(1);
        Transform3D place = Transform3D.Identity;
        Paint[] tones = [new(new Color(0.62f, 0.58f, 0.56f)), new(new Color(0.74f, 0.62f, 0.5f))];

        // Only the edges of the wall are left, stone by stone. In the doorway there is wall again.
        float Broken(float along)
        {
            int course = Math.Min((int)(along * 11), 10);
            return course == 10 ? 0.5f : 0.74f + (0.2f * finish.Roll(course + 3)) + (course % 2 * 0.06f) - (course > 7 ? 0.08f * (course - 7) : 0);
        }

        // Each course has a row of corners at its foot and one at its head.
        float Course(float row)
        {
            int number = (int)MathF.Round(row);
            return Math.Clamp((((number + 1) / 2) + (number % 2 == 0 ? 0.03f : -0.03f)) / 11f, 0, 1);
        }

        Sheet blind = carpenter.Panel(new Paint(new Color(0.7f, 0.63f, 0.56f)), wall, new Transform3D(Basis.Identity, new Vector3(0, -0.2f, -0.05f)), 2.64f, Broken, 0.18f, 21, 8, null, share => Course(share * 21));
        finish.Weather(finish.Masonry(blind, 0.24f, 6, tones, 0.8f, 0.018f), 0.2f, 0.3f, 0.2f, 3);
        finish.Patches(blind, new Paint(new Color(0.43f, 0.47f, 0.32f)), (share, _) => 0.36f - (0.4f * share), 0.3f, 8, 0.05f);
        finish.Timber(carpenter.Frame(timber, wall, place, 0.52f, 2.08f, 0.42f, Section.Box(0.075f, 0.09f, 0.022f), false), 0.5f, 3);
        finish.Weather(carpenter.Block(tones[0], wall, new Vector3(0, -0.04f, 0.16f), new Vector3(0.66f, 0.06f, 0.2f), 0.025f), 0.35f);
        Sheet boards = carpenter.Arched(new Paint(new Color(0.72f, 0.38f, 0.32f)), leaf_, new Transform3D(Basis.Identity, new Vector3(0.5f, 0.02f, 0.05f)), 0.49f, 2.02f, 0.4f, 0.05f);
        finish.Patches(finish.Boards(boards, 0.165f, false, 0.8f, 0.009f, 9), timber, (share, _) => 0.34f - (0.2f * share), 0.16f, 5, 0.006f);

        foreach (float height in new[] { 0.4f, 1.4f })
        {
            finish.Studs(carpenter.Beam(iron, leaf_, new Vector3(0.03f, height, 0.065f), new Vector3(0.78f, height, 0.065f), 0.012f, 0.035f, null, 0.006f, null, 0.4f), 0.25f, 0.05f, 0.95f, 0.15f, 0.012f);
        }

        // A knocker like a fish that bites its tail, and a knob.
        sculpt.Hoop(brass, leaf_, new Vector3(0.5f, 1.24f, 0.09f), new Vector3(0, 0.15f, 1), 0.07f, 0.015f, 1, 16, 6);
        sculpt.Ball(brass, leaf_, new Vector3(0.5f, 1.32f, 0.075f), new Vector3(0.035f, 0.03f, 0.03f), null, 9);
        sculpt.Ball(brass, leaf_, new Vector3(0.89f, 0.98f, 0.09f), Vector3.One * 0.038f, null, 10);
    }

    private void Bread(Carpenter carpenter, Bind bind, Transform3D place, float size)
    {
        Limb loaf = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float share = (along * 2) - 1;
                float round = MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs(share), 2.6f), 0), 0.42f);
                float up = MathF.Cos(angle);
                return place * new Vector3(share * 0.14f * size, up * ((up > 0 ? 0.075f : 0.045f) * size * round + ease), MathF.Sin(angle) * ((0.075f * size * round) + ease));
            },
            (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(loaf, 0, 1, 8, 12, crust) { IsClosedAtStart = true, IsClosedAtEnd = true, Rows = share => 0.5f - (0.5f * MathF.Cos(share * MathF.PI)) });
        sheet.Light((across, along, turn) => (0.3f * MathF.Cos(turn * MathF.Tau)) + (0.14f * finish.Drift(across * 40, along * 9)) - (0.4f * Bell((MathF.Abs(turn) - 0.5f) / 0.12f)));

        foreach (float cut in new[] { 0.28f, 0.5f, 0.72f })
        {
            sheet.Line(crumb, 0, 0.024f * size, [new(-0.055f * size, cut - 0.06f), new(0, cut), new(0.055f * size, cut + 0.06f)], true, 0.1f, 0.006f).Follow(sheet.Draw([new(-0.055f * size, cut - 0.06f), new(0, cut), new(0.055f * size, cut + 0.06f)], true), 0, 0.03f, (aside, _) => -0.55f * Bell((aside - (0.013f * size)) / 0.004f));
        }
    }

    private void Bow(Carpenter carpenter, Bind bind, Vector3 knot, float size, Paint paint)
    {
        carpenter.Knob(paint, bind, knot, new Vector3(size * 0.22f, size * 0.16f, size * 0.2f));

        foreach (int side in new[] { -1, 1 })
        {
            carpenter.Sculpt.Horn(paint, bind, [knot, knot + new Vector3(side * size * 0.6f, size * 0.5f, size * 0.1f), knot + new Vector3(side * size * 1.1f, size * 0.2f, size * 0.2f), knot + new Vector3(side * size * 0.6f, -size * 0.02f, size * 0.15f), knot], new Profile((0, size * 0.08f), (1, size * 0.08f)), Vector3.Back, 1, 12, 5);
            carpenter.Sculpt.Horn(paint, bind, [knot, knot + new Vector3(side * size * 0.35f, 0, size * 0.55f), knot + new Vector3(side * size * 0.6f, -size * 0.08f, size * 1.2f)], new Profile((0, size * 0.08f), (1, size * 0.06f)), Vector3.Up, 1, 6, 5);
        }
    }

    private void Pot(Carpenter carpenter, Bind bind, Vector3 foot, Paint color, int seed)
    {
        float tall = 0.15f + (0.015f * (seed % 3));
        Limb can = new((along, turn, ease) => foot + new Vector3(MathF.Sin(turn * MathF.Tau) * (0.078f + ease), along * tall, MathF.Cos(turn * MathF.Tau) * (0.078f + ease)), (_, _) => bind);
        Sheet tin = carpenter.Sculpt.Wrap(new Shell(can, 0, 1, 1, 14, steel.Toned(0.86f)) { Thickness = 0.007f, IsClosedAtStart = true, Lining = color });
        tin.Light((_, _, turn) => (0.5f * Bell((turn - 0.1f) / 0.05f)) - (0.35f * Bell((MathF.Abs(turn) - 0.36f) / 0.12f)));

        // Paint ran down its side before anybody thought of a cloth.
        tin.Cover(color, (_, along, turn) => (along - 0.84f + (0.42f * MathF.Pow(MathF.Max(MathF.Sin((turn * MathF.Tau * 4) + seed), 0), 3)) + (0.16f * MathF.Pow(MathF.Max(MathF.Sin((turn * MathF.Tau * 7) + (seed * 2)), 0), 4))) * tall, 0.002f).Trim(steel, 0.007f, Edges.Start);
        carpenter.Disc(color, bind, new Transform3D(new Basis(Vector3.Right, MathF.PI * -0.5f), foot + new Vector3(0, tall * 0.86f, 0)), 0.073f, 0, 0, 6).Light((across, along, _) => (0.35f * MathF.Sin((new Vector2(across, (along - 0.5f) * 0.146f).Length() * 260) + (across * 40))) + (0.4f * Bell(new Vector2(across + 0.02f, (along - 0.7f) * 0.146f).Length() / 0.015f)));
        Vector3 rim = foot + new Vector3(0, tall * 0.93f, 0);
        float lean = seed * 1.3f;
        Vector3 across_ = new(MathF.Cos(lean), 0, MathF.Sin(lean));
        Vector3 aside = new(-across_.Z, 0, across_.X);
        carpenter.Rope(iron, bind, [rim + (across_ * 0.082f), rim + (across_ * 0.07f) + (aside * 0.055f) - new Vector3(0, 0.02f, 0), rim + (aside * 0.092f) - new Vector3(0, 0.035f, 0), rim - (across_ * 0.07f) + (aside * 0.055f) - new Vector3(0, 0.02f, 0), rim - (across_ * 0.082f)], 0.0035f, 8, 3);
    }

    private void Brush(Carpenter carpenter, Bind bind, Vector3 end, Vector3 tip, Paint wet)
    {
        Vector3 way = (tip - end).Normalized();
        float length = end.DistanceTo(tip);
        finish.Timber(carpenter.Lathed(timber.Lit(0.1f), bind, end, tip - (way * length * 0.3f), new Profile((0, 0.006f), (0.1f, 0.011f), (0.6f, 0.008f), (1, 0.012f)), null, 1, 7), 0.4f, 2);
        carpenter.Lathed(brass, bind, tip - (way * length * 0.32f), tip - (way * length * 0.2f), new Profile((0, 0.013f), (1, 0.017f)), null, 0.7f, 8);
        carpenter.Lathed(wet, bind, tip - (way * length * 0.21f), tip, new Profile((0, 0.016f), (0.4f, 0.022f), (1, 0.004f)), null, 0.6f, 8).Light((across, along, _) => 0.4f * MathF.Sin(across * 500) * (1 - along));
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);

    private Vector3[] Ring(float radius, float height)
        => [.. Enumerable.Range(0, 20).Select(index => index * MathF.Tau / 20).Select(turn => new Vector3(MathF.Sin(turn) * radius, height, MathF.Cos(turn) * radius))];
}
