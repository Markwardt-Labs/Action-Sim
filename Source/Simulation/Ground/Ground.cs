namespace Markwardt.LingeringSky;

/// <summary>
/// The ground of a place: the lie of the land, whatever stands on it, and what lies below. The host moves everyone over it and so
/// does the client that predicts its own player, so it never changes once it is made.
/// </summary>
internal sealed class Ground
{
    /// <summary>A round, level floor with nothing on it.</summary>
    /// <param name="radius">How far it reaches.</param>
    /// <param name="courts">The parts of it that bouts are held on.</param>
    public Ground(float radius, IReadOnlyList<Court>? courts = null)
    {
        Radius = radius;
        Courts = courts ?? [];
        level = 0;
        solids = [];
        cells = [];
    }

    /// <summary>A place with land and things on it.</summary>
    /// <param name="terrain">The lie of the land, or null where there is none.</param>
    /// <param name="solids">Whatever stands on it.</param>
    /// <param name="bounds">What nobody gets out of, as X and Z.</param>
    /// <param name="sink">The height below which a body has fallen into the water or the mist, or null when there is neither.</param>
    /// <param name="isWater">Whether that is water.</param>
    /// <param name="fences">The stretches fights are held in.</param>
    public Ground(Terrain? terrain, IReadOnlyList<Solid> solids, Rect2 bounds, float? sink, bool isWater, IReadOnlyList<Fence> fences)
    {
        Terrain = terrain;
        Bounds = bounds;
        Sink = sink;
        IsWater = isWater;
        Fences = fences;
        this.solids = [.. solids];
        columns = (int)MathF.Ceiling(bounds.Size.X / cell) + 1;
        rows = (int)MathF.Ceiling(bounds.Size.Y / cell) + 1;
        List<Solid>[] sorted = [.. Enumerable.Range(0, columns * rows).Select(_ => new List<Solid>())];

        foreach (Solid solid in this.solids)
        {
            float reach = solid.Extent + margin;
            (int left, int near) = CellOf(solid.Middle.X - reach, solid.Middle.Y - reach);
            (int right, int far) = CellOf(solid.Middle.X + reach, solid.Middle.Y + reach);

            for (int row = near; row <= far; row++)
            {
                for (int column = left; column <= right; column++)
                {
                    sorted[(row * columns) + column].Add(solid);
                }
            }
        }

        cells = [.. sorted.Select(list => list.ToArray())];
    }

    private readonly float cell = 6;
    private readonly float margin = 2.4f;
    private readonly float stride = 0.24f;
    private readonly float edge = 1.2f;
    private readonly float footing = 0.35f;
    private readonly float shore = 0.05f;
    private readonly float leap = 0.45f;
    private readonly float seam = 0.02f;
    private readonly int leaps = 11;
    private readonly int halvings = 5;
    private readonly Vector3[] sides = [Vector3.Right, Vector3.Left, Vector3.Back, Vector3.Forward];
    private readonly float[] turns = [0.45f, -0.45f, 0.9f, -0.9f, 1.3f, -1.3f];
    private readonly float? level;
    private readonly Solid[] solids;
    private readonly Solid[][] cells;
    private readonly int columns;
    private readonly int rows;

    /// <summary>The lie of the land, or null where there is none.</summary>
    public Terrain? Terrain { get; }

    /// <summary>Whatever stands on it.</summary>
    public IReadOnlyList<Solid> Solids => solids;

    /// <summary>What nobody gets out of, as X and Z.</summary>
    public Rect2 Bounds { get; }

    /// <summary>How far a round floor reaches, or zero for any other ground.</summary>
    public float Radius { get; }

    /// <summary>The height below which a body has fallen into the water or the mist, or null when there is neither.</summary>
    public float? Sink { get; }

    /// <summary>Whether it is water that lies below.</summary>
    public bool IsWater { get; }

    /// <summary>The stretches fights are held in.</summary>
    public IReadOnlyList<Fence> Fences { get; } = [];

    /// <summary>The parts of a round floor that bouts are held on.</summary>
    public IReadOnlyList<Court> Courts { get; } = [];

    /// <summary>Finds what a body stands on or falls onto.</summary>
    /// <param name="place">Where its feet are.</param>
    /// <param name="climb">How far above the feet still counts as something to step onto.</param>
    /// <returns>The height of the highest such surface, or negative infinity when there is none.</returns>
    public float Floor(Vector3 place, float climb = 0)
    {
        if (level is { } flat)
        {
            return flat;
        }

        float best = Terrain?.Height(place.X, place.Z) ?? float.NegativeInfinity;

        foreach (Solid solid in Near(place.X, place.Z))
        {
            Vector2 local = solid.Local(place.X, place.Z);

            // Boards that meet at a slant leave a hair between them.
            if (solid.Covers(local, seam) && solid.TopAt(local) is float top && top > best && top <= place.Y + climb)
            {
                best = top;
            }
        }

        return best;
    }

    /// <summary>Finds the height of the ground somewhere, from above and past whatever is higher than a body could be.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The place on the ground, or as it was when there is none.</returns>
    public Vector3 Settle(Vector3 place)
        => Floor(place, 0.6f) is float floor && float.IsFinite(floor) ? place with { Y = floor } : place;

    /// <summary>Tells whether there is only water or mist below a place.</summary>
    /// <param name="place">The place.</param>
    /// <returns>Whether a body there would sink.</returns>
    public bool IsDeep(Vector3 place)
        => Sink is { } sink && Floor(place, 0.5f) < sink;

    /// <summary>Tells whether a step leads further down a shore into water one sinks in. A little is left for what is lost when a place is rounded to be sent.</summary>
    /// <param name="before">Where the feet were.</param>
    /// <param name="after">Where they would be.</param>
    /// <returns>Whether it does.</returns>
    public bool Drowns(Vector3 before, Vector3 after)
        => Sink is { } sink && Floor(after, 0.5f) is float floor && floor < sink + shore && floor < Floor(before, 0.5f);

    /// <summary>Moves an upright body sideways, around whatever is in its way.</summary>
    /// <param name="from">Where its feet are.</param>
    /// <param name="to">Where it wants to be. The height is taken as it is.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="height">Its height.</param>
    /// <param name="climb">How high a step it takes.</param>
    /// <param name="isCareful">Whether it stops at an edge above deep water instead of going over.</param>
    /// <param name="fence">The number of the stretch or the court it has to stay in, counted from one, or zero.</param>
    /// <param name="isShy">Whether deep water is a wall to it, however it gets there, unless it is in the air and there is something to land on ahead.</param>
    /// <returns>Where it ends up.</returns>
    public Vector3 Move(Vector3 from, Vector3 to, float radius, float height, float climb, bool isCareful, int fence = 0, bool isShy = false)
    {
        if (Radius > 0)
        {
            return fence > 0 && fence <= Courts.Count ? Courts[fence - 1].Keep(to, radius) : Round(to, radius);
        }

        Vector3 path = Heading.Flat(to - from);
        int steps = Math.Clamp((int)MathF.Ceiling(path.Length() / stride), 1, 12);
        Vector3 place = new(from.X, to.Y, from.Z);

        for (int step = 0; step < steps; step++)
        {
            Vector3 next = Push(place + (path / steps), radius, height, climb);

            next = isCareful && Sink is not null ? Back(place, next, from.Y) : next;
            place = isShy && IsWater ? Ashore(place, next, isCareful) : next;
        }

        place.X = Math.Clamp(place.X, Bounds.Position.X + radius, Bounds.End.X - radius);
        place.Z = Math.Clamp(place.Z, Bounds.Position.Y + radius, Bounds.End.Y - radius);
        return fence > 0 && fence <= Fences.Count ? Fences[fence - 1].Keep(place, radius) : place;
    }

    /// <summary>Moves a punt over the water, which it never leaves.</summary>
    /// <param name="from">Where it is.</param>
    /// <param name="to">Where it wants to be.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="draft">How deep the water has to be.</param>
    /// <returns>Where it ends up.</returns>
    public Vector3 Float(Vector3 from, Vector3 to, float radius, float draft)
    {
        Vector3 path = Heading.Flat(to - from);
        int steps = Math.Clamp((int)MathF.Ceiling(path.Length() / stride), 1, 12);
        Vector3 place = from;

        for (int step = 0; step < steps; step++)
        {
            Vector3 next = Push(place + (path / steps), radius, 0.9f, 0);

            if (IsShallow(next, draft) && !IsShallow(place, draft))
            {
                next = place;

                foreach (float turn in turns)
                {
                    Vector3 slid = Push(place + ((path / steps).Rotated(Vector3.Up, turn) * MathF.Cos(turn)), radius, 0.9f, 0);

                    if (!IsShallow(slid, draft))
                    {
                        next = slid;
                        break;
                    }
                }
            }

            place = next;
        }

        place.X = Math.Clamp(place.X, Bounds.Position.X + radius, Bounds.End.X - radius);
        place.Z = Math.Clamp(place.Z, Bounds.Position.Y + radius, Bounds.End.Y - radius);
        return place;
    }

    /// <summary>Finds how high a body can rise before it strikes its head.</summary>
    /// <param name="place">Where its feet are.</param>
    /// <param name="height">Its height.</param>
    /// <returns>The highest place for its feet, or infinity.</returns>
    public float Ceiling(Vector3 place, float height)
    {
        float lowest = float.PositiveInfinity;

        if (Radius > 0)
        {
            return lowest;
        }

        foreach (Solid solid in Near(place.X, place.Z))
        {
            if (solid.Bottom >= place.Y + (height * 0.7f) && solid.Bottom < lowest && solid.Covers(solid.Local(place.X, place.Z)))
            {
                lowest = solid.Bottom;
            }
        }

        return lowest - height;
    }

    /// <summary>Tells whether a point lies inside the land or something on it.</summary>
    /// <param name="point">The point.</param>
    /// <param name="room">How close to it still counts.</param>
    /// <returns>Whether it does.</returns>
    public bool Holds(Vector3 point, float room = 0)
    {
        if (level is { } flat)
        {
            return point.Y < flat + room;
        }

        if (Terrain is not null && point.Y < Terrain.Height(point.X, point.Z) + room)
        {
            return true;
        }

        foreach (Solid solid in Near(point.X, point.Z))
        {
            if (solid.IsLow || point.Y <= solid.Bottom - room)
            {
                continue;
            }

            Vector2 local = solid.Local(point.X, point.Z);

            if (solid.Covers(local, room) && point.Y < solid.TopAt(local) + room)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds how far one can see from one point toward another.</summary>
    /// <param name="from">The first point.</param>
    /// <param name="to">The other point.</param>
    /// <param name="room">How close to something still counts as striking it.</param>
    /// <returns>The share of the way that is free, one for all of it.</returns>
    public float Sight(Vector3 from, Vector3 to, float room = 0)
    {
        Vector3 path = to - from;
        int steps = Math.Max((int)MathF.Ceiling(path.Length() / 0.16f), 1);

        for (int step = 1; step <= steps; step++)
        {
            if (Holds(from + (path * step / steps), room))
            {
                return (step - 1f) / steps;
            }
        }

        return 1;
    }

    /// <summary>Tells what a body stands on is made of.</summary>
    /// <param name="place">Where its feet are.</param>
    /// <returns>The surface.</returns>
    public Surface SurfaceAt(Vector3 place)
    {
        if (level is not null)
        {
            return Surface.Stone;
        }

        float best = Terrain?.Height(place.X, place.Z) ?? float.NegativeInfinity;
        Surface surface = Terrain?.SurfaceAt(place.X, place.Z) ?? Surface.Stone;

        foreach (Solid solid in Near(place.X, place.Z))
        {
            Vector2 local = solid.Local(place.X, place.Z);

            if (solid.Covers(local) && solid.TopAt(local) is float top && top >= best && top <= place.Y + 0.2f)
            {
                best = top;
                surface = solid.Surface;
            }
        }

        return surface;
    }

    private Vector3 Round(Vector3 place, float radius)
    {
        Vector3 flat = Heading.Flat(place);
        float least = Radius - radius;

        if (flat.LengthSquared() > least * least)
        {
            flat = flat.Normalized() * least;
            return new Vector3(flat.X, place.Y, flat.Z);
        }

        return place;
    }

    // An edge counts only where there is deep water or mist below. Anywhere else a body may step down as far as it likes.
    private bool IsEdge(Vector3 place, float height)
        => Sink is { } sink && Floor(place with { Y = height }, 0.5f) is float floor && floor < sink && floor < height - edge;

    private bool IsWet(Vector3 place)
        => Sink is { } sink && Floor(place, 0.5f) is float floor && floor < sink + shore;

    // Whether somebody who jumps over water comes down on something. Low jumps and falls both count, since only the way ahead is asked for.
    private bool CanLand(Vector3 place, Vector3 way)
        => Enumerable.Range(1, leaps).Any(step => !IsWet(place + (way * step * leap)));

    // Turns a body along the brink of deep water instead of letting it in. Whoever is in it already gets out again.
    private Vector3 Ashore(Vector3 before, Vector3 place, bool isWalking)
    {
        if (!IsWet(place) || IsWet(before))
        {
            return place;
        }

        Vector3 path = Heading.Flat(place - before);
        float length = path.Length();

        if (length < 0.0001f || (!isWalking && CanLand(before, path / length)))
        {
            return length < 0.0001f ? before with { Y = place.Y } : place;
        }

        foreach (float turn in turns)
        {
            if (IsWet(Slide(turn)))
            {
                continue;
            }

            // The way along the brink lies between this turn and a smaller one that still leads into the water. The closer it is found, the smoother one slides.
            float dry = turn;
            float wet = 0;

            for (int halving = 0; halving < halvings; halving++)
            {
                float middle = (dry + wet) * 0.5f;
                (dry, wet) = IsWet(Slide(middle)) ? (dry, middle) : (middle, wet);
            }

            return Slide(dry);
        }

        return before with { Y = place.Y };

        Vector3 Slide(float turn)
            => (before + (path.Rotated(Vector3.Up, turn) * MathF.Cos(turn))) with { Y = place.Y };
    }

    private bool IsShallow(Vector3 place, float draft)
        => Terrain is not null && Terrain.Height(place.X, place.Z) > -draft;

    // Keeps a body a little away from an edge, as a wall along it would, so that it slides by instead of stopping. The margin also covers what is lost when a place is rounded to be sent.
    private Vector3 Back(Vector3 before, Vector3 place, float height)
    {
        for (int pass = 0; pass < 5; pass++)
        {
            Vector3 brink = Vector3.Zero;
            int open = 0;

            foreach (Vector3 side in sides)
            {
                if (IsEdge(place + (side * footing), height))
                {
                    brink += side;
                    open++;
                }
            }

            if (open == 0)
            {
                return place;
            }

            // On something as narrow as a plank there is no better place than the middle.
            if (brink.IsZeroApprox())
            {
                break;
            }

            place -= brink.Normalized() * (footing * 0.4f);
        }

        return IsEdge(place, height) ? before : place;
    }

    private Vector3 Push(Vector3 place, float radius, float height, float climb)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            bool isFree = true;

            foreach (Solid solid in Near(place.X, place.Z))
            {
                if (solid.Bottom >= place.Y + height || solid.Crest <= place.Y)
                {
                    continue;
                }

                Vector2 local = solid.Local(place.X, place.Z);

                if (!solid.Covers(local, radius))
                {
                    continue;
                }

                Vector2 nearest = solid.IsRound ? local.LimitLength(solid.Half.X) : new Vector2(Math.Clamp(local.X, -solid.Half.X, solid.Half.X), Math.Clamp(local.Y, -solid.Half.Y, solid.Half.Y));

                if (solid.TopAt(nearest) <= place.Y + climb)
                {
                    continue;
                }

                Vector2 shift = Out(solid, local, nearest, radius);

                if (shift == Vector2.Zero)
                {
                    continue;
                }

                Vector2 moved = solid.Turned(shift);
                place += new Vector3(moved.X, 0, moved.Y);
                isFree = false;
            }

            if (isFree)
            {
                break;
            }
        }

        return place;
    }

    // The shortest way out of a solid for a round body whose middle is at a place in the solid's own X and Z.
    private Vector2 Out(Solid solid, Vector2 local, Vector2 nearest, float radius)
    {
        Vector2 away = local - nearest;
        float distance = away.Length();

        if (distance > 0.0001f)
        {
            return distance < radius ? away / distance * (radius - distance) : Vector2.Zero;
        }

        if (solid.IsRound)
        {
            float length = local.Length();
            return (length > 0.0001f ? local / length : Vector2.Right) * (solid.Half.X + radius - length);
        }

        float x = solid.Half.X + radius - MathF.Abs(local.X);
        float y = solid.Half.Y + radius - MathF.Abs(local.Y);
        return x < y ? new Vector2(local.X < 0 ? -x : x, 0) : new Vector2(0, local.Y < 0 ? -y : y);
    }

    private Solid[] Near(float x, float z)
    {
        if (cells.Length == 0)
        {
            return solids;
        }

        (int column, int row) = CellOf(x, z);
        return cells[(row * columns) + column];
    }

    private (int Column, int Row) CellOf(float x, float z)
        => (Math.Clamp((int)MathF.Floor((x - Bounds.Position.X) / cell), 0, columns - 1), Math.Clamp((int)MathF.Floor((z - Bounds.Position.Y) / cell), 0, rows - 1));
}
