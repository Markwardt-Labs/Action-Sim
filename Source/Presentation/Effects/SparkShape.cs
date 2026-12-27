namespace Markwardt.LingeringSky;

/// <summary>What a spark looks like. The numbers are what the shader tells them apart by.</summary>
internal enum SparkShape
{
    /// <summary>A soft dot.</summary>
    Soft = 0,

    /// <summary>A four pointed star.</summary>
    Star = 1,

    /// <summary>A thin ring.</summary>
    Ring = 2,

    /// <summary>A wide, even glow.</summary>
    Glow = 3
}
