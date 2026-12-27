namespace Markwardt.LingeringSky;

/// <summary>An answer a hero can give at the end of a talk.</summary>
/// <param name="Text">What the hero answers.</param>
/// <param name="Reply">What is said to that, or null for nothing.</param>
internal sealed record TalkChoice(string Text, TalkLine? Reply = null);
