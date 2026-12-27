namespace Markwardt.LingeringSky;

/// <summary>What the teams of a battle are called and the colors they are told apart by. The two sides of a bout wear the first two.</summary>
internal sealed class TeamPalette
{
    /// <summary>The names, that of the first team first.</summary>
    public IReadOnlyList<string> Names { get; } = ["Coral", "Azure", "Jade", "Violet"];

    /// <summary>The colors, that of the first team first.</summary>
    public IReadOnlyList<Color> Colors { get; } = [new(1, 0.44f, 0.36f), new(0.34f, 0.66f, 1), new(0.36f, 0.88f, 0.56f), new(0.78f, 0.5f, 1)];

    /// <summary>Gets the name of a team.</summary>
    /// <param name="team">The team, counted from one.</param>
    /// <returns>Its name, or nothing when there is no such team.</returns>
    public string Name(int team)
        => team >= 1 && team <= Names.Count ? Names[team - 1] : "";

    /// <summary>Gets the color of a team.</summary>
    /// <param name="team">The team, counted from one.</param>
    /// <returns>Its color, or null when there is no such team.</returns>
    public Color? Color(int team)
        => team >= 1 && team <= Colors.Count ? Colors[team - 1] : null;
}
