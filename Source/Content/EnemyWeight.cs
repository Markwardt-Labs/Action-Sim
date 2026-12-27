namespace Markwardt.LingeringSky;

/// <summary>How an enemy takes a blow.</summary>
internal enum EnemyWeight
{
    /// <summary>Reels from everything and is thrown about freely.</summary>
    Light,

    /// <summary>Reels from everything but is thrown less far.</summary>
    Medium,

    /// <summary>Only reels from finishers, magic and blows to the back, and stays on the ground.</summary>
    Heavy,

    /// <summary>Reels, but breaks free when struck too often and stays on the ground.</summary>
    Boss
}
