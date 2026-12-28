namespace Markwardt.LingeringSky;

/// <summary>What the title screen says, plays and offers for a way to play the game.</summary>
/// <param name="Mode">Which.</param>
/// <param name="Name">Its name.</param>
/// <param name="Line">What it is about, in a few words.</param>
/// <param name="Icon">Its picture.</param>
/// <param name="Track">The music.</param>
/// <param name="Ambience">What can be heard besides.</param>
/// <param name="Choices">What one can do in it, each with the page it opens.</param>
internal sealed record ModeDefinition(GameMode Mode, string Name, string Line, IconId Icon, MusicTrack Track, AmbienceKind Ambience, IReadOnlyList<(string Text, MenuTab Tab)> Choices);
