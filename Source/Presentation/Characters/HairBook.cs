namespace Markwardt.ActionSim;

/// <summary>The ways to wear the hair that a player can pick from, hats and helmets among them. Each is a list of locks and shapes for the hairdresser.</summary>
internal sealed class HairBook
{
    /// <summary>Lays out every way to wear the hair.</summary>
    public HairBook()
        => All =
        [
            new("Tousled", [], Tousled),
            new("Gale", [], Gale),
            new("Parted", [], Parted),
            new("Bob", [], Bob),
            new("Long", [], Long),
            new("Ponytail", [new("Tie", Dye.Crimson)], Ponytail),
            new("Pigtails", [new("Ties", Dye.Rose)], Pigtails),
            new("Buns", [new("Pins", Dye.Gold)], Buns),
            new("Crop", [], Crop),
            new("Braid", [new("Tie", Dye.Azure)], Braid),
            new("Crest", [], Crest),
            new("Curls", [], Curls),
            new("Peaked cap", [new("Crown", Dye.Crimson), new("Visor", Dye.Charcoal), new("Button", Dye.White)], PeakedCap),
            new("Beret", [new("Beret", Dye.Navy), new("Band", Dye.Gold)], Beret),
            new("Pointed hat", [new("Hat", Dye.Plum), new("Band", Dye.Gold), new("Buckle", Dye.Silver)], PointedHat),
            new("Bandana", [new("Cloth", Dye.Scarlet), new("Tails", Dye.Scarlet)], Bandana),
            new("Goggles", [new("Frames", Dye.Brown), new("Lenses", Dye.Cyan), new("Strap", Dye.Charcoal)], Goggles),
            new("Circlet", [new("Band", Dye.Gold), new("Gem", Dye.Cyan)], Circlet),
            new("Sun hat", [new("Straw", Dye.Tan), new("Ribbon", Dye.Rose)], SunHat),
            new("Bow", [new("Bow", Dye.Crimson)], Bow),
            new("Knight helm", [new("Helm", Dye.Silver), new("Trim", Dye.Gold), new("Plume", Dye.Crimson)], KnightHelm),
            new("Horned helm", [new("Helm", Dye.Slate), new("Horns", Dye.Cream), new("Rim", Dye.Gold)], HornedHelm),
            new("Winged helm", [new("Helm", Dye.White), new("Wings", Dye.Gold), new("Gem", Dye.Azure)], WingedHelm)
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
