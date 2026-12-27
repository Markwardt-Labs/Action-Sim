namespace Markwardt.LingeringSky;

/// <summary>Raises a few plants of every kind, in colors that are only told apart from each other. What each one is dyed in is up to where it is put.</summary>
/// <param name="extents">How many meters each picture covers, by its number.</param>
internal sealed class Nursery(IReadOnlyList<Vector2> extents)
{
    private readonly TreeBook book = new();
    private readonly (PlantKind Kind, int Count)[] beds =
    [
        (PlantKind.Broad, 5), (PlantKind.Pear, 2), (PlantKind.Willow, 2), (PlantKind.Birch, 2), (PlantKind.Poplar, 1), (PlantKind.Spruce, 2), (PlantKind.Pine, 2), (PlantKind.Shrub, 2),
        (PlantKind.Blossom, 1), (PlantKind.Bramble, 1), (PlantKind.Fern, 1)
    ];

    /// <summary>Every plant it raises, by its number.</summary>
    public IReadOnlyList<PlantModel> Models => field ??= Raise();

    // A dye can only be as bright as the engine keeps it, so the leaves are raised a little darker than white.
    private Color Neutral => new(0.8f, 0.8f, 0.8f);

    /// <summary>Picks a plant.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="seed">What chance is taken from.</param>
    /// <returns>One of its kind.</returns>
    public PlantModel Pick(PlantKind kind, int seed)
    {
        int first = 0;

        foreach ((PlantKind other, int count) in beds)
        {
            if (other == kind)
            {
                return Models[first + (seed % count)];
            }

            first += count;
        }

        throw new ArgumentOutOfRangeException(nameof(kind), kind, "It is not raised here.");
    }

    /// <summary>Gets the color to dye a plant with so that its leaves come out in a color.</summary>
    /// <param name="tint">The color.</param>
    /// <returns>The dye.</returns>
    public Color Dye(Color tint)
        => new(tint.R / Neutral.R, tint.G / Neutral.G, tint.B / Neutral.B);

    private PlantModel[] Raise()
    {
        (PlantKind Kind, int Variant)[] plants = [.. beds.SelectMany(bed => Enumerable.Range(0, bed.Count).Select(variant => (bed.Kind, variant)))];
        PlantModel[] models = new PlantModel[plants.Length];
        Parallel.For(0, plants.Length, Workshop.Spread, number =>
        {
            (Site near, Site far) = (Fresh(), Fresh());
            (PlantKind kind, int variant) = plants[number];
            Color other = new(0.92f, 0.77f, 0.66f);
            book.Grow(near, kind, variant, Neutral, other, true);
            book.Grow(far, kind, variant, Neutral, other, kind >= PlantKind.Shrub);
            float wide = near.Main.Leaf.Places.Max(place => MathF.Max(MathF.Abs(place.X), MathF.Abs(place.Z)));
            float tall = near.Main.Leaf.Places.Max(place => place.Y);
            models[number] = new PlantModel(kind, number, near.Main.Leaf, near.Main.Solid, far.Main.Leaf, MathF.Max(wide, tall * 0.5f) * 1.03f);
        });

        foreach (Facets faces in models.SelectMany(model => new[] { model.Leaves, model.Wood, model.Middle }))
        {
            faces.Seal();
        }

        return models;
    }

    private Site Fresh()
        => new(new Carver(Transform3D.Identity, extents), new Carver(Transform3D.Identity, extents), new Facets());
}
