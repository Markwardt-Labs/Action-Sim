namespace Markwardt.LingeringSky;

/// <summary>
/// The Planks: level walks at a few heights between platforms, with a short flight of steps wherever two heights meet, the platforms
/// the houses stand on, and one rail along every edge that nothing else joins.
/// </summary>
/// <param name="map">The map of the town.</param>
/// <param name="terrain">The land below.</param>
internal sealed class PierPlan(TownMap map, Terrain terrain)
{
    private readonly float broad = 1.15f;
    private readonly float hub = 1.7f;
    private readonly float landing = 1.3f;
    private readonly float steepness = 2.1f;
    private readonly float railHeight = 0.95f;
    private readonly float inset = 0.06f;
    private readonly float lowest = 1;
    private readonly Dictionary<string, Vector2> hubs = new()
    {
        ["shore west"] = new(-60, 27.4f),
        ["west"] = new(-58.5f, 40.5f),
        ["far west"] = new(-63, 53),
        ["south west"] = new(-58.5f, 64.5f),
        ["south"] = new(-48.5f, 72.5f),
        ["end"] = new(-37.5f, 71),
        ["middle"] = new(-43, 43.5f),
        ["east"] = new(-26.5f, 40.5f),
        ["shore middle"] = new(-27.5f, 25),
        ["cross"] = new(-31, 51.5f),
        ["south east"] = new(-27.5f, 65.5f),
        ["high"] = new(-47.5f, 57.5f),
        ["far east"] = new(-15.5f, 55.5f),
        ["corner"] = new(-7.5f, 49),
        ["low"] = new(-9.5f, 35.5f),
        ["shore east"] = new(-13, 20.4f)
    };

    private readonly Dictionary<string, float> levels = new()
    {
        ["west"] = 2.2f,
        ["far west"] = 3,
        ["south west"] = 3,
        ["south"] = 3.6f,
        ["end"] = 3.6f,
        ["middle"] = 2.8f,
        ["east"] = 2.2f,
        ["cross"] = 3.6f,
        ["south east"] = 3.6f,
        ["high"] = 4.2f,
        ["far east"] = 2.8f,
        ["corner"] = 2.2f,
        ["low"] = 1.8f
    };

    private readonly (string From, string To)[] walks =
    [
        ("shore west", "west"), ("west", "far west"), ("far west", "south west"), ("south west", "south"), ("south", "end"), ("shore middle", "east"), ("east", "cross"),
        ("cross", "south east"), ("west", "middle"), ("middle", "east"), ("far west", "high"), ("high", "cross"), ("cross", "far east"), ("far east", "corner"), ("corner", "low"),
        ("low", "shore east")
    ];

    /// <summary>Gets a place on one of the platforms.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="x">How far east of its middle.</param>
    /// <param name="z">How far south of its middle.</param>
    /// <returns>The place.</returns>
    public Vector3 At(string name, float x = 0, float z = 0)
        => new(hubs[name].X + x, Level(name), hubs[name].Y + z);

    /// <summary>Lays the walks, the platforms between them and the stage a punt lands at.</summary>
    /// <returns>The decks.</returns>
    public IEnumerable<Deck> Walks()
    {
        foreach ((string from, string to) in walks)
        {
            foreach (Deck deck in Walk(from, to))
            {
                yield return deck;
            }
        }

        foreach (string name in hubs.Keys)
        {
            float half = Half(name);
            yield return new Deck(At(name, 0, -half), At(name, 0, half), half * 2);
        }

        Vector3 top = At("end");
        Vector3 stage = new(-33.2f, 0.76f, 79.6f);
        Vector3 way = Heading.Flat(stage - top).Normalized();
        yield return new Deck(top + (way * 1.3f), top + (way * 2.6f), 2);
        yield return new Deck(top + (way * 2.6f), stage + (way * 0.3f), 2, DeckKind.Flight);
        yield return new Deck(stage, new Vector3(-30, 0.76f, 84.6f), 2.6f);
    }

    /// <summary>Lays the platforms the houses stand on and the boards from their doors to the walk.</summary>
    /// <param name="houses">The houses on stilts.</param>
    /// <param name="main">The walks.</param>
    /// <returns>The decks.</returns>
    public IEnumerable<Deck> Porches(IEnumerable<Building> houses, IReadOnlyList<Deck> main)
    {
        foreach (Building house in houses)
        {
            float level = house.Place.Y - 0.02f;
            Vector2 half = house.Half + house.Apron;
            Vector3 left = house.At(-half.X - 0.12f, 0, house.Front * 0.62f) with { Y = level };
            Vector3 right = house.At(half.X + 0.12f, 0, house.Front * 0.62f) with { Y = level };
            yield return new Deck(left, right, (half.Y * 2) + 1.5f);

            foreach (Rect2 stage in house.Home?.Stages ?? [])
            {
                Vector2 middle = stage.GetCenter();
                yield return new Deck(house.Set(stage.Position.X, 0, middle.Y) with { Y = level }, house.Set(stage.End.X, 0, middle.Y) with { Y = level }, stage.Size.Y);
            }

            Vector3 door = house.Doorstep(house.Apron.Y + 1) with { Y = level };
            Vector3 walk = Nearest(main, new Vector2(door.X, door.Z));
            float gap = Heading.FlatDistance(door, walk);

            // Whoever built higher than the walk needs steps, down from the edge of their own boards.
            if (level - walk.Y > 0.1f)
            {
                Vector3 edge = house.Doorstep(house.Apron.Y + 1.3f) with { Y = level };
                Vector3 way = Heading.Flat(walk - edge).Normalized();
                yield return new Deck(edge, (edge + (way * MathF.Max(gap - 0.3f, 1.6f))) with { Y = walk.Y }, 1.7f, DeckKind.Flight);
            }
            else if (gap > 0.6f)
            {
                yield return new Deck(door, door.Lerp(walk, MathF.Max(gap - 0.3f, 0.5f) / gap), 1.7f);
            }
        }
    }

    /// <summary>Finds the nearest place on a level walk.</summary>
    /// <param name="decks">The walks.</param>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>The nearest place on the middle line of one.</returns>
    public Vector3 Nearest(IEnumerable<Deck> decks, Vector2 place)
        => decks.Where(deck => deck.Kind == DeckKind.Boards && MathF.Abs(deck.From.Y - deck.To.Y) < 0.01f).Select(deck => Closest(deck, place)).MinBy(point => place.DistanceTo(new Vector2(point.X, point.Z)));

    /// <summary>Puts a rail along every edge that leads into the water and that no other deck, no house and no land joins.</summary>
    /// <param name="decks">All decks of the quarter.</param>
    /// <param name="houses">The houses on it.</param>
    /// <returns>The rails.</returns>
    public IEnumerable<Run> Rails(IReadOnlyList<Deck> decks, IReadOnlyList<Building> houses)
    {
        List<(Vector3 From, Vector3 To)> rails = [];
        Solid[] walls = [.. houses.SelectMany(house => house.Solids()).Where(solid => solid.Shape == SolidTop.Flat)];

        for (int index = 0; index < decks.Count; index++)
        {
            Deck deck = decks[index];

            foreach ((Vector3 from, Vector3 to, Vector3 outward) in Edges(deck))
            {
                rails.AddRange(Open(index, from, to, outward, decks, walls));
            }
        }

        // Where two of them meet they share a post.
        Vector3[] ends = [.. rails.SelectMany(rail => new[] { rail.From, rail.To })];
        Vector3 Joined(Vector3 end)
        {
            Vector3[] near = [.. ends.Where(other => Heading.FlatDistance(other, end) < 0.42f && MathF.Abs(other.Y - end.Y) < 0.4f)];
            return near.Aggregate(Vector3.Zero, (sum, other) => sum + other) / near.Length;
        }

        foreach ((Vector3 from, Vector3 to) in rails)
        {
            (Vector3 near, Vector3 far) = (Joined(from), Joined(to));

            if (Heading.FlatDistance(near, far) > 0.4f)
            {
                yield return new Run(RunKind.Rail, [near + new Vector3(0, railHeight, 0), far + new Vector3(0, railHeight, 0)], railHeight, 0.12f);
            }
        }
    }

    private float Half(string name)
        => levels.ContainsKey(name) ? hub : landing;

    // A landing lies just above the highest of the land below it.
    private float Level(string name)
        => levels.TryGetValue(name, out float level) ? level : Enumerable.Range(0, 25).Max(index => terrain.Height(hubs[name].X + (((index % 5) - 2) * 0.5f * landing), hubs[name].Y + (((index / 5) - 2) * 0.5f * landing))) + 0.05f;

    private IEnumerable<Deck> Walk(string from, string to)
    {
        (Vector3 start, Vector3 end) = (At(from), At(to));
        Vector3 way = Heading.Flat(end - start).Normalized();
        float length = Heading.FlatDistance(start, end);
        (float into, float clear) = Rim(way, Half(from));
        (float farInto, float farClear) = Rim(way, Half(to));
        float rise = end.Y - start.Y;
        Vector3 At2(float along, float level)
            => (start + (way * along)) with { Y = level };

        if (MathF.Abs(rise) < 0.02f)
        {
            yield return new Deck(At2(into, start.Y), At2(length - farInto, start.Y), broad * 2);
            yield break;
        }

        // The flight goes to the end that is further from a door.
        float run = MathF.Max(MathF.Abs(rise) * steepness, 0.8f);
        Vector2 one = Flat(At2(clear + (run * 0.5f), 0));
        Vector2 other = Flat(At2(length - farClear - (run * 0.5f), 0));
        bool isFirst = !levels.ContainsKey(to) || (levels.ContainsKey(from) && Quiet(one) > Quiet(other));

        if (isFirst)
        {
            yield return new Deck(At2(into, start.Y), At2(clear, start.Y), broad * 2);
            yield return new Deck(At2(clear, start.Y), At2(clear + run, end.Y), broad * 2, DeckKind.Flight);
            yield return new Deck(At2(clear + run, end.Y), At2(length - farInto, end.Y), broad * 2);
        }
        else
        {
            yield return new Deck(At2(into, start.Y), At2(length - farClear - run, start.Y), broad * 2);
            yield return new Deck(At2(length - farClear - run, start.Y), At2(length - farClear, end.Y), broad * 2, DeckKind.Flight);
            yield return new Deck(At2(length - farClear, end.Y), At2(length - farInto, end.Y), broad * 2);
        }
    }

    // How far from the middle of a platform a walk still lies on it with its whole width, and where all of it is off.
    private (float Into, float Clear) Rim(Vector3 way, float half)
    {
        Vector3 side = new(way.Z * broad, 0, -way.X * broad);
        bool IsOver(Vector3 place)
            => MathF.Abs(place.X) <= half && MathF.Abs(place.Z) <= half;

        float into = 0;
        float clear = 0;

        for (float along = 0; along < half * 3; along += 0.05f)
        {
            Vector3 middle = way * along;
            into = IsOver(middle + side) && IsOver(middle - side) ? along : into;
            clear = IsOver(middle + side) || IsOver(middle - side) || IsOver(middle) ? along + 0.05f : clear;
        }

        return (into, clear);
    }

    private float Quiet(Vector2 place)
        => map.Houses.Where(plot => plot.Middle.Y > 30).Min(plot => (plot.Middle + (new Vector2(MathF.Sin(plot.Yaw), MathF.Cos(plot.Yaw)) * plot.Front * (plot.Half.Y + 1))).DistanceTo(place));

    private Vector2 Flat(Vector3 place)
        => new(place.X, place.Z);

    private Vector3 Closest(Deck deck, Vector2 place)
    {
        Vector2 from = Flat(deck.From);
        Vector2 way = Flat(deck.To) - from;
        return deck.From.Lerp(deck.To, Math.Clamp((place - from).Dot(way) / way.LengthSquared(), 0, 1));
    }

    private IEnumerable<(Vector3 From, Vector3 To, Vector3 Outward)> Edges(Deck deck)
    {
        Vector3 way = Heading.Flat(deck.To - deck.From).Normalized();
        Vector3 side = new(way.Z, 0, -way.X);
        float half = deck.Width * 0.5f;
        yield return (deck.From + (side * half), deck.To + (side * half), side);
        yield return (deck.To - (side * half), deck.From - (side * half), -side);

        if (deck.Kind == DeckKind.Boards)
        {
            yield return (deck.From - (side * half), deck.From + (side * half), -way);
            yield return (deck.To + (side * half), deck.To - (side * half), way);
        }
    }

    // The stretches of an edge that nothing joins.
    private IEnumerable<(Vector3 From, Vector3 To)> Open(int number, Vector3 from, Vector3 to, Vector3 outward, IReadOnlyList<Deck> decks, IReadOnlyList<Solid> walls)
    {
        float length = Heading.FlatDistance(from, to);
        int count = Math.Max((int)MathF.Ceiling(length / 0.05f), 1);
        int first = -1;

        bool IsOpen(int step)
        {
            Vector3 edge = from.Lerp(to, step / (float)count);
            Vector3 beyond = edge + (outward * 0.14f);
            return edge.Y > lowest
                && terrain.Height(beyond.X, beyond.Z) < edge.Y - 0.45f
                && !Enumerable.Range(0, decks.Count).Any(other => other != number && (Covers(decks[other], beyond) || Covers(decks[other], edge - (outward * 0.03f))))
                && !walls.Any(wall => IsIn(wall, edge) || IsIn(wall, beyond));
        }

        for (int step = 0; step <= count + 1; step++)
        {
            bool isOpen = step <= count && IsOpen(step);

            if (isOpen && first < 0)
            {
                first = step;
            }
            else if (!isOpen && first >= 0)
            {
                if ((step - 1 - first) * length / count > 0.4f)
                {
                    yield return (from.Lerp(to, first / (float)count) - (outward * inset), from.Lerp(to, (step - 1) / (float)count) - (outward * inset));
                }

                first = -1;
            }
        }
    }

    private bool Covers(Deck deck, Vector3 place)
    {
        Vector3 way = Heading.Flat(deck.To - deck.From).Normalized();
        Vector3 off = Heading.Flat(place - deck.From);
        float along = off.Dot(way);
        float aside = off.Dot(new Vector3(way.Z, 0, -way.X));
        float height = Mathf.Lerp(deck.From.Y, deck.To.Y, Math.Clamp(along / deck.Length, 0, 1));
        return along > -0.01f && along < deck.Length + 0.01f && MathF.Abs(aside) < (deck.Width * 0.5f) + 0.01f && MathF.Abs(height - place.Y) < 0.7f;
    }

    private bool IsIn(Solid wall, Vector3 place)
        => wall.Bottom < place.Y + 0.5f && wall.Top > place.Y + 0.5f && wall.Covers(wall.Local(place.X, place.Z), 0.1f);
}
