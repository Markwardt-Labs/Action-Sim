namespace Markwardt.ActionSim;

/// <summary>Builds the houses: walls of stone, plaster and boards with their beams, and rooms where one can walk in.</summary>
internal sealed class Housewright
{
    private readonly PlaceColors colors = new();
    private readonly Roofer roofer = new();
    private readonly Glazier glazier = new();
    private readonly Gardener gardener;
    private readonly Weave weave = new(23);
    private readonly Vector3 outward = Vector3.Back;
    private readonly bool isAdrift;
    private readonly Homewright homes;

    /// <summary>Sets up shop in a place.</summary>
    /// <param name="plan">The place.</param>
    public Housewright(ScenePlan plan)
    {
        gardener = new Gardener(plan);
        isAdrift = plan.Id == SceneId.LongRise;
        homes = new Homewright(this, gardener);
    }

    /// <summary>Builds a house.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="house">The house.</param>
    /// <param name="ground">How high the ground is at a place, as X and Z.</param>
    /// <param name="doors">Where its door is built when it can vanish, or null when it is as solid as every other.</param>
    /// <returns>The mouth of its chimney, in the frame of the scene, or null when it has none.</returns>
    public Vector3? Build(Site site, Building house, Func<Vector2, float> ground, Site? doors = null)
    {
        if (house.Home is { } home)
        {
            return homes.Build(site, house, home, ground, doors);
        }

        Random random = new(house.Seed * 4391);
        HouseStyle style = StyleOf(house, random);
        Transform3D stand = new(new Basis(Vector3.Up, house.Yaw + (house.Front < 0 ? MathF.PI : 0)) * Basis.FromEuler(new Vector3(house.Lean.X, 0, house.Lean.Y)), house.Place);
        Site here = site.In(stand);
        float door = house.Door * house.Front;
        float below = house.IsDistant ? 0.4f : Math.Clamp(house.Place.Y - ground(new Vector2(house.Doorstep(0.5f).X, house.Doorstep(0.5f).Z)), 0.05f, 1);

        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? house.Half.X : house.Half.Y;
            Basis turn = new(Vector3.Up, side * MathF.PI * 0.5f);
            Site wall = here.In(new Transform3D(turn, turn * new Vector3(0, 0, side % 2 == 0 ? house.Half.Y : house.Half.X)));
            Raise(wall, house, style, random, side, half, door);
            Furnish(wall, house, style, random, side, half, door);
        }

        roofer.Lay(here, house, style, random);

        if (house.IsHollow)
        {
            Inside(here, house, style, random, door);
            glazier.Steps(here.In(new Vector3(house.IsOpenFronted ? 0 : door, 0, house.Half.Y)), house.IsOnStilts ? 0.02f : below, random);
        }
        else
        {
            Site place = doors ?? site;
            glazier.Door(place.In(stand).In(new Vector3(door, 0, house.Half.Y)), 0, house.IsOnStilts ? 0.02f : below, style, random, house.Use != HouseUse.Shed && random.NextSingle() < 0.5f);
        }

        if (house.IsOnStilts)
        {
            Stilts(here, house, random);
        }
        else if (isAdrift)
        {
            Root(here, house, style, random);
        }

        if (house.Annex is { } annex)
        {
            Lean(here, house, style, random, new Rect2(house.Front < 0 ? -annex.End : annex.Position, annex.Size));
        }

        if (house.Use is HouseUse.Shed or HouseUse.WashHouse or HouseUse.GoodsShed or HouseUse.Boathouse)
        {
            return null;
        }

        float end = (random.NextSingle() < 0.5f ? -1 : 1) * (house.Half.X - 0.75f);

        if (random.NextSingle() < 0.22f)
        {
            roofer.Vane(here, new Vector3(-end * 0.8f, house.Eaves + house.Pitch, 0), random);
        }

        return roofer.Chimney(here, house, end, random);
    }

    private HouseStyle StyleOf(Building house, Random random)
    {
        (Coating coating, Color tint) = colors.Roofs[house.Roof % colors.Roofs.Count];
        Color paint = colors.Paints[random.Next(colors.Paints.Count)];
        Brush rubble = new Brush(Coating.Rubble, colors.Rubbles[random.Next(colors.Rubbles.Count)]).Varied(random, 0.06f);
        Brush plaster = new Brush(Coating.Plaster, colors.Plasters[random.Next(colors.Plasters.Count)]).Varied(random, 0.05f);
        Brush boards = new Brush(Coating.Boards, colors.Boards[random.Next(colors.Boards.Count)], 0, 0, true).Varied(random, 0.06f);
        bool isPlastered = random.NextSingle() < 0.45f;
        return new HouseStyle
        {
            Wall = house.Walls switch { WallKind.Boards => boards, WallKind.Timber => plaster, _ => isPlastered ? plaster : rubble },
            Plinth = house.Walls == WallKind.Boards ? boards : rubble,
            Beam = new Brush(Coating.Wood, house.Walls == WallKind.Boards ? boards.Tint.Lerp(new Color(0.85f, 0.78f, 0.66f), 0.5f) : colors.Beam).Varied(random, 0.08f),
            Roof = new Brush(coating, tint).Varied(random, 0.07f),
            Shutter = paint,
            Door = random.NextSingle() < 0.5f ? paint : colors.Paints[random.Next(colors.Paints.Count)],
            IsFramed = house.Walls == WallKind.Timber,
            IsLapped = house.Walls == WallKind.Boards,
            HasQuoins = house.Walls == WallKind.Stone
        };
    }

    // One of the four walls, up to the slope of the roof, with a gap where one can walk in.
    private void Raise(Site wall, Building house, HouseStyle style, Random random, int side, float half, float door)
    {
        float foot = house.IsOnStilts || house.IsDistant || isAdrift ? -0.3f : -2.2f;
        bool isGable = side % 2 == 1;
        float top = house.Eaves + (isGable ? 0.1f : 0.16f);
        List<Rect2> gaps = [];

        if (house.IsHollow && side == 0)
        {
            if (house.IsOpenFronted)
            {
                gaps.Add(new Rect2(-half + 0.24f, 0, (half * 2) - 0.48f, house.Eaves - 0.45f));
            }
            else
            {
                gaps.Add(new Rect2(door - house.Doorway, 0, house.Doorway * 2, house.Lintel));
                glazier.Frame(wall.In(new Vector3(door, 0, 0)), house.Doorway, house.Lintel, style, random);
            }

            if (house.Use == HouseUse.WaitingRoom)
            {
                gaps.Add(new Rect2(4.9f, 0.9f, 2.1f, 1.5f));
            }
        }

        foreach (Rect2 part in Around(new Rect2(-half, foot, half * 2, top - foot), gaps))
        {
            Cover(wall, style, part, house, half);
        }

        if (isGable)
        {
            Gable(wall, house, style, random, half);
        }

        Corners(wall, house, style, random, half, top, foot);

        if (style.IsFramed)
        {
            Timber(wall, house, style, random, half, side == 0, door, gaps);
        }
    }

    /// <summary>Finds what is left of a wall around its openings.</summary>
    /// <param name="whole">The wall.</param>
    /// <param name="gaps">The openings.</param>
    /// <returns>The parts.</returns>
    public IEnumerable<Rect2> Around(Rect2 whole, IReadOnlyList<Rect2> gaps)
    {
        float left = whole.Position.X;

        foreach (Rect2 gap in gaps.OrderBy(gap => gap.Position.X))
        {
            yield return new Rect2(left, whole.Position.Y, gap.Position.X - left, whole.Size.Y);
            yield return new Rect2(gap.Position.X, whole.Position.Y, gap.Size.X, gap.Position.Y - whole.Position.Y);
            yield return new Rect2(gap.Position.X, gap.End.Y, gap.Size.X, whole.End.Y - gap.End.Y);
            left = gap.End.X;
        }

        yield return new Rect2(left, whole.Position.Y, whole.End.X - left, whole.Size.Y);
    }

    /// <summary>Covers a part of a wall with whatever it is made of.</summary>
    /// <param name="wall">The frame of the wall.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="part">The part.</param>
    /// <param name="house">The house.</param>
    /// <param name="half">Half the width of the wall.</param>
    public void Cover(Site wall, HouseStyle style, Rect2 part, Building house, float half)
    {
        if (part.Size.X < 0.02f || part.Size.Y < 0.02f)
        {
            return;
        }

        if (style.IsLapped)
        {
            Lap(wall, style.Wall, part, house);
            return;
        }

        // Rough stone goes up to the knee under plaster, and all the way up without it.
        float knee = house.IsRaised ? -100 : style.Wall.Coating == Coating.Plaster ? 0.55f + (0.1f * (house.Seed % 3)) : 100;

        if (part.Position.Y < knee)
        {
            float high = MathF.Min(part.End.Y, knee + 0.05f);
            Bulge(wall, style.Plinth, new Rect2(part.Position, new Vector2(part.Size.X, high - part.Position.Y)), house, half, knee < 50 ? 0.055f : 0, knee < 50 ? Vector2.One : style.Grain);
        }

        if (part.End.Y > knee)
        {
            float from = MathF.Max(part.Position.Y, knee);
            Bulge(wall, style.Wall, new Rect2(part.Position.X, from, part.Size.X, part.End.Y - from), house, half, 0, style.Grain);
        }
    }

    private void Bulge(Site wall, Brush brush, Rect2 part, Building house, float half, float forth, Vector2 grain)
    {
        int columns = Math.Max((int)(part.Size.X / 0.9f), 1);
        int rows = Math.Max((int)(part.Size.Y / 0.7f), 1);
        float seed = house.Seed * 7.3f;
        wall.Main.Sheet(brush, columns, rows, (u, v) =>
        {
            Vector2 at = part.Position + (part.Size * new Vector2(u, v));
            float edge = MathF.Min(1, (half - MathF.Abs(at.X)) * 2.5f);
            return new Vector3(at.X, at.Y, forth + (edge * 0.028f * weave.At((at.X * 0.9f) + seed, at.Y * 0.9f, 64, 64)));
        }, outward, (u, v) => new Vector2(part.Position.X + (part.Size.X * u) + seed, -(part.Position.Y + (part.Size.Y * v))) * grain, (u, v) => Weathered(part.Position + (part.Size * new Vector2(u, v)), house, half));

        if (forth > 0)
        {
            wall.Main.Plate(brush.Lit(0.12f), new Vector3(part.Position.X, part.End.Y, 0), new Vector3(part.End.X, part.End.Y, 0), new Vector3(part.End.X, part.End.Y, forth + 0.01f), new Vector3(part.Position.X, part.End.Y, forth + 0.01f), Vector3.Up);
        }
    }

    /// <summary>Tells how much light is painted on a wall: less under the eaves, near the ground and toward the corners, and in long streaks where rain runs.</summary>
    /// <param name="at">The place on the wall.</param>
    /// <param name="house">The house.</param>
    /// <param name="half">Half the width of the wall.</param>
    /// <returns>The light.</returns>
    public float Weathered(Vector2 at, Building house, float half)
    {
        float under = MathF.Max(1 - ((house.Eaves - at.Y) / 0.8f), 0);
        float low = MathF.Max(1 - ((at.Y + 0.2f) / 0.75f), 0);
        float streak = weave.At((at.X * 1.7f) + (house.Seed * 3), at.Y * 0.35f, 64, 64);
        return 0.06f - (0.34f * Math.Clamp(under, 0, 1)) - (0.26f * Math.Clamp(low, 0, 1)) + (0.09f * streak) + (0.05f * (at.X / half));
    }

    // Boards that lap over each other from the ground up. Each leans out a little at its lower edge.
    private void Lap(Site wall, Brush brush, Rect2 part, Building house)
    {
        float high = 0.23f;
        int first = (int)MathF.Floor(part.Position.Y / high);
        int last = (int)MathF.Ceiling(part.End.Y / high);

        for (int row = first; row < last; row++)
        {
            float low = MathF.Max(row * high, part.Position.Y);
            float top = MathF.Min((row + 1) * high, part.End.Y);
            Random random = new((house.Seed * 97) + (row * 13));
            Brush board = brush.Varied(random, 0.13f);
            float skew = (random.NextSingle() - 0.5f) * 0.016f;
            float light = Weathered(new Vector2(part.GetCenter().X, low), house, house.Half.X);
            Vector3 left = new(part.Position.X, low + skew, 0.034f);
            Vector3 right = new(part.End.X, low - skew, 0.034f);
            wall.Main.Plate(board.Lit(light), new Vector3(part.Position.X, top + 0.01f, 0.006f), new Vector3(part.End.X, top + 0.01f, 0.006f), right, left, outward, new Rect2((part.Position.X / 2.4f) + (row * 0.37f), row * 0.25f, part.Size.X / 2.4f, 0.25f));
            wall.Main.Plate(board.Lit(light - 0.4f), left, right, right - new Vector3(0, 0, 0.034f), left - new Vector3(0, 0, 0.034f), Vector3.Down);
        }
    }

    /// <summary>Holds the corners of a wall with dressed stones or posts.</summary>
    /// <param name="wall">The frame of the wall.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="half">Half the width of the wall.</param>
    /// <param name="top">How high they go.</param>
    /// <param name="foot">Where they begin.</param>
    public void Corners(Site wall, Building house, HouseStyle style, Random random, float half, float top, float foot)
    {
        if (style.HasQuoins)
        {
            float high = 0.34f;
            int number = 0;

            for (float at = foot < -1 ? -0.7f : foot; at < top - 0.1f; at += high)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    float wide = (number + (side > 0 ? 1 : 0)) % 2 == 0 ? 0.25f : 0.15f;
                    wall.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, Weathered(new Vector2(0, at), house, half)).Varied(random, 0.12f), new Vector3(side * (half - wide + 0.045f), at + (high * 0.5f), 0), new Vector3(wide, (high * 0.5f) - 0.009f, 0.05f), 0.02f, null, 0.008f, random.Next(999), hidden: Hidden.Back);
                }

                number++;
            }
        }
        else
        {
            foreach (int side in new[] { -1, 1 })
            {
                wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(side * (half - 0.055f), MathF.Max(foot, -0.3f), 0.012f), new Vector3(side * (half - 0.05f), top, 0.012f), 0.2f, 0.09f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);
            }
        }
    }

    /// <summary>Puts up the frame of a wall whose plaster only fills the spaces between its beams.</summary>
    /// <param name="wall">The frame of the wall.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="half">Half the width of the wall.</param>
    /// <param name="isFront">Whether the door is in it.</param>
    /// <param name="door">Where the door is.</param>
    /// <param name="gaps">The openings in it.</param>
    public void Timber(Site wall, Building house, HouseStyle style, Random random, float half, bool isFront, float door, List<Rect2> gaps)
    {
        for (int floor = 0; floor < house.Floors; floor++)
        {
            float low = (floor * house.Storey) + (floor == 0 && !house.IsRaised ? 0.66f : 0.12f);
            float high = ((floor + 1) * house.Storey) - 0.06f;
            Rail(low, 0.16f, floor == 0);
            Rail(high, 0.2f, false);

            foreach (int side in new[] { -1, 1 })
            {
                // A brace leans into each corner, bent the way the tree grew.
                Vector3 foot = new(side * (half - 0.16f - (random.NextSingle() * 0.1f)), high - 0.1f, 0.014f);
                Vector3 bend = new(side * (half - 0.5f), Mathf.Lerp(low, high, 0.45f), 0.014f);
                Vector3 end = new(side * (half - 0.98f), low + 0.06f, 0.014f);

                if ((!isFront || MathF.Abs(end.X - door) > 1.15f || floor > 0) && !gaps.Any(gap => gap.End.X > MathF.Min(foot.X, end.X) - 0.1f && gap.Position.X < MathF.Max(foot.X, end.X) + 0.1f))
                {
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), foot, bend, 0.15f, 0.07f, outward, random.Next(999), 0.016f, hidden: Hidden.Back);
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), bend, end, 0.15f, 0.07f, outward, random.Next(999), 0.016f, hidden: Hidden.Back);
                }
            }

            int posts = Math.Max((int)(half * 2 / 1.7f), 1);

            for (int post = 1; post < posts; post++)
            {
                float x = (((post / (float)posts) * 2) - 1) * half * 0.84f;

                if ((floor > 0 || !isFront || MathF.Abs(x - door) > 0.95f) && !gaps.Any(gap => x > gap.Position.X - 0.1f && x < gap.End.X + 0.1f))
                {
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(x + ((random.NextSingle() - 0.5f) * 0.06f), low, 0.01f), new Vector3(x, high, 0.01f), 0.14f, 0.07f, outward, random.Next(999), 0.016f, hidden: Hidden.Back);
                }
            }
        }

        // The ends of the floor beams look out below the upper floor.
        for (float x = -half + 0.35f; house.Floors > 1 && x < half - 0.2f; x += 0.7f)
        {
            wall.Fine.Slab(style.Beam.Lit(0.05f), new Vector3(x, house.Storey + 0.02f, 0.09f), new Vector3(0.065f, 0.07f, 0.08f), 0.016f, null, 0.006f, random.Next(999), hidden: Hidden.Back);
        }

        void Rail(float at, float wide, bool isLow)
        {
            float left = -half;

            foreach (Rect2 gap in gaps.Where(gap => gap.Position.Y < at + 0.1f && gap.End.Y > at - 0.1f).OrderBy(gap => gap.Position.X))
            {
                Piece(left, gap.Position.X);
                left = gap.End.X;
            }

            if (isLow && isFront && gaps.Count == 0)
            {
                Piece(left, door - 0.6f);
                left = door + 0.6f;
            }

            Piece(left, half);

            void Piece(float from, float to)
            {
                if (to - from > 0.1f)
                {
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(from, at + ((random.NextSingle() - 0.5f) * 0.03f), 0.016f), new Vector3(to, at + ((random.NextSingle() - 0.5f) * 0.03f), 0.016f), wide, 0.08f, outward, random.Next(999), 0.016f, hidden: Hidden.Back);
                }
            }
        }
    }

    private void Gable(Site wall, Building house, HouseStyle style, Random random, float half)
    {
        float deep = house.Half.Y + house.Overhang;
        float rise = house.Pitch + 0.25f;
        float ridge = house.Eaves - 0.15f + rise;
        float seed = house.Seed * 3.1f;
        bool isBoarded = style.IsLapped || (house.Seed % 3 == 0);
        Brush brush = isBoarded && !style.IsLapped ? new Brush(Coating.Boards, colors.Boards[house.Seed % colors.Boards.Count]) : style.Wall;

        if (style.IsLapped)
        {
            for (float at = house.Eaves + 0.05f; at < ridge - 0.2f; at += 0.23f)
            {
                float reach = MathF.Min(half, (ridge - at - 0.02f) / rise * deep);
                float next = MathF.Min(half, (ridge - at - 0.25f) / rise * deep);
                Brush board = brush.Varied(random, 0.13f).Lit(-0.12f);
                float forth = 0.034f;
                wall.Main.Plate(board, new Vector3(-MathF.Max(next, 0.02f), at + 0.24f, 0.006f), new Vector3(MathF.Max(next, 0.02f), at + 0.24f, 0.006f), new Vector3(reach, at, forth), new Vector3(-reach, at, forth), outward, new Rect2(at, at * 1.09f, reach * 0.83f, 0.25f));
                wall.Main.Plate(board.Lit(-0.35f), new Vector3(-reach, at, forth), new Vector3(reach, at, forth), new Vector3(reach, at, 0), new Vector3(-reach, at, 0), Vector3.Down);
            }

            wall.Main.Sheet(brush.Lit(-0.3f), 2, 1, Triangle, outward);
        }
        else
        {
            wall.Main.Sheet(brush, 8, 2, Triangle, outward, (u, v) =>
            {
                Vector3 at = Triangle(u, v);
                return new Vector2(at.X + seed, -at.Y);
            }, (u, v) => -0.04f - (0.2f * v));
        }

        if (house.Pitch > 1.9f)
        {
            float high = house.Eaves + (house.Pitch * 0.36f);
            glazier.Window(wall, new Vector3((random.NextSingle() - 0.5f) * 0.3f, high, 0.02f), new Vector2(0.56f, 0.62f), style, random, false, false, random.NextSingle() < 0.5f);
        }

        if (style.IsFramed || isBoarded)
        {
            wall.Main.Beam(style.Beam, new Vector3(-half, house.Eaves + 0.06f, 0.03f), new Vector3(half, house.Eaves + 0.06f, 0.03f), 0.2f, 0.12f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);
        }

        Vector3 Triangle(float u, float v)
        {
            float x = ((u * 2) - 1) * half;
            float top = ridge - (MathF.Abs(x) / deep * rise) - 0.05f;
            return new Vector3(x, Mathf.Lerp(house.Eaves + 0.05f, top, v), 0);
        }
    }

    // Windows, shutters, signs, lamps and what grows on the walls.
    private void Furnish(Site wall, Building house, HouseStyle style, Random random, int side, float half, float door)
    {
        bool isFront = side == 0;

        if (house.IsOpenFronted && isFront)
        {
            Posts(wall, house, style, random, half);
            return;
        }

        if (house.Use == HouseUse.Shed)
        {
            return;
        }

        bool isShop = house.Use is HouseUse.Bakery or HouseUse.TeaRoom or HouseUse.Post or HouseUse.Chandlery;

        for (int floor = 0; floor < house.Floors; floor++)
        {
            float high = (floor * house.Storey) + 1.55f;
            int count = Math.Clamp((int)((half * 2) - 1.2f) / 2, 1, 3);

            for (int index = 0; index < count; index++)
            {
                float at = count == 1 ? 0 : ((index / (float)(count - 1)) - 0.5f) * ((half * 2) - 2.5f);

                // The annex takes up one corner, and the door its place.
                bool isTaken = (floor == 0 && isFront && MathF.Abs(at - door) < 1.45f) || (floor == 0 && IsBehindAnnex(house, side, at)) || (house.Use == HouseUse.WaitingRoom && isFront && at > 3);

                if (isTaken && floor == 0 && isFront && count > 1 && MathF.Abs(at - door) < 1.45f)
                {
                    float moved = door + (at >= door ? 1.75f : -1.75f);
                    isTaken = MathF.Abs(moved) > half - 0.75f || index == 1 || IsBehindAnnex(house, side, moved);
                    at = moved;
                }

                if (isTaken || (side == 2 && random.NextSingle() < 0.3f))
                {
                    continue;
                }

                bool isWide = isShop && isFront && floor == 0;
                Vector2 size = isWide ? new Vector2(1.25f, 1.15f) : new Vector2(0.78f + (random.NextSingle() * 0.12f), 0.98f + (random.NextSingle() * 0.12f));
                glazier.Window(wall, new Vector3(at + ((random.NextSingle() - 0.5f) * 0.12f), high, 0.03f), size, style, random, !isWide && random.NextSingle() < 0.75f, random.NextSingle() < (isFront ? 0.6f : 0.25f), random.NextSingle() < 0.68f);
            }
        }

        if (style.Wall.Coating == Coating.Plaster && random.NextSingle() < 0.4f)
        {
            // Mostly it is a lower corner where the wash comes off, or the wall below the eaves.
            bool isLow = random.NextSingle() < 0.65f;
            float at = (random.NextSingle() < 0.5f ? -1 : 1) * half * (0.35f + (random.NextSingle() * 0.4f));
            Bare(wall, style, new Vector3(at, isLow ? 0.85f + (random.NextSingle() * 0.3f) : house.Eaves - 0.7f, 0), 0.24f + (random.NextSingle() * 0.24f), random);
        }

        if (isFront)
        {
            Trade(wall, house, style, random, half, door);
        }

        if (!house.IsOnStilts && !house.IsDistant && side == 1 + (house.Seed % 2 * 2) && house.Seed % 5 < 2 && house.Use != HouseUse.Bakery)
        {
            gardener.Ivy(wall, new Vector3((random.NextSingle() - 0.5f) * half, -0.3f, 0), new Vector2(half * 1.5f, house.Eaves + (house.Pitch * 0.5f)), random);
        }
    }

    // A place where the wash has come off and the stones below it show, with a ragged rim around it.
    private void Bare(Site wall, HouseStyle style, Vector3 middle, float size, Random random)
    {
        int count = 15;
        float[] reaches = [.. Enumerable.Range(0, count).Select(_ => size * (0.72f + (random.NextSingle() * 0.4f)))];
        Fan(style.Wall.Lit(0.2f), 1.12f, 0.031f);
        Fan(style.Wall.Lit(-0.5f), 1.03f, 0.033f);
        Fan(new Brush(Coating.Rubble, colors.Rubbles[random.Next(colors.Rubbles.Count)], 0, -0.06f), 0.97f, 0.035f);

        void Fan(Brush brush, float grown, float forth)
            => wall.Fine.Sheet(brush, count, 1, (u, v) =>
            {
                int corner = (int)MathF.Round(u * count) % count;
                (float sine, float cosine) = MathF.SinCos(corner * MathF.Tau / count);
                float reach = (reaches[corner] + (size * (grown - 1))) * v;
                return middle + new Vector3(cosine * reach * 1.35f, sine * reach, forth);
            }, outward, (u, v) =>
            {
                int corner = (int)MathF.Round(u * count) % count;
                (float sine, float cosine) = MathF.SinCos(corner * MathF.Tau / count);
                return new Vector2(middle.X + (cosine * reaches[corner] * v * 1.35f), -middle.Y - (sine * reaches[corner] * v));
            });
    }

    private bool IsBehindAnnex(Building house, int side, float at)
    {
        if (house.Annex is not { } annex)
        {
            return false;
        }

        // The annex, seen with the front of the house toward positive Z.
        Vector2 middle = annex.GetCenter() * house.Front;
        Vector2 reach = (annex.Size * 0.5f) + new Vector2(0.55f, 0.55f);
        Vector2 place = side switch
        {
            0 => new Vector2(at, house.Half.Y),
            1 => new Vector2(house.Half.X, -at),
            2 => new Vector2(-at, -house.Half.Y),
            _ => new Vector2(-house.Half.X, at)
        };
        return MathF.Abs(place.X - middle.X) < reach.X && MathF.Abs(place.Y - middle.Y) < reach.Y;
    }

    // What the house is for shows on its front.
    private void Trade(Site wall, Building house, HouseStyle style, Random random, float half, float door)
    {
        float aside = door + (door > 0 ? -1.05f : 1.05f);

        if (house.Number > 0)
        {
            glazier.Number(wall, new Vector3(aside, 1.72f, 0.04f), house.Number);
        }

        int emblem = house.Use switch
        {
            HouseUse.Bakery => 0,
            HouseUse.Post => 1,
            HouseUse.TeaRoom => 2,
            HouseUse.Chandlery => 3,
            HouseUse.Ferry => 4,
            HouseUse.NetLoft => 5,
            HouseUse.WaitingRoom => 7,
            HouseUse.GoodsShed => 8,
            HouseUse.Lodging => 14,
            _ => -1
        };

        if (emblem >= 0 && !house.IsOpenFronted)
        {
            glazier.Sign(wall, new Vector3(door + (door > 0.5f ? -1.5f : 1.5f), 2.55f, 0.02f), emblem, random);
        }

        if (house.IsHollow)
        {
            glazier.Lamp(wall, new Vector3(door - 1.12f, 1.95f, 0.02f));
        }

        if (house.Use is HouseUse.Bakery or HouseUse.TeaRoom)
        {
            Color stripes = house.Use == HouseUse.Bakery ? new Color(0.82f, 0.46f, 0.32f) : new Color(0.42f, 0.58f, 0.52f);
            float span = half - MathF.Abs(door) - 0.9f;
            float middle = door > 0 ? door - 0.85f - (span * 0.5f) : door + 0.85f + (span * 0.5f);
            glazier.Awning(wall, new Vector3(-middle, 2.5f, 0.02f), MathF.Max(span * 0.96f, 1.6f), 0.95f, stripes);
        }
    }

    /// <summary>Puts up the posts of a front that is open.</summary>
    /// <param name="wall">The frame of the wall.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="half">Half the width of the wall.</param>
    public void Posts(Site wall, Building house, HouseStyle style, Random random, float half)
    {
        float inner = house.Thickness * 0.5f;
        float top = house.Eaves - 0.3f;

        foreach (float share in new[] { -1f, -0.34f, 0.34f, 1f })
        {
            float x = share * (half - inner);
            wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(x, 0, -inner), new Vector3(x, top, -inner), 0.25f, 0.25f, outward, random.Next(999), 0.03f);
            wall.Main.Slab(new Brush(Coating.Stone, colors.Stone), new Vector3(x, 0.08f, -inner), new Vector3(0.19f, 0.1f, 0.19f), 0.03f, null, 0.01f, random.Next(999));

            foreach (int side in new[] { -1, 1 })
            {
                if (MathF.Abs(x + (side * 0.6f)) < half)
                {
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(x + (side * 0.1f), top - 0.75f, -inner), new Vector3(x + (side * 0.68f), top - 0.05f, -inner), 0.13f, 0.13f, outward, random.Next(999), 0.02f);
                }
            }
        }

        wall.Main.Beam(style.Beam, new Vector3(-half - 0.1f, top + 0.06f, -inner), new Vector3(half + 0.1f, top + 0.06f, -inner), 0.28f, 0.26f, outward, random.Next(999), 0.03f);

        if (house.Use == HouseUse.WashHouse)
        {
            glazier.Board(wall.In(new Vector3(0, top - 0.42f, 0.03f)), 6, 0.36f, random);
        }

        glazier.Lantern(wall.In(new Vector3(half * 0.34f * 1.9f, top - 0.6f, -0.4f)), 1);
    }

    /// <summary>Builds the room: floor boards, a ceiling on beams and plaster on the inner side of the walls.</summary>
    /// <param name="here">The frame of the house.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="door">Where the door is.</param>
    public void Inside(Site here, Building house, HouseStyle style, Random random, float door)
    {
        float thick = house.Thickness;
        (float x, float z) = (house.Half.X - thick, house.Half.Y - thick);
        float top = MathF.Min(house.Room, house.Eaves - 0.25f);
        bool isRough = house.Use is HouseUse.GoodsShed or HouseUse.Boathouse or HouseUse.WashHouse;
        Brush plaster = isRough ? new Brush(Coating.Boards, colors.Walk.Darkened(0.12f), 0, -0.1f) : new Brush(Coating.Plain, new Color(0.88f, 0.79f, 0.63f), 0, -0.06f);
        Brush floor = house.Use == HouseUse.WashHouse ? new Brush(Coating.Stone, colors.Stone.Darkened(0.12f)) : new Brush(Coating.Boards, new Color(0.62f, 0.46f, 0.34f), 0, 0, true);
        here.Main.Sheet(floor, 6, 4, (u, v) => new Vector3(((u * 2) - 1) * house.Half.X, 0, ((v * 2) - 1) * house.Half.Y), Vector3.Up, (u, v) => new Vector2(u * house.Half.X * 2, v * house.Half.Y * 2), (u, v) => -0.5f * MathF.Pow(MathF.Max(MathF.Abs((u * 2) - 1), MathF.Abs((v * 2) - 1)), 5));
        here.Main.Sheet(new Brush(Coating.Boards, colors.Beam.Lightened(0.12f), 0, -0.2f), 2, 2, (u, v) => new Vector3(((u * 2) - 1) * house.Half.X, top, ((v * 2) - 1) * house.Half.Y), Vector3.Down);

        for (float at = -x + 0.5f; at < x; at += 1.15f)
        {
            here.Main.Beam(style.Beam.Varied(random, 0.08f).Lit(-0.08f), new Vector3(at, top - 0.1f, -z), new Vector3(at, top - 0.1f, z), 0.16f, 0.2f, Vector3.Down, random.Next(999), 0.02f);
        }

        for (int side = 0; side < 4; side++)
        {
            float half = side % 2 == 0 ? x : z;
            Basis turn = new(Vector3.Up, side * MathF.PI * 0.5f);
            Site wall = here.In(new Transform3D(turn, turn * new Vector3(0, 0, side % 2 == 0 ? z : x)));
            List<Rect2> gaps = [];

            if (side == 0)
            {
                if (house.IsOpenFronted)
                {
                    continue;
                }

                gaps.Add(new Rect2(door - house.Doorway, 0, house.Doorway * 2, house.Lintel));
                Reveal(wall, gaps[0], style, thick, true);

                if (house.Use == HouseUse.WaitingRoom)
                {
                    gaps.Add(new Rect2(4.9f, 0.9f, 2.1f, 1.5f));
                    Reveal(wall, gaps[1], style, thick, false);
                }
            }

            foreach (Rect2 part in Around(new Rect2(-half, 0, half * 2, top), gaps))
            {
                if (part.Size.X > 0.02f && part.Size.Y > 0.02f)
                {
                    wall.Main.Sheet(plaster, Math.Max((int)(part.Size.X / 1.5f), 1), 2, (u, v) => new Vector3(part.Position.X + (part.Size.X * u), part.Position.Y + (part.Size.Y * v), 0), Vector3.Forward, null, (u, v) =>
                    {
                        float at = MathF.Abs(part.Position.X + (part.Size.X * u)) / half;
                        float high = (part.Position.Y + (part.Size.Y * v)) / top;
                        return (-0.4f * MathF.Pow(at, 6)) - (0.3f * MathF.Pow(high, 4)) - (0.2f * MathF.Pow(1 - high, 5));
                    });
                }
            }

            wall.Main.Slab(style.Beam.Lit(-0.1f), new Vector3(side == 0 ? (door - house.Doorway - half) * 0.5f : 0, 0.08f, -0.02f), new Vector3(side == 0 ? (door - house.Doorway + half) * 0.5f : half, 0.08f, 0.025f), 0.01f);

            if (side is 1 or 3 && !isRough)
            {
                Site turned = wall.In(new Transform3D(new Basis(Vector3.Up, MathF.PI), Vector3.Zero));
                glazier.Window(turned, new Vector3(0, 1.55f, 0.01f), new Vector2(0.8f, 1), style, random, false, false, true);
            }
        }

        // The door stands open inward.
        if (!house.IsOpenFronted)
        {
            Basis open = new(Vector3.Up, 1.75f);
            here.Main.Slab(new Brush(Coating.Boards, style.Door), new Vector3(door - house.Doorway + 0.03f, 1.1f, z - 0.02f) + (open * new Vector3(0.7f, 0, 0)), new Vector3(0.7f, 1.1f, 0.03f), 0.014f, open);
        }

        glazier.Lantern(here.In(new Vector3(-0.3f, top - 0.95f, 0.2f)), 1.1f);
        here.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(-0.3f, top - 0.46f, 0.2f), new(-0.3f, top, 0.2f)], _ => 0.012f, 4, false);
    }

    // The thickness of a wall, seen in an opening, and the glazing bars where it is a window.
    private void Reveal(Site wall, Rect2 gap, HouseStyle style, float thick, bool isDoor)
    {
        Brush wood = style.Beam.Lit(-0.05f);
        (float left, float right, float low, float high) = (gap.Position.X, gap.End.X, gap.Position.Y, gap.End.Y);
        wall.Main.Plate(wood, new Vector3(left, high, 0), new Vector3(left, high, thick), new Vector3(left, low, thick), new Vector3(left, low, 0), Vector3.Right);
        wall.Main.Plate(wood, new Vector3(right, high, 0), new Vector3(right, high, thick), new Vector3(right, low, thick), new Vector3(right, low, 0), Vector3.Left);
        wall.Main.Plate(wood.Lit(-0.2f), new Vector3(left, high, 0), new Vector3(right, high, 0), new Vector3(right, high, thick), new Vector3(left, high, thick), Vector3.Down);

        if (isDoor)
        {
            return;
        }

        wall.Main.Slab(wood.Lit(0.15f), new Vector3((left + right) * 0.5f, low - 0.03f, thick * 0.6f), new Vector3(((right - left) * 0.5f) + 0.12f, 0.045f, thick * 0.75f), 0.015f);

        for (int bar = 0; bar <= 3; bar++)
        {
            float x = Mathf.Lerp(left + 0.03f, right - 0.03f, bar / 3f);
            wall.Main.Slab(wood, new Vector3(x, (low + high) * 0.5f, thick * 0.6f), new Vector3(bar is 0 or 3 ? 0.05f : 0.02f, (high - low) * 0.5f, 0.03f), 0.01f);
        }

        foreach (float share in new[] { 0f, 1f })
        {
            wall.Main.Slab(wood, new Vector3((left + right) * 0.5f, Mathf.Lerp(low + 0.03f, high - 0.03f, share), thick * 0.6f), new Vector3((right - left) * 0.5f, 0.05f, 0.03f), 0.01f);
        }
    }

    /// <summary>Drives in the piles a house stands on.</summary>
    /// <param name="here">The frame of the house.</param>
    /// <param name="house">The house.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Stilts(Site here, Building house, Random random)
    {
        Brush pile = new(Coating.Bark, colors.Pile);
        float deep = house.IsDistant && house.Lean != Vector2.Zero ? 4.5f : house.Place.Y + 3;
        List<Vector3> feet = [];

        foreach (float x in new[] { -1f, 0, 1f })
        {
            foreach (int z in new[] { -1, 1 })
            {
                Vector3 top = new(x * (house.Half.X - 0.3f), -0.2f, z * (house.Half.Y - 0.3f));
                Vector3 foot = top + new Vector3((x * 0.22f) + ((random.NextSingle() - 0.5f) * 0.25f), -deep, (z * 0.22f) + ((random.NextSingle() - 0.5f) * 0.25f));
                here.Main.Rod(pile.Varied(random), [top, foot], share => 0.13f + (0.03f * share), 7, false, share => -0.35f + (0.3f * share));
                feet.Add(foot);
            }
        }

        for (int index = 0; index + 2 < feet.Count; index++)
        {
            Vector3 from = feet[index] + new Vector3(0, deep - 0.45f, 0);
            Vector3 to = feet[index + 2] + new Vector3(0, deep * 0.45f, 0);
            here.Main.Beam(new Brush(Coating.Wood, colors.Pile, 0, -0.2f).Varied(random), from, to, 0.12f, 0.05f, Vector3.Back, random.Next(999));
        }

        here.Main.Plate(new Brush(Coating.Boards, colors.Pile, 0, -0.5f), new Vector3(-house.Half.X, -0.28f, -house.Half.Y), new Vector3(house.Half.X, -0.28f, -house.Half.Y), new Vector3(house.Half.X, -0.28f, house.Half.Y), new Vector3(-house.Half.X, -0.28f, house.Half.Y), Vector3.Down);
    }

    // What a house that has let go of the hill still has below it: its cellar wall, and the ground that would not let go of it.
    private void Root(Site here, Building house, HouseStyle style, Random random)
    {
        Vector3 half = new(house.Half.X, 0, house.Half.Y);
        here.Main.Slab(style.Plinth.Lit(-0.1f), new Vector3(0, -0.42f, 0), new Vector3(half.X + 0.12f, 0.34f, half.Z + 0.12f), 0.06f, null, 0.05f, random.Next(999));
        here.Main.Lump(new Brush(Coating.Rock, new Color(0.55f, 0.49f, 0.46f), 0, -0.12f), new Vector3(0, -1.4f, 0), new Vector3((half.X * 1.2f) + 0.4f, 1.3f + random.NextSingle(), (half.Z * 1.2f) + 0.5f), 0.26f, random.Next(999), 16);
        here.Main.Lump(new Brush(Coating.Rock, new Color(0.5f, 0.45f, 0.45f), 0, -0.24f), new Vector3((random.NextSingle() - 0.5f) * half.X, -2.6f, 0), new Vector3(half.X * 0.7f, 1.8f + random.NextSingle(), half.Z * 0.74f), 0.38f, random.Next(999), 11);
        here.Main.Lump(new Brush(Coating.Grass, new Color(0.55f, 0.6f, 0.32f), 0, 0.02f), new Vector3(0, -0.66f, 0), new Vector3((half.X * 1.3f) + 0.5f, 0.52f, (half.Z * 1.3f) + 0.6f), 0.07f, random.Next(999), 24);

        for (int root = 0; root < 6; root++)
        {
            float turn = random.NextSingle() * MathF.Tau;
            Vector3 from = new(MathF.Sin(turn) * half.X * 0.9f, -1.5f, MathF.Cos(turn) * half.Z * 0.9f);
            Vector3 aside = new(MathF.Sin(turn) * 0.4f, 0, MathF.Cos(turn) * 0.4f);
            float fall = 1 + (random.NextSingle() * 1.8f);
            here.Main.Rod(new Brush(Coating.Bark, colors.Bark, -0.02f), [from, from + aside + new Vector3(0, -fall * 0.4f, 0), from + (aside * 0.5f) + new Vector3(0, -fall, 0)], share => 0.07f * (1 - (share * 0.85f)), 5, false);
        }
    }

    // A lean-to with a roof of turf, flat enough to stand on.
    private void Lean(Site here, Building house, HouseStyle style, Random random, Rect2 area)
    {
        Vector2 middle = area.GetCenter();
        Vector2 half = area.Size * 0.5f;
        float top = 2.2f;
        float foot = house.IsOnStilts ? -0.3f : -2.2f;
        Site annex = here.In(new Vector3(middle.X, 0, middle.Y));
        Brush brush = style.IsLapped ? style.Wall : style.Plinth;

        for (int side = 0; side < 4; side++)
        {
            float wide = side % 2 == 0 ? half.X : half.Y;
            Basis turn = new(Vector3.Up, side * MathF.PI * 0.5f);
            Site wall = annex.In(new Transform3D(turn, turn * new Vector3(0, 0, side % 2 == 0 ? half.Y : half.X)));
            Cover(wall, style with { Wall = brush, Plinth = brush }, new Rect2(-wide, foot, wide * 2, top - 0.1f - foot), house with { Storey = 2.1f, Floors = 1 }, wide);

            foreach (int end in new[] { -1, 1 })
            {
                wall.Main.Beam(style.Beam.Varied(random), new Vector3(end * (wide - 0.05f), MathF.Max(foot, -0.4f), 0.01f), new Vector3(end * (wide - 0.05f), top - 0.1f, 0.01f), 0.16f, 0.08f, outward, random.Next(999), hidden: Hidden.Back);
            }

            wall.Main.Beam(style.Beam.Varied(random), new Vector3(-wide - 0.14f, top - 0.09f, 0.1f), new Vector3(wide + 0.14f, top - 0.09f, 0.1f), 0.16f, 0.09f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);

            if (side != 2 && !IsWithin(house, middle, half, side))
            {
                glazier.Window(wall, new Vector3((random.NextSingle() - 0.5f) * 0.4f, 1.35f, 0.03f), new Vector2(0.6f, 0.6f), style, random, false, false, random.NextSingle() < 0.4f);
            }
        }

        annex.Main.Sheet(new Brush(Coating.Grass, new Color(0.55f, 0.62f, 0.3f)), 4, 4, (u, v) => new Vector3(((u * 2) - 1) * (half.X + 0.1f), top + 0.02f + (0.02f * MathF.Sin(u * 9) * MathF.Sin(v * 7)), ((v * 2) - 1) * (half.Y + 0.1f)), Vector3.Up, null, (u, v) => 0.06f - (0.4f * MathF.Pow(MathF.Max(MathF.Abs((u * 2) - 1), MathF.Abs((v * 2) - 1)), 6)));

        for (int index = 0; index < (int)(area.Area * 3.5f); index++)
        {
            Vector3 place = new((random.NextSingle() - 0.5f) * 2 * half.X, top + 0.15f, (random.NextSingle() - 0.5f) * 2 * half.Y);

            if (MathF.Abs(place.X + middle.X) < house.Half.X && MathF.Abs(place.Z + middle.Y) < house.Half.Y)
            {
                continue;
            }

            float turn = random.NextSingle() * MathF.PI;
            annex.Fine.Card(random.NextSingle() < 0.75f ? Spray.Tuft : Spray.Flowers, new Color(0.55f, 0.6f, 0.3f), place, new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * 0.24f, new Vector3(0, 0.18f, 0), Vector3.Up, 0.12f, 0, 0.03f, 0.35f);
        }
    }

    // Whether a wall of the annex lies inside of the house.
    private bool IsWithin(Building house, Vector2 middle, Vector2 half, int side)
    {
        Vector2 at = middle + side switch { 0 => new Vector2(0, half.Y), 1 => new Vector2(half.X, 0), 2 => new Vector2(0, -half.Y), _ => new Vector2(-half.X, 0) };
        return MathF.Abs(at.X) < house.Half.X + 0.3f && MathF.Abs(at.Y) < house.Half.Y + 0.1f;
    }
}
