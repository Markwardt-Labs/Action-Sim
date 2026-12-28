namespace Markwardt.LingeringSky;

/// <summary>Shapes the lie of the land on a grid, one stroke after another.</summary>
internal sealed class LandShaper
{
    /// <summary>Starts with level land.</summary>
    /// <param name="corner">The corner with the least X and Z.</param>
    /// <param name="size">The extent along X and Z.</param>
    /// <param name="cell">The distance between two points.</param>
    public LandShaper(Vector2 corner, Vector2 size, float cell)
    {
        this.corner = corner;
        this.cell = cell;
        columns = (int)MathF.Round(size.X / cell) + 1;
        rows = (int)MathF.Round(size.Y / cell) + 1;
        heights = new float[columns * rows];
        surfaces = new Surface[columns * rows];
        Array.Fill(surfaces, Surface.Grass);
    }

    private readonly Vector2 corner;
    private readonly float cell;
    private readonly int columns;
    private readonly int rows;
    private readonly Surface[] surfaces;
    private float[] heights;

    /// <summary>Gives every point a new height.</summary>
    /// <param name="shape">Tells the height at a place from the one it has.</param>
    public void Shape(Func<Vector2, float, float> shape)
        => Shape(new Rect2(corner, new Vector2(columns, rows) * cell), shape);

    /// <summary>Says what the ground is made of wherever something holds.</summary>
    /// <param name="surface">The surface.</param>
    /// <param name="holds">Tells whether a place, whose height is given, is made of it.</param>
    public void Pave(Surface surface, Func<Vector2, float, bool> holds)
        => Parallel.For(0, rows, row =>
        {
            for (int column = 0; column < columns; column++)
            {
                int index = (row * columns) + column;

                if (holds(corner + new Vector2(column * cell, row * cell), heights[index]))
                {
                    surfaces[index] = surface;
                }
            }
        });

    /// <summary>Evens the land out.</summary>
    /// <param name="passes">How often every point becomes the mean of itself and its neighbors.</param>
    public void Smooth(int passes)
    {
        for (int pass = 0; pass < passes; pass++)
        {
            float[] next = new float[heights.Length];
            Parallel.For(0, rows, row =>
            {
                for (int column = 0; column < columns; column++)
                {
                    float sum = Point(column, row) * 4;
                    sum += (Point(column - 1, row) + Point(column + 1, row) + Point(column, row - 1) + Point(column, row + 1)) * 2;
                    sum += Point(column - 1, row - 1) + Point(column + 1, row - 1) + Point(column - 1, row + 1) + Point(column + 1, row + 1);
                    next[(row * columns) + column] = sum / 16;
                }
            });
            heights = next;
        }
    }

    /// <summary>Lays a lane so that it does not slope to the side.</summary>
    /// <param name="line">Its course.</param>
    /// <param name="half">Half its width.</param>
    /// <param name="blend">How far to the side it runs out into the land.</param>
    /// <param name="smoothing">Over how many meters of its length it evens out what it runs over.</param>
    public void Grade(Outline line, float half, float blend, float smoothing)
    {
        float step = 1;
        int count = (int)MathF.Ceiling(line.Length / step) + 1;
        float[] raw = [.. Enumerable.Range(0, count).Select(index => Height(line.At(index * step).Place))];
        float[] even = new float[count];
        int reach = (int)(smoothing / step);

        for (int index = 0; index < count; index++)
        {
            int least = Math.Max(0, index - reach);
            int most = Math.Min(count - 1, index + reach);
            int near = Math.Min(index - least, most - index);
            float sum = 0;

            for (int other = index - near; other <= index + near; other++)
            {
                sum += raw[other];
            }

            even[index] = sum / ((near * 2) + 1);
        }

        Shape(line.Bounds.Grow(half + blend), (place, height) =>
        {
            (float distance, float along) = line.Nearest(place);

            if (distance >= half + blend)
            {
                return height;
            }

            float at = along / step;
            int from = Math.Clamp((int)at, 0, count - 1);
            float level = Mathf.Lerp(even[from], even[Math.Min(from + 1, count - 1)], at - from);
            return Mathf.Lerp(level, height, Ease((distance - half) / blend));
        });
    }

    /// <summary>Levels a rectangle.</summary>
    /// <param name="middle">Its middle.</param>
    /// <param name="half">Half its extent along its own X and Z.</param>
    /// <param name="yaw">Which way it is turned.</param>
    /// <param name="level">The height.</param>
    /// <param name="blend">How far around it runs out into the land.</param>
    public void Level(Vector2 middle, Vector2 half, float yaw, float level, float blend)
        => Shape(new Rect2(middle, Vector2.Zero).Grow((half + new Vector2(blend, blend)).Length()), (place, height) =>
        {
            Vector2 from = place - middle;

            if (from.LengthSquared() > (half + new Vector2(blend, blend)).LengthSquared())
            {
                return height;
            }

            Vector2 local = new((from.X * MathF.Cos(yaw)) - (from.Y * MathF.Sin(yaw)), (from.X * MathF.Sin(yaw)) + (from.Y * MathF.Cos(yaw)));
            Vector2 beyond = new(MathF.Max(MathF.Abs(local.X) - half.X, 0), MathF.Max(MathF.Abs(local.Y) - half.Y, 0));
            return Mathf.Lerp(level, height, Ease(beyond.Length() / blend));
        });

    /// <summary>Gets the height at a place as it is so far.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The height.</returns>
    public float Height(Vector2 place)
        => Finish().Height(place.X, place.Y);

    /// <summary>Eases a share in and out.</summary>
    /// <param name="share">The share, of which anything outside zero and one counts as the nearer end.</param>
    /// <returns>The eased share.</returns>
    public float Ease(float share)
    {
        float kept = Math.Clamp(share, 0, 1);
        return kept * kept * (3 - (2 * kept));
    }

    /// <summary>Hands the land over as it is.</summary>
    /// <returns>The terrain, which later strokes do not change.</returns>
    public Terrain Finish()
        => new(corner, cell, columns, rows, heights, surfaces);

    // Most strokes touch a small part of the land, and only that part is gone over.
    private void Shape(Rect2 area, Func<Vector2, float, float> shape)
    {
        float[] next = [.. heights];
        Vector2 least = (area.Position - corner) / cell;
        Vector2 most = (area.End - corner) / cell;
        int left = Math.Max((int)MathF.Floor(least.X) - 1, 0);
        int right = Math.Min((int)MathF.Ceiling(most.X) + 2, columns);
        Parallel.For(Math.Max((int)MathF.Floor(least.Y) - 1, 0), Math.Min((int)MathF.Ceiling(most.Y) + 2, rows), row =>
        {
            for (int column = left; column < right; column++)
            {
                int index = (row * columns) + column;
                next[index] = shape(corner + new Vector2(column * cell, row * cell), heights[index]);
            }
        });
        heights = next;
    }

    private float Point(int column, int row)
        => heights[(Math.Clamp(row, 0, rows - 1) * columns) + Math.Clamp(column, 0, columns - 1)];
}
