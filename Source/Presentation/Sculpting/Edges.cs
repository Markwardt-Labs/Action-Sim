namespace Markwardt.LingeringSky;

/// <summary>The edges of a garment that something can be sewn along.</summary>
[Flags]
internal enum Edges
{
    /// <summary>None of them.</summary>
    None = 0,

    /// <summary>The edge it starts at: the hem of what is worn on the trunk, the upper end of a sleeve or a leg.</summary>
    Start = 1,

    /// <summary>The edge it ends at: the neckline of what is worn on the trunk, the cuff of a sleeve or a leg.</summary>
    End = 2,

    /// <summary>The two edges that part where it stands open.</summary>
    Sides = 4,

    /// <summary>All the way around it.</summary>
    All = Start | End | Sides
}
