namespace Markwardt.LingeringSky;

/// <summary>Holds the pictures places are painted with, which are made once beside the game, and mixes the paints that show them.</summary>
/// <param name="kit">Gets the shaders and the noise.</param>
internal sealed class PlaceKit(IModelKit kit)
{
    private readonly PatternBook patterns = new();
    private readonly SprayBook sprays = new();
    private Order<byte[][]>? stack;
    private Order<byte[]>? cards;
    private Order<byte[]>? portraits;
    private Texture2DArray? pictures;
    private Texture2D? spray;
    private Texture2D? crown;
    private PlacePaints? common;

    /// <summary>How many meters each picture covers, by its number.</summary>
    public IReadOnlyList<Vector2> Extents { get; } = [.. Enum.GetValues<Coating>().Select(new PatternBook().Extent)];

    /// <summary>The plants that stand in places many times over.</summary>
    public Nursery Nursery => field ??= new Nursery(Extents);

    /// <summary>Whether the pictures are painted.</summary>
    public bool IsReady => stack is { IsReady: true } && cards is { IsReady: true } && portraits is { IsReady: true };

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
                painted[index] = Shrunk(patterns.Paint(coatings[index]), new Vector2I(patterns.Size, patterns.Size));
            }

            return painted;
        });
        cards ??= new Order<byte[]>(() => Shrunk(sprays.Paint(), sprays.Size));
        Nursery nursery = Nursery;
        portraits ??= new Order<byte[]>(() =>
        {
            CrownBook crowns = new(cards.Value, sprays.Size, nursery.Models);
            return Shrunk(crowns.Paint(), CrownBook.Size);
        });
        stack.Start();
        cards.Start();
        portraits.Start();
    }

    /// <summary>Mixes paints for one scene. Waits for the pictures when they are not ready.</summary>
    /// <returns>The paints.</returns>
    public PlacePaints Mix()
    {
        Prepare();
        pictures ??= Stacked();
        spray ??= ImageTexture.CreateFromImage(Image.CreateFromData(sprays.Size.X, sprays.Size.Y, true, Image.Format.Rgba8, cards!.Value));
        Vector2I size = CrownBook.Size;
        crown ??= ImageTexture.CreateFromImage(Image.CreateFromData(size.X, size.Y, true, Image.Format.Rgba8, portraits!.Value));
        return new PlacePaints(kit, pictures, spray, crown);
    }

    private Texture2DArray Stacked()
    {
        Texture2DArray made = new();
        made.CreateFromImages([.. stack!.Value.Select(picture => Image.CreateFromData(patterns.Size, patterns.Size, true, Image.Format.Rgba8, picture))]);
        return made;
    }

    // Adds the smaller versions of a picture behind it, each half as wide and tall as the one before.
    private byte[] Shrunk(byte[] picture, Vector2I size)
    {
        int total = 0;

        for (Vector2I level = size; ; level = Half(level))
        {
            total += level.X * level.Y * 4;

            if (level == Vector2I.One)
            {
                break;
            }
        }

        byte[] all = new byte[total];
        picture.CopyTo(all, 0);
        int from = 0;

        for (Vector2I level = size; level != Vector2I.One; level = Half(level))
        {
            int to = from + (level.X * level.Y * 4);
            Vector2I half = Half(level);
            (int right, int below) = (level.X > 1 ? 4 : 0, level.Y > 1 ? level.X * 4 : 0);

            for (int y = 0; y < half.Y; y++)
            {
                for (int x = 0; x < half.X; x++)
                {
                    int corner = from + (((y * 2 * level.X) + (x * 2)) * 4);

                    for (int channel = 0; channel < 4; channel++)
                    {
                        all[to + (((y * half.X) + x) * 4) + channel] = (byte)((all[corner + channel] + all[corner + right + channel] + all[corner + below + channel] + all[corner + below + right + channel] + 2) / 4);
                    }
                }
            }

            from = to;
        }

        return all;
    }

    private Vector2I Half(Vector2I size)
        => new(Math.Max(size.X / 2, 1), Math.Max(size.Y / 2, 1));
}
