namespace Markwardt.ActionSim;

/// <summary>What became of a blow.</summary>
internal enum StrikeOutcome
{
    /// <summary>It touched nothing.</summary>
    Missed,

    /// <summary>It landed.</summary>
    Landed,

    /// <summary>It was guarded.</summary>
    Guarded,

    /// <summary>It passed through someone who could not be touched.</summary>
    Evaded,

    /// <summary>A barrier took it.</summary>
    Absorbed
}
