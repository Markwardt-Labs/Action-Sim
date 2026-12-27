namespace Markwardt.LingeringSky;

/// <summary>Which side of a block nobody ever sees, so that it is left out along with its edges.</summary>
internal enum Hidden
{
    /// <summary>None: it is seen from all around.</summary>
    None,

    /// <summary>The one toward its negative Z, which lies against a wall.</summary>
    Back,

    /// <summary>The one toward its negative Y, which lies on something.</summary>
    Below
}
