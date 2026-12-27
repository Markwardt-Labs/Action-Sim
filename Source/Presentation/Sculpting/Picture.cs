namespace Markwardt.LingeringSky;

/// <summary>A square picture painted in code, together with the smaller copies of itself it is shown with from afar.</summary>
internal sealed class Picture
{
    /// <summary>Takes the pixels of a picture and makes its smaller copies, without the engine.</summary>
    /// <param name="size">How many pixels wide and tall it is, which is a power of two.</param>
    /// <param name="pixels">The red, green, blue and alpha of every pixel, row by row.</param>
    public Picture(int size, ReadOnlySpan<byte> pixels)
    {
        byte[] levels = new byte[Weigh(size)];
        pixels.CopyTo(levels);

        for (int side = size, from = 0; side > 1; side /= 2)
        {
            int to = from + (side * side * 4);
            Halve(levels.AsSpan(from, side * side * 4), levels.AsSpan(to), side);
            from = to;
        }

        // The pixels are let go of once the engine has them.
        texture = new(() => ImageTexture.CreateFromImage(Image.CreateFromData(size, size, true, Image.Format.Rgba8, levels)));
    }

    private readonly Lazy<ImageTexture> texture;

    /// <summary>The picture as the engine shows it.</summary>
    public ImageTexture Texture => texture.Value;

    private int Weigh(int side)
        => side < 1 ? 0 : (side * side * 4) + Weigh(side / 2);

    private void Halve(ReadOnlySpan<byte> large, Span<byte> small, int side)
    {
        int width = side * 4;

        for (int row = 0; row < side / 2; row++)
        {
            ReadOnlySpan<byte> upper = large.Slice(row * 2 * width, width);
            ReadOnlySpan<byte> lower = large.Slice(((row * 2) + 1) * width, width);
            Span<byte> into = small.Slice(row * width / 2, width / 2);

            for (int at = 0; at < into.Length; at++)
            {
                int left = (at / 4 * 8) + (at % 4);
                into[at] = (byte)((upper[left] + upper[left + 4] + lower[left] + lower[left + 4] + 2) / 4);
            }
        }
    }
}
