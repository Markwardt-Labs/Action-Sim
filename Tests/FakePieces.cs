namespace Markwardt.LingeringSky;

/// <summary>Makes an empty node in place of every windmill, and counts how often it is shown.</summary>
internal sealed class FakePieces : IPieceMaker
{
    /// <summary>What it has made, by its kind.</summary>
    public Dictionary<FixtureKind, Node3D> Made { get; } = [];

    /// <summary>How often anything it made was shown.</summary>
    public int Shown { get; set; }

    /// <inheritdoc />
    public Node3D? Make(Fixture fixture)
        => fixture.Kind == FixtureKind.Windmill ? Made[fixture.Kind] = new FakePiece(this) : null;
}
