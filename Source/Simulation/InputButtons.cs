namespace Markwardt.ActionSim;

/// <summary>The buttons a player holds during a tick.</summary>
[Flags]
internal enum InputButtons
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>Attack, which also confirms the chosen command.</summary>
    Attack = 1,

    /// <summary>Jump, and glide while held in the air.</summary>
    Jump = 2,

    /// <summary>Guard when standing still, dodge when moving.</summary>
    Guard = 4,

    /// <summary>The reaction command on offer.</summary>
    Reaction = 8,

    /// <summary>Every button.</summary>
    All = Attack | Jump | Guard | Reaction
}
