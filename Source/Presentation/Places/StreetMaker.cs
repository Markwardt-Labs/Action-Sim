namespace Markwardt.LingeringSky;

/// <summary>
/// Makes the small things that stand about as nodes of their own, for whatever is shown outside of a scene. A <see cref="SceneView"/>
/// builds them from the same book, but merges them into its squares.
/// </summary>
/// <param name="kit">The shapes and materials.</param>
internal sealed class StreetMaker(IModelKit kit) : IPieceMaker
{
    private readonly StreetBook book = new();

    /// <summary>Tells whether it makes something.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>Whether it does.</returns>
    public bool Makes(FixtureKind kind)
        => book.Knows(kind);

    /// <inheritdoc />
    public Node3D? Make(Fixture fixture)
    {
        if (!book.Knows(fixture.Kind))
        {
            return null;
        }

        if (fixture.Kind == FixtureKind.Globe)
        {
            return new GlobeView(fixture, kit, kit.Places.Common);
        }

        Site site = new(new Carver(Transform3D.Identity, kit.Places.Extents), new Carver(Transform3D.Identity, kit.Places.Extents), new Facets());
        book.Build(site, fixture);
        site.Main.Solid.Append(site.Fine.Solid);
        site.Main.Leaf.Append(site.Fine.Leaf);
        ArrayMesh mesh = new();
        site.Main.Solid.Commit(mesh, kit.Places.Common.Scenery);
        site.Main.Leaf.Commit(mesh, kit.Places.Common.Foliage);
        return new MeshInstance3D { Mesh = mesh };
    }
}
