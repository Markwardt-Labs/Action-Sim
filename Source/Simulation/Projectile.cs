namespace Markwardt.LingeringSky;

/// <summary>A projectile as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="definition">Its kind.</param>
internal sealed class Projectile(int id, ProjectileDefinition definition)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>Its kind.</summary>
    public ProjectileDefinition Definition => definition;

    /// <summary>The state the network carries.</summary>
    public ProjectileState State { get; } = new() { Kind = definition.Kind };

    /// <summary>Whom it has struck.</summary>
    public HashSet<int> Struck { get; } = [];

    /// <summary>The entity it seeks, or zero.</summary>
    public int Target { get; set; }

    /// <summary>The factor on its damage.</summary>
    public float Strength { get; set; } = 1;

    /// <summary>Whether it is spent.</summary>
    public bool IsSpent { get; set; }
}
