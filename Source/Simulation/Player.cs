namespace Markwardt.LingeringSky;

/// <summary>A player as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="name">The player's name.</param>
/// <param name="look">What the player's hero looks like at first.</param>
internal sealed class Player(int id, string name, Appearance look)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The player's name.</summary>
    public string Name => name;

    /// <summary>What the player's hero looks like, which the host only passes on.</summary>
    public Appearance Look { get; set; } = look;

    /// <summary>The state the network carries.</summary>
    public PlayerState State { get; set; } = new();

    /// <summary>The input of the tick being simulated.</summary>
    public PlayerInput Input { get; set; }

    /// <summary>Whom the current action has struck.</summary>
    public HitLedger Hits { get; } = new();

    /// <summary>The buttons pressed anew on this tick, for whatever is not decided by the motor.</summary>
    public InputButtons Pressed { get; set; }

    /// <summary>Whether the player can see the place the story is in, which is built on every machine, or null while the player has not said so.</summary>
    public bool? CanSee { get; set; }

    /// <summary>Where the player last stood on firm ground.</summary>
    public Vector3 Dry { get; set; }

    /// <summary>When the player went under, or zero.</summary>
    public int WetSince { get; set; }

    /// <summary>The tool the player goes back to once a chore no longer asks for another, or null.</summary>
    public WeaponId? Own { get; set; }
}
