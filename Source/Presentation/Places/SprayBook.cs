namespace Markwardt.LingeringSky;

/// <summary>
/// Paints the leaves, blades and flowers that foliage is made of, all in one picture. Its red says how light a place is, its green how
/// warm, its blue whether it is a leaf (none), wood (half), a seed head or a petal (all), and its alpha where there is anything. The
/// green of a petal says its color instead: violet, rose, white, yellow and at last the red of a berry.
/// </summary>
internal sealed class SprayBook
{
    private readonly int side = 256;
    private readonly int margin = 5;

    /// <summary>How many pixels wide and tall the picture is.</summary>
    public Vector2I Size => Spray.Grid * side;

    /// <summary>Paints the picture.</summary>
    /// <returns>Its pixels, row by row, four bytes each.</returns>
    public byte[] Paint()
    {
        byte[] pixels = new byte[Size.X * Size.Y * 4];

        for (int at = 0; at < pixels.Length; at += 4)
        {
            (pixels[at], pixels[at + 1], pixels[at + 2]) = (96, 128, 0);
        }

        Parallel.ForEach(Enum.GetValues<Spray>(), Workshop.Spread, spray => Draw(pixels, spray, new Random((int)spray + 40)));
        return pixels;
    }

    private void Draw(byte[] pixels, Spray spray, Random random)
    {
        Vector2I corner = (Vector2I)(spray.Corner * Size);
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
                        Leaf(tip, (MathF.PI * -0.5f) + (lean * 0.7f), 0.16f, 0.2f, 0.3f, 0.9f, 0.68f);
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

            case Spray.Mass or Spray.Pelt or Spray.Bark:
                Thicken(pixels, corner, spray, random);
                break;

            case Spray.Needle:
                // Twigs stand off the stem in pairs, longest a little below its root, with needles along both of their sides.
                for (int pair = 0; pair < 17; pair++)
                {
                    float share = pair / 16f;
                    float root = 0.03f + (share * 0.8f);
                    float reach = 0.42f * MathF.Pow(1 - share, 0.7f) * Math.Clamp(0.5f + (share * 3), 0, 1);

                    foreach (int aside in new[] { -1, 1 })
                    {
                        Vector2 from = new(0.5f, root);
                        Vector2 way = new Vector2(aside, 0.62f + (0.4f * share)).Normalized() * (reach + 0.06f);
                        float tone = Any(-0.4f, 0.05f);

                        for (int needle = 0; needle < 26; needle++)
                        {
                            Vector2 at = from + (way * (needle / 25f));
                            Vector2 off = (way.Normalized().Rotated((needle % 2 == 0 ? 1 : -1) * Any(0.25f, 0.6f)) + new Vector2(0, 0.3f)) * Any(0.05f, 0.085f);
                            Stroke(pixels, corner, at, at + off, 0.012f, tone + (0.35f * needle / 25f) + Any(-0.12f, 0.2f), Any(-0.5f, 0.4f));
                        }
                    }
                }

                Stroke(pixels, corner, new Vector2(0.5f, 0.02f), new Vector2(0.5f, 0.86f), 0.014f, -0.5f, 0.6f);
                break;

            case Spray.Veil:
                // The card is hung up about twice as tall as it is wide, so the leaves are painted that much shorter than they are.
                for (int twig = 0; twig < 24; twig++)
                {
                    float x = 0.07f + (0.86f * ((twig * 0.382f) % 1));
                    float bend = Any(-0.06f, 0.06f);
                    float length = MathF.Min(0.52f + (0.32f * MathF.Abs(MathF.Sin((x * 9) + 0.6f))) + Any(-0.14f, 0.16f), 0.96f);
                    float tone = -0.46f + (0.6f * twig / 24) + Any(-0.12f, 0.12f);
                    int steps = (int)(length * 46);

                    for (int step = 0; step < steps; step++)
                    {
                        float share = step / (float)steps;
                        Vector2 at = new(x + (bend * share * share) + (0.012f * MathF.Sin((share * 11) + twig)), 0.012f + (length * share));
                        int aside = step % 2 == 0 ? 1 : -1;
                        Leaf(at + new Vector2(aside * 0.017f, 0), (MathF.PI * 0.5f) - (aside * Any(0.35f, 0.85f)), Any(0.06f, 0.082f) * (1.1f - (0.3f * share)), 0.4f, tone + (aside * 0.1f) + Any(-0.1f, 0.14f) + (0.14f * share), Any(-0.6f, 0.5f));
                    }
                }

                break;

            case Spray.Turf:
                for (int blade = 0; blade < 120; blade++)
                {
                    // The blades come out of the ground at many heights, or their feet would stand in a line.
                    float share = blade / 120f;
                    float x = Any(0.07f, 0.93f);
                    float rim = 1 - MathF.Pow(MathF.Abs((x * 2) - 1), 3);
                    float foot = 0.76f + (0.225f * share) - (0.1f * (1 - rim)) + Any(-0.05f, 0);
                    Blade(new Vector2(x, foot), Any(-0.5f, 0.5f), Any(0.34f, 0.8f) * (0.5f + (0.5f * rim)) * (0.95f - (0.25f * share)), 0.02f, 0.12f + (0.12f * share) + Any(-0.12f, 0.12f), Any(-0.6f, 0.5f));
                }

                break;

            case Spray.Meadow or Spray.Plume:
                for (int blade = 0; blade < (spray == Spray.Meadow ? 46 : 26); blade++)
                {
                    float x = 0.5f + (Any(-1, 1) * 0.3f);
                    float length = Any(0.4f, 0.93f);
                    float lean = ((x - 0.5f) * 1.5f) + Any(-0.45f, 0.45f);
                    Blade(new Vector2(x, 0.985f - Any(0, 0.12f)), lean, length, 0.017f, Any(-0.26f, 0.2f), Any(-0.4f, 0.6f));

                    if (spray == Spray.Plume && blade % 2 == 0)
                    {
                        // A plume is a stalk with fine hairs that all sweep to its end.
                        for (int hair = 0; hair < 26; hair++)
                        {
                            float share = 0.6f + (0.4f * hair / 26);
                            Vector2 at = new(x + (lean * share * share * length), 0.985f - (length * share * (1 - (0.24f * MathF.Abs(lean) * share))));
                            Stroke(pixels, corner, at, at + new Vector2((lean * 0.06f) + Any(-0.035f, 0.035f), -0.05f), 0.007f, Any(0, 0.6f), 0.5f, 0.68f);
                        }
                    }
                }

                break;

            case Spray.Blades:
                for (int blade = 0; blade < 17; blade++)
                {
                    float x = 0.5f + (Any(-1, 1) * 0.17f);
                    float turn = (MathF.PI * -0.5f) + ((x - 0.5f) * 3.6f) + Any(-0.22f, 0.22f);
                    float length = Any(0.5f, 0.88f);
                    Leaf(new Vector2(x, 0.985f) + (new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * length * 0.47f), turn, length, 0.13f, -0.35f + (0.6f * blade / 17) + Any(-0.1f, 0.1f), Any(-0.7f, 0.4f));
                }

                break;

            case Spray.Clover or Spray.Daisy or Spray.Bell:
                for (int leaf = 0; leaf < 64; leaf++)
                {
                    float share = leaf / 64f;
                    Vector2 at = new(0.5f + (Any(-1, 1) * 0.36f), Any(0.66f, 0.93f) - (spray == Spray.Clover ? 0.1f * (1 - share) : -0.02f));

                    for (int lobe = 0; lobe < 3; lobe++)
                    {
                        float turn = Any(-0.3f, 0.3f) + (lobe * MathF.Tau / 3) - (MathF.PI * 0.5f);
                        Leaf(at + (new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * 0.026f), turn, 0.062f, 0.8f, -0.45f + (0.65f * share) + Any(-0.08f, 0.08f), Any(-0.8f, 0.2f));
                    }
                }

                for (int stem = 0; stem < (spray == Spray.Bell ? 6 : 8); stem++)
                {
                    float x = 0.5f + (((stem + 0.5f) / (spray == Spray.Bell ? 6 : 8)) - 0.5f) * 0.66f;
                    float lean = ((x - 0.5f) * 0.9f) + Any(-0.12f, 0.12f);
                    float length = Any(0.42f, 0.84f) * (spray == Spray.Clover ? 0.72f : 1);
                    Blade(new Vector2(x, 0.97f), lean, length, 0.011f, -0.1f, 0);
                    Vector2 tip = new(x + (lean * length), 0.97f - (length * (1 - (0.24f * MathF.Abs(lean)))));
                    Bloom(tip, lean);
                }

                void Bloom(Vector2 tip, float lean)
                {
                    for (int petal = 0; petal < (spray == Spray.Clover ? 22 : spray == Spray.Daisy ? 13 : 5); petal++)
                    {
                        if (spray == Spray.Bell)
                        {
                            Vector2 at = tip + new Vector2(((petal % 2 * 2) - 1) * 0.036f, 0.035f + (petal * 0.062f)) - new Vector2(lean * petal * 0.05f, 0);
                            Leaf(at, (MathF.PI * 0.5f) + (((petal % 2 * 2) - 1) * -0.35f), 0.085f, 0.72f, 0.18f - (petal * 0.03f), -0.94f + Any(0, 0.14f), 1);
                            continue;
                        }

                        float turn = petal * MathF.Tau / (spray == Spray.Clover ? 8.4f : 13);
                        float reach = spray == Spray.Clover ? 0.034f * (1 - (petal / 26f)) : 0.036f;
                        Vector2 way = new(MathF.Cos(turn), MathF.Sin(turn) * (spray == Spray.Clover ? 1 : 0.72f));
                        Leaf(tip + (way * reach), way.Angle(), spray == Spray.Clover ? 0.042f : 0.062f, 0.46f, 0.12f - (0.24f * way.Y) + Any(-0.06f, 0.06f), spray == Spray.Clover ? Any(-0.46f, -0.24f) : 0, 1);
                    }

                    if (spray == Spray.Daisy)
                    {
                        Leaf(tip, 0, 0.044f, 1.1f, 0.1f, 0.5f, 1);
                    }
                }

                break;

            case Spray.Heather:
                for (int spike = 0; spike < 26; spike++)
                {
                    float x = 0.5f + (Any(-1, 1) * 0.3f);
                    float lean = ((x - 0.5f) * 1.2f) + Any(-0.2f, 0.2f);
                    float length = Any(0.4f, 0.86f);

                    for (int step = 0; step < 24; step++)
                    {
                        float share = step / 24f;
                        Vector2 at = new(x + (lean * share * share * length) + Any(-0.014f, 0.014f), 0.975f - (length * share));
                        bool isBloom = share > 0.36f + Any(-0.06f, 0.06f);
                        Leaf(at, (MathF.PI * -0.5f) + ((step % 2 == 0 ? 1 : -1) * Any(0.5f, 0.9f)), isBloom ? 0.044f : 0.05f, isBloom ? 0.62f : 0.3f, -0.3f + (0.55f * share) + Any(-0.12f, 0.12f), isBloom ? Any(-0.66f, -0.44f) : Any(-0.6f, 0.2f), isBloom ? 1 : 0);
                    }
                }

                break;

            case Spray.Fern:
                for (int pair = 0; pair < 15; pair++)
                {
                    float share = pair / 14f;
                    Vector2 root = new(0.5f + (0.05f * MathF.Sin(share * 2)), 0.9f - (share * 0.86f));
                    float reach = 0.4f * MathF.Pow(1 - share, 0.75f) * Math.Clamp(0.42f + (share * 3.4f), 0, 1);

                    foreach (int aside in new[] { -1, 1 })
                    {
                        Vector2 way = new Vector2(aside, -0.42f).Normalized();
                        int leaflets = 2 + (int)(reach * 24);

                        for (int leaflet = 0; leaflet < leaflets; leaflet++)
                        {
                            float along = (leaflet + 0.5f) / leaflets;
                            float small = 0.05f * (1.15f - (0.75f * along));

                            foreach (int edge in new[] { -1, 1 })
                            {
                                Leaf(root + (way * reach * along) + (way.Rotated(edge * 1.1f) * small * 0.35f), way.Angle() + (edge * 0.85f), small, 0.46f, -0.24f + (0.3f * along) + (0.16f * share) + (edge * aside * 0.09f), -0.3f + Any(-0.2f, 0.3f));
                            }
                        }
                    }
                }

                Stroke(pixels, corner, new Vector2(0.5f, 0.985f), new Vector2(0.525f, 0.4f), 0.013f, 0.1f, 0.5f);
                break;

            case Spray.Bramble:
                for (int cane = 0; cane < 7; cane++)
                {
                    float x = Any(0.3f, 0.7f);
                    float aim = cane % 2 == 0 ? 1 : -1;
                    float high = Any(0.5f, 0.8f);
                    float reach = Any(0.2f, 0.5f);

                    Vector2 At(float share)
                        => new(Math.Clamp(x + (aim * reach * share), 0.05f, 0.95f), 0.97f - (high * MathF.Sin(MathF.Min(share * 2.3f, 2.5f))));

                    for (int step = 0; step < 20; step++)
                    {
                        Stroke(pixels, corner, At(step / 20f), At((step + 1) / 20f), 0.013f, -0.2f, 0.7f, 0.5f);
                    }

                    for (int leaf = 1; leaf < 13; leaf++)
                    {
                        float turn = Any(0, MathF.Tau);

                        for (int lobe = 0; lobe < 3; lobe++)
                        {
                            float way = turn + ((lobe - 1) * 0.95f);
                            Leaf(At(leaf / 12f) + (new Vector2(MathF.Cos(way), MathF.Sin(way)) * 0.045f), way, 0.1f, 0.62f, -0.3f + (0.5f * cane / 7) + Any(-0.12f, 0.16f), Any(-0.7f, 0.7f));
                        }

                        for (int berry = 0; berry < (leaf % 3 == 1 ? 6 : 0); berry++)
                        {
                            Leaf(At(leaf / 12f) + new Vector2(Any(-0.03f, 0.03f), 0.03f + Any(-0.02f, 0.03f)), 0.8f, 0.032f, 1.1f, Any(-0.2f, 0.3f), berry % 3 == 0 ? 1 : 0.92f, 1);
                        }
                    }
                }

                break;

            case Spray.Blossom:
                for (int index = 0; index < 108; index++)
                {
                    float share = index / 108f;
                    float reach = MathF.Sqrt(random.NextSingle()) * (0.41f - (0.1f * share));
                    float turn = random.NextSingle() * MathF.Tau;
                    Leaf(new Vector2(0.5f + (MathF.Cos(turn) * reach), 0.5f + (MathF.Sin(turn) * reach)), turn + Any(-0.9f, 0.9f), Any(0.09f, 0.13f), 0.52f, -0.5f + (0.75f * share) + Any(-0.1f, 0.1f), Any(-0.8f, 0.5f));
                }

                for (int flower = 0; flower < 19; flower++)
                {
                    float reach = MathF.Sqrt((flower + 0.5f) / 19) * 0.4f;
                    Vector2 middle = new Vector2(0.5f, 0.5f) + (new Vector2(MathF.Cos(flower * 2.4f), MathF.Sin(flower * 2.4f)) * reach);
                    float hue = Any(-0.46f, -0.2f);

                    for (int petal = 0; petal < 5; petal++)
                    {
                        float turn = (petal * MathF.Tau / 5) + flower;
                        Leaf(middle + (new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * 0.025f), turn, 0.055f, 0.85f, 0.24f - (0.25f * MathF.Sin(turn)), hue, 1);
                    }

                    Leaf(middle, 0, 0.02f, 1, 0.1f, 0.5f, 1);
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

    // Fills all of a place, up to its edges, with leaves, needles or bark.
    private void Thicken(byte[] pixels, Vector2I corner, Spray spray, Random random)
    {
        Grain grain = new();

        for (int row = 0; row < side; row++)
        {
            for (int column = 0; column < side; column++)
            {
                float crack = spray == Spray.Bark ? MathF.Abs(grain.At(column * 0.085f, (row * 0.012f) + 3)) : 0;
                Lay(pixels, corner, row, column, 1, spray == Spray.Bark ? Math.Clamp((crack * 1.5f) - 0.5f + (0.3f * grain.At(column * 0.21f, row * 0.05f)), -0.8f, 0.5f) : -0.62f, 0, spray == Spray.Bark ? 0.5f : 0);
            }
        }

        int count = spray switch { Spray.Mass => 620, Spray.Pelt => 210, _ => 0 };

        for (int index = 0; index < count; index++)
        {
            float share = index / (float)count;
            Vector2 at = new(random.NextSingle(), random.NextSingle());
            float light = -0.62f + (0.82f * share) + ((random.NextSingle() - 0.5f) * 0.22f);
            float warmth = (random.NextSingle() - 0.5f) * 1.6f;

            if (spray == Spray.Mass)
            {
                Stamp(pixels, corner, at, random.NextSingle() * MathF.Tau, 0.1f + (random.NextSingle() * 0.05f), 0.52f, light, warmth, 0, 0);
                continue;
            }

            // Needles fan out and down from the end of each twig.
            for (int needle = 0; needle < 15; needle++)
            {
                float turn = (MathF.PI * 0.5f) + ((needle - 7) * 0.17f);
                Stroke(pixels, corner, at, at + (new Vector2(MathF.Cos(turn), MathF.Sin(turn)) * (0.09f + (random.NextSingle() * 0.03f))), 0.011f, light + (needle % 2 * 0.12f), warmth * 0.6f, 0, 0);
            }
        }
    }

    // A leaf from its stalk to its point, folded along its middle. A width of one makes it as wide as long.
    private void Stamp(byte[] pixels, Vector2I corner, Vector2 at, float turn, float length, float width, float light, float warmth, float petal, int? rim = null)
    {
        int margin = rim ?? this.margin;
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

    private void Stroke(byte[] pixels, Vector2I corner, Vector2 from, Vector2 to, float width, float light, float warmth, float petal = 0, int? rim = null)
    {
        int margin = rim ?? this.margin;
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
                Lay(pixels, corner, row, column, Math.Clamp(half - distance + 0.5f, 0, 1), light + (0.12f * (off - (way * share)).X / half), warmth, petal);
            }
        }
    }

    private void Lay(byte[] pixels, Vector2I corner, int row, int column, float cover, float light, float warmth, float petal)
    {
        if (cover <= 0)
        {
            return;
        }

        int at = (((corner.Y + row) * Spray.Grid.X * side) + corner.X + column) * 4;
        pixels[at] = Blend(pixels[at], 0.5f + (light * 0.5f), cover);
        pixels[at + 1] = Blend(pixels[at + 1], 0.5f + (warmth * 0.5f), cover);
        pixels[at + 2] = Blend(pixels[at + 2], petal, cover);
        pixels[at + 3] = Math.Max(pixels[at + 3], (byte)MathF.Round(cover * 255));
    }

    private byte Blend(byte below, float above, float cover)
        => (byte)MathF.Round(Mathf.Lerp(below, Math.Clamp(above, 0, 1) * 255, cover));
}
