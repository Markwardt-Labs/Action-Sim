namespace Markwardt.LingeringSky;

/// <summary>Draws the ground of a place as seen from straight above, to check that what stands where makes sense.</summary>
[ExcludeFromCodeCoverage]
internal sealed class MapSketch
{
    /// <summary>Draws a place.</summary>
    /// <param name="ground">Its ground.</param>
    /// <param name="area">Which part of it, as X and Z.</param>
    /// <param name="scale">How many points of the picture a meter takes.</param>
    /// <returns>The picture.</returns>
    public Image Draw(Ground ground, Rect2 area, float scale)
    {
        int width = (int)(area.Size.X * scale);
        int height = (int)(area.Size.Y * scale);
        Color[] colors = new Color[width * height];
        Parallel.For(0, height, row =>
        {
            for (int column = 0; column < width; column++)
            {
                float x = area.Position.X + ((column + 0.5f) / scale);
                float z = area.Position.Y + ((row + 0.5f) / scale);
                colors[(row * width) + column] = At(ground, x, z, 1 / scale);
            }
        });
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgb8);

        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                image.SetPixel(column, row, colors[(row * width) + column]);
            }
        }

        return image;
    }

    private Color At(Ground ground, float x, float z, float step)
    {
        float top = ground.Floor(new Vector3(x, 200, z));

        if (!float.IsFinite(top))
        {
            return new Color(0.1f, 0.1f, 0.15f);
        }

        float slope = top - ground.Floor(new Vector3(x - step, 200, z - step));
        float light = Math.Clamp(0.78f + (slope * 0.35f / step), 0.35f, 1.15f);
        Color color = ground.SurfaceAt(new Vector3(x, top, z)) switch
        {
            Surface.Stone => new Color(0.8f, 0.77f, 0.7f),
            Surface.Wood => new Color(0.72f, 0.55f, 0.36f),
            Surface.Tile => new Color(0.75f, 0.4f, 0.32f),
            Surface.Wet => new Color(0.42f, 0.6f, 0.7f),
            _ => new Color(0.6f, 0.72f, 0.42f)
        };

        if (ground.Sink is { } sink && top < sink)
        {
            color = new Color(0.3f, 0.48f, 0.62f);
        }

        // A dark line for every meter of height tells how steep the land is.
        bool isContour = MathF.Floor(top) != MathF.Floor(top - slope);
        return color * (light * (isContour ? 0.82f : 1));
    }
}
