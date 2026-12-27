namespace Markwardt.LingeringSky;

/// <summary>A heavy sack: canvas filled with sand, mended so often that it has got something like a face, on a rope from the ceiling.</summary>
internal sealed class SackBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public SackBody()
    {
        Hook = Joint(-1, new Vector3(0, 2.94f, 0));
        Rope = Joint(Hook, new Vector3(0, 2.9f, 0));
        Neck = Joint(Rope, new Vector3(0, 1.86f, 0));
        Belly = Joint(Neck, new Vector3(0, 0.98f, 0));
        Ends = [.. Sides.Select(side => Chain(Neck, new(side * 0.13f, 1.8f, 0.07f), new(side * 0.26f, 1.67f, 0.17f), new(side * 0.32f, 1.52f, 0.2f)))];
    }

    private readonly Paint canvas = new(new Color(0.88f, 0.76f, 0.55f));
    private readonly Paint worn = new(new Color(0.76f, 0.6f, 0.42f));
    private readonly Paint leather = new(new Color(0.24f, 0.42f, 0.52f), 0.3f);
    private readonly Paint brick = new(new Color(0.76f, 0.35f, 0.3f));
    private readonly Paint plum = new(new Color(0.47f, 0.33f, 0.56f));
    private readonly Paint cream = new(new Color(0.96f, 0.9f, 0.74f));
    private readonly Paint hemp = new(new Color(0.78f, 0.62f, 0.4f));
    private readonly Paint red = new(new Color(0.78f, 0.28f, 0.3f), 0.1f);
    private readonly Paint thread = new(new Color(0.3f, 0.17f, 0.22f));
    private readonly Paint iron = new(new Color(0.36f, 0.35f, 0.46f), 0.5f);
    private readonly Paint brass = new(new Color(0.95f, 0.7f, 0.3f), 0.5f);
    private readonly float low = 0.27f;
    private readonly float tall = 1.55f;

    /// <summary>What stays at the ceiling.</summary>
    public int Hook { get; }

    /// <summary>Where the rope swings.</summary>
    public int Rope { get; }

    /// <summary>Where the sack is tied up.</summary>
    public int Neck { get; }

    /// <summary>The middle of the sack.</summary>
    public int Belly { get; }

    /// <summary>The two loose ends of the cord it is tied up with, each from the knot on.</summary>
    public int[][] Ends { get; }

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        Profile girth = new((0, 0.03f), (0.012f, 0.15f), (0.05f, 0.29f), (0.13f, 0.375f), (0.27f, 0.415f), (0.42f, 0.4f), (0.58f, 0.355f), (0.73f, 0.29f), (0.85f, 0.205f), (0.93f, 0.12f), (1, 0.07f));
        Func<float, Bind> bones = Along((0.62f, Belly), (1, Neck));

        // Sand settles into dents and bulges, and toward the knot the canvas is drawn into pleats.
        Limb body = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float pleats = MathF.Cos((turn * 12 * MathF.Tau) + (1.1f * MathF.Sin(angle * 2))) * Mathf.SmoothStep(0.62f, 0.93f, along) * 0.11f;
                float dents = 0.045f * Rough((MathF.Cos(angle) * 1.5f) + (along * 4), (MathF.Sin(angle) * 1.5f) + 7);
                float reach = (girth[along] * (1 + pleats + dents)) + ease;
                return new Vector3(-MathF.Sin(angle) * reach, low + (tall * along), MathF.Cos(angle) * reach * 0.96f);
            },
            (along, _) => bones(along));
        Sheet skin = sculpt.Wrap(new Shell(body, 0, 1, 46, 60, canvas) { IsClosedAtStart = true, IsClosedAtEnd = true, Rows = share => share < 0.12f ? share * 0.5f : 0.06f + ((share - 0.12f) * (0.94f / 0.88f)) });
        skin.Cover(worn, (_, along, turn) => (0.13f + (0.05f * Rough(turn * 12, along * 6)) - along) * skin.Pace, 0.09f);
        skin.Cover(worn, (across, along, turn) => (0.06f * Rough((turn * 7) + 3, along * 5)) - 0.022f, 0.05f);
        skin.Light((across, along, _) => 0.11f * MathF.Sin(across * 330) * MathF.Sin(along * skin.Pace * 330));
        skin.Light((_, along, turn) => Mathf.SmoothStep(0.6f, 0.9f, along) * ((0.42f * MathF.Cos((turn * 12 * MathF.Tau) + (1.1f * MathF.Sin(turn * 2 * MathF.Tau)))) - 0.15f));
        skin.Rumple(0, new Vector2(0, 0.62f), new Vector2(0.9f, 0.1f), 9, 0.3f, 0.35f, 0.4f, 0.02f).Rumple(0.5f, new Vector2(0, 0.6f), new Vector2(0.5f, 0.12f), 7, 0.3f, -0.3f, 0.4f, 0.02f);
        skin.Rumple(0, new Vector2(0, 0.14f), new Vector2(1.1f, 0.05f), 10, 0.24f, 0.1f, 0.35f, 0.018f);
        skin.Seam(0.5f, [new(0, 0.05f), new(0.015f, 0.4f), new(-0.01f, 0.7f), new(0, 0.95f)], true, 0.9f);

        Band(sculpt, body, bones);
        Mend(sculpt, body, bones, brick, 0.155f, new Vector2(0.62f, 0.8f), 0.052f, 0.18f, 0);
        Mend(sculpt, body, bones, plum, -0.31f, new Vector2(0.56f, 0.77f), 0.062f, -0.1f, 1);
        Mend(sculpt, body, bones, cream, 0.36f, new Vector2(0.54f, 0.68f), 0.05f, -0.22f, 2);
        Mend(sculpt, body, bones, plum, 0.09f, new Vector2(0.06f, 0.165f), 0.06f, 0.3f, 1);
        Mend(sculpt, body, bones, brick, -0.18f, new Vector2(0.045f, 0.15f), 0.05f, -0.25f, 0);
        Face(sculpt, body, bones);
        Corners(sculpt);
        Knot(sculpt);
        Line(sculpt);
    }

    // A belt of leather as broad as two hands where everybody strikes, scuffed pale in front and laced up behind.
    private void Band(Sculpt sculpt, Limb body, Func<float, Bind> bones)
    {
        float from = 0.21f;
        float to = 0.485f;
        Sheet band = sculpt.Wrap(new Shell(body, from, to, 12, 64, leather)
        {
            Span = _ => (-0.485f, 0.485f),
            Ease = (along, _) => 0.012f + (0.006f * MathF.Sin(MathF.PI * (along - from) / (to - from))),
            Thickness = 0.016f,
            Lining = leather.Lit(-0.5f)
        });
        band.Cover(leather.Lit(0.42f), (across, along, turn) => 0.15f - new Vector2(across, (along - 0.35f) * band.Pace * 1.1f).Length() + (0.07f * Rough(turn * 40, along * 26)), 0.1f);
        band.Light((_, along, turn) => 0.25f * Rough(turn * 18, along * 30));
        band.Rumple(0, new Vector2(0.02f, 0.35f), new Vector2(0.22f, 0.07f), 8, 0.12f, 0.9f, 0.45f, 0.007f);
        band.Trim(red, 0.03f, Edges.Start | Edges.End, 0.7f);

        for (int stud = 0; stud < 18; stud++)
        {
            float turn = ((stud + 0.5f) / 18 * 0.94f) - 0.47f;

            foreach (float along in new[] { from + 0.038f, to - 0.038f })
            {
                Vector3 place = body.At(along, turn, 0.02f);
                Vector3 outward = (body.At(along, turn, 0.1f) - place).Normalized();
                sculpt.Ball(brass, bones(along), place, new Vector3(0.0135f, 0.0135f, 0.0085f), Basis.LookingAt(outward, Vector3.Up), 10);
            }
        }

        for (int cross = 0; cross < 5; cross++)
        {
            float at = from + 0.035f + (cross * 0.043f);

            foreach (int side in Sides)
            {
                Vector3 start = body.At(at, 0.5f + (side * 0.034f), 0.02f);
                Vector3 end = body.At(at + 0.036f, 0.5f - (side * 0.034f), 0.02f);
                Vector3 middle = body.At(at + 0.018f, 0.5f, 0.034f + (side * 0.006f));
                sculpt.Horn(red, bones(at), [start, middle, end], new Profile((0, 0.009f), (1, 0.009f)), null, 1, 8, 6);
            }
        }
    }

    // A piece of other cloth over a hole, sewn on with coarse thread.
    private void Mend(Sculpt sculpt, Limb body, Func<float, Bind> bones, Paint paint, float middle, Vector2 reach, float half, float slant, int pattern)
    {
        float center = (reach.X + reach.Y) * 0.5f;
        float Lean(float along)
            => middle + (slant * (along - center) * (center < 0.3f ? 0.8f : 0.5f));
        Limb laid = new((along, turn, ease) => body.At(along, Lean(along) + turn, ease), (along, _) => bones(along));
        float swell = 0.5f * (reach.Y - reach.X);
        Sheet cloth = sculpt.Wrap(new Shell(laid, reach.X, reach.Y, 9, 12, paint)
        {
            Span = along => (-half * (1 + (0.12f * MathF.Sin(along * 31))), half * (1 + (0.1f * MathF.Cos(along * 27)))),
            Ease = (along, _) => 0.006f + (0.004f * (1 - MathF.Pow((along - center) / swell, 2))),
            Thickness = 0.012f,
            Lining = paint.Lit(-0.4f),
            Fineness = 1.4f
        });

        if (pattern == 1)
        {
            cloth.Cover(cream, (across, along, _) => 0.011f - new Vector2(Mathf.PosMod(across + 0.03f, 0.06f) - 0.03f, Mathf.PosMod(along * cloth.Pace, 0.06f) - 0.03f).Length(), 0.002f);
        }
        else if (pattern == 0)
        {
            cloth.Cover(paint.Lit(0.4f), (across, _, _) => 0.006f - MathF.Abs(Mathf.PosMod(across, 0.034f) - 0.017f), 0.002f);
            cloth.Cover(paint.Lit(-0.3f), (_, along, _) => 0.005f - MathF.Abs(Mathf.PosMod(along * cloth.Pace, 0.034f) - 0.017f), 0.002f);
        }

        cloth.Light((across, along, _) => 0.12f * MathF.Sin(across * 420) * MathF.Sin(along * cloth.Pace * 420));
        cloth.Light((_, along, turn) => -0.4f * Hill(cloth.Inside(turn, along, Edges.All) / 0.014f));

        for (int side = 0; side < 4; side++)
        {
            for (int stitch = 0; stitch < 5; stitch++)
            {
                float share = (stitch + 0.5f) / 5;
                bool isAlong = side < 2;
                float along = isAlong ? Mathf.Lerp(reach.X, reach.Y, share) : side == 2 ? reach.X : reach.Y;
                float turn = isAlong ? half * ((side * 2) - 1) : Mathf.Lerp(-half, half, share);
                float skew = ((Roll((stitch * 7) + (side * 31) + (int)(middle * 100)) * 2) - 1) * 0.25f;
                Vector2 way = isAlong ? new Vector2(0.0085f, skew * 0.012f) : new Vector2(skew * 0.004f, 0.0125f);
                Vector3 start = laid.At(along - way.Y, turn - way.X, 0.014f);
                Vector3 end = laid.At(along + way.Y, turn + way.X, 0.014f);
                sculpt.Horn(thread, bones(along), [start, laid.At(along, turn, 0.022f), end], new Profile((0, 0.004f), (0.3f, 0.0065f), (0.7f, 0.0065f), (1, 0.004f)), null, 1, 5, 6);
            }
        }
    }

    // Two buttons that do not match and a crooked seam. Whoever sewed them on had a sullen day, and so has the sack since.
    private void Face(Sculpt sculpt, Limb body, Func<float, Bind> bones)
    {
        foreach ((float turn, float along, float radius, Paint paint) in new[] { (0.052f, 0.7f, 0.052f, red), (-0.056f, 0.715f, 0.043f, iron) })
        {
            Bind bind = bones(along);
            Vector3 place = body.At(along, turn, 0.002f);
            Vector3 outward = (body.At(along, turn, 0.1f) - place).Normalized();
            Sheet button = sculpt.Turned(paint, bind, place, place + (outward * 0.03f), new Profile((0, radius * 0.9f), (0.3f, radius), (0.7f, radius), (0.86f, radius * 0.86f), (0.93f, radius * 0.72f), (0.96f, radius * 0.4f), (1, 0.002f)), Vector3.Up, 1, 12, 26);
            button.Ring(0.86f, 0.8f);
            Vector3 right = Vector3.Up.Cross(outward).Normalized();
            Vector3 up = outward.Cross(right);

            foreach (int side in Sides)
            {
                Vector3 start = place + (outward * 0.028f) + (((right * side) + up) * radius * 0.3f);
                Vector3 end = place + (outward * 0.028f) - (((right * side) + up) * radius * 0.3f);
                sculpt.Horn(thread, bind, [start, ((start + end) * 0.5f) + (outward * (0.009f + (side * 0.003f))), end], new Profile((0, 0.005f), (0.5f, 0.0065f), (1, 0.005f)), null, 1, 6, 6);
            }

            // A brow of thick thread that leans toward the middle.
            float inner = -MathF.Sign(turn);
            Vector3[] brow = [body.At(along + 0.062f, turn - (inner * 0.036f), 0.008f), body.At(along + 0.052f, turn, 0.014f), body.At(along + 0.03f, turn + (inner * 0.034f), 0.008f)];
            sculpt.Horn(thread, bind, brow, new Profile((0, 0.005f), (0.5f, 0.012f), (1, 0.008f)), null, 1, 9, 8);
        }

        Vector2[] mouth = [new(0.062f, 0.575f), new(0.03f, 0.603f), new(-0.004f, 0.61f), new(-0.036f, 0.597f), new(-0.066f, 0.562f)];
        sculpt.Horn(thread, bones(0.6f), [.. mouth.Select(place => body.At(place.Y, place.X, 0.007f))], new Profile((0, 0.005f), (0.5f, 0.0085f), (1, 0.005f)), null, 1, 20, 8);

        for (int stitch = 0; stitch < 6; stitch++)
        {
            float share = (stitch + 0.5f) / 6 * (mouth.Length - 1);
            Vector2 middle = mouth[(int)share].Lerp(mouth[(int)share + 1], share - (int)share);
            Vector2 way = new(0.003f * ((stitch % 2 * 2) - 1), 0.019f);
            sculpt.Horn(thread, bones(middle.Y), [body.At(middle.Y - way.Y, middle.X - way.X, 0.004f), body.At(middle.Y, middle.X, 0.017f), body.At(middle.Y + way.Y, middle.X + way.X, 0.004f)], new Profile((0, 0.004f), (0.5f, 0.0065f), (1, 0.004f)), null, 1, 6, 6);
        }
    }

    // The two corners at the bottom that every sack has, tied off so that no sand is lost.
    private void Corners(Sculpt sculpt)
    {
        Bind bind = Bind.To(Belly);

        foreach (int side in Sides)
        {
            Vector3 root = new(side * 0.24f, low + 0.09f, 0);
            Vector3 way = new Vector3(side, -0.42f, 0.1f).Normalized();
            sculpt.Horn(canvas, bind, [root, root + (way * 0.12f), root + (way * 0.17f), root + (way * 0.25f)], new Profile((0, 0.13f), (0.4f, 0.075f), (0.62f, 0.034f), (0.72f, 0.036f), (0.92f, 0.062f), (1, 0.012f)), Vector3.Up, 0.8f, 18, 18)
                .Light((_, along, turn) => (0.35f * MathF.Cos(turn * 8 * MathF.Tau) * Mathf.SmoothStep(0.3f, 0.6f, along)) - (0.5f * Hill((along - 0.64f) / 0.08f)));
            sculpt.Hoop(red, bind, root + (way * 0.155f), way, 0.037f, 0.011f, 1.3f, 20, 8).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 8) + (turn * 2)) * MathF.Tau));
        }
    }

    // Where it is tied up: four turns of red cord, a knot with two loose ends, and the frill of the canvas above it.
    private void Knot(Sculpt sculpt)
    {
        Bind bind = Bind.To(Neck);
        float tie = low + (tall * 0.985f);
        Limb frill = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float fold = MathF.Cos(turn * 12 * MathF.Tau);
                float reach = 0.062f + (0.17f * MathF.Pow(along, 1.35f)) + (0.034f * along * fold) + (ease * 0.7f);
                float up = (0.24f * along) - (0.05f * along * along * (1 - fold)) - (0.05f * MathF.Pow(along, 4)) - (ease * 0.9f);
                return new Vector3(-MathF.Sin(angle) * reach, tie - 0.02f + up, MathF.Cos(angle) * reach);
            },
            (_, _) => bind);
        Sheet cloth = sculpt.Wrap(new Shell(frill, 0, 1, 12, 72, canvas) { Thickness = 0.014f, Lining = worn.Lit(-0.35f) });
        cloth.Light((_, along, turn) => (0.45f * MathF.Cos(turn * 12 * MathF.Tau)) - (0.6f * Mathf.SmoothStep(0.45f, 0, along)));
        cloth.Trim(worn, 0.016f, Edges.End, 0.7f);

        for (int coil = 0; coil < 4; coil++)
        {
            Vector3 facing = new Vector3(0.09f * MathF.Sin(coil * 2.1f), 1, 0.09f * MathF.Cos(coil * 1.7f)).Normalized();
            sculpt.Hoop(red, bind, new Vector3(0, tie - 0.034f + (coil * 0.024f), 0), facing, 0.083f, 0.0165f, 1, 34, 9).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 16) + (turn * 2)) * MathF.Tau));
        }

        sculpt.Ball(red, bind, new Vector3(0, tie, 0.105f), new Vector3(0.04f, 0.036f, 0.032f), null, 16).Light((across, along, _) => 0.5f * MathF.Sin((across * 160) + (along * 22)));

        foreach (int[] end in Ends)
        {
            Vector3 first = Place(end[0]);
            Vector3 second = Place(end[1]);
            Vector3 third = Place(end[2]);
            Vector3 start = new(first.X * 0.2f, tie, 0.112f);
            Vector3 last = third + ((third - second) * 0.8f);
            Limb cord = Limb.Path(Way(start, first, second, third, last), _ => 0.0145f, Along((0.25f, Neck), (0.5f, end[0]), (0.75f, end[1]), (1, end[2])), Vector3.Right);
            sculpt.Wrap(new Shell(cord, 0, 1, 22, 9, red) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 15) + (turn * 2)) * MathF.Tau));
            Bind tip = Bind.To(end[2]);
            sculpt.Ball(red, tip, last, Vector3.One * 0.025f, null, 12);

            for (int strand = 0; strand < 6; strand++)
            {
                float angle = strand * MathF.Tau / 6;
                Vector3 aside = new(MathF.Sin(angle), 0, MathF.Cos(angle));
                sculpt.Horn(red.Lit(0.15f), tip, [last, last + (aside * 0.02f) + (Vector3.Down * 0.035f), last + (aside * 0.03f) + (Vector3.Down * (0.075f + (0.02f * Roll(strand))))], new Profile((0, 0.012f), (0.5f, 0.01f), (1, 0.002f)), null, 1, 5, 6);
            }
        }

        Func<float, Vector3> Way(params Vector3[] places)
        {
            Profile x = new([.. places.Select((place, index) => (index / (places.Length - 1f), place.X))]);
            Profile y = new([.. places.Select((place, index) => (index / (places.Length - 1f), place.Y))]);
            Profile z = new([.. places.Select((place, index) => (index / (places.Length - 1f), place.Z))]);
            return at => new Vector3(x[at], y[at], z[at]);
        }
    }

    // The rope of three strands, and the hook in the ceiling.
    private void Line(Sculpt sculpt)
    {
        Vector3 bottom = new(0, 1.8f, 0);
        Vector3 top = new(0, 2.86f, 0);
        Func<float, Bind> bones = Along((0.1f, Neck), (1, Rope));
        Limb rope = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float strand = MathF.Abs(MathF.Cos((angle * 1.5f) - (along * 34)));
                float reach = 0.0255f + (0.0095f * strand) + ease;
                return bottom.Lerp(top, along) + new Vector3(-MathF.Sin(angle) * reach, 0, MathF.Cos(angle) * reach);
            },
            (along, _) => bones(along));
        sculpt.Wrap(new Shell(rope, 0, 1, 110, 18, hemp) { IsClosedAtStart = true, IsClosedAtEnd = true })
            .Light((_, along, turn) => (0.85f * MathF.Abs(MathF.Cos((turn * MathF.Tau * 1.5f) - (along * 34)))) - 0.55f + (0.2f * MathF.Sin((turn * 60) + (along * 900))));

        // The rope is laid around an eye of iron and wound up below it.
        Bind swinging = Bind.To(Rope);
        sculpt.Hoop(iron, swinging, new Vector3(0, 2.88f, 0), Vector3.Right, 0.045f, 0.0135f, 1, 28, 10);

        for (int coil = 0; coil < 5; coil++)
        {
            sculpt.Hoop(hemp, swinging, new Vector3(0, 2.735f + (coil * 0.021f), 0), Vector3.Up, 0.038f, 0.0135f, 1, 22, 8).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 9) + (turn * 2)) * MathF.Tau));
        }

        Bind fixture = Bind.To(Hook);
        sculpt.Hoop(iron, fixture, new Vector3(0, 2.95f, 0), Vector3.Back, 0.043f, 0.0145f, 1, 28, 10);
        sculpt.Turned(iron, fixture, new Vector3(0, 2.985f, 0), new Vector3(0, 3.04f, 0), new Profile((0, 0.002f), (0.05f, 0.03f), (0.3f, 0.045f), (0.45f, 0.13f), (0.7f, 0.15f), (0.96f, 0.15f), (1, 0.002f)), null, 1, 16, 30).Ring(0.45f, 0.7f);

        for (int bolt = 0; bolt < 4; bolt++)
        {
            float angle = (bolt + 0.5f) * MathF.Tau / 4;
            sculpt.Ball(brass, fixture, new Vector3(MathF.Sin(angle) * 0.1f, 3.006f, MathF.Cos(angle) * 0.1f), new Vector3(0.017f, 0.012f, 0.017f), null, 10);
        }
    }
}
