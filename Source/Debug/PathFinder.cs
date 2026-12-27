namespace Markwardt.LingeringSky;

/// <summary>Finds ways over the ground of a place, up steps and over gaps that can be jumped, for a player without eyes.</summary>
/// <param name="ground">The ground.</param>
internal sealed class PathFinder(Ground ground)
{
    private readonly float cell = 0.8f;
    private readonly float step = 0.62f;
    private readonly float hop = 1.75f;
    private readonly float leap = 4.2f;
    private readonly float drop = 6;
    private readonly float eyes = 1.4f;
    private readonly int most = 60000;
    private readonly float close = 4;
    private readonly int patience = 1500;
    private readonly float radius = Tuning.PlayerRadius;

    /// <summary>Finds a way.</summary>
    /// <param name="from">Where it begins.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="near">How near to the end is near enough.</param>
    /// <returns>The corners of the way with whether each is jumped to, or nothing when there is none.</returns>
    public IReadOnlyList<(Vector3 Place, bool IsJump)> Find(Vector3 from, Vector3 to, float near = 1.4f)
    {
        to = Dry(to);
        PriorityQueue<(int X, int Y, int Z), float> open = new();
        Dictionary<(int X, int Y, int Z), Vector3> places = [];
        Dictionary<(int X, int Y, int Z), (int X, int Y, int Z)> before = [];
        Dictionary<(int X, int Y, int Z), float> costs = [];
        HashSet<(int X, int Y, int Z)> jumps = [];
        HashSet<(int X, int Y, int Z)> done = [];
        (int X, int Y, int Z) start = Key(from);
        places[start] = from;
        costs[start] = 0;
        open.Enqueue(start, from.DistanceTo(to));
        (int X, int Y, int Z) best = start;
        float bestLeft = from.DistanceTo(to);
        int bestAt = 0;

        // What lies on a shelf can be seen but not stood beside, and nobody has to search the whole town to find that out.
        while (open.TryDequeue(out (int X, int Y, int Z) at, out _) && done.Count < most && (bestLeft > close || done.Count - bestAt < patience))
        {
            if (!done.Add(at))
            {
                continue;
            }

            Vector3 place = places[at];
            float left = place.DistanceTo(to);

            if (left < bestLeft)
            {
                bestLeft = left;
                bestAt = done.Count;
                best = at;
            }

            if (Heading.FlatDistance(place, to) < near && MathF.Abs(place.Y - to.Y) < 2 && ground.Sight(place + new Vector3(0, eyes, 0), to + new Vector3(0, 0.5f, 0)) * place.DistanceTo(to) > place.DistanceTo(to) - 0.6f)
            {
                best = at;
                break;
            }

            foreach ((Vector3 next, bool isJump, float cost) in Around(place))
            {
                (int X, int Y, int Z) key = Key(next);
                float total = costs[at] + cost;

                if (done.Contains(key) || (costs.TryGetValue(key, out float known) && known <= total))
                {
                    continue;
                }

                costs[key] = total;
                places[key] = next;
                before[key] = at;

                if (isJump)
                {
                    jumps.Add(key);
                }
                else
                {
                    jumps.Remove(key);
                }

                open.Enqueue(key, total + next.DistanceTo(to));
            }
        }

        List<(Vector3 Place, bool IsJump)> way = [];

        for ((int X, int Y, int Z) at = best; at != start; at = before[at])
        {
            way.Add((places[at], jumps.Contains(at)));
        }

        way.Reverse();
        return way;
    }

    /// <summary>Tells whether a body gets to a place by walking straight at it.</summary>
    /// <param name="from">Where it begins.</param>
    /// <param name="to">Where it ends.</param>
    /// <returns>Whether nothing is in the way.</returns>
    public bool IsOpen(Vector3 from, Vector3 to)
    {
        Vector3 path = Heading.Flat(to - from);
        int steps = Math.Max((int)MathF.Ceiling(path.Length() / 0.4f), 1);
        Vector3 place = from;

        for (int index = 1; index <= steps; index++)
        {
            Vector3 next = place + (path / steps);
            Vector3 moved = ground.Move(place, next, radius, Tuning.PlayerHeight, 0.5f, false);
            float floor = ground.Floor(moved with { Y = place.Y }, 0.5f);

            if (Heading.FlatDistance(moved, next) > 0.05f || MathF.Abs(floor - place.Y) > step || ground.IsDeep(moved with { Y = floor }))
            {
                return false;
            }

            place = moved with { Y = floor };
        }

        return MathF.Abs(place.Y - to.Y) < 1.2f;
    }

    // The nearest place to stand for a goal on the water, such as a punt, for which the whole town would be searched in vain.
    private Vector3 Dry(Vector3 goal)
    {
        for (float reach = 0; reach < 4; reach += 0.5f)
        {
            for (int direction = 0; direction < 16; direction++)
            {
                Vector3 place = goal + (Heading.Forward(direction * MathF.Tau / 16) * reach);
                float floor = ground.Floor(place, 2);

                if (float.IsFinite(floor) && !ground.IsDeep(place with { Y = floor }))
                {
                    return place with { Y = floor };
                }
            }
        }

        return goal;
    }

    private (int X, int Y, int Z) Key(Vector3 place)
        => ((int)MathF.Round(place.X / cell), (int)MathF.Round(place.Y / 1.2f), (int)MathF.Round(place.Z / cell));

    private IEnumerable<(Vector3 Next, bool IsJump, float Cost)> Around(Vector3 place)
    {
        for (int direction = 0; direction < 24; direction++)
        {
            float angle = direction * MathF.Tau / 24;
            Vector3 way = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            float length = direction % 6 == 0 ? cell : cell * 1.4142f;
            Vector3 next = place + (way * length);

            // Steps are taken in eight directions, and leaps in as many again between them, since a board is narrow.
            if (direction % 3 != 0)
            {
                if (ground.Floor(next, 0.5f) >= place.Y - step)
                {
                    continue;
                }

                if (Leap(place, way, length) is { } between)
                {
                    yield return between;
                }

                continue;
            }

            Vector3 moved = ground.Move(place, next, radius, Tuning.PlayerHeight, 0.5f, false);
            bool isFree = Heading.FlatDistance(moved, next) < cell * 0.45f;

            // Walls push a body along, which is how it finds through a door.
            if (isFree)
            {
                next = new Vector3(moved.X, place.Y, moved.Z);
            }

            float floor = ground.Floor(next, 0.5f);

            if (isFree && !ground.IsDeep(next) && MathF.Abs(floor - place.Y) < step)
            {
                yield return (next with { Y = floor }, false, length);
                continue;
            }

            if (isFree && floor < place.Y && place.Y - floor < drop && !ground.IsDeep(next))
            {
                yield return (next with { Y = floor }, false, length + 1);
            }

            if (Leap(place, way, length) is { } over)
            {
                yield return over;
            }
        }
    }

    // Up onto something, or over a gap.
    private (Vector3 Next, bool IsJump, float Cost)? Leap(Vector3 place, Vector3 way, float length)
    {
        float floor = ground.Floor(place + (way * length), 0.5f);

        for (float reach = length; reach <= leap; reach += cell * 0.5f)
        {
            Vector3 far = place + (way * reach);
            float top = ground.Floor(far, hop);

            if (float.IsFinite(top) && !ground.IsDeep(far with { Y = top }) && top - place.Y < hop && top - place.Y > -2.4f && (top > floor + 0.3f || reach > length) && IsClear(place, far with { Y = top }))
            {
                return (far with { Y = top }, true, reach + 4);
            }
        }

        return null;
    }

    // Whether nothing stands in the way of a body that rises as high as it can jump and comes down in the other place.
    private bool IsClear(Vector3 from, Vector3 to)
    {
        float height = MathF.Min(MathF.Max(from.Y, to.Y) + 0.3f, from.Y + hop + 0.1f);
        Vector3 start = new(from.X, height, from.Z);
        Vector3 end = new(to.X, height, to.Z);
        Vector3 place = start;
        int steps = Math.Max((int)MathF.Ceiling(Heading.FlatDistance(from, to) / 0.4f), 1);

        for (int index = 1; index <= steps; index++)
        {
            place = ground.Move(place, start.Lerp(end, index / (float)steps), radius, Tuning.PlayerHeight, 0, false);
        }

        return Heading.FlatDistance(place, to) < 0.2f;
    }
}
