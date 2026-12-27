namespace Markwardt.LingeringSky;

/// <summary>A press that waits for its chance.</summary>
internal enum BufferedKind
{
    /// <summary>Nothing waits.</summary>
    None,

    /// <summary>The attack button.</summary>
    Attack,

    /// <summary>The jump button.</summary>
    Jump,

    /// <summary>The guard button.</summary>
    Guard,

    /// <summary>The reaction button.</summary>
    Reaction,

    /// <summary>A command of the menu.</summary>
    Command
}
