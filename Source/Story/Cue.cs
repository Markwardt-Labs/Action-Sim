namespace Markwardt.LingeringSky;

/// <summary>One step of a script. The story goes on once it is over.</summary>
/// <param name="IsOver">Tells whether it is, asked every tick.</param>
/// <param name="Scenes">A script to be played in its place, or null.</param>
internal sealed record Cue(Func<bool>? IsOver, IEnumerable<Cue>? Scenes = null);
