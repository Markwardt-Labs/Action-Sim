namespace Markwardt.LingeringSky;

/// <summary>The name of another player, which the display writes above their head.</summary>
/// <param name="Name">What they are called.</param>
/// <param name="Above">The place above the head.</param>
/// <param name="Tint">The color they or their team are known by.</param>
/// <param name="Closeness">How well it can be read, from not at all at zero to one, since the names of a crowd would hide it.</param>
internal readonly record struct NameTag(string Name, Vector3 Above, Color Tint, float Closeness);
