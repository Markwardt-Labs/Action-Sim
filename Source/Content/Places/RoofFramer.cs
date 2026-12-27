namespace Markwardt.LingeringSky;

/// <summary>Frames roofs: turns a shape and its measures into slopes.</summary>
internal sealed class RoofFramer
{
    private readonly int corners = 10;

    /// <summary>How far a hull reaches beyond the walls it lies on, at bow and stern.</summary>
    public float Bow => 2;

    /// <summary>Frames a roof around a middle.</summary>
    /// <param name="shape">Its shape.</param>
    /// <param name="half">Half its length along X and half its depth along Z, up to its eaves.</param>
    /// <param name="rise">How far its ridge is above its lowest eaves.</param>
    /// <param name="drop">How much further it comes down behind than in front, where the shape has that.</param>
    /// <returns>The roof.</returns>
    public RoofForm Frame(RoofShape shape, Vector2 half, float rise, float drop = 0)
        => new(new Rect2(-half, half * 2), shape switch
        {
            RoofShape.HalfHip => [.. Sides(half.Y, rise, (1, 0), (0, 1)), .. Ends(half.X, rise, (1, 0.56f), (1 - (half.Y * 0.36f / half.X), 1))],
            RoofShape.Hip => [.. Sides(half.Y, rise, (1, 0), (0, 1)), .. Ends(half.X, rise, (1, 0), (MathF.Max(1 - (half.Y * 0.86f / half.X), 0), 1))],
            RoofShape.Gambrel => [.. Sides(half.Y, rise, (1, 0), (0.66f, 0.62f), (0, 1))],
            RoofShape.Mansard => [.. Sides(half.Y, rise, (1, 0), (0.7f, 0.66f), (0, 1)), .. Ends(half.X, rise, (1, 0), (1 - (half.Y * 0.3f / half.X), 0.66f), (MathF.Max(1 - (half.Y / half.X), 0), 1))],
            RoofShape.Saltbox => Saltbox(half.Y, rise, drop),
            RoofShape.Barrel => [.. Sides(half.Y, rise, (1, 0), (0.86f, 0.42f), (0.6f, 0.76f), (0.3f, 0.94f), (0, 1))],
            RoofShape.Hull => [.. Sides(half.Y, rise, (1, 0), (0.88f, 0.4f), (0.62f, 0.74f), (0.32f, 0.93f), (0, 1)), .. Bows(half, rise)],
            RoofShape.Shed => [new Vector3(0, rise * 0.5f, -rise * 0.5f / half.Y)],
            RoofShape.Cone => [.. Enumerable.Range(0, corners).Select(index => (index + 0.5f) * MathF.Tau / corners).Select(turn => new Vector3(-rise * MathF.Cos(turn) / half.X, rise, -rise * MathF.Sin(turn) / half.Y))],
            RoofShape.Cross => Ends(half.X, rise, (1, 0), (0, 1)),
            RoofShape.Flat => [new Vector3(0, 0.03f, 0)],
            _ => Sides(half.Y, rise, (1, 0), (0, 1))
        });

    // The slopes of both long sides, from the eaves up to the ridge. Each point is a share of the way out from the ridge and a share of its height.
    private Vector3[] Sides(float deep, float rise, params (float Out, float Up)[] points)
        => [.. Slopes(deep, rise, points).SelectMany(slope => new[] { new Vector3(0, slope.Height, slope.Steep), new Vector3(0, slope.Height, -slope.Steep) })];

    private Vector3[] Ends(float wide, float rise, params (float Out, float Up)[] points)
        => [.. Slopes(wide, rise, points).SelectMany(slope => new[] { new Vector3(slope.Steep, slope.Height, 0), new Vector3(-slope.Steep, slope.Height, 0) })];

    private IEnumerable<(float Steep, float Height)> Slopes(float reach, float rise, (float Out, float Up)[] points)
    {
        for (int index = 0; index + 1 < points.Length; index++)
        {
            float steep = (points[index + 1].Up - points[index].Up) * rise / MathF.Max((points[index].Out - points[index + 1].Out) * reach, 0.001f);
            yield return (steep, (points[index].Up * rise) + (points[index].Out * reach * steep));
        }
    }

    // The ridge stands before the middle, and the eaves behind lie lower than those in front.
    private Vector3[] Saltbox(float deep, float rise, float drop)
    {
        float ridge = deep * 0.3f;
        float front = (rise - drop) / (deep - ridge);
        float back = rise / (deep + ridge);
        return [new Vector3(0, rise + (ridge * front), -front), new Vector3(0, rise - (ridge * back), back)];
    }

    // The planks of a hull come together at bow and stern, but not before they are past the corners of the walls below.
    private IEnumerable<Vector3> Bows(Vector2 half, float rise)
    {
        Vector2 corner = half - new Vector2(Bow, 0.45f);

        foreach ((float turn, float steep) in new[] { (0.5f, 1.5f), (1f, 2.4f) })
        {
            (float sine, float cosine) = MathF.SinCos(turn);
            float far = (corner.X * cosine) + (corner.Y * sine) + 0.3f;
            float slope = steep * rise / half.Y;

            foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
            {
                yield return new Vector3(-x * cosine * slope, far * slope, -z * sine * slope);
            }
        }
    }
}
