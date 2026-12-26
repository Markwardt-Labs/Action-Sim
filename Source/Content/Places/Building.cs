namespace Markwardt.ActionSim;

/// <summary>
/// A building as it stands: everything that whoever walks around it and whoever draws it have to agree on. The ridge of its roof
/// runs along its own X, and its door is in one of its long sides.
/// </summary>
internal sealed record Building
{
    /// <summary>What it is for.</summary>
    public HouseUse Use { get; init; }

    /// <summary>Its middle, at the height of the floor behind the door.</summary>
    public required Vector3 Place { get; init; }

    /// <summary>Which way it is turned.</summary>
    public float Yaw { get; init; }

    /// <summary>Half its length and half its depth.</summary>
    public required Vector2 Half { get; init; }

    /// <summary>Which of its long sides has the door: one for its own positive Z, minus one for the other.</summary>
    public int Front { get; init; } = 1;

    /// <summary>How far along its own X the door is from the middle.</summary>
    public float Door { get; init; }

    /// <summary>How many floors it has below the roof.</summary>
    public int Floors { get; init; } = 1;

    /// <summary>The height of a floor.</summary>
    public float Storey { get; init; } = 2.8f;

    /// <summary>How far the ridge is above the eaves.</summary>
    public float Pitch { get; init; } = 2.6f;

    /// <summary>Which of the seven tints its roof has.</summary>
    public int Roof { get; init; }

    /// <summary>What its walls are made of.</summary>
    public WallKind Walls { get; init; }

    /// <summary>A lean-to built onto it, in its own X and Z, or null.</summary>
    public Rect2? Annex { get; init; }

    /// <summary>Whether it can be gone into: its walls are hollow and its door stands open.</summary>
    public bool IsHollow { get; init; }

    /// <summary>Whether its whole front is open instead of having a door.</summary>
    public bool IsOpenFronted { get; init; }

    /// <summary>Whether it stands on stilts, so that one can pass below.</summary>
    public bool IsOnStilts { get; init; }

    /// <summary>The number painted beside its door, or zero for none.</summary>
    public int Number { get; init; }

    /// <summary>How far it leans, in radians around its own X and Z. Only what is seen of it leans.</summary>
    public Vector2 Lean { get; init; }

    /// <summary>Whether it is only seen: it hangs or drifts where nobody gets to.</summary>
    public bool IsDistant { get; init; }

    /// <summary>A number that everything left to chance about its looks comes from.</summary>
    public int Seed { get; init; }

    /// <summary>The height of the walls above the floor.</summary>
    public float Eaves => Floors * Storey;

    /// <summary>The height of the ceiling of the room behind the door.</summary>
    public float Room => Storey + 0.2f;

    /// <summary>How far the roof reaches beyond the walls.</summary>
    public float Overhang => 0.45f;

    /// <summary>The thickness of the walls of a hollow building.</summary>
    public float Thickness => 0.24f;

    /// <summary>Half the width of the doorway.</summary>
    public float Doorway => 0.75f;

    /// <summary>The height of the doorway.</summary>
    public float Lintel => 2.25f;

    /// <summary>The direction its door looks in.</summary>
    public Vector3 Facing => new(MathF.Sin(Yaw) * Front, 0, MathF.Cos(Yaw) * Front);

    /// <summary>The yaw of somebody who looks out of its door.</summary>
    public float FacingYaw => Heading.Of(Facing);

    /// <summary>Gets the place in the world of a point in its own X, Y and Z.</summary>
    /// <param name="x">Along the ridge.</param>
    /// <param name="y">Above the floor.</param>
    /// <param name="z">Across the ridge.</param>
    /// <returns>The place.</returns>
    public Vector3 At(float x, float y, float z)
        => Place + new Vector3((x * MathF.Cos(Yaw)) + (z * MathF.Sin(Yaw)), y, (z * MathF.Cos(Yaw)) - (x * MathF.Sin(Yaw)));

    /// <summary>Gets a place in front of the door, or behind it.</summary>
    /// <param name="out">How far outside the wall, negative for inside.</param>
    /// <param name="aside">How far along the wall from the door.</param>
    /// <returns>The place at the height of the floor.</returns>
    public Vector3 Doorstep(float @out, float aside = 0)
        => At(Door + aside, 0, Front * (Half.Y + @out));

    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
    {
        if (IsDistant)
        {
            yield break;
        }

        float foot = IsOnStilts ? Place.Y - 0.3f : Place.Y - 2.5f;
        float eaves = Place.Y + Eaves;

        if (IsHollow)
        {
            foreach (Solid wall in Hollow(foot, eaves))
            {
                yield return wall;
            }
        }
        else
        {
            yield return Box(0, 0, Half.X, Half.Y, foot, eaves, Surface.Stone);
        }

        yield return Box(0, 0, Half.X + Overhang, Half.Y + Overhang, eaves - 0.25f, eaves - 0.15f, Surface.Tile) with { Shape = SolidTop.Gable, Peak = Pitch + 0.25f };

        if (Annex is { } annex)
        {
            Vector2 middle = annex.GetCenter();
            yield return Box(middle.X, middle.Y, annex.Size.X * 0.5f, annex.Size.Y * 0.5f, foot, Place.Y + 2.2f, Surface.Tile);
        }
    }

    private IEnumerable<Solid> Hollow(float foot, float eaves)
    {
        float inner = Thickness * 0.5f;
        float front = Front * (Half.Y - inner);
        yield return Box(0, 0, Half.X, Half.Y, foot, Place.Y, Surface.Wood);
        yield return Box(0, 0, Half.X, Half.Y, Place.Y + Room, eaves, Surface.Wood);
        yield return Box(0, -front, Half.X, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Half.X - inner, 0, inner, Half.Y, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(inner - Half.X, 0, inner, Half.Y, Place.Y, Place.Y + Room, Surface.Stone);

        if (IsOpenFronted)
        {
            foreach (float share in new[] { -1f, -0.34f, 0.34f, 1f })
            {
                yield return Box(share * (Half.X - inner), front, inner, inner, Place.Y, Place.Y + Room, Surface.Wood);
            }

            yield break;
        }

        float left = (Door - Doorway + Half.X) * 0.5f;
        float right = (Half.X - Door - Doorway) * 0.5f;
        yield return Box(left - Half.X, front, left, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Half.X - right, front, right, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Door, front, Doorway, inner, Place.Y + Lintel, Place.Y + Room, Surface.Stone);
    }

    private Solid Box(float x, float z, float halfX, float halfZ, float bottom, float top, Surface surface)
    {
        Vector3 middle = At(x, 0, z);
        return new Solid { Middle = new Vector2(middle.X, middle.Z), Half = new Vector2(halfX, halfZ), Yaw = Yaw, Bottom = bottom, Top = top, Surface = surface };
    }
}
