namespace Markwardt.LingeringSky;

/// <summary>The spells. The numbers match those of <see cref="CommandCode"/> and are sent.</summary>
internal enum SpellId
{
    /// <summary>No spell.</summary>
    None = 0,

    /// <summary>Fire that circles the caster.</summary>
    Flare = 1,

    /// <summary>A shard of ice that flies ahead.</summary>
    Frost = 2,

    /// <summary>Lightning that falls on the target.</summary>
    Volt = 3,

    /// <summary>Healing for the caster and allies nearby.</summary>
    Mend = 4,

    /// <summary>A vortex that draws enemies in.</summary>
    Pull = 5,

    /// <summary>A barrier that turns blows back.</summary>
    Mirror = 6
}
