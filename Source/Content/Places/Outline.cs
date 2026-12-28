namespace Markwardt.LingeringSky;

/// <summary>A line of points on the map, open like a lane or closed like a shore, that tells how far a place is from it.</summary>
/// <param name="points">Its points, as X and Z.</param>
/// <param name="isClosed">Whether the last point is joined to the first.</param>
internal sealed class Outline(IReadOnlyList<Vector2> points, bool isClosed)
{
    private readonly Vector2[] points = [.. points];

    /// <summary>Its length.</summary>
    public float Length
    {
        get
        {
            float length = 0;

            for (int index = 0; index < Count; index++)
            {
                length += points[index].DistanceTo(points[(index + 1) % points.Length]);
            }

            return length;
        }
    }

    /// <summary>The smallest rectangle around it.</summary>
    public Rect2 Bounds => points.Aggregate(new Rect2(points[0], Vector2.Zero), (bounds, point) => bounds.Expand(point));

    private int Count => isClosed ? points.Length : points.Length - 1;

    /// <summary>Finds the nearest point on the line.</summary>
    /// <param name="place">The place.</param>
    /// <returns>How far away it is and how far along the line, in meters.</returns>
    public (float Distance, float Along) Nearest(Vector2 place)
    {
        float best = float.PositiveInfinity;
        float along = 0;
        float passed = 0;

        for (int index = 0; index < Count; index++)
        {
            Vector2 from = points[index];
            Vector2 way = points[(index + 1) % points.Length] - from;
            float length = way.Length();
            float share = length > 0 ? Math.Clamp((place - from).Dot(way) / (length * length), 0, 1) : 0;
            float distance = place.DistanceSquaredTo(from + (way * share));

            if (distance < best)
            {
                best = distance;
                along = passed + (length * share);
            }

            passed += length;
        }

        return (MathF.Sqrt(best), along);
    }

    /// <summary>Finds how far inside a closed line a place is.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The distance to the line, negative outside.</returns>
    public float Depth(Vector2 place)
    {
        bool isInside = false;

        for (int index = 0, last = points.Length - 1; index < points.Length; last = index++)
        {
            Vector2 one = points[index];
            Vector2 other = points[last];

            if (one.Y > place.Y != other.Y > place.Y && place.X < ((other.X - one.X) * (place.Y - one.Y) / (other.Y - one.Y)) + one.X)
            {
                isInside = !isInside;
            }
        }

        float distance = Nearest(place).Distance;
        return isInside ? distance : -distance;
    }

    /// <summary>Gets the point some way along the line.</summary>
    /// <param name="along">How far, in meters.</param>
    /// <returns>The point and the direction of the line there.</returns>
    public (Vector2 Place, Vector2 Way) At(float along)
    {
        for (int index = 0; index < Count; index++)
        {
            Vector2 from = points[index];
            Vector2 way = points[(index + 1) % points.Length] - from;
            float length = way.Length();

            if (along <= length || index == Count - 1)
            {
                return (from + (way * Math.Clamp(length > 0 ? along / length : 0, 0, 1)), way.Normalized());
            }

            along -= length;
        }

        return (points[0], Vector2.Right);
    }
}
