namespace Markwardt.LingeringSky;

/// <summary>Every reaction command.</summary>
internal sealed class ReactionBook
{
    /// <summary>All reaction commands.</summary>
    public IReadOnlyList<ReactionDefinition> All { get; } =
    [
        new(ReactionKind.None, "", MoveId.None, 0),
        new(ReactionKind.Vault, "Vault", MoveId.Vault, 7),
        new(ReactionKind.Topple, "Topple", MoveId.Topple, 4.8f),
        new(ReactionKind.Rebound, "Rebound", MoveId.Rebound, 3.6f),
        new(ReactionKind.Clash, "Clash", MoveId.Clash, 9)
    ];

    /// <summary>Gets a reaction command.</summary>
    /// <param name="kind">Which reaction, which may be a number off the network.</param>
    /// <returns>The reaction, or the empty one when there is none.</returns>
    public ReactionDefinition this[ReactionKind kind] => (int)kind >= 0 && (int)kind < All.Count ? All[(int)kind] : All[0];
}
