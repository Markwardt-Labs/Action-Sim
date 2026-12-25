namespace Markwardt.ActionSim;

/// <summary>The styles a player can pick from.</summary>
internal interface IHeroStyles
{
    /// <summary>Every style.</summary>
    IReadOnlyList<HeroStyle> All { get; }

    /// <summary>Gets a style by its number, wrapping around.</summary>
    /// <param name="style">The number.</param>
    HeroStyle this[int style] { get; }
}

/// <inheritdoc cref="IHeroStyles" />
internal sealed class HeroStyles : IHeroStyles
{
    /// <inheritdoc />
    public IReadOnlyList<HeroStyle> All { get; } =
    [
        new("Azure", new Color(0.16f, 0.42f, 0.92f), new Color(0.15f, 0.17f, 0.33f), new Color(1, 0.78f, 0.22f), new Color(0.14f, 0.17f, 0.36f), new Color(1, 0.84f, 0.72f)),
        new("Crimson", new Color(0.86f, 0.18f, 0.24f), new Color(0.2f, 0.16f, 0.22f), new Color(0.98f, 0.93f, 0.82f), new Color(0.93f, 0.9f, 0.86f), new Color(0.96f, 0.78f, 0.64f)),
        new("Verdant", new Color(0.18f, 0.66f, 0.42f), new Color(0.32f, 0.23f, 0.17f), new Color(1, 0.56f, 0.2f), new Color(0.96f, 0.84f, 0.46f), new Color(1, 0.86f, 0.74f)),
        new("Violet", new Color(0.56f, 0.32f, 0.88f), new Color(0.14f, 0.14f, 0.28f), new Color(0.32f, 0.96f, 0.86f), new Color(0.93f, 0.93f, 1), new Color(0.78f, 0.58f, 0.46f)),
        new("Amber", new Color(1, 0.62f, 0.14f), new Color(0.27f, 0.2f, 0.32f), new Color(0.2f, 0.58f, 0.98f), new Color(0.42f, 0.2f, 0.12f), new Color(0.62f, 0.44f, 0.34f)),
        new("Slate", new Color(0.36f, 0.42f, 0.54f), new Color(0.12f, 0.13f, 0.19f), new Color(0.98f, 0.3f, 0.42f), new Color(0.78f, 0.3f, 0.2f), new Color(1, 0.86f, 0.76f))
    ];

    /// <inheritdoc />
    public HeroStyle this[int style] => All[Mathf.PosMod(style, All.Count)];
}
