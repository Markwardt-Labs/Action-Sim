namespace Markwardt.ActionSim;

/// <summary>The way the train takes when it leaves: along the rails over the mere, and then up and off them.</summary>
/// <param name="rails">The course of the rails, as X and Z.</param>
/// <param name="engine">Where the engine stands before.</param>
internal sealed class TrainRun(IReadOnlyList<Vector2> rails, Vector3 engine)
{
    private readonly Outline rails = new(rails, false);
    private readonly float push = 1.4f;
    private readonly float speed = 14;
    private readonly float onRails = 118;
    private readonly float steepest = 0.42f;
    private readonly float bend = 90;
    private readonly float start = new Outline(rails, false).Nearest(new Vector2(engine.X, engine.Z)).Along;
    private readonly float level = engine.Y;

    /// <summary>Gets how long the engine stays on the rails, in seconds.</summary>
    public float RailTime => ((onRails - (speed * speed / (2 * push))) / speed) + (speed / push);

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

    // How far it has come over the ground when it has gone so far up the slope.
    private float Level(float gone)
    {
        float whole = Climbed(bend);

        if (gone >= whole)
        {
            return bend + ((gone - whole) / MathF.Sqrt(1 + (steepest * steepest)));
        }

        float level = gone;

        for (int step = 0; step < 4; step++)
        {
            level -= (Climbed(level) - gone) / MathF.Sqrt(1 + MathF.Pow(steepest * level / bend, 2));
        }

        return level;
    }

    private float Climbed(float level)
    {
        float slope = steepest * level / bend;
        return ((slope * MathF.Sqrt(1 + (slope * slope))) + MathF.Asinh(slope)) * bend / (2 * steepest);
    }

    private Vector2 On(float along)
    {
        (Vector2 place, Vector2 way) = rails.At(along);
        return place + (way * MathF.Max(along - rails.Length, 0));
    }

    private Vector3 Place(float along)
    {
        // Off the rails it climbs ever more steeply, until it is steep enough. The parts of the train keep their distance on the slope as well.
        float off = Level(MathF.Max(0, along - start - onRails));
        along = MathF.Min(along, start + onRails) + off;
        float rise = off < bend ? steepest * off * off / (2 * bend) : (steepest * bend * 0.5f) + (steepest * (off - bend));

        // The rails are laid in straight pieces. The train rounds their joints off, or it would jerk at each of them.
        Vector2 place = new[] { -2, -1, 0, 1, 2 }.Aggregate(Vector2.Zero, (sum, step) => sum + On(along + step)) / 5;

        return new Vector3(place.X, level + rise, place.Y);
    }
}
