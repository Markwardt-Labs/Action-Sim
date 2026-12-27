namespace Markwardt.LingeringSky;

/// <summary>Builds what is added to a house beyond its four walls and its roof: wings, towers, porches, balconies, kilns, dormers and chimneys.</summary>
/// <param name="shell">Raises walls and lays roofs.</param>
internal sealed class Wingwright(Shellwright shell)
{
    private readonly PlaceColors colors = new();
    private readonly Glazier glazier = new();
    private readonly Whittler whittler = new();
    private readonly Vector3 outward = Vector3.Back;

    /// <summary>Builds a wing.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="house">The house.</param>
    /// <param name="home">Who lives there.</param>
    /// <param name="wing">The wing.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Build(Site here, Building house, Homestead home, Wing wing, Random random)
    {
        Building part = house.Part(wing);
        HouseStyle style = shell.StyleOf(home, part.Walls, wing.Tint ?? home.Wall, wing.Cover ?? home.Cover);
        Site site = here.In(new Vector3(wing.Middle.X, wing.Bottom, wing.Middle.Y), wing.Quarter * MathF.PI * 0.5f);

        switch (wing.Kind)
        {
            case WingKind.Tower:
                Tower(site, part, wing, style, random);
                break;

            case WingKind.Porch or WingKind.Loft:
                Porch(site, house, part, wing, style, random);
                break;

            case WingKind.Balcony:
                Balcony(site, wing, style, random);
                break;

            case WingKind.Kiln:
                Kiln(site, wing, style, random);
                break;

            case WingKind.Glasshouse:
                Glasshouse(site, part, style, random);
                break;

            case WingKind.Belfry:
                Belfry(site, part, wing, style, random);
                break;

            default:
                Room(site, house, part, wing, style, random);
                break;
        }
    }

    /// <summary>Builds a chimney.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="house">The house.</param>
    /// <param name="chimney">The chimney.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Its mouth, in the frame of the scene.</returns>
    public Vector3 Smoke(Site here, Building house, Chimney chimney, HouseStyle style, Random random)
    {
        float top = house.Eaves + house.Pitch + chimney.Tall;
        float foot = chimney.Kind == ChimneyKind.Stack ? (house.IsOnStilts ? -0.3f : -1.5f) : house.Eaves - 0.2f;
        Vector2 half = chimney.Half;
        Site site = here.In(new Transform3D(new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.05f), new Vector3(chimney.X, 0, chimney.Z)));
        Brush stone = new Brush(chimney.Kind == ChimneyKind.Row ? Coating.Stone : Coating.Rubble, colors.Rubbles[random.Next(colors.Rubbles.Count)]).Varied(random);
        Brush clay = new(Coating.Plain, new Color(0.74f, 0.42f, 0.3f), 0, -0.02f);

        switch (chimney.Kind)
        {
            case ChimneyKind.Round:
                site.Main.Turned(stone, Vector3.Zero, [new(half.X * 1.08f, foot), new(half.X, top - 0.3f), new(half.X * 1.16f, top - 0.26f), new(half.X * 1.2f, top - 0.12f), new(half.X * 0.9f, top), new(half.X * 0.62f, top), new(half.X * 0.6f, top - 0.3f)], 13, null, [-0.2f, 0.05f, 0.1f, 0.14f, 0.14f, -0.2f, -0.7f]);
                break;

            case ChimneyKind.Teapot:
                Teapot(site.In(new Vector3(0, top - 0.95f, 0)), half.X, style);
                site.Main.Slab(stone, new Vector3(0, (foot + top - 0.9f) * 0.5f, 0), new Vector3(half.X * 0.66f, (top - 0.9f - foot) * 0.5f, half.X * 0.66f), 0.04f, null, 0.02f, 3);
                break;

            case ChimneyKind.Pipe:
                Brush iron = new(Coating.Plain, colors.Iron);
                site.Main.Rod(iron, [new(0, foot, 0), new(0, top - 0.3f, 0), new(0.02f, top - 0.1f, 0)], _ => half.X, 8);
                site.Main.Turned(iron.Lit(0.1f), new Vector3(0, top - 0.1f, 0), [new(half.X * 2.2f, 0.06f), new(half.X * 0.4f, 0.24f), new(0, 0.26f)], 9);
                break;

            case ChimneyKind.Stack:
                float shoulder = house.Eaves - 0.3f;
                site.Main.Slab(stone, new Vector3(0, (foot + shoulder) * 0.5f, 0), new Vector3(half.X, (shoulder - foot) * 0.5f, half.Y), 0.05f, null, 0.03f, 5);
                site.Main.Turned(stone.Lit(0.12f), new Vector3(0, shoulder, 0), [new(half.Y * 1.3f, 0), new(half.X * 1.05f, 0.42f)], 4, new Basis(Vector3.Up, MathF.PI * 0.25f));
                site.Main.Slab(stone, new Vector3(0, (shoulder + top) * 0.5f, 0), new Vector3(half.X * 0.72f, (top - shoulder) * 0.5f, half.X * 0.72f), 0.04f, null, 0.025f, 6);
                Rim(half.X * 0.72f, half.X * 0.72f);
                Pots(1);
                break;

            default:
                site.Main.Slab(stone, new Vector3(0, (foot + top) * 0.5f, 0), new Vector3(half.X, (top - foot) * 0.5f, half.Y), 0.045f, null, 0.025f, random.Next(999));
                Rim(half.X, half.Y);
                Pots(chimney.Kind == ChimneyKind.Row ? 4 : half.X > 0.5f ? 3 : 1 + random.Next(2));
                break;
        }

        return site.Main.Frame.Origin + (site.Main.Frame.Basis * new Vector3(0, top + 0.35f, 0));

        void Rim(float wide, float deep)
        {
            site.Main.Slab(stone.Lit(0.08f), new Vector3(0, top - 0.42f, 0), new Vector3(wide + 0.045f, 0.05f, deep + 0.045f), 0.025f, null, 0.012f, random.Next(999));
            site.Main.Slab(stone.Lit(0.1f), new Vector3(0, top, 0), new Vector3(wide + 0.09f, 0.075f, deep + 0.09f), 0.03f, null, 0.015f, random.Next(999));
        }

        void Pots(int count)
        {
            for (int pot = 0; pot < count; pot++)
            {
                float aside = count == 1 ? 0 : ((pot / (float)(count - 1)) - 0.5f) * half.X * 1.35f;
                float tall = 0.8f + (random.NextSingle() * 0.5f);
                site.Main.Turned(clay.Varied(random), new Vector3(aside, top + 0.06f, 0), [new(0.13f, 0), new(0.105f, 0.2f * tall), new(0.1f, 0.3f * tall), new(0.14f, 0.33f * tall), new(0.135f, 0.4f * tall), new(0.09f, 0.41f * tall), new(0.08f, 0.3f * tall)], 8);
            }
        }
    }

    /// <summary>Gives a roof that was a boat its keel and its rudder.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What it is like.</param>
    public void Keel(Site here, Building house, HouseStyle style)
    {
        Brush wood = style.Beam;
        Vector3[] line = [.. Enumerable.Range(0, 25).Select(step => ((step / 12f) - 1) * house.Reach.X * 0.995f).Select(x => new Vector3(x, house.RoofAt(x, 0) + 0.05f, 0))];

        for (int part = 0; part + 1 < line.Length; part++)
        {
            here.Main.Beam(wood, line[part], line[part + 1], 0.13f, 0.24f, Vector3.Up, part, 0.02f);
        }

        // Two strakes run along each side.
        foreach (int side in new[] { -1, 1 })
        {
            foreach (float share in new[] { 0.52f, 0.86f })
            {
                float reach = house.Reach.X * (share > 0.7f ? 0.66f : 0.8f);
                float z = side * house.Reach.Y * share;
                here.Main.Rod(wood, [.. Enumerable.Range(0, 9).Select(step => ((step / 4f) - 1) * reach).Select(x => new Vector3(x, house.RoofAt(x, z) + 0.06f, z))], _ => 0.055f, 6);
            }
        }

        // The rudder still hangs at the stern.
        float stern = house.Reach.X - 0.1f;
        here.Main.Sheet(wood with { Coating = Coating.Boards }, 3, 4, (u, v) => new Vector3(stern + 0.1f + (u * (0.62f - (v * 0.16f))), house.Foot + 0.12f + (v * 1.35f), 0), Vector3.Back, null, null, true);
        here.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(stern + 0.08f, house.Foot, 0), new(stern + 0.08f, house.Foot + 1.6f, 0)], _ => 0.04f, 6);
    }

    // The chimney of somebody who only ever thinks of one thing.
    private void Teapot(Site site, float size, HouseStyle style)
    {
        Brush glaze = new(Coating.Plain, new Color(0.47f, 0.62f, 0.6f), 0, 0.04f);
        site.Main.Turned(glaze, Vector3.Zero, [new(size * 0.62f, -0.06f), new(size * 0.7f, 0), new(size * 1.12f, 0.24f), new(size * 1.16f, 0.4f), new(size * 0.86f, 0.62f), new(size * 0.6f, 0.68f)], 14, null, [-0.2f, -0.12f, 0, 0.06f, 0.14f, 0.16f]);
        site.Main.Turned(glaze.Lit(0.06f), new Vector3(0, 0.67f, 0), [new(size * 0.68f, 0), new(size * 0.6f, 0.08f), new(size * 0.2f, 0.2f), new(0.07f, 0.23f), new(0.1f, 0.3f), new(0, 0.35f)], 12);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.92f, 0.86f, 0.72f)), new Vector3(0, 0.31f, 0), [new(size * 1.165f, 0), new(size * 1.175f, 0.07f)], 14);
        site.Main.Rod(glaze, [new(size * 0.95f, 0.22f, 0), new(size * 1.45f, 0.34f, 0), new(size * 1.62f, 0.62f, 0), new(size * 1.86f, 0.74f, 0)], share => 0.13f - (share * 0.06f), 8);
        site.Main.Rod(style.Beam, [new(-size * 0.95f, 0.54f, 0), new(-size * 1.6f, 0.58f, 0), new(-size * 1.66f, 0.24f, 0), new(-size * 1.05f, 0.14f, 0)], _ => 0.05f, 6);
    }

    private void Room(Site site, Building house, Building part, Wing wing, HouseStyle style, Random random)
    {
        shell.Raise(site, part, style, random, null, true, [], IsSeen);
        shell.Lay(site, part, style, random, false);

        if (!wing.HasWindows)
        {
            return;
        }

        bool isBay = wing.Kind == WingKind.Bay;

        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? wing.Half.X : wing.Half.Y;

            if (!IsSeen(side) || (wing.Kind == WingKind.Dormer && side != 0))
            {
                continue;
            }

            Site wall = shell.Stand(site, part, side);

            if (isBay)
            {
                int panes = Math.Max((int)(half / 0.42f), 1);
                float wide = (half * 2) - 0.2f;

                for (int pane = 0; pane < panes; pane++)
                {
                    float x = (((pane + 0.5f) / panes) - 0.5f) * wide;
                    glazier.Window(wall, new Vector3(x, wing.Tall * 0.58f, 0.02f), new Vector2((wide / panes) - 0.17f, wing.Tall * 0.56f), style, random, false, false, true);
                }

                continue;
            }

            Vector2 size = wing.Kind == WingKind.Dormer ? new Vector2(MathF.Min((half * 2) - 0.44f, 0.8f), MathF.Min(wing.Tall - 0.3f, 0.86f)) : new Vector2(0.68f, MathF.Min(0.8f, wing.Tall * 0.36f));
            float high = wing.Kind == WingKind.Dormer ? wing.Tall * 0.54f : wing.Tall * 0.6f;

            for (int index = 0; index < Math.Max((int)(half / 1.1f), 1) && size.X < (half * 2) - 0.3f; index++)
            {
                int count = Math.Max((int)(half / 1.1f), 1);
                float x = (((index + 0.5f) / count) - 0.5f) * half * 2;
                Vector3 seen = Seen(side, x, 0.2f);

                if (MathF.Abs(seen.X) > house.Half.X || MathF.Abs(seen.Z) > house.Half.Y || wing.Bottom > house.Eaves - 0.2f)
                {
                    glazier.Window(wall, new Vector3(x, high, 0.02f), size, style, random, false, false, random.NextSingle() < 0.6f);
                }
            }
        }

        if (wing.Kind == WingKind.Bay && wing.Bottom > 0)
        {
            // It rests on brackets.
            foreach (int end in new[] { -1, 1 })
            {
                site.Main.Beam(style.Beam, new Vector3(end * (wing.Half.X - 0.15f), -0.5f, -wing.Half.Y + 0.05f), new Vector3(end * (wing.Half.X - 0.15f), 0, wing.Half.Y - 0.1f), 0.12f, 0.12f, Vector3.Right, 7, 0.02f);
            }

            site.Main.Slab(style.Beam, new Vector3(0, -0.04f, 0), new Vector3(wing.Half.X + 0.05f, 0.06f, wing.Half.Y + 0.05f), 0.02f);
        }

        Vector3 Seen(int side, float x, float forth)
            => new Basis(Vector3.Up, wing.Quarter * MathF.PI * 0.5f) * part.Upon(side, x, 0, forth) + new Vector3(wing.Middle.X, 0, wing.Middle.Y);

        // A wall that lies within the house is not built.
        bool IsSeen(int side)
            => wing.Bottom > house.Eaves + house.Pitch || new[] { -0.9f, 0, 0.9f }.Any(share =>
            {
                Vector3 seen = Seen(side, share * (side % 2 == 0 ? wing.Half.X : wing.Half.Y), 0.05f);
                bool isWithin = MathF.Abs(seen.X) < house.Half.X && MathF.Abs(seen.Z) < house.Half.Y;
                return !isWithin || wing.Bottom + wing.Tall + wing.Pitch > house.RoofAt(seen.X, seen.Z) + 0.1f;
            });
    }

    private void Tower(Site site, Building part, Wing wing, HouseStyle style, Random random)
    {
        float radius = wing.Half.X;
        float foot = part.IsRaised ? 0 : part.IsOnStilts ? -0.3f : -2.2f;
        site.Main.Turned(style.Wall, Vector3.Zero, [new(radius * 1.02f, 0.5f), new(radius, wing.Tall * 0.5f), new(radius, wing.Tall - 0.25f), new(radius * 1.07f, wing.Tall)], 14, null, [-0.18f, 0.05f, -0.04f, -0.3f]);
        site.Main.Turned(style.Plinth, Vector3.Zero, [new(radius * 1.08f, foot), new(radius * 1.05f, 0.6f), new(radius * 1.01f, 0.64f)], 14, null, [-0.4f, 0, 0.1f]);
        shell.Lay(site, part, style, random, false);
        site.Main.Turned(style.Beam, new Vector3(0, part.Foot + part.Form.Rise - 0.1f, 0), [new(0.07f, 0), new(0.05f, 0.2f), new(0.1f, 0.3f), new(0.05f, 0.4f), new(0.02f, 0.7f), new(0, 0.74f)], 8);

        // Its windows climb with the steps inside.
        for (int index = 0; (index * 1.15f) + 1.3f < wing.Tall - 0.4f; index++)
        {
            float turn = -0.7f + (index * 0.85f);
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            glazier.Window(site.In(new Transform3D(new Basis(Vector3.Up, turn), way * (radius + 0.005f))), new Vector3(0, 1.3f + (index * 1.15f), 0), new Vector2(0.42f, 0.66f), style, random, false, false, index % 2 == 0);
        }
    }

    private void Porch(Site site, Building house, Building part, Wing wing, HouseStyle style, Random random)
    {
        Brush wood = style.Beam;
        float top = wing.Tall;

        foreach (Vector2 post in house.Posts(wing))
        {
            site.Main.Beam(wood.Varied(random, 0.06f), new Vector3(post.X, 0, post.Y), new Vector3(post.X, top, post.Y), 0.14f, 0.14f, outward, random.Next(999), 0.025f);

            foreach (int side in new[] { -1, 1 })
            {
                if (MathF.Abs(post.X + (side * 0.45f)) < wing.Half.X)
                {
                    site.Main.Beam(wood.Varied(random, 0.06f), new Vector3(post.X + (side * 0.05f), top - 0.5f, post.Y), new Vector3(post.X + (side * 0.45f), top - 0.05f, post.Y), 0.09f, 0.08f, outward, random.Next(999), 0.016f);
                }
            }
        }

        foreach (int z in new[] { -1, 1 })
        {
            site.Main.Beam(wood, new Vector3(-wing.Half.X, top - 0.02f, z * (wing.Half.Y - 0.09f)), new Vector3(wing.Half.X, top - 0.02f, z * (wing.Half.Y - 0.09f)), 0.15f, 0.15f, outward, random.Next(999), 0.02f);
        }

        foreach (int x in new[] { -1, 1 })
        {
            site.Main.Beam(wood, new Vector3(x * (wing.Half.X - 0.09f), top, -wing.Half.Y), new Vector3(x * (wing.Half.X - 0.09f), top, wing.Half.Y), 0.13f, 0.13f, Vector3.Right, random.Next(999), 0.02f);
        }

        shell.Lay(site, part, style, random, false);

        if (wing.Kind != WingKind.Porch || house.IsOnStilts)
        {
            return;
        }

        int boards = Math.Max((int)(wing.Half.X * 2 / 0.32f), 2);

        for (int board = 0; board < boards; board++)
        {
            float x = (((board + 0.5f) / boards * 2) - 1) * wing.Half.X;
            site.Main.Slab(new Brush(Coating.Wood, colors.Walk).Varied(random, 0.12f), new Vector3(x, -0.03f, 0), new Vector3((wing.Half.X / boards) - 0.006f, 0.03f, wing.Half.Y), 0.01f, null, 0.004f, random.Next(999), Hidden.Below);
        }

        site.Main.Slab(new Brush(Coating.Rubble, colors.Rubbles[1], 0, -0.2f), new Vector3(0, -0.66f, 0), new Vector3(wing.Half.X - 0.06f, 0.6f, wing.Half.Y - 0.06f), 0.03f);
    }

    private void Balcony(Site site, Wing wing, HouseStyle style, Random random)
    {
        Brush wood = style.Beam;
        site.Main.Slab(new Brush(Coating.Boards, colors.Walk), new Vector3(0, -0.05f, 0), new Vector3(wing.Half.X, 0.05f, wing.Half.Y), 0.014f);

        for (float x = -wing.Half.X + 0.15f; x < wing.Half.X; x += MathF.Max((wing.Half.X * 2) - 0.3f, 0.1f) / MathF.Max(MathF.Round(wing.Half.X / 0.7f), 1))
        {
            site.Main.Beam(wood, new Vector3(x, -0.15f, -wing.Half.Y), new Vector3(x, -0.15f, wing.Half.Y), 0.12f, 0.12f, Vector3.Up, random.Next(999), 0.02f);
            site.Main.Beam(wood, new Vector3(x, -0.85f, -wing.Half.Y + 0.04f), new Vector3(x, -0.2f, wing.Half.Y - 0.12f), 0.1f, 0.1f, Vector3.Right, random.Next(999), 0.02f);
        }

        whittler.Rail(site, new Vector3(-wing.Half.X + 0.05f, 0, wing.Half.Y - 0.05f), new Vector3(wing.Half.X - 0.05f, 0, wing.Half.Y - 0.05f), 0.9f, wood, random);

        foreach (int side in new[] { -1, 1 })
        {
            whittler.Rail(site, new Vector3(side * (wing.Half.X - 0.05f), 0, -wing.Half.Y), new Vector3(side * (wing.Half.X - 0.05f), 0, wing.Half.Y - 0.05f), 0.9f, wood, random);
        }
    }

    private void Kiln(Site site, Wing wing, HouseStyle style, Random random)
    {
        float radius = wing.Half.X;
        float tall = wing.Tall;
        Brush brick = new(Coating.Slates, wing.Tint ?? new Color(0.7f, 0.47f, 0.38f));
        Profile outline = new((-2.2f, radius), (0.6f, radius), (tall * 0.34f, radius * 0.98f), (tall * 0.5f, radius * 0.86f), (tall * 0.66f, radius * 0.62f), (tall * 0.82f, radius * 0.44f), (tall * 0.97f, radius * 0.4f));
        float Up(float v)
            => Mathf.Lerp(-2.2f, tall * 0.97f, v);

        // Soot has run down from its mouth.
        site.Main.Sheet(brick, 20, 14, (u, v) => new Vector3(MathF.Sin(u * MathF.Tau) * outline[Up(v)], Up(v), MathF.Cos(u * MathF.Tau) * outline[Up(v)]), Vector3.Up, (u, v) => new Vector2(u * 9.5f, -Up(v) * 3), (u, v) => (0.1f * MathF.Sin((u * 40) + (v * 5))) - (Up(v) < 0.5f ? 0.2f : 0) - (0.45f * MathF.Pow(v, 6)));
        site.Main.Turned(brick with { Coating = Coating.Stone }, new Vector3(0, tall * 0.95f, 0), [new(radius * 0.41f, 0), new(radius * 0.48f, 0.05f), new(radius * 0.48f, tall * 0.05f), new(radius * 0.3f, tall * 0.05f), new(radius * 0.3f, -0.4f)], 16, null, [-0.4f, -0.2f, -0.1f, -0.6f, -0.9f]);

        foreach (float share in new[] { 0.16f, 0.36f, 0.55f })
        {
            float around = radius * (share < 0.4f ? 1.005f : 0.79f);
            site.Main.Turned(new Brush(Coating.Plain, colors.Iron), new Vector3(0, tall * share, 0), [new(around, -0.035f), new(around, 0.035f)], 16);
        }

        // Its door is bricked up for each firing. The glow shows around it.
        Site mouth = site.In(new Vector3(0, 0, radius));
        mouth.Main.Slab(new Brush(Coating.Stone, colors.Stone).Varied(random), new Vector3(0, 0.62f, 0.03f), new Vector3(0.5f, 0.68f, 0.12f), 0.05f);
        mouth.Main.Slab(new Brush(Coating.Plain, new Color(0.24f, 0.16f, 0.15f), 0, -0.4f), new Vector3(0, 0.55f, 0.1f), new Vector3(0.34f, 0.52f, 0.06f), 0.02f);
        mouth.Main.Slab(new Brush(Coating.Plain, new Color(0.95f, 0.52f, 0.24f), 3.6f), new Vector3(0, 0.2f, 0.13f), new Vector3(0.26f, 0.12f, 0.04f), 0.02f);
        mouth.Main.Slab(style.Beam, new Vector3(0, 1.34f, 0.06f), new Vector3(0.62f, 0.09f, 0.14f), 0.025f);
    }

    private void Glasshouse(Site site, Building part, HouseStyle style, Random random)
    {
        Brush wood = new(Coating.Wood, new Color(0.86f, 0.84f, 0.74f));
        Brush glass = new(Coating.Panes, new Color(0.7f, 0.76f, 0.72f), 0.35f, 0.06f);

        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? part.Half.X : part.Half.Y;
            Site wall = shell.Stand(site, part, side);
            float top = part.Foot - 0.05f;
            float Crown(float x)
                => part.RoofAt(part.Upon(side, x, 0).X, part.Upon(side, x, 0).Z) - 0.05f;

            wall.Main.Slab(new Brush(Coating.Rubble, colors.Rubbles[1]), new Vector3(0, -0.55f, -0.08f), new Vector3(half, 1, 0.1f), 0.03f, null, 0.01f, side);
            wall.Main.Sheet(glass, 4, 1, (u, v) => new Vector3(((u * 2) - 1) * half, Mathf.Lerp(0.45f, Crown(((u * 2) - 1) * half), v), 0), outward, (u, v) => new Vector2(u * half * 2 / 1.1f, 1 - (v * 1.3f)));
            int bars = Math.Max((int)(half * 2 / 0.55f), 2);

            for (int bar = 0; bar <= bars; bar++)
            {
                float x = ((bar / (float)bars * 2) - 1) * (half - 0.03f);
                wall.Main.Beam(wood, new Vector3(x, 0.42f, 0.01f), new Vector3(x, Crown(x), 0.01f), bar == 0 || bar == bars ? 0.09f : 0.045f, 0.05f, outward, bar, 0.008f, Hidden.Back);
            }

            wall.Main.Slab(wood, new Vector3(0, 0.45f, 0.02f), new Vector3(half + 0.03f, 0.04f, 0.06f), 0.012f);
            wall.Main.Slab(wood, new Vector3(0, MathF.Max(top, 1.2f) * 0.72f, 0.012f), new Vector3(half, 0.022f, 0.022f), 0.008f);
        }

        foreach (RoofFace face in part.Form.Faces())
        {
            Vector3[] corners = [.. face.Corners.Select(corner => new Vector3(corner.X, part.Foot + face.At(corner), corner.Y))];

            for (int corner = 0; corner < corners.Length; corner++)
            {
                site.Main.Beam(wood, corners[corner], corners[(corner + 1) % corners.Length], 0.07f, 0.06f, face.Away, corner, 0.012f);

                if (corner > 0 && corner + 1 < corners.Length)
                {
                    site.Main.Plate(glass.Lit(0.12f), corners[0], corners[corner], corners[corner + 1], corners[corner + 1], face.Away, new Rect2(0, 0, 3, 2));
                }
            }

            Vector2 along = corners.Length > 3 ? face.Corners[1] - face.Corners[0] : Vector2.Zero;
            Vector2 up = corners.Length > 3 ? face.Corners[3] - face.Corners[0] : Vector2.Zero;

            for (float share = 0.2f; share < 0.9f && corners.Length > 3; share += 0.2f)
            {
                Vector2 from = face.Corners[0] + (along * share);
                site.Main.Beam(wood, new Vector3(from.X, part.Foot + face.At(from), from.Y), new Vector3((from + up).X, part.Foot + face.At(from + up), (from + up).Y), 0.04f, 0.04f, face.Away, 3, 0.008f);
            }
        }

        // What is grown in it presses against the panes.
        for (int plant = 0; plant < 7; plant++)
        {
            Vector3 foot = new((random.NextSingle() - 0.5f) * 1.5f * part.Half.X, 0.4f, (random.NextSingle() - 0.5f) * 1.7f * part.Half.Y);
            whittler.Bush(site, foot, 0.34f + (random.NextSingle() * 0.16f), new Color(0.46f, 0.6f, 0.32f), plant % 3 == 0 ? new Color(0.84f, 0.52f, 0.42f) : null, random);
        }
    }

    private void Belfry(Site site, Building part, Wing wing, HouseStyle style, Random random)
    {
        float half = wing.Half.X;
        site.Main.Slab(style.Wall.Lit(-0.05f), new Vector3(0, 0.05f, 0), new Vector3(half, 0.4f, half), 0.03f);
        site.Main.Slab(style.Beam, new Vector3(0, 0.46f, 0), new Vector3(half + 0.06f, 0.05f, half + 0.06f), 0.02f);

        foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
        {
            site.Main.Beam(style.Beam, new Vector3(x * (half - 0.06f), 0.45f, z * (half - 0.06f)), new Vector3(x * (half - 0.06f), wing.Tall, z * (half - 0.06f)), 0.1f, 0.1f, outward, random.Next(999), 0.016f);
        }

        site.Main.Slab(style.Beam, new Vector3(0, wing.Tall, 0), new Vector3(half, 0.05f, half), 0.02f);
        whittler.Bell(site.In(new Vector3(0, wing.Tall - 0.06f, 0)), half * 0.62f, colors.Brass);
        shell.Lay(site, part, style, random, false);
        site.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(0, part.Foot + part.Form.Rise - 0.1f, 0), new(0, part.Foot + part.Form.Rise + 0.45f, 0)], _ => 0.022f, 5);
        site.Main.Rod(new Brush(Coating.Plain, new Color(0.77f, 0.66f, 0.47f), -0.02f), [new(0.05f, 0.7f, half - 0.02f), new(0.05f, -0.2f, half + 0.05f), new(0.02f, -1.4f, half + 0.1f)], _ => 0.014f, 4);
    }
}
