namespace Markwardt.LingeringSky;

/// <summary>Everything about an orb that the network carries. It never moves: where it flies is worked out from its ticks.</summary>
internal sealed class OrbState : IEntityState
{
    /// <summary>What it gives.</summary>
    public OrbKind Kind { get; set; }

    /// <summary>Where it burst out of.</summary>
    public Vector3 Origin { get; set; }

    /// <summary>Where it comes to rest.</summary>
    public Vector3 Position { get; set; }

    /// <summary>When it appeared.</summary>
    public int StartTick { get; set; }

    /// <summary>The player it flies to, or zero while it rests.</summary>
    public int Collector { get; set; }

    /// <summary>When it reaches that player.</summary>
    public int CollectTick { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Kind = (OrbKind)stream.Whole((int)Kind);
        Origin = stream.Vector(Origin, 16);
        Position = stream.Vector(Position, 16);
        StartTick = stream.Whole(StartTick);
        Collector = stream.Whole(Collector);
        CollectTick = stream.Whole(CollectTick);
    }

    /// <summary>Copies the orb.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public OrbState Clone()
        => (OrbState)MemberwiseClone();
}
