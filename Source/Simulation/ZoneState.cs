namespace Markwardt.LingeringSky;

/// <summary>Everything about a zone that the network carries.</summary>
internal sealed class ZoneState : IEntityState
{
    /// <summary>What it is.</summary>
    public ZoneKind Kind { get; set; }

    /// <summary>Where its middle is.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Who made it.</summary>
    public int Owner { get; set; }

    /// <summary>Whether it strikes players rather than enemies.</summary>
    public bool IsHostile { get; set; }

    /// <summary>When it began.</summary>
    public int StartTick { get; set; }

    /// <summary>When it ends.</summary>
    public int EndTick { get; set; }

    /// <summary>How strong it is, in percent.</summary>
    public int Strength { get; set; } = 100;

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Kind = (ZoneKind)stream.Whole((int)Kind);
        Position = stream.Vector(Position, 64);
        Owner = stream.Whole(Owner);
        IsHostile = stream.Truth(IsHostile);
        StartTick = stream.Whole(StartTick);
        EndTick = stream.Whole(EndTick);
        Strength = stream.Whole(Strength);
    }

    /// <summary>Copies the zone.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public ZoneState Clone()
        => (ZoneState)MemberwiseClone();
}
