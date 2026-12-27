namespace Markwardt.LingeringSky;

/// <summary>The ways to wear the hair that a player can pick from, hats and helmets among them. Each is a list of locks and shapes for the hairdresser.</summary>
internal sealed class HairBook
{
    /// <summary>Lays out every way to wear the hair.</summary>
    public HairBook()
        => All =
        [
            new("Tousled", Fashion.Masculine, [], Tousled),
            new("Gale", Fashion.Masculine, [], Gale),
            new("Parted", Fashion.Masculine, [], Parted),
            new("Bob", Fashion.Feminine, [], Bob),
            new("Long", Fashion.Feminine, [], Long),
            new("Ponytail", Fashion.Feminine, [new("Tie", Dye.Crimson)], Ponytail),
            new("Pigtails", Fashion.Feminine, [new("Ties", Dye.Rose)], Pigtails),
            new("Buns", Fashion.Feminine, [new("Pins", Dye.Gold)], Buns),
            new("Crop", Fashion.Masculine, [], Crop),
            new("Braid", Fashion.Feminine, [new("Tie", Dye.Azure)], Braid),
            new("Crest", Fashion.Masculine, [], Crest),
            new("Curls", Fashion.Feminine, [], Curls),
            new("Peaked cap", Fashion.Masculine, [new("Crown", Dye.Crimson), new("Visor", Dye.Charcoal), new("Button", Dye.White)], PeakedCap),
            new("Beret", Fashion.Feminine, [new("Beret", Dye.Navy), new("Band", Dye.Gold)], Beret),
            new("Pointed hat", Fashion.Feminine, [new("Hat", Dye.Plum), new("Band", Dye.Gold), new("Buckle", Dye.Silver)], PointedHat) { Outfit = "Arcanist" },
            new("Bandana", Fashion.Masculine, [new("Cloth", Dye.Scarlet), new("Tails", Dye.Scarlet)], Bandana),
            new("Goggles", Fashion.Masculine, [new("Frames", Dye.Brown), new("Lenses", Dye.Cyan), new("Strap", Dye.Charcoal)], Goggles),
            new("Circlet", Fashion.Feminine, [new("Band", Dye.Gold), new("Gem", Dye.Cyan)], Circlet) { Outfit = "Dancer" },
            new("Sun hat", Fashion.Feminine, [new("Straw", Dye.Tan), new("Ribbon", Dye.Rose)], SunHat),
            new("Bow", Fashion.Feminine, [new("Bow", Dye.Crimson)], Bow),
            new("Knight helm", Fashion.Masculine, [new("Helm", Dye.Silver), new("Trim", Dye.Gold), new("Plume", Dye.Crimson)], KnightHelm) { Outfit = "Vanguard" },
            new("Horned helm", Fashion.Masculine, [new("Helm", Dye.Slate), new("Horns", Dye.Cream), new("Rim", Dye.Gold)], HornedHelm) { Outfit = "Ranger" },
            new("Winged helm", Fashion.Feminine, [new("Helm", Dye.White), new("Wings", Dye.Gold), new("Gem", Dye.Azure)], WingedHelm) { Outfit = "Vanguard" },
            new("Oilskin hat", Fashion.Masculine, [new("Hat", Dye.Ochre), new("Lining", Dye.Brown)], OilskinHat) { Outfit = "Oilskin" },
            new("Stationmaster's cap", Fashion.Masculine, [new("Cap", Dye.Navy), new("Band", Dye.Charcoal), new("Badge", Dye.Tan)], StationmastersCap) { Outfit = "Stationmaster" },
            new("Headscarf", Fashion.Feminine, [new("Cloth", Dye.Oat), new("Pattern", Dye.Rust)], Headscarf),
            new("Flat cap", Fashion.Masculine, [new("Cloth", Dye.Moss), new("Button", Dye.Brown)], FlatCap),
            new("Straw hat", Fashion.Masculine, [new("Straw", Dye.Oat), new("Band", Dye.Slate)], StrawHat),
            new("Mask", Fashion.Masculine, [new("Mask", Dye.White), new("Hood", Dye.Charcoal), new("Mark", Dye.Cyan)], Mask) { IsOffered = false }
        ];

    private readonly int[] sides = [1, -1];
    private readonly ((float Turn, float Height) Front, (float Turn, float Height) Back) whorl = ((0.02f, 0.985f), (0.5f, 0.96f));

    /// <summary>Every way to wear the hair.</summary>
    public IReadOnlyList<HairStyle> All { get; }

    private void Tousled(Hairdresser hair)
    {
        hair.Scalp(0.01f);
        hair.Mat((_, _) => 0.06f, 0.084f, 0.054f, 0.2f, from: 0.17f);
        Thatch(hair, 0.112f, 0.44f, 0.9f);
        Flanks(hair, 0.1f, 0.4f);
        Fringe(hair, [new(-0.142f, 0.43f, 0.76f, -0.03f), new(-0.092f, 0.52f, 0.78f, -0.02f, 0.004f), new(-0.044f, 0.45f, 0.8f, -0.02f), new(0.012f, 0.56f, 0.82f, 0, 0.006f), new(0.062f, 0.47f, 0.8f, 0.02f), new(0.108f, 0.54f, 0.78f, 0.02f, 0.004f), new(0.15f, 0.41f, 0.74f, 0.03f)]);

        foreach ((float turn, float height, Vector3 reach, float width, float bow) in new (float, float, Vector3, float, float)[]
        {
            (0.5f, 0.94f, new Vector3(0.01f, 0.012f, -0.14f), 0.07f, 0.01f), (0.4f, 0.94f, new Vector3(0.066f, 0.016f, -0.112f), 0.068f, -0.012f), (0.6f, 0.94f, new Vector3(-0.06f, 0.022f, -0.118f), 0.068f, 0.012f),
            (0.3f, 0.93f, new Vector3(0.11f, 0.022f, -0.066f), 0.068f, 0.012f), (0.7f, 0.93f, new Vector3(-0.112f, 0.016f, -0.06f), 0.068f, -0.012f), (0.2f, 0.92f, new Vector3(0.12f, 0.034f, -0.012f), 0.066f, -0.01f), (0.8f, 0.92f, new Vector3(-0.118f, 0.04f, -0.018f), 0.066f, 0.01f),
            (0.44f, 0.985f, new Vector3(0.05f, 0.064f, -0.1f), 0.07f, 0.014f), (0.6f, 0.985f, new Vector3(-0.034f, 0.076f, -0.102f), 0.07f, -0.014f), (0.12f, 0.95f, new Vector3(0.088f, 0.074f, -0.014f), 0.066f, 0.012f), (0.88f, 0.95f, new Vector3(-0.086f, 0.08f, -0.018f), 0.066f, -0.012f),
            (0.03f, 0.985f, new Vector3(0.036f, 0.108f, -0.04f), 0.07f, -0.016f), (0.95f, 0.97f, new Vector3(-0.034f, 0.1f, -0.012f), 0.066f, 0.014f), (0.09f, 0.92f, new Vector3(0.062f, 0.05f, 0.03f), 0.054f, 0.012f), (0.92f, 0.915f, new Vector3(-0.056f, 0.046f, 0.036f), 0.054f, -0.012f), (0.01f, 0.925f, new Vector3(0.022f, 0.05f, 0.05f), 0.05f, -0.01f)
        })
        {
            hair.Spike(turn, height, reach, width, new Vector3(bow, 0.012f, 0));
        }

        // The locks on top fall over the roots of the fringe.
        foreach (int side in sides)
        {
            hair.Tuft(side * 0.055f, 0.93f, side * 0.09f, 0.26f, 0.1f, 0.052f, 0.16f);
            hair.Tuft(side * 0.115f, 0.9f, side * 0.13f, 0.3f, 0.115f, 0.058f, 0.16f);
            hair.Tuft(side * 0.16f, 0.86f, side * 0.1f, 0.32f, 0.12f, 0.058f, 0.14f);
        }
    }

    // Swept back from the brow as if by a gust, with points that stand out behind.
    private void Gale(Hairdresser hair)
    {
        Vector3 crown = hair.Fit.Body.Skull(0, 1);
        hair.Scalp(0.01f);
        hair.Mat((around, _) => Mathf.Lerp(0.42f, 0.14f, Mathf.SmoothStep(0.08f, 0.36f, around)), 0.09f, 0.056f, 0.16f);
        hair.Tufts(0.41f, 0.59f, 4, 0.22f, 0.02f, 0.2f, 0.08f, 0.054f, 0.2f);
        hair.Tufts(0.34f, 0.66f, 6, 0.36f, 0.06f, 0.34f, 0.105f, 0.066f, 0.2f);
        hair.Tufts(0.36f, 0.64f, 5, 0.54f, 0.04f, 0.42f, 0.12f, 0.078f, 0.16f);
        hair.Tufts(0.35f, 0.65f, 5, 0.72f, 0.04f, 0.46f, 0.135f, 0.086f, 0.12f);
        hair.Tufts(0.36f, 0.64f, 4, 0.88f, 0.04f, 0.5f, 0.15f, 0.09f, 0.08f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.205f, 0.56f, side * 0.05f, 0.08f, 0.078f, 0.03f, 0.08f);
            hair.Tuft(side * 0.225f, 0.6f, side * 0.13f, 0.14f, 0.09f, 0.04f, 0.12f);
            hair.Tuft(side * 0.18f, 0.64f, side * 0.17f, 0.1f, 0.096f, 0.036f, 0.08f);
            hair.Tuft(side * 0.27f, 0.6f, side * 0.2f, 0.36f, 0.12f, 0.066f, 0.16f);
            hair.Tuft(side * 0.185f, 0.7f, side * 0.22f, 0.2f, 0.14f, 0.056f, 0.14f);
            hair.Tuft(side * 0.29f, 0.76f, side * 0.24f, 0.36f, 0.15f, 0.076f, 0.12f);
        }

        foreach ((float turn, float rise, Vector3 end, float width) in new (float, float, Vector3, float)[]
        {
            (0.5f, 0.03f, new Vector3(0.0f, 0.016f, -0.2f), 0.084f), (0.42f, 0.03f, new Vector3(0.07f, 0.004f, -0.17f), 0.08f), (0.58f, 0.03f, new Vector3(-0.07f, 0.0f, -0.175f), 0.08f)
        })
        {
            hair.Sweep(turn, 0.985f, (turn, 0.93f, rise), crown + end, width, 0.42f);
        }

        foreach ((float turn, float over, Vector3 end, float width) in new (float, float, Vector3, float)[]
        {
            (0.145f, 0.05f, new Vector3(0.118f, 0.0f, -0.15f), 0.07f), (-0.145f, 0.05f, new Vector3(-0.116f, 0.008f, -0.145f), 0.07f),
            (0.105f, 0.054f, new Vector3(0.086f, 0.044f, -0.155f), 0.074f), (-0.105f, 0.054f, new Vector3(-0.084f, 0.05f, -0.15f), 0.074f),
            (0.056f, 0.058f, new Vector3(0.046f, 0.078f, -0.135f), 0.076f), (-0.056f, 0.058f, new Vector3(-0.05f, 0.074f, -0.14f), 0.076f), (0.002f, 0.062f, new Vector3(-0.004f, 0.1f, -0.115f), 0.08f)
        })
        {
            hair.Sweep(turn, 0.8f, (turn * 1.15f, 0.95f, over), crown + end, width, 0.4f);
        }

        hair.Lock(0.026f, (0.035f, 0.83f, 0.022f), (0.055f, 0.72f, 0.03f), (0.07f, 0.5f, 0.016f));
        hair.Lock(0.02f, (0.05f, 0.82f, 0.022f), (0.084f, 0.7f, 0.028f), (0.1f, 0.56f, 0.016f));
    }

    // Smooth hair that falls to the jaw, most of it to one side of the parting.
    private void Parted(Hairdresser hair)
    {
        hair.Scalp(0.016f);
        hair.Loosen(new Profile((0.17f, 0.12f), (0.24f, 0.06f), (0.5f, -0.08f)), 0.72f);
        hair.Comb(((-0.08f, 0.87f), (-0.3f, 0.95f)), 0.012f, hair.Cut(0.24f, 0.76f, 15, new Profile((0.24f, 0.06f), (0.5f, -0.08f)), 0.24f), false, 0.75f, tone: -0.2f);
        hair.Comb(
            ((-0.08f, 0.87f), (-0.3f, 0.95f)),
            0.021f,
            [
                new(-0.01f, 0.54f, 0.72f, 0.05f, 0.004f), new(0.036f, 0.46f, 0.7f, 0.07f), new(0.085f, 0.42f, 0.66f, 0.075f, 0.003f), new(0.132f, 0.28f, 0.6f, 0.07f), new(0.172f, 0.12f, 0.44f, 0.05f, 0.003f), new(0.212f, 0.16f, 0.4f, 0.03f),
                .. hair.Cut(0.26f, 0.77f, 11, new Profile((0.2f, 0.16f), (0.35f, 0.1f), (0.5f, 0.04f)), 0.28f, 1, 0.006f),
                new(0.815f, 0.1f, 0.4f, -0.01f), new(0.852f, 0.24f, 0.56f, -0.02f, 0.003f), new(0.885f, 0.44f, 0.7f, -0.02f)
            ],
            true,
            0.7f);
    }

    // A smooth cut to the jaw with a level fringe, whose ends turn inward.
    private void Bob(Hairdresser hair)
    {
        hair.Scalp(0.016f);
        hair.Loosen(new Profile((0.15f, 0.1f), (0.19f, 0.03f), (0.5f, 0.04f)), 0.6f, 0.6f);
        hair.Comb(whorl, 0.014f, hair.Cut(0.2f, 0.8f, 12, new Profile((0.2f, 0.08f), (0.5f, 0.04f)), 0.12f, 1, -0.008f), false, 0.75f, tone: -0.2f);
        Bobbed(hair, [.. hair.Cut(0, 0.112f, 4, new Profile((0, 0.56f), (0.12f, 0.54f)), 0.11f, 0.7f)], [.. hair.Cut(0.888f, 0.963f, 3, new Profile((0, 0.56f), (0.12f, 0.54f)), 0.11f, 0.7f)]);
    }

    // The outer hair of a bob around the fringe on the left and that on the right.
    private void Bobbed(Hairdresser hair, IReadOnlyList<Tress> left, IReadOnlyList<Tress> right)
        => hair.Comb(
            whorl,
            0.023f,
            [
                .. left, new(0.15f, 0.12f, 0.42f, 0.01f, 0.002f, -0.006f), new(0.19f, 0.03f, 0.26f, 0, 0, -0.012f),
                .. hair.Cut(0.235f, 0.765f, 10, new Profile((0.2f, 0.03f), (0.5f, 0.05f)), 0.14f, 0.7f, -0.014f),
                new(0.81f, 0.03f, 0.26f, 0, 0, -0.012f), new(0.85f, 0.12f, 0.42f, -0.01f, 0.002f, -0.006f), .. right
            ],
            true,
            0.55f);

    // Down to the middle of the back, parted a little off the middle.
    private void Long(Hairdresser hair)
    {
        Flowing(hair, ((0.035f, 0.87f), (0.5f, 0.95f)), -1.15f, -0.4f);
        Side(hair, 0.035f);
    }

    private void Ponytail(Hairdresser hair)
    {
        Vector3 knot = hair.Fit.Body.Skull(0.5f, 0.82f, 0.03f);
        hair.Scalp(0.014f);
        hair.Draw(hair.Hairline(), (0.5f, 0.82f), 0.022f, 0.024f);
        hair.Ball(knot, new Vector3(0.03f, 0.03f, 0.022f), hair.Fit.Trim(0)).Ribs(0, 1, 0.012f, 0.4f);
        hair.Tail(knot + new Vector3(0, 0, -0.012f), knot + new Vector3(0, -0.44f, -0.13f), 0.125f, new Vector3(0, 0.045f, -0.085f), 10);
        Fringe(hair, [new(-0.128f, 0.42f, 0.76f, -0.03f), new(-0.08f, 0.52f, 0.79f, -0.02f, 0.003f), new(-0.03f, 0.57f, 0.8f, -0.01f), new(0.024f, 0.49f, 0.8f, 0.02f, 0.003f), new(0.076f, 0.54f, 0.78f, 0.03f), new(0.124f, 0.4f, 0.76f, 0.04f)]);
        Temples(hair, 0.1f, 0.03f);
    }

    private void Pigtails(Hairdresser hair)
    {
        hair.Scalp(0.014f);

        foreach (int side in sides)
        {
            Vector3 knot = hair.Fit.Body.Skull(side * 0.3f, 0.76f, 0.026f);
            hair.Draw(hair.Hairline(side), (side * 0.3f, 0.76f), 0.02f, 0.022f, 11);
            hair.Ball(knot, new Vector3(0.026f, 0.028f, 0.028f), hair.Fit.Trim(0)).Ribs(0, 1, 0.012f, 0.4f);
            hair.Tail(knot + new Vector3(side * 0.012f, 0, 0), knot + new Vector3(side * 0.11f, -0.4f, -0.05f), 0.12f, new Vector3(side * 0.07f, 0.03f, 0), 9);
        }

        Fringe(hair, [new(-0.138f, 0.44f, 0.74f, -0.02f), new(-0.092f, 0.53f, 0.76f, -0.02f, 0.003f), new(-0.046f, 0.565f, 0.77f, -0.01f), new(0, 0.53f, 0.78f, 0, 0.003f), new(0.046f, 0.565f, 0.77f, 0.01f), new(0.092f, 0.53f, 0.76f, 0.02f, 0.003f), new(0.138f, 0.44f, 0.74f, 0.02f)]);
        Temples(hair, 0.08f, 0.028f);
    }

    private void Buns(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        hair.Scalp(0.014f);

        foreach (int side in sides)
        {
            Vector3 bun = fit.Body.Skull(side * 0.23f, 0.92f, 0.046f);
            hair.Draw(hair.Hairline(side), (side * 0.23f, 0.92f), 0.02f, 0.018f, 11);
            Sheet coil = hair.Ball(bun, new Vector3(0.06f, 0.056f, 0.06f));
            coil.Light((_, along, turn) =>
            {
                float place = Mathf.PosMod((turn * 2) + (along * 3.2f), 1);
                return 0.2f + (0.3f * MathF.Sin(MathF.PI * place)) - (0.75f * MathF.Exp(-MathF.Pow(MathF.Min(place, 1 - place) / 0.09f, 2)));
            });
            Vector3 stem = bun - (fit.Body.SkullFacing(side * 0.23f, 0.92f) * 0.034f);
            hair.Turned(fit.Trim(0), 0, [(-0.009f, 0.05f, 0.05f), (0, 0.056f, 0.056f), (0.009f, 0.05f, 0.05f)], 0.008f, middle: stem, roll: side * -0.72f);
            hair.Lock(0.03f, (side * 0.155f, 0.74f, 0.012f), (side * 0.186f, 0.4f, 0.028f), (side * 0.184f, 0.1f, 0.022f), (side * 0.19f, -0.16f, 0.034f));
        }

        Fringe(hair, [new(-0.12f, 0.5f, 0.75f, -0.02f), new(-0.076f, 0.555f, 0.76f, -0.02f, 0.003f), new(-0.03f, 0.58f, 0.77f, -0.02f), new(0.016f, 0.55f, 0.78f, 0, 0.003f), new(0.064f, 0.575f, 0.77f, 0.01f), new(0.112f, 0.49f, 0.75f, 0.02f)]);
    }

    // Short all over, with a front that stands up.
    private void Crop(Hairdresser hair)
    {
        hair.Scalp(0.008f);
        hair.Mat((around, _) => Mathf.Lerp(0.46f, 0.08f, Mathf.SmoothStep(0.06f, 0.32f, around)), 0.062f, 0.04f, 0.18f);
        hair.Tufts(0.385f, 0.615f, 7, 0.24f, 0, 0.14f, 0.066f, 0.034f);
        hair.Tufts(0.335f, 0.665f, 9, 0.35f, 0.03f, 0.2f, 0.074f, 0.038f);
        hair.Tufts(0.31f, 0.69f, 10, 0.48f, 0.05f, 0.26f, 0.08f, 0.042f);
        hair.Tufts(0.27f, 0.73f, 11, 0.61f, 0.07f, 0.3f, 0.086f, 0.046f);
        hair.Tufts(0.22f, 0.78f, 12, 0.74f, 0.1f, 0.36f, 0.09f, 0.048f);
        hair.Tufts(0.18f, 0.82f, 10, 0.87f, 0.13f, 0.44f, 0.094f, 0.052f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.2f, 0.56f, side * 0.03f, 0.06f, 0.07f, 0.028f);
            hair.Tuft(side * 0.225f, 0.63f, side * 0.1f, 0.14f, 0.076f, 0.034f);
            hair.Tuft(side * 0.18f, 0.7f, side * 0.14f, 0.2f, 0.084f, 0.038f);
        }

        foreach ((float turn, float height, float rise, float lean) in new[] { (0.5f, 0.97f, 0.06f, -0.05f), (0.3f, 0.96f, 0.064f, -0.028f), (0.7f, 0.96f, 0.062f, -0.03f), (0.14f, 0.95f, 0.066f, -0.004f), (0.86f, 0.95f, 0.064f, -0.006f), (0, 0.95f, 0.072f, -0.012f), (0.145f, 0.8f, 0.052f, 0.018f), (-0.145f, 0.8f, 0.05f, 0.018f), (0.1f, 0.835f, 0.066f, 0.024f), (-0.1f, 0.835f, 0.062f, 0.026f), (0.052f, 0.85f, 0.076f, 0.026f), (-0.052f, 0.85f, 0.07f, 0.028f), (0, 0.855f, 0.082f, 0.022f) })
        {
            hair.Spike(turn, height, new Vector3((MathF.Sin(turn * MathF.Tau) * 0.034f) + 0.012f, rise * 1.12f, lean), 0.046f, new Vector3(-0.006f, 0, 0.008f), 0.46f);
        }
    }

    private void Braid(Hairdresser hair)
    {
        Vector3 knot = hair.Fit.Body.Skull(0.5f, 0.24f, 0.024f);
        hair.Scalp(0.014f);
        hair.Draw(OverTheEars(hair), (0.5f, 0.24f), 0.024f, 0.02f, 17);
        hair.Braid(knot, knot + new Vector3(0, -0.52f, -0.06f), 0.082f, hair.Fit.Trim(0));
        Side(hair, 0.045f);
        Temples(hair, 0.02f, 0.03f);
    }

    // A crest of tall points from the brow to the nape between closely cropped sides.
    private void Crest(Hairdresser hair)
    {
        hair.Scalp(0.007f);
        hair.Mat((around, height) => Mathf.Lerp(0.34f, 0.2f, Mathf.SmoothStep(0.2f, 0.4f, around)) + (0.1f * Mathf.SmoothStep(0.6f, 0.9f, height)), 0.056f, 0.034f, 0.05f, curl: 0.02f, thick: 0.3f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.2f, 0.54f, side * 0.01f, 0.02f, 0.06f, 0.03f, 0, 0.3f);
        }

        (float Turn, float Height, Vector3 Reach, float Width)[] points =
        [
            (0.5f, 0.3f, new Vector3(0, -0.062f, -0.07f), 0.056f), (0.5f, 0.46f, new Vector3(0, -0.04f, -0.105f), 0.064f), (0.5f, 0.62f, new Vector3(0, -0.004f, -0.13f), 0.072f), (0.5f, 0.77f, new Vector3(0, 0.044f, -0.132f), 0.078f),
            (0.5f, 0.9f, new Vector3(0, 0.094f, -0.108f), 0.084f), (0.5f, 0.98f, new Vector3(0, 0.134f, -0.066f), 0.088f), (0, 0.96f, new Vector3(0, 0.146f, -0.012f), 0.086f), (0, 0.89f, new Vector3(0, 0.122f, 0.032f), 0.078f), (0, 0.83f, new Vector3(0, 0.08f, 0.056f), 0.066f)
        ];

        foreach ((float turn, float height, Vector3 reach, float width) in points)
        {
            foreach (int side in sides)
            {
                hair.Spike(turn + (side * (turn == 0 ? 0.09f : -0.075f)), height - 0.05f, (reach * 0.56f) + new Vector3(side * 0.058f, 0, 0), width * 0.86f, new Vector3(side * 0.008f, 0, 0), 0.5f);
                hair.Spike(turn + (side * (turn == 0 ? 0.045f : -0.036f)), height - 0.015f, (reach * 0.8f) + new Vector3(side * 0.034f, 0, 0), width * 0.92f, new Vector3(side * 0.008f, 0, 0), 0.5f);
            }

            hair.Spike(turn, height, reach, width, default, 0.72f);
        }

        hair.Lock(0.026f, (0.02f, 0.84f, 0.012f), (0.045f, 0.74f, 0.03f), (0.05f, 0.56f, 0.02f));
    }

    // Loose waves to the shoulders.
    private void Curls(Hairdresser hair)
    {
        hair.Scalp(0.018f);
        hair.Loosen(new Profile((0.158f, 0.16f), (0.2f, -0.05f), (0.5f, -0.18f)), 0.45f, 0.6f);
        hair.Comb(whorl, 0.014f, hair.Cut(0.2f, 0.8f, 15, new Profile((0.2f, -0.06f), (0.5f, -0.18f)), 0.24f, 1, 0.012f), false, 0.55f, 0.007f, tone: -0.2f);
        hair.Comb(
            ((-0.03f, 0.88f), (0.5f, 0.96f)),
            0.031f,
            [
                new(0.045f, 0.57f, 0.74f, 0.05f, 0.002f, 0.01f), new(0.105f, 0.48f, 0.68f, 0.06f, 0, 0.01f), new(0.158f, 0.18f, 0.44f, 0.04f, 0.004f, 0.016f), new(0.2f, -0.02f, 0.24f, 0.02f, 0, 0.022f),
                .. hair.Cut(0.25f, 0.75f, 10, new Profile((0.2f, -0.04f), (0.5f, -0.02f)), 0.26f, 1, 0.024f),
                new(0.8f, -0.02f, 0.24f, -0.02f, 0, 0.022f), new(0.842f, 0.18f, 0.44f, -0.03f, 0.004f, 0.016f), new(0.888f, 0.5f, 0.7f, -0.04f, 0, 0.01f), new(0.935f, 0.6f, 0.76f, -0.02f, 0.004f, 0.008f)
            ],
            true,
            0.4f,
            0.0095f);
    }

    // A cap with a visor over short hair, brushed back at the sides, that flicks out under its edge.
    private void PeakedCap(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint crown = fit.Trim(0);
        Profile edge = new((0, 0.73f), (0.15f, 0.71f), (0.3f, 0.63f), (0.5f, 0.56f));
        hair.Press(edge, 0.009f);
        hair.Scalp(0.006f);
        hair.Mat((around, _) => Mathf.Lerp(0.2f, 0.04f, Mathf.SmoothStep(0.25f, 0.45f, around)), 0.07f, 0.042f, 0.1f);
        hair.Tufts(0.32f, 0.68f, 9, 0.4f, 0.03f, 0.2f, 0.086f, 0.044f, 0.5f);
        hair.Tufts(0.37f, 0.63f, 7, 0.26f, 0.02f, 0.12f, 0.076f, 0.04f, 0.42f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.2f, 0.56f, side * 0.04f, 0.05f, 0.075f, 0.032f, 0.05f);
            hair.Tuft(side * 0.245f, 0.6f, side * 0.15f, 0.13f, 0.095f, 0.044f, 0.2f);
            hair.Tuft(side * 0.29f, 0.53f, side * 0.12f, 0.17f, 0.09f, 0.044f, 0.3f);
        }

        Fringe(hair, [new(0.05f, 0.62f, 0.75f, 0.03f), new(0.088f, 0.55f, 0.74f, 0.045f, 0.003f), new(0.124f, 0.47f, 0.72f, 0.04f)], 0.011f);
        Sheet cap = hair.Cover(crown, 0.021f, edge, 0.008f, 0.014f);

        foreach (float turn in new[] { 0.125f, 0.25f, 0.375f, 0.5f, 0.625f, 0.75f, 0.875f })
        {
            cap.Seam(turn, [new(0, 0.1f), new(0, 1)], false, 0.6f);
        }

        cap.Chevrons(fit.Trim(2), 0, new Vector2(0, 0.42f), 0.07f).Trim(crown.Lit(-0.35f), 0.016f, Edges.Start).Stud(crown.Lit(-0.6f), 0.18f, new Vector2(0, 0.62f), 0.005f).Stud(crown.Lit(-0.6f), 0.82f, new Vector2(0, 0.62f), 0.005f);
        Paint polish = fit.Trim(1);
        Sheet visor = hair.Brim(polish, polish.Lit(-0.5f), edge, 0.018f, new Profile((0, 0.092f), (0.08f, 0.084f), (0.15f, 0.052f), (0.2f, 0.004f)), new Profile((0, 0.02f), (0.1f, 0.026f), (0.2f, 0.004f)), 0.2f);
        visor.Ring(0.62f, 0.5f).Ring(0.8f, 0.5f).Trim(polish.Lit(-0.4f), 0.006f, Edges.End).Dab(0.3f, 0, new Vector2(0, 0.6f), new Vector2(0.07f, 0.35f));
        hair.Ball(fit.Body.Skull(0, 1, 0.037f), new Vector3(0.015f, 0.008f, 0.015f), fit.Trim(2));
    }

    // A beret worn to one side over a bob, whose fringe is swept to the other.
    private void Beret(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Vector3 middle = hair.Brow + new Vector3(0.009f, 0.028f, -0.004f);
        hair.Press(turn => 0.83f - (0.09f * MathF.Sin(turn * MathF.Tau)), 0.012f);
        hair.Scalp(0.006f);
        hair.Loosen(new Profile((0.15f, 0.1f), (0.19f, 0.03f), (0.5f, 0.02f)), 0.6f, 0.6f);
        hair.Comb(whorl, 0.013f, hair.Cut(0.2f, 0.8f, 12, new Profile((0.2f, 0.06f), (0.5f, 0.02f)), 0.12f, 1, -0.006f), false, 0.75f, tone: -0.2f);
        Bobbed(hair, [new(0.03f, 0.6f, 0.74f, -0.05f), new(0.075f, 0.56f, 0.73f, -0.04f, 0.003f), new(0.115f, 0.4f, 0.7f, -0.01f)], [new(0.885f, 0.36f, 0.66f, -0.06f, 0.003f), new(0.93f, 0.5f, 0.71f, -0.07f), new(0.975f, 0.56f, 0.74f, -0.065f, 0.003f)]);
        Sheet beret = hair.Turned(fit.Trim(0), 0.2f, [(-0.004f, 0.1f, 0.11f), (0.012f, 0.138f, 0.146f), (0.036f, 0.151f, 0.158f), (0.062f, 0.12f, 0.127f), (0.078f, 0.05f, 0.054f), (0.081f, 0, 0)], middle: middle, roll: -0.26f);
        beret.Light((_, along, _) => (-0.45f * Mathf.SmoothStep(0.36f, 0.05f, along)) + (0.24f * MathF.Exp(-MathF.Pow((along - 0.62f) / 0.14f, 2)))).Gathers(0.12f, 0.42f, 0.05f, 0.35f);
        hair.Turned(fit.Trim(1), 0.2f, [(-0.014f, 0.099f, 0.108f), (0.004f, 0.104f, 0.113f)], 0.008f, middle: middle, roll: -0.26f).Ring(0.18f, 0.5f).Ring(0.82f, 0.5f);
        Basis lean = new Basis(Vector3.Back, -0.26f) * new Basis(Vector3.Right, -0.2f);
        hair.Ball(middle + (lean * new Vector3(0, 0.088f, 0)), new Vector3(0.007f, 0.014f, 0.007f), fit.Trim(0));
        hair.Ball(middle + (lean * new Vector3(0.094f, 0.024f, 0.119f)), new Vector3(0.016f, 0.016f, 0.011f), fit.Trim(1));
    }

    private void PointedHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint hat = fit.Trim(0);
        Vector3 middle = hair.Brow + new Vector3(0, 0.022f, -0.004f);
        hair.Press(new Profile((0, 0.74f), (0.5f, 0.66f)), 0.012f);
        Flowing(hair, ((0, 0.87f), (0.5f, 0.95f)), -0.85f, -0.5f, 0.008f);
        Curtains(hair, 0.34f);
        Sheet brim = hair.Turned(hat, 0.16f, [(-0.03f, 0.268f, 0.276f), (-0.014f, 0.235f, 0.243f), (0.004f, 0.17f, 0.18f), (0.016f, 0.118f, 0.128f), (0.026f, 0.1f, 0.11f)], 0.008f, hat.Lit(-0.6f), middle: middle);
        brim.Trim(hat.Lit(-0.45f), 0.013f, Edges.Start).Rumple(0.1f, new Vector2(0, 0.4f), new Vector2(0.3f, 0.2f), 4, 0.2f, 0.1f, 0.3f, 0.022f).Rumple(0.6f, new Vector2(0, 0.4f), new Vector2(0.3f, 0.2f), 4, 0.2f, 0.1f, 0.3f, 0.022f);
        Vector3 root = middle + new Vector3(0, 0.006f, -0.002f);
        Sheet cone = hair.Horn(hat, [root, root + new Vector3(0.002f, 0.12f, -0.018f), root + new Vector3(0.008f, 0.22f, -0.05f), root + new Vector3(0.02f, 0.285f, -0.115f), root + new Vector3(0.036f, 0.29f, -0.19f)], 0.25f, 1.06f, Vector3.Back);
        cone.Light((_, along, _) => 0.12f - (0.3f * along)).Rumple(0.25f, new Vector2(0, 0.42f), new Vector2(0.06f, 0.16f), 4, 0.12f, 0.3f, 0.5f, 0.016f).Rumple(0.7f, new Vector2(0, 0.42f), new Vector2(0.06f, 0.16f), 4, 0.12f, -0.3f, 0.5f, 0.016f).Rumple(0, new Vector2(0, 0.45f), new Vector2(0.05f, 0.14f), 3, 0.1f, 0.2f, 0.45f, 0.015f);
        hair.Turned(fit.Trim(1), 0.16f, [(0.018f, 0.134f, 0.142f), (0.05f, 0.126f, 0.134f)], 0.007f, middle: middle).Ring(0.16f, 0.5f).Ring(0.84f, 0.5f);
        Sheet buckle = hair.Ball(middle + new Vector3(0, 0.055f, 0.126f), new Vector3(0.03f, 0.026f, 0.011f), fit.Trim(2) with { Gloss = 0.4f });
        buckle.Cover(fit.Trim(1).Lit(-0.5f), (across, along, turn) => MathF.Abs(turn) < 0.25f ? 0.012f - MathF.Max(MathF.Abs(across), MathF.Abs(along - 0.5f) * 0.05f) : -1);
    }

    // A cloth tied behind over shaggy hair that reaches the collar, with a lock over one eye.
    private void Bandana(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint cloth = fit.Trim(0);
        Paint tails = fit.Trim(1);
        Profile edge = new((0, 0.735f), (0.12f, 0.715f), (0.2f, 0.67f), (0.35f, 0.55f), (0.5f, 0.45f));
        hair.Press(edge, 0.006f);
        hair.Scalp(0.004f);
        hair.Loosen(new Profile((0.206f, 0.2f), (0.23f, 0.12f), (0.5f, -0.06f)), 0.75f);
        hair.Comb(whorl, 0.01f, hair.Cut(0.23f, 0.77f, 11, new Profile((0.23f, 0.12f), (0.5f, -0.06f)), 0.26f, 1, 0.006f), false, 0.8f, tone: -0.2f);
        hair.Comb(whorl, 0.019f, [new(0.172f, 0.34f, 0.58f, 0.01f), new(0.206f, 0.2f, 0.48f, 0.01f, 0.003f), .. hair.Cut(0.25f, 0.75f, 9, new Profile((0.24f, 0.16f), (0.5f, 0.02f)), 0.3f, 1.2f, 0.026f), new(0.794f, 0.2f, 0.48f, -0.01f, 0.003f), new(0.828f, 0.34f, 0.58f, -0.01f)], false, 0.7f);
        Fringe(hair, [new(-0.14f, 0.42f, 0.7f, -0.03f, 0.003f), new(-0.1f, 0.4f, 0.71f, -0.05f), new(-0.056f, 0.47f, 0.72f, -0.05f, 0.003f), new(-0.012f, 0.57f, 0.73f, -0.03f), new(0.13f, 0.46f, 0.7f, 0.02f)], 0.013f);
        Sheet cover = hair.Cover(cloth, 0.013f, edge, 0.005f, 0.006f);
        cover.Trim(cloth.Lit(-0.4f), 0.02f, Edges.Start).Ring(0.13f, 0.6f);

        for (int spot = 0; spot < 14; spot++)
        {
            cover.Stud(cloth.Lit(0.55f), spot / 14f, new Vector2(0, spot % 2 == 0 ? 0.32f : 0.56f), 0.0075f);
        }

        // Folds run together to the knot, and the band over the brow is rolled.
        foreach (int side in sides)
        {
            cover.Crease(0.5f, new Vector2(side * 0.012f, 0.04f), new Vector2(side * 0.12f, 0.24f), 0.012f, side * 0.5f, 0.01f).Crease(0.5f, new Vector2(side * 0.01f, 0.05f), new Vector2(side * 0.07f, 0.42f), 0.012f, side * -0.45f, 0.01f).Crease(0.5f, new Vector2(side * 0.02f, 0.03f), new Vector2(side * 0.19f, 0.16f), 0.01f, side * -0.4f, 0.008f);
        }

        hair.Band(cloth, new Profile([.. edge.Places.Select(place => (place, edge[place] + 0.02f))]), 0.022f, 0.0145f, 0.007f).Ring(0.34f, 0.5f).Ring(0.68f, 0.5f);
        Vector3 knot = fit.Body.Skull(0.5f, 0.46f, 0.026f);
        hair.Ball(knot, new Vector3(0.022f, 0.018f, 0.015f), tails).Crease(0, new Vector2(-0.006f, 0.1f), new Vector2(0.004f, 0.9f), 0.006f, 0.5f);

        foreach (int side in sides)
        {
            Vector3 end = knot + new Vector3(side * 0.08f, side > 0 ? -0.23f : -0.17f, -0.075f);
            hair.Strand([knot, knot + new Vector3(side * 0.034f, -0.035f, -0.035f), knot + new Vector3(side * 0.055f, -0.12f, -0.06f), end], 0.056f, 0.16f, Vector3.Forward, hair.Chain(knot, end, 0.4f), tails, 0.7f, true);
        }
    }

    // Goggles pushed up over the brow. Their strap lies on the head: above it the hair stands up, and below it falls out from under it.
    private void Goggles(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint frames = fit.Trim(0) with { Gloss = 0.2f };
        Paint strap = fit.Trim(2);
        Profile way = new((0, 0.775f), (0.12f, 0.75f), (0.25f, 0.675f), (0.38f, 0.6f), (0.5f, 0.57f));
        hair.Scalp(0.006f);

        // What hangs down is laid on first and pressed under the strap, then what stands up is rooted above it.
        hair.Press(way, 0.007f);
        hair.Mat((_, _) => 0.05f, 0.078f, 0.05f, 0.16f, from: 0.17f);
        hair.Tufts(0.4f, 0.6f, 5, 0.22f, 0, 0.16f, 0.09f, 0.046f, 0.16f);
        hair.Tufts(0.34f, 0.66f, 8, 0.36f, 0.03f, 0.27f, 0.105f, 0.054f, 0.18f);
        hair.Tufts(0.3f, 0.7f, 8, 0.5f, 0.05f, 0.3f, 0.11f, 0.058f, 0.2f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.198f, 0.56f, side * 0.02f, 0.06f, 0.085f, 0.034f, 0.08f);
            hair.Tuft(side * 0.24f, 0.585f, side * 0.1f, 0.22f, 0.1f, 0.05f, 0.18f);
        }

        Fringe(hair, [new(-0.14f, 0.44f, 0.7f, -0.02f, 0.003f), new(-0.098f, 0.5f, 0.72f, -0.03f), new(-0.05f, 0.55f, 0.73f, -0.02f, 0.003f), new(0.004f, 0.5f, 0.73f, 0.01f), new(0.056f, 0.56f, 0.73f, 0.02f, 0.003f), new(0.102f, 0.48f, 0.72f, 0.03f), new(0.142f, 0.43f, 0.7f, 0.02f)], 0.012f);

        foreach ((float height, int spikes, float length, float width, float lift) in new[] { (0.72f, 9, 0.088f, 0.05f, 0.5f), (0.82f, 9, 0.1f, 0.054f, 0.56f), (0.92f, 7, 0.108f, 0.056f, 0.66f) })
        {
            hair.Tufts(height < 0.8f ? 0.29f : 0.14f, height < 0.8f ? 0.71f : 0.86f, spikes, height, height < 0.8f ? 0.24f : 0.3f, lift, length, width, 0.12f);
        }

        foreach ((float turn, float height, Vector3 reach, float width) in new (float, float, Vector3, float)[]
        {
            (0.075f, 0.9f, new Vector3(0.05f, 0.084f, -0.012f), 0.056f), (-0.075f, 0.9f, new Vector3(-0.054f, 0.078f, -0.014f), 0.056f), (0, 0.905f, new Vector3(0.006f, 0.1f, 0.002f), 0.058f),
            (0.2f, 0.97f, new Vector3(0.046f, 0.1f, -0.036f), 0.06f), (0.8f, 0.97f, new Vector3(-0.044f, 0.106f, -0.032f), 0.06f), (0.5f, 0.99f, new Vector3(0.004f, 0.108f, -0.06f), 0.062f)
        })
        {
            hair.Spike(turn, height, reach, width, new Vector3(0, 0.006f, 0.01f));
        }

        hair.Band(strap, way, 0.026f, 0.013f, 0.005f).Ring(0.18f, 0.5f).Ring(0.82f, 0.5f);

        foreach (int side in sides)
        {
            hair.Band(frames, way, 0.032f, 0.0145f, 0.005f, (side * 0.255f) - 0.009f, (side * 0.255f) + 0.009f);
            hair.Glass(side * 0.066f, 0.79f, 0.036f, 0.034f, strap.Lit(-0.15f), frames, fit.Trim(1) with { Gloss = 0.6f, Glow = 0.12f });
        }

        // The bridge between the glasses.
        hair.Band(frames, way, 0.016f, 0.019f, 0.007f, -0.022f, 0.022f);
    }

    // A ring of gold over long sleek hair with a parting in the middle.
    private void Circlet(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint band = fit.Trim(0) with { Gloss = 0.35f };
        Profile way = new((0, 0.755f), (0.15f, 0.74f), (0.3f, 0.7f), (0.5f, 0.67f));
        hair.Press(way, 0.024f, 0.02f);
        Flowing(hair, ((0, 0.88f), (0.5f, 0.95f)), -1.05f, -0.45f);
        Curtains(hair, 0.3f);
        hair.Band(band, way, 0.013f, 0.0285f, 0.007f).Ring(0.5f, 0.5f);
        Vector3 brow = fit.Body.Skull(0, 0.755f, 0.031f);

        foreach (int side in sides)
        {
            hair.Horn(band, [fit.Body.Skull(side * 0.012f, 0.765f, 0.03f), fit.Body.Skull(side * 0.04f, 0.81f, 0.032f), fit.Body.Skull(side * 0.064f, 0.875f, 0.035f)], 0.014f, 0.5f, Vector3.Back);
            hair.Horn(band, [fit.Body.Skull(side * 0.018f, 0.755f, 0.031f), fit.Body.Skull(side * 0.05f, 0.772f, 0.032f), fit.Body.Skull(side * 0.09f, 0.79f, 0.033f)], 0.011f, 0.5f, Vector3.Back);
        }

        hair.Ball(brow, new Vector3(0.016f, 0.021f, 0.009f), band);
        hair.Ball(brow + (fit.Body.SkullFacing(0, 0.755f) * 0.005f), new Vector3(0.011f, 0.0155f, 0.009f), fit.Trim(1) with { Gloss = 0.5f, Glow = 0.3f });
    }

    private void SunHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint straw = fit.Trim(0);
        Paint ribbon = fit.Trim(1);
        Vector3 middle = hair.Brow + new Vector3(0, 0.024f, -0.002f);
        hair.Press(new Profile((0, 0.74f), (0.5f, 0.66f)), 0.012f);
        hair.Scalp(0.006f);

        // Two loose tails, tied low behind the ears, that lie in front of the shoulders.
        foreach (int side in sides)
        {
            hair.Draw(hair.Hairline(side), (side * 0.31f, 0.36f), 0.014f, 0.016f, 11);
            Vector3 tie = fit.Body.Skull(side * 0.31f, 0.36f, 0.022f);
            hair.Ball(tie, new Vector3(0.018f, 0.014f, 0.018f), ribbon).Ribs(0, 1, 0.01f, 0.4f);
            hair.Tail(tie + new Vector3(0, -0.004f, 0), tie + new Vector3(side * 0.035f, -0.31f, 0.06f), 0.074f, new Vector3(side * 0.026f, 0.01f, -0.004f), 7);
        }

        Fringe(hair, [new(-0.12f, 0.46f, 0.72f, -0.03f), new(-0.072f, 0.555f, 0.74f, -0.02f, 0.003f), new(-0.024f, 0.6f, 0.75f, -0.01f), new(0.024f, 0.57f, 0.75f, 0.01f, 0.003f), new(0.072f, 0.54f, 0.74f, 0.02f), new(0.12f, 0.45f, 0.72f, 0.03f)], 0.013f);
        Temples(hair, 0.16f, 0.024f);
        Sheet hat = hair.Turned(straw, 0.16f, [(-0.036f, 0.272f, 0.28f), (-0.012f, 0.22f, 0.228f), (0.006f, 0.15f, 0.16f), (0.014f, 0.118f, 0.126f), (0.062f, 0.112f, 0.12f), (0.1f, 0.086f, 0.094f), (0.114f, 0.03f, 0.034f), (0.115f, 0, 0)], 0.007f, straw.Lit(-0.5f), middle: middle);
        hat.Light((across, along, _) => 0.24f * MathF.Sin(across * MathF.Tau / 0.012f) * MathF.Sin(along * hat.Pace * MathF.Tau / 0.012f)).Trim(straw.Lit(-0.4f), 0.01f, Edges.Start);
        hair.Turned(ribbon, 0.16f, [(0.012f, 0.124f, 0.132f), (0.05f, 0.118f, 0.126f)], 0.007f, middle: middle).Crease(0, new Vector2(-0.14f, 0.35f), new Vector2(0.14f, 0.55f), 0.009f, 0.45f).Crease(0.5f, new Vector2(-0.14f, 0.55f), new Vector2(0.14f, 0.4f), 0.009f, 0.45f);
        Vector3 knot = middle + new Vector3(0.112f, 0.036f, 0.05f);
        fit.Bow(ribbon, Bind.To(BodyBone.Head), knot, 0.12f, new Vector3(1, 0, 0.42f));
        hair.Strand([knot, knot + new Vector3(0.05f, -0.03f, -0.03f), knot + new Vector3(0.09f, -0.09f, -0.05f)], 0.034f, 0.16f, new Vector3(1, 0.4f, 0), null, ribbon, 0.7f);
    }

    // A large bow behind over long hair with a full fringe.
    private void Bow(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint bow = fit.Trim(0);
        Flowing(hair, whorl, -0.8f, -0.3f);
        hair.Comb(whorl, 0.021f, [.. hair.Cut(-0.115f, 0.115f, 8, new Profile((0, 0.555f), (0.12f, 0.53f)), 0.12f, 0.6f)]);
        Vector3 knot = fit.Body.Skull(0.5f, 0.8f, 0.038f);
        fit.Bow(bow, Bind.To(BodyBone.Head), knot, 0.2f, fit.Body.SkullFacing(0.5f, 0.76f));

        foreach (int side in sides)
        {
            Vector3 end = knot + new Vector3(side * 0.085f, side > 0 ? -0.24f : -0.2f, -0.05f);
            hair.Strand([knot, knot + new Vector3(side * 0.03f, -0.05f, -0.035f), knot + new Vector3(side * 0.06f, -0.14f, -0.05f), end], 0.05f, 0.16f, Vector3.Forward, hair.Chain(knot, end, 0.45f), bow, 0.7f, true);
        }
    }

    private void KnightHelm(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint helm = fit.Trim(0) with { Gloss = 0.35f };
        Paint trim = fit.Trim(1) with { Gloss = 0.3f };
        Paint plume = fit.Trim(2);
        Profile edge = new((0, 0.69f), (0.07f, 0.68f), (0.125f, 0.6f), (0.16f, 0.4f), (0.19f, 0.13f), (0.24f, 0.1f), (0.29f, 0.26f), (0.36f, 0.3f), (0.5f, 0.26f));
        hair.Press(edge, 0.01f);
        hair.Scalp(0.006f);

        // Long hair, gathered loosely in the neck, comes out from under it and falls over the collar.
        Physique body = fit.Body;
        Vector3 nape = new(0, body.Chin + (0.2f * body.HeadHeight), body.Skull(0.5f, 0.3f).Z);
        float crossing = MathF.Max(-0.12f, fit.Ruff is { } ruff ? (ruff.Top + 0.03f - body.Chin) / body.HeadHeight : -1);
        Func<float, Bind> sway = hair.Chain(nape, nape + new Vector3(0, -0.95f * body.HeadHeight, -0.06f), 0.5f);

        foreach ((float aside, float low, float lift, float width) in new[] { (0, -0.86f, 0, 0.07f), (-0.034f, -0.78f, 0, 0.066f), (0.036f, -0.8f, 0, 0.066f), (-0.066f, -0.6f, -0.006f, 0.056f), (0.068f, -0.56f, -0.006f, 0.056f), (-0.018f, -0.68f, 0.012f, 0.05f), (0.022f, -0.62f, 0.012f, 0.05f) })
        {
            float turn = 0.5f - (aside * 1.5f);
            Vector3 outward = new Vector3(aside * 1.2f, 0, -1).Normalized();
            Vector3 over = hair.Clear(hair.On(turn, crossing, 0.016f + lift));
            Vector3 fall = over with { Y = body.Chin + (Mathf.Lerp(crossing, low, 0.55f) * body.HeadHeight) };
            Vector3 end = new(over.X * 1.05f, body.Chin + (low * body.HeadHeight), over.Z - 0.012f);
            hair.Strand([body.Skull(turn, 0.38f, -0.004f), body.Skull(turn, 0.25f, -0.003f + (lift * 0.3f)), over, fall + (outward * 0.012f), end], width, 0.42f, outward, sway);
        }

        Fringe(hair, [new(-0.09f, 0.52f, 0.71f, -0.03f), new(-0.052f, 0.57f, 0.72f, -0.035f, 0.003f), new(0.05f, 0.58f, 0.72f, 0.035f, 0.003f), new(0.088f, 0.53f, 0.71f, 0.03f)], 0.01f);
        Sheet cover = hair.Cover(helm, 0.026f, edge, 0.011f, 0.012f);
        cover.Polish().Trim(trim, 0.015f, Edges.Start).Ring(0.56f, 0.7f);

        foreach (int side in sides)
        {
            cover.Seam(side * 0.25f, [new(0, 0.2f), new(0, 0.56f)], false, 0.7f).Stud(trim, side * 0.25f, new Vector2(0, 0.6f), 0.012f).Stud(trim, side * 0.12f, new Vector2(0, 0.34f), 0.006f).Stud(trim, side * 0.4f, new Vector2(0, 0.34f), 0.006f);
        }

        hair.Horn(trim, [fit.Body.Skull(0, 0.71f, 0.028f), fit.Body.Skull(0, 0.86f, 0.036f), fit.Body.Skull(0, 0.97f, 0.042f), fit.Body.Skull(0.5f, 0.97f, 0.042f), fit.Body.Skull(0.5f, 0.84f, 0.036f), fit.Body.Skull(0.5f, 0.62f, 0.028f)], 0.038f, 0.8f, Vector3.Back);
        Vector3 root = fit.Body.Skull(0.5f, 0.985f, 0.042f);
        Vector3 tip = root + new Vector3(0, -0.26f, -0.27f);
        Func<float, Bind> swing = hair.Chain(root, tip, 0.5f);

        foreach ((float aside, float rise, float reach) in new[] { (0, 0.11f, 1), (0.024f, 0.092f, 0.92f), (-0.024f, 0.092f, 0.88f), (0.012f, 0.066f, 0.78f), (-0.012f, 0.07f, 0.7f) })
        {
            Vector3 end = root.Lerp(tip, reach) + new Vector3(aside * 1.6f, 0, 0);
            hair.Strand([root, root + new Vector3(aside, rise, -0.05f), root + new Vector3(aside * 1.5f, rise * 0.5f, -0.17f), end], 0.088f, 0.45f, new Vector3(aside * 20, 1, 0.3f), along => swing(along * reach), plume, 0.5f);
        }
    }

    private void HornedHelm(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint helm = fit.Trim(0) with { Gloss = 0.3f };
        Paint horns = fit.Trim(1);
        Paint rim = fit.Trim(2) with { Gloss = 0.3f };
        Profile edge = new((0, 0.7f), (0.2f, 0.66f), (0.34f, 0.52f), (0.5f, 0.42f));
        hair.Press(edge, 0.01f);
        Mane(hair);
        Sheet cover = hair.Cover(helm, 0.025f, edge, 0.011f, 0.014f);
        cover.Polish(0.4f).Trim(rim, 0.026f, Edges.Start);

        foreach (float turn in new[] { 0, 0.25f, 0.5f, 0.75f })
        {
            cover.Line(rim, turn, 0.022f, [new(0, 0), new(0, 1)], false).Seam(turn, [new(-0.013f, 0.12f), new(-0.013f, 1)], false, 0.6f).Seam(turn, [new(0.013f, 0.12f), new(0.013f, 1)], false, 0.6f).Stud(helm, turn, new Vector2(0, 0.4f), 0.005f);
        }

        for (int stud = 0; stud < 16; stud++)
        {
            cover.Stud(helm.Lit(0.3f), (stud + 0.5f) / 16, new Vector2(0, 0.07f), 0.0055f);
        }

        Vector3 brow = fit.Body.Skull(0, 0.7f, 0.02f);
        hair.Horn(rim, [brow + new Vector3(0, 0.024f, -0.004f), brow + new Vector3(0, -0.016f, 0.004f), brow + new Vector3(0, -0.058f, 0.006f)], 0.03f, 0.4f, Vector3.Back);

        foreach (int side in sides)
        {
            Vector3 root = fit.Body.Skull(side * 0.23f, 0.84f, 0.01f);
            hair.Turned(rim, 0, [(-0.014f, 0.036f, 0.036f), (0.012f, 0.031f, 0.031f)], 0.008f, middle: root + new Vector3(side * 0.012f, 0.004f, 0), roll: side * -1.15f);
            Sheet horn = hair.Horn(horns, [root, root + new Vector3(side * 0.06f, 0.012f, 0.002f), root + new Vector3(side * 0.108f, 0.058f, 0.012f), root + new Vector3(side * 0.112f, 0.13f, 0.03f), root + new Vector3(side * 0.084f, 0.185f, 0.046f)], 0.062f, 1, Vector3.Back);

            for (int ring = 0; ring < 6; ring++)
            {
                horn.Ring(0.2f + (ring * 0.085f), 0.55f);
            }

            horn.Light((_, along, _) => -0.35f * Mathf.SmoothStep(0.55f, 1, along));
        }
    }

    private void WingedHelm(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint helm = fit.Trim(0) with { Gloss = 0.3f };
        Paint wings = fit.Trim(1) with { Gloss = 0.2f };
        Profile edge = new((0, 0.655f), (0.05f, 0.7f), (0.13f, 0.7f), (0.2f, 0.62f), (0.34f, 0.5f), (0.5f, 0.44f));
        hair.Press(edge, 0.01f);
        Plaited(hair);
        Fringe(hair, [new(-0.112f, 0.46f, 0.7f, -0.03f), new(-0.07f, 0.54f, 0.71f, -0.035f, 0.003f), new(0.064f, 0.55f, 0.71f, 0.035f, 0.003f), new(0.108f, 0.47f, 0.7f, 0.03f)], 0.011f);
        Temples(hair, 0.06f, 0.03f);
        Sheet cover = hair.Cover(helm, 0.023f, edge, 0.01f, 0.012f);
        cover.Polish(0.4f).Trim(wings, 0.014f, Edges.Start).Ring(0.2f, 0.6f).Seam(0, [new(-0.02f, 0.3f), new(-0.012f, 1)], true, 0.6f).Seam(0, [new(0.02f, 0.3f), new(0.012f, 1)], true, 0.6f).Seam(0.5f, [new(0, 0.1f), new(0, 1)], false, 0.6f);
        Vector3 brow = fit.Body.Skull(0, 0.75f, 0.034f);
        hair.Ball(brow, new Vector3(0.024f, 0.03f, 0.011f), wings);
        hair.Ball(brow + new Vector3(0, 0, 0.006f), new Vector3(0.017f, 0.022f, 0.012f), fit.Trim(2) with { Gloss = 0.5f, Glow = 0.25f });

        foreach (int side in sides)
        {
            Vector3 root = fit.Body.Skull(side * 0.25f, 0.66f, 0.034f);
            Vector3 flat = new(side, 0.1f, 0.35f);
            hair.Ball(root, new Vector3(0.016f, 0.026f, 0.026f), wings);

            foreach ((float back, float up, float width, float bow) in new[] { (0.07f, 0.17f, 0.05f, 0.022f), (0.115f, 0.135f, 0.046f, 0.02f), (0.14f, 0.09f, 0.042f, 0.016f), (0.142f, 0.042f, 0.036f, 0.01f) })
            {
                Sheet feather = hair.Horn(wings, [root + new Vector3(0, 0, 0.006f), root + new Vector3(side * (0.022f + bow), up * 0.4f, -back * 0.5f), root + new Vector3(side * 0.04f, up * 0.78f, -back * 0.86f), root + new Vector3(side * 0.044f, up, -back)], width, 0.22f, flat);
                feather.Seam(0, [new(0, 0.1f), new(0, 0.95f)], false, 0.7f).Seam(0.5f, [new(0, 0.1f), new(0, 0.95f)], false, 0.7f);
            }
        }
    }

    // A hat against the rain: a crown in panels, a brim that is turned up over the face and falls long over the neck, and two ties.
    private void OilskinHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint hat = fit.Trim(0) with { Gloss = 0.28f };
        Paint seam = hat.Lit(-0.42f);
        Profile edge = new((0, 0.75f), (0.12f, 0.73f), (0.26f, 0.63f), (0.5f, 0.52f));
        hair.Press(edge, 0.009f);

        // Hair to the jaw that the rain has combed flat.
        hair.Scalp(0.006f);
        hair.Loosen(new Profile((0.152f, 0.18f), (0.186f, 0.12f), (0.5f, 0)), 0.87f, 0.6f);
        hair.Comb(((0.03f, 0.87f), (0.5f, 0.95f)), 0.009f, hair.Cut(0.22f, 0.78f, 11, new Profile((0.22f, 0.1f), (0.5f, 0.0f)), 0.2f), false, 0.9f, tone: -0.2f);
        hair.Comb(
            ((0.03f, 0.87f), (0.5f, 0.95f)),
            0.014f,
            [
                new(0.08f, 0.5f, 0.7f, 0.05f), new(0.118f, 0.36f, 0.66f, 0.05f, 0.003f), new(0.152f, 0.18f, 0.56f, 0.03f), new(0.186f, 0.12f, 0.46f, 0.01f, 0.003f), .. hair.Cut(0.22f, 0.78f, 12, new Profile((0.22f, 0.14f), (0.5f, 0.05f)), 0.34f, 1.1f),
                new(0.814f, 0.12f, 0.46f, -0.01f, 0.003f), new(0.848f, 0.18f, 0.56f, -0.04f), new(0.882f, 0.34f, 0.66f, -0.06f, 0.003f), new(0.92f, 0.45f, 0.7f, -0.08f), new(0.962f, 0.55f, 0.72f, -0.08f, 0.003f)
            ],
            true,
            0.85f);
        Sheet crown = hair.Cover(hat, 0.022f, edge, 0.009f, 0.02f);

        foreach (float turn in new[] { 0, 0.17f, 0.33f, 0.5f, 0.67f, 0.83f })
        {
            crown.Seam(turn, [new(0, 0), new(0, 1)], false, 0.9f).Dab(0.3f, turn + 0.085f, new Vector2(0, 0.55f), new Vector2(0.018f, 0.24f));
        }

        Sheet brim = hair.Brim(hat, fit.Trim(1), edge, 0.02f, new Profile((0, 0.042f), (0.12f, 0.046f), (0.25f, 0.06f), (0.38f, 0.105f), (0.5f, 0.13f)), new Profile((0, -0.026f), (0.1f, -0.012f), (0.22f, 0.02f), (0.36f, 0.062f), (0.5f, 0.088f)));
        brim.Ring(0.36f, 0.55f).Ring(0.6f, 0.55f).Ring(0.82f, 0.55f).Trim(seam, 0.007f, Edges.End);
        hair.Ball(fit.Body.Skull(0, 1, 0.043f), new Vector3(0.012f, 0.007f, 0.012f), seam);

        foreach (int side in sides)
        {
            Vector3 root = fit.Body.Skull(side * 0.24f, 0.56f, 0.026f);
            Vector3 end = root + new Vector3(side * 0.016f, -0.115f, 0.022f);
            hair.Strand([root, root.Lerp(end, 0.5f) + new Vector3(side * 0.01f, 0, 0.004f), end], 0.02f, 0.3f, new Vector3(side, 0, 0), hair.Chain(root, end, 0.4f), fit.Trim(1), 0.8f);
        }
    }

    // A round uniform cap: a straight band, a crown that spreads out above it, a polished visor under a cord and a small wheel for a badge.
    private void StationmastersCap(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint cloth = fit.Trim(0).Toned(0.72f);
        Paint band = fit.Trim(1);
        Paint badge = fit.Trim(2) with { Gloss = 0.35f };
        Paint polish = fit.Dark with { Gloss = 0.45f };
        Vector3 middle = hair.Brow + new Vector3(0, 0.018f, -0.002f);
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.71f), (0.5f, 0.66f)), 0.01f);

        // Neatly cut and combed back, as the regulations have it, with whiskers before the ears.
        hair.Scalp(0.006f);
        hair.Mat((around, _) => Mathf.Lerp(0.2f, 0.02f, Mathf.SmoothStep(0.24f, 0.42f, around)), 0.064f, 0.036f, 0.03f, curl: 0.02f, thick: 0.34f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.196f, 0.58f, side * 0.01f, 0.03f, 0.07f, 0.034f, 0.02f, 0.4f);
            hair.Tuft(side * 0.192f, 0.46f, side * -0.02f, 0.05f, 0.052f, 0.032f, 0.04f, 0.4f);
        }

        Sheet crown = hair.Turned(cloth, 0.12f, [(0.03f, 0.111f, 0.121f), (0.044f, 0.116f, 0.127f), (0.074f, 0.143f, 0.155f), (0.086f, 0.146f, 0.158f), (0.095f, 0.137f, 0.149f), (0.099f, 0.07f, 0.076f), (0.1f, 0, 0)], middle: middle);
        crown.Ring(0.49f, 0.9f).Ring(0.53f, 0.4f).Light((_, along, _) => (-0.35f * Mathf.SmoothStep(0.3f, 0.05f, along)) + (0.2f * MathF.Exp(-MathF.Pow((along - 0.42f) / 0.08f, 2))));

        foreach (float turn in new[] { 0.25f, 0.5f, 0.75f, 0 })
        {
            crown.Seam(turn, [new(0, 0.08f), new(0, 0.5f)], false, 0.6f);
        }

        hair.Turned(band, 0.12f, [(-0.014f, 0.112f, 0.122f), (0.034f, 0.113f, 0.123f)], 0.008f, middle: middle).Ring(0.14f, 0.6f).Ring(0.86f, 0.6f).Light((across, _, _) => 0.08f * MathF.Sin(across * MathF.Tau / 0.008f));
        Sheet visor = hair.Visor(polish, polish, middle, 0.12f, (-0.012f, 0.112f, 0.122f), new Profile((0, 0.07f), (0.08f, 0.064f), (0.15f, 0.036f), (0.2f, 0.004f)), new Profile((0, 0.036f), (0.1f, 0.036f), (0.2f, 0.004f)), 0.2f);
        visor.Trim(polish.Lit(0.4f), 0.005f, Edges.End).Dab(0.8f, 0, new Vector2(-0.03f, 0.55f), new Vector2(0.03f, 0.3f)).Dab(0.4f, 0, new Vector2(0.05f, 0.45f), new Vector2(0.02f, 0.25f));
        Sheet cord = hair.Turned(badge, 0.12f, [(-0.01f, 0.114f, 0.125f), (0.0f, 0.117f, 0.129f)], 0.006f, span: (-0.2f, 0.2f), middle: middle);
        cord.Light((across, _, _) => 0.4f * MathF.Sin(across * MathF.Tau / 0.009f));

        foreach (int side in sides)
        {
            hair.Ball(middle + new Vector3(side * 0.113f, -0.018f, 0.036f), new Vector3(0.006f, 0.009f, 0.009f), badge);
        }

        // The wheel: a rim, a hub and spokes painted onto the disk between them.
        Vector3 wheel = middle + new Vector3(0, 0.028f, 0.129f);
        Vector3 facing = new Vector3(0, 0.1f, 1).Normalized();
        hair.Lens(band.Lit(-0.3f), wheel - (facing * 0.004f), facing, 0.017f).Cover(badge, (_, along, turn) => 0.0014f - ((1 - along) * 0.017f * MathF.Abs(MathF.Sin(turn * MathF.Tau * 3)) / 3));
        hair.Rim(badge, wheel, facing, 0.0215f, 0.0145f);
        hair.Ball(wheel + (facing * 0.007f), new Vector3(0.005f, 0.005f, 0.005f), badge);
    }

    // A cloth tied at the nape over hair that is pinned up, folded back over the brow, with a printed border.
    private void Headscarf(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint cloth = fit.Trim(0);
        Paint pattern = fit.Trim(1);
        Profile edge = new((0, 0.79f), (0.1f, 0.77f), (0.17f, 0.66f), (0.24f, 0.46f), (0.3f, 0.3f), (0.38f, 0.2f), (0.5f, 0.18f));
        hair.Press(edge, 0.014f);
        hair.Scalp(0.014f);
        Fringe(hair, [new(-0.14f, 0.42f, 0.74f, -0.03f), new(-0.096f, 0.54f, 0.78f, -0.03f, 0.003f), new(-0.048f, 0.62f, 0.79f, -0.02f), new(0.1f, 0.54f, 0.78f, 0.04f, 0.003f), new(0.052f, 0.62f, 0.79f, 0.03f), new(0.142f, 0.42f, 0.74f, 0.03f)], 0.02f);

        foreach (int side in sides)
        {
            hair.Lock(0.026f, (side * 0.18f, 0.64f, 0.012f), (side * 0.198f, 0.44f, 0.022f), (side * 0.19f, 0.26f, 0.016f));
        }

        Physique body = fit.Body;
        Limb cover = new(
            (along, turn, ease) =>
            {
                float around = MathF.Abs(turn - MathF.Round(turn));
                float height = Mathf.Lerp(edge[around], 1, MathF.Pow(along, 0.92f));
                float knot = MathF.Exp(-MathF.Pow((around - 0.5f) / 0.13f, 2)) * MathF.Exp(-MathF.Pow((height - 0.42f) / 0.17f, 2));
                return body.Skull(turn, height, 0.026f + (0.006f * MathF.Pow(along, 1.5f)) + (0.05f * knot) + ease);
            },
            (_, _) => Bind.To(BodyBone.Head));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(cover, 0, 0.9999f, 20, 44, cloth) { Thickness = 0.009f, Lining = cloth.Lit(-0.7f) });

        for (int row = 0; row < 7; row++)
        {
            for (int spot = 0; spot < 18; spot++)
            {
                sheet.Stud(pattern, (spot + (row % 2 * 0.5f)) / 18f, new Vector2(0, 0.24f + (row * 0.1f)), 0.0042f);
            }
        }

        sheet.Light((_, along, _) => (0.12f * MathF.Exp(-MathF.Pow((along - 0.62f) / 0.24f, 2))) - (0.3f * MathF.Exp(-MathF.Pow(along / 0.05f, 2))));

        foreach (int side in sides)
        {
            foreach ((float from, float to, float strength) in new[] { (0.05f, 0.34f, 0.5f), (0.03f, 0.2f, -0.45f), (0.06f, 0.5f, -0.4f), (0.05f, 0.62f, 0.35f) })
            {
                sheet.Crease(0.5f, new Vector2(side * 0.02f, from), new Vector2(side * (0.16f - (to * 0.1f)), to), 0.012f, side * strength, side * 0.012f);
            }
        }

        // The fold over the brow runs on behind the ears to the knot.
        Vector3 Along(float share)
        {
            float turn = share - 0.5f;
            return body.Skull(turn, edge[MathF.Abs(turn)] + 0.02f, 0.03f);
        }

        Limb roll = Limb.Path(Along, share => 0.0145f - (0.005f * MathF.Pow(MathF.Abs((2 * share) - 1), 2)), _ => Bind.To(BodyBone.Head), Vector3.Up);
        fit.Sculpt.Wrap(new Shell(roll, 0, 1, 40, 10, pattern) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, turn) => (0.3f * MathF.Sin((along * 130) + (turn * MathF.Tau))) - (0.3f * Mathf.SmoothStep(0.2f, 0.45f, MathF.Abs(turn))));
        Vector3 tied = hair.Clear(body.Skull(0.5f, 0.2f, 0.036f));
        hair.Ball(tied, new Vector3(0.024f, 0.018f, 0.018f), pattern);

        foreach (int side in sides)
        {
            Vector3[] tail = [tied, tied + new Vector3(side * 0.034f, -0.01f, -0.03f), tied + new Vector3(side * 0.05f, -0.06f, -0.05f), tied + new Vector3(side * 0.06f, side > 0 ? -0.115f : -0.09f, -0.052f)];
            hair.Strand([.. tail.Select(at => hair.Clear(at) + new Vector3(0, 0, at == tied ? 0 : -0.008f))], 0.046f, 0.16f, Vector3.Forward, null, pattern, 0.8f);
        }
    }

    // A low cap of tweed, wide at the sides, that is drawn down to a short brim in front.
    private void FlatCap(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint cloth = fit.Trim(0);
        Vector3 middle = hair.Brow + new Vector3(0, 0.024f, 0.002f);
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.73f), (0.5f, 0.69f)), 0.01f);
        Ringlets(hair);
        Sheet cap = hair.Turned(cloth, 0.05f, [(-0.014f, 0.112f, 0.122f), (0.004f, 0.129f, 0.14f), (0.024f, 0.139f, 0.152f), (0.046f, 0.133f, 0.146f), (0.066f, 0.1f, 0.112f), (0.078f, 0.05f, 0.056f), (0.081f, 0, 0)], middle: middle);
        cap.Light((across, along, _) => 0.16f * MathF.Sin(((MathF.Abs(Mathf.PosMod(across, 0.036f) - 0.018f) / 0.0065f) + (along * cap.Pace / 0.0065f)) * MathF.PI));

        foreach (float turn in new[] { 0, 0.125f, 0.25f, 0.375f, 0.5f, 0.625f, 0.75f, 0.875f })
        {
            cap.Seam(turn, [new(0, 0.12f), new(0, 1)], false, 0.8f);
        }

        cap.Light((_, along, _) => (0.16f * MathF.Exp(-MathF.Pow((along - 0.5f) / 0.16f, 2))) - (0.4f * Mathf.SmoothStep(0.2f, 0, along))).Rumple(0.25f, new Vector2(0, 0.35f), new Vector2(0.05f, 0.1f), 3, 0.09f, 0.4f, 0.4f).Rumple(0.75f, new Vector2(0, 0.35f), new Vector2(0.05f, 0.1f), 3, 0.09f, -0.4f, 0.4f);
        Sheet brim = hair.Visor(cloth.Lit(-0.1f), cloth.Lit(-0.5f), middle, 0.05f, (-0.008f, 0.113f, 0.124f), new Profile((0, 0.064f), (0.08f, 0.056f), (0.14f, 0.032f), (0.19f, 0.004f)), new Profile((0, 0.024f), (0.1f, 0.026f), (0.19f, 0.004f)), 0.19f);
        brim.Ring(0.7f, 0.5f).Ring(0.85f, 0.5f).Trim(cloth.Lit(-0.35f), 0.005f, Edges.End);
        hair.Ball(middle + (new Basis(Vector3.Right, -0.05f) * new Vector3(0, 0.082f * hair.Size, 0)), new Vector3(0.012f, 0.007f, 0.012f), fit.Trim(1));
    }

    // A hat for the garden, plaited of straw that comes loose at the rim, with a flat crown and a strip of cloth around it.
    private void StrawHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint straw = fit.Trim(0);
        Vector3 middle = hair.Brow + new Vector3(0, 0.026f, -0.002f);
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.73f), (0.5f, 0.68f)), 0.01f);
        Shaggy(hair);
        Fringe(hair, [new(-0.118f, 0.48f, 0.72f, -0.02f), new(-0.07f, 0.56f, 0.73f, -0.01f, 0.003f), new(-0.022f, 0.51f, 0.74f), new(0.026f, 0.58f, 0.74f, 0.01f, 0.003f), new(0.074f, 0.52f, 0.73f, 0.02f), new(0.12f, 0.46f, 0.72f, 0.02f)], 0.012f);
        (float Height, float Wide, float Deep)[] rings = [(-0.05f, 0.232f, 0.24f), (-0.034f, 0.215f, 0.222f), (-0.012f, 0.17f, 0.178f), (0.002f, 0.13f, 0.139f), (0.012f, 0.114f, 0.123f), (0.05f, 0.11f, 0.119f), (0.078f, 0.103f, 0.111f), (0.088f, 0.086f, 0.094f), (0.09f, 0.04f, 0.045f), (0.09f, 0, 0)];
        Sheet hat = hair.Turned(straw, 0.1f, rings, 0.008f, straw.Lit(-0.55f), middle: middle, roll: 0.05f);

        // Plaits run around the hat one beside the other, each with its straws aslant.
        hat.Light((across, along, _) =>
        {
            float row = along * hat.Pace / 0.011f;
            float within = row - MathF.Floor(row);
            float slant = MathF.Floor(row) % 2 == 0 ? within : 1 - within;
            return (0.3f * MathF.Sin(MathF.PI * within)) - 0.16f + (0.2f * MathF.Sin(((across / 0.009f) + slant) * MathF.Tau));
        });
        hat.Dab(-0.3f, 0.3f, new Vector2(0, 0.12f), new Vector2(0.05f, 0.07f)).Dab(-0.25f, 0.82f, new Vector2(0, 0.2f), new Vector2(0.06f, 0.06f));
        hair.Turned(fit.Trim(1), 0.1f, [(0.01f, 0.122f, 0.131f), (0.04f, 0.117f, 0.126f)], 0.007f, middle: middle, roll: 0.05f).Crease(0, new Vector2(-0.14f, 0.3f), new Vector2(0.14f, 0.6f), 0.008f, 0.45f).Crease(0.4f, new Vector2(-0.14f, 0.6f), new Vector2(0.14f, 0.4f), 0.008f, 0.45f).Crease(0.75f, new Vector2(-0.12f, 0.4f), new Vector2(0.12f, 0.6f), 0.008f, -0.4f);
        Basis lean = new Basis(Vector3.Back, 0.05f) * new Basis(Vector3.Right, -0.1f);

        for (int loose = 0; loose < 15; loose++)
        {
            float angle = ((loose * 0.0667f) + (0.02f * MathF.Sin(loose * 7.3f))) * MathF.Tau;
            Vector3 root = middle + (lean * (hair.Size * new Vector3(MathF.Sin(angle) * 0.226f, -0.0475f, MathF.Cos(angle) * 0.234f)));
            Vector3 way = lean * new Vector3(MathF.Sin(angle + (0.5f * MathF.Sin(loose * 3.1f))), -0.25f + (0.2f * MathF.Sin(loose * 5.7f)), MathF.Cos(angle + (0.5f * MathF.Sin(loose * 3.1f))));
            hair.Horn(straw.Lit(-0.1f), [root, root + (way * 0.012f), root + (way * (0.022f + (0.009f * MathF.Sin(loose * 2.3f))))], 0.006f, 0.6f, Vector3.Up);
        }
    }

    // A smooth pale mask without a mouth under a deep hood: two narrow openings for the eyes, and one line that runs down past the left one.
    private void Mask(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Physique body = fit.Body;
        Paint pale = fit.Trim(0) with { Gloss = 0.22f };
        Paint hood = fit.Trim(1);
        Paint mark = fit.Trim(2) with { Glow = 0.15f };
        Paint hollow = new(new Color(0.05f, 0.05f, 0.08f));
        hair.Press(new Profile((0, 0.4f), (0.5f, 0.1f)), 0.012f);
        hair.Scalp(0.01f);
        Profile wide = new((0, 0.13f), (0.06f, 0.17f), (0.25f, 0.21f), (0.6f, 0.215f), (0.85f, 0.18f), (0.95f, 0.13f));

        // It is rounder than the face beneath it, with a soft ridge where the nose is.
        float Off(float along, float turn)
            => 0.026f + (0.009f * MathF.Exp(-MathF.Pow(turn / 0.045f, 2)) * MathF.Exp(-MathF.Pow((along - 0.34f) / 0.2f, 2)));
        Limb face = new((along, turn, ease) => body.Skull(turn, along, Off(along, turn) + ease), (_, _) => Bind.To(BodyBone.Head));
        Sheet mask = fit.Sculpt.Wrap(new Shell(face, 0.006f, 0.93f, 28, 30, pale) { Span = along => (-wide[along], wide[along]), Thickness = 0.01f, Lining = hollow, Fineness = 1.7f });
        mask.Light((_, along, turn) => (0.16f * MathF.Exp(-MathF.Pow((turn + 0.012f) / 0.016f, 2)) * MathF.Exp(-MathF.Pow((along - 0.36f) / 0.14f, 2))) - (0.2f * MathF.Exp(-MathF.Pow((turn - 0.022f) / 0.016f, 2)) * MathF.Exp(-MathF.Pow((along - 0.3f) / 0.13f, 2))) - (0.45f * Mathf.SmoothStep(0.1f, 0.2f, MathF.Abs(turn))) - (0.3f * Mathf.SmoothStep(0.62f, 0.86f, along)) - (0.25f * Mathf.SmoothStep(0.12f, 0, along)));
        float eye = body.Face.Eye.Y / body.HeadHeight;

        foreach (int side in sides)
        {
            // Each opening is a long narrow leaf that rises a little toward the temple.
            float Inside(float across, float along)
            {
                float share = ((side * across) - 0.022f) / 0.05f;
                float half = share is < 0 or > 1 ? -0.002f : 0.0074f * MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(share, 0.8f)), 0.7f);
                return half - MathF.Abs(((along - eye) * mask.Pace) - (0.16f * ((side * across) - 0.045f)));
            }

            mask.Light((across, along, _) => (0.4f * MathF.Exp(-MathF.Pow((Inside(across, along) + 0.0055f) / 0.0035f, 2))) - (0.5f * MathF.Exp(-MathF.Pow((Inside(across, along) + 0.0012f) / 0.0018f, 2))), 0, (-0.1f, 0.1f), (eye - 0.12f, eye + 0.12f));
            mask.Cover(hollow, (across, along, _) => Inside(across, along), 0.0008f, 0, (-0.1f, 0.1f), (eye - 0.1f, eye + 0.1f));
        }

        mask.Line(mark, 0, 0.0055f, [new(0.03f, 0.92f), new(0.043f, 0.66f), new(0.083f, 0.47f), new(0.07f, 0.22f), new(0.026f, 0.02f)], true, 0.35f).Stud(mark, 0, new Vector2(0.012f, 0.72f), 0.0036f).Stud(mark, 0, new Vector2(0.014f, 0.67f), 0.0026f);
        mask.Trim(pale.Lit(-0.3f), 0.004f, Edges.All);
        Sheet cowl = hair.Cowl(hood, hood.Lit(-0.75f), new Profile((0, 0.87f), (0.09f, 0.83f), (0.15f, 0.66f), (0.185f, 0.36f), (0.21f, 0.05f), (0.25f, -0.14f), (0.34f, -0.24f), (0.5f, -0.28f)), 0.04f, 0.045f);
        cowl.Trim(hood.Lit(0.25f), 0.014f, Edges.Start).Trim(mark.Toned(0.75f), 0.004f, Edges.Start);

        foreach ((float turn, float strength) in new[] { (0.2f, 0.4f), (0.27f, -0.4f), (0.36f, 0.4f), (0.45f, -0.35f), (0.55f, 0.35f), (0.64f, -0.4f), (0.73f, 0.4f), (0.8f, -0.4f) })
        {
            cowl.Crease(turn, new Vector2(0, 0), new Vector2(0.03f * MathF.Sign(turn - 0.5f), 0.55f), 0.016f, strength, 0.01f);
        }

        cowl.Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.6f);
    }

    // Broad tufts in layers from the nape upward, each layer over the roots of the one below.
    private void Thatch(Hairdresser hair, float length, float lift, float top)
    {
        foreach ((float from, int tufts, float height, float back, float stands, float reach, float width) in new[] { (0.415f, 5, 0.22f, 0, 0.36f, 0.78f, 0.044f), (0.34f, 8, 0.35f, 0.02f, 0.64f, 0.94f, 0.054f), (0.29f, 9, 0.49f, 0.04f, 0.8f, 1.04f, 0.062f), (0.27f, 9, 0.64f, 0.06f, 0.95f, 1.12f, 0.068f), (0.25f, 8, 0.79f, 0.08f, 1.08f, 1.16f, 0.074f) })
        {
            if (height < top)
            {
                hair.Tufts(from, 1 - from, tufts, height, back, lift * stands, length * reach, width, 0.14f);
            }
        }
    }

    // Tufts over the temples and in front of the ears.
    private void Flanks(Hairdresser hair, float length, float lift)
    {
        foreach (int side in sides)
        {
            hair.Tuft(side * 0.196f, 0.5f, side * 0.01f, 0.06f, length * 0.8f, 0.03f, 0.08f);
            hair.Tuft(side * 0.226f, 0.6f, side * 0.07f, lift * 0.45f, length * 0.94f, 0.042f, 0.12f);
            hair.Tuft(side * 0.182f, 0.66f, side * 0.02f, lift * 0.4f, length * 1.06f, 0.042f, 0.1f);
            hair.Tuft(side * 0.236f, 0.74f, side * 0.1f, lift * 0.8f, length * 1.1f, 0.052f, 0.12f);
            hair.Tuft(side * 0.196f, 0.81f, side * 0.06f, lift, length * 1.2f, 0.058f, 0.12f);
        }
    }

    // Broad locks that fall over the brow from the front of the crown, each to a point of its own.
    private void Fringe(Hairdresser hair, IReadOnlyList<Tress> locks, float thickness = 0.015f)
        => hair.Comb(whorl, thickness, locks);

    // A fringe that falls to the longer side of its parting and leaves most of the other brow free.
    private void Side(Hairdresser hair, float parting)
    {
        int way = parting > 0 ? -1 : 1;
        Tress[] locks = [new(way * -0.13f, 0.34f, 0.62f, way * -0.05f), new(way * -0.095f, 0.5f, 0.74f, way * -0.03f, 0.003f), new(way * 0.005f, 0.56f, 0.76f, way * 0.03f), new(way * 0.05f, 0.5f, 0.75f, way * 0.045f, 0.003f), new(way * 0.095f, 0.45f, 0.72f, way * 0.055f), new(way * 0.138f, 0.28f, 0.64f, way * 0.055f, 0.003f)];
        hair.Comb(((parting, 0.88f), (0.5f, 0.95f)), 0.019f, way > 0 ? locks : [.. locks.Reverse()]);
    }

    // Hair drawn to a knot low on the nape runs over the ears. It would cross itself if it started above them.
    private IReadOnlyList<(float Turn, float Height)> OverTheEars(Hairdresser hair)
        => [.. hair.Hairline().Select(place => (place.Turn, MathF.Min(place.Turn, 1 - place.Turn) is > 0.2f and < 0.345f and float turn ? Mathf.Lerp(0.52f, 0.33f, (turn - 0.2f) / 0.145f) : place.Height))];

    // Loose locks in front of the ears.
    private void Temples(Hairdresser hair, float low, float width)
    {
        foreach (int side in sides)
        {
            hair.Lock(width, (side * 0.155f, 0.78f, 0.012f), (side * 0.19f, 0.6f, 0.026f), (side * 0.2f, Mathf.Lerp(low, 0.62f, 0.4f), 0.024f), (side * 0.196f, low, 0.016f));
            hair.Lock(width * 0.8f, (side * 0.175f, 0.74f, 0.012f), (side * 0.212f, 0.56f, 0.026f), (side * 0.22f, low + 0.14f, 0.022f));
        }
    }

    // Long smooth hair from a parting down the back, which swings behind its wearer, with locks beside the face that fall in front of the shoulders.
    private void Flowing(Hairdresser hair, ((float Turn, float Height) Front, (float Turn, float Height) Back) parting, float hem, float front, float wave = 0)
    {
        hair.Scalp(0.016f);
        hair.Loosen(new Profile((0.158f, front * 0.7f), (0.19f, front), (0.25f, MathF.Min(front, hem * 0.74f)), (0.3f, hem * 0.88f), (0.5f, hem)));
        hair.Comb(parting, 0.012f, hair.Cut(0.29f, 0.71f, 10, new Profile((0.3f, hem * 0.88f), (0.5f, hem)), 0.3f), false, 0.55f, wave * 0.6f, 0.02f, -0.16f);
        hair.Comb(parting, 0.021f, hair.Cut(0.25f, 0.75f, 11, new Profile((0.25f, hem * 0.74f), (0.36f, hem * 0.88f), (0.5f, hem * 0.94f)), 0.36f), false, 0.45f, wave, 0.035f);
        hair.Comb(parting, 0.021f, [new(0.158f, front * 0.7f, 0.4f, 0.02f), new(0.19f, front, 0.24f, 0.01f, 0.003f), new(0.226f, front * 0.8f, 0.1f), new(0.262f, front * 0.9f, 0.0f, 0, 0.003f)], false, 0.45f, wave);
        hair.Comb(parting, 0.021f, [new(-0.262f, front * 0.9f, 0.0f, 0, 0.003f), new(-0.226f, front * 0.8f, 0.1f), new(-0.19f, front, 0.24f, -0.01f, 0.003f), new(-0.158f, front * 0.7f, 0.4f, -0.02f)], false, 0.45f, wave);
    }

    // Locks to either side of a parting in the middle, which leave the brow free.
    private void Curtains(Hairdresser hair, float low)
    {
        foreach (int side in sides)
        {
            Tress[] locks = [new(side * 0.072f, 0.55f, 0.76f, side * 0.04f), new(side * 0.112f, 0.42f, 0.7f, side * 0.045f, 0.003f), new(side * 0.15f, low - 0.1f, 0.58f, side * 0.035f)];
            hair.Comb(((0, 0.88f), (0.5f, 0.95f)), 0.02f, side > 0 ? locks : [.. locks.Reverse()], false, 0.4f);
        }
    }

    // A wild mane down to the shoulders, with a braid before each ear.
    private void Mane(Hairdresser hair)
    {
        Physique body = hair.Fit.Body;
        hair.Scalp(0.006f);
        hair.Loosen(new Profile((0.235f, -0.14f), (0.25f, -0.24f), (0.5f, -0.48f)), 0.5f, 0.6f);
        hair.Comb(whorl, 0.012f, hair.Cut(0.25f, 0.75f, 7, new Profile((0.25f, -0.24f), (0.5f, -0.48f)), 0.3f, 1, 0.01f), false, 0.55f, 0.004f, 0.02f, tone: -0.18f);
        hair.Comb(whorl, 0.024f, hair.Cut(0.235f, 0.765f, 14, new Profile((0.24f, -0.12f), (0.5f, -0.3f)), 0.36f, 1.2f, 0.022f), false, 0.5f, 0.006f, 0.02f);
        Fringe(hair, [new(-0.12f, 0.46f, 0.69f, -0.03f), new(-0.074f, 0.53f, 0.7f, -0.035f, 0.003f), new(0.07f, 0.54f, 0.7f, 0.035f, 0.003f), new(0.118f, 0.45f, 0.69f, 0.03f)], 0.011f);

        foreach (int side in sides)
        {
            Vector3 root = body.Skull(side * 0.198f, 0.56f, 0.014f);
            hair.Braid(root, root + new Vector3(side * 0.02f, -0.25f, 0.022f), 0.031f, hair.Fit.Trim(2), new Vector3(side, 0, 0.55f).Normalized());
        }
    }

    // Drawn back smoothly to the nape, from where it hangs down in one long braid.
    private void Plaited(Hairdresser hair)
    {
        Vector3 knot = hair.Fit.Body.Skull(0.5f, 0.24f, 0.024f);
        hair.Scalp(0.006f);
        hair.Draw(OverTheEars(hair), (0.5f, 0.24f), 0.012f, 0.016f, 17);
        hair.Braid(knot, knot + new Vector3(0, -0.52f, -0.06f), 0.08f, hair.Fit.Trim(1));
    }

    // Short thick curls all around.
    private void Ringlets(Hairdresser hair)
    {
        hair.Scalp(0.006f);
        hair.Mat((_, _) => 0.06f, 0.06f, 0.044f, 0.06f, 0);
        int count = 0;

        foreach ((float from, int curls, float height) in new[] { (0.37f, 7, 0.24f), (0.325f, 9, 0.36f), (0.27f, 11, 0.48f), (0.235f, 13, 0.59f), (0.2f, 14, 0.69f) })
        {
            for (int curl = 0; curl < curls; curl++, count++)
            {
                hair.Curl(Mathf.Lerp(from, 1 - from, (float)curl / (curls - 1)), height + (0.02f * MathF.Sin(count * 2.3f)), 0.17f * MathF.Sin(count * 1.7f), 0.036f + (0.005f * MathF.Sin(count * 3.1f)));
            }
        }

        foreach ((float turn, float height, float heading) in new[] { (0.198f, 0.52f, 0.02f), (0.176f, 0.66f, 0.1f), (0.13f, 0.72f, -0.08f), (0.085f, 0.735f, 0.1f), (0.04f, 0.735f, -0.05f), (-0.005f, 0.735f, 0.12f), (-0.05f, 0.735f, 0.04f), (-0.095f, 0.735f, -0.1f), (-0.138f, 0.71f, 0.06f), (-0.176f, 0.66f, -0.1f), (-0.198f, 0.52f, -0.02f) })
        {
            hair.Curl(turn, height, heading, 0.034f);
        }
    }

    // Tousled hair that shows under a wide brim.
    private void Shaggy(Hairdresser hair)
    {
        hair.Scalp(0.006f);
        hair.Mat((_, _) => 0.05f, 0.084f, 0.052f, 0.14f, from: 0.17f);
        Thatch(hair, 0.112f, 0.3f, 0.6f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.196f, 0.5f, side * 0.01f, 0.06f, 0.08f, 0.036f, 0.08f);
            hair.Tuft(side * 0.182f, 0.64f, side * 0.02f, 0.12f, 0.1f, 0.046f, 0.1f);
            hair.Tuft(side * 0.235f, 0.6f, side * 0.06f, 0.2f, 0.1f, 0.052f, 0.12f);
        }
    }
}
