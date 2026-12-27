namespace Markwardt.LingeringSky;

/// <summary>A surface to be wrapped around a limb: skin, a garment, a lock of hair.</summary>
/// <param name="Limb">The limb.</param>
/// <param name="From">Where along the limb it starts.</param>
/// <param name="To">Where along the limb it ends.</param>
/// <param name="Rings">How many rows of faces it has along the limb.</param>
/// <param name="Sides">How many faces each row has.</param>
/// <param name="Paint">What it is painted with to begin with.</param>
internal sealed record Shell(Limb Limb, float From, float To, int Rings, int Sides, Paint Paint)
{
    /// <summary>Gets how far outward of the limb the surface is at a place along it and around it, or null for none.</summary>
    public Func<float, float, float>? Ease { get; init; }

    /// <summary>Gets from where to where around the limb the surface reaches at a place along it, or null for all the way around.</summary>
    public Func<float, (float From, float To)>? Span { get; init; }

    /// <summary>How thick the cloth is. Anything above zero gives the surface an inner wall and closes its edges.</summary>
    public float Thickness { get; init; }

    /// <summary>What the inner wall is painted with, or null for a shade of the outer paint. An end of a surface without thickness is closed with it.</summary>
    public Paint? Lining { get; init; }

    /// <summary>Whether the start is closed, for a surface without thickness.</summary>
    public bool IsClosedAtStart { get; init; }

    /// <summary>Whether the end is closed, for a surface without thickness.</summary>
    public bool IsClosedAtEnd { get; init; }

    /// <summary>Gets how much light the shape gives a place along the limb and around it, or null for none.</summary>
    public Func<float, float, float>? Light { get; init; }

    /// <summary>Gets where on the picture of the face a place along the limb and around it is, or null for a surface without one.</summary>
    public Func<float, float, Vector2>? Feature { get; init; }

    /// <summary>Gets which way a place along the limb and around it is lit as facing, or null for the way the faces lie.</summary>
    public Func<float, float, Vector3>? Facing { get; init; }

    /// <summary>Gets how far along each share of the rows is, for rows that lie closer together in some places than in others, or null for even ones.</summary>
    public Func<float, float>? Rows { get; init; }

    /// <summary>Gets how far around each share of the faces of a row is, or null for even ones.</summary>
    public Func<float, float>? Columns { get; init; }

    /// <summary>A sheet of an earlier surface to be painted on as well, as for the other one of a pair of sleeves, or null for one of its own.</summary>
    public Sheet? Sheet { get; init; }

    /// <summary>How finely it is painted, where one is as finely as the rest of the body.</summary>
    public float Fineness { get; init; } = 1;
}
