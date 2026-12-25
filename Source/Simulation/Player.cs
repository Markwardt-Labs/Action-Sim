namespace Markwardt.ActionSim;

/// <summary>A player as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="name">The player's name.</param>
/// <param name="look">What the player's hero looks like, which the host only passes on.</param>
internal sealed class Player(int id, string name, Appearance look)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The player's name.</summary>
    public string Name => name;

    /// <summary>What the player's hero looks like.</summary>
    public Appearance Look => look;

    /// <summary>The state the network carries.</summary>
    public PlayerState State { get; set; } = new();

    /// <summary>The input of the tick being simulated.</summary>
    public PlayerInput Input { get; set; }

    /// <summary>Whom the current action has struck.</summary>
    public HitLedger Hits { get; } = new();
}
