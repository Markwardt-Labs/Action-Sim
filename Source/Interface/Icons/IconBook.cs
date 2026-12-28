namespace Markwardt.LingeringSky;

/// <summary>Every small picture of the menus, painted beside the game when it is first asked for.</summary>
internal sealed class IconBook
{
    /// <summary>Makes the list of what there is to paint.</summary>
    public IconBook()
        => icons = Enum.GetValues<IconId>().Where(id => id != IconId.None).ToDictionary(id => id, id => new Order<Picture>(() => Paint(id)));

    private readonly Dictionary<IconId, Order<Picture>> icons;
    private readonly Grain grain = new();
    private readonly int size = 256;
    private readonly Color wood = new(0.76f, 0.5f, 0.28f);
    private readonly Color bark = new(0.5f, 0.31f, 0.22f);
    private readonly Color cream = new(0.97f, 0.9f, 0.75f);
    private readonly Color steel = new(0.76f, 0.83f, 0.93f);
    private readonly Color iron = new(0.45f, 0.48f, 0.6f);
    private readonly Color red = new(0.86f, 0.28f, 0.27f);
    private readonly Color gold = new(1, 0.77f, 0.33f);
    private readonly Color blue = new(0.36f, 0.56f, 0.86f);
    private readonly Color ivory = new(0.98f, 0.95f, 0.88f);
    private readonly Color crust = new(0.87f, 0.56f, 0.25f);

    /// <summary>Has every icon painted before anybody looks at one.</summary>
    public void Prepare()
    {
        foreach (Order<Picture> icon in icons.Values)
        {
            icon.Start();
        }
    }

    /// <summary>Gets an icon.</summary>
    /// <param name="id">Which.</param>
    /// <returns>The icon, or null while it is still being painted and for nothing.</returns>
    public Texture2D? Find(IconId id)
    {
        if (!icons.TryGetValue(id, out Order<Picture>? icon))
        {
            return null;
        }

        if (!icon.IsReady)
        {
            icon.Start();
            return null;
        }

        return icon.Value.Texture;
    }

    /// <summary>Paints an icon.</summary>
    /// <param name="id">Which.</param>
    /// <returns>The picture.</returns>
    public Picture Paint(IconId id)
    {
        IconPainter painter = new(size);
        Sketch(id)(painter);
        return painter.Develop();
    }

    private Action<IconPainter> Sketch(IconId id)
        => id switch
        {
            IconId.Bread => Bread,
            IconId.Jam => Jam,
            IconId.Hand => Hand,
            IconId.Knife => Knife,
            IconId.Blades => Blades,
            IconId.Pole => Pole,
            IconId.Mallet => Mallet,
            IconId.Button => Button,
            IconId.Knot => Knot,
            IconId.Cork => Cork,
            IconId.Nail => Nail,
            IconId.Feather => Feather,
            IconId.Glass => Glass,
            IconId.Shirt => Shirt,
            IconId.Apron => Apron,
            IconId.Oilskin => Oilskin,
            IconId.Coat => Coat,
            IconId.Top => Top,
            IconId.Oar => Oar,
            IconId.Doll => Doll,
            IconId.Roll => Roll,
            IconId.Riposte => Riposte,
            IconId.SpringUp => SpringUp,
            IconId.Combo => Combo,
            IconId.Charge => Charge,
            IconId.Lunge => Lunge,
            IconId.Fall => Fall,
            IconId.Block => painter => Shield(painter, 1),
            IconId.Step => Step,
            IconId.Boot => Boot,
            IconId.Sprint => Sprint,
            IconId.Talk => Talk,
            IconId.Sight => Sight,
            IconId.Energy => Energy,
            IconId.Hero => Bust,
            IconId.Bag => Bag,
            IconId.Skills => Star,
            IconId.Journey => Lantern,
            IconId.Party => Company,
            IconId.Guide => Book,
            _ => _ => { }
        };

    private void Bread(IconPainter on)
    {
        on.Place(-24);
        IconShape loaf = on.Outline(true, (-0.84f, 0.08f), (-0.68f, -0.3f), (-0.2f, -0.44f), (0.34f, -0.42f), (0.76f, -0.24f), (0.86f, 0.12f), (0.64f, 0.38f), (0, 0.46f), (-0.62f, 0.38f));
        on.Paint(loaf, crust, 0.42f, 0.25f, dye: place => crust.Lerp(new Color(0.66f, 0.34f, 0.15f), Mathf.SmoothStep(0.05f, 0.5f, place.Y)));

        foreach (float x in new[] { -0.46f, -0.02f, 0.42f })
        {
            on.Paint(on.Outline(true, (x - 0.16f, 0.14f), (x - 0.06f, -0.1f), (x + 0.16f, -0.32f), (x + 0.2f, -0.24f), (x + 0.08f, 0), (x - 0.08f, 0.2f)), new Color(1, 0.86f, 0.58f), 0.07f, 0, 0.02f);
        }

        foreach ((float x, float y) in new[] { (-0.62f, 0f), (-0.2f, -0.24f), (0.24f, 0.2f), (0.66f, 0.04f), (-0.34f, 0.28f), (0.06f, 0.3f) })
        {
            on.Mark(on.Oval(x, y, 0.035f, 0.02f), new Color(1, 0.95f, 0.8f, 0.75f));
        }
    }

    private void Jam(IconPainter on)
    {
        IconShape jar = on.Outline(true, (-0.5f, -0.28f), (-0.58f, 0), (-0.58f, 0.5f), (-0.46f, 0.78f), (0, 0.84f), (0.46f, 0.78f), (0.58f, 0.5f), (0.58f, 0), (0.5f, -0.28f), (0, -0.32f));
        on.Paint(jar, new Color(0.78f, 0.9f, 0.96f), 0.2f, 0.4f);
        on.Paint(jar.Grow(-0.07f).Within(on.Box(0, 0.5f, 1, 0.56f)), new Color(0.76f, 0.1f, 0.2f), 0.3f, 0, 0, place => new Color(0.92f, 0.2f, 0.26f).Lerp(new Color(0.5f, 0.04f, 0.18f), Mathf.SmoothStep(-0.1f, 0.8f, place.Y)));

        foreach ((float x, float y, float radius) in new[] { (-0.18f, 0.6f, 0.13f), (0.2f, 0.52f, 0.12f), (0.02f, 0.28f, 0.1f) })
        {
            on.Paint(on.Disc(x, y, radius), new Color(0.66f, 0.06f, 0.2f), 0.13f, 0.3f, 0);
        }

        on.Paint(on.Box(0, 0.36f, 0.32f, 0.2f, 0.04f), cream, 0.05f, 0, 0.022f);
        on.Paint(on.Disc(0, 0.38f, 0.09f), red, 0.09f, 0.4f, 0.012f);
        on.Mark(on.Stroke(0.035f, 0.5f, (0, 0.3f), (0.05f, 0.24f), (0.12f, 0.22f)), new Color(0.3f, 0.5f, 0.24f));
        IconShape skirt = on.Outline(true, (-0.44f, -0.62f), (-0.66f, -0.3f), (-0.5f, -0.18f), (-0.3f, -0.26f), (-0.1f, -0.16f), (0.12f, -0.26f), (0.32f, -0.17f), (0.52f, -0.24f), (0.66f, -0.32f), (0.44f, -0.62f));
        Color check = new(0.95f, 0.88f, 0.8f);
        on.Paint(skirt, check, 0.14f, 0, dye: place => ((int)MathF.Floor((place.X * 6) + 20) + (int)MathF.Floor((place.Y * 6) + 20)) % 2 == 0 ? red : check);
        on.Paint(on.Outline(true, (-0.48f, -0.6f), (-0.4f, -0.76f), (0, -0.82f), (0.4f, -0.76f), (0.48f, -0.6f), (0, -0.52f)), check, 0.16f, 0, dye: place => ((int)MathF.Floor((place.X * 6) + 20) + (int)MathF.Floor((place.Y * 6) + 20)) % 2 == 0 ? red : check);
        on.Paint(on.Stroke(0.08f, 1, (-0.47f, -0.52f), (0, -0.44f), (0.47f, -0.52f)), new Color(0.86f, 0.72f, 0.46f), 0.04f, 0, 0.02f);
        on.Mark(on.Stroke(0.07f, 0.4f, (-0.46f, 0), (-0.47f, 0.3f), (-0.42f, 0.56f)), new Color(1, 1, 1, 0.75f));
    }

    private void Hand(IconPainter on)
    {
        Color skin = new(0.95f, 0.73f, 0.57f);
        on.Place(8, 0.02f, 0.04f);
        on.Paint(on.Rod((0, 0.86f), (0, 0.5f), 0.27f, 0.25f), blue, 0.16f);

        foreach ((float from, float to, float top) in new[] { (-0.27f, -0.42f, -0.42f), (-0.1f, -0.15f, -0.72f), (0.09f, 0.14f, -0.74f), (0.26f, 0.4f, -0.52f) })
        {
            on.Paint(on.Rod((from, 0), (to, top), 0.125f, 0.095f), skin, 0.12f, 0.1f, 0.03f);
        }

        on.Paint(on.Rod((0.24f, 0.36f), (0.64f, 0.02f), 0.15f, 0.1f), skin, 0.13f, 0.1f, 0.03f);
        on.Paint(on.Outline(true, (-0.36f, -0.06f), (-0.1f, -0.14f), (0.16f, -0.12f), (0.36f, 0), (0.37f, 0.3f), (0.24f, 0.54f), (-0.2f, 0.55f), (-0.36f, 0.32f)), skin, 0.2f, 0.1f, 0);
        on.Mark(on.Stroke(0.028f, 0.3f, (-0.26f, 0.12f), (0, 0.04f), (0.26f, 0.1f)), new Color(0.72f, 0.42f, 0.38f, 0.8f));
        on.Mark(on.Stroke(0.028f, 0.3f, (0.2f, 0.16f), (0.04f, 0.26f), (0, 0.46f)), new Color(0.72f, 0.42f, 0.38f, 0.8f));
        on.Paint(on.Box(0, 0.6f, 0.31f, 0.075f, 0.04f), new Color(0.24f, 0.36f, 0.64f), 0.07f);
    }

    private void Knife(IconPainter on)
    {
        on.Place(42, 0.02f, 0);
        IconShape blade = on.Outline(true, (-0.12f, 0.2f), (-0.16f, -0.24f), (-0.12f, -0.66f), (0.06f, -0.98f), (0.17f, -0.7f), (0.2f, -0.26f), (0.13f, 0.2f));
        on.Paint(blade, steel, 0.12f, 0.6f, dye: place => steel.Lerp(new Color(0.94f, 0.97f, 1), place.X < 0.01f ? 1 : 0));
        on.Mark(on.Stroke(0.02f, 0.3f, (0.01f, 0.14f), (0.03f, -0.34f), (0.07f, -0.82f)), new Color(0.42f, 0.5f, 0.68f, 0.9f));
        on.Paint(on.Box(0.01f, 0.24f, 0.22f, 0.06f, 0.05f), new Color(0.8f, 0.58f, 0.28f), 0.06f, 0.4f);
        on.Paint(on.Outline(true, (-0.11f, 0.3f), (-0.13f, 0.56f), (-0.1f, 0.86f), (0.02f, 0.95f), (0.14f, 0.86f), (0.13f, 0.56f), (0.12f, 0.3f)), wood, 0.12f, 0.1f);

        for (int turn = 0; turn < 5; turn++)
        {
            float y = 0.4f + (turn * 0.085f);
            on.Paint(on.Stroke(0.062f, 1, (-0.14f, y + 0.03f), (0, y + 0.02f), (0.15f, y - 0.03f)), new Color(0.66f, 0.72f, 0.36f), 0.035f, 0, 0.012f);
        }

        on.Mark(on.Disc(0.02f, 0.88f, 0.03f), new Color(0.2f, 0.14f, 0.18f));
    }

    private void Blades(IconPainter on)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            on.Place(side * 42);
            IconShape blade = on.Outline(false, (-0.1f, 0.42f), (-0.12f, -0.72f), (0, -1.08f), (0.12f, -0.72f), (0.1f, 0.42f));
            on.Paint(blade, steel, 0.1f, 0.6f, dye: place => steel.Lerp(new Color(0.94f, 0.97f, 1), place.X * side < 0 ? 1 : 0));
            on.Paint(on.Rod((0, 0.5f), (0, 0.86f), 0.06f, 0.06f), bark, 0.06f, 0.1f);
            on.Paint(on.Box(0, 0.46f, 0.3f, 0.065f, 0.05f), gold, 0.06f, 0.5f);
            on.Paint(on.Disc(0, 0.95f, 0.095f), gold, 0.09f, 0.5f);
        }
    }

    private void Pole(IconPainter on)
    {
        on.Place(42);
        on.Paint(on.Rod((0, 1.05f), (0, -0.62f), 0.075f, 0.065f), wood, 0.075f, 0.15f, dye: place => MathF.Abs(((place.Y + 3) % 0.62f) - 0.31f) < 0.022f ? bark : wood);
        on.Paint(on.Crescent(0.2f, -0.6f, 0.21f, 178, 372, 0.17f), steel, 0.06f, 0.6f);
        on.Paint(on.Outline(false, (-0.09f, -0.5f), (-0.1f, -0.7f), (-0.02f, -1.08f), (0.08f, -0.7f), (0.09f, -0.5f)), steel, 0.08f, 0.6f);
        on.Paint(on.Box(0, -0.5f, 0.12f, 0.07f, 0.03f), iron, 0.06f, 0.4f);

        for (int turn = 0; turn < 5; turn++)
        {
            float y = 0.24f + (turn * 0.075f);
            on.Paint(on.Stroke(0.06f, 1, (-0.1f, y + 0.02f), (0.1f, y - 0.02f)), new Color(0.88f, 0.76f, 0.5f), 0.035f, 0, 0.012f);
        }

        on.Paint(on.Stroke(0.05f, 0.6f, (0.09f, 0.52f), (0.24f, 0.6f), (0.2f, 0.78f)), new Color(0.88f, 0.76f, 0.5f), 0.03f, 0, 0.018f);
    }

    private void Mallet(IconPainter on)
    {
        on.Place(38, 0.02f, 0.02f);
        on.Paint(on.Rod((0, -0.3f), (0, 0.94f), 0.085f, 0.105f), wood, 0.1f, 0.1f);

        for (int turn = 0; turn < 4; turn++)
        {
            float y = 0.56f + (turn * 0.085f);
            on.Paint(on.Stroke(0.066f, 1, (-0.12f, y + 0.02f), (0.12f, y - 0.02f)), new Color(0.6f, 0.3f, 0.24f), 0.035f, 0, 0.012f);
        }

        IconShape head = on.Outline(true, (-0.62f, -0.72f), (-0.3f, -0.8f), (0.3f, -0.8f), (0.62f, -0.72f), (0.66f, -0.44f), (0.62f, -0.16f), (0.3f, -0.08f), (-0.3f, -0.08f), (-0.62f, -0.16f), (-0.66f, -0.44f));
        on.Paint(head, new Color(0.68f, 0.42f, 0.24f), 0.26f, 0.15f, dye: place => new Color(0.68f, 0.42f, 0.24f).Lerp(bark, 0.55f * Mathf.SmoothStep(0.4f, 1, MathF.Abs(MathF.Sin((place.Y * 21) + (MathF.Sin(place.X * 5) * 1.1f))))));
        on.Paint(on.Box(-0.4f, -0.44f, 0.07f, 0.375f, 0.03f), iron, 0.06f, 0.5f, 0.025f);
        on.Paint(on.Box(0.4f, -0.44f, 0.07f, 0.375f, 0.03f), iron, 0.06f, 0.5f, 0.025f);

        foreach (float x in new[] { -0.4f, 0.4f })
        {
            on.Paint(on.Disc(x, -0.6f, 0.035f), steel, 0.03f, 0.6f, 0.012f);
            on.Paint(on.Disc(x, -0.28f, 0.035f), steel, 0.03f, 0.6f, 0.012f);
        }
    }

    private void Button(IconPainter on)
    {
        Color horn = new(0.86f, 0.6f, 0.36f);
        on.Paint(on.Disc(0, 0, 0.72f), horn, 0.14f, 0.35f, dye: place => horn.Lerp(cream, 0.4f + (0.4f * MathF.Sin((place.X * 5) + (MathF.Sin(place.Y * 6) * 1.6f)))));
        on.Paint(on.Disc(0, 0, 0.5f), new Color(0.72f, 0.46f, 0.27f), 0.04f, 0, 0.02f, place => new Color(0.74f, 0.48f, 0.28f).Lerp(new Color(0.88f, 0.64f, 0.4f), Mathf.SmoothStep(-0.4f, 0.5f, place.Y)));

        foreach ((float x, float y) in new[] { (-0.17f, -0.17f), (0.17f, -0.17f), (-0.17f, 0.17f), (0.17f, 0.17f) })
        {
            on.Mark(on.Disc(x, y, 0.095f), new Color(0.2f, 0.11f, 0.17f));
        }

        on.Paint(on.Rod((-0.17f, -0.17f), (0.17f, 0.17f), 0.05f, 0.05f), cream, 0.05f, 0, 0.018f);
        on.Paint(on.Rod((0.17f, -0.17f), (-0.17f, 0.17f), 0.05f, 0.05f), cream, 0.05f, 0, 0.018f);
        on.Paint(on.Stroke(0.05f, 0.5f, (0.17f, 0.17f), (0.42f, 0.42f), (0.4f, 0.74f), (0.62f, 0.88f)), cream, 0.03f, 0, 0.018f);
        on.Mark(on.Crescent(0, 0, 0.61f, 195, 285, 0.07f), new Color(1, 1, 0.94f, 0.7f));
    }

    private void Knot(IconPainter on)
    {
        Color twine = new(0.88f, 0.72f, 0.45f);
        Rope((-0.92f, 0.62f), (-0.5f, 0.5f), (-0.1f, 0.2f), (0.24f, -0.2f), (0.3f, -0.56f), (0, -0.74f), (-0.3f, -0.56f), (-0.24f, -0.2f));
        Rope((-0.24f, -0.2f), (0.1f, 0.2f), (0.5f, 0.5f), (0.92f, 0.62f));
        Rope((-0.36f, 0.12f), (-0.12f, 0.02f), (0.12f, 0.02f), (0.36f, 0.12f));
        Rope((-0.36f, 0.12f), (-0.42f, 0.3f), (-0.14f, 0.42f), (0.14f, 0.42f), (0.42f, 0.3f), (0.36f, 0.12f));

        foreach ((float x, float y) in new[] { (-0.94f, 0.5f), (-0.98f, 0.66f), (-0.9f, 0.8f), (0.94f, 0.5f), (0.98f, 0.66f), (0.9f, 0.8f) })
        {
            on.Mark(on.Stroke(0.03f, 0.4f, (MathF.Sign(x) * 0.84f, 0.61f), (x, y)), twine);
        }

        void Rope(params (float X, float Y)[] points)
        {
            Track way = new([.. points.Select(point => new Vector2(point.X, point.Y))], true);
            on.Paint(on.Stroke(0.21f, 1, points), twine, 0.1f, 0.1f, 0.035f, place =>
            {
                (float aside, float along) = way.Nearest(place.X, place.Y);
                return twine.Lerp(new Color(0.62f, 0.42f, 0.28f), Mathf.SmoothStep(0.55f, 1, MathF.Sin((along * 34) + (aside * 26))));
            });
        }
    }

    private void Cork(IconPainter on)
    {
        Color cork = new(0.86f, 0.64f, 0.42f);
        on.Place(16);
        on.Paint(on.Stroke(0.055f, 1, (0, -0.6f), (0.03f, -0.82f), (0.24f, -0.96f)), new Color(0.88f, 0.76f, 0.5f), 0.03f, 0, 0.02f);
        on.Paint(on.Stroke(0.055f, 0.7f, (0, 0.7f), (-0.05f, 0.86f), (-0.24f, 0.94f)), new Color(0.88f, 0.76f, 0.5f), 0.03f, 0, 0.02f);
        IconShape body = on.Outline(true, (-0.2f, -0.66f), (-0.5f, -0.4f), (-0.56f, 0), (-0.46f, 0.42f), (-0.18f, 0.74f), (0.18f, 0.74f), (0.46f, 0.42f), (0.56f, 0), (0.5f, -0.4f), (0.2f, -0.66f));
        on.Paint(body, cork, 0.42f, 0.2f, dye: place => MathF.Abs(place.Y + (0.12f * place.X * place.X) - 0.06f) < 0.17f ? red : cork);

        foreach ((float x, float y) in new[] { (-0.3f, -0.34f), (0.06f, -0.44f), (0.3f, -0.26f), (-0.16f, 0.42f), (0.2f, 0.4f), (0.02f, 0.58f), (-0.34f, 0.32f), (0.36f, 0.28f) })
        {
            on.Mark(on.Oval(x, y, 0.045f, 0.022f), new Color(0.55f, 0.34f, 0.24f, 0.75f));
        }

        on.Paint(on.Box(0, -0.66f, 0.15f, 0.06f, 0.04f), bark, 0.05f, 0.1f, 0.025f);
    }

    private void Nail(IconPainter on)
    {
        Color metal = new(0.62f, 0.66f, 0.78f);
        on.Place(-14, 0, 0.04f);
        on.Paint(on.Stroke(0.25f, 0.12f, (-0.44f, -0.66f), (-0.24f, -0.2f), (-0.1f, 0.12f), (0.06f, 0.3f), (0.34f, 0.3f), (0.92f, 0.06f)), metal, 0.12f, 0.6f, dye: place => metal.Lerp(new Color(0.75f, 0.42f, 0.28f), 0.7f * Mathf.SmoothStep(0.25f, 0.8f, grain.At(place.X * 5, place.Y * 5))));
        on.Place(-37, -0.04f, 0.06f);
        on.Paint(on.Box(-0.02f, -0.82f, 0.31f, 0.085f, 0.06f), metal, 0.08f, 0.7f);
        on.Paint(on.Box(-0.02f, -0.72f, 0.15f, 0.05f, 0.03f), iron, 0.05f, 0.2f, 0.02f);
    }

    private void Feather(IconPainter on)
    {
        Color gray = new(0.6f, 0.7f, 0.84f);
        on.Place(38, 0.02f, 0.02f);
        IconShape vane = on.Outline(true, (0, 0.56f), (-0.2f, 0.4f), (-0.3f, 0), (-0.27f, -0.44f), (-0.1f, -0.84f), (0.04f, -0.98f), (0.17f, -0.78f), (0.27f, -0.4f), (0.25f, 0), (0.16f, 0.36f));
        IconShape split = on.Outline(false, (-0.42f, -0.12f), (-0.1f, 0.08f), (-0.4f, -0.02f)).Or(on.Outline(false, (0.42f, 0.02f), (0.09f, 0.22f), (0.4f, 0.13f))).Or(on.Outline(false, (0.4f, -0.52f), (0.1f, -0.34f), (0.38f, -0.42f)));
        on.Paint(vane.Cut(split), gray, 0.12f, 0.1f, dye: place =>
        {
            float barb = MathF.Sin((place.Y * 46) + (MathF.Abs(place.X) * 40));
            Color ground = gray.Lerp(new Color(0.28f, 0.36f, 0.56f), Mathf.SmoothStep(-0.35f, -0.9f, place.Y));
            return ground.Lerp(new Color(0.9f, 0.94f, 1), (0.2f * barb) + (place.X < 0 ? 0.26f : 0.02f));
        });
        on.Paint(on.Stroke(0.075f, 0.25f, (0.03f, 0.98f), (0, 0.5f), (0.01f, -0.1f), (0.03f, -0.82f)), ivory, 0.035f, 0.2f, 0.014f);

        foreach ((float x, float y) in new[] { (-0.1f, 0.6f), (0.12f, 0.58f), (-0.14f, 0.7f) })
        {
            on.Paint(on.Stroke(0.06f, 0.2f, (0, 0.5f), (x, y)), ivory, 0.03f, 0, 0.012f);
        }
    }

    private void Glass(IconPainter on)
    {
        on.Glow(0, 0, 0.98f, new Color(1, 0.8f, 0.42f, 0.5f));
        Color amber = new(1, 0.76f, 0.36f);
        (float X, float Y)[] rim = [(-0.24f, -0.74f), (0.32f, -0.62f), (0.62f, -0.12f), (0.4f, 0.5f), (-0.1f, 0.76f), (-0.56f, 0.36f), (-0.6f, -0.26f)];
        (float X, float Y)[] face = [(-0.12f, -0.36f), (0.2f, -0.3f), (0.32f, 0), (0.2f, 0.28f), (-0.08f, 0.38f), (-0.32f, 0.16f), (-0.32f, -0.14f)];
        on.Paint(on.Outline(false, rim).Grow(0.02f), amber, 0.05f, 0.2f);
        float[] lights = [0.75f, 0.35f, -0.1f, -0.45f, -0.6f, -0.15f, 0.4f];

        for (int side = 0; side < rim.Length; side++)
        {
            int next = (side + 1) % rim.Length;
            Color facet = lights[side] > 0 ? amber.Lerp(new Color(1, 0.98f, 0.86f), lights[side]) : amber.Lerp(new Color(0.76f, 0.3f, 0.24f), -lights[side]);
            on.Mark(on.Outline(false, rim[side], rim[next], face[next], face[side]).Grow(0.004f), facet);
        }

        on.Paint(on.Outline(false, face), new Color(1, 0.86f, 0.52f), 0.06f, 0.4f, 0.01f);
        on.Mark(on.Stroke(0.06f, 0.3f, (-0.18f, -0.14f), (-0.04f, -0.22f), (0.1f, -0.2f)), new Color(1, 1, 1, 0.9f));
        on.Mark(on.Disc(-0.2f, 0, 0.03f), new Color(1, 1, 1, 0.9f));
    }

    private void Shirt(IconPainter on)
    {
        Color cloth = new(0.42f, 0.6f, 0.86f);
        Color trim = new(0.96f, 0.9f, 0.76f);

        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Outline(true, (side * 0.3f, -0.6f), (side * 0.56f, -0.5f), (side * 0.88f, 0.02f), (side * 0.7f, 0.2f), (side * 0.5f, 0.1f), (side * 0.34f, -0.1f)), cloth, 0.16f);
            on.Paint(on.Rod((side * 0.9f, 0.05f), (side * 0.7f, 0.21f), 0.06f, 0.06f), trim, 0.05f, 0, 0.025f);
        }

        on.Paint(on.Outline(true, (-0.36f, -0.62f), (-0.44f, -0.1f), (-0.42f, 0.4f), (-0.5f, 0.76f), (0, 0.84f), (0.5f, 0.76f), (0.42f, 0.4f), (0.44f, -0.1f), (0.36f, -0.62f), (0, -0.56f)), cloth, 0.2f);
        on.Paint(on.Outline(true, (-0.2f, -0.68f), (0.2f, -0.68f), (0.1f, -0.36f), (0, -0.2f), (-0.1f, -0.36f)), new Color(0.24f, 0.28f, 0.5f), 0.05f, 0, 0.02f);
        on.Paint(on.Outline(false, (-0.2f, -0.74f), (-0.36f, -0.58f), (-0.16f, -0.26f), (0, -0.2f), (-0.1f, -0.4f)), trim, 0.06f, 0, 0.022f);
        on.Paint(on.Outline(false, (0.2f, -0.74f), (0.36f, -0.58f), (0.16f, -0.26f), (0, -0.2f), (0.1f, -0.4f)), trim, 0.06f, 0, 0.022f);
        on.Paint(on.Box(0, 0.36f, 0.44f, 0.075f, 0.03f), new Color(0.52f, 0.32f, 0.23f), 0.06f, 0.1f, 0.025f);
        on.Paint(on.Box(0, 0.36f, 0.1f, 0.095f, 0.03f), gold, 0.05f, 0.6f, 0.02f);
        on.Mark(on.Box(0, 0.36f, 0.045f, 0.045f, 0.01f), new Color(0.4f, 0.24f, 0.2f));
        on.Mark(on.Stroke(0.025f, 0.4f, (0, 0.46f), (0.01f, 0.8f)), new Color(0.2f, 0.28f, 0.55f, 0.6f));
    }

    private void Apron(IconPainter on)
    {
        Color linen = new(0.95f, 0.9f, 0.82f);
        on.Paint(on.Stroke(0.08f, 1, (-0.28f, -0.46f), (-0.24f, -0.82f), (0, -0.92f), (0.24f, -0.82f), (0.28f, -0.46f)), new Color(0.84f, 0.5f, 0.34f), 0.04f, 0, 0.022f);
        on.Paint(on.Stroke(0.08f, 0.6f, (-0.5f, 0), (-0.76f, 0.04f), (-0.84f, 0.3f)), new Color(0.84f, 0.5f, 0.34f), 0.04f, 0, 0.022f);
        on.Paint(on.Stroke(0.08f, 0.6f, (0.5f, 0), (0.76f, 0.04f), (0.84f, 0.3f)), new Color(0.84f, 0.5f, 0.34f), 0.04f, 0, 0.022f);
        on.Paint(on.Outline(true, (-0.32f, -0.56f), (-0.34f, -0.2f), (-0.54f, 0), (-0.58f, 0.46f), (-0.52f, 0.8f), (-0.2f, 0.88f), (0.2f, 0.88f), (0.52f, 0.8f), (0.58f, 0.46f), (0.54f, 0), (0.34f, -0.2f), (0.32f, -0.56f), (0, -0.5f)), linen, 0.16f);
        on.Paint(on.Outline(true, (-0.32f, 0.14f), (0.32f, 0.14f), (0.3f, 0.52f), (0, 0.58f), (-0.3f, 0.52f)), new Color(0.9f, 0.82f, 0.7f), 0.05f, 0, 0.022f);
        on.Paint(on.Rod((-0.32f, 0.16f), (0.32f, 0.16f), 0.035f, 0.035f), new Color(0.84f, 0.5f, 0.34f), 0.03f, 0, 0.012f);
        on.Paint(on.Rod((-0.28f, -0.5f), (0.28f, -0.5f), 0.035f, 0.035f), new Color(0.84f, 0.5f, 0.34f), 0.03f, 0, 0.012f);
        on.Glow(-0.18f, -0.2f, 0.22f, new Color(1, 1, 1, 0.9f));
        on.Glow(0.26f, 0.7f, 0.24f, new Color(1, 1, 1, 0.9f));

        foreach ((float x, float y) in new[] { (-0.28f, -0.1f), (-0.08f, -0.3f), (0.4f, 0.64f), (0.14f, 0.74f), (-0.4f, 0.4f) })
        {
            on.Mark(on.Disc(x, y, 0.022f), Colors.White);
        }
    }

    private void Oilskin(IconPainter on)
    {
        Color oil = new(0.97f, 0.76f, 0.24f);
        Color dark = new(0.8f, 0.52f, 0.14f);

        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Outline(true, (side * 0.26f, -0.26f), (side * 0.54f, -0.14f), (side * 0.78f, 0.5f), (side * 0.62f, 0.62f), (side * 0.42f, 0.4f)), oil, 0.16f, 0.35f);
        }

        on.Paint(on.Outline(true, (-0.3f, -0.3f), (-0.42f, 0.1f), (-0.52f, 0.82f), (0, 0.92f), (0.52f, 0.82f), (0.42f, 0.1f), (0.3f, -0.3f), (0, -0.36f)), oil, 0.2f, 0.4f);
        on.Mark(on.Stroke(0.035f, 1, (0.03f, -0.2f), (0.02f, 0.3f), (0.04f, 0.88f)), dark);

        foreach (float y in new[] { 0f, 0.26f, 0.52f })
        {
            on.Paint(on.Rod((-0.1f, y), (0.12f, y), 0.032f, 0.032f), bark, 0.03f, 0.2f, 0.015f);
        }

        on.Paint(on.Outline(true, (-0.3f, -0.34f), (0, -0.2f), (0.3f, -0.34f), (0.26f, -0.14f), (0, -0.04f), (-0.26f, -0.14f)), dark, 0.07f, 0.2f, 0.025f);
        on.Paint(on.Oval(0, -0.44f, 0.62f, 0.17f), dark, 0.12f, 0.2f);
        on.Paint(on.Outline(true, (-0.4f, -0.5f), (-0.34f, -0.78f), (0, -0.94f), (0.34f, -0.78f), (0.4f, -0.5f), (0, -0.4f)), oil, 0.26f, 0.5f);
        on.Paint(on.Stroke(0.07f, 1, (-0.39f, -0.52f), (0, -0.42f), (0.39f, -0.52f)), dark, 0.03f, 0, 0.015f);
    }

    private void Coat(IconPainter on)
    {
        Color wool = new(0.35f, 0.41f, 0.67f);
        Color lining = new(0.8f, 0.36f, 0.32f);

        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Outline(true, (side * 0.26f, -0.62f), (side * 0.54f, -0.5f), (side * 0.78f, 0.26f), (side * 0.6f, 0.36f), (side * 0.4f, 0)), wool, 0.16f, 0.05f);
            on.Paint(on.Rod((side * 0.79f, 0.24f), (side * 0.61f, 0.32f), 0.07f, 0.07f), new Color(0.26f, 0.3f, 0.52f), 0.06f, 0, 0.025f);
        }

        on.Paint(on.Outline(true, (-0.12f, -0.3f), (-0.2f, 0.86f), (0.2f, 0.86f), (0.12f, -0.3f)), lining, 0.05f, 0, 0.02f);
        on.Paint(on.Outline(true, (-0.32f, -0.64f), (-0.42f, -0.1f), (-0.4f, 0.24f), (-0.6f, 0.86f), (-0.2f, 0.94f), (-0.06f, 0.3f), (0.05f, -0.1f), (0.02f, -0.6f)), wool, 0.18f, 0.05f);
        on.Paint(on.Outline(true, (0.32f, -0.64f), (0.42f, -0.1f), (0.4f, 0.24f), (0.6f, 0.86f), (0.2f, 0.94f), (0.1f, 0.3f), (0.05f, -0.1f), (0.06f, -0.6f)), wool, 0.18f, 0.05f);
        on.Paint(on.Outline(true, (-0.36f, -0.7f), (-0.56f, -0.34f), (-0.3f, -0.18f), (0, -0.14f), (0.3f, -0.18f), (0.56f, -0.34f), (0.36f, -0.7f)), new Color(0.42f, 0.49f, 0.78f), 0.16f, 0.05f);
        on.Paint(on.Outline(false, (-0.14f, -0.8f), (-0.36f, -0.68f), (-0.24f, -0.36f), (0, -0.18f), (-0.05f, -0.5f)), lining, 0.06f, 0, 0.022f);
        on.Paint(on.Outline(false, (0.14f, -0.8f), (0.36f, -0.68f), (0.24f, -0.36f), (0, -0.18f), (0.05f, -0.5f)), lining, 0.06f, 0, 0.022f);

        foreach ((float x, float y) in new[] { (-0.18f, 0.04f), (0.2f, 0.04f), (-0.18f, 0.24f), (0.2f, 0.24f) })
        {
            on.Paint(on.Disc(x, y, 0.05f), gold, 0.04f, 0.6f, 0.016f);
        }

        on.Paint(on.Disc(0, -0.2f, 0.065f), gold, 0.05f, 0.7f, 0.02f);
    }

    private void Top(IconPainter on)
    {
        on.Paint(on.Oval(0.04f, 0.86f, 0.4f, 0.07f), new Color(0.16f, 0.12f, 0.3f, 0.5f), 0, 0, 0);
        on.Place(13);
        on.Paint(on.Rod((0, 0.62f), (0, 0.84f), 0.06f, 0.025f), steel, 0.05f, 0.6f);
        on.Paint(on.Rod((0, -0.5f), (0, -0.84f), 0.065f, 0.075f), wood, 0.06f, 0.2f);
        IconShape body = on.Outline(true, (-0.16f, -0.48f), (-0.58f, -0.36f), (-0.74f, -0.1f), (-0.56f, 0.2f), (-0.18f, 0.6f), (0, 0.72f), (0.18f, 0.6f), (0.56f, 0.2f), (0.74f, -0.1f), (0.58f, -0.36f), (0.16f, -0.48f));
        on.Paint(body, red, 0.3f, 0.5f, dye: place =>
        {
            float level = place.Y + (0.14f * place.X * place.X);
            return level < -0.3f ? new Color(0.98f, 0.82f, 0.42f) : level < -0.1f ? red : level < 0.04f ? ivory : level < 0.24f ? new Color(0.28f, 0.54f, 0.76f) : level < 0.36f ? ivory : wood;
        });
        on.Mark(on.Crescent(0, -0.1f, 0.84f, 20, 62, 0.05f), new Color(1, 0.95f, 0.8f, 0.7f));
        on.Mark(on.Crescent(0, -0.1f, 0.84f, 200, 242, 0.05f), new Color(1, 0.95f, 0.8f, 0.7f));
    }

    private void Oar(IconPainter on)
    {
        on.Place(40, 0.04f, 0);
        on.Paint(on.Rod((0, 0.98f), (0, 0.24f), 0.085f, 0.09f), wood, 0.08f, 0.1f);
        IconShape blade = on.Outline(true, (-0.08f, 0.36f), (-0.3f, 0.14f), (-0.42f, -0.26f), (-0.42f, -0.78f), (-0.3f, -0.96f), (0, -1), (0.3f, -0.96f), (0.42f, -0.78f), (0.42f, -0.26f), (0.3f, 0.14f), (0.08f, 0.36f));
        IconShape crack = on.Outline(false, (0.06f, -1.1f), (0.13f, -0.86f), (0.03f, -0.7f), (0.12f, -0.5f), (0.03f, -0.3f), (0.07f, -0.06f), (-0.02f, -0.32f), (0.04f, -0.5f), (-0.05f, -0.7f), (0.03f, -0.86f), (-0.06f, -1.1f));
        on.Paint(blade.Cut(crack), new Color(0.84f, 0.6f, 0.36f), 0.12f, 0.1f, dye: place => place.Y < -0.5f ? new Color(0.34f, 0.6f, 0.66f).Lerp(new Color(0.84f, 0.6f, 0.36f), Mathf.SmoothStep(0.2f, 0.75f, grain.At(place.X * 6, place.Y * 6))) : new Color(0.84f, 0.6f, 0.36f).Lerp(bark, 0.4f * Mathf.SmoothStep(0.5f, 1, MathF.Sin((place.X * 38) + (MathF.Sin(place.Y * 6) * 1.2f)))));
        on.Paint(on.Rod((-0.1f, 0.3f), (0.1f, 0.26f), 0.035f, 0.035f), new Color(0.88f, 0.76f, 0.5f), 0.03f, 0, 0.015f);
        on.Paint(on.Rod((-0.1f, 0.4f), (0.1f, 0.36f), 0.035f, 0.035f), new Color(0.88f, 0.76f, 0.5f), 0.03f, 0, 0.015f);
    }

    private void Doll(IconPainter on)
    {
        on.Place(-11, 0, 0.02f);
        IconShape body = on.Outline(true, (-0.34f, -0.06f), (-0.6f, 0.24f), (-0.6f, 0.58f), (-0.34f, 0.86f), (0, 0.93f), (0.34f, 0.86f), (0.6f, 0.58f), (0.6f, 0.24f), (0.34f, -0.06f), (0, -0.12f));
        on.Paint(body, red, 0.36f, 0.45f, dye: place => place.Y > 0.62f + (0.06f * MathF.Cos(place.X * 7)) ? new Color(0.3f, 0.42f, 0.7f) : red);
        on.Paint(on.Disc(0, -0.38f, 0.5f), new Color(0.32f, 0.42f, 0.7f), 0.3f, 0.4f);
        on.Paint(on.Oval(0, -0.33f, 0.36f, 0.35f), new Color(1, 0.87f, 0.72f), 0.16f, 0.1f, 0.025f);
        on.Mark(on.Oval(0, -0.6f, 0.24f, 0.09f), new Color(0.54f, 0.3f, 0.2f));

        foreach (int side in new[] { -1, 1 })
        {
            on.Mark(on.Oval(side * 0.14f, -0.35f, 0.036f, 0.052f), new Color(0.2f, 0.12f, 0.2f));
            on.Mark(on.Oval(side * 0.23f, -0.22f, 0.07f, 0.045f), new Color(0.95f, 0.45f, 0.4f, 0.6f));
        }

        on.Mark(on.Crescent(0, -0.26f, 0.1f, 25, 155, 0.045f), new Color(0.7f, 0.2f, 0.22f));

        foreach (float y in new[] { 0.14f, 0.36f })
        {
            on.Paint(on.Disc(0, y, 0.065f), gold, 0.05f, 0.6f, 0.02f);
        }

        on.Mark(on.Stroke(0.05f, 0.4f, (-0.46f, 0.24f), (-0.5f, 0.42f), (-0.42f, 0.6f)), new Color(1, 0.8f, 0.7f, 0.6f));
    }

    private void Roll(IconPainter on)
    {
        on.Glow(0, 0, 0.98f, new Color(0.4f, 0.72f, 1, 0.45f));
        on.Paint(on.Crescent(0, 0, 0.6f, 150, 386, 0.34f), new Color(0.5f, 0.78f, 1), 0.12f, 0.3f);
        on.Paint(on.Crescent(0, 0, 0.3f, -20, 220, 0.22f), new Color(0.74f, 0.9f, 1), 0.08f, 0.3f, 0.028f);
        on.Paint(on.Outline(false, (0.24f, 0.28f), (0.84f, 0.24f), (0.5f, 0.74f)), new Color(0.5f, 0.78f, 1), 0.08f, 0.3f);
        on.Mark(on.Crescent(0, 0, 0.88f, 160, 250, 0.05f), new Color(1, 1, 1, 0.7f));
    }

    private void Riposte(IconPainter on)
    {
        on.Place(0, -0.12f, 0.06f, 0.86f);
        Shield(on, 0.9f, false);
        on.Place(0);
        on.Glow(0.16f, -0.12f, 0.6f, new Color(1, 0.86f, 0.5f, 0.7f));
        on.Paint(on.Crescent(-0.55f, 0.5f, 1.15f, -78, 4, 0.24f), new Color(1, 0.94f, 0.78f), 0.1f, 0.2f);
        Spark(on, 0.2f, -0.24f, 0.36f, new Color(1, 0.9f, 0.55f));
    }

    private void SpringUp(IconPainter on)
    {
        on.Glow(0, 0.4f, 0.9f, new Color(0.55f, 1, 0.6f, 0.4f));
        Color leaf = new(0.55f, 0.92f, 0.52f);
        on.Paint(on.Outline(false, (0, -0.92f), (0.5f, -0.3f), (0.2f, -0.34f), (0.17f, 0.3f), (-0.17f, 0.3f), (-0.2f, -0.34f), (-0.5f, -0.3f)), leaf, 0.12f, 0.3f);
        on.Paint(on.Crescent(0, 0.24f, 0.62f, 20, 160, 0.17f), new Color(0.82f, 1, 0.74f), 0.07f, 0.2f, 0.03f);

        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Stroke(0.12f, 0.1f, (side * 0.42f, 0.24f), (side * 0.6f, -0.02f), (side * 0.66f, -0.36f)), new Color(0.82f, 1, 0.74f), 0.05f, 0.2f, 0.026f);
        }
    }

    private void Combo(IconPainter on)
    {
        on.Paint(on.Crescent(-0.5f, 0.9f, 1.15f, -96, -18, 0.17f), new Color(0.62f, 0.76f, 1), 0.07f, 0.2f);
        on.Paint(on.Crescent(-0.6f, 0.6f, 1.12f, -78, 6, 0.2f), new Color(0.8f, 0.88f, 1), 0.08f, 0.2f);
        on.Paint(on.Crescent(0.72f, 0.74f, 1.2f, 176, 262, 0.26f), new Color(1, 0.86f, 0.5f), 0.1f, 0.3f);
        Spark(on, 0.02f, -0.02f, 0.24f, ivory);
    }

    private void Charge(IconPainter on)
    {
        on.Glow(0, 0, 0.98f, new Color(1, 0.55f, 0.2f, 0.6f));
        IconShape burst = on.Outline(false, [.. Enumerable.Range(0, 20).Select(corner =>
        {
            float radius = corner % 2 == 1 ? 0.44f : corner % 4 == 0 ? 0.92f : 0.7f;
            Vector2 point = Vector2.Up.Rotated(corner * MathF.Tau / 20) * radius;
            return (point.X, point.Y);
        })]);
        on.Paint(burst, new Color(1, 0.56f, 0.24f), 0.12f, 0.2f);
        on.Paint(on.Disc(0, 0, 0.4f), new Color(1, 0.82f, 0.42f), 0.22f, 0.4f, 0.02f);
        on.Paint(on.Disc(0, 0, 0.2f), new Color(1, 0.97f, 0.84f), 0.12f, 0, 0);
    }

    private void Lunge(IconPainter on)
    {
        on.Place(-32);

        foreach (float y in new[] { -0.36f, 0.36f })
        {
            on.Paint(on.Stroke(0.1f, 0.1f, (0.24f, y * 0.8f), (-0.3f, y), (-0.8f, y)), new Color(0.62f, 0.76f, 1), 0.05f, 0, 0.026f);
        }

        on.Paint(on.Outline(false, (0.98f, 0), (0.26f, -0.36f), (0.36f, -0.1f), (-0.9f, -0.07f), (-0.9f, 0.07f), (0.36f, 0.1f), (0.26f, 0.36f)), new Color(1, 0.86f, 0.5f), 0.12f, 0.4f);
    }

    private void Fall(IconPainter on)
    {
        on.Paint(on.Crescent(-0.3f, -0.1f, 0.82f, -76, 74, 0.32f), new Color(1, 0.86f, 0.5f), 0.12f, 0.3f);
        on.Paint(on.Outline(false, (-0.36f, 0.88f), (-0.72f, 0.32f), (-0.48f, 0.36f), (-0.44f, -0.76f), (-0.28f, -0.76f), (-0.24f, 0.36f), (0, 0.32f)), new Color(0.72f, 0.84f, 1), 0.1f, 0.3f);
    }

    private void Step(IconPainter on)
    {
        foreach ((float x, float faint) in new[] { (-0.52f, 0.4f), (-0.08f, 0.7f), (0.36f, 1f) })
        {
            on.Paint(on.Outline(false, (x - 0.24f, -0.66f), (x + 0.1f, -0.66f), (x + 0.52f, 0), (x + 0.1f, 0.66f), (x - 0.24f, 0.66f), (x + 0.16f, 0)), new Color(0.5f, 0.78f, 1).Lerp(ivory, faint - 0.4f) with { A = faint }, 0.12f, 0.3f);
        }
    }

    private void Boot(IconPainter on)
    {
        Color leather = new(0.64f, 0.4f, 0.25f);
        on.Paint(on.Outline(true, (-0.5f, -0.78f), (-0.46f, -0.2f), (-0.56f, 0.3f), (-0.5f, 0.62f), (0.1f, 0.66f), (0.76f, 0.64f), (0.82f, 0.38f), (0.6f, 0.16f), (0.22f, 0.02f), (0.1f, -0.24f), (0.14f, -0.78f)), leather, 0.24f, 0.25f);
        on.Paint(on.Outline(true, (-0.58f, 0.56f), (0.1f, 0.6f), (0.82f, 0.56f), (0.84f, 0.76f), (0.2f, 0.8f), (-0.1f, 0.74f), (-0.3f, 0.82f), (-0.6f, 0.8f)), new Color(0.32f, 0.24f, 0.32f), 0.08f, 0.1f);
        on.Paint(on.Outline(true, (-0.58f, -0.86f), (0.2f, -0.86f), (0.2f, -0.58f), (-0.2f, -0.54f), (-0.58f, -0.58f)), new Color(0.92f, 0.78f, 0.56f), 0.1f);

        foreach (float y in new[] { -0.38f, -0.18f, 0.02f })
        {
            on.Paint(on.Rod((0.02f + (MathF.Max(y, -0.1f) * 0.6f), y), (0.22f + (MathF.Max(y, -0.1f) * 0.9f), y + 0.05f), 0.036f, 0.036f), cream, 0.03f, 0, 0.015f);
        }

        on.Paint(on.Box(-0.18f, 0.28f, 0.34f, 0.06f, 0.03f), bark, 0.05f, 0.1f, 0.02f);
        on.Paint(on.Box(0, 0.28f, 0.08f, 0.09f, 0.02f), gold, 0.05f, 0.5f, 0.02f);
    }

    private void Sprint(IconPainter on)
    {
        foreach ((float y, float from, float to) in new[] { (-0.44f, -0.36f, -0.9f), (0, -0.44f, -0.98f), (0.42f, -0.4f, -0.84f) })
        {
            on.Paint(on.Stroke(0.12f, 0.1f, (from, y), ((from + to) * 0.5f, y + 0.02f), (to, y + 0.03f)), new Color(0.62f, 0.8f, 1), 0.05f, 0, 0.026f);
        }

        on.Place(-22, 0.2f, 0, 0.78f);
        Boot(on);
        on.Place(0);
    }

    private void Talk(IconPainter on)
    {
        on.Paint(on.Outline(true, (0.02f, -0.12f), (0.5f, -0.22f), (0.9f, 0.02f), (0.9f, 0.42f), (0.7f, 0.62f), (0.78f, 0.88f), (0.44f, 0.7f), (0.06f, 0.6f), (-0.1f, 0.24f)), new Color(0.5f, 0.72f, 0.98f), 0.16f, 0.2f);
        on.Paint(on.Outline(true, (-0.3f, -0.78f), (0.2f, -0.72f), (0.48f, -0.36f), (0.3f, 0.06f), (-0.14f, 0.2f), (-0.44f, 0.2f), (-0.8f, 0.48f), (-0.72f, 0.1f), (-0.9f, -0.22f), (-0.74f, -0.62f)), ivory, 0.18f, 0.1f);

        foreach (float x in new[] { -0.5f, -0.21f, 0.08f })
        {
            on.Paint(on.Disc(x, -0.28f, 0.09f), new Color(0.32f, 0.28f, 0.5f), 0.06f, 0, 0);
        }
    }

    private void Sight(IconPainter on)
    {
        on.Glow(0, 0, 0.9f, new Color(1, 0.8f, 0.4f, 0.4f));

        for (int side = 0; side < 4; side++)
        {
            on.Paint(on.Crescent(0, 0, 0.66f, (side * 90) + 12, (side * 90) + 78, 0.24f), gold, 0.08f, 0.4f);
            Vector2 way = Vector2.Up.Rotated(side * MathF.PI * 0.5f);
            on.Paint(on.Rod((way.X * 0.92f, way.Y * 0.92f), (way.X * 0.52f, way.Y * 0.52f), 0.07f, 0.03f), ivory, 0.05f, 0.2f, 0.028f);
        }

        Spark(on, 0, 0, 0.3f, ivory);
    }

    private void Energy(IconPainter on)
    {
        on.Glow(0, 0, 1, new Color(0.62f, 0.5f, 1, 0.75f));
        Color light = new(0.7f, 0.56f, 1);
        on.Paint(on.Crescent(0, 0, 0.72f, -150, -12, 0.13f), new Color(0.86f, 0.8f, 1), 0.05f, 0, 0.022f);
        on.Paint(on.Crescent(0, 0, 0.72f, 30, 168, 0.13f), new Color(0.86f, 0.8f, 1), 0.05f, 0, 0.022f);
        on.Paint(on.Outline(true, (0, -0.62f), (0.15f, -0.15f), (0.5f, 0), (0.15f, 0.15f), (0, 0.62f), (-0.15f, 0.15f), (-0.5f, 0), (-0.15f, -0.15f)), light, 0.16f, 0.4f, dye: place => light.Lerp(Colors.White, 1 - Mathf.SmoothStep(0, 0.36f, place.Length())));
    }

    // The signs of the pages are painted in one pale color, so that a page can give them its own.
    private void Bust(IconPainter on)
    {
        on.Paint(on.Outline(true, (-0.72f, 0.84f), (-0.66f, 0.46f), (-0.34f, 0.24f), (0, 0.18f), (0.34f, 0.24f), (0.66f, 0.46f), (0.72f, 0.84f), (0, 0.9f)), ivory, 0.14f);
        on.Paint(on.Disc(0, -0.28f, 0.44f), ivory, 0.16f);
        on.Paint(on.Outline(true, (-0.5f, -0.2f), (-0.56f, -0.52f), (-0.34f, -0.8f), (0.02f, -0.9f), (0.42f, -0.76f), (0.56f, -0.46f), (0.48f, -0.18f), (0.34f, -0.42f), (0.06f, -0.5f), (-0.26f, -0.44f)), ivory, 0.12f, 0, 0.04f);
    }

    private void Bag(IconPainter on)
    {
        on.Paint(on.Stroke(0.13f, 1, (-0.4f, -0.34f), (-0.34f, -0.78f), (0, -0.92f), (0.34f, -0.78f), (0.4f, -0.34f)), ivory, 0.06f);
        on.Paint(on.Outline(true, (-0.62f, -0.36f), (-0.8f, 0.3f), (-0.68f, 0.76f), (0, 0.86f), (0.68f, 0.76f), (0.8f, 0.3f), (0.62f, -0.36f), (0, -0.44f)), ivory, 0.16f);
        on.Paint(on.Outline(true, (-0.64f, -0.4f), (-0.72f, 0.02f), (-0.34f, 0.3f), (0.34f, 0.3f), (0.72f, 0.02f), (0.64f, -0.4f), (0, -0.48f)), ivory, 0.12f, 0, 0.045f);
        on.Paint(on.Box(0, 0.28f, 0.12f, 0.15f, 0.04f), ivory, 0.05f, 0, 0.045f);
    }

    private void Star(IconPainter on)
    {
        on.Paint(on.Outline(false, [.. Enumerable.Range(0, 8).Select(corner =>
        {
            Vector2 point = Vector2.Up.Rotated(corner * MathF.Tau / 8) * (corner % 2 == 0 ? 0.94f : 0.27f);
            return (point.X, point.Y);
        })]), ivory, 0.14f);

        foreach ((float x, float y) in new[] { (-0.62f, -0.62f), (0.62f, -0.62f), (-0.62f, 0.62f), (0.62f, 0.62f) })
        {
            on.Paint(on.Disc(x, y, 0.11f), ivory, 0.08f, 0, 0.03f);
        }
    }

    private void Lantern(IconPainter on)
    {
        on.Paint(on.Stroke(0.09f, 1, (-0.16f, -0.62f), (-0.12f, -0.86f), (0.12f, -0.86f), (0.16f, -0.62f)), ivory, 0.04f);
        on.Paint(on.Outline(true, (-0.34f, -0.48f), (-0.64f, -0.1f), (-0.6f, 0.36f), (-0.32f, 0.66f), (0.32f, 0.66f), (0.6f, 0.36f), (0.64f, -0.1f), (0.34f, -0.48f)), ivory, 0.18f);
        on.Paint(on.Outline(true, (0, -0.2f), (0.2f, 0.16f), (0.12f, 0.4f), (0, 0.46f), (-0.12f, 0.4f), (-0.2f, 0.16f)), ivory, 0.08f, 0, 0.05f);
        on.Paint(on.Box(0, -0.52f, 0.4f, 0.09f, 0.05f), ivory, 0.06f);
        on.Paint(on.Box(0, 0.7f, 0.36f, 0.09f, 0.05f), ivory, 0.06f);
        on.Paint(on.Rod((0, 0.8f), (0, 0.94f), 0.04f, 0.03f), ivory, 0.03f);
    }

    private void Company(IconPainter on)
    {
        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Outline(true, (side * 0.96f, 0.62f), (side * 0.9f, 0.3f), (side * 0.62f, 0.12f), (side * 0.3f, 0.2f), (side * 0.2f, 0.62f)), ivory, 0.1f);
            on.Paint(on.Disc(side * 0.58f, -0.2f, 0.27f), ivory, 0.12f);
        }

        on.Paint(on.Outline(true, (-0.54f, 0.88f), (-0.48f, 0.5f), (-0.24f, 0.3f), (0.24f, 0.3f), (0.48f, 0.5f), (0.54f, 0.88f), (0, 0.92f)), ivory, 0.12f, 0, 0.055f);
        on.Paint(on.Disc(0, -0.14f, 0.36f), ivory, 0.14f, 0, 0.055f);
    }

    private void Book(IconPainter on)
    {
        foreach (int side in new[] { -1, 1 })
        {
            on.Paint(on.Outline(true, (0, -0.48f), (side * 0.3f, -0.66f), (side * 0.7f, -0.66f), (side * 0.92f, -0.56f), (side * 0.92f, 0.5f), (side * 0.66f, 0.5f), (side * 0.3f, 0.54f), (0, 0.74f)), ivory, 0.12f);

            foreach (float y in new[] { -0.32f, -0.08f, 0.16f })
            {
                on.Mark(on.Stroke(0.065f, 1, (side * 0.22f, y), (side * 0.48f, y - 0.06f), (side * 0.72f, y - 0.05f)), new Color(0.3f, 0.26f, 0.42f, 0.85f));
            }
        }
    }

    private void Shield(IconPainter on, float strength, bool hasCrest = true)
    {
        Color face = new Color(0.36f, 0.56f, 0.86f).Lerp(iron, 1 - strength);
        IconShape shield = on.Outline(true, (0, -0.86f), (0.36f, -0.72f), (0.7f, -0.64f), (0.72f, -0.1f), (0.5f, 0.48f), (0, 0.92f), (-0.5f, 0.48f), (-0.72f, -0.1f), (-0.7f, -0.64f), (-0.36f, -0.72f));
        on.Paint(shield, new Color(0.9f, 0.84f, 0.68f), 0.1f, 0.4f);
        on.Paint(shield.Grow(-0.13f), face, 0.18f, 0.3f, 0.025f, place => place.X < 0 ? face.Lightened(0.16f) : face);

        if (hasCrest)
        {
            Spark(on, 0, -0.1f, 0.4f, new Color(1, 0.9f, 0.6f));
        }
    }

    private void Spark(IconPainter on, float x, float y, float size, Color color)
        => on.Paint(on.Outline(false, [.. Enumerable.Range(0, 8).Select(corner =>
        {
            Vector2 point = new Vector2(x, y) + (Vector2.Up.Rotated(corner * MathF.Tau / 8) * (corner % 2 == 0 ? size : size * 0.3f));
            return (point.X, point.Y);
        })]), color, 0.06f, 0.2f, 0.028f);
}
