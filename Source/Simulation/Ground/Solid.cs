namespace Markwardt.LingeringSky;

/// <summary>Something upright that stands in the way and can be stood on: a wall, a roof, a deck, a crate.</summary>
internal sealed record Solid
{
    /// <summary>Its middle, as X and Z.</summary>
    public required Vector2 Middle { get; init; }

    /// <summary>Half its extent along its own X and Z. A round one takes the first as its radius.</summary>
    public required Vector2 Half { get; init; }

    /// <summary>Which way it is turned.</summary>
    public float Yaw
    {
        get;
        init
        {
            field = value;
            across = new Vector2(MathF.Cos(value), -MathF.Sin(value));
            along = new Vector2(MathF.Sin(value), MathF.Cos(value));
        }
    }

    /// <summary>The height of its underside.</summary>
    public required float Bottom { get; init; }

    /// <summary>The height of its upper side, where that is lowest.</summary>
    public required float Top { get; init; }

    /// <summary>How much higher the ridge of a roof or the far end of a ramp is.</summary>
    public float Peak { get; init; }

    /// <summary>The shape of its upper side.</summary>
    public SolidTop Shape { get; init; }

    /// <summary>The slopes of a roof that has more than two: for each how much it rises along X, its height over the middle, and how much it rises along Z.</summary>
    public IReadOnlyList<Vector3> Slopes { get; init; } = [];

    /// <summary>Whether it is round.</summary>
    public bool IsRound { get; init; }

    /// <summary>What it is made of.</summary>
    public Surface Surface { get; init; }

    /// <summary>Whether it only stands in the way of bodies, so that sight and shots pass, like a rail.</summary>
    public bool IsLow { get; init; }

    /// <summary>The height of its highest point.</summary>
    public float Crest => Top + (Shape == SolidTop.Flat ? 0 : Peak);

    /// <summary>How far from its middle anything of it can be.</summary>
    public float Extent => IsRound ? Half.X : Half.Length();

    private Vector2 across = new(1, 0);
    private Vector2 along = new(0, 1);

    /// <summary>Turns a place in the world into the solid's own X and Z.</summary>
    /// <param name="x">X in the world.</param>
    /// <param name="z">Z in the world.</param>
    /// <returns>The place as seen from the middle of the solid.</returns>
    public Vector2 Local(float x, float z)
    {
        float dx = x - Middle.X;
        float dz = z - Middle.Y;
        return new Vector2((dx * across.X) + (dz * across.Y), (dx * along.X) + (dz * along.Y));
    }

    /// <summary>Turns a direction of the solid's own X and Z into one of the world.</summary>
    /// <param name="local">The direction.</param>
    /// <returns>The direction as X and Z of the world.</returns>
    public Vector2 Turned(Vector2 local)
        => (across * local.X) + (along * local.Y);

    /// <summary>Tells whether a place lies over the solid.</summary>
    /// <param name="local">The place in the solid's own X and Z.</param>
    /// <param name="margin">How far outside still counts.</param>
    /// <returns>Whether it does.</returns>
    public bool Covers(Vector2 local, float margin = 0)
        => IsRound ? local.LengthSquared() <= (Half.X + margin) * (Half.X + margin) : MathF.Abs(local.X) <= Half.X + margin && MathF.Abs(local.Y) <= Half.Y + margin && (Shape != SolidTop.Slopes || Lowest(local) > -0.001f - (margin * 2));

    /// <summary>Gets the height of the upper side at a place, or at the nearest place that has one.</summary>
    /// <param name="local">The place in the solid's own X and Z.</param>
    /// <returns>The height.</returns>
    public float TopAt(Vector2 local)
        => Shape switch
        {
            SolidTop.Ramp => Top + (Peak * Math.Clamp((local.X / (Half.X * 2)) + 0.5f, 0, 1)),
            SolidTop.Gable => Top + (Peak * (1 - Math.Clamp(MathF.Abs(local.Y) / Half.Y, 0, 1))),
            SolidTop.Slopes => Top + Math.Clamp(Lowest(local), 0, Peak),
            _ => Top
        };

    private float Lowest(Vector2 local)
    {
        float lowest = float.PositiveInfinity;

        for (int index = 0; index < Slopes.Count; index++)
        {
            Vector3 slope = Slopes[index];
            lowest = MathF.Min(lowest, (slope.X * local.X) + slope.Y + (slope.Z * local.Y));
        }

        return lowest;
    }
}
