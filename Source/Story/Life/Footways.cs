namespace Markwardt.LingeringSky;

/// <summary>
/// Finds the ways people take through a place on foot: along its lanes where there are any, never with a leap, never with wet feet
/// and never over a stool, a crate or whatever else stands about, low as it may be. Looking at the ground is what costs, so whatever was looked at is kept, a way is looked for over many ticks, and one that
/// was found is never looked for again.
/// </summary>
/// <param name="plan">The plan of the place.</param>
/// <param name="ground">Its ground.</param>
internal sealed class Footways(ScenePlan plan, Ground ground)
{
    private readonly float grid = 1;
    private readonly float step = 0.6f;
    private readonly float level = 0.62f;
    private readonly float stride = 0.3f;
    private readonly float room = 0.42f;
    private readonly float footing = 0.3f;
    private readonly float dry = 0.15f;
    private readonly float stray = 2.6f;
    private readonly float reach = 3;
    private readonly float aside = 0.42f;
    private readonly int doors = 4;
    private readonly int farthestSight = 14;
    private readonly int most = 14000;
    private readonly int budget = 10;
    private readonly int known = 24;
    private readonly float shin = 0.2f;
    private readonly ILookup<(int X, int Z), Solid> clutter = plan.Fixtures
        .SelectMany(thing => thing.Solids().Where(solid => solid.Top - thing.Place.Y is > 0.25f and < 1))
        .SelectMany(
            solid => Enumerable.Range((int)MathF.Floor((solid.Middle.X - solid.Extent - 1) / 4), (int)MathF.Ceiling((solid.Extent + 1) / 2) + 1)
                .SelectMany(_ => Enumerable.Range((int)MathF.Floor((solid.Middle.Y - solid.Extent - 1) / 4), (int)MathF.Ceiling((solid.Extent + 1) / 2) + 1), (x, z) => (X: x, Z: z)),
            (solid, patch) => (Solid: solid, Patch: patch))
        .ToLookup(entry => entry.Patch, entry => entry.Solid);

    private readonly (Outline Course, float Half)[] lanes = [.. plan.Lanes.Select(lane => (new Outline(lane.Points, false), (lane.Width * 0.5f) + 0.2f))];
    private readonly Dictionary<(int X, int Z, int Level), FootwayCell?> cells = [];
    private readonly Dictionary<(Vector3I From, Vector3I To), Vector3[]> ways = [];
    private readonly Queue<(Vector3 From, Vector3 To)> wanted = new();
    private readonly HashSet<(Vector3I From, Vector3I To)> asked = [];
    private IEnumerator<int>? search;

    /// <summary>Goes on looking for the ways that were asked for, as far as one tick allows.</summary>
    public void Step()
    {
        int spent = 0;

        while (spent < budget * known)
        {
            if (search is null)
            {
                if (!wanted.TryDequeue(out (Vector3 From, Vector3 To) next))
                {
                    return;
                }

                search = Search(next.From, next.To).GetEnumerator();
            }

            if (search.MoveNext())
            {
                spent += search.Current;
            }
            else
            {
                search.Dispose();
                search = null;
            }
        }
    }

    /// <summary>Gets the way from one place to another, or has it looked for.</summary>
    /// <param name="from">Where it begins.</param>
    /// <param name="to">Where it ends.</param>
    /// <returns>Its corners with the end as the last of them, nothing at all when there is no way, or null as long as it is still looked for.</returns>
    public IReadOnlyList<Vector3>? Find(Vector3 from, Vector3 to)
    {
        (Vector3I From, Vector3I To) key = Key(from, to);

        if (ways.TryGetValue(key, out Vector3[]? way))
        {
            return way;
        }

        if (asked.Add(key))
        {
            wanted.Enqueue((from, to));
        }

        return null;
    }

    /// <summary>Finds room to stand at a place, or beside it when something is in the way.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The nearest place with room, or null when there is none around.</returns>
    public Vector3? Room(Vector3 place)
    {
        for (float away = 0; away <= reach; away += 0.4f)
        {
            int directions = away == 0 ? 1 : 12;

            for (int direction = 0; direction < directions; direction++)
            {
                Vector3 beside = place + (Heading.Forward(direction * MathF.Tau / directions) * away);

                // A place that was measured on top of something is looked for on the ground below it as well.
                if ((Stand(beside, step) ?? Stand(beside + (Vector3.Down * step), step)) is { } firm)
                {
                    return firm;
                }
            }
        }

        return null;
    }

    /// <summary>Tells whether somebody gets to a place by walking straight at it.</summary>
    /// <param name="from">Where they are.</param>
    /// <param name="to">Where they want to be.</param>
    /// <param name="isPaved">Whether all of the way has to be paved or trodden as well.</param>
    /// <returns>Whether nothing is in the way.</returns>
    public bool IsOpen(Vector3 from, Vector3 to, bool isPaved = false)
    {
        Vector3 path = Heading.Flat(to - from);
        int steps = Math.Max((int)MathF.Ceiling(path.Length() / stride), 1);
        Vector3 place = from;

        for (int index = 1; index <= steps; index++)
        {
            if (Stand(place + (path / steps), step) is not { } next || (isPaved && !IsPaved(next)))
            {
                return false;
            }

            place = next;
        }

        return MathF.Abs(place.Y - to.Y) < step;
    }

    // Steps along the grid by the usual rule, with grass counted as longer than it is. What it yields is how much was spent.
    private IEnumerable<int> Search(Vector3 from, Vector3 to)
    {
        (Vector3I From, Vector3I To) key = Key(from, to);
        FootwayCell[] starts = Enter(from);
        FootwayCell[] ends = Enter(to);
        yield return known;

        PriorityQueue<FootwayCell, float> open = new();
        Dictionary<FootwayCell, FootwayCell> before = [];
        Dictionary<FootwayCell, float> costs = starts.ToDictionary(start => start, start => start.Place.DistanceTo(from) * stray);
        HashSet<FootwayCell> done = [];
        FootwayCell? end = null;
        open.EnqueueRange(costs.Select(entry => (entry.Key, entry.Value)));

        while (ends.Length > 0 && open.TryDequeue(out FootwayCell? at, out _) && done.Count < most)
        {
            if (ends.Contains(at))
            {
                end = at;
                break;
            }

            if (!done.Add(at))
            {
                continue;
            }

            bool isNew = at.Ways is null;

            foreach (FootwayCell next in at.Ways ??= Survey(at.Place))
            {
                float cost = costs[at] + (at.Place.DistanceTo(next.Place) * (next.IsPaved ? 1 : stray));

                if (!costs.TryGetValue(next, out float best) || cost < best)
                {
                    costs[next] = cost;
                    before[next] = at;
                    open.Enqueue(next, cost + next.Place.DistanceTo(to));
                }
            }

            yield return isNew ? known : 1;
        }

        if (end is null)
        {
            ways[key] = [];
            yield break;
        }

        List<FootwayCell> course = [end];

        while (before.TryGetValue(course[^1], out FootwayCell? last))
        {
            course.Add(last);
        }

        course.Reverse();
        List<Vector3> corners = [];

        // The corners of the grid are cut as far as one sees, though nobody leaves the lane for it.
        for (int index = 0; index < course.Count - 1;)
        {
            int far = index + 1;

            while (far + 1 < course.Count && far - index < farthestSight && IsOpen(course[index].Place, course[far + 1].Place, course[(index + 1)..(far + 2)].All(cell => cell.IsPaved)))
            {
                far++;
                yield return known;
            }

            yield return known;
            index = far;
            corners.Add(course[index].Place);
        }

        // Everybody keeps to the left, so that those who come from the other end pass by.
        for (int index = 0; index < corners.Count - 1; index++)
        {
            Vector3 last = index == 0 ? from : corners[index - 1];
            Vector3 left = Heading.Right(Heading.Of(corners[index + 1] - last)) * -aside;

            if (Stand(corners[index] + left, step) is { } side && IsOpen(last, side) && IsOpen(side, corners[index + 1]))
            {
                corners[index] = side;
            }

            yield return known * 2;
        }

        // From the grid to where they really stand and want to be it may not go straight.
        if (corners.Count > 0 && IsOpen(corners.Count > 1 ? corners[^2] : from, to))
        {
            corners.RemoveAt(corners.Count - 1);
        }

        if (corners.Count > 0 && !IsOpen(from, corners[0]))
        {
            corners.Insert(0, course[0].Place);
        }

        ways[key] = [.. corners, to];
    }

    private List<FootwayCell> Survey(Vector3 place)
    {
        List<FootwayCell> around = [];

        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                Vector3 next = Corner(place, x, z);

                // Between two places a fence may stand that touches neither.
                if ((x != 0 || z != 0) && Cell(next) is { } cell && Stand(place.Lerp(next, 0.5f), step) is not null)
                {
                    around.Add(cell);
                }
            }
        }

        return around;
    }

    // A corner of the grid, counted from the one nearest to a place.
    private Vector3 Corner(Vector3 place, int x, int z)
        => new((MathF.Round(place.X / grid) + x) * grid, place.Y, (MathF.Round(place.Z / grid) + z) * grid);

    // The nearest corners of the grid that one can walk straight to: more than one, since some lie shut in behind a flower pot.
    // From a seat or a narrow doorstep there may be none, and then the nearest in sight has to do.
    private FootwayCell[] Enter(Vector3 place)
    {
        FootwayCell[] near = [.. Enumerable.Range(-3, 7).SelectMany(_ => Enumerable.Range(-3, 7), (x, z) => Corner(place, x, z))
            .OrderBy(spot => Heading.FlatDistance(spot, place))
            .Select(Cell)
            .OfType<FootwayCell>()
            .Where(cell => ground.Sight(place + new Vector3(0, 0.7f, 0), cell.Place + new Vector3(0, 0.7f, 0)) >= 1 && (cell.Ways ??= Survey(cell.Place)).Count > 0)];
        FootwayCell[] open = [.. near.Where(cell => IsOpen(place, cell.Place)).Take(doors)];
        return open.Length > 0 ? open : [.. near.Take(1)];
    }

    // The place of the grid at a corner, from the height somebody comes from. What cannot be stood on is remembered as well.
    private FootwayCell? Cell(Vector3 place)
    {
        float floor = ground.Floor(place, step);

        if (!float.IsFinite(floor))
        {
            return null;
        }

        (int X, int Z, int Level) key = ((int)MathF.Round(place.X / grid), (int)MathF.Round(place.Z / grid), (int)MathF.Round(floor * 10));

        if (!cells.TryGetValue(key, out FootwayCell? cell))
        {
            cell = Stand(place with { Y = floor }, step) is { } firm ? new FootwayCell(firm, IsPaved(firm)) : null;
            cells.Add(key, cell);
        }

        return cell is not null && MathF.Abs(cell.Place.Y - place.Y) < step ? cell : null;
    }

    // Where the feet are at a place, or null where a body has no room, would get wet or would stand on an edge.
    private Vector3? Stand(Vector3 place, float climb)
    {
        float floor = ground.Floor(place, climb);

        if (!float.IsFinite(floor) || MathF.Abs(floor - place.Y) > climb || (plan.Water is { } water && floor < water + dry) || !ground.Bounds.HasPoint(new Vector2(place.X, place.Z)))
        {
            return null;
        }

        // A body steps onto anything this low, but nobody walks over the furniture.
        if (clutter[((int)MathF.Floor(place.X / 4), (int)MathF.Floor(place.Z / 4))].Any(thing => floor > thing.Bottom - step && floor < thing.Top + dry && thing.Covers(thing.Local(place.X, place.Z), shin)))
        {
            return null;
        }

        Vector3 feet = place with { Y = floor };

        if (Heading.FlatDistance(ground.Move(feet, feet, room, Tuning.PlayerHeight, step, false), feet) > 0.01f)
        {
            return null;
        }

        foreach (Vector3 side in new[] { Vector3.Right, Vector3.Left, Vector3.Back, Vector3.Forward })
        {
            if (ground.Floor(feet + (side * footing), step) < floor - level)
            {
                return null;
            }
        }

        return feet;
    }

    private bool IsPaved(Vector3 place)
        => ground.SurfaceAt(place) is Surface.Stone or Surface.Wood || lanes.Any(lane => lane.Course.Nearest(new Vector2(place.X, place.Z)).Distance < lane.Half);

    private (Vector3I From, Vector3I To) Key(Vector3 from, Vector3 to)
        => ((Vector3I)(from * 4).Round(), (Vector3I)(to * 4).Round());
}
