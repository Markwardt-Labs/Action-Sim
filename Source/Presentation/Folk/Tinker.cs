namespace Markwardt.LingeringSky;

/// <summary>
/// Makes the things that the people of the town have in their hands and about them. What one hand holds runs along the Y axis with
/// the middle of the closed hand at the origin and the knuckles where Z is less than zero. What lies on both arms or hangs down has
/// its hold at the origin and stands upright, and what is worn is where it belongs on a body at rest, seen from the joint it hangs on.
/// </summary>
internal sealed class Tinker
{
    private readonly Paint ash = new(new Color(0.72f, 0.57f, 0.39f), 0.06f);
    private readonly Paint oak = new(new Color(0.55f, 0.39f, 0.25f), 0.06f);
    private readonly Paint wicker = new(new Color(0.73f, 0.54f, 0.32f), 0.04f);
    private readonly Paint straw = new(new Color(0.82f, 0.66f, 0.38f));
    private readonly Paint cord = new(new Color(0.6f, 0.3f, 0.23f));
    private readonly Paint iron = new(new Color(0.37f, 0.38f, 0.43f), 0.34f);
    private readonly Paint brass = new(new Color(0.8f, 0.6f, 0.3f), 0.42f);
    private readonly Paint copper = new(new Color(0.68f, 0.4f, 0.27f), 0.4f);
    private readonly Paint tar = new(new Color(0.13f, 0.115f, 0.12f), 0.3f);
    private readonly Paint crust = new(new Color(0.76f, 0.49f, 0.24f), 0.05f);
    private readonly Paint crumb = new(new Color(0.96f, 0.86f, 0.66f));
    private readonly Paint jam = new(new Color(0.68f, 0.14f, 0.19f), 0.4f);
    private readonly Paint linen = new(new Color(0.93f, 0.88f, 0.78f));
    private readonly Paint check = new(new Color(0.72f, 0.38f, 0.3f));
    private readonly Paint glow = new(new Color(1, 0.86f, 0.52f), 0, 0.85f);
    private readonly Paint varnish = new(new Color(0.62f, 0.32f, 0.16f), 0.4f);
    private readonly Paint ebony = new(new Color(0.16f, 0.13f, 0.13f), 0.25f);
    private readonly Paint hide = new(new Color(0.42f, 0.28f, 0.19f), 0.1f);
    private readonly Paint paper = new(new Color(0.94f, 0.9f, 0.8f));
    private readonly Paint wax = new(new Color(0.7f, 0.2f, 0.18f), 0.35f);
    private readonly Grain grain = new();

    /// <summary>How far above the right hand the bristles of the broom end.</summary>
    public float BroomLength { get; } = 0.94f;

    /// <summary>How far below the right hand the broomstick ends.</summary>
    public float BroomFoot { get; } = 0.56f;

    /// <summary>How far along the fiddle, from the chin to the scroll, its strings are bowed.</summary>
    public float FiddleBridge { get; } = 0.2f;

    /// <summary>How far along the fiddle the hand is that stops its strings.</summary>
    public float FiddleNeck { get; } = 0.44f;

    /// <summary>Makes a slice of bread with jam on it, as it is held to be bitten into.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Bread(Sculpt sculpt)
    {
        Sheet rind = sculpt.Turned(crust, default, new Vector3(0, 0.03f, -0.011f), new Vector3(0, 0.03f, 0.011f), new Profile((0, 0.049f), (0.12f, 0.0545f), (0.88f, 0.0545f), (1, 0.049f)), Vector3.Right, 0.9f, 8, 22);
        rind.Light((_, along, turn) => 0.3f * (grain.At(turn * 14, along * 3) - 0.5f));

        foreach (int side in new[] { 1, -1 })
        {
            Sheet cut = sculpt.Turned(side > 0 ? jam : crumb, default, new Vector3(0, 0.03f, side * 0.0085f), new Vector3(0, 0.03f, side * 0.0135f), new Profile((0, 0.0485f), (0.4f, 0.047f), (0.75f, 0.034f), (1, 0.0005f)), Vector3.Right, 0.9f, 10, 22);
            cut.Light((_, along, turn) => 0.5f * (grain.At((MathF.Sin(turn * MathF.Tau) * (1 - along) * 5) + 9, (MathF.Cos(turn * MathF.Tau) * (1 - along) * 5) + 9 + side) - 0.5f));

            if (side > 0)
            {
                cut.Cover(crumb, (_, along, turn) => (0.2f + (0.16f * grain.At(turn * 5, 3)) - along) * 0.1f, 0.004f);
            }
        }
    }

    /// <summary>Makes a broom: a bundle of twigs bound to a stick with three turns of cord.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Broom(Sculpt sculpt)
    {
        Wood(sculpt.Turned(ash, default, new Vector3(0, -BroomFoot, 0), new Vector3(0, 0.62f, 0), new Profile((0, 0.009f), (0.01f, 0.0145f), (0.5f, 0.0152f), (1, 0.0145f)), null, 1, 26, 12), 1.3f);
        Sheet head = sculpt.Turned(straw, default, new Vector3(0, 0.5f, 0), new Vector3(0, BroomLength, 0), new Profile((0, 0.018f), (0.06f, 0.03f), (0.24f, 0.034f), (0.34f, 0.046f), (0.7f, 0.082f), (0.96f, 0.1f), (1, 0.088f)), Vector3.Right, 0.5f, 22, 30);
        head.Light((_, along, turn) => (0.75f * (grain.At(turn * 60, along * 2.4f) - 0.5f)) - (0.35f * Mathf.SmoothStep(0.9f, 1, along)) - (0.3f * Mathf.SmoothStep(0.36f, 0.28f, along)));

        foreach (float ring in new[] { 0.53f, 0.565f, 0.6f })
        {
            sculpt.Turned(cord, default, new Vector3(0, ring, 0), new Vector3(0, ring + 0.017f, 0), new Profile((0, 0.031f), (0.3f, 0.0365f), (0.7f, 0.0365f), (1, 0.031f)), Vector3.Right, 0.62f, 6, 20).Wound(0.005f, 0.1f, 0.5f);
        }
    }

    /// <summary>Makes an oil can: a round copper body with a bow for the hand behind it and a long thin spout ahead.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void OilCan(Sculpt sculpt)
    {
        Vector3 foot = new(0, -0.075f, -0.095f);
        Sheet body = sculpt.Turned(copper, default, foot, foot + new Vector3(0, 0.155f, 0), new Profile((0, 0.058f), (0.03f, 0.065f), (0.5f, 0.063f), (0.62f, 0.058f), (0.82f, 0.032f), (0.9f, 0.022f), (1, 0.02f)), null, 1, 20, 24);
        body.Polish(0.45f, 0.4f).Ring(0.08f, 0.6f).Ring(0.55f, 0.5f).Dab(-0.35f, 0.3f, new Vector2(0, 0.3f), new Vector2(0.02f, 0.2f)).Dab(-0.3f, 0.7f, new Vector2(0, 0.2f), new Vector2(0.03f, 0.12f));
        sculpt.Turned(brass, default, foot + new Vector3(0, 0.15f, 0), foot + new Vector3(0, 0.172f, 0), new Profile((0, 0.0225f), (0.7f, 0.0225f), (1, 0.013f)), null, 1, 6, 16).Polish(0.4f, 0.5f);
        sculpt.Horn(copper, default, [foot + new Vector3(0, 0.05f, -0.055f), foot + new Vector3(0, 0.1f, -0.11f), foot + new Vector3(0, 0.19f, -0.2f), foot + new Vector3(0, 0.255f, -0.29f), foot + new Vector3(0, 0.262f, -0.33f)], new Profile((0, 0.0145f), (0.4f, 0.0085f), (0.9f, 0.0048f), (1, 0.0034f)), Vector3.Right, 1, 26, 10).Polish(0.4f, 0.5f);
        sculpt.Horn(iron, default, [foot + new Vector3(0, 0.125f, 0.03f), foot + new Vector3(0, 0.145f, 0.07f), new(0, 0.052f, 0), new(0, 0, 0), new(0, -0.045f, -0.002f), foot + new Vector3(0, 0.012f, 0.058f)], new Profile((0, 0.007f), (0.5f, 0.0085f), (1, 0.007f)), Vector3.Right, 1.3f, 26, 10).Polish(0.35f, 0.5f);
    }

    /// <summary>Makes a tar brush: a broad one on a short handle, black halfway up.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void TarBrush(Sculpt sculpt)
    {
        Sheet handle = Wood(sculpt.Turned(oak, default, new Vector3(0, -0.11f, 0), new Vector3(0, 0.12f, 0), new Profile((0, 0.007f), (0.06f, 0.0165f), (0.3f, 0.0145f), (0.6f, 0.0135f), (0.85f, 0.018f), (1, 0.03f)), Vector3.Right, 0.8f, 16, 14), 1.6f);
        handle.Cover(tar, (_, along, turn) => (along - 0.78f - (0.14f * grain.At(turn * 8, 2))) * handle.Pace, 0.004f);
        sculpt.Turned(iron, default, new Vector3(0, 0.115f, 0), new Vector3(0, 0.15f, 0), new Profile((0, 0.032f), (0.15f, 0.0375f), (0.85f, 0.0385f), (1, 0.036f)), Vector3.Right, 0.52f, 6, 20).Polish(0.3f, 0.5f).Cover(tar, (_, along, turn) => (along - 0.5f - (0.5f * (grain.At(turn * 7, 5) - 0.5f))) * 0.03f, 0.003f);
        Sheet bristles = sculpt.Turned(tar, default, new Vector3(0, 0.145f, 0), new Vector3(0, 0.255f, 0.012f), new Profile((0, 0.034f), (0.4f, 0.04f), (0.85f, 0.041f), (1, 0.026f)), Vector3.Right, 0.46f, 14, 24);
        bristles.Light((_, along, turn) => (0.8f * (grain.At(turn * 40, along * 2) - 0.45f)) + (0.3f * MathF.Exp(-MathF.Pow((along - 0.3f) / 0.1f, 2))));
    }

    /// <summary>Makes a pot of tar that stands on the ground.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void TarPot(Sculpt sculpt)
    {
        Sheet pot = sculpt.Turned(iron.Lit(-0.2f), default, Vector3.Zero, new Vector3(0, 0.24f, 0), new Profile((0, 0.09f), (0.05f, 0.108f), (0.4f, 0.126f), (0.8f, 0.128f), (0.92f, 0.122f), (0.96f, 0.134f), (1, 0.13f)), null, 1, 22, 30);
        pot.Cover(tar, (_, along, turn) => (along - 0.96f + (0.55f * MathF.Pow(grain.At(turn * 9, 1), 2.4f))) * pot.Pace, 0.006f).Light((_, along, _) => -0.4f * Mathf.SmoothStep(0.2f, 0, along));
        sculpt.Turned(tar, default, new Vector3(0, 0.2f, 0), new Vector3(0, 0.226f, 0), new Profile((0, 0.122f), (0.6f, 0.121f), (0.7f, 0.08f), (1, 0.0005f)), null, 1, 10, 28).Light((_, along, turn) => 0.5f * MathF.Exp(-MathF.Pow((grain.At(turn * 5, along * 4) - 0.6f) / 0.07f, 2)));
        sculpt.Horn(iron, default, [new(0.13f, 0.2f, 0), new(0.15f, 0.225f, 0.05f), new(0.1f, 0.24f, 0.128f), new(0, 0.245f, 0.158f), new(-0.1f, 0.24f, 0.128f), new(-0.15f, 0.225f, 0.05f), new(-0.13f, 0.2f, 0)], new Profile((0, 0.005f), (1, 0.005f)), Vector3.Up, 1, 34, 8);
    }

    /// <summary>Makes a basket of warm bread under a checked cloth.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Basket(Sculpt sculpt)
    {
        float high = 0.17f;
        Vector3 middle = new(0, 0.005f, 0.05f);
        Sheet wall = sculpt.Turned(wicker, default, middle, middle + new Vector3(0, high, 0), new Profile((0, 0.001f), (0.005f, 0.13f), (0.05f, 0.15f), (0.6f, 0.186f), (0.96f, 0.196f), (1, 0.185f)), Vector3.Right, 0.72f, 26, 40);
        Weave(wall, 0.017f, 0.62f);
        sculpt.Hoop(wicker.Lit(0.1f), default, middle + new Vector3(0, high, 0), Vector3.Up, 0.19f, 0.0115f, 1, 52, 10).Wound(0.013f, 0.6f, 0.6f);

        // The loaves lean against each other, and the cloth is tucked in beside them and hangs over the rim in front.
        foreach ((Vector3 at, Vector3 way, float size) in new[] { (new Vector3(-0.08f, high, -0.01f), new Vector3(0.09f, 0.045f, 0.03f), 0.054f), (new Vector3(0.075f, high + 0.01f, 0.01f), new Vector3(0.06f, 0.05f, -0.05f), 0.05f), (new Vector3(0, high + 0.035f, -0.03f), new Vector3(-0.1f, 0.02f, -0.01f), 0.048f) })
        {
            Loaf(sculpt, middle + at - way, middle + at + way, size);
        }

        Sheet cloth = sculpt.Horn(linen, default, [middle + new Vector3(-0.12f, high + 0.012f, 0.05f), middle + new Vector3(-0.06f, high + 0.042f, 0.085f), middle + new Vector3(0, high + 0.024f, 0.135f), middle + new Vector3(0.01f, high - 0.03f, 0.158f), middle + new Vector3(0.014f, high - 0.1f, 0.146f)], new Profile((0, 0.02f), (0.3f, 0.06f), (0.7f, 0.066f), (1, 0.05f)), new Vector3(1, 0.1f, 0), 0.16f, 20, 20);
        Checked(cloth);
    }

    /// <summary>Makes a wooden tray with buns on it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Tray(Sculpt sculpt)
    {
        Vector3 middle = new(0, 0.012f, 0.06f);
        Sheet board = sculpt.Turned(oak, default, middle, middle + new Vector3(0, 0.022f, 0), new Profile((0, 0.001f), (0.02f, 0.2f), (0.5f, 0.212f), (0.98f, 0.21f), (1, 0.001f)), Vector3.Right, 0.74f, 8, 44);
        Wood(board, 0.5f);
        sculpt.Hoop(oak.Lit(0.12f), default, middle + new Vector3(0, 0.03f, 0), Vector3.Up, 0.207f, 0.011f, 1.3f, 52, 10).Light((_, along, turn) => 0.3f * (grain.At(along * 30, turn * 3) - 0.5f));

        for (int bun = 0; bun < 7; bun++)
        {
            (float across, float deep) = bun == 6 ? (0, 0) : MathF.SinCos((bun * MathF.Tau / 6) + 0.3f);
            Vector3 at = middle + new Vector3(across * 0.118f, 0.046f + (bun == 6 ? 0.018f : 0), deep * 0.09f);
            Bun(sculpt, at, 0.043f + (0.006f * grain.Roll(bun)), bun);
        }
    }

    /// <summary>Makes a lantern that hangs from a ring: a lit pane on every side under a little roof.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Lantern(Sculpt sculpt)
    {
        sculpt.Hoop(iron, default, new Vector3(0, -0.028f, 0), Vector3.Back, 0.028f, 0.0045f, 1, 26, 8);
        Sheet roof = sculpt.Turned(iron, default, new Vector3(0, -0.135f, 0), new Vector3(0, -0.05f, 0), new Profile((0, 0.07f), (0.06f, 0.083f), (0.3f, 0.062f), (0.6f, 0.032f), (0.8f, 0.02f), (1, 0.008f)), null, 1, 14, 24);
        roof.Polish(0.35f, 0.3f).Light((_, along, turn) => 0.22f * MathF.Cos(turn * MathF.Tau * 6) * Mathf.SmoothStep(0.9f, 0.1f, along));
        Sheet pane = sculpt.Turned(glow, default, new Vector3(0, -0.285f, 0), new Vector3(0, -0.13f, 0), new Profile((0, 0.05f), (0.5f, 0.057f), (1, 0.05f)), null, 1, 12, 24);
        pane.Light((_, along, turn) => (0.35f * MathF.Exp(-MathF.Pow((along - 0.42f) / 0.22f, 2))) - (0.55f * MathF.Pow(MathF.Abs((2 * along) - 1), 3)));

        for (int post = 0; post < 6; post++)
        {
            (float across, float deep) = MathF.SinCos((post + 0.5f) * MathF.Tau / 6);
            Vector3 outward = new(across, 0, deep);
            sculpt.Horn(iron, default, [(outward * 0.053f) + new Vector3(0, -0.29f, 0), (outward * 0.061f) + new Vector3(0, -0.21f, 0), (outward * 0.054f) + new Vector3(0, -0.128f, 0)], new Profile((0, 0.005f), (1, 0.005f)), Vector3.Up, 1, 10, 8);
        }

        sculpt.Turned(iron, default, new Vector3(0, -0.325f, 0), new Vector3(0, -0.28f, 0), new Profile((0, 0.03f), (0.12f, 0.066f), (0.6f, 0.07f), (0.85f, 0.062f), (1, 0.05f)), null, 1, 10, 24).Polish(0.35f, 0.5f);
        sculpt.Hoop(iron, default, new Vector3(0, -0.21f, 0), Vector3.Up, 0.0605f, 0.0042f, 1, 30, 8);
    }

    /// <summary>Makes a fiddle: the chin rests where the origin is, and its neck runs along the Y axis with the strings facing where Z is more than zero.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Fiddle(Sculpt sculpt)
    {
        Profile waist = new((0, 0.02f), (0.03f, 0.066f), (0.12f, 0.094f), (0.26f, 0.1f), (0.38f, 0.082f), (0.44f, 0.056f), (0.52f, 0.05f), (0.6f, 0.058f), (0.68f, 0.079f), (0.78f, 0.083f), (0.9f, 0.072f), (0.97f, 0.046f), (1, 0.014f));
        Sheet body = sculpt.Turned(varnish, default, new Vector3(0, -0.01f, 0), new Vector3(0, 0.33f, 0), waist, Vector3.Right, 0.24f, 30, 30);
        body.Light((_, along, turn) => (0.28f * (grain.At(turn * 26, along * 5) - 0.5f)) + (0.45f * MathF.Exp(-MathF.Pow((MathF.Abs(Mathf.PosMod(turn + 0.5f, 1) - 0.5f) - 0.15f) / 0.05f, 2)) * MathF.Sin(along * MathF.PI)) - (0.4f * MathF.Exp(-MathF.Pow((MathF.Abs(Mathf.PosMod(turn, 0.5f) - 0.25f)) / 0.03f, 2))));

        // Two curved holes beside the strings.
        foreach (int side in new[] { 1, -1 })
        {
            body.Line(ebony, 0, 0.0055f, [new(side * 0.036f, 0.4f), new(side * 0.03f, 0.47f), new(side * 0.038f, 0.55f), new(side * 0.032f, 0.62f)], true, 0.5f);
        }

        sculpt.Horn(varnish.Lit(-0.05f), default, [new(0, 0.31f, 0.004f), new(0, 0.42f, 0.006f), new(0, 0.52f, 0.004f)], new Profile((0, 0.019f), (0.2f, 0.0125f), (0.9f, 0.0112f), (1, 0.0125f)), Vector3.Right, 0.9f, 16, 12);
        sculpt.Horn(ebony, default, [new(0, 0.2f, 0.031f), new(0, 0.35f, 0.021f), new(0, 0.525f, 0.014f)], new Profile((0, 0.0165f), (0.05f, 0.0175f), (0.95f, 0.012f), (1, 0.01f)), Vector3.Right, 0.3f, 16, 12).Polish(0.3f, 0.4f);
        sculpt.Horn(varnish.Lit(-0.08f), default, [new(0, 0.515f, 0.006f), new(0, 0.565f, 0.002f), new(0, 0.596f, -0.012f), new(0, 0.59f, -0.03f), new(0, 0.572f, -0.025f)], new Profile((0, 0.0135f), (0.5f, 0.0125f), (0.8f, 0.0135f), (1, 0.006f)), Vector3.Right, 0.95f, 20, 12);

        foreach ((float up, int side) in new[] { (0.53f, 1), (0.545f, -1), (0.56f, 1), (0.572f, -1) })
        {
            sculpt.Horn(ebony, default, [new(0, up, 0.002f), new(side * 0.022f, up, 0.002f), new(side * 0.034f, up, 0.002f)], new Profile((0, 0.0032f), (0.6f, 0.0036f), (0.75f, 0.0075f), (1, 0.0045f)), Vector3.Up, 0.6f, 10, 8);
        }

        sculpt.Horn(ebony, default, [new(0, 0.02f, 0.02f), new(0, 0.09f, 0.03f), new(0, 0.135f, 0.032f)], new Profile((0, 0.007f), (0.5f, 0.013f), (1, 0.018f)), Vector3.Right, 0.35f, 10, 12).Polish(0.3f, 0.4f);
        sculpt.Horn(ash.Lit(0.2f), default, [new(-0.022f, FiddleBridge - 0.02f, 0.022f), new(0, FiddleBridge - 0.02f, 0.044f), new(0.022f, FiddleBridge - 0.02f, 0.022f)], new Profile((0, 0.0045f), (0.5f, 0.0045f), (1, 0.0045f)), Vector3.Up, 0.7f, 14, 8);

        for (int number = 0; number < 4; number++)
        {
            float across = (number - 1.5f) * 0.0052f;
            sculpt.Horn(linen, default, [new(across, 0.13f, 0.036f), new(across * 1.3f, FiddleBridge - 0.02f, 0.05f), new(across * 0.7f, 0.525f, 0.0225f)], new Profile((0, 0.0009f), (1, 0.0009f)), Vector3.Right, 1, 8, 6);
        }

        sculpt.Ball(ebony, default, new Vector3(0.042f, 0.022f, 0.024f), new Vector3(0.036f, 0.03f, 0.011f)).Polish(0.35f, 0.4f);
    }

    /// <summary>Makes the bow of the fiddle.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Bow(Sculpt sculpt)
    {
        sculpt.Horn(varnish.Lit(-0.12f), default, [new(0, -0.06f, 0), new(0, 0.1f, 0.001f), new(0, 0.34f, 0.011f), new(0, 0.58f, 0.004f), new(0, 0.625f, -0.012f)], new Profile((0, 0.0052f), (0.2f, 0.0048f), (0.95f, 0.0036f), (1, 0.0042f)), Vector3.Right, 1, 34, 10).Polish(0.3f, 0.5f);
        sculpt.Horn(linen, default, [new(0, 0.02f, -0.02f), new(0, 0.32f, -0.0195f), new(0, 0.622f, -0.017f)], new Profile((0, 0.0042f), (1, 0.0042f)), Vector3.Right, 0.3f, 12, 8);
        sculpt.Horn(ebony, default, [new(0, -0.012f, -0.012f), new(0, 0.012f, -0.0145f), new(0, 0.034f, -0.012f)], new Profile((0, 0.007f), (0.5f, 0.0105f), (1, 0.006f)), Vector3.Right, 0.7f, 10, 10).Polish(0.3f, 0.5f);
    }

    /// <summary>Makes a whistle of brass, with its mouthpiece up.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Whistle(Sculpt sculpt)
    {
        sculpt.Horn(brass, default, [new(0, 0.012f, 0.004f), new(0, 0.04f, 0.004f), new(0, 0.078f, 0.004f)], new Profile((0, 0.0095f), (0.7f, 0.0088f), (1, 0.0076f)), Vector3.Right, 0.72f, 12, 14).Polish(0.45f, 0.4f).Ring(0.86f, 0.6f);
        sculpt.Turned(brass, default, new Vector3(-0.011f, 0.012f, -0.006f), new Vector3(0.011f, 0.012f, -0.006f), new Profile((0, 0.0005f), (0.04f, 0.0145f), (0.12f, 0.0172f), (0.88f, 0.0172f), (0.96f, 0.0145f), (1, 0.0005f)), Vector3.Up, 1, 12, 20).Polish(0.45f, 0.4f);
        sculpt.Hoop(brass, default, new Vector3(0, -0.012f, -0.008f), Vector3.Right, 0.0072f, 0.0018f, 1, 16, 6);
    }

    /// <summary>Makes a spanner with a jaw at its end.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Spanner(Sculpt sculpt)
    {
        sculpt.Turned(iron, default, new Vector3(0, -0.09f, 0), new Vector3(0, 0.135f, 0), new Profile((0, 0.006f), (0.05f, 0.0135f), (0.5f, 0.0095f), (0.9f, 0.0115f), (1, 0.017f)), Vector3.Right, 0.5f, 16, 14).Polish(0.4f, 0.5f);

        foreach (int side in new[] { 1, -1 })
        {
            sculpt.Horn(iron, default, [new(side * 0.004f, 0.13f, 0), new(side * 0.021f, 0.147f, 0), new(side * 0.023f, 0.168f, 0), new(side * 0.0165f, 0.186f, 0)], new Profile((0, 0.011f), (0.5f, 0.0115f), (1, 0.006f)), Vector3.Forward, 0.6f, 12, 10).Polish(0.4f, 0.6f);
        }
    }

    /// <summary>Makes a trowel for a garden bed.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Trowel(Sculpt sculpt)
    {
        Wood(sculpt.Turned(oak, default, new Vector3(0, -0.075f, 0), new Vector3(0, 0.065f, 0), new Profile((0, 0.008f), (0.08f, 0.0175f), (0.4f, 0.0165f), (0.8f, 0.0148f), (1, 0.013f)), null, 1, 12, 14), 1.6f);
        sculpt.Horn(iron, default, [new(0, 0.06f, 0), new(0, 0.1f, 0.004f), new(0, 0.13f, 0.014f)], new Profile((0, 0.009f), (1, 0.0075f)), Vector3.Right, 1, 10, 10);
        sculpt.Horn(iron, default, [new(0, 0.12f, 0.012f), new(0, 0.17f, 0.018f), new(0, 0.225f, 0.013f), new(0, 0.265f, 0.002f)], new Profile((0, 0.012f), (0.16f, 0.034f), (0.55f, 0.037f), (0.85f, 0.024f), (1, 0.002f)), Vector3.Right, 0.16f, 18, 16).Polish(0.4f, 0.4f).Dab(-0.45f, 0, new Vector2(0, 0.85f), new Vector2(0.04f, 0.16f));
    }

    /// <summary>Makes a folded letter with a seal, as it lies between two hands.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Letter(Sculpt sculpt)
    {
        Basis lean = new(Vector3.Right, -0.9f);
        Sheet sheet = sculpt.Horn(paper, default, [lean * new Vector3(0, -0.055f, 0), lean * new Vector3(0, 0, 0.002f), lean * new Vector3(0, 0.055f, 0)], new Profile((0, 0.074f), (0.02f, 0.078f), (0.98f, 0.078f), (1, 0.074f)), Vector3.Right, 0.055f, 8, 20);
        sheet.Line(oak.Lit(-0.2f), 0, 0.0016f, [new(-0.07f, 0.95f), new(0, 0.42f), new(0.07f, 0.95f)], false).Light((across, along, _) => 0.2f * (grain.At(across * 60, along * 5) - 0.5f));
        sculpt.Ball(wax, default, lean * new Vector3(0, -0.006f, 0.0055f), new Vector3(0.012f, 0.011f, 0.005f), lean).Polish(0.3f, 0.4f);
    }

    /// <summary>Makes a pair of round spectacles, seen from the joint of the head, that sit low on the nose.</summary>
    /// <param name="sculpt">What they are made of.</param>
    /// <param name="eyes">Where the left eye is.</param>
    public void Spectacles(Sculpt sculpt, Vector3 eyes)
    {
        foreach (int side in new[] { 1, -1 })
        {
            Vector3 at = eyes with { X = side * eyes.X };
            sculpt.Hoop(brass, default, at, new Vector3(side * 0.22f, 0.06f, 1).Normalized(), 0.0215f, 0.0022f, 1, 30, 8).Polish(0.4f, 0.5f);
            sculpt.Horn(brass, default, [at + new Vector3(side * 0.02f, 0.002f, -0.004f), at + new Vector3(side * 0.045f, 0.006f, -0.036f), at + new Vector3(side * 0.049f, 0.004f, -0.09f)], new Profile((0, 0.0018f), (1, 0.0016f)), Vector3.Up, 1, 14, 6);
        }

        sculpt.Horn(brass, default, [eyes with { X = 0.0105f, Y = eyes.Y + 0.004f, Z = eyes.Z + 0.004f }, new(0, eyes.Y + 0.009f, eyes.Z + 0.011f), eyes with { X = -0.0105f, Y = eyes.Y + 0.004f, Z = eyes.Z + 0.004f }], new Profile((0, 0.002f), (1, 0.002f)), Vector3.Up, 1, 10, 6);
    }

    /// <summary>Makes a pencil that is stuck into the hair over the ear, seen from the joint of the head.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="ear">Where the left ear begins.</param>
    public void Pencil(Sculpt sculpt, Vector3 ear)
    {
        Vector3 way = new Vector3(-0.04f, 0.16f, 0.98f).Normalized();
        Paint coat = new(new Color(0.86f, 0.62f, 0.2f), 0.2f);
        Vector3 from = ear - (way * 0.085f);
        sculpt.Turned(coat, default, from, from + (way * 0.13f), new Profile((0, 0.0052f), (1, 0.0052f)), null, 1, 6, 6).Band(wax, 0, 0.07f);
        sculpt.Turned(ash.Lit(0.25f), default, from + (way * 0.129f), from + (way * 0.152f), new Profile((0, 0.0052f), (1, 0.001f)), null, 1, 6, 6).Band(ebony, 0.72f, 1);
    }

    /// <summary>Makes a belt of tools around the hips, seen from their joint: pouches, a hammer in a loop and a rolled rule.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="wide">How far the hips reach to the side.</param>
    /// <param name="deep">How far they reach to the front.</param>
    public void ToolBelt(Sculpt sculpt, float wide, float deep)
    {
        Vector3 At(float angle, float away, float up)
            => new(MathF.Sin(angle) * (wide + away), up - (0.018f * MathF.Sin(angle)), (MathF.Cos(angle) * (deep + away)) + 0.004f);
        Vector3[] ring = [.. Enumerable.Range(0, 25).Select(step => At(step * MathF.Tau / 24, 0.004f, 0.045f))];
        Sheet belt = sculpt.Horn(hide, default, ring, new Profile((0, 0.021f), (1, 0.021f)), Vector3.Up, 0.26f, 72, 12);
        belt.Light((_, along, turn) => 0.25f * (grain.At(along * 40, turn * 4) - 0.5f));
        sculpt.Hoop(brass, default, At(0, 0.012f, 0.045f), Vector3.Back, 0.019f, 0.004f, 1, 20, 8).Polish(0.4f, 0.5f);

        foreach ((float angle, float size) in new[] { (0.75f, 1f), (-0.62f, 0.8f), (2.5f, 0.9f) })
        {
            Vector3 top = At(angle, 0.026f, 0.05f);
            Vector3 outward = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)).Normalized();
            Vector3 across = outward.Cross(Vector3.Up);
            Sheet pouch = sculpt.Turned(hide.Lit(0.12f), default, top - new Vector3(0, 0.105f * size, 0), top, new Profile((0, 0.012f), (0.08f, 0.04f * size), (0.6f, 0.044f * size), (0.96f, 0.04f * size), (1, 0.034f * size)), across, 0.5f, 14, 20);
            pouch.Light((_, along, turn) => (0.25f * (grain.At(turn * 9, along * 6) - 0.5f)) - (0.45f * MathF.Exp(-MathF.Pow((along - 0.62f) / 0.03f, 2)))).Stud(brass, 0, new Vector2(0, 0.7f), 0.006f).Stud(brass, 0.5f, new Vector2(0, 0.7f), 0.006f);
        }

        // The hammer hangs head up at the right hip.
        Vector3 loop = At(-1.42f, 0.024f, 0.045f);
        Wood(sculpt.Turned(ash, default, loop + new Vector3(0, -0.2f, 0.012f), loop + new Vector3(0, 0.05f, 0), new Profile((0, 0.009f), (0.1f, 0.0125f), (0.6f, 0.0098f), (1, 0.0105f)), null, 1, 14, 12), 1.5f);
        sculpt.Turned(iron, default, loop + new Vector3(0, 0.047f, -0.05f), loop + new Vector3(0, 0.047f, 0.045f), new Profile((0, 0.006f), (0.3f, 0.0125f), (0.62f, 0.0135f), (0.7f, 0.0105f), (0.8f, 0.016f), (0.98f, 0.0165f), (1, 0.013f)), Vector3.Up, 0.9f, 16, 14).Polish(0.4f, 0.5f);
        sculpt.Hoop(hide.Lit(-0.1f), default, loop + new Vector3(0, -0.005f, 0.003f), Vector3.Up, 0.0145f, 0.0052f, 1, 20, 8);
        Vector3 rule = At(0.05f, 0.026f, -0.004f) + new Vector3(0.07f, 0, 0);
        sculpt.Turned(ash.Lit(0.2f), default, rule + new Vector3(0, -0.05f, 0), rule + new Vector3(0.004f, 0.075f, 0), new Profile((0, 0.0085f), (0.98f, 0.0088f), (1, 0.006f)), Vector3.Right, 0.6f, 10, 10).Light((_, along, _) => MathF.Abs(MathF.Sin(along * 34)) < 0.2f ? -0.4f : 0);
    }

    /// <summary>Makes what work leaves on the back of a hand, seen from its joint while the arms are out: a few thin stains, of tar or of flour.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="side">One for the left hand, minus one for the right.</param>
    /// <param name="paint">What it is.</param>
    public void Smudges(Sculpt sculpt, int side, Paint paint)
    {
        foreach ((float far, float up, float ahead, float size) in new[] { (0.03f, 0.0085f, 0.006f, 0.017f), (0.052f, 0.0105f, -0.012f, 0.013f), (0.056f, 0.0095f, 0.018f, 0.011f), (0.012f, 0.0135f, -0.006f, 0.011f) })
        {
            sculpt.Ball(paint, default, new Vector3(side * far, up, ahead), new Vector3(size, 0.0065f, size * 0.8f), new Basis(Vector3.Up, far * 40), 12);
        }
    }

    // A round loaf with three cuts in its crust, dusted with flour.
    private void Loaf(Sculpt sculpt, Vector3 from, Vector3 to, float girth)
    {
        Sheet loaf = sculpt.Turned(crust, default, from, to, new Profile((0, 0.0005f), (0.05f, girth * 0.5f), (0.2f, girth * 0.88f), (0.5f, girth), (0.8f, girth * 0.88f), (0.95f, girth * 0.5f), (1, 0.0005f)), Vector3.Up, 0.86f, 18, 20);
        loaf.Light((_, along, turn) => 0.35f * (grain.At(turn * 7, along * 6) - 0.5f));

        foreach (float cut in new[] { 0.3f, 0.5f, 0.7f })
        {
            loaf.Line(crumb, 0.25f, 0.011f, [new(-0.022f, cut - 0.05f), new(0.022f, cut + 0.05f)], false, 0.7f).Line(crumb, 0, 0.011f, [new(-0.022f, cut - 0.05f), new(0.022f, cut + 0.05f)], false, 0.7f);
        }
    }

    private void Bun(Sculpt sculpt, Vector3 at, float size, int number)
        => sculpt.Ball(crust, default, at, new Vector3(size, size * 0.72f, size), new Basis(Vector3.Up, number), 18)
            .Light((_, along, turn) => (0.35f * (grain.At((turn * 6) + number, along * 5) - 0.5f)) + (0.3f * Mathf.SmoothStep(0.6f, 0.95f, along)));

    // Withies that go over and under upright ones.
    private Sheet Weave(Sheet sheet, float pitch, float strength)
        => sheet.Light((_, along, turn) =>
        {
            float row = along * sheet.Pace / pitch;
            int number = (int)MathF.Floor(row);
            float across = (turn * 30) + (number % 2 * 0.5f);
            float bulge = MathF.Sin((row - number) * MathF.PI) * MathF.Abs(MathF.Cos(across * MathF.PI));
            return (strength * (bulge - 0.55f)) + (0.2f * (grain.At(turn * 40, number) - 0.5f));
        });

    private void Checked(Sheet cloth)
        => cloth.Cover(check, (across, along, _) => 0.0035f - MathF.Abs(Mathf.PosMod((along * cloth.Pace) + 0.012f, 0.024f) - 0.012f), 0.001f)
            .Cover(check, (across, _, _) => 0.0035f - MathF.Abs(Mathf.PosMod(across + 0.012f, 0.024f) - 0.012f), 0.001f)
            .Light((across, along, _) => 0.3f * MathF.Sin((across * 60) + (along * 5)));

    private Sheet Wood(Sheet sheet, float fine)
        => sheet.Light((_, along, turn) => (0.42f * (grain.At((turn * 9 * fine) + (0.6f * MathF.Sin(along * 9)), along * 7) - 0.5f)) - (0.28f * MathF.Exp(-MathF.Pow((grain.At((turn * 6 * fine) + 30, along * 4) - 0.5f) / 0.04f, 2))));
}
