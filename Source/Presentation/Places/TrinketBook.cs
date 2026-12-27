namespace Markwardt.LingeringSky;

/// <summary>Knows how everything is made that hangs on the walls of a home or is set into them. It works in the frame of the wall, with X to the right, Y up and Z out of it.</summary>
/// <param name="gardener">Lets things climb.</param>
internal sealed class TrinketBook(Gardener gardener)
{
    private readonly PlaceColors colors = new();
    private readonly Glazier glazier = new();
    private readonly Whittler whittler = new();
    private readonly ShowBook shows = new();
    private readonly Vector3 outward = Vector3.Back;

    // What hangs before old stone and dark boards is made of pale wood, or nobody would see it.
    private readonly Color fresh = new(0.82f, 0.68f, 0.47f);

    /// <summary>Makes something.</summary>
    /// <param name="site">The frame of the wall, with its origin in the middle of the thing.</param>
    /// <param name="trinket">What it is.</param>
    /// <param name="style">What the wall is like.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Build(Site site, Trinket trinket, HouseStyle style, Random random)
    {
        float size = trinket.Size;
        int variant = trinket.Variant;
        Brush wood = whittler.Wood(random, fresh);
        Brush iron = whittler.Paint(colors.Iron);
        Site scaled = site.In(new Transform3D(Basis.FromScale(Vector3.One * size), Vector3.Zero));

        switch (trinket.Kind)
        {
            case TrinketKind.Brooms:
                Peg(scaled, 1.2f, 0.72f, wood);

                for (int broom = 0; broom < 5; broom++)
                {
                    float x = (broom - 2) * 0.24f;
                    float worn = 0.18f + (broom * 0.055f);
                    scaled.Main.Rod(whittler.Wood(random), [new(x, 0.76f, 0.07f), new(x, -0.3f, 0.06f)], _ => 0.017f, 5);
                    scaled.Main.Turned(new Brush(Coating.Thatch, new Color(0.8f, 0.66f, 0.4f).Darkened((4 - broom) * 0.09f)), new Vector3(x, -0.36f - worn, 0.075f), [new(0.105f - ((4 - broom) * 0.01f), 0), new(0.09f, worn * 0.6f), new(0.03f, worn + 0.08f)], 7);
                    scaled.Fine.Turned(whittler.Paint(whittler.Dyes[broom]), new Vector3(x, -0.36f, 0.075f), [new(0.05f, 0), new(0.045f, 0.03f)], 7);
                }

                break;

            case TrinketKind.Tools:
                Tools(scaled, variant, wood, random);
                break;

            case TrinketKind.KeyHooks or TrinketKind.KeyBoard:
                scaled.Main.Slab(new Brush(Coating.Boards, trinket.Kind == TrinketKind.KeyBoard ? new Color(0.36f, 0.5f, 0.5f) : colors.Walk.Darkened(0.1f)), new Vector3(0, 0, 0.012f), new Vector3(0.48f, 0.3f, 0.018f), 0.012f, hidden: Hidden.Back);

                for (int key = 0; key < (trinket.Kind == TrinketKind.KeyBoard ? 6 : 14); key++)
                {
                    int columns = trinket.Kind == TrinketKind.KeyBoard ? 3 : 7;
                    Vector3 hook = new((((key % columns) + 0.5f) / columns * 0.86f) - 0.43f, 0.2f - (key / columns * 0.28f), 0.045f);
                    Color metal = key % 3 == 0 ? colors.Brass : key % 3 == 1 ? new Color(0.5f, 0.5f, 0.52f) : new Color(0.56f, 0.4f, 0.32f);
                    scaled.Fine.Turned(whittler.Paint(metal), hook - new Vector3(0, 0.03f, 0), [new(0.018f, -0.006f), new(0.032f, -0.006f), new(0.032f, 0.006f), new(0.018f, 0.006f)], 7, new Basis(Vector3.Right, MathF.PI * 0.5f));
                    scaled.Main.Slab(whittler.Paint(metal), hook - new Vector3(0, 0.1f, 0), new Vector3(0.008f, 0.05f, 0.006f), 0);
                    scaled.Main.Slab(whittler.Paint(metal), hook - new Vector3(-0.018f, 0.135f, 0), new Vector3(0.016f, 0.014f, 0.006f), 0);
                }

                break;

            case TrinketKind.Notes:
                // Those on a shutter hang a little further out.
                for (int note = 0; note < (variant == 1 ? 4 : 7); note++)
                {
                    int columns = variant == 1 ? 2 : 3;
                    Pinned(scaled, new Vector3(((note % columns) - ((columns - 1) * 0.5f)) * 0.25f + (random.NextSingle() * 0.08f), 0.24f - (note / columns * 0.24f) + (random.NextSingle() * 0.05f), variant == 1 ? 0.17f : 0), 0.105f + (random.NextSingle() * 0.03f), 12, note % 3 == 0 ? new Color(0.95f, 0.86f, 0.56f) : new Color(0.95f, 0.9f, 0.78f), random);
                }

                break;

            case TrinketKind.Oars:
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 grip = new(side * -0.95f, -0.12f, side > 0 ? 0.06f : 0.1f);
                    Vector3 blade = new(side * 0.95f, 0.16f, side > 0 ? 0.06f : 0.1f);
                    scaled.Main.Rod(wood.Varied(random), [grip, grip.Lerp(blade, 0.72f)], _ => 0.024f, 6);
                    scaled.Main.Beam(whittler.Paint(variant == 0 ? new Color(0.85f, 0.82f, 0.72f) : whittler.Dyes[variant % 7]), grip.Lerp(blade, 0.7f), blade, 0.13f, 0.025f, outward, 4, 0.01f);
                    scaled.Fine.Beam(whittler.Paint(new Color(0.72f, 0.34f, 0.28f)), grip.Lerp(blade, 0.86f), grip.Lerp(blade, 0.92f), 0.135f, 0.032f, outward, 0, 0);
                }

                break;

            case TrinketKind.HandBell:
                scaled.Main.Rod(iron, [new(0, 0.3f, 0), new(0, 0.32f, 0.14f), new(0, 0.24f, 0.24f)], _ => 0.016f, 5);
                scaled.Main.Rod(iron, [new(0, 0.06f, 0), new(0, 0.28f, 0.16f)], _ => 0.011f, 4);
                whittler.Bell(scaled.In(new Vector3(0, 0.23f, 0.23f)), 0.1f, colors.Brass);
                scaled.Fine.Rod(whittler.Paint(whittler.Rope), [new(0, 0.05f, 0.23f), new(0.01f, -0.28f, 0.22f)], _ => 0.01f, 4);
                break;

            case TrinketKind.LampGlasses:
                Peg(scaled, 1.1f, 0.12f, wood);

                for (int glass = 0; glass < 6; glass++)
                {
                    scaled.Main.Turned(new Brush(Coating.Plain, new Color(0.8f, 0.88f, 0.86f), 0.35f, 0.2f), new Vector3((glass - 2.5f) * 0.18f, -0.14f, 0.11f), [new(0.035f, 0), new(0.062f, 0.07f), new(0.055f, 0.12f), new(0.028f, 0.19f), new(0.026f, 0.26f)], 8);
                }

                break;

            case TrinketKind.Tally:
                scaled.Main.Slab(new Brush(Coating.Boards, colors.Walk.Darkened(0.45f)), new Vector3(0, 0, 0.012f), new Vector3(0.6f, 0.34f, 0.016f), 0.01f, hidden: Hidden.Back);

                for (int mark = 0; mark < 41; mark++)
                {
                    float x = (mark % 10 * 0.108f) - 0.5f + (mark / 5 % 2 * 0.02f);
                    float y = 0.2f - (mark / 10 * 0.145f);
                    float tall = mark == 40 ? 0.016f : 0.048f;
                    float lean = mark % 5 == 4 ? 0.9f : (random.NextSingle() - 0.5f) * 0.2f;
                    scaled.Fine.Plate(whittler.Paint(new Color(0.95f, 0.92f, 0.82f), 0.1f), new Vector3(x - 0.008f + (lean * tall), y + tall, 0.031f), new Vector3(x + 0.008f + (lean * tall), y + tall, 0.031f), new Vector3(x + 0.008f - (lean * tall), y - tall, 0.031f), new Vector3(x - 0.008f - (lean * tall), y - tall, 0.031f), outward);
                }

                break;

            case TrinketKind.Ladder:
                float reach = 1.25f * size;

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Rod(wood, [new(side * 0.2f, -reach, variant == 1 ? 0.62f : 0.08f), new(side * 0.17f, reach, 0.08f)], _ => 0.028f, 6);
                }

                for (float at = -reach + 0.2f; at < reach; at += 0.3f)
                {
                    float forth = variant == 1 ? Mathf.Lerp(0.62f, 0.08f, (at + reach) / (reach * 2)) : 0.08f;
                    site.Main.Rod(wood, [new(-0.19f, at, forth), new(0.19f, at, forth)], _ => 0.018f, 5, false);
                }

                break;

            case TrinketKind.Coils:
                for (int coil = 0; coil < 3; coil++)
                {
                    whittler.Coil(scaled, new Vector3((coil - 1) * 0.4f, (coil % 2 * 0.06f) - 0.03f, 0.06f), 0.19f + (random.NextSingle() * 0.03f), 3, true, coil == variant ? new Color(0.5f, 0.42f, 0.34f) : null);
                    scaled.Main.Rod(iron, [new((coil - 1) * 0.4f, 0.22f, 0), new((coil - 1) * 0.4f, 0.2f, 0.13f)], _ => 0.014f, 4);
                }

                break;

            case TrinketKind.Line:
                foreach (int row in new[] { 0, 1, 2 })
                {
                    float y = 0.1f - (row * 0.09f);
                    site.Main.Rod(whittler.Paint(whittler.Rope, row * 0.05f), [.. Enumerable.Range(0, 9).Select(step => new Vector3(((step / 8f) - 0.5f) * size, y - (0.05f * MathF.Sin(step / 8f * MathF.PI)), 0.1f))], _ => 0.02f, 5);
                }

                foreach (int side in new[] { -1, 0, 1 })
                {
                    site.Main.Slab(wood, new Vector3(side * size * 0.49f, 0, 0.06f), new Vector3(0.035f, 0.16f, 0.06f), 0.012f);
                }

                break;

            case TrinketKind.Horn:
                scaled.Main.Rod(whittler.Paint(colors.Brass, 0.08f), [new(-0.2f, 0.06f, 0.05f), new(-0.02f, 0.1f, 0.06f), new(0.09f, 0.02f, 0.06f), new(0, -0.09f, 0.06f), new(-0.1f, -0.01f, 0.07f), new(-0.02f, 0.06f, 0.09f), new(0.14f, 0.03f, 0.09f), new(0.26f, -0.02f, 0.09f)], share => share < 0.75f ? 0.018f : 0.018f + ((share - 0.75f) * 0.3f), 8);
                scaled.Fine.Rod(whittler.Paint(new Color(0.76f, 0.34f, 0.3f)), [new(-0.14f, 0.05f, 0.06f), new(-0.03f, 0.3f, 0.02f), new(0.2f, 0.02f, 0.08f)], _ => 0.01f, 4);
                break;

            case TrinketKind.ClockFace:
                Dial(scaled, variant);
                break;

            case TrinketKind.Sundial:
                scaled.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.08f), new Vector3(0, 0, 0.02f), new Vector3(0.42f, 0.42f, 0.035f), 0.03f, hidden: Hidden.Back);

                for (int hour = 0; hour < 9; hour++)
                {
                    float turn = (hour - 4) * 0.36f;
                    Vector3 way = new(MathF.Sin(turn), -MathF.Cos(turn), 0);
                    scaled.Main.Beam(whittler.Paint(new Color(0.36f, 0.3f, 0.32f)), new Vector3(0, 0.24f, 0.056f) + (way * 0.3f), new Vector3(0, 0.24f, 0.056f) + (way * (hour % 2 == 0 ? 0.56f : 0.46f)), 0.018f, 0.01f, outward, 0, 0, Hidden.Back);
                }

                scaled.Main.Rod(whittler.Paint(colors.Brass), [new(0, 0.25f, 0.05f), new(0, -0.04f, 0.3f)], _ => 0.013f, 5);
                scaled.Main.Rod(whittler.Paint(colors.Brass), [new(0, -0.12f, 0.05f), new(0, -0.04f, 0.3f)], _ => 0.009f, 4);
                break;

            case TrinketKind.ChalkMarks:
                for (int mark = 0; mark < 11; mark++)
                {
                    float y = -0.45f + (mark * 0.082f) + (random.NextSingle() * 0.03f);
                    float wide = 0.05f + (random.NextSingle() * 0.06f);
                    site.Main.Plate(whittler.Paint(new Color(0.97f, 0.95f, 0.9f), 0.2f), new Vector3(-wide, y + 0.008f, 0.03f), new Vector3(wide, y + 0.014f, 0.03f), new Vector3(wide, y, 0.03f), new Vector3(-wide, y - 0.008f, 0.03f), outward);
                }

                break;

            case TrinketKind.Slate:
                scaled.Main.Slab(wood, new Vector3(0, 0, 0.012f), new Vector3(0.32f, 0.4f, 0.02f), 0.014f, hidden: Hidden.Back);
                glazier.Figure(scaled.In(new Transform3D(Basis.FromScale(new Vector3(0.8f, 1, 1)), Vector3.Zero)), new Vector3(0, 0, 0.036f), 11, 0.35f, Colors.White);
                break;

            case TrinketKind.NetDrape:
                Net(site, size);
                break;

            case TrinketKind.Floats:
                for (int ball = 0; ball < 9; ball++)
                {
                    Vector3 place = new(((ball % 3) - 1) * 0.12f + (random.NextSingle() * 0.04f), 0.28f - (ball / 3 * 0.2f) + (ball % 3 == 1 ? -0.08f : 0), 0.1f);

                    if (variant == 0)
                    {
                        scaled.Main.Turned(whittler.Paint(ball % 4 == 0 ? new Color(0.78f, 0.36f, 0.28f) : new Color(0.82f, 0.68f, 0.48f)), place, [new(0.03f, -0.06f), new(0.075f, -0.05f), new(0.075f, 0.05f), new(0.03f, 0.06f)], 8, new Basis(Vector3.Back, random.NextSingle()));
                    }
                    else
                    {
                        scaled.Main.Lump(new Brush(Coating.Plain, new[] { new Color(0.42f, 0.66f, 0.62f), new Color(0.5f, 0.64f, 0.78f), new Color(0.86f, 0.7f, 0.36f) }[ball % 3], 0.6f, 0.22f), place, Vector3.One * 0.082f, 0, ball, 9);
                    }
                }

                scaled.Main.Rod(whittler.Paint(whittler.Rope), [new(0, 0.42f, 0.02f), new(0, 0.1f, 0.12f), new(0, -0.3f, 0.12f)], _ => 0.012f, 4);
                break;

            case TrinketKind.Pans:
                Pans(site, size, random);
                break;

            case TrinketKind.Hoops:
                Peg(scaled, 1.3f, 0.36f, wood);

                for (int hoop = 0; hoop < 6; hoop++)
                {
                    float round = 0.3f - (hoop % 3 * 0.05f);
                    Vector3 middle = new((((hoop % 3) - 1) * 0.42f) + (hoop / 3 * 0.06f), 0.32f - round, 0.05f + (hoop / 3 * 0.03f));
                    scaled.Main.Rod(whittler.Paint(hoop % 2 == 0 ? colors.Iron : new Color(0.56f, 0.4f, 0.3f)), [.. Enumerable.Range(0, 15).Select(step => step * MathF.Tau / 14).Select(turn => middle + new Vector3(MathF.Sin(turn) * round, MathF.Cos(turn) * round, 0))], _ => 0.014f, 4, false);
                }

                break;

            case TrinketKind.Pages or TrinketKind.Bunches or TrinketKind.Candles or TrinketKind.Wool or TrinketKind.Cloths:
                Hung(site, trinket.Kind, size, variant, random);
                break;

            case TrinketKind.Shells:
                Shells(site, size, random);
                break;

            case TrinketKind.Chime:
                scaled.Main.Rod(new Brush(Coating.Bark, new Color(0.76f, 0.72f, 0.64f)), [new(-0.2f, 0.33f, 0.12f), new(0, 0.36f, 0.14f), new(0.2f, 0.31f, 0.12f)], _ => 0.026f, 6);
                scaled.Fine.Rod(whittler.Paint(whittler.Rope), [new(-0.12f, 0.34f, 0.13f), new(0, 0.46f, 0.02f), new(0.12f, 0.33f, 0.13f)], _ => 0.007f, 4);

                for (int piece = 0; piece < 6; piece++)
                {
                    float x = (piece - 2.5f) * 0.07f;
                    float fall = 0.12f + (random.NextSingle() * 0.2f);
                    scaled.Fine.Rod(whittler.Paint(whittler.Rope), [new(x, 0.33f, 0.13f), new(x, 0.33f - fall, 0.13f)], _ => 0.004f, 3, false);
                    scaled.Main.Rod(new Brush(Coating.Bark, piece % 2 == 0 ? new Color(0.8f, 0.76f, 0.68f) : new Color(0.56f, 0.72f, 0.7f), -0.02f), [new(x, 0.33f - fall, 0.13f), new(x + 0.02f, 0.1f - fall, 0.14f)], _ => 0.017f, 5);
                }

                break;

            case TrinketKind.Rods:
                for (int rod = 0; rod < 4; rod++)
                {
                    float x = (rod - 1.5f) * 0.22f;
                    scaled.Main.Rod(wood.Varied(random, 0.2f), [new(x, -1, 0.16f), new(x + 0.03f, 0.2f, 0.08f), new(x + 0.12f, 1.05f, 0.1f)], share => 0.02f - (share * 0.014f), 5);
                    scaled.Main.Turned(whittler.Paint(colors.Brass), new Vector3(x, -0.62f, 0.17f), [new(0.05f, -0.02f), new(0.05f, 0.02f), new(0, 0.02f)], 7, new Basis(Vector3.Right, MathF.PI * 0.5f));
                    scaled.Fine.Rod(whittler.Paint(new Color(0.9f, 0.88f, 0.8f)), [new(x + 0.12f, 1.05f, 0.1f), new(x + 0.1f, -0.2f, 0.18f)], _ => 0.003f, 3, false);
                }

                scaled.Main.Slab(wood, new Vector3(0, 0.1f, 0.04f), new Vector3(0.5f, 0.035f, 0.05f), 0.012f);
                break;

            case TrinketKind.LanternRow:
                int lanterns = Math.Max((int)(size / 0.42f), 1);

                for (int lantern = 0; lantern < lanterns; lantern++)
                {
                    float x = (((lantern + 0.5f) / lanterns) - 0.5f) * size;
                    site.Main.Rod(iron, [new(x, 0.24f, 0), new(x, 0.26f, 0.14f)], _ => 0.012f, 4);
                    glazier.Lantern(site.In(new Vector3(x, -0.08f, 0.14f)), 0.7f);
                }

                break;

            case TrinketKind.PrizeShelf or TrinketKind.PotShelf:
                Shelf(scaled, trinket.Kind == TrinketKind.PrizeShelf ? -1 : variant, wood, random);
                break;

            case TrinketKind.EggBox:
                scaled.Main.Slab(new Brush(Coating.Boards, new Color(0.62f, 0.66f, 0.5f)), new Vector3(0, -0.02f, 0.13f), new Vector3(0.3f, 0.2f, 0.13f), 0.014f);
                scaled.Main.Slab(new Brush(Coating.Shingles, style.Roof.Tint), new Vector3(0, 0.24f, 0.15f), new Vector3(0.36f, 0.02f, 0.2f), 0.012f, new Basis(Vector3.Right, 0.35f));
                scaled.Main.Slab(whittler.Paint(new Color(0.16f, 0.14f, 0.15f)), new Vector3(0.18f, 0.06f, 0.262f), new Vector3(0.05f, 0.01f, 0.004f), 0);
                glazier.Write(scaled.In(new Vector3(-0.06f, -0.04f, 0.264f)), "EGGS", 0.13f, 0.36f, new Color(0.93f, 0.88f, 0.72f));
                break;

            case TrinketKind.NestBoxes:
                int boxes = Math.Max((int)(size / 0.5f), 1);

                for (int box = 0; box < boxes; box++)
                {
                    Site here = site.In(new Vector3((((box + 0.5f) / boxes) - 0.5f) * size, (box % 2 * 0.1f) - 0.05f, 0.1f));
                    here.Main.Slab(new Brush(Coating.Boards, whittler.Dyes[(box * 2) % 7].Lerp(colors.Walk, 0.55f)), Vector3.Zero, new Vector3(0.1f, 0.14f, 0.1f), 0.012f);
                    here.Main.Slab(wood, new Vector3(0, 0.165f, 0.03f), new Vector3(0.13f, 0.014f, 0.15f), 0.008f, new Basis(Vector3.Right, 0.3f));
                    here.Main.Turned(whittler.Paint(new Color(0.14f, 0.12f, 0.13f)), new Vector3(0, 0.02f, 0.1f), [new(0.03f, 0), new(0, 0.004f)], 8, new Basis(Vector3.Right, MathF.PI * 0.5f));
                    here.Fine.Rod(wood, [new(0, -0.05f, 0.1f), new(0, -0.05f, 0.16f)], _ => 0.008f, 4);
                }

                break;

            case TrinketKind.StripedPole:
                scaled.Main.Rod(iron, [new(0, 0.3f, 0), new(0, 0.3f, 0.14f)], _ => 0.018f, 5);
                scaled.Main.Rod(iron, [new(0, -0.3f, 0), new(0, -0.3f, 0.14f)], _ => 0.018f, 5);
                scaled.Main.Sheet(whittler.Paint(Colors.White), 24, 8, (u, v) => new Vector3(MathF.Sin(u * MathF.Tau) * 0.06f, (v - 0.5f) * 0.66f, 0.14f + (MathF.Cos(u * MathF.Tau) * 0.06f)), outward, null, (u, _) => 0.1f * MathF.Cos(u * MathF.Tau), true, (u, v) => (int)MathF.Floor(((u * 3) + (v * 4)) % 3) switch { 0 => new Color(0.8f, 0.3f, 0.27f), 1 => new Color(0.95f, 0.91f, 0.8f), _ => new Color(0.33f, 0.46f, 0.62f) });

                foreach (int side in new[] { -1, 1 })
                {
                    scaled.Main.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(0, side * 0.36f, 0.14f), Vector3.One * 0.075f, 0, 1, 8);
                }

                break;

            case TrinketKind.Mirror:
                scaled.Main.Turned(whittler.Paint(colors.Brass), new Vector3(0, 0, 0.01f), [new(0.26f, 0), new(0.3f, 0.02f), new(0.26f, 0.04f)], 14, new Basis(Vector3.Right, MathF.PI * 0.5f));
                scaled.Main.Turned(new Brush(Coating.Plain, new Color(0.76f, 0.84f, 0.86f), 0.2f, 0.24f), new Vector3(0, 0, 0.03f), [new(0.27f, 0), new(0, 0.002f)], 14, new Basis(Vector3.Right, MathF.PI * 0.5f));
                break;

            case TrinketKind.Canvas:
                shows.Mere(scaled.In(new Vector3(0, 0, 0.03f)), new Vector2(0.38f, 0.29f), variant, wood);
                break;

            case TrinketKind.Splashes:
                for (int splash = 0; splash < (int)(size * 13); splash++)
                {
                    float high = MathF.Pow(random.NextSingle(), 1.6f);
                    Splash(site, new Vector3((random.NextSingle() - 0.5f) * size, (high * 1) - 0.5f, 0.036f + (splash * 0.0008f)), 0.07f + (random.NextSingle() * 0.17f * (1 - (high * 0.6f))), whittler.Dyes[splash % 7], random);
                }

                break;

            case TrinketKind.Hoist:
                site.Main.Beam(style.Beam, new Vector3(0, 0, -0.1f), new Vector3(0, 0.03f, 1.15f), 0.16f, 0.16f, Vector3.Up, 3, 0.025f);
                site.Main.Beam(style.Beam, new Vector3(0, -0.6f, 0.02f), new Vector3(0, -0.05f, 0.62f), 0.1f, 0.1f, Vector3.Right, 4, 0.02f);
                whittler.Wheel(site, new Vector3(0, -0.12f, 0.98f), 0.12f, 4, wood);
                site.Main.Rod(whittler.Paint(whittler.Rope), [new(0, -0.12f, 1.1f), new(0.01f, -1.2f, 1.1f)], _ => 0.016f, 5);
                site.Main.Rod(iron, [new(0.01f, -1.2f, 1.1f), new(0.01f, -1.32f, 1.14f), new(0.01f, -1.36f, 1.08f), new(0.01f, -1.3f, 1.05f)], _ => 0.016f, 5);
                break;

            case TrinketKind.ShopWindow or TrinketKind.Window or TrinketKind.RoundWindow or TrinketKind.Hatch:
                Window(site, trinket, style, random);
                break;

            case TrinketKind.SecondDoor:
                glazier.Door(site.In(new Vector3(0, -1.08f, -0.02f)), 0, trinket.Y > 2 ? 0.05f : 0.12f, style with { Door = whittler.Dyes[variant % 7].Lerp(colors.Paints[variant % 6], 0.5f) }, new Random(5), false);
                break;

            case TrinketKind.GreatDoors:
                GreatDoors(site.In(new Vector3(0, -1.14f, 0)), size, style, variant, random);
                break;

            case TrinketKind.Trellis:
                foreach (int lean in new[] { -1, 1 })
                {
                    for (int lath = -3; lath <= 3; lath++)
                    {
                        float x = lath * 0.28f;
                        (float low, float top) = lean > 0 ? (MathF.Max(-1, -0.56f - x), MathF.Min(1, 0.56f - x)) : (MathF.Max(-1, x - 0.56f), MathF.Min(1, x + 0.56f));

                        if (top - low > 0.2f)
                        {
                            scaled.Main.Beam(whittler.Paint(new Color(0.84f, 0.82f, 0.7f)), new Vector3(x + (lean * low), low, 0.05f + (lean * 0.01f)), new Vector3(x + (lean * top), top, 0.05f + (lean * 0.01f)), 0.03f, 0.014f, outward, 0, 0, Hidden.Back);
                        }
                    }
                }

                Climb(scaled.In(new Vector3(0, -trinket.Y / size, 0)), new Vector2(1.15f, (trinket.Y / size) + 1.05f), variant, random);
                break;

            case TrinketKind.Vines:
                for (int rope = 0; rope < Math.Max((int)(size / 0.32f), 2); rope++)
                {
                    float x = (((rope + 0.5f) / Math.Max((int)(size / 0.32f), 2)) - 0.5f) * size;
                    site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(x, -trinket.Y, 0.3f), new(x * 0.94f, 1.25f, 0.08f)], _ => 0.017f, 4, false);
                }

                Climb(site.In(new Vector3(0, -trinket.Y, 0.1f)), new Vector2(size, trinket.Y + 1.3f), variant, random);
                break;

            case TrinketKind.Niche:
                scaled.Main.Slab(whittler.Paint(new Color(0.3f, 0.25f, 0.24f), -0.3f), new Vector3(0, 0, 0.01f), new Vector3(0.2f, 0.28f, 0.02f), 0.02f, hidden: Hidden.Back);

                foreach ((float x, float y, float wide, float tall) in new[] { (-0.24f, 0f, 0.05f, 0.3f), (0.24f, 0, 0.05f, 0.3f), (0, 0.32f, 0.3f, 0.055f), (0, -0.32f, 0.32f, 0.05f) })
                {
                    scaled.Main.Slab(new Brush(Coating.Stone, colors.Stone).Varied(random), new Vector3(x, y, 0.05f), new Vector3(wide, tall, y < 0 ? 0.15f : 0.07f), 0.02f, null, 0.008f, random.Next(99), hidden: Hidden.Back);
                }

                glazier.Lantern(scaled.In(new Vector3(0, -0.26f, 0.13f)), 0.95f);
                break;

            case TrinketKind.Traps:
                for (int trap = 0; trap < 3; trap++)
                {
                    Trap(scaled.In(new Transform3D(new Basis(Vector3.Back, (trap - 1) * 0.16f), new Vector3((trap - 1) * 0.3f, 0, 0.14f))), random);
                }

                break;

            case TrinketKind.PigeonHoles:
                scaled.Main.Slab(new Brush(Coating.Boards, new Color(0.85f, 0.82f, 0.72f)), new Vector3(0, 0, 0.05f), new Vector3(0.5f, 0.36f, 0.07f), 0.016f, hidden: Hidden.Back);

                for (int hole = 0; hole < 8; hole++)
                {
                    Vector3 place = new((hole % 4 - 1.5f) * 0.23f, hole / 4 == 0 ? 0.17f : -0.14f, 0.122f);
                    scaled.Main.Turned(whittler.Paint(new Color(0.18f, 0.15f, 0.16f)), place, [new(0.072f, 0), new(0, 0.003f)], 8, new Basis(Vector3.Right, MathF.PI * 0.5f));

                    if (hole % 4 == 3 || hole == 4)
                    {
                        whittler.Duck(scaled.In(new Transform3D(Basis.FromScale(Vector3.One * 0.72f), place + new Vector3(0, -0.09f, 0.03f))), new Color(0.66f, 0.68f, 0.74f), new Color(0.46f, 0.52f, 0.56f));
                    }
                }

                foreach (float y in new[] { 0.07f, -0.24f })
                {
                    scaled.Main.Slab(wood, new Vector3(0, y, 0.16f), new Vector3(0.5f, 0.016f, 0.07f), 0.008f);
                }

                break;

            case TrinketKind.Buoys:
                for (int buoy = 0; buoy < 3; buoy++)
                {
                    Color stripe = whittler.Dyes[(buoy + variant) % 5];
                    Vector3 foot = new((buoy - 1) * 0.3f, -0.34f + (buoy % 2 * 0.08f), 0.13f);
                    scaled.Main.Turned(whittler.Paint(stripe), foot, [new(0.03f, 0), new(0.1f, 0.06f), new(0.115f, 0.2f)], 9);
                    scaled.Main.Turned(whittler.Paint(new Color(0.95f, 0.91f, 0.8f)), foot, [new(0.115f, 0.2f), new(0.11f, 0.33f)], 9);
                    scaled.Main.Turned(whittler.Paint(stripe), foot, [new(0.11f, 0.33f), new(0.05f, 0.44f), new(0.02f, 0.56f), new(0, 0.56f)], 9);
                    scaled.Fine.Rod(whittler.Paint(whittler.Rope), [foot + new Vector3(0, 0.55f, 0), foot + new Vector3(0, 0.7f, -0.1f)], _ => 0.012f, 4);
                }

                break;

            case TrinketKind.Slats:
                site.Main.Slab(whittler.Paint(new Color(0.24f, 0.2f, 0.2f), -0.3f), new Vector3(0, 0, 0.005f), new Vector3(size * 0.5f, 0.5f, 0.012f), 0, hidden: Hidden.Back);

                for (int slat = 0; slat < 8; slat++)
                {
                    site.Main.Slab(wood.Varied(random, 0.14f), new Vector3(0, (slat - 3.5f) * 0.125f, 0.05f), new Vector3(size * 0.5f, 0.012f, 0.055f), 0, new Basis(Vector3.Right, 0.6f));
                }

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(style.Beam, new Vector3(side * size * 0.5f, 0, 0.04f), new Vector3(0.05f, 0.54f, 0.06f), 0.014f, hidden: Hidden.Back);
                    site.Main.Slab(style.Beam, new Vector3(0, side * 0.52f, 0.045f), new Vector3((size * 0.5f) + 0.08f, 0.05f, 0.07f), 0.014f, hidden: Hidden.Back);
                }

                break;

            case TrinketKind.Lettering:
                site.Main.Slab(wood, new Vector3(0, 0, 0.012f), new Vector3((size * 0.5f) + 0.03f, 0.13f, 0.02f), 0.012f, hidden: Hidden.Back);
                glazier.Write(site.In(new Vector3(0, 0, 0.038f)), shows.Notices[variant % shows.Notices.Count], 0.2f, size, new Color(0.92f, 0.86f, 0.7f));
                break;

            case TrinketKind.Drawing:
                for (int sheet = 0; sheet < 3; sheet++)
                {
                    Pinned(scaled, new Vector3((sheet - 1) * 0.12f, 0.12f - (sheet * 0.14f), sheet * 0.006f), sheet == 1 ? 0.24f : 0.18f, variant == 0 ? 15 : 12, new Color(0.94f, 0.88f, 0.7f), random);
                }

                break;

            case TrinketKind.FieldGlasses:
                foreach (int side in new[] { -1, 1 })
                {
                    scaled.Main.Rod(whittler.Paint(new Color(0.3f, 0.24f, 0.24f)), [new(side * 0.045f, -0.24f, 0.05f), new(side * 0.05f, -0.06f, 0.05f)], share => 0.045f - (share * 0.018f), 8);
                    scaled.Main.Rod(whittler.Paint(colors.Brass), [new(side * 0.045f, -0.25f, 0.05f), new(side * 0.045f, -0.225f, 0.05f)], _ => 0.05f, 8);
                    scaled.Fine.Rod(whittler.Paint(new Color(0.5f, 0.34f, 0.26f)), [new(side * 0.05f, -0.08f, 0.05f), new(side * 0.09f, 0.1f, 0.03f), new(0, 0.24f, 0.05f)], _ => 0.009f, 4);
                }

                scaled.Main.Rod(iron, [new(0, 0.26f, 0), new(0, 0.24f, 0.08f)], _ => 0.012f, 4);
                break;

            case TrinketKind.Awning:
                glazier.Awning(site, Vector3.Zero, size, 0.95f, variant == 0 ? new Color(0.82f, 0.46f, 0.32f) : new Color(0.42f, 0.58f, 0.52f));
                break;

            case TrinketKind.Sign:
                glazier.Sign(site, Vector3.Zero, variant, random);
                break;

            case TrinketKind.Date:
                Date(site);
                break;

            default:
                glazier.Lamp(site, Vector3.Zero);
                break;
        }
    }

    // The more closely one looks at the date over this door, the less one can tell which it is.
    private void Date(Site site)
    {
        site.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.08f), new Vector3(0, 0, 0.05f), new Vector3(0.62f, 0.15f, 0.06f), 0.025f);
        int[] date = [1, 8, 3, 6];

        for (int index = 0; index < date.Length; index++)
        {
            glazier.Figure(site, new Vector3((index - 1.5f) * 0.24f, 0, 0.115f), date[index], 0.115f, colors.Stone.Darkened(0.45f));
            glazier.Figure(site, new Vector3(((index - 1.5f) * 0.24f) + 0.018f, -0.008f, 0.118f), (date[index] * 3) % 10, 0.11f, colors.Stone.Darkened(0.3f));
        }
    }

    private void Peg(Site site, float wide, float high, Brush wood)
        => site.Main.Slab(wood, new Vector3(0, high, 0.03f), new Vector3(wide * 0.5f, 0.04f, 0.035f), 0.012f, hidden: Hidden.Back);

    private void Pinned(Site site, Vector3 middle, float half, int figure, Color tint, Random random)
    {
        Site paper = site.In(new Transform3D(new Basis(outward, (random.NextSingle() - 0.5f) * 0.24f), middle + new Vector3(0, 0, 0.034f + (random.NextSingle() * 0.012f))));
        glazier.Figure(paper, Vector3.Zero, figure, half, tint);
        paper.Fine.Lump(whittler.Paint(new Color(0.76f, 0.34f, 0.28f)), new Vector3(0, half * 0.9f, 0.006f), Vector3.One * 0.012f, 0, 1, 5);
    }

    private void Tools(Site site, int variant, Brush wood, Random random)
    {
        Brush steel = whittler.Paint(new Color(0.72f, 0.74f, 0.77f), 0.14f);
        Peg(site, 1.2f, 0.62f, wood);

        for (int tool = 0; tool < 4; tool++)
        {
            float x = (tool - 1.5f) * 0.3f;

            if (variant == 0)
            {
                // Scythes and rakes.
                site.Main.Rod(wood.Varied(random), [new(x, -0.78f, 0.1f), new(x + 0.03f, 0.66f, 0.08f)], _ => 0.02f, 5);

                if (tool % 2 == 0)
                {
                    site.Main.Sheet(steel, 6, 1, (u, v) => new Vector3(x + (u * 0.56f), 0.68f - (0.22f * u * u) + ((v - 0.5f) * 0.07f * (1 - u)), 0.1f), outward, null, null, true);
                }
                else
                {
                    site.Main.Slab(wood, new Vector3(x + 0.03f, 0.68f, 0.09f), new Vector3(0.2f, 0.022f, 0.02f), 0.008f);

                    for (int tooth = 0; tooth < 7; tooth++)
                    {
                        site.Fine.Rod(wood, [new(x + 0.03f + ((tooth - 3) * 0.06f), 0.68f, 0.1f), new(x + 0.03f + ((tooth - 3) * 0.06f), 0.68f, 0.2f)], _ => 0.009f, 4);
                    }
                }
            }
            else if (tool == 0)
            {
                // A saw, then planes, squares and hammers.
                site.Main.Sheet(steel, 4, 1, (u, v) => new Vector3(x - 0.08f + (v * (0.2f - (u * 0.12f))), 0.42f - (u * 0.7f), 0.05f), outward, null, null, true);
                site.Main.Slab(wood, new Vector3(x, 0.46f, 0.05f), new Vector3(0.1f, 0.08f, 0.018f), 0.02f);
            }
            else if (tool == 1)
            {
                site.Main.Rod(wood.Varied(random), [new(x, 0.5f, 0.07f), new(x, 0.02f, 0.07f)], _ => 0.018f, 5);
                site.Main.Slab(steel, new Vector3(x, 0.02f, 0.07f), new Vector3(0.1f, 0.035f, 0.035f), 0.01f);
            }
            else if (tool == 2)
            {
                site.Main.Slab(wood, new Vector3(x, 0.18f, 0.05f), new Vector3(0.025f, 0.32f, 0.012f), 0.006f);
                site.Main.Slab(steel, new Vector3(x + 0.14f, -0.12f, 0.05f), new Vector3(0.16f, 0.022f, 0.01f), 0.004f);
            }
            else
            {
                site.Main.Rod(wood.Varied(random), [new(x, 0.52f, 0.07f), new(x, -0.2f, 0.07f)], _ => 0.02f, 5);
                site.Main.Turned(variant == 1 ? wood : steel, new Vector3(x, -0.24f, 0.08f), [new(0, -0.1f), new(0.07f, -0.1f), new(0.07f, 0.1f), new(0, 0.1f)], 8, new Basis(outward, MathF.PI * 0.5f));
            }
        }
    }

    private void Dial(Site site, int variant)
    {
        Basis flat = new(Vector3.Right, MathF.PI * 0.5f);
        site.Main.Turned(whittler.Paint(variant == 0 ? new Color(0.45f, 0.32f, 0.26f) : colors.Brass), Vector3.Zero, [new(0.44f, 0), new(0.44f, 0.06f), new(0.38f, 0.075f), new(0.37f, 0.05f)], 18, flat);

        if (variant == 0)
        {
            glazier.Figure(site, new Vector3(0, 0, 0.052f), 14, 0.4f, Colors.White);
            return;
        }

        site.Main.Turned(whittler.Paint(new Color(0.96f, 0.92f, 0.82f), 0.1f), new Vector3(0, 0, 0.05f), [new(0.38f, 0), new(0, 0.002f)], 18, flat);

        for (int hour = 0; hour < 12; hour++)
        {
            float turn = hour * MathF.Tau / 12;
            Vector3 way = new(MathF.Sin(turn), MathF.Cos(turn), 0);
            site.Main.Beam(whittler.Paint(new Color(0.25f, 0.22f, 0.28f)), (way * 0.26f) + new Vector3(0, 0, 0.056f), (way * 0.34f) + new Vector3(0, 0, 0.056f), hour % 3 == 0 ? 0.035f : 0.018f, 0.008f, outward, 0, 0, Hidden.Back);
        }

        site.Fine.Lump(whittler.Paint(colors.Brass), new Vector3(0, 0, 0.06f), Vector3.One * 0.025f, 0, 1, 6);
    }

    private void Net(Site site, float size)
    {
        site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(-size * 0.52f, 0.64f, 0.1f), new(size * 0.52f, 0.66f, 0.1f)], _ => 0.034f, 6);

        Vector3 At(float u, float v)
            => new((u - 0.5f) * size, 0.64f - (v * (1.05f + (0.2f * MathF.Sin(u * 9)))), 0.12f + (0.05f * MathF.Sin((u * 17) + (v * 2))));

        int lines = Math.Max((int)(size * 5), 6);

        for (int line = -4; line < lines; line++)
        {
            foreach (int lean in new[] { -1, 1 })
            {
                Vector3[] way = [.. Enumerable.Range(0, 6).Select(step => step / 5f).Select(v => (U: ((lean > 0 ? line : lines - 4 - line) + (lean * v * 4)) / (lines - 4f), V: v)).Where(point => point.U is >= -0.001f and <= 1.001f).Select(point => At(point.U, point.V))];

                if (way.Length > 1)
                {
                    site.Main.Rod(new Brush(Coating.Plain, new Color(0.86f, 0.75f, 0.56f), -0.015f, 0.1f), way, _ => 0.013f, 3, false);
                }
            }
        }

        for (int cork = 0; cork < (int)(size * 4); cork++)
        {
            site.Main.Lump(whittler.Paint(cork % 3 == 0 ? new Color(0.78f, 0.36f, 0.28f) : new Color(0.82f, 0.68f, 0.48f)), At((cork + 0.5f) / (int)(size * 4), 1), new Vector3(0.05f, 0.04f, 0.05f), 0, cork, 6);
        }
    }

    private void Pans(Site site, float size, Random random)
    {
        site.Main.Rod(whittler.Paint(colors.Iron), [new(-size * 0.5f, 0.26f, 0.16f), new(size * 0.5f, 0.26f, 0.16f)], _ => 0.014f, 5);
        int count = Math.Max((int)(size / 0.34f), 2);

        for (int pan = 0; pan < count; pan++)
        {
            float x = (((pan + 0.5f) / count) - 0.5f) * size;
            float round = 0.1f + (random.NextSingle() * 0.055f);
            Brush copper = whittler.Paint(new Color(0.74f, 0.5f, 0.38f), 0.1f).Varied(random, 0.12f);

            if (pan % 3 == 2)
            {
                site.Main.Turned(copper, new Vector3(x, -0.1f, 0.18f), [new(round * 0.8f, 0), new(round, 0.03f), new(round, 0.2f), new(round * 0.9f, 0.2f), new(round * 0.85f, 0.05f)], 10);
                site.Fine.Rod(whittler.Paint(colors.Iron), [new(x - round, 0.09f, 0.18f), new(x, 0.26f, 0.16f), new(x + round, 0.09f, 0.18f)], _ => 0.008f, 4);
                continue;
            }

            site.Main.Slab(whittler.Paint(colors.Iron), new Vector3(x, 0.16f, 0.16f), new Vector3(0.012f, 0.13f, 0.008f), 0);
            site.Main.Turned(copper, new Vector3(x, 0.04f - round, 0.12f), [new(0, 0), new(round * 0.88f, 0), new(round, 0.05f), new(round * 0.94f, 0.05f), new(round * 0.84f, 0.012f), new(0, 0.012f)], 11, new Basis(Vector3.Right, MathF.PI * 0.5f));
        }
    }

    // Whatever is pegged on a short line along a wall.
    private void Hung(Site site, TrinketKind kind, float size, int variant, Random random)
    {
        site.Main.Rod(whittler.Paint(whittler.Rope), [new(-size * 0.5f, 0.32f, 0.14f), new(0, 0.28f, 0.16f), new(size * 0.5f, 0.32f, 0.14f)], _ => 0.01f, 4);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(whittler.Wood(random), new Vector3(side * size * 0.5f, 0.32f, 0.08f), new Vector3(0.025f, 0.04f, 0.08f), 0.01f);
        }

        float step = kind switch { TrinketKind.Pages => 0.34f, TrinketKind.Bunches => 0.26f, TrinketKind.Candles => 0.1f, TrinketKind.Wool => 0.22f, _ => variant == 1 ? 0.4f : 0.5f };
        int count = Math.Max((int)(size / step), 1);

        for (int index = 0; index < count; index++)
        {
            float x = (((index + 0.5f) / count) - 0.5f) * size;
            Site here = site.In(new Vector3(x, 0.29f, 0.15f));

            switch (kind)
            {
                case TrinketKind.Pages:
                    whittler.Cloth(here, new Brush(variant == 2 ? Coating.Plain : Coating.Canvas, variant == 1 ? whittler.Dyes[index % 7].Lerp(Colors.White, 0.5f) : new Color(0.95f, 0.91f, 0.8f), 0, 0.12f), 0.24f, 0.36f + (index % 2 * 0.04f), index, 0.06f);
                    site.Fine.Slab(whittler.Wood(random), new Vector3(x, 0.3f, 0.15f), new Vector3(0.01f, 0.035f, 0.014f), 0);
                    break;

                case TrinketKind.Bunches:
                    Color herb = new[] { new Color(0.5f, 0.6f, 0.36f), new Color(0.6f, 0.54f, 0.66f), new Color(0.66f, 0.62f, 0.34f), new Color(0.44f, 0.54f, 0.42f) }[index % 4];
                    here.Main.Turned(whittler.Paint(herb.Darkened(0.2f)), new Vector3(0, -0.18f, 0), [new(0.05f, 0), new(0.016f, 0.14f), new(0.022f, 0.18f)], 6);
                    here.Main.Card(index % 2 == 0 ? Spray.Flowers : Spray.Bunch, herb, new Vector3(0, -0.26f, 0.02f), new Vector3(0.14f, 0, 0), new Vector3(0, -0.15f, 0), outward, 0.1f, 0.02f, 0.02f, 0);
                    here.Main.Card(Spray.Bunch, herb.Darkened(0.1f), new Vector3(0, -0.24f, 0.01f), new Vector3(0.02f, 0, 0.12f), new Vector3(0, -0.14f, 0), new Vector3(0.6f, 0, 0.7f), 0.05f, 0.02f, 0.02f, 0);
                    break;

                case TrinketKind.Candles:
                    here.Main.Rod(whittler.Paint(index % 5 == 4 ? new Color(0.86f, 0.62f, 0.34f) : new Color(0.95f, 0.87f, 0.62f), 0.12f), [new(0, -0.08f, 0), new(0, -0.36f - (index % 3 * 0.03f), 0)], share => 0.017f + (share * 0.006f), 6);
                    here.Fine.Rod(whittler.Paint(whittler.Rope), [Vector3.Zero, new(0, -0.09f, 0)], _ => 0.004f, 3, false);
                    break;

                case TrinketKind.Wool:
                    Color wool = whittler.Pale(index / MathF.Max(count - 1, 1));
                    here.Main.Turned(whittler.Paint(wool, 0.04f), new Vector3(0, -0.48f, 0), [new(0.02f, 0), new(0.065f, 0.08f), new(0.06f, 0.34f), new(0.028f, 0.44f), new(0.03f, 0.48f)], 8, null, [-0.2f, 0, 0.05f, 0.1f, -0.1f]);
                    break;

                default:
                    if (variant == 1)
                    {
                        // Jerseys no longer than a forearm.
                        Color knit = whittler.Dyes[(index * 3) % 7].Lerp(Colors.White, 0.15f);
                        whittler.Cloth(here, new Brush(Coating.Canvas, knit), 0.2f, 0.26f, index, 0.05f);

                        foreach (int side in new[] { -1, 1 })
                        {
                            here.Main.Beam(new Brush(Coating.Canvas, knit, 0, -0.08f), new Vector3(side * 0.08f, -0.02f, 0.01f), new Vector3(side * 0.17f, -0.17f, 0.01f), 0.065f, 0.02f, outward, 0, 0);
                        }
                    }
                    else
                    {
                        whittler.Cloth(here, new Brush(Coating.Canvas, whittler.Dyes[(index + variant) % 7], 0, 0.04f), 0.42f, 1.5f + (index % 3 * 0.24f), index, 0.16f);
                    }

                    break;
            }
        }
    }

    private void Shells(Site site, float size, Random random)
    {
        for (int shell = 0; shell < (int)(size * 24); shell++)
        {
            Vector3 place = new((random.NextSingle() - 0.5f) * size, (random.NextSingle() - 0.5f) * 0.56f, 0.03f);
            float round = 0.035f + (random.NextSingle() * 0.04f);
            Brush pearl = whittler.Paint(new[] { new Color(0.95f, 0.88f, 0.8f), new Color(0.88f, 0.68f, 0.62f), new Color(0.66f, 0.74f, 0.8f), new Color(0.93f, 0.8f, 0.6f) }[shell % 4], 0.12f);

            if (shell % 3 == 0)
            {
                // A cockle opens like a fan.
                float lean = (random.NextSingle() - 0.5f) * 1.2f;
                site.Main.Sheet(pearl, 5, 1, (u, v) =>
                {
                    float turn = ((u - 0.5f) * 2.4f) + lean;
                    return place + new Vector3(MathF.Sin(turn) * v * round * 1.3f, MathF.Cos(turn) * v * round * 1.3f, 0.02f * MathF.Sin(v * MathF.PI));
                }, outward, null, (u, v) => (0.24f * ((int)(u * 5.01f) % 2)) - (0.2f * (1 - v)));
            }
            else
            {
                site.Main.Turned(pearl, place, [new(round, 0), new(round * 0.6f, 0.02f), new(0, 0.026f)], 6, new Basis(Vector3.Right, MathF.PI * 0.5f));
            }
        }
    }

    private void Shelf(Site site, int variant, Brush wood, Random random)
    {
        site.Main.Slab(wood, new Vector3(0, -0.24f, 0.11f), new Vector3(0.55f, 0.02f, 0.12f), 0.01f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(wood, new Vector3(side * 0.42f, -0.42f, 0.02f), new Vector3(side * 0.42f, -0.26f, 0.2f), 0.04f, 0.04f, Vector3.Right, 2, 0.008f);
        }

        if (variant < 0)
        {
            // The marrow has a ribbon. It is not the first prize.
            site.Main.Lump(whittler.Paint(new Color(0.46f, 0.58f, 0.3f)), new Vector3(-0.05f, -0.08f, 0.13f), new Vector3(0.36f, 0.14f, 0.13f), 0.03f, 4, 12);
            site.Main.Rod(whittler.Paint(new Color(0.42f, 0.44f, 0.24f)), [new(0.29f, -0.06f, 0.13f), new(0.38f, 0.02f, 0.13f)], _ => 0.022f, 5);
            site.Main.Turned(whittler.Paint(new Color(0.78f, 0.34f, 0.3f), 0.1f), new Vector3(-0.14f, -0.04f, 0.255f), [new(0.07f, 0), new(0.05f, 0.014f), new(0, 0.016f)], 9, new Basis(Vector3.Right, MathF.PI * 0.5f));
            site.Main.Beam(whittler.Paint(new Color(0.78f, 0.34f, 0.3f)), new Vector3(-0.15f, -0.06f, 0.255f), new Vector3(-0.19f, -0.22f, 0.26f), 0.035f, 0.006f, outward, 0, 0);
            return;
        }

        for (int jug = 0; jug < 5; jug++)
        {
            Color glaze = variant switch { 1 => new[] { new Color(0.42f, 0.62f, 0.52f), new Color(0.62f, 0.5f, 0.3f), new Color(0.46f, 0.56f, 0.66f) }[jug % 3], 2 => whittler.Dyes[jug], _ => new Color(0.76f, 0.5f, 0.36f) };
            whittler.Jug(site, new Vector3((jug - 2) * 0.22f, -0.22f, 0.12f), 0.24f + (random.NextSingle() * 0.12f), glaze, variant == 1 ? 2 : variant == 2 ? 3 : jug, variant is 1 or 2 ? 0.4f : 0);
        }
    }

    private void Splash(Site site, Vector3 middle, float size, Color tint, Random random)
    {
        float phase = random.NextSingle() * 9;
        site.Main.Sheet(new Brush(Coating.Plaster, tint), 14, 1, (u, v) =>
        {
            float turn = u * MathF.Tau;
            float reach = size * (0.82f + (0.18f * MathF.Sin((turn * 3) + phase))) * v;
            return middle + new Vector3(MathF.Sin(turn) * reach, MathF.Cos(turn) * reach * (MathF.Cos(turn) < 0 ? 1.5f : 0.9f), 0);
        }, outward);
    }

    private void Window(Site site, Trinket trinket, HouseStyle style, Random random)
    {
        float size = trinket.Size;

        if (trinket.Kind == TrinketKind.RoundWindow)
        {
            Basis flat = new(Vector3.Right, MathF.PI * 0.5f);
            site.Main.Turned(new Brush(Coating.Panes, new Color(0.5f, 0.56f, 0.6f), 0.9f), new Vector3(0, 0, 0.02f), [new(0.34f * size, 0), new(0, 0.002f)], 14, flat);
            site.Main.Turned(style.Beam, Vector3.Zero, [new(0.33f * size, 0.02f), new(0.34f * size, 0.08f), new(0.43f * size, 0.07f), new(0.44f * size, 0)], 14, flat);
            site.Main.Slab(style.Beam, new Vector3(0, 0, 0.04f), new Vector3(0.018f, 0.33f * size, 0.02f), 0);
            site.Main.Slab(style.Beam, new Vector3(0, 0, 0.04f), new Vector3(0.33f * size, 0.018f, 0.02f), 0);
            return;
        }

        bool isHatch = trinket.Kind == TrinketKind.Hatch;
        Vector2 half = trinket.Kind == TrinketKind.Window ? new Vector2(0.42f, 0.52f) * size : new Vector2(size * 0.5f, isHatch ? 0.46f : 0.58f);

        if (isHatch)
        {
            // Open, with the dark of a room behind it and a flap above that is propped up.
            site.Main.Slab(whittler.Paint(new Color(0.42f, 0.3f, 0.24f), -0.35f), new Vector3(0, 0, 0.01f), new Vector3(half.X, half.Y, 0.014f), 0, hidden: Hidden.Back);
            site.Main.Slab(whittler.Wood(random), new Vector3(0, -half.Y - 0.02f, 0.18f), new Vector3(half.X + 0.12f, 0.03f, 0.2f), 0.014f);
            site.Main.Slab(new Brush(Coating.Boards, style.Shutter), new Vector3(0, half.Y + 0.12f, 0.3f), new Vector3(half.X, 0.02f, 0.32f), 0.012f, new Basis(Vector3.Right, -0.36f));

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Slab(style.Beam, new Vector3(side * (half.X + 0.04f), 0, 0.03f), new Vector3(0.05f, half.Y + 0.04f, 0.06f), 0.014f, hidden: Hidden.Back);
                site.Main.Rod(whittler.Paint(colors.Iron), [new(side * half.X * 0.9f, 0, 0.05f), new(side * half.X * 0.9f, half.Y + 0.2f, 0.5f)], _ => 0.012f, 4);
            }
        }
        else
        {
            glazier.Window(site, Vector3.Zero, half * 2, style with { IsShut = false, Curtain = null }, random, false, false, true);

            for (int bar = 1; bar < (int)(half.X / 0.36f) + 1 && half.X > 0.6f; bar++)
            {
                site.Main.Slab(style.Beam.Lit(0.1f), new Vector3(((bar / (float)((int)(half.X / 0.36f) + 1)) - 0.5f) * half.X * 2, 0, 0.035f), new Vector3(0.022f, half.Y, 0.024f), 0.008f, hidden: Hidden.Back);
            }
        }

        shows.Build(site.In(new Vector3(0, -half.Y, 0.05f)), half, trinket.Variant, random);
    }

    private void GreatDoors(Site site, float size, HouseStyle style, int variant, Random random)
    {
        float tall = 2.1f;
        site.Main.Slab(whittler.Paint(new Color(0.3f, 0.23f, 0.2f), -0.35f), new Vector3(0, tall * 0.5f, 0.008f), new Vector3(size * 0.5f, tall * 0.5f, 0.012f), 0, hidden: Hidden.Back);

        foreach (int side in new[] { -1, 1 })
        {
            float open = variant == 1 ? 0.06f : side > 0 ? 0.55f : 0.1f;
            Basis turn = new(Vector3.Up, side * -open);
            Brush leaf = new Brush(Coating.Boards, style.Door).Varied(random, 0.06f);
            Vector3 hinge = new(side * size * 0.5f, 0, 0.05f);
            Vector3 across = turn * new Vector3(-side * size * 0.25f, 0, 0);
            Site here = site.In(new Transform3D(turn, hinge + across + new Vector3(0, tall * 0.5f, 0)));
            here.Main.Slab(leaf, Vector3.Zero, new Vector3((size * 0.25f) - 0.012f, tall * 0.5f, 0.03f), 0.014f);

            foreach (float high in new[] { -0.72f, 0.72f })
            {
                here.Main.Slab(leaf.Lit(0.14f), new Vector3(0, high * tall * 0.5f, 0.038f), new Vector3(size * 0.235f, 0.07f, 0.016f), 0.01f, hidden: Hidden.Back);
            }

            here.Main.Beam(leaf.Lit(0.1f), new Vector3(side * size * 0.2f, -tall * 0.34f, 0.036f), new Vector3(-side * size * 0.2f, tall * 0.34f, 0.036f), 0.1f, 0.026f, outward, 1, 0.01f, Hidden.Back);
            site.Main.Beam(style.Beam, new Vector3(side * ((size * 0.5f) + 0.08f), -0.05f, 0.035f), new Vector3(side * ((size * 0.5f) + 0.08f), tall + 0.05f, 0.035f), 0.18f, 0.15f, outward, 3, 0.02f, Hidden.Back);
        }

        site.Main.Beam(style.Beam, new Vector3((-size * 0.5f) - 0.25f, tall + 0.12f, 0.045f), new Vector3((size * 0.5f) + 0.25f, tall + 0.12f, 0.045f), 0.22f, 0.18f, outward, 5, 0.025f, Hidden.Back);
        site.Main.Slab(new Brush(Coating.Stone, colors.Stone.Darkened(0.05f)), new Vector3(0, -0.14f, 0.24f), new Vector3((size * 0.5f) + 0.1f, 0.13f, 0.28f), 0.03f, hidden: Hidden.Below);
    }

    // What climbs: a vine with grapes for zero, roses for one, beans for two, ivy for three.
    private void Climb(Site site, Vector2 size, int variant, Random random)
    {
        if (variant == 3)
        {
            gardener.Ivy(site, Vector3.Zero, size, random);
            return;
        }

        Color leaf = variant == 0 ? new Color(0.62f, 0.56f, 0.28f) : new Color(0.46f, 0.57f, 0.3f);
        site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [new(0, 0, 0.08f), new(size.X * 0.12f, size.Y * 0.4f, 0.09f), new(-size.X * 0.1f, size.Y * 0.85f, 0.08f)], share => 0.03f - (share * 0.016f), 5);

        for (int index = 0; index < (int)(size.X * size.Y * 7); index++)
        {
            float up = random.NextSingle();
            Vector3 place = new((random.NextSingle() - 0.5f) * size.X * (0.55f + (up * 0.45f)), 0.2f + (up * (size.Y - 0.2f)), 0.1f + (random.NextSingle() * 0.08f));
            float turn = (random.NextSingle() - 0.5f) * 1.4f;
            bool hasBloom = variant is 1 or 2 && index % 4 == 0;
            float half = 0.17f + (random.NextSingle() * 0.08f);
            site.Main.Card(hasBloom ? Spray.Flowers : index % 3 == 0 ? Spray.Bunch : Spray.Ivy, hasBloom ? leaf.Lerp(variant == 1 ? new Color(0.92f, 0.5f, 0.5f) : new Color(0.88f, 0.42f, 0.3f), 0.55f) : leaf.Lerp(new Color(0.8f, 0.45f, 0.25f), variant == 0 ? up * 0.6f * random.NextSingle() : 0), place, new Vector3(MathF.Cos(turn), MathF.Sin(turn), 0.1f) * half, new Vector3(-MathF.Sin(turn), MathF.Cos(turn), 0.12f) * half, new Vector3((random.NextSingle() - 0.5f) * 0.5f, 0.4f, 1).Normalized(), (random.NextSingle() * 0.3f) - 0.1f, 0.012f, 0.012f, 0.1f);

            if (variant == 0 && index % 6 == 3)
            {
                site.Fine.Lump(whittler.Paint(new Color(0.42f, 0.3f, 0.46f)), place + new Vector3(0, -0.12f, 0.05f), new Vector3(0.045f, 0.09f, 0.045f), 0.2f, index, 7);
            }
            else if (variant == 2 && index % 5 == 2)
            {
                site.Fine.Rod(whittler.Paint(new Color(0.55f, 0.66f, 0.34f)), [place + new Vector3(0, -0.05f, 0.05f), place + new Vector3(0.02f, -0.27f, 0.07f)], share => 0.014f * (1 - (share * 0.5f)), 4);
            }
        }
    }

    private void Trap(Site site, Random random)
    {
        Brush willow = new Brush(Coating.Thatch, new Color(0.62f, 0.5f, 0.36f)).Varied(random);
        site.Main.Turned(willow, new Vector3(0, -0.34f, 0), [new(0.03f, 0), new(0.1f, 0.1f), new(0.115f, 0.34f), new(0.09f, 0.5f), new(0.13f, 0.62f), new(0.06f, 0.48f)], 9, null, [-0.2f, 0, 0.08f, 0, 0.12f, -0.5f]);
    }
}
