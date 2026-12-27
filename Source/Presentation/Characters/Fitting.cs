namespace Markwardt.LingeringSky;

/// <summary>What a body is built with: its measures, the surface gathered so far and the paints its wearer chose.</summary>
/// <param name="body">The measures of the body.</param>
/// <param name="sculpt">The surface.</param>
/// <param name="skin">The paint of the skin.</param>
/// <param name="hair">The paint of the hair.</param>
/// <param name="parts">The paints of the parts of the outfit.</param>
/// <param name="trims">The paints of the parts of what is worn on the head.</param>
/// <param name="grips">Which hands hold something: one for the left, minus one for the right.</param>
internal sealed class Fitting(Physique body, Sculpt sculpt, Paint skin, Paint hair, IReadOnlyList<Paint> parts, IReadOnlyList<Paint> trims, IReadOnlySet<int> grips)
{
    /// <summary>The measures of the body.</summary>
    public Physique Body => body;

    /// <summary>The surface gathered so far.</summary>
    public Sculpt Sculpt => sculpt;

    /// <summary>The sheet of the head, for whoever paints the roots of the hair onto it, or null before the head is built.</summary>
    public Sheet? Head { get; set; }

    /// <summary>How far ahead the middle of the neck is.</summary>
    public float NeckAxis { get; } = -0.05f;

    /// <summary>What stands around the neck, for hair that has to fall outside of it: how high it reaches, and how far off the middle of the neck it is at a place around it. Null when the neck is bare.</summary>
    public (float Top, Func<float, float> Reach)? Ruff { get; private set; }

    /// <summary>The paint of the skin.</summary>
    public Paint Skin => skin;

    /// <summary>The paint of the hair.</summary>
    public Paint Hair => hair;

    /// <summary>The paint of dark leather.</summary>
    public Paint Leather { get; } = new(new Color(0.2f, 0.19f, 0.2f), 0.15f);

    /// <summary>The paint of brown leather.</summary>
    public Paint Hide { get; } = new(new Color(0.48f, 0.32f, 0.2f), 0.1f);

    /// <summary>The paint of brass.</summary>
    public Paint Brass { get; } = new(new Color(0.9f, 0.68f, 0.26f), 0.4f);

    /// <summary>The paint of steel: zips, buckles, studs and chains.</summary>
    public Paint Steel { get; } = new(new Color(0.68f, 0.68f, 0.69f), 0.4f);

    /// <summary>The paint of the rubber of a sole.</summary>
    public Paint Rubber { get; } = new(new Color(0.47f, 0.47f, 0.48f));

    /// <summary>The paint of what lies in the dark inside a sleeve or a shoe.</summary>
    public Paint Dark { get; } = new(new Color(0.1f, 0.09f, 0.1f));

    /// <summary>The paint of trims and piping that no player dyes.</summary>
    public Paint Piping { get; } = new(new Color(0.84f, 0.84f, 0.82f), Flare: 0.3f);

    /// <summary>Gets the paint of a part of the outfit.</summary>
    /// <param name="index">The number of the part, which wraps around.</param>
    /// <returns>The paint.</returns>
    public Paint Part(int index)
        => parts[Mathf.PosMod(index, parts.Count)];

    /// <summary>Gets the paint of a part of what is worn on the head.</summary>
    /// <param name="index">The number of the part, which wraps around.</param>
    /// <returns>The paint.</returns>
    public Paint Trim(int index)
        => trims[Mathf.PosMod(index, trims.Count)];

    /// <summary>Stands something around the neck.</summary>
    /// <param name="top">How high above the ground it reaches.</param>
    /// <param name="edge">Gets where its outer edge is at a place around it.</param>
    public void Surround(float top, Func<float, Vector3> edge)
    {
        (float Top, Func<float, float> Reach)? inner = Ruff;
        float Reach(float turn)
            => MathF.Max(new Vector2(edge(turn).X, edge(turn).Z - NeckAxis).Length(), inner?.Reach(turn) ?? 0);
        Ruff = (MathF.Max(top, inner?.Top ?? top), Reach);
    }

    /// <summary>Tells whether a hand holds something.</summary>
    /// <param name="side">One for the left hand, minus one for the right.</param>
    /// <returns>Whether its fingers are closed.</returns>
    public bool Grips(int side)
        => grips.Contains(side);

    /// <summary>Ties a bow of two loops around a knot.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The bones it follows.</param>
    /// <param name="at">Where its knot is.</param>
    /// <param name="size">How wide it is.</param>
    /// <param name="facing">Which way it faces.</param>
    /// <returns>The sheet of its loops, on which places along run from zero at the knot to one at the outer end.</returns>
    public Sheet Bow(Paint paint, Bind bind, Vector3 at, float size, Vector3 facing)
    {
        Vector3 front = facing.Normalized();
        Vector3 across = Vector3.Up.Cross(front).Normalized();
        Vector3 up = front.Cross(across);
        Profile tall = new((0, 0.07f), (0.2f, 0.17f), (0.55f, 0.3f), (0.82f, 0.31f), (0.95f, 0.22f), (1, 0.1f));
        Profile deep = new((0, 0.05f), (0.25f, 0.085f), (0.6f, 0.11f), (0.9f, 0.075f), (1, 0.03f));
        Sheet? sheet = null;

        foreach (int side in new[] { 1, -1 })
        {
            Limb loop = new(
                (along, turn, ease) =>
                {
                    float angle = turn * MathF.Tau;
                    Vector3 middle = at + (across * side * along * size * 0.52f) + (up * size * ((0.1f * along) - (0.05f * along * along))) - (front * size * 0.1f * along * along);
                    return middle + (front * MathF.Cos(angle) * ((deep[along] * size) + ease)) + (up * MathF.Sin(angle) * ((tall[along] * size) + ease));
                },
                (_, _) => bind);
            sheet = sculpt.Wrap(new Shell(loop, 0, 1, 9, 14, paint) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true });
        }

        // Folds run together toward the knot, and the open end of a loop shows its dark inside.
        foreach (float turn in new[] { 0.09f, -0.07f, 0.19f, -0.18f, 0.42f, -0.4f })
        {
            sheet!.Crease(turn, new Vector2(0, -0.02f), new Vector2(0, 0.72f), size * 0.028f, 0.5f * MathF.Sign(turn));
        }

        sheet!.Light((_, along, _) => (-0.55f * Mathf.SmoothStep(0.22f, 0, along)) + (0.14f * MathF.Exp(-MathF.Pow((along - 0.6f) / 0.2f, 2))) - (0.35f * Mathf.SmoothStep(0.86f, 1, along)));
        Limb knot = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float round = MathF.Cos((along - 0.5f) * 2.4f);
                return at + (up * size * 0.24f * (along - 0.5f)) + (front * ((size * 0.02f) + (MathF.Cos(angle) * ((size * 0.11f * round) + ease)))) + (across * MathF.Sin(angle) * ((size * 0.085f * round) + ease));
            },
            (_, _) => bind);
        sculpt.Wrap(new Shell(knot, 0, 1, 5, 12, paint) { IsClosedAtStart = true, IsClosedAtEnd = true }).Crease(0, new Vector2(-0.01f, -0.1f), new Vector2(-0.006f, 1.1f), size * 0.025f, 0.45f).Crease(0, new Vector2(0.012f, -0.1f), new Vector2(0.008f, 1.1f), size * 0.02f, -0.4f);
        return sheet;
    }
}
