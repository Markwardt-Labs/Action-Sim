namespace Markwardt.LingeringSky;

/// <summary>Everything about a projectile that the network carries.</summary>
internal sealed class ProjectileState : IEntityState
{
    /// <summary>What flies.</summary>
    public ProjectileKind Kind { get; set; }

    /// <summary>Where it is.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Where it flies, as a velocity.</summary>
    public Vector3 Velocity { get; set; }

    /// <summary>Who let it fly.</summary>
    public int Owner { get; set; }

    /// <summary>Whether it strikes players rather than enemies.</summary>
    public bool IsHostile { get; set; }

    /// <summary>Whether it was sent back.</summary>
    public bool IsReflected { get; set; }

    /// <summary>When it was let fly.</summary>
    public int StartTick { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Kind = (ProjectileKind)stream.Whole((int)Kind);
        Position = stream.Vector(Position, 64);
        Velocity = stream.Vector(Velocity, 16);
        Owner = stream.Whole(Owner);
        IsHostile = stream.Truth(IsHostile);
        IsReflected = stream.Truth(IsReflected);
        StartTick = stream.Whole(StartTick);
    }

    /// <summary>Copies the projectile.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public ProjectileState Clone()
        => (ProjectileState)MemberwiseClone();
}
