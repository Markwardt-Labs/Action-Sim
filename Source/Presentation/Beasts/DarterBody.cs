namespace Markwardt.LingeringSky;

/// <summary>A darter: long and low like a pike made of dusk, with eyes like lanterns, a row of lit windows down its flank and fins of ember.</summary>
internal sealed class DarterBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public DarterBody()
    {
        Trunk = Joint(-1, new Vector3(0, 0.36f, 0));
        Chest = Joint(Trunk, new Vector3(0, 0.36f, 0.24f));
        Head = Joint(Chest, new Vector3(0, 0.36f, 0.45f));
        Jaw = Joint(Head, new Vector3(0, 0.29f, 0.53f));
        Tail = Chain(Trunk, new(0, 0.36f, -0.14f), new(0, 0.365f, -0.36f), new(0, 0.375f, -0.58f), new(0, 0.385f, -0.77f));
        Fins = [.. Sides.Select(side => Joint(Chest, new Vector3(side * 0.12f, 0.27f, 0.2f)))];
    }

    private readonly Paint back = new(new Color(0.29f, 0.25f, 0.55f), 0.3f);
    private readonly Paint flank = new(new Color(0.5f, 0.42f, 0.78f), 0.3f);
    private readonly Paint belly = new(new Color(0.86f, 0.78f, 0.88f), 0.2f);
    private readonly Paint ember = new(new Color(1, 0.72f, 0.26f), 0, 1);
    private readonly Paint fin = new(new Color(0.72f, 0.2f, 0.42f), 0.1f, 0.25f);
    private readonly Paint hem = new(new Color(1, 0.6f, 0.42f));
    private readonly Paint mouth = new(new Color(0.86f, 0.28f, 0.42f));
    private readonly float from = -0.84f;
    private readonly float to = 0.96f;

    /// <summary>The middle of the body, which everything hangs on.</summary>
    public int Trunk { get; }

    /// <summary>Where the front fins sit.</summary>
    public int Chest { get; }

    /// <summary>The head with the upper jaw.</summary>
    public int Head { get; }

    /// <summary>The lower jaw.</summary>
    public int Jaw { get; }

    /// <summary>The tail, from the body to its fin.</summary>
    public int[] Tail { get; }

    /// <summary>The front fins, the left one first.</summary>
    public int[] Fins { get; }

    /// <summary>Where its left eye is at rest, seen from the head.</summary>
    public Vector3 Eye { get; } = new(0.105f, 0.085f, 0.11f);

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        Profile wide = new((0, 0.022f), (0.13f, 0.055f), (0.3f, 0.11f), (0.46f, 0.148f), (0.6f, 0.155f), (0.71f, 0.148f), (0.79f, 0.132f), (0.86f, 0.098f), (0.93f, 0.086f), (0.975f, 0.066f), (1, 0.02f));
        Profile over = new((0, 0.045f), (0.13f, 0.085f), (0.3f, 0.14f), (0.46f, 0.178f), (0.6f, 0.18f), (0.71f, 0.162f), (0.79f, 0.122f), (0.86f, 0.07f), (0.93f, 0.045f), (0.975f, 0.034f), (1, 0.012f));
        Profile under = new((0, 0.045f), (0.13f, 0.08f), (0.3f, 0.128f), (0.46f, 0.165f), (0.6f, 0.168f), (0.7f, 0.14f), (0.76f, 0.085f), (0.86f, 0.036f), (0.93f, 0.026f), (0.975f, 0.02f), (1, 0.01f));
        Profile height = new((0, 0.385f), (0.3f, 0.368f), (0.6f, 0.36f), (0.8f, 0.352f), (1, 0.333f));
        float Share(float z) => (z - from) / (to - from);
        Func<float, Bind> spine = Along((Share(-0.77f), Tail[3]), (Share(-0.58f), Tail[2]), (Share(-0.36f), Tail[1]), (Share(-0.14f), Tail[0]), (Share(0.24f), Trunk), (Share(0.45f), Chest), (1, Head));
        Limb trunk = Hull(at => new Vector3(0, height[at], Mathf.Lerp(from, to, at)), at => wide[at], at => over[at], at => under[at], spine, Vector3.Up, 0.05f);
        Sheet skin = sculpt.Wrap(new Shell(trunk, 0, 1, 56, 36, flank) { IsClosedAtStart = true, IsClosedAtEnd = true });
        skin.Cover(back, (across, along, turn) => (0.17f + (0.02f * MathF.Sin(along * 34)) - MathF.Abs(turn)) * skin.Girth(along), 0.07f);
        skin.Cover(belly, (_, along, turn) => (MathF.Abs(turn) - 0.33f) * skin.Girth(along), 0.07f);
        skin.Light((across, along, turn) => Scale(across, -along * skin.Pace, 0.062f) * 0.85f * Mathf.SmoothStep(0.72f, 0.62f, along) * Mathf.SmoothStep(0.4f, 0.3f, MathF.Abs(turn)));
        skin.Light((_, along, turn) => 0.35f * MathF.Cos(along * 130) * Mathf.SmoothStep(0.36f, 0.42f, MathF.Abs(turn)) * Mathf.SmoothStep(0.74f, 0.66f, along));

        // The plates of the head: the gill cover, a line from the eye to the nose and the roof of the mouth, which shows when it opens.
        foreach (int side in Sides)
        {
            float turn = side * 0.25f;
            skin.Follow(skin.Draw([new(-0.15f, 0.71f), new(-0.05f, 0.675f), new(0.06f, 0.68f), new(0.14f, 0.72f)], true), turn, 0.07f, (aside, _) => (0.45f * Hill((aside - 0.02f) / 0.013f)) - (0.95f * Hill(aside / 0.008f)));
            skin.Follow(skin.Draw([new(side * -0.03f, 0.84f), new(side * -0.02f, 0.92f), new(side * 0.01f, 0.985f)], true), turn, 0.05f, (aside, _) => (0.35f * Hill((MathF.Abs(aside) - 0.012f) / 0.007f)) - (0.6f * Hill(aside / 0.006f)));
        }

        skin.Cover(mouth, (_, along, turn) => MathF.Min((MathF.Abs(turn) - 0.3f) * skin.Girth(along), (along - 0.775f) * skin.Pace), 0.006f);
        skin.Light((_, along, turn) => MathF.Abs(turn) > 0.3f && along > 0.77f ? 0.35f * MathF.Cos(along * 210) : 0);
        skin.Dab(0.35f, 0, new Vector2(0, 0.62f), new Vector2(0.12f, 0.2f));

        Profile chin = new((0, 0.05f), (0.12f, 0.1f), (0.4f, 0.092f), (0.75f, 0.078f), (0.94f, 0.05f), (1, 0.014f));
        Profile deep = new((0, 0.045f), (0.15f, 0.062f), (0.5f, 0.045f), (0.85f, 0.03f), (1, 0.01f));
        Limb jaw = Hull(at => new Vector3(0, Mathf.Lerp(0.283f, 0.305f, at), Mathf.Lerp(0.47f, 0.945f, at)), at => chin[at], _ => 0.012f, at => deep[at], Along((0.05f, Head), (1, Jaw)), Vector3.Up);
        Sheet lower = sculpt.Wrap(new Shell(jaw, 0, 1, 22, 24, belly) { IsClosedAtStart = true, IsClosedAtEnd = true });
        lower.Cover(flank, (_, along, turn) => (0.31f - MathF.Abs(turn)) * lower.Girth(along), 0.02f);
        lower.Cover(mouth, (_, along, turn) => (0.215f - MathF.Abs(turn)) * lower.Girth(along), 0.004f);
        lower.Light((_, along, turn) => MathF.Abs(turn) < 0.2f ? -0.35f * Hill(turn / 0.06f) : 0.3f * MathF.Cos(along * 40) * Hill((MathF.Abs(turn) - 0.45f) / 0.08f));
        Teeth(sculpt, trunk, jaw);

        for (int light = 0; light < 7; light++)
        {
            float along = 0.6f - (light * 0.078f);
            float size = 0.019f - (light * 0.0017f);

            foreach (int side in Sides)
            {
                Vector3 place = trunk.At(along, side * 0.27f);
                Bind bind = spine(along);
                sculpt.Ball(back.Lit(-0.5f), bind, place, new Vector3(0.008f, size * 1.5f, size * 1.5f), null, 14);
                sculpt.Ball(ember, bind, place + new Vector3(side * 0.005f, 0, 0), new Vector3(0.011f, size, size), null, 12);
            }
        }

        foreach (int side in Sides)
        {
            LookOut(sculpt, side);
            Vector3 grow = Place(Fins[side > 0 ? 0 : 1]);
            Bind chest = Bind.To(Chest);
            Bind blade = Bind.To(Fins[side > 0 ? 0 : 1]);
            Fin(sculpt, fin, hem, (along, _) => chest.Mix(blade, Mathf.SmoothStep(0, 0.12f, along)), share => grow + new Vector3(side * -0.02f, 0.02f - (0.03f * share), 0.05f - (0.13f * share)), share => grow + new Vector3(side * (0.4f - (0.16f * share)), -0.235f + (0.03f * share), -0.04f - (0.34f * share)), 5, 0.034f, 0.2f, 0.025f);
        }

        // The fins stand far back, as they do on whatever lies in wait and starts from standing.
        Func<float, Bind> along2 = spine;
        Fin(sculpt, fin, hem, (_, share) => along2(Mathf.Lerp(0.38f, 0.12f, share)), share => trunk.At(Mathf.Lerp(0.42f, 0.13f, share), 0, -0.02f), share => new Vector3(0, 0.75f - (0.13f * share), Mathf.Lerp(-0.2f, -0.76f, share)), 6, 0.036f, 0.18f);
        Fin(sculpt, fin, hem, (_, share) => along2(Mathf.Lerp(0.34f, 0.12f, share)), share => trunk.At(Mathf.Lerp(0.38f, 0.13f, share), 0.5f, -0.02f), share => new Vector3(0, 0.1f + (0.08f * share), Mathf.Lerp(-0.34f, -0.74f, share)), 5, 0.034f, 0.18f);
        Bind root = Bind.To(Tail[2]);
        Bind tip = Bind.To(Tail[3]);

        foreach (int side in Sides)
        {
            Fin(sculpt, fin, hem, (along, _) => root.Mix(tip, Mathf.SmoothStep(-0.1f, 0.25f, along)), share => new Vector3(0, 0.385f + (side * (0.05f - (0.055f * share))), -0.78f - (0.03f * share)), share => new Vector3(0, 0.385f + (side * (0.31f - (0.27f * share))), -1.14f + (0.2f * share * share)), 4, 0.04f, 0.16f);
        }
    }

    // An eye like a lantern: a bright globe behind a slit, in a socket with a heavy brow that gives it a scowl.
    private void LookOut(Sculpt sculpt, int side)
    {
        Bind head = Bind.To(Head);
        Vector3 middle = Place(Head) + (Eye with { X = side * Eye.X });
        Vector3 facing = new Vector3(side, 0.28f, 0.42f).Normalized();
        Basis turned = Basis.LookingAt(-facing, Vector3.Up);
        sculpt.Ball(back.Lit(-0.75f), head, middle - (facing * 0.018f), new Vector3(0.076f, 0.074f, 0.045f), turned, 22);
        sculpt.Ball(ember, head, middle, new Vector3(0.056f, 0.056f, 0.05f), turned, 24)
            .Cover(new Paint(new Color(1, 0.93f, 0.62f)), (across, along, _) => 0.035f - new Vector2(across, (along - 0.5f) * 0.16f).Length(), 0.03f)
            .Cover(new Paint(new Color(0.24f, 0.07f, 0.16f)), (across, along, _) => (0.0125f * (1 - MathF.Pow((along - 0.5f) / 0.33f, 2))) - MathF.Abs(across), 0.003f)
            .Cover(new Paint(new Color(1, 1, 0.95f)), (across, along, _) => 0.0095f - new Vector2(across + 0.017f, (along - 0.64f) * 0.16f).Length(), 0.003f);
        sculpt.Hoop(back.Lit(0.15f), head, middle + (facing * 0.004f), facing, 0.066f, 0.0145f, 1, 32, 10);
        Vector3 up = turned.Y;
        Vector3 ahead = new Vector3(0, 0, 1) - (facing * facing.Z);
        sculpt.Horn(back, head, [middle - (ahead * 0.13f) + (up * 0.07f) - (facing * 0.02f), middle - (ahead * 0.03f) + (up * 0.076f) + (facing * 0.022f), middle + (ahead * 0.085f) + (up * 0.028f) + (facing * 0.014f)], new Profile((0, 0.004f), (0.35f, 0.026f), (0.7f, 0.023f), (1, 0.006f)), up, 0.62f).Light((_, along, turn) => 0.35f * Hill(turn / 0.12f));
    }

    private void Teeth(Sculpt sculpt, Limb upper, Limb lower)
    {
        Paint ivory = new(new Color(0.97f, 0.93f, 0.84f), 0.2f);
        Sheet? sheet = null;

        for (int tooth = 0; tooth < 5; tooth++)
        {
            foreach (int side in Sides)
            {
                float along = 0.835f + (tooth * 0.032f);
                Vector3 top = upper.At(along, side * 0.3f, -0.006f);
                float size = 0.04f - (0.004f * tooth);
                sheet = sculpt.Horn(ivory, Bind.To(Head), [top, top + new Vector3(side * 0.004f, -size * 0.55f, 0.002f), top + new Vector3(0, -size, 0.008f)], new Profile((0, 0.0085f), (0.5f, 0.006f), (1, 0.001f)), null, 1, 4, 7, sheet);
                Vector3 low = lower.At(0.42f + (tooth * 0.125f), side * 0.2f, -0.008f);
                sheet = sculpt.Horn(ivory, Bind.To(Jaw), [low, low + new Vector3(side * 0.005f, size * 0.5f, 0.002f), low + new Vector3(side * 0.003f, size * 0.9f, 0.006f)], new Profile((0, 0.008f), (0.5f, 0.0055f), (1, 0.001f)), null, 1, 4, 7, sheet);
            }
        }
    }
}
