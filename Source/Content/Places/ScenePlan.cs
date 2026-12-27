namespace Markwardt.LingeringSky;

/// <summary>Everything that stands in a place. The ground is made from it, and so is the picture, so that the two never disagree.</summary>
internal sealed record ScenePlan
{
    /// <summary>Which place it is.</summary>
    public required SceneId Id { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>The lie of the land, or null where there is none.</summary>
    public Terrain? Terrain { get; init; }

    /// <summary>What nobody gets out of, as X and Z.</summary>
    public required Rect2 Bounds { get; init; }

    /// <summary>The level of the water, or null where there is none.</summary>
    public float? Water { get; init; }

    /// <summary>The height below which a body has fallen into the water or the mist.</summary>
    public float? Sink { get; init; }

    /// <summary>Its buildings.</summary>
    public IReadOnlyList<Building> Buildings { get; init; } = [];

    /// <summary>Its walks, steps and bridges.</summary>
    public IReadOnlyList<Deck> Decks { get; init; } = [];

    /// <summary>Its walls, hedges and fences.</summary>
    public IReadOnlyList<Run> Runs { get; init; } = [];

    /// <summary>What stands about.</summary>
    public IReadOnlyList<Fixture> Fixtures { get; init; } = [];

    /// <summary>Its trees.</summary>
    public IReadOnlyList<TreePlan> Trees { get; init; } = [];

    /// <summary>The woods that close it in, or null where there are none.</summary>
    public Forest? Forest { get; init; }

    /// <summary>What the mist at the end of the world closes around, as X and Z, or null for the bounds.</summary>
    public Rect2? Haze { get; init; }

    /// <summary>Its lanes.</summary>
    public IReadOnlyList<LanePlan> Lanes { get; init; } = [];

    /// <summary>The course of its stream, as X and Z, from its spring down, or nothing where there is none.</summary>
    public IReadOnlyList<Vector2> Stream { get; init; } = [];

    /// <summary>The course of its rails, as X and Z, or nothing where there are none.</summary>
    public IReadOnlyList<Vector2> Rails { get; init; } = [];

    /// <summary>The stretches fights are held in.</summary>
    public IReadOnlyList<Fence> Fences { get; init; } = [];

    /// <summary>Places where the ground folds: whoever walks into one comes out somewhere else.</summary>
    public IReadOnlyList<Fold> Folds { get; init; } = [];

    /// <summary>Places the story knows by name.</summary>
    public IReadOnlyDictionary<string, Vector3> Spots { get; init; } = new Dictionary<string, Vector3>();

    /// <summary>Solids that belong to nothing listed, such as the walls of the car.</summary>
    public IReadOnlyList<Solid> Extras { get; init; } = [];

    /// <summary>The room everything happens in, which the camera has to stay inside of, or null in the open.</summary>
    public Aabb? Room { get; init; }

    /// <summary>Where a party arrives.</summary>
    public Vector3 Arrival { get; init; }

    /// <summary>Which way it looks when it does.</summary>
    public float ArrivalYaw { get; init; }

    /// <summary>Makes the ground of the place.</summary>
    /// <returns>The ground.</returns>
    public Ground Lay()
        => new(Terrain, [.. Buildings.SelectMany(building => building.Solids()), .. Decks.SelectMany(deck => deck.Solids()), .. Runs.SelectMany(run => run.Solids()), .. Fixtures.SelectMany(fixture => fixture.Solids()), .. Trees.SelectMany(tree => tree.Solids()), .. Forest?.Solids() ?? [], .. Extras], Bounds, Sink, Water is not null, Fences);

    /// <summary>Finds the number of a stretch, as <see cref="Ground.Move"/> takes it.</summary>
    /// <param name="name">Its name.</param>
    /// <returns>Its number, counted from one, or zero when there is none of that name.</returns>
    public int FenceOf(string name)
    {
        for (int index = 0; index < Fences.Count; index++)
        {
            if (Fences[index].Name == name)
            {
                return index + 1;
            }
        }

        return 0;
    }
}
