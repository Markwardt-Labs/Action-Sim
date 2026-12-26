namespace Markwardt.ActionSim;

/// <summary>Holds the pictures places are painted with, which are made once beside the game, and mixes the paints that show them.</summary>
/// <param name="kit">Gets the shaders and the noise.</param>
internal sealed class PlaceKit(IModelKit kit)
{
    private readonly PatternBook patterns = new();
    private readonly SprayBook sprays = new();
    private Order<byte[][]>? stack;
    private Order<byte[]>? cards;
    private Texture2DArray? pictures;
    private Texture2D? spray;
    private PlacePaints? common;

    /// <summary>How many meters each picture covers, by its number.</summary>
    public IReadOnlyList<Vector2> Extents { get; } = [.. Enum.GetValues<Coating>().Select(new PatternBook().Extent)];

    /// <summary>Whether the pictures are painted.</summary>
    public bool IsReady => stack is { IsReady: true } && cards is { IsReady: true };

    /// <summary>The paints of whatever is shown outside of a scene.</summary>
    public PlacePaints Common => common ??= Mix();

    /// <summary>Has the pictures painted beside the game.</summary>
    public void Prepare()
    {
        stack ??= new Order<byte[][]>(() =>
        {
            Coating[] coatings = Enum.GetValues<Coating>();
            byte[][] painted = new byte[coatings.Length][];

            for (int index = 0; index < coatings.Length; index++)
            {
                painted[index] = Shrunk(patterns.Paint(coatings[index]), patterns.Size);
            }

            return painted;
        });
        cards ??= new Order<byte[]>(() => Shrunk(sprays.Paint(), sprays.Size));
        stack.Start();
        cards.Start();
    }

    /// <summary>Mixes paints for one scene. Waits for the pictures when they are not ready.</summary>
    /// <returns>The paints.</returns>
    public PlacePaints Mix()
    {
        Prepare();
        pictures ??= Stacked();
        spray ??= ImageTexture.CreateFromImage(Image.CreateFromData(sprays.Size, sprays.Size, true, Image.Format.Rgba8, cards!.Value));
        return new PlacePaints(kit, pictures, spray);
    }

    private Texture2DArray Stacked()
    {
        Texture2DArray made = new();
        made.CreateFromImages([.. stack!.Value.Select(picture => Image.CreateFromData(patterns.Size, patterns.Size, true, Image.Format.Rgba8, picture))]);
        return made;
    }

    // Adds the smaller versions of a picture behind it, each half as wide as the one before.
    private byte[] Shrunk(byte[] picture, int size)
    {
        int total = 0;

        for (int side = size; side > 0; side /= 2)
        {
            total += side * side * 4;
        }

        byte[] all = new byte[total];
        picture.CopyTo(all, 0);
        int from = 0;

        for (int side = size; side > 1; side /= 2)
        {
            int to = from + (side * side * 4);
            int half = side / 2;

            for (int y = 0; y < half; y++)
            {
                for (int x = 0; x < half; x++)
                {
                    int corner = from + (((y * 2 * side) + (x * 2)) * 4);

                    for (int channel = 0; channel < 4; channel++)
                    {
                        all[to + (((y * half) + x) * 4) + channel] = (byte)((all[corner + channel] + all[corner + 4 + channel] + all[corner + (side * 4) + channel] + all[corner + (side * 4) + 4 + channel] + 2) / 4);
                    }
                }
            }

            from = to;
        }

        return all;
    }
}
