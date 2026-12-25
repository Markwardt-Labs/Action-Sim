namespace Markwardt.ActionSim;

/// <summary>The colors a player's hero wears, which is how players are told apart.</summary>
/// <param name="Name">What the style is called.</param>
/// <param name="Coat">The color of the coat.</param>
/// <param name="Cloth">The color of the trousers.</param>
/// <param name="Trim">The color of the scarf, the cape and the trim.</param>
/// <param name="Hair">The color of the hair.</param>
/// <param name="Skin">The color of the skin.</param>
internal sealed record HeroStyle(string Name, Color Coat, Color Cloth, Color Trim, Color Hair, Color Skin);
