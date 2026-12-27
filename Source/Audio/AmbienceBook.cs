namespace Markwardt.LingeringSky;

/// <summary>What can be heard all the time in a place, which is synthesized like everything else.</summary>
internal sealed class AmbienceBook : LoopBook<AmbienceKind>
{
    /// <inheritdoc />
    protected override Recording? Make(AmbienceKind kind)
        => kind == AmbienceKind.None ? null : new PlaceFoley(67 + (int)kind).Make(kind);
}
