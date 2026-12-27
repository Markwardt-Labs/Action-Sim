namespace Markwardt.LingeringSky;

/// <summary>Where a player's input comes from.</summary>
internal interface IInputSource
{
    /// <summary>Reads the input for the next tick.</summary>
    /// <returns>The input.</returns>
    PlayerInput Sample();
}
