namespace Markwardt.LingeringSky;

/// <summary>
/// Woods too thick to walk through. How far a place is behind their edge is kept on a grid, and what stops a body stands along one
/// line of equal depth, from which the undergrowth is planted as well, so that nobody is stopped by anything that is not seen.
/// </summary>
internal sealed record Forest
{
    private readonly float cell = 1;
    private readonly float thickness = 1.3f;
    private readonly Vector2 corner;
    private readonly int columns;
    private readonly int rows;
    private readonly float[] depths;

    /// <summary>Lets woods grow.</summary>
    /// <param name="area">The land they may lie on.</param>
    /// <param name="depth">Tells how far behind their edge a place is, negative in front of it.</param>
    public Forest(Rect2 area, Func<Vector2, float> depth)
    {
        corner = area.Position;
        columns = (int)(area.Size.X / cell) + 1;
        rows = (int)(area.Size.Y / cell) + 1;
        depths = new float[columns * rows];
        Parallel.For(0, rows, row =>
        {
            for (int column = 0; column < columns; column++)
            {
                depths[(row * columns) + column] = depth(corner + (new Vector2(column, row) * cell));
            }
        });
    }

    /// <summary>What grows there.</summary>
    public IReadOnlyList<PlantPlan> Plants { get; init; } = [];

    /// <summary>The middles of what stops a body, and how high the ground is there.</summary>
    public IReadOnlyList<Vector3> Posts { get; init; } = [];

    /// <summary>Tells how far behind the edge a place is.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>The depth in meters, negative in front of the edge.</returns>
    public float Depth(Vector2 place)
    {
        Vector2 at = ((place - corner) / cell).Clamp(Vector2.Zero, new Vector2(columns - 1.001f, rows - 1.001f));
        (int left, int near) = ((int)at.X, (int)at.Y);
        (float across, float along) = (at.X - left, at.Y - near);
        float first = Mathf.Lerp(Point(left, near), Point(left + 1, near), across);
        return Mathf.Lerp(first, Mathf.Lerp(Point(left, near + 1), Point(left + 1, near + 1), across), along);
    }

    /// <summary>Tells which way leads out of the woods.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>The direction, or nothing where all are alike.</returns>
    public Vector2 Outward(Vector2 place)
        => new Vector2(Depth(place - new Vector2(cell, 0)) - Depth(place + new Vector2(cell, 0)), Depth(place - new Vector2(0, cell)) - Depth(place + new Vector2(0, cell))).Normalized();

    /// <summary>Finds points along the line where the woods have a depth.</summary>
    /// <param name="depth">The depth.</param>
    /// <param name="spacing">How near to each other two points may be. No gap is wider than twice that and a cell of the grid.</param>
    /// <returns>The points, as X and Z.</returns>
    public IReadOnlyList<Vector2> Line(float depth, float spacing)
    {
        List<Vector2> found = [];
        Dictionary<Vector2I, List<Vector2>> near = [];

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float own = Point(column, row) - depth;

                foreach (Vector2I way in new[] { Vector2I.Right, Vector2I.Down })
                {
                    if (column + way.X >= columns || row + way.Y >= rows)
                    {
                        continue;
                    }

                    float next = Point(column + way.X, row + way.Y) - depth;

                    if (own < 0 != next < 0)
                    {
                        Offer(corner + ((new Vector2(column, row) + (new Vector2(way.X, way.Y) * (own / (own - next)))) * cell));
                    }
                }
            }
        }

        return found;

        void Offer(Vector2 point)
        {
            Vector2I key = new((int)MathF.Floor(point.X / spacing), (int)MathF.Floor(point.Y / spacing));

            for (int index = 0; index < 9; index++)
            {
                if (near.TryGetValue(key + new Vector2I((index % 3) - 1, (index / 3) - 1), out List<Vector2>? others) && others.Any(other => other.DistanceSquaredTo(point) < spacing * spacing))
                {
                    return;
                }
            }

            if (!near.TryGetValue(key, out List<Vector2>? own))
            {
                own = [];
                near.Add(key, own);
            }

            own.Add(point);
            found.Add(point);
        }
    }

    /// <summary>Gets what stops a body, higher than anybody jumps. The camera, sight and shots pass.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
        => Posts.Select(post => new Solid { Middle = new Vector2(post.X, post.Z), Half = new Vector2(thickness, 0), IsRound = true, Bottom = post.Y - 4, Top = post.Y + 16, Surface = Surface.Grass, IsLow = true });

    private float Point(int column, int row)
        => depths[(row * columns) + column];
}
