namespace Markwardt.LingeringSky;

/// <summary>A span of ticks in which an action can strike, with the ball that strikes, or the slice of one, and what the blow does.</summary>
internal sealed record HitDefinition
{
    /// <summary>The first tick it strikes in, counted from the start of the action.</summary>
    public required int Start { get; init; }

    /// <summary>The tick it no longer strikes in.</summary>
    public required int End { get; init; }

    /// <summary>How far in front of the attacker the middle of the ball is.</summary>
    public float Reach { get; init; } = 1.1f;

    /// <summary>How far above the attacker's feet the middle of the ball is.</summary>
    public float Height { get; init; } = 1f;

    /// <summary>The radius of the ball.</summary>
    public float Radius { get; init; } = 1.5f;

    /// <summary>How far to either side of straight ahead the blow falls, in degrees seen from the attacker. A ball around the attacker with a small spread is a cone.</summary>
    public float Spread { get; init; } = 180;

    /// <summary>The damage before the attacker's strength.</summary>
    public float Power { get; init; }

    /// <summary>The speed the victim is pushed away with.</summary>
    public float Push { get; init; }

    /// <summary>The upward speed the victim gets.</summary>
    public float Lift { get; init; }

    /// <summary>How many ticks the victim reels.</summary>
    public int Stun { get; init; } = 26;

    /// <summary>Whether it is one blow together with the hit before it, so that whoever stands where they meet feels only that one.</summary>
    public bool IsPart { get; init; }

    /// <summary>What else the blow does.</summary>
    public HitFlags Flags { get; init; }

    /// <summary>Whether the span covers a tick.</summary>
    /// <param name="tick">The tick, counted from the start of the action.</param>
    /// <returns>Whether it strikes then.</returns>
    public bool Covers(int tick)
        => tick >= Start && tick < End;
}
