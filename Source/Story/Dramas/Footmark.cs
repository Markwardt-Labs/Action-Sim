namespace Markwardt.LingeringSky;

/// <summary>A place on the stage of a drama, seen from its middle.</summary>
/// <param name="X">How far to the right, in meters.</param>
/// <param name="Z">How far ahead.</param>
/// <param name="Turn">Which way whoever stands there looks, in degrees to the right of the way ahead.</param>
/// <param name="Y">How far above the floor at the middle, where that has to be said: for a seat, or for one of two floors above each other.</param>
internal readonly record struct Footmark(float X, float Z, float Turn = 0, float Y = 0);
