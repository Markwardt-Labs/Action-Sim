namespace Markwardt.LingeringSky;

/// <summary>A reaction command: what it is called, the move it gives and from how far.</summary>
/// <param name="Kind">Which reaction this is.</param>
/// <param name="Name">The name shown to players.</param>
/// <param name="Move">The move the player performs.</param>
/// <param name="Range">The distance to its object within which it is offered.</param>
internal sealed record ReactionDefinition(ReactionKind Kind, string Name, MoveId Move, float Range);
