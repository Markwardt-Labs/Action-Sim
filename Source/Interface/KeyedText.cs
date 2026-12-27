namespace Markwardt.LingeringSky;

/// <summary>A text broken into lines, in which words in braces stand for buttons and are written as those of whatever the player uses.</summary>
internal sealed class KeyedText
{
    /// <summary>Breaks a text into lines.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">Knows what the buttons are called.</param>
    /// <param name="text">The text.</param>
    /// <param name="size">The size of its letters.</param>
    /// <param name="width">How wide a line may be.</param>
    public KeyedText(IUiKit ui, IInputBindings keys, string text, int size, float width)
    {
        this.ui = ui;
        this.size = size;
        space = ui.Text.GetStringSize(" ", HorizontalAlignment.Left, -1, size).X;
        List<(string Word, bool IsKey, string Tail)> line = [];
        float used = 0;

        foreach (string raw in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            int close = raw.IndexOf('}', StringComparison.Ordinal);
            bool isKey = raw.StartsWith('{') && close > 0;
            string word = isKey ? keys.Name(raw[1..close]) : raw;
            string tail = isKey ? raw[(close + 1)..] : "";

            // A button at the beginning of a sentence is written as one.
            bool isFirst = lines.Count == 0 && line.Count == 0;
            bool isAfterStop = line.Count > 0 ? IsStop(line[^1]) : lines.Count > 0 && IsStop(lines[^1][^1]);
            word = isKey && (isFirst || isAfterStop) ? char.ToUpperInvariant(word[0]) + word[1..] : word;
            float wide = Measure(word, isKey) + Measure(tail, false);

            if (line.Count > 0 && used + wide > width)
            {
                lines.Add(line);
                line = [];
                used = 0;
            }

            line.Add((word, isKey, tail));
            used += wide + space;
        }

        if (line.Count > 0)
        {
            lines.Add(line);
        }

        bool IsStop((string Word, bool IsKey, string Tail) part)
            => (part.Word + part.Tail).EndsWith('.');
    }

    private readonly IUiKit ui;
    private readonly int size;
    private readonly float space;
    private readonly List<IReadOnlyList<(string Word, bool IsKey, string Tail)>> lines = [];

    /// <summary>How tall all lines are together.</summary>
    public float Height => lines.Count * Pace;

    /// <summary>The whole text, with the names of the buttons in it.</summary>
    public string Whole => string.Join(' ', lines.SelectMany(line => line).Select(part => part.Word + part.Tail));

    private float Pace => size * 1.27f;

    /// <summary>Writes the text.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="at">Where the baseline of the first line starts.</param>
    /// <param name="color">The color of the text. The buttons in it are written in gold.</param>
    /// <param name="center">The width the lines are centered in, or null to begin them all at the left.</param>
    public void Draw(CanvasItem on, Vector2 at, Color color, float? center = null)
    {
        foreach (IReadOnlyList<(string Word, bool IsKey, string Tail)> line in lines)
        {
            float wide = line.Sum(part => Measure(part.Word, part.IsKey) + Measure(part.Tail, false)) + (space * (line.Count - 1));
            float left = at.X + (center is { } room ? (room - wide) * 0.5f : 0);
            string run = "";

            // Whole stretches are written at once, so that whoever reads the display meets sentences and not single words.
            foreach ((string word, bool isKey, string tail) in line)
            {
                if (isKey)
                {
                    Flush(ref left, ref run);
                    ui.Write(on, ui.Bold, new Vector2(left, at.Y), word, size, ui.Gold with { A = color.A }, outline: 0);
                    left += Measure(word, true);

                    if (tail.Length > 0)
                    {
                        ui.Write(on, ui.Text, new Vector2(left, at.Y), tail, size, color, outline: 0);
                    }

                    left += Measure(tail, false) + space;
                }
                else
                {
                    run += run.Length > 0 ? $" {word}" : word;
                }
            }

            Flush(ref left, ref run);
            at.Y += Pace;
        }

        void Flush(ref float left, ref string run)
        {
            if (run.Length > 0)
            {
                ui.Write(on, ui.Text, new Vector2(left, at.Y), run, size, color, outline: 0);
                left += Measure(run, false) + space;
                run = "";
            }
        }
    }

    private float Measure(string word, bool isKey)
        => (isKey ? ui.Bold : ui.Text).GetStringSize(word, HorizontalAlignment.Left, -1, size).X;
}
