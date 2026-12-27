namespace Markwardt.LingeringSky;

/// <summary>Paints the letters of the town, the way Elsbeth does, who paints all of its signs.</summary>
internal sealed class LetterBook
{
    private readonly string order = "ABCDEFGHIJKLMNOPQRSTUVWXYZ'?.,-";
    private readonly int across = 6;
    private readonly float girth = 0.105f;
    private readonly Weave weave = new(53);

    // The strokes of each letter, as pairs of a place across and a place down.
    private readonly float[][][] strokes =
    [
        [[-0.44f, 0.68f, 0, -0.68f, 0.44f, 0.68f], [-0.27f, 0.2f, 0.27f, 0.2f]],
        [[-0.38f, -0.68f, -0.38f, 0.68f], [-0.38f, -0.68f, 0.1f, -0.66f, 0.32f, -0.5f, 0.32f, -0.24f, 0.12f, -0.06f, -0.38f, -0.04f], [0.12f, -0.06f, 0.38f, 0.1f, 0.42f, 0.38f, 0.24f, 0.62f, -0.38f, 0.68f]],
        [[0.42f, -0.44f, 0.2f, -0.66f, -0.14f, -0.66f, -0.4f, -0.36f, -0.44f, 0.1f, -0.3f, 0.5f, 0, 0.68f, 0.28f, 0.62f, 0.44f, 0.4f]],
        [[-0.38f, -0.68f, -0.38f, 0.68f], [-0.38f, -0.68f, 0.06f, -0.64f, 0.36f, -0.36f, 0.44f, 0.02f, 0.34f, 0.42f, 0.04f, 0.66f, -0.38f, 0.68f]],
        [[0.4f, -0.68f, -0.38f, -0.68f, -0.38f, 0.68f, 0.42f, 0.68f], [-0.38f, -0.02f, 0.24f, -0.02f]],
        [[0.42f, -0.68f, -0.36f, -0.68f, -0.36f, 0.7f], [-0.36f, -0.02f, 0.26f, -0.02f]],
        [[0.42f, -0.44f, 0.18f, -0.66f, -0.14f, -0.66f, -0.4f, -0.36f, -0.44f, 0.1f, -0.3f, 0.5f, 0, 0.68f, 0.3f, 0.6f, 0.42f, 0.4f, 0.42f, 0.08f, 0.08f, 0.08f]],
        [[-0.4f, -0.7f, -0.4f, 0.7f], [0.4f, -0.7f, 0.4f, 0.7f], [-0.4f, -0.02f, 0.4f, -0.02f]],
        [[0, -0.68f, 0, 0.68f], [-0.18f, -0.68f, 0.18f, -0.68f], [-0.18f, 0.68f, 0.18f, 0.68f]],
        [[0.26f, -0.68f, 0.26f, 0.36f, 0.1f, 0.64f, -0.16f, 0.66f, -0.36f, 0.44f]],
        [[-0.38f, -0.7f, -0.38f, 0.7f], [0.4f, -0.68f, -0.36f, 0.08f], [-0.12f, -0.12f, 0.44f, 0.68f]],
        [[-0.34f, -0.7f, -0.34f, 0.68f, 0.42f, 0.68f]],
        [[-0.5f, 0.7f, -0.42f, -0.68f, 0, 0.24f, 0.42f, -0.68f, 0.5f, 0.7f]],
        [[-0.4f, 0.7f, -0.4f, -0.68f, 0.4f, 0.66f, 0.4f, -0.7f]],
        [[0, -0.68f, -0.32f, -0.52f, -0.46f, -0.1f, -0.42f, 0.32f, -0.2f, 0.62f, 0.1f, 0.67f, 0.36f, 0.46f, 0.46f, 0.04f, 0.38f, -0.42f, 0.14f, -0.66f, 0, -0.68f]],
        [[-0.36f, 0.7f, -0.36f, -0.68f, 0.1f, -0.66f, 0.38f, -0.46f, 0.38f, -0.18f, 0.14f, 0.04f, -0.36f, 0.06f]],
        [[0, -0.68f, -0.32f, -0.52f, -0.46f, -0.1f, -0.42f, 0.32f, -0.2f, 0.62f, 0.1f, 0.67f, 0.36f, 0.46f, 0.46f, 0.04f, 0.38f, -0.42f, 0.14f, -0.66f, 0, -0.68f], [0.12f, 0.34f, 0.5f, 0.78f]],
        [[-0.38f, 0.7f, -0.38f, -0.68f, 0.08f, -0.66f, 0.34f, -0.46f, 0.34f, -0.2f, 0.12f, 0, -0.38f, 0.02f], [0, 0.02f, 0.44f, 0.68f]],
        [[0.38f, -0.46f, 0.16f, -0.66f, -0.14f, -0.66f, -0.36f, -0.46f, -0.32f, -0.2f, 0, -0.02f, 0.32f, 0.18f, 0.38f, 0.42f, 0.2f, 0.64f, -0.12f, 0.68f, -0.4f, 0.46f]],
        [[-0.46f, -0.68f, 0.46f, -0.68f], [0, -0.68f, 0, 0.7f]],
        [[-0.4f, -0.7f, -0.4f, 0.3f, -0.24f, 0.6f, 0.02f, 0.68f, 0.28f, 0.56f, 0.4f, 0.3f, 0.4f, -0.7f]],
        [[-0.44f, -0.7f, 0, 0.68f, 0.44f, -0.7f]],
        [[-0.54f, -0.7f, -0.28f, 0.68f, 0, -0.24f, 0.28f, 0.68f, 0.54f, -0.7f]],
        [[-0.42f, -0.68f, 0.42f, 0.68f], [0.42f, -0.68f, -0.42f, 0.68f]],
        [[-0.44f, -0.7f, 0, -0.02f, 0.44f, -0.7f], [0, -0.02f, 0, 0.7f]],
        [[-0.4f, -0.68f, 0.4f, -0.68f, -0.42f, 0.68f, 0.42f, 0.68f]],
        [[0.06f, -0.74f, -0.04f, -0.42f]],
        [[-0.32f, -0.44f, -0.1f, -0.68f, 0.2f, -0.62f, 0.34f, -0.38f, 0.22f, -0.12f, 0, 0.06f, 0, 0.28f], [0, 0.62f, 0, 0.66f]],
        [[-0.02f, 0.62f, 0.02f, 0.66f]],
        [[0.02f, 0.58f, -0.08f, 0.84f]],
        [[-0.26f, 0.02f, 0.26f, 0.02f]]
    ];

    /// <summary>Finds which part of the picture shows a letter. What no letter is known for is a gap.</summary>
    /// <param name="letter">The letter.</param>
    /// <returns>The part, as wide as the letter is.</returns>
    public Rect2 Part(char letter)
    {
        int found = order.IndexOf(char.ToUpperInvariant(letter), StringComparison.Ordinal);
        int cell = found < 0 ? (across * across) - 1 : found;
        float size = 1f / across;
        return new Rect2(((cell % across) + 0.15f) * size, (cell / across) * size, size * 0.7f, size);
    }

    /// <summary>Paints the letters.</summary>
    /// <param name="u">Where across, from zero to one.</param>
    /// <param name="v">Where down, from zero to one.</param>
    /// <returns>What is there.</returns>
    public Touch Letter(float u, float v)
    {
        int column = Math.Min((int)(u * across), across - 1);
        int row = Math.Min((int)(v * across), across - 1);
        int number = (row * across) + column;
        Vector2 at = new((((u * across) - column) * 2) - 1, (((v * across) - row) * 2) - 1);
        float wear = 0.1f * weave.Deep(u * 40, v * 40, 40, 40);
        Touch ground = Touch.Of(0, wear);

        if (number >= strokes.Length)
        {
            return ground;
        }

        float inside = float.NegativeInfinity;

        foreach (float[] stroke in strokes[number])
        {
            for (int point = 0; point + 3 < stroke.Length; point += 2)
            {
                Vector2 from = new(stroke[point], stroke[point + 1]);
                Vector2 way = new Vector2(stroke[point + 2], stroke[point + 3]) - from;
                inside = MathF.Max(inside, girth + (0.02f * at.Y) - at.DistanceTo(from + (way * Math.Clamp((at - from).Dot(way) / way.LengthSquared(), 0, 1))));
            }
        }

        return ground.Mix(new Touch(0.12f, 0.1f, 0.13f, wear * 2), Math.Clamp((inside / 0.05f) + 0.5f, 0, 1));
    }
}
