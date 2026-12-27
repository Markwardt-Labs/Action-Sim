namespace Markwardt.LingeringSky;

/// <summary>A zone as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="definition">Its kind.</param>
internal sealed class Zone(int id, ZoneDefinition definition)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>Its kind.</summary>
    public ZoneDefinition Definition => definition;

    /// <summary>The state the network carries.</summary>
    public ZoneState State { get; } = new() { Kind = definition.Kind };

    /// <summary>Whom a wave has struck.</summary>
    public HashSet<int> Struck { get; } = [];

    /// <summary>How many blows a barrier has taken.</summary>
    public int Absorbed { get; set; }

    /// <summary>The tick at which a dome that absorbed blows gives them back, or zero.</summary>
    public int BurstAt { get; set; }
}
