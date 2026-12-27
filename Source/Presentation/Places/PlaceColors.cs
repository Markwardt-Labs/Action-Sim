namespace Markwardt.LingeringSky;

/// <summary>The colors the town is painted in. They are few and warm, so that everything in it belongs together.</summary>
internal sealed class PlaceColors
{
    /// <summary>The seven tints of roofs, each with the picture it is laid with.</summary>
    public IReadOnlyList<(Coating Coating, Color Tint)> Roofs { get; } =
    [
        (Coating.Tiles, new Color(0.76f, 0.4f, 0.29f)),
        (Coating.Slates, new Color(0.43f, 0.5f, 0.55f)),
        (Coating.Shingles, new Color(0.56f, 0.43f, 0.36f)),
        (Coating.Tiles, new Color(0.78f, 0.52f, 0.3f)),
        (Coating.Slates, new Color(0.5f, 0.42f, 0.53f)),
        (Coating.Shingles, new Color(0.46f, 0.5f, 0.42f)),
        (Coating.Tiles, new Color(0.63f, 0.32f, 0.33f))
    ];

    /// <summary>The colors of plaster.</summary>
    public IReadOnlyList<Color> Plasters { get; } = [new(0.9f, 0.82f, 0.67f), new(0.87f, 0.74f, 0.6f), new(0.84f, 0.81f, 0.72f), new(0.86f, 0.69f, 0.56f), new(0.77f, 0.8f, 0.71f)];

    /// <summary>The colors of rough stone.</summary>
    public IReadOnlyList<Color> Rubbles { get; } = [new(0.7f, 0.63f, 0.55f), new(0.65f, 0.61f, 0.58f), new(0.73f, 0.64f, 0.52f), new(0.62f, 0.6f, 0.55f)];

    /// <summary>The colors of boards on the outside of houses.</summary>
    public IReadOnlyList<Color> Boards { get; } = [new(0.62f, 0.48f, 0.36f), new(0.55f, 0.56f, 0.5f), new(0.66f, 0.42f, 0.33f), new(0.5f, 0.55f, 0.57f), new(0.68f, 0.56f, 0.38f)];

    /// <summary>The colors of shutters and doors.</summary>
    public IReadOnlyList<Color> Paints { get; } = [new(0.33f, 0.52f, 0.51f), new(0.62f, 0.31f, 0.28f), new(0.36f, 0.43f, 0.58f), new(0.45f, 0.53f, 0.34f), new(0.72f, 0.5f, 0.24f), new(0.5f, 0.35f, 0.47f)];

    /// <summary>The colors of leaves in early autumn, by the tint of a tree.</summary>
    public IReadOnlyList<Color> Leaves { get; } = [new(0.85f, 0.46f, 0.22f), new(0.84f, 0.62f, 0.26f), new(0.5f, 0.59f, 0.28f), new(0.9f, 0.57f, 0.21f), new(0.89f, 0.74f, 0.3f)];

    /// <summary>Dark beams.</summary>
    public Color Beam { get; } = new(0.42f, 0.31f, 0.25f);

    /// <summary>Weathered boards of walks.</summary>
    public Color Walk { get; } = new(0.62f, 0.54f, 0.45f);

    /// <summary>Posts that stand in the water.</summary>
    public Color Pile { get; } = new(0.46f, 0.39f, 0.34f);

    /// <summary>Dressed stone.</summary>
    public Color Stone { get; } = new(0.76f, 0.7f, 0.62f);

    /// <summary>Iron.</summary>
    public Color Iron { get; } = new(0.3f, 0.3f, 0.35f);

    /// <summary>Brass.</summary>
    public Color Brass { get; } = new(0.8f, 0.6f, 0.3f);

    /// <summary>Glass by day.</summary>
    public Color Glass { get; } = new(0.4f, 0.5f, 0.55f);

    /// <summary>The bark of trees.</summary>
    public Color Bark { get; } = new(0.5f, 0.4f, 0.34f);

    /// <summary>Meadows.</summary>
    public Color Meadow { get; } = new(0.55f, 0.58f, 0.28f);

    /// <summary>Canvas.</summary>
    public Color Canvas { get; } = new(0.88f, 0.8f, 0.66f);
}
