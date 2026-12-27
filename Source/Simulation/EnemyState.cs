namespace Markwardt.LingeringSky;

/// <summary>Everything about an enemy that the network carries.</summary>
internal sealed class EnemyState : IEntityState
{
    /// <summary>The kind of enemy.</summary>
    public EnemyKind Kind { get; set; }

    /// <summary>The position of the feet.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Where the body faces.</summary>
    public float Yaw { get; set; }

    /// <summary>The remaining health.</summary>
    public int Health { get; set; }

    /// <summary>The full health.</summary>
    public int MaxHealth { get; set; }

    /// <summary>What the enemy is doing.</summary>
    public EnemyAction Action { get; set; }

    /// <summary>When the action began.</summary>
    public int ActionStart { get; set; }

    /// <summary>When the action ends.</summary>
    public int ActionEnd { get; set; }

    /// <summary>The attack being performed, as its place among the attacks of the kind.</summary>
    public int Attack { get; set; }

    /// <summary>The player it goes for, or zero.</summary>
    public int Target { get; set; }

    /// <summary>Whether attacks may go for it.</summary>
    public bool IsTargetable => Action is not (EnemyAction.Spawn or EnemyAction.Dying);

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Kind = (EnemyKind)stream.Whole((int)Kind);
        Position = stream.Vector(Position, 128);
        Yaw = stream.Angle(Yaw);
        Health = stream.Whole(Health);
        MaxHealth = stream.Whole(MaxHealth);
        Action = (EnemyAction)stream.Whole((int)Action);
        ActionStart = stream.Whole(ActionStart);
        ActionEnd = stream.Whole(ActionEnd);
        Attack = stream.Whole(Attack);
        Target = stream.Whole(Target);
    }

    /// <summary>Copies the enemy.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public EnemyState Clone()
        => (EnemyState)MemberwiseClone();
}
