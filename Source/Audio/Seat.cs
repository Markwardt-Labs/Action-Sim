namespace Markwardt.LingeringSky;

/// <summary>Where an instrument sits in the orchestra, and how it is played.</summary>
/// <param name="Play">Plays one note of a frequency for so many seconds.</param>
/// <param name="Volume">How loud it is.</param>
/// <param name="Space">How much of it is heard from the room.</param>
/// <param name="Pan">Where it sits, from minus one at the left to one at the right.</param>
/// <param name="Spread">How far its high notes are to the right of its low ones.</param>
/// <param name="Width">How far to both sides it is heard, for one that is many.</param>
internal sealed record Seat(Func<float, float, Random, float[]> Play, float Volume, float Space, float Pan = 0, float Spread = 0, float Width = 0);
