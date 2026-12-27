namespace Markwardt.LingeringSky;

/// <summary>An orb as the host keeps it.</summary>
/// <param name="id">The entity.</param>
internal sealed class Orb(int id)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The state the network carries.</summary>
    public OrbState State { get; } = new();
}
