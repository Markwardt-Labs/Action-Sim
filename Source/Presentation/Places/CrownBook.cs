namespace Markwardt.LingeringSky;

/// <summary>
/// Takes a picture of every plant of a nursery, seen level from its front, for the cards that stand in for it far away. It works out by
/// itself what an engine would draw, so it can be done beside the game, and keeps the same four channels as the sprays.
/// </summary>
/// <param name="sprays">The picture of the sprays.</param>
/// <param name="size">How many pixels wide and tall that is.</param>
/// <param name="models">The plants.</param>
internal sealed class CrownBook(byte[] sprays, Vector2I size, IReadOnlyList<PlantModel> models)
{
    private readonly int fineness = 2;
    private readonly byte least = 107;

    /// <summary>How many pictures lie side by side and one below the other.</summary>
    public static Vector2I Grid => new(8, 4);

    /// <summary>How many pixels wide and tall all of them are together.</summary>
    public static Vector2I Size => Grid * Side;

    private static int Side => 256;

    /// <summary>Takes the pictures.</summary>
    /// <returns>The pixels, row by row, four bytes each.</returns>
    public byte[] Paint()
    {
        byte[] pixels = new byte[Size.X * Size.Y * 4];
        Parallel.ForEach(models, Workshop.Spread, model => Take(pixels, model));
        return pixels;
    }

    private void Take(byte[] pixels, PlantModel model)
    {
        int wide = Side * fineness;
        float[] depths = new float[wide * wide];
        byte[] fine = new byte[wide * wide * 4];
        Array.Fill(depths, float.NegativeInfinity);
        Draw(model.Leaves, true);
        Draw(model.Wood, false);
        Shrink(pixels, fine, new Vector2I(model.Number % Grid.X, model.Number / Grid.X) * Side);

        void Draw(Facets faces, bool isLeaf)
        {
            Vector3 Seen(Vector3 place)
                => new(((place.X / model.Half * 0.5f) + 0.5f) * wide, (1 - (place.Y / (model.Half * 2))) * wide, place.Z);

            foreach ((int a, int b, int c) in faces.Triples())
            {
                Triangle(faces, isLeaf, (a, b, c), (Seen(faces.Places[a]), Seen(faces.Places[b]), Seen(faces.Places[c])));
            }
        }

        void Triangle(Facets faces, bool isLeaf, (int A, int B, int C) corners, (Vector3 A, Vector3 B, Vector3 C) at)
        {
            float whole = ((at.B.X - at.A.X) * (at.C.Y - at.A.Y)) - ((at.B.Y - at.A.Y) * (at.C.X - at.A.X));

            if (MathF.Abs(whole) < 0.01f)
            {
                return;
            }

            (Vector2 coordA, Vector2 coordB, Vector2 coordC) = (faces.Coords[corners.A], faces.Coords[corners.B], faces.Coords[corners.C]);
            (Color tintA, Color tintB, Color tintC) = (faces.Tints[corners.A], faces.Tints[corners.B], faces.Tints[corners.C]);
            int left = Math.Max((int)MathF.Min(at.A.X, MathF.Min(at.B.X, at.C.X)), 0);
            int right = Math.Min((int)MathF.Max(at.A.X, MathF.Max(at.B.X, at.C.X)) + 1, wide - 1);
            int top = Math.Max((int)MathF.Min(at.A.Y, MathF.Min(at.B.Y, at.C.Y)), 0);
            int bottom = Math.Min((int)MathF.Max(at.A.Y, MathF.Max(at.B.Y, at.C.Y)) + 1, wide - 1);

            for (int row = top; row <= bottom; row++)
            {
                for (int column = left; column <= right; column++)
                {
                    (float x, float y) = (column + 0.5f, row + 0.5f);
                    float one = (((at.B.X - x) * (at.C.Y - y)) - ((at.B.Y - y) * (at.C.X - x))) / whole;
                    float two = (((at.C.X - x) * (at.A.Y - y)) - ((at.C.Y - y) * (at.A.X - x))) / whole;
                    float three = 1 - one - two;

                    if (one < 0 || two < 0 || three < 0)
                    {
                        continue;
                    }

                    int index = (row * wide) + column;
                    float depth = (at.A.Z * one) + (at.B.Z * two) + (at.C.Z * three);

                    if (depth <= depths[index])
                    {
                        continue;
                    }

                    (float light, float warmth, byte matter) = (0, 0.5f, 128);

                    if (isLeaf)
                    {
                        Vector2 coord = (coordA * one) + (coordB * two) + (coordC * three);
                        int spot = ((Math.Clamp((int)(coord.Y * size.Y), 0, size.Y - 1) * size.X) + Math.Clamp((int)(coord.X * size.X), 0, size.X - 1)) * 4;

                        if (sprays[spot + 3] < least)
                        {
                            continue;
                        }

                        (light, warmth, matter) = (((sprays[spot] / 255f) - 0.5f) * 1.7f, sprays[spot + 1] / 255f, sprays[spot + 2]);
                    }

                    // The own color of a puff of leaves is kept as its warmth, since the card is dyed as a whole.
                    float bright = (tintA.A * one) + (tintB.A * two) + (tintC.A * three);
                    float red = (tintA.R * one) + (tintB.R * two) + (tintC.R * three);
                    float green = (tintA.G * one) + (tintB.G * two) + (tintC.G * three);
                    light += (bright - 0.5f) * 2;
                    warmth += matter < 26 ? ((red / MathF.Max(green, 0.01f)) - 1) * 1.6f : 0;
                    depths[index] = depth;
                    fine[index * 4] = (byte)(Math.Clamp(0.5f + (light / 1.7f), 0, 1) * 255);
                    fine[(index * 4) + 1] = (byte)(Math.Clamp(warmth, 0, 1) * 255);
                    fine[(index * 4) + 2] = matter;
                    fine[(index * 4) + 3] = 255;
                }
            }
        }
    }

    // What nothing is drawn on takes the mean of everything else, so that the outline keeps its color when the picture gets smaller.
    private void Shrink(byte[] pixels, byte[] fine, Vector2I corner)
    {
        Vector3 sum = Vector3.Zero;
        float count = 0;

        for (int index = 0; index < fine.Length; index += 4)
        {
            if (fine[index + 3] > 0 && fine[index + 2] < 26)
            {
                sum += new Vector3(fine[index], fine[index + 1], fine[index + 2]);
                count++;
            }
        }

        sum /= MathF.Max(count, 1);

        for (int row = 0; row < Side; row++)
        {
            for (int column = 0; column < Side; column++)
            {
                Vector3 mean = Vector3.Zero;
                int covered = 0;

                for (int part = 0; part < fineness * fineness; part++)
                {
                    int from = ((((row * fineness) + (part / fineness)) * Side * fineness) + (column * fineness) + (part % fineness)) * 4;

                    if (fine[from + 3] > 0)
                    {
                        mean += new Vector3(fine[from], fine[from + 1], fine[from + 2]);
                        covered++;
                    }
                }

                mean = covered > 0 ? mean / covered : sum;
                int to = (((corner.Y + row) * Size.X) + corner.X + column) * 4;
                (pixels[to], pixels[to + 1], pixels[to + 2], pixels[to + 3]) = ((byte)mean.X, (byte)mean.Y, (byte)mean.Z, (byte)(covered * 255 / (fineness * fineness)));
            }
        }
    }
}
