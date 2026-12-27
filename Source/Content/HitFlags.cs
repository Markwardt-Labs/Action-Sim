namespace Markwardt.LingeringSky;

/// <summary>What a blow does besides damage.</summary>
[Flags]
internal enum HitFlags
{
    /// <summary>Nothing special.</summary>
    None = 0,

    /// <summary>Throws the victim into the air.</summary>
    Launch = 1,

    /// <summary>Throws a victim in the air down to the ground.</summary>
    Slam = 2,

    /// <summary>Ends a combo: breaks armor and may fell a boss.</summary>
    Finisher = 4,

    /// <summary>Strikes all around the attacker instead of in front.</summary>
    Around = 8,

    /// <summary>Throws a player off their feet.</summary>
    Tumble = 16,

    /// <summary>Cannot be guarded.</summary>
    Unblockable = 32,

    /// <summary>Is magic: ignores armor and may fell a boss.</summary>
    Magic = 64,

    /// <summary>Belongs to a reaction command, to which each enemy answers in its own way.</summary>
    Reaction = 128,

    /// <summary>Draws the victim toward the middle instead of pushing it away.</summary>
    Pull = 256
}
