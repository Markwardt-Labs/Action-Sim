namespace Markwardt.LingeringSky;

/// <summary>Raises the walls and lays the roof of whatever somebody lives in, from a whole house down to a dormer.</summary>
/// <param name="walls">Knows how walls are made.</param>
internal sealed class Shellwright(Housewright walls)
{
    private readonly PlaceColors colors = new();
    private readonly Roofer roofer = new();
    private readonly Tiler tiler = new();
    private readonly Glazier glazier = new();
    private readonly Vector3 outward = Vector3.Back;

    /// <summary>Finds out what a home looks like.</summary>
    /// <param name="home">The home.</param>
    /// <param name="kind">What the walls in question are made of.</param>
    /// <param name="wall">Their color.</param>
    /// <param name="cover">What the roof in question is covered with.</param>
    /// <returns>The style.</returns>
    public HouseStyle StyleOf(Homestead home, WallKind kind, Color wall, RoofCover cover)
    {
        Random random = new(home.Number * 911);
        Brush rubble = new Brush(Coating.Rubble, kind == WallKind.Stone ? wall : colors.Rubbles[home.Number % colors.Rubbles.Count]).Varied(random, 0.04f);
        Brush covered = kind switch
        {
            WallKind.Stone => rubble,
            WallKind.Boards => new Brush(Coating.Boards, wall, 0, 0, true),
            WallKind.Planks => new Brush(Coating.Boards, wall),
            WallKind.Brick => new Brush(Coating.Slates, wall),
            _ => new Brush(Coating.Plaster, wall)
        };
        Color beam = home.Beam ?? (kind is WallKind.Boards or WallKind.Planks ? wall.Lerp(new Color(0.85f, 0.78f, 0.66f), 0.5f) : colors.Beam);
        Coating coating = cover switch
        {
            RoofCover.Slates => Coating.Slates,
            RoofCover.Shingles => Coating.Shingles,
            RoofCover.Thatch => Coating.Thatch,
            RoofCover.Turf => Coating.Grass,
            RoofCover.Planks => Coating.Boards,
            RoofCover.Copper => Coating.Plain,
            _ => Coating.Tiles
        };
        return new HouseStyle
        {
            Wall = covered,
            Plinth = kind is WallKind.Boards or WallKind.Planks or WallKind.Brick ? covered : rubble,
            Beam = new Brush(Coating.Wood, beam),
            Roof = new Brush(coating, home.Roof),
            Cover = cover,
            Shutter = home.Shutter,
            Door = home.Paint,
            Grain = kind == WallKind.Brick ? new Vector2(1.1f, 3) : Vector2.One,
            IsFramed = kind == WallKind.Timber,
            IsLapped = kind == WallKind.Boards,
            HasQuoins = kind is WallKind.Stone or WallKind.Brick,
            HasRoundDoor = home.HasRoundDoor,
            IsShut = home.IsShut,
            Curtain = home.Curtain
        };
    }

    /// <summary>Raises four walls up to the slopes of the roof over them.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="body">What the walls are around. Its jetty does not count.</param>
    /// <param name="style">What they are like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="door">Where the door is, or null where there is none.</param>
    /// <param name="hasRoof">Whether they carry a roof, or the next floor.</param>
    /// <param name="tints">The color of each wall, or nothing.</param>
    /// <param name="isSeen">Whether anything of a wall is seen.</param>
    public void Raise(Site here, Building body, HouseStyle style, Random random, float? door, bool hasRoof, IReadOnlyList<Color> tints, Func<int, bool> isSeen)
    {
        RoofForm form = body.Form;
        float foot = body.IsRaised ? 0 : body.IsOnStilts ? -0.3f : -2.2f;
        Building plain = body with { Drop = 0 };

        for (int side = 0; side < 4; side++)
        {
            if (!isSeen(side))
            {
                continue;
            }

            float half = side % 2 == 0 ? body.Half.X : body.Half.Y;
            int own = side;
            HouseStyle look = tints.Count == 4 ? style with { Wall = style.Wall with { Tint = tints[side] } } : style;
            Site wall = Stand(here, body, side);
            float[] crowns = [.. Enumerable.Range(0, 17).Select(step => Crown(((step / 8f) - 1) * half))];
            float top = MathF.Min(crowns.Min(), body.Eaves + 0.16f);
            List<Rect2> gaps = [];

            if (side == 0 && body.IsHollow && door is { } at)
            {
                if (body.IsOpenFronted)
                {
                    gaps.Add(new Rect2(-half + 0.24f, 0, (half * 2) - 0.48f, body.Eaves - 0.45f));
                }
                else
                {
                    gaps.Add(new Rect2(at - body.Doorway, 0, body.Doorway * 2, body.Lintel));
                    glazier.Frame(wall.In(new Vector3(at, 0, 0)), body.Doorway, body.Lintel, look, random);
                }
            }

            foreach (Rect2 part in walls.Around(new Rect2(-half, foot, half * 2, top - foot), gaps))
            {
                walls.Cover(wall, look, part, plain, half);
            }

            if (crowns.Max() - top > 0.15f)
            {
                Gable(wall, body, look, random, half, top, Crown);
            }

            walls.Corners(wall, plain, look, random, half, style.HasQuoins ? top - 0.2f : top, foot);

            if (style.IsFramed && half > 1.15f)
            {
                walls.Timber(wall, plain, look, random, half, side == 0 && door is not null, door ?? 0, gaps);
            }

            float Crown(float x)
            {
                Vector3 place = Upon(body, own, x);
                return hasRoof ? body.Foot + form.At(new Vector2(place.X, place.Z)) - 0.07f : body.Eaves;
            }
        }
    }

    /// <summary>Lays the roof over a body.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="body">What it lies over.</param>
    /// <param name="style">What it is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="isWhole">Whether it is that of a whole house.</param>
    public void Lay(Site here, Building body, HouseStyle style, Random random, bool isWhole)
    {
        if (isWhole && body.Shape == RoofShape.Gable && style.Cover is RoofCover.Tiles or RoofCover.Slates or RoofCover.Shingles)
        {
            roofer.Lay(here, body, style, random);
            return;
        }

        tiler.Lay(here, body.Form, body.Foot, style, random);
    }

    /// <summary>Gets the frame of a wall: X to the right, Y up and Z out of it.</summary>
    /// <param name="here">The frame of the house, with its front toward positive Z.</param>
    /// <param name="body">The house.</param>
    /// <param name="side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
    /// <param name="high">How far above the floor whatever hangs there is, since upper walls may stand out.</param>
    /// <returns>The frame.</returns>
    public Site Stand(Site here, Building body, int side, float high = 0)
    {
        Basis turn = new(Vector3.Up, side * MathF.PI * 0.5f);
        return here.In(new Transform3D(turn, body.Upon(side, 0, high) with { Y = 0 }));
    }

    private Vector3 Upon(Building body, int side, float x)
        => body.Upon(side, x, 0);

    // What is above the straight part of a wall, up to the slopes.
    private void Gable(Site wall, Building body, HouseStyle style, Random random, float half, float top, Func<float, float> crown)
    {
        if (style.IsLapped)
        {
            float high = Enumerable.Range(0, 33).Max(step => crown(((step / 16f) - 1) * half));

            for (float at = top; at < high - 0.03f; at += 0.23f)
            {
                (float left, float right) = Span(at);
                (float over, float across) = Span(MathF.Min(at + 0.24f, high - 0.01f));
                Brush board = style.Wall.Varied(random, 0.13f).Lit(-0.12f);
                float upper = MathF.Min(at + 0.24f, high);
                wall.Main.Plate(board, new Vector3(over, upper, 0.006f), new Vector3(across, upper, 0.006f), new Vector3(right, at, 0.034f), new Vector3(left, at, 0.034f), outward, new Rect2(at, at * 1.09f, (right - left) / 2.4f, 0.25f));
                wall.Main.Plate(board.Lit(-0.35f), new Vector3(left, at, 0.034f), new Vector3(right, at, 0.034f), new Vector3(right, at, 0), new Vector3(left, at, 0), Vector3.Down);
            }

            wall.Main.Sheet(style.Wall.Lit(-0.3f), 14, 1, Place, outward);
            return;
        }

        float seed = body.Seed * 3.1f;
        wall.Main.Sheet(style.Wall, 14, 2, Place, outward, (u, v) =>
        {
            Vector3 at = Place(u, v);
            return new Vector2(at.X + seed, -at.Y) * style.Grain;
        }, (_, v) => -0.04f - (0.2f * v));

        if (style.IsFramed && half > 1.15f)
        {
            wall.Main.Beam(style.Beam, new Vector3(-half, top + 0.02f, 0.03f), new Vector3(half, top + 0.02f, 0.03f), 0.2f, 0.12f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);

            foreach (float share in new[] { -0.42f, 0, 0.42f })
            {
                float high = crown(share * half) - 0.12f;

                if (high - top > 0.5f)
                {
                    wall.Main.Beam(style.Beam.Varied(random, 0.06f), new Vector3(share * half * 1.2f, top, 0.01f), new Vector3(share * half, high, 0.01f), 0.13f, 0.07f, outward, random.Next(999), 0.016f, hidden: Hidden.Back);
                }
            }
        }

        Vector3 Place(float u, float v)
        {
            float x = ((u * 2) - 1) * half;
            return new Vector3(x, Mathf.Lerp(top - 0.03f, MathF.Max(crown(x), top - 0.02f), v), 0);
        }

        // Where the slopes leave room for a board at a height.
        (float Left, float Right) Span(float at)
        {
            float[] free = [.. Enumerable.Range(0, 81).Select(step => ((step / 40f) - 1) * half).Where(x => crown(x) >= at - 0.02f)];
            return free.Length == 0 ? (-0.01f, 0.01f) : (free.Min(), free.Max());
        }
    }
}
