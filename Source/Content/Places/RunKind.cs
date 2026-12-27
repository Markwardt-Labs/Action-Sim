namespace Markwardt.LingeringSky;

/// <summary>What a run of wall is.</summary>
internal enum RunKind
{
    /// <summary>A low dry wall around a garden.</summary>
    Garden,

    /// <summary>The face of the quay.</summary>
    Quay,

    /// <summary>A hedge.</summary>
    Hedge,

    /// <summary>A fence of sticks.</summary>
    Fence,

    /// <summary>The edge of the platform.</summary>
    Platform,

    /// <summary>A rail along the edge of a deck, whose corners are at the height of its upper bar.</summary>
    Rail,

    /// <summary>A low wall in which a stream goes underground. Its face is on the right of whoever walks along it.</summary>
    Headwall
}
