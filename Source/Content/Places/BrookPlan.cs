namespace Markwardt.LingeringSky;

/// <summary>The Thread: the bed it has cut, the bridges over it, the culvert it takes below Low Street, and the walls that keep people out of it.</summary>
/// <param name="map">The map of the town.</param>
internal sealed class BrookPlan(TownMap map)
{
    private readonly Outline stream = new(map.Stream, false);
    private readonly float mouth = 4;
    private readonly float bank = 3.3f;
    private readonly float deep = 1.15f;
    private readonly float tall = 14;

    // How far along the stream goes underground.
    private float End
    {
        get
        {
            float along = stream.Length;

            while (stream.At(along).Place.Y > mouth)
            {
                along -= 0.1f;
            }

            return along;
        }
    }

    /// <summary>Cuts its bed, which runs down to the mere and never up, whatever the land beside it does.</summary>
    /// <param name="land">The land.</param>
    public void Carve(LandShaper land)
    {
        float end = End;
        int count = (int)MathF.Ceiling(end) + 1;
        float[] bed = new float[count];
        float least = float.PositiveInfinity;

        for (int index = 0; index < count; index++)
        {
            least = MathF.Min(least, land.Height(stream.At(index).Place) - deep);
            bed[index] = least;
        }

        land.Shape((place, height) =>
        {
            (float distance, float along) = stream.Nearest(place);
            return distance > 4 || along > end ? height : MathF.Min(height, Mathf.Lerp(bed[Math.Clamp((int)along, 0, count - 1)], height, land.Ease((distance - 1.1f) / 2.1f)));
        });
        land.Pave(Surface.Wet, (place, _) => stream.Nearest(place) is (float distance, float along) && distance < 1.5f && along < end);
    }

    /// <summary>Lays a bridge wherever a lane crosses.</summary>
    /// <param name="terrain">The land.</param>
    /// <returns>The bridges, the wide one of stone in three pieces.</returns>
    public IEnumerable<Deck> Bridges(Terrain terrain)
    {
        foreach ((IReadOnlyList<Vector2> lane, float width, DeckKind kind) in new[] { (map.LongLane, 4.4f, DeckKind.Bridge), (map.WashLane, 2.6f, DeckKind.Boards), (map.OrchardLane, 2.4f, DeckKind.Boards) })
        {
            (Vector2 middle, Vector2 way, float half) = Crossing(lane);
            half += kind == DeckKind.Bridge ? 0 : 0.5f;
            Vector3 near = On(terrain, middle - (way * half), kind == DeckKind.Bridge ? 0.02f : 0);
            Vector3 far = On(terrain, middle + (way * half), kind == DeckKind.Bridge ? 0.02f : 0);
            Deck whole = new(near, far, width, kind) { HasLeftRail = true, HasRightRail = true };

            if (kind != DeckKind.Bridge)
            {
                yield return whole;
                continue;
            }

            Vector3 rise = new(0, 0.26f, 0);
            Vector3 first = near.Lerp(far, 0.32f) + rise;
            Vector3 last = near.Lerp(far, 0.68f) + rise;
            yield return whole with { To = first };
            yield return whole with { From = first, To = last };
            yield return whole with { From = last };
        }
    }

    /// <summary>Builds the wall in which the stream goes underground.</summary>
    /// <param name="terrain">The land.</param>
    /// <returns>The wall.</returns>
    public Run Headwall(Terrain terrain)
    {
        (Vector2 place, Vector2 way) = stream.At(End);
        Vector2 side = new Vector2(-way.Y, way.X) * (bank + 0.1f);
        float bed = terrain.Height(stream.At(End - 1.5f).Place.X, stream.At(End - 1.5f).Place.Y);
        float top = MathF.Max(terrain.Height(place.X + side.X, place.Y + side.Y), terrain.Height(place.X - side.X, place.Y - side.Y)) + 0.5f;
        return new Run(RunKind.Headwall, [new Vector3(place.X - side.X, top, place.Y - side.Y), new Vector3(place.X + side.X, top, place.Y + side.Y)], top - bed + 0.4f, 0.8f);
    }

    /// <summary>Puts up what nobody sees and nobody gets over: a wall along both banks, open only at the bridges, and one along both sides of every bridge.</summary>
    /// <param name="terrain">The land.</param>
    /// <param name="bridges">The bridges.</param>
    /// <param name="houses">The houses, whose own walls do where they stand in the water.</param>
    /// <returns>The walls.</returns>
    public IEnumerable<Solid> Banks(Terrain terrain, IReadOnlyList<Deck> bridges, IReadOnlyList<Building> houses)
    {
        float end = End;
        float step = 0.2f;
        int most = 14;

        foreach (int side in new[] { -1, 1 })
        {
            Vector2? first = null;
            Vector2 last = Vector2.Zero;
            int count = 0;

            for (float along = 0; along <= end + step; along += step)
            {
                (Vector2 place, Vector2 way) = stream.At(MathF.Min(along, end));
                Vector2 point = place + (new Vector2(-way.Y, way.X) * side * bank);
                bool isOpen = along <= end && !bridges.Any(bridge => IsOver(bridge, point)) && !houses.Any(house => house.Solids().First().Covers(house.Solids().First().Local(point.X, point.Y), -0.3f));

                if (isOpen && first is null)
                {
                    (first, count) = (point, 0);
                }

                if (first is { } start && (!isOpen || count == most))
                {
                    yield return Wall(terrain, start, last, 0.25f);
                    first = isOpen ? last : null;
                    count = 0;
                }

                last = point;
                count++;
            }
        }

        foreach (Deck bridge in bridges)
        {
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 from = bridge.At(0, side * ((bridge.Width * 0.5f) - 0.06f));
                Vector3 to = bridge.At(1, side * ((bridge.Width * 0.5f) - 0.06f));
                yield return Wall(terrain, new Vector2(from.X, from.Z), new Vector2(to.X, to.Z), 0);
            }
        }
    }

    // Where a lane meets the stream, the way the lane goes there, and how far a bridge has to reach to lie on both banks.
    private (Vector2 Middle, Vector2 Way, float Half) Crossing(IReadOnlyList<Vector2> lane)
    {
        for (int index = 0; index + 1 < lane.Count; index++)
        {
            for (int other = 0; other + 1 < map.Stream.Count; other++)
            {
                if (Geometry2D.SegmentIntersectsSegment(lane[index], lane[index + 1], map.Stream[other], map.Stream[other + 1]) is { VariantType: Variant.Type.Vector2 } met)
                {
                    Vector2 way = (lane[index + 1] - lane[index]).Normalized();
                    Vector2 flow = (map.Stream[other + 1] - map.Stream[other]).Normalized();
                    return (met.AsVector2(), way, (bank + 0.45f) / MathF.Abs(way.Cross(flow)));
                }
            }
        }

        throw new InvalidOperationException("The lane does not cross the stream.");
    }

    private bool IsOver(Deck bridge, Vector2 place)
    {
        Vector3 off = new Vector3(place.X, 0, place.Y) - Heading.Flat(bridge.From);
        Vector3 way = Heading.Flat(bridge.To - bridge.From).Normalized();
        float along = off.Dot(way);
        return along > -0.2f && along < bridge.Length + 0.2f && MathF.Abs(off.Dot(new Vector3(way.Z, 0, -way.X))) < bridge.Width * 0.5f;
    }

    private Vector3 On(Terrain terrain, Vector2 place, float above)
        => new(place.X, terrain.Height(place.X, place.Y) + above, place.Y);

    private Solid Wall(Terrain terrain, Vector2 from, Vector2 to, float beyond)
    {
        Vector2 middle = (from + to) * 0.5f;
        Vector2 way = to - from;
        float level = terrain.Height(middle.X, middle.Y);
        return new Solid { Middle = middle, Half = new Vector2((way.Length() * 0.5f) + beyond, 0.06f), Yaw = MathF.Atan2(-way.Y, way.X), Bottom = level - 4, Top = level + tall, IsLow = true };
    }
}
