namespace Markwardt.LingeringSky;

/// <summary>Breaks a text into lines that fit a width. The lines are found from the whole text, so that nothing jumps while it is written out letter by letter.</summary>
/// <param name="font">The typeface.</param>
/// <param name="size">The height of its letters.</param>
/// <param name="width">The width there is.</param>
internal sealed class TextFlow(Font font, int size, float width)
{
    private string known = "";
    private IReadOnlyList<string> lines = [];

    /// <summary>Gets the lines of a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>Its lines.</returns>
    public IReadOnlyList<string> Break(string text)
    {
        if (text == known)
        {
            return lines;
        }

        List<string> found = [];
        string line = "";

        foreach (string word in text.Split(' '))
        {
            string longer = line.Length == 0 ? word : $"{line} {word}";

            if (line.Length > 0 && WidthOf(longer) > width)
            {
                found.Add(line);
                line = word;
            }
            else
            {
                line = longer;
            }
        }

        found.Add(line);
        known = text;
        lines = found;
        return lines;
    }

    /// <summary>Measures a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>How wide it is on one line.</returns>
    public float WidthOf(string text)
        => font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X;
}
