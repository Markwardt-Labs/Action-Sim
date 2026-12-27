namespace Markwardt.LingeringSky;

/// <summary>Reads what is painted in a picture, for the tests of the bodies and the tools they are painted with.</summary>
internal sealed class PaintProbe
{
    /// <summary>Gets what each corner of a mesh sees of a picture.</summary>
    /// <param name="mesh">The mesh, whose first coordinates are those on the picture.</param>
    /// <param name="picture">The picture.</param>
    /// <returns>The color at each corner, whose alpha is that of the picture.</returns>
    public Color[] Seen(Mesh mesh, Texture2D picture)
    {
        byte[] pixels = picture.GetImage().GetData();
        int size = picture.GetWidth();
        return [.. mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.TexUV].AsVector2Array().Select(coord => Pixel(pixels, size, coord))];
    }

    /// <summary>Paints a sheet by itself and gets the color of a place on it.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="spot">The place, from zero to one both across and along.</param>
    /// <returns>The color, whose alpha tells how far it takes on the color of a form.</returns>
    public Color On(Sheet sheet, Vector2 spot)
    {
        Canvas canvas = new(256);
        canvas.Add(sheet);
        return Pixel(canvas.Develop().Texture.GetImage().GetData(), canvas.Size, canvas.Coord(sheet, spot));
    }

    /// <summary>Paints a sheet by itself and gets all of it.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <returns>The colors, by how far across and how far along they are.</returns>
    public Color[,] Whole(Sheet sheet)
    {
        Canvas canvas = new(512);
        canvas.Add(sheet);
        byte[] pixels = canvas.Develop().Texture.GetImage().GetData();
        Vector2I low = (Vector2I)(canvas.Coord(sheet, Vector2.Zero) * canvas.Size).Round();
        Vector2I high = (Vector2I)(canvas.Coord(sheet, Vector2.One) * canvas.Size).Round();
        Color[,] whole = new Color[high.X - low.X, high.Y - low.Y];

        for (int column = 0; column < whole.GetLength(0); column++)
        {
            for (int row = 0; row < whole.GetLength(1); row++)
            {
                whole[column, row] = Pixel(pixels, canvas.Size, (new Vector2(low.X + column, low.Y + row) + (Vector2.One * 0.5f)) / canvas.Size);
            }
        }

        return whole;
    }

    /// <summary>Counts the pixels of a picture that are of a kind.</summary>
    /// <param name="picture">The picture.</param>
    /// <param name="kind">Tells whether a color is of the kind.</param>
    /// <returns>The number of pixels.</returns>
    public int Count(Texture2D picture, Func<Color, bool> kind)
    {
        byte[] pixels = picture.GetImage().GetData();
        int found = 0;

        for (int at = 0; at < picture.GetWidth() * picture.GetHeight() * 4; at += 4)
        {
            found += kind(Read(pixels, at)) ? 1 : 0;
        }

        return found;
    }

    /// <summary>Counts the pixels in which two pictures of the same size differ.</summary>
    /// <param name="one">One picture.</param>
    /// <param name="other">The other picture.</param>
    /// <returns>The number of pixels.</returns>
    public int Differ(Texture2D one, Texture2D other)
    {
        byte[] first = one.GetImage().GetData();
        byte[] second = other.GetImage().GetData();
        first.Length.ShouldBe(second.Length);
        int differing = 0;

        for (int at = 0; at < one.GetWidth() * one.GetHeight() * 4; at += 4)
        {
            differing += first.AsSpan(at, 4).SequenceEqual(second.AsSpan(at, 4)) ? 0 : 1;
        }

        return differing;
    }

    /// <summary>Tells whether two colors are the same, apart from what is lost when a color is kept in bytes.</summary>
    /// <param name="color">One color.</param>
    /// <param name="other">The other color.</param>
    /// <returns>Whether nobody could tell them apart.</returns>
    public bool Near(Color color, Color other)
        => MathF.Abs(color.R - other.R) < 0.006f && MathF.Abs(color.G - other.G) < 0.006f && MathF.Abs(color.B - other.B) < 0.006f;

    private Color Pixel(byte[] pixels, int size, Vector2 coord)
        => Read(pixels, ((Math.Clamp((int)(coord.Y * size), 0, size - 1) * size) + Math.Clamp((int)(coord.X * size), 0, size - 1)) * 4);

    private Color Read(byte[] pixels, int at)
        => new(pixels[at] / 255f, pixels[at + 1] / 255f, pixels[at + 2] / 255f, pixels[at + 3] / 255f);
}
