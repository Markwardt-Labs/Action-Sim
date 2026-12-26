namespace Markwardt.ActionSim;

/// <summary>A part of a scene that was built beside the game and waits to be handed to the engine.</summary>
/// <param name="Paint">What it is shown with.</param>
/// <param name="Faces">Its faces.</param>
internal sealed record ScenePart(PaintKind Paint, Facets Faces)
{
    /// <summary>How far away it is still shown, in meters, or zero for however far.</summary>
    public float Reach { get; init; }

    /// <summary>Whether it throws a shadow.</summary>
    public bool HasShadow { get; init; } = true;

    /// <summary>Where it stands many times over, or null when it is there once.</summary>
    public Crowd? Crowd { get; init; }

    /// <summary>What it belongs to that comes and goes, or null for what is always there.</summary>
    public string? Group { get; init; }
}
