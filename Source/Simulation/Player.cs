namespace Markwardt.ActionSim;

/// <summary>A player as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="name">The player's name.</param>
/// <param name="style">The colors the player wears.</param>
internal sealed class Player(int id, string name, int style)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The player's name.</summary>
    public string Name => name;

    /// <summary>The colors the player wears.</summary>
    public int Style => style;

    /// <summary>The state the network carries.</summary>
    public PlayerState State { get; set; } = new();

    /// <summary>The input of the tick being simulated.</summary>
    public PlayerInput Input { get; set; }

    /// <summary>Whom the current action has struck.</summary>
    public HitLedger Hits { get; } = new();
}
