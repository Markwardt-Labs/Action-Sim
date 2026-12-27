namespace Markwardt.LingeringSky;

/// <summary>How the tools are held and swung. No animation knows of them, so the way of the body, of its feet and of both arms is written by hand for every blow.</summary>
internal sealed class ToolArtBook
{
    /// <summary>Draws every hold and every blow.</summary>
    public ToolArtBook()
        => drafts = new()
        {
            [WeaponId.Knife] = new KnifeArt(),
            [WeaponId.Pole] = new PoleArt(smith),
            [WeaponId.Mallet] = new MalletArt(smith)
        };

    private readonly Toolsmith smith = new();
    private readonly Dictionary<WeaponId, ToolDraft> drafts;

    /// <summary>Gets how a tool is held.</summary>
    /// <param name="weapon">The tool.</param>
    /// <returns>Its holds, or null for whatever one hand is enough for.</returns>
    public ToolArt? Tool(WeaponId weapon)
        => drafts.GetValueOrDefault(weapon)?.Holds;

    /// <summary>Gets how a move is shown with a tool.</summary>
    /// <param name="move">The move.</param>
    /// <param name="weapon">The tool.</param>
    /// <returns>How it is done with that tool, or else with the first one that can, or null for a move that belongs to no tool.</returns>
    public MoveArt? Find(MoveId move, WeaponId weapon)
        => drafts.GetValueOrDefault(weapon)?.Moves.GetValueOrDefault(move) ?? drafts.Values.Select(draft => draft.Moves.GetValueOrDefault(move)).FirstOrDefault(art => art is not null);
}
