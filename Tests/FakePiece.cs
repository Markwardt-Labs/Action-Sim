namespace Markwardt.LingeringSky;

/// <summary>A set piece of which nothing is seen.</summary>
/// <param name="maker">Counts how often it is shown.</param>
internal sealed partial class FakePiece(FakePieces maker) : Node3D, IStagePiece
{
    /// <inheritdoc />
    public void Show(StoryState state, float tick)
        => maker.Shown++;
}
