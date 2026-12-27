namespace Markwardt.LingeringSky;

/// <summary>The three errands of the changed town. The bits are saved.</summary>
[Flags]
internal enum Errands
{
    /// <summary>None is done.</summary>
    None = 0,

    /// <summary>Tools and iron from the end of the Planks.</summary>
    Planks = 1,

    /// <summary>Lamp glass from the bed of the mere.</summary>
    Mere = 2,

    /// <summary>The key from the mill.</summary>
    Rise = 4,

    /// <summary>All three.</summary>
    All = Planks | Mere | Rise
}
