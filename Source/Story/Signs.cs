namespace Markwardt.LingeringSky;

/// <summary>What is off, or has changed, about the town at the moment. The bits are sent.</summary>
[Flags]
internal enum Signs
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>A door is missing from a house in the Crook, with only wall where it was.</summary>
    NoDoor = 1,

    /// <summary>The windmill stops and starts.</summary>
    MillFalters = 2,

    /// <summary>The windmill stands still.</summary>
    MillStopped = 4,

    /// <summary>Reflections lag behind what they reflect.</summary>
    LateReflections = 8,

    /// <summary>Rings run over the water with every knock.</summary>
    Rings = 16,

    /// <summary>Fine cracks run across the sky.</summary>
    Cracks = 32,

    /// <summary>The sky over the inlet is broken.</summary>
    Break = 64,

    /// <summary>The health of heroes is shown.</summary>
    Gauges = 128,

    /// <summary>The music box plays, and can be heard all over town.</summary>
    BoxPlays = 256,

    /// <summary>The train has left its place at the platform.</summary>
    TrainAway = 512,

    /// <summary>The engine runs, and light comes out of it.</summary>
    EngineLit = 1024,

    /// <summary>The tools of the Planks are brought back.</summary>
    ToolsBack = 2048,

    /// <summary>The lamp glass is brought back.</summary>
    GlassBack = 4096,

    /// <summary>The key is brought back.</summary>
    KeyBack = 8192,

    /// <summary>The lanes across the water stretch and fold.</summary>
    Folding = 16384
}
