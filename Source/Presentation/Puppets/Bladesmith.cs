namespace Markwardt.LingeringSky;

/// <summary>
/// Makes the weapons. Each runs along the Y axis with the middle of the closed hand at the origin and its point up, and its flat is
/// turned to the front.
/// </summary>
internal sealed class Bladesmith
{
    private readonly Paint gold = new(new Color(0.88f, 0.63f, 0.23f), 0.4f);
    private readonly Paint hide = new(new Color(0.3f, 0.2f, 0.21f), 0.08f);
    private readonly Paint pale = new(new Color(0.72f, 0.94f, 1), 0, 0.4f, Flare: 1);
    private readonly Paint rose = new(new Color(1, 0.36f, 0.64f), 0, 0.8f);
    private readonly Paint dusk = new(new Color(0.24f, 0.2f, 0.42f), 0.2f);

    /// <summary>How far above the hand the point of the heroes' sword is.</summary>
    public float SwordLength { get; } = 1.12f;

    /// <summary>How far above the hand the point of the lance is.</summary>
    public float LanceLength { get; } = 1.95f;

    /// <summary>How far above the hand the point of the greatsword is.</summary>
    public float GreatswordLength { get; } = 1.72f;

    /// <summary>Makes the sword the heroes fight with: a broad leaf of steel with a strip of light down its middle, held between wings of gold.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Sword(Sculpt sculpt)
    {
        Paint steel = new(new Color(0.74f, 0.8f, 0.88f), 0.45f, Flare: 0.12f);
        Paint inlay = new(new Color(0.33f, 0.4f, 0.57f), Flare: 0.35f);
        Blade(sculpt, new BladeCut(
            0.15f,
            SwordLength,
            new Profile((0, 0.044f), (0.1f, 0.041f), (0.3f, 0.05f), (0.6f, 0.071f), (0.76f, 0.073f), (0.88f, 0.054f), (0.96f, 0.022f), (1, 0.002f)),
            new Profile((0, 0.017f), (0.6f, 0.014f), (0.9f, 0.009f), (1, 0.002f)),
            0.56f,
            (0.7f, 0.9f),
            steel,
            inlay,
            pale,
            (0.25f, 0.89f),
            0.013f));

        // A collar holds the foot of the blade.
        sculpt.Turned(gold, default, new Vector3(0, 0.125f, 0), new Vector3(0, 0.215f, 0), new Profile((0, 0.052f), (0.55f, 0.049f), (0.85f, 0.047f), (1, 0.044f)), null, 0.47f, 8, 20)
            .Polish(0.4f, 0.3f)
            .Chevrons(inlay, 0, new Vector2(0, 0.6f), 0.034f)
            .Chevrons(inlay, 0.5f, new Vector2(0, 0.6f), 0.034f);
        Feathers(sculpt, [new(0.03f, 0.138f, 0), new(0.088f, 0.13f, 0), new(0.136f, 0.17f, 0), new(0.152f, 0.27f, 0)], 0.025f);
        Feathers(sculpt, [new(0.03f, 0.124f, 0), new(0.082f, 0.104f, 0), new(0.13f, 0.12f, 0), new(0.158f, 0.178f, 0)], 0.0215f);
        Feathers(sculpt, [new(0.03f, 0.11f, 0), new(0.066f, 0.082f, 0), new(0.106f, 0.076f, 0), new(0.14f, 0.1f, 0)], 0.018f);
        Boss(sculpt, new Vector3(0, 0.125f, 0), new Vector3(0.056f, 0.05f, 0.036f), pale);
        Grip(sculpt, hide, -0.12f, 0.1f, 0.0185f);
        Knob(sculpt, new Vector3(0, -0.196f, 0), 0.084f, 0.029f);
    }

    /// <summary>Makes the greatsword of the regent: a slab of dark steel with barbs at its foot and a crack of light down its middle.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Greatsword(Sculpt sculpt)
    {
        Paint steel = new(new Color(0.5f, 0.45f, 0.66f), 0.4f);
        Paint inlay = new(new Color(0.2f, 0.14f, 0.32f), 0.15f);
        Blade(sculpt, new BladeCut(
            0.17f,
            GreatswordLength,
            new Profile((0, 0.052f), (0.045f, 0.05f), (0.075f, 0.112f), (0.1f, 0.108f), (0.14f, 0.079f), (0.35f, 0.082f), (0.7f, 0.1f), (0.82f, 0.108f), (0.9f, 0.079f), (0.97f, 0.026f), (1, 0.002f)),
            new Profile((0, 0.024f), (0.6f, 0.019f), (0.9f, 0.012f), (1, 0.002f)),
            0.6f,
            (0.76f, 0.94f),
            steel,
            inlay,
            rose,
            (0.36f, 1.5f),
            0.014f));
        sculpt.Turned(gold, default, new Vector3(0, 0.13f, 0), new Vector3(0, 0.235f, 0), new Profile((0, 0.066f), (0.5f, 0.06f), (0.85f, 0.056f), (1, 0.052f)), null, 0.52f, 8, 20).Polish(0.4f, 0.3f);
        Feathers(sculpt, [new(0.03f, 0.15f, 0), new(0.135f, 0.115f, 0), new(0.23f, 0.165f, 0), new(0.262f, 0.33f, 0)], 0.035f);
        Feathers(sculpt, [new(0.03f, 0.118f, 0), new(0.075f, 0.078f, 0), new(0.125f, 0.062f, 0), new(0.18f, 0.078f, 0)], 0.019f);
        Boss(sculpt, new Vector3(0, 0.14f, 0), new Vector3(0.07f, 0.066f, 0.05f), rose);
        Grip(sculpt, dusk, -0.24f, 0.1f, 0.024f);
        Knob(sculpt, new Vector3(0, -0.345f, 0), 0.12f, 0.042f);
    }

    /// <summary>Makes the lance of the lancer: a long cone with a stripe wound around it, behind a guard like a bell.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Lance(Sculpt sculpt)
    {
        Paint steel = new(new Color(0.72f, 0.74f, 0.86f), 0.45f);
        Grip(sculpt, dusk, -0.52f, 0.14f, 0.0235f);
        Knob(sculpt, new Vector3(0, -0.64f, 0), 0.14f, 0.044f);
        sculpt.Turned(dusk, default, new Vector3(0, 0.2f, 0), new Vector3(0, 1.46f, 0), new Profile((0, 0.06f), (0.1f, 0.062f), (0.5f, 0.05f), (1, 0.03f)), null, 1, 26, 20)
            .Cover(gold, (across, along, turn) => 0.011f - MathF.Abs(Mathf.PosMod((along * 1.26f) + (turn * 0.21f), 0.21f) - 0.105f), 0.001f)
            .Light((across, along, turn) =>
            {
                float place = MathF.Abs(Mathf.PosMod((along * 1.26f) + (turn * 0.21f), 0.21f) - 0.105f);
                return (0.35f * MathF.Exp(-MathF.Pow((place - 0.03f) / 0.014f, 2))) - (0.6f * MathF.Exp(-MathF.Pow((place - 0.0135f) / 0.004f, 2)));
            });

        foreach ((float from, float to, float girth) in new[] { (0.4f, 0.44f, 0.074f), (1.42f, 1.46f, 0.046f) })
        {
            sculpt.Turned(gold, default, new Vector3(0, from, 0), new Vector3(0, to, 0), new Profile((0, girth * 0.8f), (0.3f, girth), (0.7f, girth), (1, girth * 0.8f)), null, 1, 6, 18).Polish(0.4f, 0.5f);
        }

        sculpt.Turned(steel, default, new Vector3(0, 1.45f, 0), new Vector3(0, LanceLength, 0), new Profile((0, 0.032f), (0.06f, 0.054f), (0.16f, 0.06f), (0.5f, 0.036f), (0.85f, 0.011f), (1, 0.001f)), null, 0.6f, 18, 12)
            .Light((_, along, turn) => (0.7f * MathF.Exp(-MathF.Pow(Aside(turn) / 0.12f, 2))) + (0.2f * MathF.Sign(Aside(turn))) - (0.5f * MathF.Exp(-MathF.Pow((1 - MathF.Abs(Aside(turn))) / 0.16f, 2))) - (0.4f * Mathf.SmoothStep(0.16f, 0, along)));
        Paint bell = new(new Color(0.36f, 0.33f, 0.64f), 0.3f);
        sculpt.Turned(bell, default, new Vector3(0, 0.1f, 0), new Vector3(0, 0.44f, 0), new Profile((0, 0.022f), (0.02f, 0.12f), (0.07f, 0.165f), (0.15f, 0.168f), (0.35f, 0.12f), (0.7f, 0.078f), (1, 0.066f)), null, 1, 24, 28)
            .Band(gold, 0.045f, 0.19f)
            .Light((_, along, turn) => (0.28f * MathF.Cos(turn * MathF.Tau * 8) * Mathf.SmoothStep(0.2f, 0.3f, along)) - (0.6f * MathF.Exp(-MathF.Pow((along - 0.2f) / 0.012f, 2))) + (0.4f * MathF.Exp(-MathF.Pow((along - 0.12f) / 0.03f, 2))) - (0.5f * Mathf.SmoothStep(0.06f, 0, along)));
    }

    // Two columns of corners lie close to the ridge between the flat and the edge, which keeps it sharp.
    private void Blade(Sculpt sculpt, BladeCut cut)
    {
        float[] ways = [0, cut.Flat * 0.5f, cut.Flat - 0.02f, cut.Flat + 0.02f, (cut.Flat + 1) * 0.5f, 1];
        float Column(float share)
        {
            float place = share * 20;
            int quarter = Math.Min((int)(place / 5), 3);
            int step = (int)MathF.Round(place - (quarter * 5));
            return (quarter + (quarter % 2 == 0 ? ways[step] : 1 - ways[5 - step])) * 0.25f;
        }

        Limb blade = new(
            (along, turn, ease) =>
            {
                float aside = Aside(turn);
                float thick = cut.Deep[along] * Math.Clamp((1 - MathF.Abs(aside)) / (1 - cut.Flat), 0, 1);
                return new Vector3(aside * (cut.Wide[along] + ease), Mathf.Lerp(cut.Foot, cut.Length, along), (IsFront(turn) ? 1 : -1) * (thick + ease));
            },
            (_, _) => default);
        Sheet sheet = sculpt.Wrap(new Shell(blade, 0, 1, 52, 20, cut.Steel) { IsClosedAtStart = true, IsClosedAtEnd = true, Columns = Column });

        // The inlay follows the outline and runs out in a point.
        float Inside(float along, float turn)
        {
            float half = cut.Wide[along];
            return MathF.Min((half * cut.Flat * Mathf.SmoothStep(cut.Fades.To, cut.Fades.From, along)) - (MathF.Abs(Aside(turn)) * half), (along - 0.02f) * sheet.Pace);
        }

        sheet.Cover(cut.Inlay, (_, along, turn) => Inside(along, turn), 0.002f);
        sheet.Light((_, along, turn) =>
        {
            float aside = Aside(turn);
            float inside = Inside(along, turn);
            float edge = (1 - MathF.Abs(aside)) * cut.Wide[along];
            float side = (aside > 0) == IsFront(turn) ? 1 : -1;
            float bevel = inside < 0 ? (0.2f * side) + 0.06f : 0.1f - (0.3f * Bell(inside / 0.007f));
            float ridge = 0.75f * Bell((inside + 0.0035f) / 0.0028f);
            float rim = (0.5f * Bell(edge / 0.0035f)) - (0.18f * Bell((edge - 0.011f) / 0.006f));
            float slant = (along * sheet.Pace / (cut.Length - cut.Foot)) + (aside * 0.05f);
            float gleam = 0.4f * (Bell((slant - 0.72f) / 0.05f) + (0.7f * Bell((slant - 0.59f) / 0.022f)) - (0.7f * Bell((slant - 0.43f) / 0.09f)));
            return bevel + ridge + rim + gleam;
        });
        sheet.Shadow(0, 0.1f, 0.55f);

        Profile half = new((0, 0.004f), (0.06f, cut.Bright), (0.5f, cut.Bright * 0.96f), (0.85f, cut.Bright * 0.77f), (1, 0.001f));

        foreach (int side in new[] { 1, -1 })
        {
            Limb strip = new(
                (along, turn, ease) =>
                {
                    float height = Mathf.Lerp(cut.Shines.From, cut.Shines.To, along);
                    float angle = turn * MathF.PI;
                    return new Vector3(MathF.Sin(angle) * half[along] * side, height, side * (cut.Deep[(height - cut.Foot) / (cut.Length - cut.Foot)] - 0.002f + (MathF.Cos(angle) * (0.0055f + ease))));
                },
                (_, _) => default);
            sculpt.Wrap(new Shell(strip, 0, 1, 20, 8, cut.Strip) { Span = _ => (-0.5f, 0.5f) })
                .Light((across, along, _) => (0.6f * Bell(across / 0.004f)) - (0.55f * Bell((MathF.Abs(across) - half[along]) / 0.004f)));
        }
    }

    // A pair of prongs, one to each side. A ridge runs down the middle of each, with light above and shade below it, and the edges between two of them are dark.
    private void Feathers(Sculpt sculpt, Vector3[] way, float girth)
    {
        Profile thickness = new((0, 0.84f * girth), (0.35f, girth), (0.7f, 0.76f * girth), (0.92f, 0.32f * girth), (1, 0.001f));
        Sheet? sheet = null;

        foreach (int side in new[] { 1, -1 })
        {
            sheet = sculpt.Horn(gold, default, [.. way.Select(point => point with { X = point.X * side })], thickness, null, 0.52f, 16, 16, sheet);
        }

        sheet!.Light((_, along, turn) =>
        {
            float aside = Aside(turn);
            return (0.6f * Bell(aside / 0.13f)) - (0.6f * Bell((1 - MathF.Abs(aside)) / 0.3f)) + (0.12f * MathF.Sign(aside)) - (0.5f * Mathf.SmoothStep(0.5f, 0.05f, along)) + (0.25f * Mathf.SmoothStep(0.6f, 1, along));
        });
    }

    // The middle of a guard, with a jewel on either side.
    private void Boss(Sculpt sculpt, Vector3 middle, Vector3 radii, Paint jewel)
    {
        Sheet boss = sculpt.Ball(gold, default, middle, radii, null, 20);
        float size = radii.X * 0.375f;

        foreach (int side in new[] { 1, -1 })
        {
            float anchor = side > 0 ? 0 : 0.5f;
            boss.Light((across, along, _) => -0.6f * Bell((MathF.Sqrt((across * across) + MathF.Pow((along - 0.5f) * boss.Pace * 0.85f, 2)) - (size * 1.07f)) / 0.005f), anchor, (size * -2, size * 2));
            sculpt.Ball(jewel, default, middle + new Vector3(0, 0, side * radii.Z * 0.8f), new Vector3(size, size * 1.24f, radii.Z * 0.42f)).Dab(0.8f, anchor, new Vector2(size * -0.3f, 0.68f), new Vector2(size * 0.5f, 0.14f));
        }
    }

    private void Grip(Sculpt sculpt, Paint paint, float from, float to, float girth)
    {
        sculpt.Turned(paint, default, new Vector3(0, from, 0), new Vector3(0, to, 0), new Profile((0, 0.84f * girth), (0.3f, girth), (0.6f, 0.97f * girth), (1, 0.89f * girth)), null, 1, 10, 14).Wound(0.02f, 0.35f, 0.7f);
        sculpt.Turned(gold, default, new Vector3(0, to - 0.022f, 0), new Vector3(0, to, 0), new Profile((0, 0.97f * girth), (0.3f, 1.27f * girth), (0.7f, 1.27f * girth), (1, 1.03f * girth)), null, 1, 8, 16).Polish(0.4f, 0.5f);
    }

    private void Knob(Sculpt sculpt, Vector3 foot, float height, float girth)
        => sculpt.Turned(gold, default, foot, foot + new Vector3(0, height, 0), new Profile((0, 0.1f * girth), (0.1f, 0.47f * girth), (0.32f, 0.91f * girth), (0.52f, girth), (0.68f, 0.79f * girth), (0.8f, 0.64f * girth), (0.88f, 0.79f * girth), (0.95f, 0.74f * girth), (1, 0.59f * girth)), null, 1, 18, 16)
            .Polish(0.45f, 0.4f)
            .Light((_, along, _) => -0.6f * Bell((along - 0.79f) / 0.035f));

    // How far to the left a place is on a flat thing, from minus one to one, when the way around it starts in front.
    private float Aside(float turn)
    {
        float around = Mathf.PosMod(turn, 1) * 4;
        return around <= 1 ? around : around <= 3 ? 2 - around : around - 4;
    }

    private bool IsFront(float turn)
        => Mathf.PosMod(turn + 0.25f, 1) < 0.5f;

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
