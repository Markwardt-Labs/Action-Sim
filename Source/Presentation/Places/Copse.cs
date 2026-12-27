namespace Markwardt.LingeringSky;

/// <summary>All plants of a square that look alike, as crowds of each of their versions.</summary>
/// <param name="model">What they look like.</param>
/// <param name="from">From how far away they are seen in their middle version.</param>
/// <param name="to">From how far away they are seen as a picture.</param>
internal sealed class Copse(PlantModel model, float from, float to)
{
    /// <summary>What they look like.</summary>
    public PlantModel Model => model;

    /// <summary>From how far away they are seen in their middle version.</summary>
    public float From => from;

    /// <summary>From how far away they are seen as a picture.</summary>
    public float To => to;

    /// <summary>Whether some of them are never seen in their near version.</summary>
    public bool IsAlways { get; set; }

    /// <summary>Whether some of them stand outside of the woods, where one sees their shadow from afar.</summary>
    public bool IsAlone { get; set; }

    /// <summary>Those seen from nearby.</summary>
    public Crowd Near { get; } = new();

    /// <summary>The wood of those seen from nearby.</summary>
    public Crowd Wood { get; } = new();

    /// <summary>Those seen from further away.</summary>
    public Crowd Middle { get; } = new();
}
