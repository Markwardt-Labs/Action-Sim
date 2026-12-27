namespace Markwardt.LingeringSky;

/// <summary>The pixels of a sheet while it is painted.</summary>
/// <param name="columns">How many there are across.</param>
/// <param name="rows">How many there are along.</param>
/// <param name="margin">How many of them lie beyond each edge of the sheet.</param>
/// <param name="sheet">The sheet.</param>
internal sealed class Easel(int columns, int rows, int margin, Sheet sheet)
{
    private readonly float[] reds = new float[columns * rows];
    private readonly float[] greens = new float[columns * rows];
    private readonly float[] blues = new float[columns * rows];
    private readonly float[] flares = new float[columns * rows];
    private readonly float[] lights = new float[columns * rows];
    private readonly float turnStep = (sheet.Around.To - sheet.Around.From) / MathF.Max(columns - (margin * 2), 1);
    private readonly float alongStep = (sheet.Along.To - sheet.Along.From) / MathF.Max(rows - (margin * 2), 1);
    private readonly bool isWhole = MathF.Abs(sheet.Around.To - sheet.Around.From) > 0.999f;

    /// <summary>Covers everything with one paint.</summary>
    /// <param name="paint">The paint.</param>
    public void Prime(Paint paint)
    {
        Array.Fill(reds, paint.Color.R);
        Array.Fill(greens, paint.Color.G);
        Array.Fill(blues, paint.Color.B);
        Array.Fill(flares, paint.Flare);
    }

    /// <summary>Paints one thing.</summary>
    /// <param name="mark">What is painted.</param>
    /// <param name="settles">How much of the light and shade underneath a paint covers.</param>
    public void Apply(Mark mark, float settles)
    {
        float pixel = MathF.Max(MathF.Abs(alongStep) * sheet.Pace, 0.0001f);

        for (int row = 0; row < rows; row++)
        {
            float along = AlongAt(row);

            if (along < mark.Along.From || along > mark.Along.To)
            {
                continue;
            }

            float girth = MathF.Max(sheet.Girth(along), 0.0001f);

            // A surface that goes all the way around is painted across its seam, so what lies there is met on either side of it, half a turn away from the anchor at most.
            float left = isWhole ? MathF.Max(mark.Across.From / girth, -0.5f) : mark.Across.From / girth;
            float right = isWhole ? MathF.Min(mark.Across.To / girth, 0.5f) : mark.Across.To / girth;

            for (int lap = isWhole ? -1 : 0; lap <= (isWhole ? 1 : 0); lap++)
            {
                int first = Column(mark.Anchor + left + lap, 0);
                int last = Column(mark.Anchor + right + lap, columns - 1);

                for (int column = first; column <= last; column++)
                {
                    float turn = TurnAt(column);
                    float away = turn - lap - mark.Anchor;

                    if (away < left || away >= right)
                    {
                        continue;
                    }

                    float measure = mark.Measure(away * girth, along, turn);
                    int at = (row * columns) + column;

                    if (mark.Paint is not { } paint)
                    {
                        lights[at] += measure;
                        continue;
                    }

                    float cover = Math.Clamp((measure / MathF.Max(mark.Soft, pixel)) + 0.5f, 0, 1);

                    if (cover > 0)
                    {
                        reds[at] += (paint.Color.R - reds[at]) * cover;
                        greens[at] += (paint.Color.G - greens[at]) * cover;
                        blues[at] += (paint.Color.B - blues[at]) * cover;
                        flares[at] += (paint.Flare - flares[at]) * cover;
                        lights[at] *= 1 - (cover * settles);
                    }
                }
            }
        }
    }

    /// <summary>Lays the light over the paint and hands the pixels over.</summary>
    /// <param name="picture">The picture they go into.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="corner">Where in it they go.</param>
    /// <param name="grain">Where the unevenness of the paint comes from.</param>
    /// <param name="unevenness">How uneven the paint is.</param>
    public void Finish(Span<byte> picture, int width, Vector2I corner, Grain grain, float unevenness)
    {
        for (int row = 0; row < rows; row++)
        {
            float along = AlongAt(row) * sheet.Pace;
            float girth = sheet.Girth(AlongAt(row));

            for (int column = 0; column < columns; column++)
            {
                int at = (row * columns) + column;
                float across = TurnAt(column) * girth;
                float light = lights[at] + (unevenness * (grain.At(across * 21, along * 21) + (0.5f * grain.At(across * 83, along * 83))));
                Color color = new Paint(new Color(reds[at], greens[at], blues[at])).Lit(Math.Clamp(light, -1, 1)).Color;
                int to = (((corner.Y + row) * width) + corner.X + column) * 4;
                picture[to] = (byte)MathF.Round(color.R * 255);
                picture[to + 1] = (byte)MathF.Round(color.G * 255);
                picture[to + 2] = (byte)MathF.Round(color.B * 255);
                picture[to + 3] = (byte)MathF.Round(Math.Clamp(flares[at], 0, 1) * 255);
            }
        }
    }

    private float TurnAt(int column)
        => sheet.Around.From + ((column - margin + 0.5f) * turnStep);

    private float AlongAt(int row)
        => sheet.Along.From + ((row - margin + 0.5f) * alongStep);

    private int Column(float turn, int beyond)
        => float.IsInfinity(turn) ? beyond : Math.Clamp((int)MathF.Round(((turn - sheet.Around.From) / turnStep) + margin - 0.5f), 0, columns - 1);
}
