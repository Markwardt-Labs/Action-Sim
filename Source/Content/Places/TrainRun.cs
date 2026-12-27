namespace Markwardt.LingeringSky;

/// <summary>The way the train takes when it leaves: along the rails over the mere, and straight on where they end, on the level.</summary>
/// <param name="rails">The course of the rails, as X and Z.</param>
/// <param name="engine">Where the engine stands before.</param>
internal sealed class TrainRun(IReadOnlyList<Vector2> rails, Vector3 engine)
{
    private readonly Outline rails = new(rails, false);
    private readonly float push = 1.4f;
    private readonly float speed = 14;
    private readonly float air = 1.4f;
    private readonly float start = new Outline(rails, false).Nearest(new Vector2(engine.X, engine.Z)).Along;
    private readonly float level = engine.Y;

    /// <summary>Gets when the middle of the engine is over the end of the rails, in seconds after it began to move.</summary>
    public float RailTime => ((OnRails - (speed * speed / (2 * push))) / speed) + (speed / push);

    /// <summary>Gets when the wheels, after they have run on nothing for a moment, begin to throw sparks.</summary>
    public float SparkTime => RailTime + air;

    /// <summary>How fast the train goes once it is under way, in meters a second.</summary>
    public float Speed => speed;

    private float OnRails => rails.Length - start;

    /// <summary>Tells how far the train has come, by which its wheels turn.</summary>
    /// <param name="seconds">How long ago it began to move.</param>
    /// <returns>The distance in meters.</returns>
    public float Gone(float seconds)
    {
        float time = MathF.Max(0, seconds);
        float fast = speed / push;
        return time < fast ? 0.5f * push * time * time : (0.5f * push * fast * fast) + ((time - fast) * speed);
    }

    /// <summary>Tells where a part of the train is.</summary>
    /// <param name="seconds">How long ago it began to move.</param>
    /// <param name="behind">How far it is behind the engine.</param>
    /// <returns>Its place, with its front along its own Z.</returns>
    public Transform3D At(float seconds, float behind = 0)
    {
        float along = start - behind + Gone(seconds);
        Vector3 front = Place(along + 2.6f);
        Vector3 back = Place(along - 2.6f);
        Vector3 way = (front - back).Normalized();
        Vector3 aside = Vector3.Up.Cross(way).Normalized();
        return new Transform3D(new Basis(aside, way.Cross(aside), way), (front + back) * 0.5f);
    }

    private Vector2 On(float along)
    {
        (Vector2 place, Vector2 way) = rails.At(along);
        return place + (way * MathF.Max(along - rails.Length, 0));
    }

    // The rails are laid in straight pieces. The train rounds their joints off, or it would jerk at each of them.
    private Vector3 Place(float along)
    {
        Vector2 place = new[] { -2, -1, 0, 1, 2 }.Aggregate(Vector2.Zero, (sum, step) => sum + On(along + step)) / 5;
        return new Vector3(place.X, level, place.Y);
    }
}
