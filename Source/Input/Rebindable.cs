namespace Markwardt.LingeringSky;

/// <summary>Something the player can put on another key or button.</summary>
/// <param name="Action">The input action.</param>
/// <param name="What">What it does, as the settings list it.</param>
/// <param name="HasPad">Whether a gamepad button can be given to it as well.</param>
internal sealed record Rebindable(StringName Action, string What, bool HasPad = true);
