namespace Markwardt.LingeringSky;

/// <summary>How a tool that is too long for one hand is held in everything that is not a blow.</summary>
internal sealed record ToolArt
{
    /// <summary>How far its point is from the right hand.</summary>
    public required float Length { get; init; }

    /// <summary>How thick it is at its point, which keeps it that far off the ground.</summary>
    public required float Girth { get; init; }

    /// <summary>Standing ready for a fight.</summary>
    public required Grasp Stand { get; init; }

    /// <summary>Standing at ease, talking and eating.</summary>
    public required Grasp Ease { get; init; }

    /// <summary>Running.</summary>
    public required Grasp Run { get; init; }

    /// <summary>In the air.</summary>
    public required Grasp Air { get; init; }

    /// <summary>Holding off a blow.</summary>
    public required Grasp Guard { get; init; }

    /// <summary>Stepping aside.</summary>
    public required Grasp Step { get; init; }

    /// <summary>Struck by a blow.</summary>
    public required Grasp Struck { get; init; }

    /// <summary>Rolling over the ground, with the tool across the way.</summary>
    public required Grasp Roll { get; init; }

    /// <summary>Holding a swing back while it builds up.</summary>
    public required Grasp Charge { get; init; }

    /// <summary>How the body stands meanwhile, or null for a tool that no swing is held back with.</summary>
    public Stance? Coil { get; init; }
}
