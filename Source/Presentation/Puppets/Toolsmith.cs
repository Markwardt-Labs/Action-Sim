namespace Markwardt.LingeringSky;

/// <summary>
/// Makes the tools the people of the town fight with when they have to, and the weapons of the strangers. Each runs along the Y axis
/// with the middle of the closed right hand at the origin and its working end up, and strikes toward where Z is less than zero.
/// </summary>
internal sealed class Toolsmith
{
    private readonly Paint ash = new(new Color(0.72f, 0.57f, 0.39f), 0.06f);
    private readonly Paint oak = new(new Color(0.55f, 0.39f, 0.25f), 0.06f);
    private readonly Paint iron = new(new Color(0.37f, 0.38f, 0.43f), 0.34f);
    private readonly Paint edge = new(new Color(0.7f, 0.74f, 0.78f), 0.42f);
    private readonly Paint cord = new(new Color(0.7f, 0.6f, 0.45f));
    private readonly Paint cloth = new(new Color(0.6f, 0.3f, 0.23f));
    private readonly Paint hide = new(new Color(0.33f, 0.23f, 0.19f), 0.08f);
    private readonly Paint slate = new(new Color(0.27f, 0.29f, 0.37f), 0.4f);
    private readonly Paint night = new(new Color(0.14f, 0.14f, 0.19f), 0.12f);
    private readonly Paint cold = new(new Color(0.5f, 0.88f, 0.95f), 0, 0.5f);
    private readonly Grain grain = new();

    /// <summary>How far above the hand the point of the reed knife is.</summary>
    public float KnifeLength { get; } = 0.48f;

    /// <summary>How far above the right hand the prongs of the punt pole end.</summary>
    public float PoleLength { get; } = 2.1f;

    /// <summary>How far below the right hand the butt of the punt pole is.</summary>
    public float PoleFoot { get; } = 0.5f;

    /// <summary>How far above the right hand the head of the boat mallet ends.</summary>
    public float MalletLength { get; } = 0.8f;

    /// <summary>How far below the right hand the haft of the boat mallet ends.</summary>
    public float MalletFoot { get; } = 0.4f;

    /// <summary>How far above the hand the point of the long blade is.</summary>
    public float LongBladeLength { get; } = 1.3f;

    /// <summary>How far above the hand the point of a short blade is.</summary>
    public float ShortBladeLength { get; } = 0.56f;

    /// <summary>How far above the right hand the bow of the hook is.</summary>
    public float HookLength { get; } = 1.42f;

    /// <summary>How far below the right hand the hook staff ends.</summary>
    public float HookFoot { get; } = 0.56f;

    /// <summary>Makes the reed knife: a short blade that bows forward like a sickle, on a grip of wood wound with cord, with a loop of cord to hang it up by.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Knife(Sculpt sculpt)
    {
        Curve(sculpt, 0.085f, 0.47f, (-0.3f, 1.2f), new Profile((0, 0.017f), (0.12f, 0.021f), (0.45f, 0.026f), (0.75f, 0.022f), (0.93f, 0.01f), (1, 0.001f)), 0.0058f, iron.Lit(0.1f), edge, 0.42f);
        Grip(sculpt, oak.Lit(-0.12f), -0.085f, 0.075f, 0.0175f);
        sculpt.Turned(cord, default, new Vector3(0, -0.05f, 0), new Vector3(0, 0.045f, 0), new Profile((0, 0.0185f), (0.08f, 0.0212f), (0.92f, 0.0208f), (1, 0.0185f)), null, 1, 12, 16).Wound(0.0075f, 0.06f, 0.75f);
        sculpt.Turned(iron, default, new Vector3(0, 0.066f, 0), new Vector3(0, 0.098f, 0), new Profile((0, 0.0182f), (0.25f, 0.0212f), (0.75f, 0.0202f), (1, 0.0155f)), null, 0.8f, 8, 16).Polish(0.4f, 0.5f).Ring(0.3f, 0.5f);
        Loop(sculpt, new Vector3(0, -0.082f, 0));
    }

    /// <summary>Makes the punt pole: a long shaft of worn ash, gray where the water had it, with cloth wound around it where it is held and an iron fork at its end.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Pole(Sculpt sculpt)
    {
        float top = PoleLength - 0.22f;
        Sheet shaft = sculpt.Turned(ash, default, new Vector3(0, -PoleFoot, 0), new Vector3(0, top, 0), new Profile((0, 0.012f), (0.008f, 0.0185f), (0.3f, 0.0195f), (0.7f, 0.0188f), (1, 0.0176f)), null, 1, 40, 14);
        Wood(shaft, 1.3f, 0.3f);
        shaft.Cover(ash.Toned(0.72f), (across, along, turn) => (along - 0.8f - (0.05f * grain.At(turn * 9, along * 6))) * shaft.Pace, 0.09f);
        shaft.Light((_, along, _) => -0.45f * Mathf.SmoothStep(0.9f, 1, along)).Shadow(0.015f, 0, 0.6f);

        foreach ((float from, float to, bool hasTail) in new[] { (-0.16f, 0.16f, false), (0.32f, 0.68f, true) })
        {
            Wrap(sculpt, cloth, from, to, 0.0205f);

            if (hasTail)
            {
                sculpt.Horn(cloth.Lit(-0.1f), default, [new(0.014f, to - 0.02f, 0.012f), new(0.045f, to - 0.05f, 0.03f), new(0.05f, to - 0.12f, 0.034f), new(0.038f, to - 0.18f, 0.04f)], new Profile((0, 0.012f), (0.4f, 0.017f), (0.92f, 0.013f), (1, 0.006f)), Vector3.Right, 0.16f, 12, 8).Crease(0, new Vector2(0.004f, 0.1f), new Vector2(-0.004f, 0.9f), 0.008f, 0.5f);
            }
        }

        // The shoe is driven onto the end and held by two nails, and its prongs bite into the ground of the lake.
        Sheet shoe = sculpt.Turned(iron, default, new Vector3(0, top - 0.035f, 0), new Vector3(0, top + 0.09f, 0), new Profile((0, 0.0205f), (0.05f, 0.0232f), (0.6f, 0.0225f), (0.86f, 0.0265f), (1, 0.019f)), null, 1, 14, 18);
        shoe.Polish(0.3f, 0.5f).Ring(0.12f, 0.6f).Ring(0.74f, 0.7f).Dab(-0.35f, 0.1f, new Vector2(0, 0.4f), new Vector2(0.02f, 0.3f));
        shoe.Stud(iron.Lit(0.35f), 0, new Vector2(0, 0.42f), 0.0048f).Stud(iron.Lit(0.35f), 0.5f, new Vector2(0, 0.42f), 0.0048f);
        Sheet? prongs = null;

        foreach (int side in new[] { 1, -1 })
        {
            prongs = sculpt.Horn(iron, default, [new(side * 0.006f, top + 0.07f, 0), new(side * 0.034f, top + 0.098f, 0), new(side * 0.045f, top + 0.15f, 0), new(side * 0.04f, PoleLength, 0)], new Profile((0, 0.0135f), (0.4f, 0.0135f), (0.75f, 0.0105f), (1, 0.002f)), Vector3.Right, 0.8f, 16, 12, prongs);
        }

        prongs!.Light((_, along, turn) => (0.35f * MathF.Exp(-MathF.Pow(turn / 0.07f, 2))) + (0.45f * Mathf.SmoothStep(0.72f, 1, along)) - (0.3f * Mathf.SmoothStep(0.3f, 0, along)));
    }

    /// <summary>Makes the boat mallet: a head of oak as wide as the shoulders between two bands of iron, battered at both ends, on a long haft.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Mallet(Sculpt sculpt)
    {
        float middle = 0.7f;
        float half = 0.2f;
        Sheet haft = sculpt.Turned(ash, default, new Vector3(0, -MalletFoot, 0), new Vector3(0, 0.82f, 0), new Profile((0, 0.015f), (0.015f, 0.0215f), (0.05f, 0.0225f), (0.13f, 0.0175f), (0.55f, 0.0182f), (0.98f, 0.0195f), (1, 0.017f)), null, 1, 30, 14);
        Wood(haft, 1.4f, 0.3f);
        haft.Shadow(0.86f, 0.74f, 0.55f);
        Wrap(sculpt, hide, -0.32f, -0.14f, 0.0196f);
        Wrap(sculpt, hide, -0.09f, 0.11f, 0.0192f);

        // A strip of iron runs up from the haft on either side, which keeps the head from flying off.
        foreach (int side in new[] { 1, -1 })
        {
            sculpt.Horn(iron, default, [new(side * 0.019f, middle - 0.24f, 0), new(side * 0.02f, middle - 0.17f, 0), new(side * 0.024f, middle - 0.09f, 0)], new Profile((0, 0.006f), (0.15f, 0.011f), (1, 0.012f)), Vector3.Right * side, 0.32f, 10, 8).Stud(edge, 0, new Vector2(0, 0.4f), 0.004f);
        }

        Sheet head = sculpt.Turned(oak, default, new Vector3(0, middle, -half), new Vector3(0, middle, half), new Profile((0, 0.074f), (0.015f, 0.084f), (0.05f, 0.0895f), (0.28f, 0.0925f), (0.5f, 0.094f), (0.72f, 0.0925f), (0.95f, 0.0895f), (0.985f, 0.084f), (1, 0.074f)), Vector3.Up, 0.97f, 24, 30);
        head.Light((_, along, turn) =>
        {
            float streak = grain.At(turn * 34, along * 2.2f) - 0.5f;
            float crack = MathF.Exp(-MathF.Pow((grain.At((turn * 13) + 40, along * 1.4f) - 0.5f) / 0.025f, 2));
            float end = MathF.Min(along, 1 - along);
            return (0.42f * streak) - (0.3f * crack * Mathf.SmoothStep(0.4f, 0.1f, end)) + (0.3f * MathF.Exp(-MathF.Pow((end - 0.012f) / 0.012f, 2)));
        });

        for (int knock = 0; knock < 9; knock++)
        {
            float end = knock % 2 == 0 ? 0.02f + (0.07f * grain.Roll(knock)) : 0.98f - (0.07f * grain.Roll(knock));
            head.Dab(-0.4f, grain.Roll(knock + 20), new Vector2(0, end), new Vector2(0.014f + (0.012f * grain.Roll(knock + 40)), 0.02f));
        }

        foreach (float turn in new[] { 0.06f, 0.4f, 0.72f })
        {
            head.Light((across, along, _) => 0.35f * MathF.Sin(MathF.Sqrt((across * across) + MathF.Pow((along - 0.5f) * head.Pace * 0.5f, 2)) * 700) * MathF.Exp(-((across * across) + MathF.Pow((along - 0.5f) * head.Pace * 0.5f, 2)) / 0.00035f), turn, (-0.05f, 0.05f), (0.3f, 0.7f));
        }

        // Rings of the tree show at both ends, crushed at the rim by all it has struck.
        foreach (int side in new[] { 1, -1 })
        {
            Sheet face = sculpt.Turned(oak.Lit(0.16f), default, new Vector3(0, middle, side * (half - 0.001f)), new Vector3(0, middle, side * (half + 0.0045f)), new Profile((0, 0.075f), (0.35f, 0.074f), (0.7f, 0.05f), (1, 0.0005f)), Vector3.Up, 0.97f, 8, 30);
            face.Light((_, along, turn) => (0.3f * MathF.Sin((along * 24) + (2.2f * grain.At(MathF.Abs(turn) * 9, 3 + side)))) - (0.35f * Mathf.SmoothStep(0.4f, 0.05f, along)) - (0.25f * MathF.Exp(-MathF.Pow((grain.At(turn * 11, 9 + side) - 0.5f) / 0.05f, 2))));

            Sheet band = sculpt.Turned(iron, default, new Vector3(0, middle, side * 0.112f), new Vector3(0, middle, side * 0.152f), new Profile((0, 0.0915f), (0.1f, 0.0985f), (0.9f, 0.0975f), (1, 0.0905f)), Vector3.Up, 0.97f, 8, 30);
            band.Light((across, along, turn) => (0.28f * MathF.Cos((turn - 0.03f) * MathF.Tau * 2)) + (0.35f * MathF.Exp(-MathF.Pow((MathF.Abs(along - 0.5f) - 0.4f) / 0.06f, 2))) - (0.2f * grain.At(turn * 20, along * 3)));

            foreach (float turn in new[] { 0, 0.2f, 0.4f, 0.6f, 0.8f })
            {
                band.Stud(iron.Lit(0.3f), turn, new Vector2(0, 0.5f), 0.0058f);
            }
        }

        sculpt.Ball(ash.Lit(0.1f), default, new Vector3(0, middle + 0.092f, 0), new Vector3(0.024f, 0.012f, 0.02f)).Light((across, _, _) => MathF.Abs(across) < 0.0016f ? -0.7f : 0);
    }

    /// <summary>Makes the long blade of the one who commands the strangers: slender, with a single edge and a slight bow, behind a small plain guard.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void LongBlade(Sculpt sculpt)
    {
        Curve(sculpt, 0.13f, 1.18f, (-0.07f, 0.13f), new Profile((0, 0.0155f), (0.06f, 0.0165f), (0.6f, 0.015f), (0.88f, 0.012f), (0.97f, 0.006f), (1, 0.0008f)), 0.0052f, slate, edge, 0.3f, cold);
        Bind(sculpt, -0.2f, 0.115f);
        sculpt.Turned(iron, default, new Vector3(0, 0.108f, 0), new Vector3(0, 0.122f, 0), new Profile((0, 0.028f), (0.2f, 0.041f), (0.8f, 0.041f), (1, 0.028f)), Vector3.Right, 0.72f, 6, 24).Polish(0.4f, 0.5f);
        sculpt.Turned(edge, default, new Vector3(0, 0.12f, 0), new Vector3(0, 0.155f, 0), new Profile((0, 0.02f), (0.3f, 0.019f), (1, 0.0168f)), Vector3.Right, 0.46f, 6, 18).Polish(0.4f, 0.4f);
        sculpt.Turned(iron, default, new Vector3(0, -0.226f, 0), new Vector3(0, -0.196f, 0), new Profile((0, 0.011f), (0.2f, 0.019f), (0.8f, 0.0195f), (1, 0.0165f)), Vector3.Right, 0.8f, 6, 16).Polish(0.4f, 0.5f);
    }

    /// <summary>Makes one of a pair of short blades that bow forward, with a bar over the knuckles.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void ShortBlade(Sculpt sculpt)
    {
        Curve(sculpt, 0.09f, 0.52f, (-0.28f, 0.72f), new Profile((0, 0.016f), (0.1f, 0.02f), (0.5f, 0.027f), (0.78f, 0.025f), (0.94f, 0.011f), (1, 0.001f)), 0.0055f, slate, edge, 0.35f, cold);
        Bind(sculpt, -0.085f, 0.085f);
        sculpt.Horn(iron, default, [new(0, 0.09f, 0.014f), new(0, 0.092f, -0.03f), new(0, 0.062f, -0.07f), new(0, 0, -0.082f), new(0, -0.05f, -0.066f), new(0, -0.078f, -0.02f)], new Profile((0, 0.008f), (0.3f, 0.0078f), (0.8f, 0.0066f), (1, 0.004f)), Vector3.Right, 1.5f, 26, 10).Polish(0.4f, 0.5f);
        sculpt.Turned(iron, default, new Vector3(0, 0.078f, 0), new Vector3(0, 0.1f, 0), new Profile((0, 0.02f), (0.2f, 0.024f), (0.8f, 0.023f), (1, 0.016f)), Vector3.Right, 0.66f, 6, 18).Polish(0.4f, 0.5f);
        sculpt.Turned(iron, default, new Vector3(0, -0.102f, 0), new Vector3(0, -0.078f, 0), new Profile((0, 0.008f), (0.3f, 0.0195f), (0.8f, 0.02f), (1, 0.0165f)), Vector3.Right, 0.8f, 6, 16).Polish(0.4f, 0.5f);
    }

    /// <summary>Makes the staff with which the strangers bring in what drifts by: a dark shaft that ends in a wide hook.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Hook(Sculpt sculpt)
    {
        float top = HookLength - 0.2f;
        Sheet shaft = sculpt.Turned(night.Lit(0.12f), default, new Vector3(0, -HookFoot, 0), new Vector3(0, top, 0), new Profile((0, 0.0145f), (0.6f, 0.0165f), (1, 0.0155f)), null, 1, 34, 14);
        shaft.Light((_, along, turn) => (0.14f * MathF.Sin(turn * MathF.Tau * 3)) + (0.12f * grain.At(turn * 8, along * 16)) - 0.1f);

        foreach (float ring in new[] { -0.32f, 0.28f, 0.6f })
        {
            sculpt.Turned(iron, default, new Vector3(0, ring, 0), new Vector3(0, ring + 0.03f, 0), new Profile((0, 0.0168f), (0.3f, 0.0205f), (0.7f, 0.0205f), (1, 0.0168f)), null, 1, 6, 16).Polish(0.4f, 0.5f);
        }

        Wrap(sculpt, night, -0.12f, 0.13f, 0.0172f);
        sculpt.Turned(iron, default, new Vector3(0, -HookFoot - 0.09f, 0), new Vector3(0, -HookFoot + 0.05f, 0), new Profile((0, 0.0012f), (0.5f, 0.0125f), (0.62f, 0.019f), (0.9f, 0.018f), (1, 0.016f)), null, 1, 14, 16).Polish(0.35f, 0.5f);
        sculpt.Turned(iron, default, new Vector3(0, top - 0.05f, 0), new Vector3(0, top + 0.05f, 0), new Profile((0, 0.017f), (0.12f, 0.0225f), (0.6f, 0.021f), (1, 0.0165f)), null, 1, 10, 18).Polish(0.35f, 0.5f).Ring(0.3f, 0.6f);
        Sheet bow = sculpt.Horn(slate, default, [new(0, top + 0.02f, 0), new(0, top + 0.12f, 0.018f), new(0, top + 0.2f, -0.03f), new(0, top + 0.205f, -0.125f), new(0, top + 0.12f, -0.18f), new(0, top + 0.01f, -0.16f)], new Profile((0, 0.0165f), (0.3f, 0.0185f), (0.7f, 0.0145f), (0.93f, 0.0065f), (1, 0.001f)), Vector3.Right, 0.55f, 34, 14);
        bow.Light((_, along, turn) => (0.45f * MathF.Exp(-MathF.Pow(turn / 0.06f, 2))) + (0.5f * Mathf.SmoothStep(0.78f, 1, along)) - (0.25f * MathF.Exp(-MathF.Pow((MathF.Abs(turn) - 0.25f) / 0.06f, 2))));
        bow.Line(cold, 0, 0.004f, [new(0, 0.12f), new(0, 0.7f)], false, 0.6f).Line(cold, 0.5f, 0.004f, [new(0, 0.12f), new(0, 0.7f)], false, 0.6f);
        sculpt.Horn(slate, default, [new(0, top + 0.09f, 0.012f), new(0, top + 0.15f, 0.05f), new(0, top + 0.23f, 0.062f)], new Profile((0, 0.013f), (0.5f, 0.01f), (1, 0.001f)), Vector3.Right, 0.6f, 12, 10).Light((_, along, _) => 0.5f * Mathf.SmoothStep(0.5f, 1, along));
    }

    // A blade with one edge that bows from one angle to another, in radians forward from straight up. Its back is blunt and dark, its edge honed.
    private void Curve(Sculpt sculpt, float foot, float length, (float From, float To) lean, Profile half, float thick, Paint steel, Paint honed, float hone, Paint? strip = null)
    {
        float Turned(float along)
            => Mathf.Lerp(lean.From, lean.To, along);
        float sweep = lean.To - lean.From;
        Vector3 Spine(float along)
            => new(0, foot + (length * (MathF.Sin(Turned(along)) - MathF.Sin(lean.From)) / sweep), length * (MathF.Cos(Turned(along)) - MathF.Cos(lean.From)) / sweep);
        float Aside(float turn)
        {
            float around = Mathf.PosMod(turn, 1) * 4;
            return around <= 1 ? around : around <= 3 ? 2 - around : around - 4;
        }

        Limb blade = new(
            (along, turn, ease) =>
            {
                float aside = Aside(turn);
                (float ahead, float up) = MathF.SinCos(Turned(along));
                float body = thick * MathF.Min(half[along] / half[0.1f], 1) * Math.Clamp(1 - MathF.Max((aside + 0.15f) / 1.15f, 0), 0, 1) * (aside < -0.8f ? MathF.Sqrt(MathF.Max(1 - MathF.Pow((-0.8f - aside) / 0.2f, 2), 0)) : 1);
                return Spine(along) + (new Vector3(0, -ahead, -up) * aside * (half[along] + ease)) + (Vector3.Right * (Mathf.PosMod(turn + 0.25f, 1) < 0.5f ? 1 : -1) * (body + ease));
            },
            (_, _) => default);
        Sheet sheet = sculpt.Wrap(new Shell(blade, 0, 1, 40, 24, steel) { IsClosedAtStart = true, IsClosedAtEnd = true, Fineness = 1.3f });
        sheet.Cover(honed, (_, along, turn) => (Aside(turn) - hone - (0.05f * grain.At(along * 9, 3))) * half[along], 0.0012f);
        sheet.Light((_, along, turn) =>
        {
            float aside = Aside(turn);
            float ridge = (aside - hone) * half[along];
            float slant = along + (aside * 0.04f);
            float gleam = 0.3f * (MathF.Exp(-MathF.Pow((slant - 0.66f) / 0.05f, 2)) + (0.6f * MathF.Exp(-MathF.Pow((slant - 0.52f) / 0.02f, 2))));
            return (0.4f * MathF.Exp(-MathF.Pow((ridge + 0.0015f) / 0.0016f, 2))) + gleam + (0.35f * MathF.Exp(-MathF.Pow((aside - 1) / 0.12f, 2))) - (0.4f * MathF.Exp(-MathF.Pow((aside + 1) / 0.18f, 2))) + (0.16f * (grain.At(along * 24, turn * 6) - 0.5f)) - (0.4f * Mathf.SmoothStep(0.06f, 0, along));
        });

        if (strip is { } light)
        {
            sheet.Cover(light, (_, along, turn) => MathF.Min(0.0017f - MathF.Abs((Aside(turn) + 0.42f) * half[along]), MathF.Min(along - 0.07f, 0.72f - along) * sheet.Pace), 0.0006f);
        }
    }

    // Wood that was handled for years: long streaks, a few knots, darker toward where the hands are.
    private Sheet Wood(Sheet sheet, float fine, float strength)
    {
        sheet.Light((_, along, turn) =>
        {
            float streak = grain.At((turn * 9 * fine) + (0.6f * MathF.Sin(along * 9)), along * 7) - 0.5f;
            float line = MathF.Exp(-MathF.Pow((grain.At((turn * 6 * fine) + 30, along * 4) - 0.5f) / 0.04f, 2));
            return (strength * 1.4f * streak) - (strength * line);
        });

        for (int knot = 0; knot < 5; knot++)
        {
            sheet.Dab(-0.35f, grain.Roll(knot + 7), new Vector2(0, 0.1f + (0.8f * grain.Roll(knot + 60))), new Vector2(0.006f, 0.008f));
        }

        return sheet;
    }

    // Strips of cloth or hide wound around a shaft.
    private void Wrap(Sculpt sculpt, Paint paint, float from, float to, float girth)
        => sculpt.Turned(paint, default, new Vector3(0, from, 0), new Vector3(0, to, 0), new Profile((0, girth), (0.03f, girth * 1.1f), (0.3f, girth * 1.13f), (0.6f, girth * 1.08f), (0.97f, girth * 1.12f), (1, girth)), null, 1, 16, 16)
            .Wound(0.026f, 0.3f, 0.75f)
            .Light((_, along, turn) => 0.2f * (grain.At(turn * 7, along * 9) - 0.5f));

    // A grip of wood that swells under the fingers.
    private void Grip(Sculpt sculpt, Paint paint, float from, float to, float girth)
        => Wood(sculpt.Turned(paint, default, new Vector3(0, from, 0), new Vector3(0, to, 0), new Profile((0, 0.5f * girth), (0.04f, 0.98f * girth), (0.12f, 1.12f * girth), (0.3f, 0.98f * girth), (0.7f, 1.02f * girth), (1, 0.92f * girth)), Vector3.Right, 0.86f, 14, 16), 2, 0.3f);

    // A grip bound crosswise with dark ribbon.
    private void Bind(Sculpt sculpt, float from, float to)
    {
        Sheet grip = sculpt.Turned(night, default, new Vector3(0, from, 0), new Vector3(0, to, 0), new Profile((0, 0.0162f), (0.5f, 0.0174f), (1, 0.0168f)), Vector3.Right, 0.78f, 14, 18);
        grip.Light((across, along, turn) =>
        {
            float up = along * (to - from) / 0.034f;
            float cross = MathF.Min(MathF.Abs(Mathf.PosMod(up + (turn * 2), 1) - 0.5f), MathF.Abs(Mathf.PosMod(up - (turn * 2), 1) - 0.5f));
            return (0.5f * Mathf.SmoothStep(0.1f, 0.24f, cross)) - 0.12f;
        });
    }

    // A loop of cord at the end of a grip.
    private void Loop(Sculpt sculpt, Vector3 root)
        => sculpt.Horn(cord, default, [root + new Vector3(0, 0.008f, 0), root + new Vector3(0.012f, -0.03f, 0.004f), root + new Vector3(0.018f, -0.075f, 0.012f), root + new Vector3(0.002f, -0.1f, 0.018f), root + new Vector3(-0.014f, -0.072f, 0.014f), root + new Vector3(-0.007f, -0.028f, 0.006f), root + new Vector3(0, 0.006f, 0)], new Profile((0, 0.0034f), (1, 0.0034f)), Vector3.Right, 1, 40, 8).Wound(0.006f, 0.6f, 0.6f);
}
