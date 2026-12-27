namespace Markwardt.LingeringSky;

/// <summary>What became of a blow.</summary>
internal enum StrikeOutcome
{
    /// <summary>It touched nothing.</summary>
    Missed,

    /// <summary>It landed.</summary>
    Landed,

    /// <summary>A guard that stood already took it, and the attack goes on.</summary>
    Guarded,

    /// <summary>It passed through someone who could not be touched.</summary>
    Evaded,

    /// <summary>A barrier took it.</summary>
    Absorbed,

    /// <summary>A fresh guard met it, which throws the attacker off.</summary>
    Parried
}
