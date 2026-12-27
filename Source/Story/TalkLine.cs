namespace Markwardt.LingeringSky;

/// <summary>A line of a talk.</summary>
/// <param name="Who">Who says it, or null when nobody does and it is only told.</param>
/// <param name="Text">The words.</param>
/// <param name="Gesture">What whoever says it does meanwhile.</param>
internal sealed record TalkLine(Townsfolk? Who, string Text, FolkGesture Gesture = FolkGesture.Talk);
