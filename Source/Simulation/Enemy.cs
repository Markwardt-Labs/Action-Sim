namespace Markwardt.LingeringSky;

/// <summary>An enemy as the host keeps it: the state the network carries and what only its mind needs.</summary>
/// <param name="id">The entity.</param>
/// <param name="definition">Its kind.</param>
internal sealed class Enemy(int id, EnemyDefinition definition)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>Its kind.</summary>
    public EnemyDefinition Definition => definition;

    /// <summary>The state the network carries.</summary>
    public EnemyState State { get; } = new() { Kind = definition.Kind };

    /// <summary>When each attack may be used again.</summary>
    public int[] ReadyAt { get; } = new int[definition.Attacks.Count];

    /// <summary>Whom the current attack has struck.</summary>
    public HitLedger Hits { get; } = new();

    /// <summary>The velocity.</summary>
    public Vector3 Velocity { get; set; }

    /// <summary>When it next decides what to do.</summary>
    public int NextThink { get; set; }

    /// <summary>When the windup of the current attack began.</summary>
    public int AttackStart { get; set; }

    /// <summary>The side it circles its target on: 1 or -1.</summary>
    public int StrafeSign { get; set; } = 1;

    /// <summary>Nothing touches it before this tick.</summary>
    public int SafeUntil { get; set; }

    /// <summary>How close a boss is to breaking free of a combo, out of 100.</summary>
    public float Revenge { get; set; }

    /// <summary>The tick until which one that shook itself free by its <see cref="EnemyDefinition.Poise" /> yields to nothing but a reaction.</summary>
    public int BracedUntil { get; set; }

    /// <summary>When it was last struck.</summary>
    public int HurtTick { get; set; }

    /// <summary>The player who struck it last, or zero.</summary>
    public int HurtBy { get; set; }

    /// <summary>The direction of a charge.</summary>
    public float ChargeYaw { get; set; }

    /// <summary>Where a leap or a blink began.</summary>
    public Vector3 LeapFrom { get; set; }

    /// <summary>Where a leap or a blink ends.</summary>
    public Vector3 LeapTo { get; set; }

    /// <summary>Whether it was thrown down and bounces once.</summary>
    public bool IsSlammed { get; set; }

    /// <summary>Whether it was toppled and shakes the ground where it lands.</summary>
    public bool IsToppled { get; set; }

    /// <summary>Where a training post stands.</summary>
    public Vector3 Home { get; set; }

    /// <summary>What it stays around while it has noticed no one.</summary>
    public Vector3 Haunt { get; init; }

    /// <summary>The attack being performed, or null.</summary>
    public EnemyAttackDefinition? Attack => State.Action is EnemyAction.Windup or EnemyAction.Strike or EnemyAction.Recover && State.Attack >= 0 && State.Attack < definition.Attacks.Count
        ? definition.Attacks[State.Attack]
        : null;

    /// <summary>Whether it has lost half its health.</summary>
    public bool IsDesperate => State.Health * 2 <= State.MaxHealth;

    /// <summary>The middle of the body.</summary>
    public Vector3 Center => State.Position + new Vector3(0, definition.Height * 0.5f, 0);

    /// <summary>The damage each player has dealt to it, by the player's entity.</summary>
    public Dictionary<int, int> DamageBy { get; } = [];

    /// <summary>The tick at which it next picks somewhere to wander to.</summary>
    public int WanderAt { get; set; }

    /// <summary>The tick until which it keeps after whoever it noticed or was struck by.</summary>
    public int AlertUntil { get; set; }
}
