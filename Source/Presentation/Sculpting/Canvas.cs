namespace Markwardt.LingeringSky;

/// <summary>
/// The picture a body is painted with, one sheet beside the other. The sheets are given their places once the first of these is asked
/// for, in one scale for the whole body, so that every part of it is painted as finely as there is room for.
/// </summary>
/// <param name="size">How many pixels wide and tall the picture is.</param>
internal sealed class Canvas(int size = 1024)
{
    private readonly List<Sheet> sheets = [];
    private readonly Dictionary<Sheet, Rect2I> places = [];
    private readonly int margin = 4;
    private readonly float finest = 1000;
    private float scale;

    /// <summary>How many pixels wide and tall the picture is.</summary>
    public int Size => size;

    /// <summary>The sheets on it.</summary>
    public IReadOnlyList<Sheet> Sheets => sheets;

    /// <summary>How many pixels a meter is painted with.</summary>
    public float Scale
    {
        get
        {
            Arrange();
            return scale;
        }
    }

    /// <summary>Adds a sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <returns>The same sheet.</returns>
    /// <exception cref="InvalidOperationException">The other sheets have been given their places already.</exception>
    public Sheet Add(Sheet sheet)
    {
        if (scale > 0)
        {
            throw new InvalidOperationException("The sheets of this picture have their places already.");
        }

        sheets.Add(sheet);
        return sheet;
    }

    /// <summary>Gets where on the picture a place on a sheet is.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="spot">The place on it, from zero to one both across and along.</param>
    /// <returns>The coordinates on the picture, from zero to one.</returns>
    public Vector2 Coord(Sheet sheet, Vector2 spot)
    {
        Arrange();
        Rect2I place = places[sheet];
        Vector2 inner = place.Size - (Vector2I.One * margin * 2);
        return (place.Position + (Vector2.One * margin) + (spot * inner)) / size;
    }

    /// <summary>Paints all sheets, several at once.</summary>
    /// <returns>The picture. Its alpha tells how far a place takes on the color of a form.</returns>
    public Picture Develop()
    {
        Arrange();
        byte[] pixels = new byte[size * size * 4];
        Parallel.ForEach(places, Workshop.Spread, place => place.Key.Develop(pixels, size, place.Value, margin));
        return new Picture(size, pixels);
    }

    // Gives every sheet its place, in the largest scale at which all of them fit, once the first of the places is needed.
    private void Arrange()
    {
        if (scale > 0)
        {
            return;
        }

        Sheet[] order = [.. sheets.OrderByDescending(sheet => sheet.Size.Y * sheet.Fineness)];
        float low = 0;
        float high = finest;

        for (int step = 0; step < 14 && low < finest; step++)
        {
            float tried = step == 0 ? high : (low + high) * 0.5f;
            (low, high) = Fits(order, tried) ? (tried, high) : (low, tried);
        }

        scale = low;
        Fits(order, low);
    }

    // Sheets stand on shelves, the tallest first, each on the first shelf with room for it.
    private bool Fits(Sheet[] order, float scale)
    {
        places.Clear();
        List<(int Top, int Height, int Used)> shelves = [];
        int bottom = 0;

        foreach (Sheet sheet in order)
        {
            int wide = Math.Clamp((int)MathF.Ceiling(sheet.Size.X * sheet.Fineness * scale), 2, size - (margin * 2)) + (margin * 2);
            int tall = Math.Clamp((int)MathF.Ceiling(sheet.Size.Y * sheet.Fineness * scale), 2, size - (margin * 2)) + (margin * 2);
            int found = shelves.FindIndex(shelf => shelf.Height >= tall && shelf.Used + wide <= size);

            if (found < 0)
            {
                if (bottom + tall > size)
                {
                    return false;
                }

                found = shelves.Count;
                shelves.Add((bottom, tall, 0));
                bottom += tall;
            }

            (int top, int height, int used) = shelves[found];
            places[sheet] = new Rect2I(used, top, wide, tall);
            shelves[found] = (top, height, used + wide);
        }

        return true;
    }
}
