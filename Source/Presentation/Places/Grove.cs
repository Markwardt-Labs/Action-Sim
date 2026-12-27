namespace Markwardt.LingeringSky;

/// <summary>
/// Puts plants of a nursery where they grow. Those of a square that look alike are a <see cref="Copse"/>, and each plant
/// goes over from one version to the next by how far away it is itself.
/// </summary>
/// <param name="nursery">Raises the plants.</param>
/// <param name="square">How many meters wide a square is.</param>
internal sealed class Grove(Nursery nursery, float square)
{
    private readonly Dictionary<(Vector2I Square, int Number, bool HasShadow), Copse> copses = [];
    private readonly Dictionary<Vector2I, Crowd> pictures = [];
    private readonly float blend = 5;
    private readonly float vista = 120;

    /// <summary>Puts a plant somewhere.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="seed">Which of its kind it is.</param>
    /// <param name="place">Where it stands, how it is turned and how large it is.</param>
    /// <param name="tint">The color of its leaves.</param>
    /// <param name="depth">How far behind the edge of a forest it stands, where nobody gets near it.</param>
    public void Plant(PlantKind kind, int seed, Transform3D place, Color tint, float depth = 0)
    {
        PlantModel model = nursery.Pick(kind, seed);
        bool isTree = kind < PlantKind.Shrub;
        (float near, float middle) = isTree ? (32f, 62f) : (0f, 36f);
        Vector2I key = new((int)MathF.Floor(place.Origin.X / square), (int)MathF.Floor(place.Origin.Z / square));
        bool hasShadow = depth < (isTree ? 4 : 1);
        Vector3 size = place.Basis.Scale;

        // The deeper in the woods, the darker it is.
        Color dye = nursery.Dye(tint.Darkened(Math.Clamp(depth * 0.013f, 0, 0.4f)));

        // Shrubs are so simple that one version does for both distances.
        bool isNear = isTree && depth < 5.5f;
        bool isMiddle = depth < (isTree ? 26 : 12);

        if (isMiddle)
        {
            (Vector2I, int, bool) own = (key, model.Number, hasShadow);

            if (!copses.TryGetValue(own, out Copse? copse))
            {
                copse = new Copse(model, near, middle);
                copses.Add(own, copse);
            }

            if (isNear)
            {
                copse.Near.Add(place, dye);
                copse.Wood.Add(place, Colors.White);
            }

            copse.Middle.Add(place, dye, new Vector4(0, 0, 0, isNear ? 0 : 1));
            copse.IsAlways |= !isNear;
            copse.IsAlone |= isTree && depth == 0;
        }

        // Pictures cost so little that larger squares do for them.
        Vector2I view = new((int)MathF.Floor(place.Origin.X / vista), (int)MathF.Floor(place.Origin.Z / vista));

        if (!pictures.TryGetValue(view, out Crowd? far))
        {
            far = new Crowd();
            pictures.Add(view, far);
        }

        // Shrubs and trees go over at different distances, so the last number says from how far away the picture is there.
        Vector2 cell = new Vector2(model.Number % CrownBook.Grid.X, model.Number / CrownBook.Grid.X) / CrownBook.Grid;
        Transform3D card = new(Basis.FromScale(new Vector3(model.Half * (size.X + size.Z) * 0.5f, model.Half * size.Y, 1)), place.Origin - new Vector3(0, 0.05f, 0));
        far.Add(card, dye, new Vector4(cell.X, cell.Y, (int)MathF.Abs(place.Origin.X * 7) % 2, isMiddle ? middle : 0));
    }

    /// <summary>Hands over everything that was planted.</summary>
    /// <returns>The parts of the scene.</returns>
    public IEnumerable<ScenePart> Parts()
    {
        foreach (((_, _, bool hasShadow), Copse copse) in copses)
        {
            Vector3 near = new(0, copse.From, blend);
            yield return new ScenePart(PaintKind.Foliage, copse.Model.Leaves) { Crowd = copse.Near, Span = near, HasShadow = hasShadow };
            yield return new ScenePart(PaintKind.Scenery, copse.Model.Wood) { Crowd = copse.Wood, Span = near, HasShadow = hasShadow };
            yield return new ScenePart(PaintKind.Foliage, copse.Model.Middle) { Crowd = copse.Middle, Span = new Vector3(copse.From, copse.To, blend), IsNear = copse.IsAlways, HasShadow = copse.IsAlone };
        }

        Facets card = new();
        int first = card.Add(new Vector3(-1, 2, 0), Vector3.Back, Colors.White, 0, Vector2.Zero, Vector2.Zero);
        card.Add(new Vector3(1, 2, 0), Vector3.Back, Colors.White, 0, Vector2.Right, Vector2.Zero);
        card.Add(new Vector3(1, 0, 0), Vector3.Back, Colors.White, 0, Vector2.One, Vector2.Zero);
        card.Add(new Vector3(-1, 0, 0), Vector3.Back, Colors.White, 0, Vector2.Down, Vector2.Zero);
        card.Quad(first, first + 1, first + 2, first + 3);
        card.Seal();

        foreach (Crowd crowd in pictures.Values)
        {
            yield return new ScenePart(PaintKind.Crowns, card) { Crowd = crowd, Span = new Vector3(0.1f, 0, blend), IsNear = true, HasShadow = false };
        }
    }
}
