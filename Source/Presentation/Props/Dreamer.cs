namespace Markwardt.LingeringSky;

/// <summary>Builds what is not quite there: the places one sees through a passage of mist, and the figures of a memory.</summary>
internal sealed class Dreamer
{
    private readonly Finisher finish = new();
    private readonly Paint warm = new(new Color(1, 0.83f, 0.5f));

    /// <summary>Half the width and the height of the panel a passage is painted on.</summary>
    public Vector2 VistaSize { get; } = new(1.45f, 3.3f);

    /// <summary>Paints what one sees through a passage.</summary>
    /// <param name="sculpt">What it is made of. The panel stands on the origin and faces along Z.</param>
    /// <param name="place">Zero for the folded walks of the Planks, one for the dry mere and two for the lane up to the mill.</param>
    public void Vista(Sculpt sculpt, int place)
    {
        Carpenter carpenter = new(sculpt);
        Paint air = place switch { 0 => new(new Color(0.78f, 0.85f, 0.84f)), 1 => new(new Color(0.93f, 0.88f, 0.7f)), _ => new(new Color(0.9f, 0.78f, 0.84f)) };
        Sheet sheet = carpenter.Panel(air, Bind.To(0), Transform3D.Identity, VistaSize.Y, _ => VistaSize.X, 0, 6, 4);

        switch (place)
        {
            case 0:
                Planks(sheet, air);
                break;

            case 1:
                Mere(sheet, air);
                break;

            default:
                Lane(sheet, air);
                break;
        }

        sheet.Light((across, along, _) => 0.1f * finish.Drift(across * 5, along * 9));
    }

    /// <summary>Builds the figure of somebody who once did something here, soft as a shape seen against the light.</summary>
    /// <param name="sculpt">What it is made of. The figure stands on the origin and looks along Z.</param>
    /// <param name="who">Zero for somebody who waves, one for somebody with a child by the hand, two for somebody who sits and mends and three for somebody who holds up a lamp.</param>
    public void Figure(Sculpt sculpt, int who)
    {
        switch (who)
        {
            case 0:
                Body(sculpt, Vector3.Zero, 1, 0.05f, new Vector3(-0.3f, 1.72f, 0.1f), new Vector3(0.3f, 0.82f, 0.02f), true);
                break;

            case 1:
                Body(sculpt, new Vector3(-0.22f, 0, 0), 1, 0.03f, new Vector3(-0.27f, 0.8f, 0.05f), new Vector3(0.3f, 0.78f, 0.1f), false);
                Body(sculpt, new Vector3(0.34f, 0, 0.05f), 0.6f, 0, new Vector3(-0.36f, 1.24f, 0.05f), new Vector3(0.36f, 0.95f, 0.18f), true);
                break;

            case 2:
                Body(sculpt, new Vector3(0, -0.42f, 0), 1, 0.34f, new Vector3(-0.2f, 0.98f, 0.5f), new Vector3(0.24f, 0.94f, 0.46f), false);
                sculpt.Horn(warm, Bind.To(0), [new(-0.75f, 0.34f, 0.5f), new(0.1f, 0.5f, 0.52f), new(0.9f, 0.62f, 0.5f)], new Profile((0, 0.09f), (0.25f, 0.075f), (0.3f, 0.03f), (1, 0.03f)), Vector3.Up, 0.6f, 12, 8);
                break;

            default:
                Body(sculpt, Vector3.Zero, 1, 0.08f, new Vector3(-0.26f, 0.8f, 0.06f), new Vector3(0.34f, 1.62f, 0.28f), true);
                sculpt.Turned(warm, Bind.To(0), new Vector3(0.36f, 1.32f, 0.31f), new Vector3(0.36f, 1.58f, 0.31f), new Profile((0, 0.05f), (0.3f, 0.09f), (0.7f, 0.09f), (1, 0.02f)), null, 1, 8, 12);
                break;
        }
    }

    // A long coat, a head with something on it and two arms. More of anybody is not left in a memory.
    private void Body(Sculpt sculpt, Vector3 foot, float size, float bow, Vector3 right, Vector3 left, bool hasHat)
    {
        Bind bind = Bind.To(0);
        Vector3 At(float y, float z = 0)
            => foot + (new Vector3(0, y, z + (bow * MathF.Pow(MathF.Max(y - 0.7f, 0), 1.4f))) * size);
        Limb coat = new(
            (along, turn, ease) =>
            {
                float girth = new Profile((0, 0.27f), (0.1f, 0.25f), (0.45f, 0.165f), (0.62f, 0.15f), (0.8f, 0.2f), (0.9f, 0.17f), (0.96f, 0.08f), (1, 0.06f))[along];
                float angle = turn * MathF.Tau;
                float fold = 0.02f * MathF.Sin(angle * 5) * (1 - along);
                return At(along * 1.42f) + (new Vector3(MathF.Sin(angle) * (girth + fold), 0, MathF.Cos(angle) * (girth + fold) * 0.72f) * size) + new Vector3(MathF.Sin(angle) * ease, 0, MathF.Cos(angle) * ease);
            },
            (_, _) => bind);
        sculpt.Wrap(new Shell(coat, 0, 1, 14, 20, warm));
        Vector3 head = At(1.55f, 0.02f);
        sculpt.Ball(warm, bind, head, new Vector3(0.115f, 0.14f, 0.125f) * size, null, 16);

        if (hasHat)
        {
            sculpt.Turned(warm, bind, head + (new Vector3(0, 0.05f, 0) * size), head + (new Vector3(0, 0.24f, -0.04f) * size), new Profile((0, 0.2f * size), (0.08f, 0.2f * size), (0.14f, 0.12f * size), (0.8f, 0.105f * size), (1, 0.05f * size)), null, 1, 7, 18);
        }
        else
        {
            sculpt.Ball(warm, bind, head + (new Vector3(0, 0.05f, -0.12f) * size), new Vector3(0.07f, 0.07f, 0.07f) * size, null, 10);
        }

        foreach ((int side, Vector3 hand) in new[] { (-1, right), (1, left) })
        {
            Vector3 shoulder = At(1.29f) + (new Vector3(side * 0.18f, 0, 0) * size);
            Vector3 to = foot + (hand * size);
            Vector3 elbow = shoulder.Lerp(to, 0.5f) + (new Vector3(side * 0.07f, -0.05f, -0.03f) * size);
            sculpt.Horn(warm, bind, [shoulder, elbow, to], new Profile((0, 0.066f * size), (0.6f, 0.055f * size), (0.85f, 0.066f * size), (0.9f, 0.036f * size), (1, 0.03f * size)), Vector3.Back, 1, 12, 10);
        }
    }

    // Houses on stilts and boardwalks, one above the other, and the highest of them hang upside down.
    private void Planks(Sheet sheet, Paint air)
    {
        for (int layer = 0; layer < 4; layer++)
        {
            float depth = layer / 3f;
            Paint tone = new(air.Color.Lerp(new Color(0.2f, 0.33f, 0.4f), 0.22f + (0.6f * depth)));
            float level = 0.62f - (layer * 0.15f);
            float slope = (layer % 2 == 0 ? 0.05f : -0.07f) * (1.3f - depth);
            float Level(float x)
                => level + (slope * x) + (0.02f * MathF.Sin((x * 3) + layer));
            sheet.Line(tone, 0, 0.05f + (0.05f * depth), [.. Enumerable.Range(0, 13).Select(step => -1.5f + (step * 0.25f)).Select(x => new Vector2(x, Level(x)))]);

            for (int post = 0; post < 9; post++)
            {
                float x = -1.4f + (post * 0.35f) + (0.1f * finish.Roll(post + (layer * 20)));
                sheet.Line(tone, 0, 0.025f + (0.025f * depth), [new(x, Level(x)), new(x + 0.02f, 0)], false);
            }

            foreach (int house in new[] { 0, 1 })
            {
                float x = -0.95f + (house * 1.1f) + (layer * 0.31f % 0.8f);
                float wide = 0.2f + (0.07f * depth);
                float tall = 0.085f + (0.03f * depth);
                float floor = Level(x);
                sheet.Area(tone, 0, [new(x - wide, floor), new(x - wide + 0.02f, floor + tall), new(x - wide - 0.06f, floor + tall), new(x - 0.03f, floor + (tall * 1.95f)), new(x + wide + 0.08f, floor + tall - 0.004f), new(x + wide, floor + tall), new(x + wide, floor)]);
                sheet.Area(warm.Lit(0.1f), 0, [new(x - 0.05f, floor + (tall * 0.35f)), new(x - 0.05f, floor + (tall * 0.72f)), new(x + 0.05f, floor + (tall * 0.72f)), new(x + 0.05f, floor + (tall * 0.35f))]);
            }
        }

        // The way folds back over itself overhead.
        Paint far = new(air.Color.Lerp(new Color(0.24f, 0.38f, 0.46f), 0.42f));
        sheet.Line(far, 0, 0.09f, [new(1.5f, 0.3f), new(1.25f, 0.62f), new(0.8f, 0.86f), new(0, 0.93f), new(-1.5f, 0.9f)]);

        foreach (float x in new[] { -0.8f, -0.1f, 0.6f })
        {
            sheet.Area(far, 0, [new(x - 0.17f, 0.915f), new(x - 0.17f, 0.85f), new(x - 0.22f, 0.85f), new(x, 0.785f), new(x + 0.22f, 0.85f), new(x + 0.17f, 0.85f), new(x + 0.17f, 0.915f)]).Area(warm, 0, [new(x - 0.04f, 0.893f), new(x - 0.04f, 0.866f), new(x + 0.04f, 0.866f), new(x + 0.04f, 0.893f)]);
        }
    }

    // The bed of the mere, with reeds and with its water hanging above it in globes.
    private void Mere(Sheet sheet, Paint air)
    {
        sheet.Cover(new Paint(air.Color.Lerp(new Color(0.55f, 0.5f, 0.38f), 0.5f)), (across, along, _) => 0.3f + (0.03f * MathF.Sin(across * 2.6f)) - along, 0.05f);
        sheet.Cover(new Paint(new Color(0.46f, 0.4f, 0.31f)), (across, along, _) => 0.13f + (0.03f * MathF.Sin((across * 3) + 2)) - along, 0.03f);
        Paint water = new(new Color(0.42f, 0.66f, 0.72f));

        foreach ((float x, float y, float size) in new[] { (-0.62f, 0.74f, 0.33f), (0.52f, 0.62f, 0.25f), (0.1f, 0.87f, 0.18f), (-0.18f, 0.5f, 0.12f), (0.86f, 0.83f, 0.2f), (-0.95f, 0.47f, 0.15f) })
        {
            float Away(float across, float along)
                => new Vector2(across - x, (along - y) * VistaSize.Y).Length();
            sheet.Cover(water, (across, along, _) => size - Away(across, along) - (0.012f * MathF.Sin(across * 13)), 0.012f);
            sheet.Light((across, along, _) =>
            {
                float share = Away(across, along) / size;
                float low = (y - along) * VistaSize.Y / size;
                return share < 1 ? (0.5f * low * share) + (0.9f * Bell(new Vector2(across - x + (size * 0.35f), ((along - y) * VistaSize.Y) - (size * 0.4f)).Length() / (size * 0.22f))) - (0.5f * Bell((share - 1) / 0.1f)) + 0.1f : 0;
            });
        }

        for (int stalk = 0; stalk < 34; stalk++)
        {
            float x = -1.45f + (stalk * 0.088f);
            float side = MathF.Pow(MathF.Abs(x) / 1.45f, 1.4f);
            float tall = 0.14f + (0.42f * side) + (0.1f * finish.Roll(stalk));
            float lean = 0.12f * (finish.Roll(stalk + 50) - 0.5f);
            Paint tone = new(new Color(0.42f, 0.4f, 0.27f).Lerp(new Color(0.62f, 0.6f, 0.38f), finish.Roll(stalk + 90)));
            sheet.Line(tone, 0, 0.022f, [new(x, 0), new(x + (lean * 0.3f), tall * 0.6f), new(x + lean, tall)], true, 0.5f);

            if (stalk % 4 == 0)
            {
                sheet.Line(new Paint(new Color(0.4f, 0.27f, 0.2f)), 0, 0.055f, [new(x + lean, tall - 0.012f), new(x + (lean * 1.15f), tall + 0.04f)], false);
            }
        }
    }

    // A lane that climbs without an end between crooked houses, up to a mill that does not turn.
    private void Lane(Sheet sheet, Paint air)
    {
        sheet.Cover(new Paint(new Color(0.98f, 0.86f, 0.72f)), (_, along, _) => 0.62f - along, 0.7f);
        Paint far = new(air.Color.Lerp(new Color(0.45f, 0.35f, 0.5f), 0.45f));
        sheet.Cover(far, (across, along, _) => (0.6f - (0.1f * across * across) - along) * 2, 0.02f);

        // The mill on top.
        Paint mill = new(new Color(0.42f, 0.32f, 0.47f));
        sheet.Area(mill, 0, [new(-0.17f, 0.57f), new(-0.11f, 0.77f), new(-0.13f, 0.775f), new(0, 0.83f), new(0.13f, 0.775f), new(0.11f, 0.77f), new(0.17f, 0.57f)]);
        sheet.Area(warm, 0, [new(-0.03f, 0.66f), new(-0.03f, 0.685f), new(0.03f, 0.685f), new(0.03f, 0.66f)]);

        for (int sail = 0; sail < 4; sail++)
        {
            float angle = (MathF.PI * 0.5f * sail) + 0.42f;
            Vector2 way = new(MathF.Sin(angle), MathF.Cos(angle));
            Vector2 In(float along, float aside)
                => new((way.X * along) + (way.Y * aside), 0.79f + (((way.Y * along) - (way.X * aside)) / VistaSize.Y));
            sheet.Line(mill, 0, 0.022f, [In(0, 0), In(0.52f, 0)], false).Area(new Paint(mill.Color.Lerp(air.Color, 0.35f)), 0, [In(0.13f, 0), In(0.52f, 0), In(0.52f, 0.12f), In(0.13f, 0.1f)]);
        }

        // Houses on both sides, the nearer the darker, and between them the lane.
        for (int row = 0; row < 4; row++)
        {
            float near = row / 3f;
            Paint tone = new(far.Color.Lerp(new Color(0.3f, 0.22f, 0.32f), 0.3f + (0.6f * near)));

            foreach (int side in new[] { -1, 1 })
            {
                float inner = (0.24f + (0.3f * near)) * side;
                float foot = 0.52f - (0.42f * near);
                float eave = foot + 0.13f + (0.24f * near);
                float outer = inner + (side * (0.35f + (0.7f * near)));
                sheet.Area(tone, 0, [new(inner, foot), new(inner - (side * 0.03f), eave), new(inner - (side * (0.05f + (0.05f * near))), eave - 0.005f), new(((inner + outer) * 0.5f) + (side * 0.02f), eave + 0.08f + (0.06f * near)), new(outer, eave), new(outer, 0), new(inner, 0)]);
                sheet.Area(warm.Lit(0.1f), 0, [new(inner + (side * (0.07f + (0.05f * near))), foot + 0.05f), new(inner + (side * (0.07f + (0.05f * near))), foot + 0.085f + (0.04f * near)), new(inner + (side * (0.13f + (0.12f * near))), foot + 0.085f + (0.04f * near)), new(inner + (side * (0.13f + (0.12f * near))), foot + 0.05f)]);
            }
        }

        Paint stones = new(new Color(0.86f, 0.7f, 0.62f));
        sheet.Area(stones, 0, [new(-0.52f, 0), new(-0.36f, 0.16f), new(-0.2f, 0.4f), new(-0.05f, 0.575f), new(0.05f, 0.575f), new(0.2f, 0.4f), new(0.36f, 0.16f), new(0.52f, 0)], false, 0.02f);

        for (int step = 0; step < 16; step++)
        {
            float along = 0.56f * (1 - MathF.Pow(1 - ((step + 0.5f) / 16), 1.7f));
            float half = Mathf.Lerp(0.5f, 0.05f, along / 0.575f) * 0.92f;
            sheet.Line(stones.Lit(-0.4f), 0, 0.02f * (1 - along), [new(-half, along), new(0, along + 0.006f), new(half, along)]);
        }
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
