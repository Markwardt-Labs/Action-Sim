namespace Markwardt.ActionSim;

/// <summary>What a player asks of the host while the story is told. The numbers are sent.</summary>
internal enum RequestKind
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>To answer a talk. The value is which answer.</summary>
    Choose,

    /// <summary>To take a tool in hand. The value is which.</summary>
    Hold,

    /// <summary>To take up a charm, or to put it away. The value is which.</summary>
    Wear,

    /// <summary>To change clothes. The value is what into.</summary>
    Dress,

    /// <summary>To say whether the place the story is in can be seen yet. The value is one once it can, and zero before.</summary>
    See
}
