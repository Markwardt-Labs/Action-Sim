namespace Markwardt.ActionSim;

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
            new("Pointed hat", Fashion.Feminine, [new("Hat", Dye.Plum), new("Band", Dye.Gold), new("Buckle", Dye.Silver)], PointedHat),
            new("Bandana", Fashion.Masculine, [new("Cloth", Dye.Scarlet), new("Tails", Dye.Scarlet)], Bandana),
            new("Goggles", Fashion.Masculine, [new("Frames", Dye.Brown), new("Lenses", Dye.Cyan), new("Strap", Dye.Charcoal)], Goggles),
            new("Circlet", Fashion.Feminine, [new("Band", Dye.Gold), new("Gem", Dye.Cyan)], Circlet),
            new("Sun hat", Fashion.Feminine, [new("Straw", Dye.Tan), new("Ribbon", Dye.Rose)], SunHat),
            new("Bow", Fashion.Feminine, [new("Bow", Dye.Crimson)], Bow),
            new("Knight helm", Fashion.Masculine, [new("Helm", Dye.Silver), new("Trim", Dye.Gold), new("Plume", Dye.Crimson)], KnightHelm),
            new("Horned helm", Fashion.Masculine, [new("Helm", Dye.Slate), new("Horns", Dye.Cream), new("Rim", Dye.Gold)], HornedHelm),
            new("Winged helm", Fashion.Feminine, [new("Helm", Dye.White), new("Wings", Dye.Gold), new("Gem", Dye.Azure)], WingedHelm),
            new("Oilskin hat", Fashion.Masculine, [new("Hat", Dye.Ochre), new("Lining", Dye.Brown)], OilskinHat),
            new("Stationmaster's cap", Fashion.Masculine, [new("Cap", Dye.Navy), new("Band", Dye.Charcoal), new("Badge", Dye.Tan)], StationmastersCap),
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
        hair.Scalp(0.018f);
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
    }

    // Swept back from the brow as if by a gust, with points that stand out behind.
    private void Gale(Hairdresser hair)
    {
        Vector3 crown = hair.Fit.Body.Skull(0, 1);
        hair.Scalp(0.018f);
        hair.Tufts(0.41f, 0.59f, 4, 0.22f, 0.02f, 0.2f, 0.08f, 0.054f, 0.2f);
        hair.Tufts(0.34f, 0.66f, 6, 0.36f, 0.06f, 0.34f, 0.105f, 0.066f, 0.2f);
        hair.Tufts(0.36f, 0.64f, 5, 0.54f, 0.04f, 0.42f, 0.12f, 0.078f, 0.16f);
        hair.Tufts(0.35f, 0.65f, 5, 0.72f, 0.04f, 0.46f, 0.135f, 0.086f, 0.12f);
        hair.Tufts(0.36f, 0.64f, 4, 0.88f, 0.04f, 0.5f, 0.15f, 0.09f, 0.08f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.215f, 0.56f, side * 0.13f, 0.12f, 0.085f, 0.05f, 0.1f);
            hair.Tuft(side * 0.27f, 0.6f, side * 0.2f, 0.36f, 0.12f, 0.066f, 0.16f);
            hair.Tuft(side * 0.185f, 0.66f, side * 0.23f, 0.2f, 0.15f, 0.066f, 0.14f);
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
        hair.Comb(((-0.08f, 0.87f), (-0.3f, 0.95f)), 0.022f, hair.Cut(0.3f, 0.7f, 7, new Profile((0.3f, -0.02f), (0.5f, -0.1f)), 0.24f), false, 0.7f);
        hair.Comb(
            ((-0.08f, 0.87f), (-0.3f, 0.95f)),
            0.03f,
            [
                new(-0.01f, 0.54f, 0.72f, 0.05f, 0.004f), new(0.036f, 0.46f, 0.7f, 0.07f), new(0.085f, 0.42f, 0.66f, 0.075f, 0.003f), new(0.132f, 0.28f, 0.6f, 0.07f), new(0.172f, 0.12f, 0.44f, 0.05f, 0.003f), new(0.212f, 0.16f, 0.4f, 0.03f),
                .. hair.Cut(0.26f, 0.77f, 10, new Profile((0.2f, 0.16f), (0.35f, 0.12f), (0.5f, 0.08f)), 0.2f),
                new(0.815f, 0.1f, 0.4f, -0.01f), new(0.852f, 0.24f, 0.56f, -0.02f, 0.003f), new(0.885f, 0.44f, 0.7f, -0.02f)
            ],
            true);
    }

    // A smooth cut to the jaw with a level fringe, whose ends turn inward.
    private void Bob(Hairdresser hair)
    {
        hair.Scalp(0.018f);
        hair.Comb(whorl, 0.024f, hair.Cut(0.2f, 0.8f, 9, new Profile((0.2f, 0.06f), (0.5f, 0.02f)), 0.1f, 1, -0.02f), false, 0.4f);
        hair.Comb(
            whorl,
            0.034f,
            [
                .. hair.Cut(0, 0.112f, 4, new Profile((0, 0.56f), (0.12f, 0.54f)), 0.11f, 0.7f), new(0.15f, 0.12f, 0.42f, 0.01f, 0.002f, -0.012f), new(0.19f, 0.03f, 0.26f, 0, 0, -0.02f),
                .. hair.Cut(0.235f, 0.765f, 9, new Profile((0.2f, 0.03f), (0.5f, 0.03f)), 0.14f, 0.7f, -0.024f),
                new(0.81f, 0.03f, 0.26f, 0, 0, -0.02f), new(0.85f, 0.12f, 0.42f, -0.01f, 0.002f, -0.012f), .. hair.Cut(0.888f, 0.963f, 3, new Profile((0, 0.56f), (0.12f, 0.54f)), 0.11f, 0.7f)
            ],
            true,
            0.24f);
    }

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
        hair.Scalp(0.014f);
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
        hair.Draw([.. hair.Hairline().Select(place => (place.Turn, Over(MathF.Min(place.Turn, 1 - place.Turn), place.Height)))], (0.5f, 0.24f), 0.024f, 0.02f, 17);
        hair.Braid(knot, knot + new Vector3(0, -0.52f, -0.06f), 0.082f, hair.Fit.Trim(0));
        Side(hair, 0.045f);
        Temples(hair, 0.02f, 0.03f);

        // Hair drawn to a knot this low runs over the ears. It would cross itself if it started above them.
        float Over(float turn, float height)
            => turn is > 0.2f and < 0.345f ? Mathf.Lerp(0.52f, 0.33f, (turn - 0.2f) / 0.145f) : height;
    }

    // A crest of tall points from the brow to the nape between closely cropped sides.
    private void Crest(Hairdresser hair)
    {
        hair.Scalp(0.01f, null, -0.16f);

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
        hair.Scalp(0.026f);
        hair.Comb(whorl, 0.02f, hair.Cut(0.2f, 0.8f, 9, new Profile((0.2f, -0.1f), (0.5f, -0.2f)), 0.24f, 1, 0.02f), false, 0.4f);
        hair.Comb(
            ((-0.03f, 0.88f), (0.5f, 0.96f)),
            0.046f,
            [
                new(0.045f, 0.57f, 0.74f, 0.05f, 0.002f, 0.016f), new(0.105f, 0.48f, 0.68f, 0.06f, 0, 0.016f), new(0.158f, 0.18f, 0.44f, 0.04f, 0.004f, 0.024f), new(0.2f, -0.06f, 0.24f, 0.02f, 0, 0.034f),
                .. hair.Cut(0.25f, 0.75f, 8, new Profile((0.2f, -0.04f), (0.5f, -0.02f)), 0.26f, 1, 0.036f),
                new(0.8f, -0.06f, 0.24f, -0.02f, 0, 0.034f), new(0.842f, 0.18f, 0.44f, -0.03f, 0.004f, 0.024f), new(0.888f, 0.5f, 0.7f, -0.04f, 0, 0.016f), new(0.935f, 0.6f, 0.76f, -0.02f, 0.004f, 0.012f)
            ],
            true,
            0.1f,
            0.012f);
    }

    private void PeakedCap(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint crown = fit.Trim(0);
        hair.Press(new Profile((0, 0.72f), (0.15f, 0.71f), (0.3f, 0.63f), (0.5f, 0.57f)), 0.018f);
        Under(hair);
        Fringe(hair, [new(-0.11f, 0.52f, 0.74f, -0.02f), new(-0.062f, 0.57f, 0.76f, -0.01f, 0.003f), new(-0.014f, 0.52f, 0.76f), new(0.034f, 0.58f, 0.76f, 0.01f, 0.003f), new(0.08f, 0.53f, 0.76f, 0.02f), new(0.122f, 0.46f, 0.74f, 0.02f)], 0.016f);
        Sheet cap = hair.Cover(crown, 0.034f, new Profile((0, 0.72f), (0.15f, 0.71f), (0.3f, 0.63f), (0.5f, 0.57f)), 0.012f, 0.014f);

        foreach (float turn in new[] { 0.125f, 0.25f, 0.375f, 0.5f, 0.625f, 0.75f, 0.875f })
        {
            cap.Seam(turn, [new(0, 0.1f), new(0, 1)], false, 0.6f);
        }

        cap.Chevrons(fit.Trim(2), 0, new Vector2(0, 0.42f), 0.07f).Trim(crown.Lit(-0.35f), 0.016f, Edges.Start).Stud(crown.Lit(-0.6f), 0.18f, new Vector2(0, 0.62f), 0.005f).Stud(crown.Lit(-0.6f), 0.82f, new Vector2(0, 0.62f), 0.005f);
        Sheet visor = hair.Turned(fit.Trim(1), 0.1f, [(0.006f, 0.112f, 0.12f), (0, 0.128f, 0.17f), (-0.02f, 0.122f, 0.226f)], 0.009f, span: (-0.19f, 0.19f), middle: hair.Brow + new Vector3(0, 0.012f, 0.006f));
        visor.Ring(0.62f, 0.5f).Ring(0.8f, 0.5f).Trim(fit.Trim(1).Lit(-0.4f), 0.006f, Edges.End).Dab(0.3f, 0, new Vector2(0, 0.6f), new Vector2(0.07f, 0.35f));
        hair.Ball(fit.Body.Skull(0, 1, 0.05f), new Vector3(0.017f, 0.009f, 0.017f), fit.Trim(2));
    }

    private void Beret(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Vector3 middle = hair.Brow + new Vector3(0.012f, 0.045f, -0.004f);
        hair.Press(new Profile((0, 0.86f), (0.5f, 0.84f)), 0.02f);
        hair.Scalp(0.016f);
        hair.Comb(whorl, 0.02f, hair.Cut(0.22f, 0.78f, 9, new Profile((0.2f, -0.06f), (0.5f, -0.16f)), 0.2f), false, 0.6f);
        hair.Comb(
            whorl,
            0.028f,
            [
                new(0.02f, 0.55f, 0.74f), new(0.066f, 0.58f, 0.74f, 0.01f), new(0.11f, 0.52f, 0.72f, 0.01f), new(0.152f, 0.16f, 0.5f, 0.01f, 0.003f), new(0.19f, -0.04f, 0.3f),
                .. hair.Cut(0.235f, 0.765f, 9, new Profile((0.2f, 0.0f), (0.5f, -0.04f)), 0.18f, 1, 0.008f),
                new(0.81f, -0.04f, 0.3f), new(0.848f, 0.16f, 0.5f, -0.01f, 0.003f), new(0.89f, 0.52f, 0.72f, -0.01f), new(0.934f, 0.57f, 0.74f, -0.01f), new(0.977f, 0.53f, 0.74f)
            ],
            true);
        Sheet beret = hair.Turned(fit.Trim(0), 0.2f, [(-0.004f, 0.108f, 0.116f), (0.014f, 0.152f, 0.158f), (0.044f, 0.166f, 0.172f), (0.074f, 0.128f, 0.134f), (0.09f, 0.05f, 0.054f), (0.093f, 0, 0)], middle: middle, roll: -0.26f);
        beret.Light((_, along, _) => (-0.45f * Mathf.SmoothStep(0.36f, 0.05f, along)) + (0.24f * MathF.Exp(-MathF.Pow((along - 0.62f) / 0.14f, 2)))).Gathers(0.12f, 0.42f, 0.05f, 0.35f);
        hair.Turned(fit.Trim(1), 0.2f, [(-0.012f, 0.106f, 0.114f), (0.006f, 0.112f, 0.12f)], 0.008f, middle: middle, roll: -0.26f).Ring(0.18f, 0.5f).Ring(0.82f, 0.5f);
        Basis lean = new Basis(Vector3.Back, -0.26f) * new Basis(Vector3.Right, -0.2f);
        hair.Ball(middle + (lean * new Vector3(0, 0.1f, 0)), new Vector3(0.008f, 0.016f, 0.008f), fit.Trim(0));
        hair.Ball(middle + (lean * new Vector3(0.09f, 0.032f, 0.118f)), new Vector3(0.018f, 0.018f, 0.012f), fit.Trim(1));
    }

    private void PointedHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint hat = fit.Trim(0);
        Vector3 middle = hair.Brow + new Vector3(0, 0.022f, -0.004f);
        hair.Press(new Profile((0, 0.74f), (0.5f, 0.66f)), 0.014f);
        Flowing(hair, whorl, -0.85f, -0.35f);
        Fringe(hair, [new(-0.118f, 0.5f, 0.74f, -0.02f), new(-0.07f, 0.55f, 0.76f, -0.01f, 0.003f), new(-0.022f, 0.575f, 0.76f), new(0.026f, 0.53f, 0.76f, 0.01f, 0.003f), new(0.074f, 0.56f, 0.76f, 0.02f), new(0.12f, 0.48f, 0.74f, 0.02f)], 0.02f);
        Sheet brim = hair.Turned(hat, 0.16f, [(-0.03f, 0.268f, 0.276f), (-0.014f, 0.235f, 0.243f), (0.004f, 0.17f, 0.18f), (0.016f, 0.118f, 0.128f), (0.026f, 0.1f, 0.11f)], 0.008f, hat.Lit(-0.6f), middle: middle);
        brim.Trim(hat.Lit(-0.45f), 0.013f, Edges.Start).Rumple(0.1f, new Vector2(0, 0.4f), new Vector2(0.3f, 0.2f), 4, 0.2f, 0.1f, 0.3f, 0.022f).Rumple(0.6f, new Vector2(0, 0.4f), new Vector2(0.3f, 0.2f), 4, 0.2f, 0.1f, 0.3f, 0.022f);
        Vector3 root = middle + new Vector3(0, 0.006f, -0.002f);
        Sheet cone = hair.Horn(hat, [root, root + new Vector3(0.002f, 0.12f, -0.018f), root + new Vector3(0.008f, 0.22f, -0.05f), root + new Vector3(0.02f, 0.285f, -0.115f), root + new Vector3(0.036f, 0.29f, -0.19f)], 0.25f, 1.06f, Vector3.Back);
        cone.Light((_, along, _) => 0.12f - (0.3f * along)).Rumple(0.25f, new Vector2(0, 0.42f), new Vector2(0.06f, 0.16f), 4, 0.12f, 0.3f, 0.5f, 0.016f).Rumple(0.7f, new Vector2(0, 0.42f), new Vector2(0.06f, 0.16f), 4, 0.12f, -0.3f, 0.5f, 0.016f).Rumple(0, new Vector2(0, 0.45f), new Vector2(0.05f, 0.14f), 3, 0.1f, 0.2f, 0.45f, 0.015f);
        hair.Turned(fit.Trim(1), 0.16f, [(0.018f, 0.134f, 0.142f), (0.05f, 0.126f, 0.134f)], 0.007f, middle: middle).Ring(0.16f, 0.5f).Ring(0.84f, 0.5f);
        Sheet buckle = hair.Ball(middle + new Vector3(0, 0.055f, 0.126f), new Vector3(0.03f, 0.026f, 0.011f), fit.Trim(2) with { Gloss = 0.4f });
        buckle.Cover(fit.Trim(1).Lit(-0.5f), (across, along, turn) => MathF.Abs(turn) < 0.25f ? 0.012f - MathF.Max(MathF.Abs(across), MathF.Abs(along - 0.5f) * 0.05f) : -1);
    }

    private void Bandana(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint cloth = fit.Trim(0);
        Paint tails = fit.Trim(1);
        hair.Press(new Profile((0, 0.755f), (0.2f, 0.71f), (0.35f, 0.58f), (0.5f, 0.48f)), 0.016f);
        Under(hair);
        Fringe(hair, [new(-0.13f, 0.44f, 0.76f, -0.02f), new(-0.08f, 0.52f, 0.77f, -0.02f, 0.003f), new(-0.03f, 0.56f, 0.78f, -0.01f), new(0.022f, 0.48f, 0.78f, 0.01f, 0.003f), new(0.074f, 0.55f, 0.77f, 0.02f), new(0.126f, 0.43f, 0.76f, 0.03f)], 0.02f);
        Sheet cover = hair.Cover(cloth, 0.03f, new Profile((0, 0.755f), (0.2f, 0.71f), (0.35f, 0.58f), (0.5f, 0.48f)), 0.009f);
        cover.Trim(cloth.Lit(-0.4f), 0.022f, Edges.Start).Ring(0.13f, 0.6f);

        for (int spot = 0; spot < 14; spot++)
        {
            cover.Stud(cloth.Lit(0.55f), spot / 14f, new Vector2(0, spot % 2 == 0 ? 0.32f : 0.56f), 0.0075f);
        }

        foreach (int side in sides)
        {
            cover.Crease(0.5f, new Vector2(side * 0.012f, 0.04f), new Vector2(side * 0.12f, 0.24f), 0.012f, side * 0.5f, 0.01f).Crease(0.5f, new Vector2(side * 0.01f, 0.05f), new Vector2(side * 0.07f, 0.42f), 0.012f, side * -0.45f, 0.01f);
        }

        Vector3 knot = fit.Body.Skull(0.5f, 0.52f, 0.04f);
        hair.Ball(knot, new Vector3(0.028f, 0.022f, 0.02f), tails);

        foreach (int side in sides)
        {
            Vector3 end = knot + new Vector3(side * 0.08f, side > 0 ? -0.25f : -0.19f, -0.085f);
            hair.Strand([knot, knot + new Vector3(side * 0.034f, -0.05f, -0.045f), knot + new Vector3(side * 0.055f, -0.14f, -0.07f), end], 0.062f, 0.16f, Vector3.Forward, hair.Chain(knot, end, 0.4f), tails, 0.7f);
        }
    }

    private void Goggles(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint frames = fit.Trim(0) with { Gloss = 0.2f };
        Tousled(hair);
        hair.Turned(fit.Trim(2), 0.26f, [(-0.015f, 0.126f, 0.138f), (0.015f, 0.125f, 0.136f)], 0.007f, middle: hair.Brow + new Vector3(0, 0.0f, 0.004f)).Ring(0.16f, 0.5f).Ring(0.84f, 0.5f);

        foreach (int side in sides)
        {
            Vector3 facing = new Vector3(side * 0.36f, 0.28f, 1).Normalized();
            Vector3 lens = fit.Body.Skull(side * 0.075f, 0.79f, 0.056f);
            hair.Rim(frames, lens, facing, 0.041f, 0.032f);
            hair.Lens(fit.Trim(1) with { Gloss = 0.6f, Glow = 0.12f }, lens + (facing * 0.003f), facing, 0.034f);
        }

        hair.Ball(fit.Body.Skull(0, 0.79f, 0.062f), new Vector3(0.018f, 0.01f, 0.011f), frames);
    }

    private void Circlet(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint band = fit.Trim(0) with { Gloss = 0.35f };
        Vector3 middle = hair.Brow + new Vector3(0, -0.012f, 0.002f);
        Flowing(hair, ((0, 0.87f), (0.5f, 0.95f)), -0.6f, -0.25f);

        foreach (int side in sides)
        {
            hair.Comb(((0, 0.88f), (0.5f, 0.95f)), 0.034f, side > 0 ? [new(0.075f, 0.56f, 0.76f, 0.03f), new(0.122f, 0.4f, 0.7f, 0.04f, 0.003f), new(0.16f, 0.14f, 0.56f, 0.03f)] : [new(-0.16f, 0.14f, 0.56f, -0.03f), new(-0.122f, 0.4f, 0.7f, -0.04f, 0.003f), new(-0.075f, 0.56f, 0.76f, -0.03f)]);
        }

        hair.Turned(band, 0.2f, [(-0.008f, 0.116f, 0.128f), (0, 0.118f, 0.13f), (0.008f, 0.116f, 0.128f)], 0.006f, middle: middle).Ring(0.5f, 0.5f);

        foreach (int side in sides)
        {
            Vector3 root = middle + new Vector3(side * 0.012f, 0.03f, 0.13f);
            hair.Horn(band, [root, root + new Vector3(side * 0.026f, 0.022f, -0.002f), root + new Vector3(side * 0.056f, 0.044f, -0.018f)], 0.016f, 0.5f, Vector3.Back);
        }

        hair.Ball(middle + new Vector3(0, 0.03f, 0.134f), new Vector3(0.017f, 0.023f, 0.01f), band);
        hair.Ball(middle + new Vector3(0, 0.03f, 0.139f), new Vector3(0.012f, 0.017f, 0.01f), fit.Trim(1) with { Gloss = 0.5f, Glow = 0.3f });
    }

    private void SunHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint straw = fit.Trim(0);
        Paint ribbon = fit.Trim(1);
        Vector3 middle = hair.Brow + new Vector3(0, 0.024f, -0.002f);
        hair.Press(new Profile((0, 0.74f), (0.5f, 0.66f)), 0.014f);
        Flowing(hair, whorl, -0.65f, -0.3f);
        Fringe(hair, [new(-0.12f, 0.5f, 0.74f, -0.02f), new(-0.072f, 0.555f, 0.76f, -0.01f, 0.003f), new(-0.024f, 0.58f, 0.76f), new(0.024f, 0.54f, 0.76f, 0, 0.003f), new(0.072f, 0.57f, 0.76f, 0.01f), new(0.12f, 0.5f, 0.74f, 0.02f)], 0.02f);
        Sheet hat = hair.Turned(straw, 0.16f, [(-0.036f, 0.272f, 0.28f), (-0.012f, 0.22f, 0.228f), (0.006f, 0.15f, 0.16f), (0.014f, 0.118f, 0.126f), (0.062f, 0.112f, 0.12f), (0.1f, 0.086f, 0.094f), (0.114f, 0.03f, 0.034f), (0.115f, 0, 0)], 0.007f, straw.Lit(-0.5f), middle: middle);
        hat.Light((across, along, _) => 0.24f * MathF.Sin(across * MathF.Tau / 0.012f) * MathF.Sin(along * hat.Pace * MathF.Tau / 0.012f)).Trim(straw.Lit(-0.4f), 0.01f, Edges.Start);
        hair.Turned(ribbon, 0.16f, [(0.012f, 0.124f, 0.132f), (0.05f, 0.118f, 0.126f)], 0.007f, middle: middle).Crease(0, new Vector2(-0.14f, 0.35f), new Vector2(0.14f, 0.55f), 0.009f, 0.45f).Crease(0.5f, new Vector2(-0.14f, 0.55f), new Vector2(0.14f, 0.4f), 0.009f, 0.45f);
        Vector3 knot = middle + new Vector3(0.112f, 0.036f, 0.05f);
        fit.Bow(ribbon, Bind.To(BodyBone.Head), knot, 0.12f, new Vector3(1, 0, 0.42f));
        hair.Strand([knot, knot + new Vector3(0.05f, -0.03f, -0.03f), knot + new Vector3(0.09f, -0.09f, -0.05f)], 0.034f, 0.16f, new Vector3(1, 0.4f, 0), null, ribbon, 0.7f);
    }

    private void Bow(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint bow = fit.Trim(0);
        Flowing(hair, ((-0.035f, 0.87f), (0.5f, 0.95f)), -0.75f, -0.35f);
        Side(hair, -0.035f);
        Vector3 knot = fit.Body.Skull(0.5f, 0.78f, 0.064f);
        fit.Bow(bow, Bind.To(BodyBone.Head), knot, 0.22f, new Vector3(0, 0.2f, -1));

        foreach (int side in sides)
        {
            Vector3 end = knot + new Vector3(side * 0.085f, side > 0 ? -0.24f : -0.2f, -0.08f);
            hair.Strand([knot, knot + new Vector3(side * 0.03f, -0.05f, -0.045f), knot + new Vector3(side * 0.06f, -0.14f, -0.07f), end], 0.056f, 0.16f, Vector3.Forward, hair.Chain(knot, end, 0.45f), bow, 0.7f);
        }
    }

    private void KnightHelm(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint helm = fit.Trim(0) with { Gloss = 0.35f };
        Paint trim = fit.Trim(1) with { Gloss = 0.3f };
        Paint plume = fit.Trim(2);
        Profile edge = new((0, 0.69f), (0.07f, 0.68f), (0.125f, 0.6f), (0.16f, 0.4f), (0.19f, 0.13f), (0.24f, 0.1f), (0.29f, 0.26f), (0.36f, 0.3f), (0.5f, 0.26f));
        hair.Press(edge, 0.016f);
        hair.Scalp(0.014f);
        hair.Tufts(0.38f, 0.62f, 6, 0.24f, 0, 0.1f, 0.085f, 0.05f, 0.15f);
        Fringe(hair, [new(-0.085f, 0.54f, 0.72f, -0.01f), new(-0.04f, 0.575f, 0.73f, -0.01f, 0.003f), new(0.004f, 0.55f, 0.73f), new(0.048f, 0.58f, 0.73f, 0.01f, 0.003f), new(0.09f, 0.53f, 0.72f, 0.01f)], 0.014f);
        Sheet cover = hair.Cover(helm, 0.034f, edge, 0.012f, 0.012f);
        cover.Polish().Trim(trim, 0.015f, Edges.Start).Ring(0.56f, 0.7f);

        foreach (int side in sides)
        {
            cover.Seam(side * 0.25f, [new(0, 0.2f), new(0, 0.56f)], false, 0.7f).Stud(trim, side * 0.25f, new Vector2(0, 0.6f), 0.012f).Stud(trim, side * 0.12f, new Vector2(0, 0.34f), 0.006f).Stud(trim, side * 0.4f, new Vector2(0, 0.34f), 0.006f);
        }

        hair.Horn(trim, [fit.Body.Skull(0, 0.71f, 0.036f), fit.Body.Skull(0, 0.86f, 0.044f), fit.Body.Skull(0, 0.97f, 0.05f), fit.Body.Skull(0.5f, 0.97f, 0.05f), fit.Body.Skull(0.5f, 0.84f, 0.044f), fit.Body.Skull(0.5f, 0.62f, 0.036f)], 0.038f, 0.8f, Vector3.Back);
        Vector3 root = fit.Body.Skull(0.5f, 0.985f, 0.05f);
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
        hair.Press(new Profile((0, 0.7f), (0.2f, 0.66f), (0.34f, 0.52f), (0.5f, 0.42f)), 0.016f);
        Under(hair);
        Fringe(hair, [new(-0.115f, 0.5f, 0.72f, -0.02f), new(-0.068f, 0.55f, 0.73f, -0.01f, 0.003f), new(0.068f, 0.55f, 0.73f, 0.01f, 0.003f), new(0.115f, 0.5f, 0.72f, 0.02f)], 0.016f);
        Sheet cover = hair.Cover(helm, 0.034f, new Profile((0, 0.7f), (0.2f, 0.66f), (0.34f, 0.52f), (0.5f, 0.42f)), 0.012f, 0.014f);
        cover.Polish(0.4f).Trim(rim, 0.026f, Edges.Start);

        foreach (float turn in new[] { 0, 0.25f, 0.5f, 0.75f })
        {
            cover.Line(rim, turn, 0.022f, [new(0, 0), new(0, 1)], false).Seam(turn, [new(-0.013f, 0.12f), new(-0.013f, 1)], false, 0.6f).Seam(turn, [new(0.013f, 0.12f), new(0.013f, 1)], false, 0.6f).Stud(helm, turn, new Vector2(0, 0.4f), 0.005f);
        }

        for (int stud = 0; stud < 16; stud++)
        {
            cover.Stud(helm.Lit(0.3f), (stud + 0.5f) / 16, new Vector2(0, 0.07f), 0.0055f);
        }

        Vector3 brow = fit.Body.Skull(0, 0.7f, 0.034f);
        hair.Horn(rim, [brow + new Vector3(0, 0.02f, 0.002f), brow + new Vector3(0, -0.02f, 0.01f), brow + new Vector3(0, -0.062f, 0.012f)], 0.03f, 0.4f, Vector3.Back);

        foreach (int side in sides)
        {
            Vector3 root = fit.Body.Skull(side * 0.23f, 0.84f, 0.018f);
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
        hair.Press(edge, 0.018f);
        Flowing(hair, whorl, -0.8f, -0.35f);
        Fringe(hair, [new(-0.112f, 0.5f, 0.73f, -0.02f), new(-0.066f, 0.555f, 0.74f, -0.01f, 0.003f), new(-0.02f, 0.58f, 0.74f), new(0.026f, 0.54f, 0.74f, 0, 0.003f), new(0.072f, 0.57f, 0.74f, 0.01f), new(0.116f, 0.5f, 0.73f, 0.02f)], 0.016f);
        Sheet cover = hair.Cover(helm, 0.038f, edge, 0.011f, 0.012f);
        cover.Polish(0.4f).Trim(wings, 0.014f, Edges.Start).Ring(0.2f, 0.6f).Seam(0, [new(-0.02f, 0.3f), new(-0.012f, 1)], true, 0.6f).Seam(0, [new(0.02f, 0.3f), new(0.012f, 1)], true, 0.6f).Seam(0.5f, [new(0, 0.1f), new(0, 1)], false, 0.6f);
        Vector3 brow = fit.Body.Skull(0, 0.75f, 0.048f);
        hair.Ball(brow, new Vector3(0.024f, 0.03f, 0.011f), wings);
        hair.Ball(brow + new Vector3(0, 0, 0.006f), new Vector3(0.017f, 0.022f, 0.012f), fit.Trim(2) with { Gloss = 0.5f, Glow = 0.25f });

        foreach (int side in sides)
        {
            Vector3 root = fit.Body.Skull(side * 0.25f, 0.66f, 0.046f);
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
        hair.Press(edge, 0.016f);
        Under(hair);
        Fringe(hair, [new(-0.12f, 0.46f, 0.74f, -0.02f), new(-0.07f, 0.55f, 0.76f, -0.01f, 0.003f), new(-0.02f, 0.5f, 0.77f), new(0.03f, 0.57f, 0.77f, 0.01f, 0.003f), new(0.078f, 0.51f, 0.76f, 0.02f), new(0.124f, 0.44f, 0.74f, 0.02f)], 0.018f);
        Sheet crown = hair.Cover(hat, 0.032f, edge, 0.01f, 0.018f);

        foreach (float turn in new[] { 0, 0.17f, 0.33f, 0.5f, 0.67f, 0.83f })
        {
            crown.Seam(turn, [new(0, 0), new(0, 1)], false, 0.9f).Dab(0.3f, turn + 0.085f, new Vector2(0, 0.55f), new Vector2(0.018f, 0.24f));
        }

        Sheet brim = hair.Brim(hat, fit.Trim(1), edge, 0.03f, new Profile((0, 0.042f), (0.12f, 0.046f), (0.25f, 0.06f), (0.38f, 0.105f), (0.5f, 0.13f)), new Profile((0, -0.026f), (0.1f, -0.012f), (0.22f, 0.02f), (0.36f, 0.062f), (0.5f, 0.088f)));
        brim.Ring(0.36f, 0.55f).Ring(0.6f, 0.55f).Ring(0.82f, 0.55f).Trim(seam, 0.007f, Edges.End);
        hair.Ball(fit.Body.Skull(0, 1, 0.05f), new Vector3(0.012f, 0.007f, 0.012f), seam);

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
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.71f), (0.5f, 0.66f)), 0.014f);
        Under(hair);
        Fringe(hair, [new(-0.124f, 0.5f, 0.74f, -0.02f), new(-0.078f, 0.6f, 0.76f, -0.02f, 0.003f), new(-0.03f, 0.62f, 0.76f, -0.01f), new(0.02f, 0.59f, 0.76f, 0.01f, 0.003f), new(0.07f, 0.62f, 0.76f, 0.02f), new(0.122f, 0.5f, 0.74f, 0.02f)], 0.014f);
        Sheet crown = hair.Turned(cloth, 0.12f, [(0.03f, 0.111f, 0.121f), (0.044f, 0.116f, 0.127f), (0.074f, 0.143f, 0.155f), (0.086f, 0.146f, 0.158f), (0.095f, 0.137f, 0.149f), (0.099f, 0.07f, 0.076f), (0.1f, 0, 0)], middle: middle);
        crown.Ring(0.49f, 0.9f).Ring(0.53f, 0.4f).Light((_, along, _) => (-0.35f * Mathf.SmoothStep(0.3f, 0.05f, along)) + (0.2f * MathF.Exp(-MathF.Pow((along - 0.42f) / 0.08f, 2))));

        foreach (float turn in new[] { 0.25f, 0.5f, 0.75f, 0 })
        {
            crown.Seam(turn, [new(0, 0.08f), new(0, 0.5f)], false, 0.6f);
        }

        hair.Turned(band, 0.12f, [(-0.014f, 0.112f, 0.122f), (0.034f, 0.113f, 0.123f)], 0.008f, middle: middle).Ring(0.14f, 0.6f).Ring(0.86f, 0.6f).Light((across, _, _) => 0.08f * MathF.Sin(across * MathF.Tau / 0.008f));
        Sheet visor = hair.Turned(polish, 0.02f, [(0, 0.11f, 0.119f), (-0.012f, 0.119f, 0.15f), (-0.034f, 0.112f, 0.186f)], 0.007f, span: (-0.18f, 0.18f), middle: middle + new Vector3(0, -0.004f, 0.004f));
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
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.73f), (0.5f, 0.69f)), 0.014f);
        Under(hair);
        Fringe(hair, [new(-0.12f, 0.5f, 0.74f, -0.02f), new(-0.072f, 0.57f, 0.76f, -0.02f, 0.003f), new(-0.024f, 0.52f, 0.76f, -0.01f), new(0.026f, 0.59f, 0.76f, 0.01f, 0.003f), new(0.076f, 0.53f, 0.76f, 0.02f), new(0.124f, 0.46f, 0.74f, 0.02f)], 0.016f);
        Sheet cap = hair.Turned(cloth, 0.05f, [(-0.014f, 0.112f, 0.122f), (0.004f, 0.129f, 0.14f), (0.024f, 0.139f, 0.152f), (0.046f, 0.133f, 0.146f), (0.066f, 0.1f, 0.112f), (0.078f, 0.05f, 0.056f), (0.081f, 0, 0)], middle: middle);
        cap.Light((across, along, _) => 0.16f * MathF.Sin(((MathF.Abs(Mathf.PosMod(across, 0.036f) - 0.018f) / 0.0065f) + (along * cap.Pace / 0.0065f)) * MathF.PI));

        foreach (float turn in new[] { 0, 0.125f, 0.25f, 0.375f, 0.5f, 0.625f, 0.75f, 0.875f })
        {
            cap.Seam(turn, [new(0, 0.12f), new(0, 1)], false, 0.8f);
        }

        cap.Light((_, along, _) => (0.16f * MathF.Exp(-MathF.Pow((along - 0.5f) / 0.16f, 2))) - (0.4f * Mathf.SmoothStep(0.2f, 0, along))).Rumple(0.25f, new Vector2(0, 0.35f), new Vector2(0.05f, 0.1f), 3, 0.09f, 0.4f, 0.4f).Rumple(0.75f, new Vector2(0, 0.35f), new Vector2(0.05f, 0.1f), 3, 0.09f, -0.4f, 0.4f);
        Sheet brim = hair.Turned(cloth.Lit(-0.1f), -0.06f, [(0.012f, 0.112f, 0.13f), (0.004f, 0.12f, 0.166f), (-0.012f, 0.11f, 0.186f)], 0.009f, span: (-0.17f, 0.17f), middle: middle + new Vector3(0, -0.012f, 0.004f));
        brim.Ring(0.7f, 0.5f).Ring(0.85f, 0.5f).Trim(cloth.Lit(-0.35f), 0.005f, Edges.End);
        hair.Ball(middle + (new Basis(Vector3.Right, -0.05f) * new Vector3(0, 0.082f * hair.Size, 0)), new Vector3(0.012f, 0.007f, 0.012f), fit.Trim(1));
    }

    // A hat for the garden, plaited of straw that comes loose at the rim, with a flat crown and a strip of cloth around it.
    private void StrawHat(Hairdresser hair)
    {
        Fitting fit = hair.Fit;
        Paint straw = fit.Trim(0);
        Vector3 middle = hair.Brow + new Vector3(0, 0.026f, -0.002f);
        hair.Press(new Profile((0, 0.76f), (0.25f, 0.73f), (0.5f, 0.68f)), 0.014f);
        Under(hair);
        Fringe(hair, [new(-0.118f, 0.48f, 0.74f, -0.02f), new(-0.07f, 0.56f, 0.76f, -0.01f, 0.003f), new(-0.022f, 0.51f, 0.76f), new(0.026f, 0.58f, 0.76f, 0.01f, 0.003f), new(0.074f, 0.52f, 0.76f, 0.02f), new(0.12f, 0.46f, 0.74f, 0.02f)], 0.018f);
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
    private void Fringe(Hairdresser hair, IReadOnlyList<Tress> locks, float thickness = 0.022f)
        => hair.Comb(whorl, thickness, locks);

    // A fringe that falls to the longer side of its parting and leaves most of the other brow free.
    private void Side(Hairdresser hair, float parting)
    {
        int way = parting > 0 ? -1 : 1;
        Tress[] locks = [new(way * -0.13f, 0.34f, 0.62f, way * -0.05f), new(way * -0.095f, 0.5f, 0.74f, way * -0.03f, 0.003f), new(way * 0.005f, 0.56f, 0.76f, way * 0.03f), new(way * 0.05f, 0.5f, 0.75f, way * 0.045f, 0.003f), new(way * 0.095f, 0.45f, 0.72f, way * 0.055f), new(way * 0.138f, 0.28f, 0.64f, way * 0.055f, 0.003f)];
        hair.Comb(((parting, 0.88f), (0.5f, 0.95f)), 0.027f, way > 0 ? locks : [.. locks.Reverse()]);
    }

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
    private void Flowing(Hairdresser hair, ((float Turn, float Height) Front, (float Turn, float Height) Back) parting, float hem, float front)
    {
        Physique body = hair.Fit.Body;
        Vector3 from = new(0, body.Chin, body.Skull(0.5f, 0.42f, 0.02f).Z);
        Func<float, Bind> swing = hair.Chain(from, from + new Vector3(0, hem * body.HeadHeight, -0.05f), 0.55f);
        hair.Scalp(0.016f);
        hair.Comb(parting, 0.02f, hair.Cut(0.29f, 0.71f, 7, new Profile((0.3f, hem * 0.88f), (0.5f, hem)), 0.26f), false, 0.5f, 0, 0.03f, swing);
        hair.Comb(parting, 0.03f, hair.Cut(0.25f, 0.75f, 10, new Profile((0.25f, hem * 0.74f), (0.36f, hem * 0.88f), (0.5f, hem * 0.94f)), 0.24f), false, 0.3f, 0, 0.05f, swing);
        hair.Comb(parting, 0.032f, [new(0.158f, front * 0.7f, 0.4f, 0.02f), new(0.19f, front, 0.24f, 0.01f, 0.003f), new(0.226f, front * 0.8f, 0.1f), new(0.262f, front * 0.9f, 0.0f, 0, 0.003f)], false, 0.35f);
        hair.Comb(parting, 0.032f, [new(-0.262f, front * 0.9f, 0.0f, 0, 0.003f), new(-0.226f, front * 0.8f, 0.1f), new(-0.19f, front, 0.24f, -0.01f, 0.003f), new(-0.158f, front * 0.7f, 0.4f, -0.02f)], false, 0.35f);
    }

    // The hair that shows under a hat.
    private void Under(Hairdresser hair)
    {
        hair.Scalp(0.014f);
        Thatch(hair, 0.112f, 0.36f, 0.6f);

        foreach (int side in sides)
        {
            hair.Tuft(side * 0.196f, 0.5f, side * 0.01f, 0.06f, 0.08f, 0.036f, 0.08f);
            hair.Tuft(side * 0.182f, 0.64f, side * 0.02f, 0.16f, 0.1f, 0.05f, 0.1f);
            hair.Tuft(side * 0.235f, 0.6f, side * 0.06f, 0.26f, 0.1f, 0.056f, 0.12f);
        }
    }
}
