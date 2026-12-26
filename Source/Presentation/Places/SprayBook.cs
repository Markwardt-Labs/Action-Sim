namespace Markwardt.ActionSim;

/// <summary>
/// Paints the leaves, blades and flowers that foliage is made of, all in one picture. Its red says how light a place is, its green how
/// warm, its blue whether it is a petal or a seed head, and its alpha where there is anything.
/// </summary>
internal sealed class SprayBook
{
    /// <summary>How many pixels wide and tall the picture is.</summary>
    public int Size { get; } = 1024;

    private readonly int side = 256;
    private readonly int margin = 5;

    /// <summary>Paints the picture.</summary>
    /// <returns>Its pixels, row by row, four bytes each.</returns>
    public byte[] Paint()
    {
        byte[] pixels = new byte[Size * Size * 4];

        for (int at = 0; at < pixels.Length; at += 4)
        {
            (pixels[at], pixels[at + 1], pixels[at + 2]) = (96, 128, 0);
        }

        Parallel.ForEach(Enum.GetValues<Spray>(), Workshop.Spread, spray => Draw(pixels, spray, new Random((int)spray + 40)));
        return pixels;
    }

    private void Draw(byte[] pixels, Spray spray, Random random)
    {
        Vector2I corner = new((int)spray % 4 * side, (int)spray / 4 * side);
        float Any(float from, float to)
            => from + (random.NextSingle() * (to - from));

        void Leaf(Vector2 at, float turn, float length, float width, float light, float warmth, float petal = 0)
            => Stamp(pixels, corner, at, turn, length, width, light, warmth, petal);

        void Blade(Vector2 foot, float lean, float length, float width, float light, float warmth)
        {
            Vector2 before = foot;
            int steps = 26;

            for (int step = 1; step <= steps; step++)
            {
                float share = step / (float)steps;
                Vector2 next = foot + new Vector2(lean * share * share * length, -length * share * (1 - (0.24f * MathF.Abs(lean) * share)));
                Stroke(pixels, corner, before, next, width * (1.05f - share), light + (0.42f * share) - 0.24f, warmth + (0.3f * share));
                before = next;
            }
        }

        switch (spray)
        {
            case Spray.Bunch or Spray.Bough or Spray.Wisp or Spray.Small:
                int count = spray switch { Spray.Wisp => 46, Spray.Small => 120, _ => 124 };
                float size = spray switch { Spray.Small => 0.11f, Spray.Wisp => 0.145f, _ => 0.16f };

                for (int index = 0; index < count; index++)
                {
                    // From behind to the front, which is lighter.
                    float share = index / (float)count;
                    float reach = MathF.Sqrt(random.NextSingle()) * (0.4f - (0.13f * share));
                    float turn = random.NextSingle() * MathF.Tau;
                    Vector2 at = new(0.5f + (MathF.Cos(turn) * reach), 0.5f + (MathF.Sin(turn) * reach));
                    Leaf(at, turn + Any(-0.9f, 0.9f), size * Any(0.75f, 1.15f), 0.5f, -0.5f + (0.8f * share) + ((0.5f - at.Y) * 0.5f) + Any(-0.12f, 0.12f), Any(-0.8f, 0.8f));
                }

                break;

            case Spray.Willow or Spray.Trail:
                for (int twig = 0; twig < (spray == Spray.Willow ? 13 : 7); twig++)
                {
                    float x = Any(0.14f, 0.86f);
                    float bend = Any(-0.12f, 0.12f);
                    float length = Any(0.62f, 0.95f);
                    float tone = Any(-0.4f, 0.22f);
                    Vector2 before = new(x, 0.02f);

                    for (int step = 1; step <= 24; step++)
                    {
                        float share = step / 24f;
                        Vector2 next = new(x + (bend * share * share), 0.02f + (length * share));
                        Stroke(pixels, corner, before, next, 0.006f, tone - 0.3f, 0.3f);
                        Leaf(next + new Vector2(Any(-0.012f, 0.012f), 0), (MathF.PI * 0.5f) + ((step % 2 == 0 ? 1 : -1) * Any(0.25f, 0.6f)), Any(0.08f, 0.12f), 0.24f, tone + Any(-0.12f, 0.2f), Any(-0.5f, 0.7f));
                        before = next;
                    }
                }

                break;

            case Spray.Hedge or Spray.Ivy:
                for (int index = 0; index < 190; index++)
                {
                    float share = index / 190f;
                    Leaf(new Vector2(Any(0.07f, 0.93f), Any(0.07f, 0.93f)), Any(0, MathF.Tau), Any(0.09f, 0.14f), spray == Spray.Ivy ? 0.85f : 0.55f, -0.55f + (0.8f * share) + Any(-0.12f, 0.12f), Any(-0.8f, 0.8f));
                }

                break;

            case Spray.Tuft or Spray.Seeds or Spray.Weed or Spray.Flowers:
                int blades = spray switch { Spray.Tuft => 34, Spray.Seeds => 22, _ => 18 };

                for (int blade = 0; blade < blades; blade++)
                {
                    float x = 0.5f + (Any(-1, 1) * 0.26f);
                    float length = Any(0.42f, 0.86f) * (1 - (MathF.Abs(x - 0.5f) * 0.9f));
                    float lean = ((x - 0.5f) * 1.7f) + Any(-0.4f, 0.4f);
                    Blade(new Vector2(x, 0.985f), lean, length, spray == Spray.Weed ? 0.017f : 0.013f, Any(-0.3f, 0.2f), Any(-0.5f, 0.6f));
                    Vector2 tip = new(x + (lean * length), 0.985f - (length * (1 - (0.24f * MathF.Abs(lean)))));

                    if (spray == Spray.Seeds && blade % 2 == 0)
                    {
                        Leaf(tip, (MathF.PI * -0.5f) + (lean * 0.7f), 0.16f, 0.2f, 0.3f, 0.9f, 0.35f);
                    }

                    if (spray == Spray.Weed)
                    {
                        for (int leaf = 1; leaf < 6; leaf++)
                        {
                            float share = leaf / 6f;
                            Leaf(new Vector2(x + (lean * share * share * length), 0.985f - (length * share)), (leaf % 2 == 0 ? 0.3f : 2.8f) - 0.5f, 0.13f, 0.42f, Any(-0.2f, 0.3f), Any(-0.5f, 0.7f));
                        }
                    }

                    if (spray == Spray.Flowers && blade % 3 != 0)
                    {
                        for (int petal = 0; petal < 6; petal++)
                        {
                            float turn = petal * MathF.Tau / 6;
                            Leaf(tip + (new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * 0.026f), turn, 0.056f, 0.6f, 0.2f + (0.2f * MathF.Sin(turn)), 0, 1);
                        }
                    }
                }

                break;

            case Spray.Reed:
                for (int blade = 0; blade < 21; blade++)
                {
                    float x = Any(0.2f, 0.8f);
                    float length = Any(0.6f, 0.95f);
                    float lean = ((x - 0.5f) * 0.5f) + Any(-0.14f, 0.14f);
                    Blade(new Vector2(x, 0.995f), lean, length, 0.012f, Any(-0.4f, 0.12f), Any(-0.4f, 0.8f));

                    if (blade % 4 == 0)
                    {
                        Vector2 tip = new(x + (lean * length), 0.995f - (length * (1 - (0.24f * MathF.Abs(lean)))));
                        Leaf(tip + new Vector2(0, 0.05f), (MathF.PI * 0.5f) - (lean * 0.6f), 0.13f, 0.26f, -0.1f, 1, 0.7f);
                    }
                }

                break;

            case Spray.Waterweed:
                for (int stem = 0; stem < 9; stem++)
                {
                    float x = Any(0.24f, 0.76f);
                    float length = Any(0.5f, 0.92f);
                    float tone = Any(-0.3f, 0.2f);

                    for (int step = 0; step < 20; step++)
                    {
                        float share = step / 20f;
                        Vector2 at = new(x + (0.07f * MathF.Sin((share * 7) + stem)), 0.98f - (length * share));
                        Leaf(at, (step % 2 == 0 ? 0.5f : 2.6f) + MathF.PI, 0.13f * (1.1f - share), 0.3f, tone + (0.3f * share), Any(-0.6f, 0.4f));
                    }
                }

                break;

            case Spray.Litter:
                for (int index = 0; index < 13; index++)
                {
                    Leaf(new Vector2(Any(0.16f, 0.84f), Any(0.16f, 0.84f)), Any(0, MathF.Tau), Any(0.17f, 0.26f), 0.5f, Any(-0.2f, 0.4f), Any(-1, 1));
                }

                break;

            default:
                for (int index = 0; index < 30; index++)
                {
                    float share = index / 30f;
                    float turn = Any(-2.7f, -0.44f);
                    float reach = 0.34f * (1 - (0.75f * share));
                    Leaf(new Vector2(0.5f + (MathF.Cos(turn) * reach), 0.84f + (MathF.Sin(turn) * reach * 1.1f)), turn, 0.36f - (0.1f * share), 0.72f, -0.45f + (0.8f * share) + Any(-0.1f, 0.1f), Any(-0.8f, 0.4f));
                }

                break;
        }
    }

    // A leaf from its stalk to its point, folded along its middle. A width of one makes it as wide as long.
    private void Stamp(byte[] pixels, Vector2I corner, Vector2 at, float turn, float length, float width, float light, float warmth, float petal)
    {
        float reach = length * 0.5f * side;
        Vector2 middle = at * side;

        for (int row = Math.Max((int)(middle.Y - reach) - 1, margin); row <= Math.Min((int)(middle.Y + reach) + 1, side - 1 - margin); row++)
        {
            for (int column = Math.Max((int)(middle.X - reach) - 1, margin); column <= Math.Min((int)(middle.X + reach) + 1, side - 1 - margin); column++)
            {
                Vector2 local = (new Vector2(column + 0.5f, row + 0.5f) - middle).Rotated(-turn) / side;
                float share = (local.X / length) + 0.5f;

                if (share is <= 0 or >= 1)
                {
                    continue;
                }

                float half = width * 0.5f * length * MathF.Sin(MathF.PI * MathF.Pow(share, 0.8f));
                float cover = Math.Clamp(((half - MathF.Abs(local.Y)) * side) + 0.5f, 0, 1);
                float fold = local.Y < 0 ? 0.13f : -0.13f;
                float vein = MathF.Exp(-MathF.Pow(local.Y / (0.05f * length), 2)) * 0.2f;
                Lay(pixels, corner, row, column, cover, light + fold - vein + (0.24f * (share - 0.5f)), warmth, petal);
            }
        }
    }

    private void Stroke(byte[] pixels, Vector2I corner, Vector2 from, Vector2 to, float width, float light, float warmth)
    {
        Vector2 start = from * side;
        Vector2 way = (to * side) - start;
        float half = MathF.Max(width * 0.5f * side, 0.6f);

        for (int row = Math.Max((int)(MathF.Min(start.Y, start.Y + way.Y) - half) - 1, margin); row <= Math.Min((int)(MathF.Max(start.Y, start.Y + way.Y) + half) + 1, side - 1); row++)
        {
            for (int column = Math.Max((int)(MathF.Min(start.X, start.X + way.X) - half) - 1, margin); column <= Math.Min((int)(MathF.Max(start.X, start.X + way.X) + half) + 1, side - 1 - margin); column++)
            {
                Vector2 off = new Vector2(column + 0.5f, row + 0.5f) - start;
                float share = Math.Clamp(off.Dot(way) / MathF.Max(way.LengthSquared(), 0.0001f), 0, 1);
                float distance = off.DistanceTo(way * share);
                Lay(pixels, corner, row, column, Math.Clamp(half - distance + 0.5f, 0, 1), light + (0.12f * (off - (way * share)).X / half), warmth, 0);
            }
        }
    }

    private void Lay(byte[] pixels, Vector2I corner, int row, int column, float cover, float light, float warmth, float petal)
    {
        if (cover <= 0)
        {
            return;
        }

        int at = (((corner.Y + row) * Size) + corner.X + column) * 4;
        pixels[at] = Blend(pixels[at], 0.5f + (light * 0.5f), cover);
        pixels[at + 1] = Blend(pixels[at + 1], 0.5f + (warmth * 0.5f), cover);
        pixels[at + 2] = Blend(pixels[at + 2], petal, cover);
        pixels[at + 3] = Math.Max(pixels[at + 3], (byte)MathF.Round(cover * 255));
    }

    private byte Blend(byte below, float above, float cover)
        => (byte)MathF.Round(Mathf.Lerp(below, Math.Clamp(above, 0, 1) * 255, cover));
}
