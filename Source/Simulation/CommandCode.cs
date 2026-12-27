namespace Markwardt.LingeringSky;

/// <summary>What the command menu asks for besides attacking. It is sent for the single tick in which it was confirmed.</summary>
internal enum CommandCode
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>Cast Flare.</summary>
    Flare = 1,

    /// <summary>Cast Frost.</summary>
    Frost = 2,

    /// <summary>Cast Volt.</summary>
    Volt = 3,

    /// <summary>Cast Mend.</summary>
    Mend = 4,

    /// <summary>Cast Pull.</summary>
    Pull = 5,

    /// <summary>Cast Mirror.</summary>
    Mirror = 6,

    /// <summary>Drink a tonic.</summary>
    Tonic = 10,

    /// <summary>Drink an ether.</summary>
    Ether = 11,

    /// <summary>Eat bread.</summary>
    Bread = 12,

    /// <summary>Eat jam.</summary>
    Jam = 13,

    /// <summary>Change into Ember form.</summary>
    Ember = 20,

    /// <summary>Change into Tide form.</summary>
    Tide = 21,

    /// <summary>Give up the form early.</summary>
    Revert = 29
}
