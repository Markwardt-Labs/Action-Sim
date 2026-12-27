namespace Markwardt.LingeringSky;

/// <summary>What the motor needs to know about another body: enough to aim at it and to not walk through it.</summary>
/// <param name="Id">The entity.</param>
/// <param name="Kind">Which side it is on.</param>
/// <param name="Position">The position of the feet.</param>
/// <param name="Radius">The radius of the body.</param>
/// <param name="Height">The height of the body.</param>
/// <param name="IsTargetable">Whether attacks may go for it.</param>
/// <param name="IsSolid">Whether it stands in the way.</param>
/// <param name="Drift">How it moved lately, in meters per second, for whoever has to reckon where it is by now.</param>
/// <param name="Floor">The height of the ground below it.</param>
/// <param name="Side">Whom it stands with, when it is a player.</param>
internal readonly record struct BodyInfo(int Id, BodyKind Kind, Vector3 Position, float Radius, float Height, bool IsTargetable = true, bool IsSolid = true, Vector3 Drift = default, float Floor = 0, Side Side = default)
{
    /// <summary>The middle of the body, which attacks in the air go for.</summary>
    public Vector3 Center => Position + new Vector3(0, Height * 0.5f, 0);

    /// <summary>Whether the body is off the ground far enough that a blow from the ground would pass below it.</summary>
    public bool IsAloft => Position.Y - Floor > 1.1f;

    /// <summary>Tells what the body is to a player: another player can only be aimed at by whoever stands against them.</summary>
    /// <param name="side">Whom the player stands with.</param>
    /// <returns>The description for that player.</returns>
    public BodyInfo SeenFrom(Side side)
        => Kind == BodyKind.Player && IsTargetable && !side.Opposes(Side) ? this with { IsTargetable = false } : this;

    /// <summary>Reckons where the body is a while later if it goes on as it went. Nothing goes on through the ground.</summary>
    /// <param name="seconds">How much later.</param>
    /// <returns>The description at that time.</returns>
    public BodyInfo After(float seconds)
    {
        Vector3 reckoned = Position + (Drift * seconds);
        return this with { Position = reckoned with { Y = MathF.Max(reckoned.Y, MathF.Min(Position.Y, Floor)) } };
    }
}
