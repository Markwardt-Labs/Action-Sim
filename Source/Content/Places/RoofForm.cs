namespace Markwardt.LingeringSky;

/// <summary>
/// A roof as a handful of slopes, of which the lowest counts at every place. Whoever stands on it and whoever draws it reckon with the
/// same slopes, so that both agree whatever its shape is.
/// </summary>
/// <param name="Area">What it covers at most, as X and Z.</param>
/// <param name="Slopes">For each slope how much it rises along X, its height over the middle, and how much it rises along Z.</param>
internal sealed record RoofForm(Rect2 Area, IReadOnlyList<Vector3> Slopes)
{
    private readonly float least = 0.02f;

    /// <summary>The height of its highest point above its foot.</summary>
    public float Rise => Faces().SelectMany(face => face.Corners.Select(face.At)).DefaultIfEmpty(0).Max();

    /// <summary>Gets its height over a place.</summary>
    /// <param name="place">The place as X and Z.</param>
    /// <returns>The height above its foot, below zero where it does not reach.</returns>
    public float At(Vector2 place)
    {
        float lowest = float.PositiveInfinity;

        for (int index = 0; index < Slopes.Count; index++)
        {
            Vector3 slope = Slopes[index];
            lowest = MathF.Min(lowest, (slope.X * place.X) + slope.Y + (slope.Z * place.Y));
        }

        return lowest;
    }

    /// <summary>Gets a part of it, seen from the middle of that part.</summary>
    /// <param name="part">The part as X and Z.</param>
    /// <returns>The part.</returns>
    public RoofForm Within(Rect2 part)
    {
        Vector2 middle = part.GetCenter();
        return new RoofForm(new Rect2(part.Position - middle, part.Size), [.. Slopes.Select(slope => slope with { Y = (slope.X * middle.X) + slope.Y + (slope.Z * middle.Y) })]);
    }

    /// <summary>Cuts it into its flat sides.</summary>
    /// <returns>The sides that show anywhere.</returns>
    public IEnumerable<RoofFace> Faces()
    {
        for (int index = 0; index < Slopes.Count; index++)
        {
            List<Vector2> corners = [Area.Position, new(Area.End.X, Area.Position.Y), Area.End, new(Area.Position.X, Area.End.Y)];
            Vector3 own = Slopes[index];
            corners = Cut(corners, own);

            for (int other = 0; other < Slopes.Count; other++)
            {
                if (other != index)
                {
                    corners = Cut(corners, Slopes[other] - own);
                }
            }

            if (Size(corners) > least)
            {
                yield return new RoofFace(corners, own);
            }
        }
    }

    // Keeps the part of an outline over which a slope is above zero.
    private List<Vector2> Cut(List<Vector2> corners, Vector3 slope)
    {
        List<Vector2> kept = [];

        for (int index = 0; index < corners.Count; index++)
        {
            Vector2 corner = corners[index];
            Vector2 next = corners[(index + 1) % corners.Count];
            float here = (slope.X * corner.X) + slope.Y + (slope.Z * corner.Y);
            float there = (slope.X * next.X) + slope.Y + (slope.Z * next.Y);

            if (here >= -0.0001f)
            {
                kept.Add(corner);
            }

            if ((here > 0.0001f && there < -0.0001f) || (here < -0.0001f && there > 0.0001f))
            {
                kept.Add(corner.Lerp(next, here / (here - there)));
            }
        }

        return kept;
    }

    private float Size(List<Vector2> corners)
        => MathF.Abs(Enumerable.Range(0, corners.Count).Sum(index => corners[index].Cross(corners[(index + 1) % corners.Count]))) * 0.5f;
}
