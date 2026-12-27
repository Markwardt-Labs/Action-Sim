namespace Markwardt.LingeringSky;

/// <summary>The lie of the land: heights on a grid with even slopes in between.</summary>
/// <param name="corner">The corner of the grid with the least X and Z.</param>
/// <param name="cell">The distance between two points of the grid.</param>
/// <param name="columns">The number of points along X.</param>
/// <param name="rows">The number of points along Z.</param>
/// <param name="heights">The heights, row by row.</param>
/// <param name="surfaces">What the ground is made of at each point.</param>
internal sealed class Terrain(Vector2 corner, float cell, int columns, int rows, float[] heights, Surface[] surfaces)
{
    /// <summary>The corner of the grid with the least X and Z.</summary>
    public Vector2 Corner => corner;

    /// <summary>The distance between two points of the grid.</summary>
    public float Cell => cell;

    /// <summary>The number of points along X.</summary>
    public int Columns => columns;

    /// <summary>The number of points along Z.</summary>
    public int Rows => rows;

    /// <summary>Gets the height of a point of the grid.</summary>
    /// <param name="column">Which point along X. One beyond the edge counts as the edge.</param>
    /// <param name="row">Which point along Z. One beyond the edge counts as the edge.</param>
    /// <returns>The height.</returns>
    public float Point(int column, int row)
        => heights[(Math.Clamp(row, 0, rows - 1) * columns) + Math.Clamp(column, 0, columns - 1)];

    /// <summary>Gets the height at a place.</summary>
    /// <param name="x">X.</param>
    /// <param name="z">Z.</param>
    /// <returns>The height.</returns>
    public float Height(float x, float z)
    {
        float column = (x - corner.X) / cell;
        float row = (z - corner.Y) / cell;
        int left = (int)MathF.Floor(column);
        int near = (int)MathF.Floor(row);
        float right = column - left;
        float far = row - near;
        float first = (Point(left, near) * (1 - right)) + (Point(left + 1, near) * right);
        float second = (Point(left, near + 1) * (1 - right)) + (Point(left + 1, near + 1) * right);
        return (first * (1 - far)) + (second * far);
    }

    /// <summary>Tells what the ground is made of at a place.</summary>
    /// <param name="x">X.</param>
    /// <param name="z">Z.</param>
    /// <returns>The surface.</returns>
    public Surface SurfaceAt(float x, float z)
    {
        int column = Math.Clamp((int)MathF.Round((x - corner.X) / cell), 0, columns - 1);
        int row = Math.Clamp((int)MathF.Round((z - corner.Y) / cell), 0, rows - 1);
        return surfaces[(row * columns) + column];
    }
}
