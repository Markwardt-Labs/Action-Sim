namespace Markwardt.LingeringSky;

/// <summary>One note of a piece of music.</summary>
/// <param name="Instrument">What it is played on.</param>
/// <param name="Beat">When it begins, in beats from the beginning of the piece.</param>
/// <param name="Length">How many beats it is held.</param>
/// <param name="Pitch">Its height in half steps, sixty being the middle C. What lies between two notes is out of tune.</param>
/// <param name="Volume">How loud it is, one being as loud as its instrument usually plays.</param>
/// <param name="IsBackward">Whether it is played backward, swelling up to its beat from as long before as it is held.</param>
internal readonly record struct ScoreNote(Instrument Instrument, float Beat, float Length, float Pitch, float Volume, bool IsBackward = false);
