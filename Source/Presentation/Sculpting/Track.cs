namespace Markwardt.LingeringSky;

/// <summary>A line drawn on a sheet, straight from point to point or curved through them. All its measures are in meters.</summary>
internal sealed class Track
{
    /// <summary>Draws the line.</summary>
    /// <param name="points">The points it goes through.</param>
    /// <param name="isCurved">Whether it is rounded at the points.</param>
    /// <param name="isClosed">Whether it goes on from the last point to the first.</param>
    public Track(IReadOnlyList<Vector2> points, bool isCurved = false, bool isClosed = false)
    {
        int sections = isClosed ? points.Count : points.Count - 1;
        int steps = isCurved && points.Count > 2 ? 6 : 1;
        List<Vector2> line = [points[0]];

        for (int section = 0; section < sections; section++)
        {
            Vector2 from = points[section];
            Vector2 to = points[(section + 1) % points.Count];
            Vector2 before = isClosed ? points[(section + points.Count - 1) % points.Count] : points[Math.Max(section - 1, 0)];
            Vector2 after = isClosed ? points[(section + 2) % points.Count] : points[Math.Min(section + 2, points.Count - 1)];

            for (int step = 1; step <= steps; step++)
            {
                line.Add(steps == 1 ? to : from.CubicInterpolate(to, before, after, (float)step / steps));
            }
        }

        corners = [.. line];
        lengths = new float[corners.Length];
        Reach = new Rect2(corners[0], Vector2.Zero);

        for (int corner = 1; corner < corners.Length; corner++)
        {
            lengths[corner] = lengths[corner - 1] + corners[corner].DistanceTo(corners[corner - 1]);
            Reach = Reach.Expand(corners[corner]);
        }
    }

    private readonly Vector2[] corners;
    private readonly float[] lengths;

    /// <summary>The smallest box around the line.</summary>
    public Rect2 Reach { get; }

    /// <summary>How long the line is.</summary>
    public float Length => lengths[^1];

    /// <summary>Finds the place on the line nearest to a point.</summary>
    /// <param name="x">Where the point is across the sheet.</param>
    /// <param name="y">Where the point is along the sheet.</param>
    /// <returns>How far the point is to one side of the line, less than zero for the other side, and how far along the line the nearest place is.</returns>
    public (float Aside, float Along) Nearest(float x, float y)
    {
        float best = float.MaxValue;
        float along = 0;
        float side = 1;

        for (int corner = 1; corner < corners.Length; corner++)
        {
            Vector2 from = corners[corner - 1];
            float acrossLine = corners[corner].X - from.X;
            float alongLine = corners[corner].Y - from.Y;
            float length = lengths[corner] - lengths[corner - 1];

            if (length <= 0)
            {
                continue;
            }

            float share = Math.Clamp((((x - from.X) * acrossLine) + ((y - from.Y) * alongLine)) / (length * length), 0, 1);
            float missX = x - from.X - (acrossLine * share);
            float missY = y - from.Y - (alongLine * share);
            float distance = (missX * missX) + (missY * missY);

            if (distance < best)
            {
                best = distance;
                along = lengths[corner - 1] + (length * share);
                side = (acrossLine * missY) - (alongLine * missX) >= 0 ? 1 : -1;
            }
        }

        return (MathF.Sqrt(best) * side, along);
    }

    /// <summary>Tells how deep inside a closed line a point is.</summary>
    /// <param name="x">Where the point is across the sheet.</param>
    /// <param name="y">Where the point is along the sheet.</param>
    /// <returns>The distance to the line, less than zero outside of it.</returns>
    public float Depth(float x, float y)
    {
        bool isInside = false;

        for (int corner = 1; corner < corners.Length; corner++)
        {
            Vector2 from = corners[corner - 1];
            Vector2 to = corners[corner];

            if (from.Y > y != to.Y > y && x < from.X + ((to.X - from.X) * (y - from.Y) / (to.Y - from.Y)))
            {
                isInside = !isInside;
            }
        }

        float distance = MathF.Abs(Nearest(x, y).Aside);
        return isInside ? distance : -distance;
    }
}
