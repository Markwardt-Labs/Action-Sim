namespace Markwardt.LingeringSky;

/// <summary>Builds the rooms one can walk into: floors, panels, paper, moldings, ceilings, windows with their curtains, lamps, and what hangs on the walls. What stands in them are fixtures.</summary>
/// <param name="walls">Knows how a wall is cut up around its openings.</param>
/// <param name="trinkets">Knows what else hangs on walls.</param>
internal sealed class Roomwright(Housewright walls, TrinketBook trinkets)
{
    private readonly PlaceColors colors = new();
    private readonly Glazier glazier = new();
    private readonly RoomPlan plans = new();
    private readonly HangingBook hangings = new();
    private readonly Weave weave = new(41);
    private readonly float knee = 0.98f;

    /// <summary>Builds the room of a house.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="door">Where the door is.</param>
    public void Build(Site here, Building house, HouseStyle style, Random random, float door)
    {
        Interior room = house.Interior ?? throw new InvalidOperationException("There is no room to build.");

        // Nobody sees more than its walls from far away, and its shade is painted on.
        Site near = new(here.Fine, here.Fine, here.Soil);
        Vector2 half = house.Half - new Vector2(house.Thickness, house.Thickness);
        float top = house.Ceiling;
        List<(Transform3D Frame, Solid Solid)> things = [.. room.Things.Select(thing => plans.Put(house, thing)).SelectMany(fixture => fixture.Solids()).Select(solid => (Transform3D.Identity, solid))];
        Brush trim = new Brush(Coating.Wood, room.Trim).Varied(random, 0.04f);
        Floor(here, house, room, half, Shade);
        Ceiling(here, near, house, room, half, trim, random);

        for (int side = 0; side < 4; side++)
        {
            if (side == 0 && house.IsOpenFronted)
            {
                continue;
            }

            int own = side;
            float reach = side % 2 == 0 ? half.X : half.Y;
            Site wall = here.In(Stand(house, side));
            Site close = near.In(Stand(house, side));
            List<Rect2> gaps = [.. room.Windows.Where(window => window.Side == own).Select(window => new Rect2(window.X - (window.Wide * 0.5f), window.Y - (window.Tall * 0.5f), window.Wide, window.Tall))];

            if (side == 0)
            {
                gaps.Add(new Rect2(-door - house.Doorway, 0, house.Doorway * 2, house.Lintel));
                Reveal(wall, gaps[^1], trim, house.Thickness, true);
            }

            foreach (Rect2 part in walls.Around(new Rect2(-reach, 0, reach * 2, top), gaps))
            {
                Line(wall, close, room, part, at => Painted(own, at, reach));
            }

            Trim(close, house, room, gaps, reach, top, trim, at => Painted(own, at, reach));

            foreach (Opening window in room.Windows.Where(window => window.Side == own))
            {
                Window(wall, close, window, room, trim, house.Thickness, random);
            }

            foreach (Trinket trinket in room.Hangings.Where(trinket => trinket.Side == own))
            {
                Site place = close.In(new Vector3(trinket.X, trinket.Y, room.Lining == Lining.Boards ? 0.012f : 0.004f));
                Random chance = new((house.Seed * 131) + (int)(trinket.X * 17) + (int)trinket.Kind);

                if (!hangings.Build(place, trinket, chance))
                {
                    trinkets.Build(place, trinket, style, chance);
                }
            }
        }

        if (!house.IsOpenFronted)
        {
            Leaf(near.In(Stand(house, 0)), -door + house.Doorway, style, trim);
        }

        foreach (Vector2 lamp in room.Lamps)
        {
            Lamp(near.In(new Vector3(lamp.X, 0, lamp.Y)), top, house.LampAt, room.HasShades, random);
        }

        // How much light is painted on a place in the room, by how near its corners, its lamps and whatever stands in it are.
        float Shade(Vector3 at)
        {
            Vector3 world = house.Set(at.X, at.Y, at.Z);
            float dark = 0;

            foreach ((_, Solid solid) in things)
            {
                if (world.Y > solid.Top + 0.3f || world.Y < solid.Bottom - 0.4f)
                {
                    continue;
                }

                Vector2 local = solid.Local(world.X, world.Z);
                float away = solid.IsRound ? local.Length() - solid.Half.X : new Vector2(MathF.Max(MathF.Abs(local.X) - solid.Half.X, 0), MathF.Max(MathF.Abs(local.Y) - solid.Half.Y, 0)).Length();
                dark = MathF.Max(dark, 0.46f * MathF.Pow(Math.Clamp(1 - (away / 0.42f), 0, 1), 1.6f));
            }

            float lit = 0;

            foreach (Vector2 lamp in room.Lamps)
            {
                float away = new Vector3(at.X - lamp.X, (at.Y - house.LampAt) * 0.6f, at.Z - lamp.Y).Length();
                lit = MathF.Max(lit, 1 - (away / 3.4f));
            }

            return (0.24f * MathF.Max(lit, 0)) - dark;
        }

        float Painted(int side, Vector2 at, float reach)
        {
            float corner = Math.Clamp(1 - ((reach - MathF.Abs(at.X)) / 0.7f), 0, 1);
            float high = Math.Clamp((at.Y - top + 0.7f) / 0.7f, 0, 1);
            float low = Math.Clamp(1 - (at.Y / 0.5f), 0, 1);
            Vector3 place = house.Inner(side, at.X, at.Y, 0.02f);
            return Shade(place) - (0.3f * corner * corner) - (0.32f * high * high) - (0.16f * low) + (0.05f * weave.At(at.X * 1.3f, at.Y * 1.3f, 64, 64));
        }
    }

    // The frame of a wall seen from inside.
    private Transform3D Stand(Building house, int side)
        => new(new Basis(Vector3.Up, house.Turned(side)), house.Inner(side, 0, 0, 0));

    private void Floor(Site here, Building house, Interior room, Vector2 half, Func<Vector3, float> shade)
    {
        Vector2 reach = house.Half;
        Brush floor = room.IsFlagged ? new Brush(Coating.Plain, room.Floor.Darkened(0.42f)) : new Brush(Coating.Boards, room.Floor, 0, 0, true);
        int columns = Math.Max((int)(reach.X * 2 / 0.27f), 1);
        int rows = Math.Max((int)(reach.Y * 2 / 0.27f), 1);
        here.Main.Sheet(floor, columns, rows, Place, Vector3.Up, (u, v) => new Vector2(u * reach.X * 2, v * reach.Y * 2), (u, v) => Light(Place(u, v)));

        if (room.IsFlagged)
        {
            Flags(here, room.Floor, reach, Light);
        }

        Vector3 Place(float u, float v)
            => new(((u * 2) - 1) * reach.X, 0, ((v * 2) - 1) * reach.Y);

        float Light(Vector3 at)
        {
            float edge = MathF.Min(half.X - MathF.Abs(at.X), at.Z > 0 && house.IsOpenFronted ? 1 : half.Y - MathF.Abs(at.Z));
            return shade(at) - (0.36f * MathF.Pow(Math.Clamp(1 - (edge / 0.55f), 0, 1), 1.5f)) + (0.07f * weave.At(at.X * 0.8f, at.Z * 0.8f, 64, 64));
        }
    }

    // Stones of many sizes lie in rows, a little apart, and each of them has a color of its own.
    private void Flags(Site here, Color tint, Vector2 reach, Func<Vector3, float> light)
    {
        Random random = new(67);
        int rows = (int)MathF.Round(reach.Y * 2 / 0.62f);
        float deep = reach.Y * 2 / rows;

        for (int row = 0; row < rows; row++)
        {
            float z = (row * deep) - reach.Y;

            for (float x = -reach.X; x < reach.X - 0.01f;)
            {
                float wide = 0.45f + (random.NextSingle() * 0.55f);
                wide = reach.X - x - wide < 0.4f ? reach.X - x : wide;
                (float left, float tone, float warm) = (x, (random.NextSingle() - 0.5f) * 0.2f, random.NextSingle());
                Vector2 shift = new(random.NextSingle() * 3, random.NextSingle() * 3);
                here.Main.Sheet(new Brush(Coating.Stone, tint.Lerp(new Color(0.7f, 0.68f, 0.68f), warm * 0.4f)), 3, 2, (u, v) => new Vector3(left + 0.012f + ((wide - 0.024f) * u), 0.006f, z + 0.012f + ((deep - 0.024f) * v)), Vector3.Up, (u, v) => shift + new Vector2(u * wide, v * deep), (u, v) => light(new Vector3(left + (wide * u), 0, z + (deep * v))) + tone);
                x += wide;
            }
        }
    }

    private void Ceiling(Site here, Site near, Building house, Interior room, Vector2 half, Brush trim, Random random)
    {
        float top = house.Ceiling;
        here.Main.Sheet(new Brush(Coating.Boards, room.Ceiling), 12, 7, Place, Vector3.Down, null, (u, v) =>
        {
            Vector3 at = Place(u, v);
            float lit = room.Lamps.Max(lamp => 1 - (new Vector2(at.X - lamp.X, at.Z - lamp.Y).Length() / 2.6f));
            float edge = MathF.Min(half.X - MathF.Abs(at.X), half.Y - MathF.Abs(at.Z));
            return 0.04f + (0.26f * MathF.Max(lit, 0)) - (0.4f * MathF.Pow(Math.Clamp(1 - (edge / 0.8f), 0, 1), 1.4f));
        });
        int beams = Math.Max((int)(half.X * 2 / 1.25f), 2);

        for (int beam = 0; beam < beams; beam++)
        {
            float x = (((beam + 0.5f) / beams * 2) - 1) * half.X;
            here.Main.Beam(trim.Varied(random, 0.06f), new Vector3(x, top - 0.07f, -half.Y), new Vector3(x, top - 0.07f, half.Y), 0.13f, 0.16f, Vector3.Down, random.Next(999), 0.02f);

            // Where a beam meets a wall, a bracket holds it.
            foreach (int end in new[] { -1, 1 })
            {
                if (end > 0 && house.IsOpenFronted)
                {
                    continue;
                }

                near.Main.Beam(trim.Lit(-0.06f), new Vector3(x, top - 0.34f, end * (half.Y - 0.02f)), new Vector3(x, top - 0.15f, end * (half.Y - 0.2f)), 0.08f, 0.06f, Vector3.Down, 2, 0.012f);
            }
        }

        Vector3 Place(float u, float v)
            => new(((u * 2) - 1) * house.Half.X, top, ((v * 2) - 1) * house.Half.Y);
    }

    // A part of a wall: panels up to the knee, and paper, limewash or boards above.
    private void Line(Site wall, Site close, Interior room, Rect2 part, Func<Vector2, float> light)
    {
        if (part.Size.X < 0.02f || part.Size.Y < 0.02f)
        {
            return;
        }

        float border = room.Panel is null ? 0 : knee;
        Brush lining = room.Lining == Lining.Boards ? new Brush(Coating.Boards, room.Wall) : new Brush(room.Lining == Lining.Paper ? Coating.Plain : Coating.Plaster, room.Wall);

        if (part.End.Y > border + 0.01f)
        {
            float low = MathF.Max(part.Position.Y, border);
            Spread(wall, lining, new Rect2(part.Position.X, low, part.Size.X, part.End.Y - low), 0, light);
        }

        if (room.Panel is { } paint && part.Position.Y < border)
        {
            Rect2 lower = new(part.Position, new Vector2(part.Size.X, MathF.Min(part.End.Y, border) - part.Position.Y));
            Spread(wall, new Brush(Coating.Wood, paint), lower, 0, at => light(at) - 0.05f);
            Panels(close, new Brush(Coating.Wood, paint), lower, light);
        }

        if (room.Lining == Lining.Paper)
        {
            // Every other stripe is a shade deeper, with a thin line at its side.
            float wide = 0.15f;
            float low = MathF.Max(part.Position.Y, border);

            for (int stripe = (int)MathF.Floor(part.Position.X / (wide * 2)); (stripe * wide * 2) < part.End.X && part.End.Y - low > 0.05f; stripe++)
            {
                float left = MathF.Max(stripe * wide * 2, part.Position.X);
                float right = MathF.Min((stripe * wide * 2) + wide, part.End.X);

                if (right - left > 0.01f)
                {
                    Strip(room.Wall.Darkened(0.1f).Lerp(room.Trim, 0.05f), left, right, 0.002f);
                    Strip(room.Wall.Lerp(room.Trim, 0.34f), right - MathF.Min(0.012f, right - left), right, 0.003f);
                }
            }

            void Strip(Color tint, float left, float right, float forth)
                => close.Main.Sheet(new Brush(Coating.Plain, tint), 1, 5, (u, v) => new Vector3(Mathf.Lerp(left, right, u), Mathf.Lerp(low, part.End.Y, v), forth), Vector3.Back, null, (u, v) => light(new Vector2(Mathf.Lerp(left, right, u), Mathf.Lerp(low, part.End.Y, v))));
        }
    }

    private void Spread(Site wall, Brush brush, Rect2 part, float forth, Func<Vector2, float> light)
    {
        int columns = Math.Max((int)(part.Size.X / 0.34f), 1);
        int rows = Math.Max((int)(part.Size.Y / 0.34f), 1);
        wall.Main.Sheet(brush, columns, rows, (u, v) => new Vector3(part.Position.X + (part.Size.X * u), part.Position.Y + (part.Size.Y * v), forth), Vector3.Back, (u, v) => new Vector2(part.Position.X + (part.Size.X * u), -part.Position.Y - (part.Size.Y * v)), (u, v) => light(part.Position + (part.Size * new Vector2(u, v))));
    }

    private void Panels(Site close, Brush brush, Rect2 part, Func<Vector2, float> light)
    {
        int count = Math.Max((int)MathF.Round(part.Size.X / 0.52f), 1);
        float wide = part.Size.X / count;

        if (part.Position.Y > 0.05f || part.Size.Y < 0.6f || wide < 0.24f)
        {
            return;
        }

        for (int panel = 0; panel < count; panel++)
        {
            Vector2 middle = new(part.Position.X + ((panel + 0.5f) * wide), 0.55f);
            float lit = light(middle);
            close.Main.Slab(brush.Lit(lit + 0.08f), new Vector3(middle.X, middle.Y, 0.008f), new Vector3((wide * 0.5f) - 0.055f, 0.31f, 0.012f), 0.012f, hidden: Hidden.Back);
            close.Main.Slab(brush.Lit(lit - 0.02f), new Vector3(middle.X, middle.Y, 0.012f), new Vector3((wide * 0.5f) - 0.095f, 0.265f, 0.014f), 0.01f, hidden: Hidden.Back);
        }
    }

    // Skirting, the rail over the panels, one to hang pictures from, and a molding below the ceiling. None of them crosses an opening.
    private void Trim(Site close, Building house, Interior room, List<Rect2> gaps, float reach, float top, Brush trim, Func<Vector2, float> light)
    {
        Rail(0.075f, 0.075f, 0.022f, 0);
        Rail(0.16f, 0.012f, 0.028f, 0.1f);

        if (room.Panel is not null)
        {
            Rail(knee, 0.034f, 0.026f, 0.06f);
            Rail(knee + 0.04f, 0.012f, 0.042f, 0.14f);
        }

        if (room.Lining != Lining.Boards)
        {
            Rail(top - 0.06f, 0.06f, 0.04f, 0.1f);
            Rail(top - 0.15f, 0.022f, 0.022f, 0.14f);
        }

        void Rail(float at, float half, float deep, float lit)
        {
            float left = -reach;

            foreach (Rect2 gap in gaps.Where(gap => gap.Position.Y < at + half + 0.08f && gap.End.Y > at - half - 0.08f).OrderBy(gap => gap.Position.X))
            {
                Piece(left, gap.Position.X - 0.06f);
                left = gap.End.X + 0.06f;
            }

            Piece(left, reach);

            void Piece(float from, float to)
            {
                int parts = Math.Max((int)((to - from) / 1.1f), 1);

                for (int part = 0; part < parts && to - from > 0.05f; part++)
                {
                    float begin = Mathf.Lerp(from, to, part / (float)parts);
                    float end = Mathf.Lerp(from, to, (part + 1) / (float)parts);
                    close.Main.Slab(trim.Lit(lit + (light(new Vector2((begin + end) * 0.5f, at)) * 0.7f)), new Vector3((begin + end) * 0.5f, at, deep * 0.5f), new Vector3((end - begin) * 0.5f, half, deep * 0.5f), 0.006f, hidden: Hidden.Back);
                }
            }
        }
    }

    // The thickness of a wall, seen in an opening.
    private void Reveal(Site wall, Rect2 gap, Brush trim, float thick, bool isDoor)
    {
        Brush wood = trim.Lit(-0.05f);
        (float left, float right, float low, float high) = (gap.Position.X, gap.End.X, gap.Position.Y, gap.End.Y);
        wall.Main.Plate(wood, new Vector3(left, high, 0), new Vector3(left, high, -thick), new Vector3(left, low, -thick), new Vector3(left, low, 0), Vector3.Right);
        wall.Main.Plate(wood, new Vector3(right, high, 0), new Vector3(right, high, -thick), new Vector3(right, low, -thick), new Vector3(right, low, 0), Vector3.Left);
        wall.Main.Plate(wood.Lit(-0.2f), new Vector3(left, high, 0), new Vector3(right, high, 0), new Vector3(right, high, -thick), new Vector3(left, high, -thick), Vector3.Down);

        if (!isDoor)
        {
            wall.Main.Plate(wood.Lit(0.15f), new Vector3(left, low, -thick), new Vector3(right, low, -thick), new Vector3(right, low, 0), new Vector3(left, low, 0), Vector3.Up);
        }

        foreach (int side in new[] { -1, 1 })
        {
            wall.Main.Slab(trim, new Vector3(((left + right) * 0.5f) + (side * (((right - left) * 0.5f) + 0.045f)), (low + high) * 0.5f, 0.016f), new Vector3(0.05f, ((high - low) * 0.5f) + (isDoor ? 0 : 0.02f), 0.018f), 0.01f, hidden: Hidden.Back);
        }

        wall.Main.Slab(trim.Lit(0.08f), new Vector3((left + right) * 0.5f, high + 0.05f, 0.02f), new Vector3(((right - left) * 0.5f) + 0.12f, 0.055f, 0.024f), 0.012f, hidden: Hidden.Back);
    }

    private void Window(Site wall, Site close, Opening window, Interior room, Brush trim, float thick, Random random)
    {
        Rect2 gap = new(window.X - (window.Wide * 0.5f), window.Y - (window.Tall * 0.5f), window.Wide, window.Tall);
        Reveal(wall, gap, trim, thick, false);
        Site here = close.In(new Vector3(window.X, window.Y, 0));
        (float x, float y) = (window.Wide * 0.5f, window.Tall * 0.5f);
        float glass = -thick * 0.62f;
        wall.Main.Slab(trim.Lit(0.15f), new Vector3(window.X, gap.Position.Y - 0.025f, 0.03f), new Vector3(x + 0.13f, 0.026f, 0.055f), 0.014f);

        if (!window.IsBare)
        {
            wall.Main.Plate(new Brush(Coating.Plain, Colors.White, 2.5f), new Vector3(gap.Position.X, gap.End.Y, glass), new Vector3(gap.End.X, gap.End.Y, glass), new Vector3(gap.End.X, gap.Position.Y, glass), new Vector3(gap.Position.X, gap.Position.Y, glass), Vector3.Back, new Rect2(0, 0, 1, 1));
        }

        int panes = Math.Max((int)MathF.Round(window.Wide / 0.5f), 2);

        for (int bar = 0; bar <= panes; bar++)
        {
            bool isEdge = bar == 0 || bar == panes;
            wall.Main.Slab(trim.Lit(0.1f), new Vector3(Mathf.Lerp(gap.Position.X + 0.02f, gap.End.X - 0.02f, bar / (float)panes), window.Y, glass + 0.02f), new Vector3(isEdge ? 0.03f : 0.013f, y, 0.02f), 0);
        }

        foreach (float share in new[] { -0.97f, 0.22f, 0.97f })
        {
            wall.Main.Slab(trim.Lit(0.1f), new Vector3(window.X, window.Y + (share * y), glass + 0.022f), new Vector3(x, MathF.Abs(share) > 0.5f ? 0.03f : 0.013f, 0.02f), 0);
        }

        if (room.Curtain is { } cloth)
        {
            Curtains(here, new Vector2(x, y), cloth);
        }

        if (window.Wide < 1.2f && !window.IsSet)
        {
            // Something always ends up on a sill.
            Whittler whittler = new();
            float at = (random.NextSingle() < 0.5f ? -1 : 1) * x * 0.45f;

            if (random.Next(3) == 0)
            {
                here.Main.Turned(new Brush(Coating.Plain, new Color(0.78f, 0.48f, 0.35f)), new Vector3(at, -y, -0.03f), [new(0.045f, 0), new(0.06f, 0.09f), new(0.055f, 0.1f), new(0, 0.095f)], 10);
                whittler.Bush(here, new Vector3(at, -y + 0.09f, -0.03f), 0.09f, new Color(0.46f, 0.57f, 0.32f), new Color(0.86f, 0.5f, 0.42f), random);
            }
            else
            {
                whittler.Jug(here, new Vector3(at, -y, -0.03f), 0.15f + (random.NextSingle() * 0.05f), whittler.Dyes[random.Next(7)].Lightened(0.1f), random.Next(4));
            }
        }
    }

    // They are tied back at their middle, below a rod, and the draft from the window moves them a little.
    private void Curtains(Site here, Vector2 half, Color cloth)
    {
        Brush brass = new(Coating.Plain, colors.Brass, 0, 0.06f);
        float rod = half.Y + 0.15f;
        float reach = half.X + 0.17f;
        here.Main.Rod(brass, [new(-reach, rod, 0.085f), new(reach, rod, 0.085f)], _ => 0.012f, 7);

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Lump(brass, new Vector3(side * (reach + 0.015f), rod, 0.085f), Vector3.One * 0.026f, 0, 1, 8);
            here.Main.Rod(brass, [new(side * (reach - 0.05f), rod, 0), new(side * (reach - 0.05f), rod, 0.085f)], _ => 0.008f, 5);
            float wide = MathF.Min(half.X * 0.72f, 0.42f);
            float tall = (half.Y * 2) + 0.24f;
            here.Main.Sheet(new Brush(Coating.Canvas, cloth), 12, 9, (u, v) =>
            {
                float tied = 1 - (0.62f * MathF.Exp(-MathF.Pow((v - 0.6f) / 0.2f, 2))) - (v > 0.6f ? 0.18f : 0);
                return new Vector3(side * (reach - 0.02f - (u * wide * tied)), rod - (v * tall), 0.075f + (0.022f * MathF.Sin(u * 24) * tied));
            }, Vector3.Back, null, (u, v) => (0.16f * MathF.Sin(u * 24)) - (0.12f * MathF.Exp(-MathF.Pow((v - 0.6f) / 0.08f, 2))), true, null, (u, v) => -0.0005f - (0.008f * v * u));
            here.Main.Rod(brass, [new(side * (reach + 0.01f), rod - (tall * 0.6f), 0.03f), new(side * (reach - (wide * 0.2f)), rod - (tall * 0.62f), 0.115f), new(side * (reach - (wide * 0.44f)), rod - (tall * 0.59f), 0.06f)], _ => 0.009f, 5);
        }

        here.Main.Sheet(new Brush(Coating.Canvas, cloth, 0, 0.06f), 20, 2, (u, v) => new Vector3(((u * 2) - 1) * (reach - 0.03f), rod + 0.01f - (v * (0.15f + (0.03f * MathF.Sin(u * 38)))), 0.105f + (0.014f * MathF.Sin(u * 38))), Vector3.Back, null, (u, v) => (0.12f * MathF.Sin(u * 38)) - (0.08f * v), true);
    }

    // The leaf of the door is folded back against the wall beside it.
    private void Leaf(Site close, float hinge, HouseStyle style, Brush trim)
    {
        Site leaf = close.In(new Transform3D(new Basis(Vector3.Up, -0.05f), new Vector3(hinge + 0.03f, 0, 0.055f)));
        Brush wood = new(Coating.Boards, style.Door);
        Brush iron = new(Coating.Plain, colors.Iron);
        leaf.Main.Slab(wood, new Vector3(0.7f, 1.11f, 0), new Vector3(0.7f, 1.1f, 0.028f), 0.012f);

        foreach (float high in new[] { 0.32f, 1.1f, 1.9f })
        {
            leaf.Main.Slab(wood.Lit(0.12f), new Vector3(0.7f, high, 0.034f), new Vector3(0.66f, 0.07f, 0.014f), 0.01f, hidden: Hidden.Back);
        }

        leaf.Main.Beam(wood.Lit(0.06f), new Vector3(0.1f, 0.4f, 0.034f), new Vector3(1.3f, 1.03f, 0.034f), 0.12f, 0.02f, Vector3.Back, 2);
        leaf.Main.Turned(new Brush(Coating.Plain, colors.Brass, 0, 0.1f), new Vector3(1.3f, 1.02f, 0.045f), [new(0.03f, 0), new(0.014f, 0.012f), new(0.014f, 0.04f), new(0.032f, 0.055f), new(0.028f, 0.075f), new(0, 0.085f)], 11, new Basis(Vector3.Right, MathF.PI * 0.5f));

        foreach (float high in new[] { 0.32f, 1.9f })
        {
            leaf.Main.Slab(iron, new Vector3(0.2f, high, 0.052f), new Vector3(0.21f, 0.024f, 0.006f), 0);
            close.Main.Rod(trim, [new(hinge + 0.01f, high - 0.07f, 0.05f), new(hinge + 0.01f, high + 0.07f, 0.05f)], _ => 0.017f, 7);
        }
    }

    private void Lamp(Site site, float top, float low, bool hasShade, Random random)
    {
        Brush iron = new(Coating.Plain, colors.Iron);

        if (!hasShade)
        {
            site.Main.Rod(iron, [new(0, low + 0.42f, 0), new(0, top, 0)], _ => 0.01f, 5, false);
            glazier.Lantern(site.In(new Vector3(0, low, 0), random.NextSingle()), 1.05f);
            return;
        }

        // A shade of enamel with a rim of brass, a glass below it, and the ring it is let down by.
        site.Main.Turned(new Brush(Coating.Plain, colors.Brass, 0, 0.05f), new Vector3(0, top, 0), [new(0, -0.05f), new(0.06f, -0.03f), new(0.07f, 0)], 12);
        site.Main.Rod(iron, [new(0, low + 0.3f, 0), new(0, top, 0)], _ => 0.009f, 5, false);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.34f, 0.5f, 0.45f), 0, 0.08f), new Vector3(0, low, 0), [new(0.27f, 0.08f), new(0.25f, 0.13f), new(0.12f, 0.22f), new(0.05f, 0.26f), new(0.04f, 0.32f), new(0, 0.33f)], 20);
        site.Main.Turned(new Brush(Coating.Plain, new Color(1, 0.93f, 0.78f), 0.6f, 0.12f), new Vector3(0, low, 0), [new(0.045f, 0.24f), new(0.12f, 0.205f), new(0.262f, 0.082f)], 20);
        site.Fine.Turned(new Brush(Coating.Plain, colors.Brass, 0, 0.1f), new Vector3(0, low, 0), [new(0.262f, 0.07f), new(0.276f, 0.07f), new(0.276f, 0.09f), new(0.268f, 0.095f)], 20);
        site.Main.Lump(new Brush(Coating.Plain, new Color(1, 0.9f, 0.68f), 1.25f, 0.2f), new Vector3(0, low + 0.09f, 0), new Vector3(0.075f, 0.09f, 0.075f), 0, 1, 14);
        site.Fine.Turned(iron, new Vector3(0, low, 0), [new(0, -0.02f), new(0.025f, 0), new(0.03f, 0.02f)], 9);
    }
}
