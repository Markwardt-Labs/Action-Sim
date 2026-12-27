namespace Markwardt.LingeringSky;

/// <summary>A map of how much of something lies on each place of the ground.</summary>
/// <param name="corner">Its corner with the smallest X and Z.</param>
/// <param name="cell">How many meters a cell of it covers.</param>
/// <param name="columns">How many cells it has along X.</param>
/// <param name="rows">How many cells it has along Z.</param>
internal sealed class GroundMap(Vector2 corner, float cell, int columns, int rows)
{
    private readonly float[] amounts = new float[columns * rows];

    /// <summary>Gets or sets how much lies on a cell.</summary>
    /// <param name="column">The number of the cell along X.</param>
    /// <param name="row">Its number along Z.</param>
    /// <returns>The amount.</returns>
    public float this[int column, int row]
    {
        get => amounts[(row * columns) + column];
        set => amounts[(row * columns) + column] = value;
    }

    /// <summary>Gets how much lies at a place.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>The amount on the nearest cell.</returns>
    public float At(Vector2 place)
        => this[Math.Clamp((int)((place.X - corner.X) / cell), 0, columns - 1), Math.Clamp((int)((place.Y - corner.Y) / cell), 0, rows - 1)];

    /// <summary>Lays something down along a line, where not more of it lies already.</summary>
    /// <param name="points">The line.</param>
    /// <param name="reach">How far from the line anything of it lies.</param>
    /// <param name="amount">How much of it lies at a distance from the line.</param>
    public void Stroke(IReadOnlyList<Vector2> points, float reach, Func<float, float> amount)
    {
        for (int index = 0; index + 1 < points.Count; index++)
        {
            Vector2 from = points[index];
            Vector2 way = points[index + 1] - from;
            float squared = MathF.Max(way.LengthSquared(), 0.0001f);
            Stamp(from.Min(from + way) - new Vector2(reach, reach), from.Max(from + way) + new Vector2(reach, reach), place =>
            {
                float share = Math.Clamp((place - from).Dot(way) / squared, 0, 1);
                float distance = place.DistanceTo(from + (way * share));
                return distance < reach ? amount(distance) : 0;
            });
        }
    }

    /// <summary>Lays something down on and around a box, where not more of it lies already.</summary>
    /// <param name="middle">Its middle.</param>
    /// <param name="yaw">How it is turned.</param>
    /// <param name="half">Half its extent.</param>
    /// <param name="reach">How far around it anything lies.</param>
    /// <param name="amount">How much of it lies at a distance from its edge, which is zero within it.</param>
    public void Box(Vector2 middle, float yaw, Vector2 half, float reach, Func<float, float> amount)
    {
        float round = half.Length() + reach;
        (float sine, float cosine) = MathF.SinCos(yaw);
        Stamp(middle - new Vector2(round, round), middle + new Vector2(round, round), place =>
        {
            Vector2 off = place - middle;
            Vector2 local = new((off.X * cosine) - (off.Y * sine), (off.X * sine) + (off.Y * cosine));
            float distance = new Vector2(MathF.Max(MathF.Abs(local.X) - half.X, 0), MathF.Max(MathF.Abs(local.Y) - half.Y, 0)).Length();
            return distance < reach ? amount(distance) : 0;
        });
    }

    /// <summary>Lays something down around a point, where not more of it lies already.</summary>
    /// <param name="middle">The point.</param>
    /// <param name="reach">How far around it anything lies.</param>
    /// <param name="amount">How much of it lies at a distance.</param>
    public void Disc(Vector2 middle, float reach, Func<float, float> amount)
        => Box(middle, 0, Vector2.Zero, reach, amount);

    private void Stamp(Vector2 least, Vector2 most, Func<Vector2, float> amount)
    {
        int left = Math.Max((int)((least.X - corner.X) / cell), 0);
        int right = Math.Min((int)((most.X - corner.X) / cell) + 1, columns - 1);
        int near = Math.Max((int)((least.Y - corner.Y) / cell), 0);
        int far = Math.Min((int)((most.Y - corner.Y) / cell) + 1, rows - 1);

        for (int row = near; row <= far; row++)
        {
            for (int column = left; column <= right; column++)
            {
                Vector2 place = corner + (new Vector2(column + 0.5f, row + 0.5f) * cell);
                this[column, row] = MathF.Max(this[column, row], amount(place));
            }
        }
    }
}
