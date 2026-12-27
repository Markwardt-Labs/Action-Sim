namespace Markwardt.LingeringSky;

/// <summary>A longjaw: a great darter that has left the water, with a lower jaw longer than the upper one, plates of bone down its back, two fins it walks on and torn ones that trail behind it.</summary>
internal sealed class LongjawBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public LongjawBody()
    {
        Trunk = Joint(-1, new Vector3(0, 0.42f, -0.02f));
        Chest = Joint(Trunk, new Vector3(0, 0.48f, 0.26f));
        Head = Joint(Chest, new Vector3(0, 0.56f, 0.52f));
        Jaw = Joint(Head, new Vector3(0, 0.47f, 0.58f));
        Tail = Chain(Trunk, new(0, 0.36f, -0.3f), new(0, 0.31f, -0.58f), new(0, 0.3f, -0.85f), new(0, 0.32f, -1.1f), new(0, 0.35f, -1.32f));
        Arms = [.. Sides.Select(side => Joint(Chest, new Vector3(side * 0.26f, 0.42f, 0.3f)))];
        Hands = [.. Sides.Select((side, index) => Joint(Arms[index], new Vector3(side * 0.6f, 0.12f, 0.36f)))];
        Ribbons = [.. Sides.Select(side => Chain(Tail[0], new(side * 0.2f, 0.36f, -0.36f), new(side * 0.36f, 0.3f, -0.62f), new(side * 0.44f, 0.24f, -0.88f)))];
    }

    private readonly Paint back = new(new Color(0.15f, 0.27f, 0.44f), 0.35f);
    private readonly Paint flank = new(new Color(0.24f, 0.48f, 0.6f), 0.35f);
    private readonly Paint belly = new(new Color(0.88f, 0.84f, 0.76f), 0.2f);
    private readonly Paint bone = new(new Color(0.93f, 0.84f, 0.66f), 0.25f);
    private readonly Paint ivory = new(new Color(0.98f, 0.95f, 0.86f), 0.3f);
    private readonly Paint mint = new(new Color(0.42f, 1, 0.82f), 0, 1);
    private readonly Paint fin = new(new Color(0.2f, 0.24f, 0.52f), 0.15f, 0.2f);
    private readonly Paint hem = new(new Color(0.42f, 0.95f, 0.86f));
    private readonly Paint mouth = new(new Color(0.78f, 0.22f, 0.4f));
    private readonly float from = -1.38f;
    private readonly float to = 1.22f;

    /// <summary>The middle of the body, which everything hangs on.</summary>
    public int Trunk { get; }

    /// <summary>The shoulders.</summary>
    public int Chest { get; }

    /// <summary>The head with the upper jaw.</summary>
    public int Head { get; }

    /// <summary>The lower jaw.</summary>
    public int Jaw { get; }

    /// <summary>The tail, from the body to its fin.</summary>
    public int[] Tail { get; }

    /// <summary>The fins it walks on where they grow, the left one first.</summary>
    public int[] Arms { get; }

    /// <summary>The same fins where they stand on the ground.</summary>
    public int[] Hands { get; }

    /// <summary>The torn fins that trail behind it, the left one first.</summary>
    public int[][] Ribbons { get; }

    /// <summary>Where its left eye is at rest, seen from the head.</summary>
    public Vector3 Eye { get; } = new(0.19f, 0.14f, 0.14f);

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        float Share(float z) => (z - from) / (to - from);
        Profile wide = new((Share(-1.38f), 0.03f), (Share(-1.1f), 0.075f), (Share(-0.7f), 0.15f), (Share(-0.3f), 0.235f), (Share(0), 0.29f), (Share(0.3f), 0.31f), (Share(0.52f), 0.285f), (Share(0.68f), 0.25f), (Share(0.82f), 0.185f), (Share(1), 0.14f), (Share(1.14f), 0.118f), (Share(1.2f), 0.08f), (1, 0.03f));
        Profile over = new((Share(-1.38f), 0.05f), (Share(-1.1f), 0.09f), (Share(-0.7f), 0.165f), (Share(-0.3f), 0.25f), (Share(0), 0.3f), (Share(0.3f), 0.3f), (Share(0.52f), 0.25f), (Share(0.68f), 0.19f), (Share(0.82f), 0.115f), (Share(1), 0.07f), (Share(1.14f), 0.058f), (Share(1.2f), 0.045f), (1, 0.015f));
        Profile under = new((Share(-1.38f), 0.05f), (Share(-1.1f), 0.08f), (Share(-0.7f), 0.14f), (Share(-0.3f), 0.215f), (Share(0), 0.27f), (Share(0.3f), 0.29f), (Share(0.48f), 0.23f), (Share(0.6f), 0.12f), (Share(0.76f), 0.05f), (Share(1), 0.036f), (Share(1.14f), 0.03f), (1, 0.012f));
        Profile height = new((Share(-1.38f), 0.35f), (Share(-1.1f), 0.32f), (Share(-0.7f), 0.3f), (Share(-0.3f), 0.35f), (Share(0), 0.42f), (Share(0.3f), 0.49f), (Share(0.55f), 0.56f), (Share(0.8f), 0.575f), (1, 0.56f));
        Func<float, Bind> spine = Along((Share(-1.32f), Tail[4]), (Share(-1.1f), Tail[3]), (Share(-0.85f), Tail[2]), (Share(-0.58f), Tail[1]), (Share(-0.3f), Tail[0]), (Share(0.24f), Trunk), (Share(0.5f), Chest), (1, Head));
        Limb trunk = Hull(at => new Vector3(0, height[at], Mathf.Lerp(from, to, at)), at => wide[at], at => over[at], at => under[at], spine, Vector3.Up, 0.06f);
        Sheet skin = sculpt.Wrap(new Shell(trunk, 0, 1, 64, 44, flank) { IsClosedAtStart = true, IsClosedAtEnd = true });
        Dress(skin);
        Bite(sculpt, trunk);

        // Plates of bone stand along the back and lie along both flanks, each hooked over the next.
        Sheet? plates = null;

        for (int plate = 0; plate < 8; plate++)
        {
            float z = 0.44f - (plate * 0.215f);
            float size = 1 - (plate * 0.085f);
            plates = Scute(sculpt, trunk, spine, Share(z), 0, 0.125f * size, plates);

            foreach (int side in Sides)
            {
                if (plate < 7)
                {
                    plates = Scute(sculpt, trunk, spine, Share(z - 0.1f), side * 0.165f, 0.084f * size, plates);
                }
            }
        }

        for (int slit = 0; slit < 3; slit++)
        {
            foreach (int side in Sides)
            {
                float at = Share(0.5f - (slit * 0.075f));
                float tall = 0.075f - (slit * 0.008f);
                Vector3[] way = [.. new[] { -1f, -0.5f, 0, 0.5f, 1 }.Select(step => trunk.At(at - (0.013f * step * step), side * (0.265f - (tall * 0.95f * step)), 0.004f))];
                Bind bind = spine(at);
                sculpt.Horn(back.Lit(-0.7f), bind, way, new Profile((0, 0.004f), (0.5f, 0.022f), (1, 0.004f)), new Vector3(side, 0, 0), 0.5f);
                sculpt.Horn(mint, bind, [.. way.Select(place => place + new Vector3(side * 0.007f, 0, 0))], new Profile((0, 0.002f), (0.12f, 0.004f), (0.5f, 0.0125f), (0.88f, 0.004f), (1, 0.001f)), new Vector3(side, 0, 0), 0.6f);
            }
        }

        for (int index = 0; index < 2; index++)
        {
            Walk(sculpt, index);
            Trail(sculpt, index);
        }

        Fin(sculpt, fin, hem, (_, share) => spine(Mathf.Lerp(Share(-0.42f), Share(-1.3f), share)), share => trunk.At(Mathf.Lerp(Share(-0.4f), Share(-1.32f), share), 0.5f, -0.02f), share => new Vector3(0, 0.02f + (0.06f * share), Mathf.Lerp(-0.62f, -1.5f, share)), 7, 0.04f, 0.3f);
        Bind root = Bind.To(Tail[3]);
        Bind tip = Bind.To(Tail[4]);
        Fin(sculpt, fin, hem, (along, _) => root.Mix(tip, Mathf.SmoothStep(-0.15f, 0.3f, along)), share => new Vector3(0, 0.4f - (0.05f * share), -1.2f - (0.17f * share)), share => new Vector3(0, 0.92f - (0.52f * share), -1.6f - (0.18f * MathF.Sin(MathF.PI * share))), 5, 0.05f, 0.3f);
        Fin(sculpt, fin, hem, (along, _) => root.Mix(tip, Mathf.SmoothStep(-0.15f, 0.3f, along)), share => new Vector3(0, 0.34f + (0.01f * share), -1.24f - (0.13f * share)), share => new Vector3(0, 0.02f + (0.36f * share), -1.52f - (0.12f * MathF.Sin(MathF.PI * share))), 4, 0.045f, 0.3f);
    }

    private void Dress(Sheet skin)
    {
        skin.Cover(back, (across, along, turn) => (0.19f + (0.03f * Rough(along * 22, turn * 5)) - MathF.Abs(turn)) * skin.Girth(along), 0.1f);
        skin.Cover(belly, (_, along, turn) => (MathF.Abs(turn) - 0.345f) * skin.Girth(along), 0.08f);
        skin.Cover(back.Lit(-0.2f), (_, along, turn) => MathF.Min(Rough((along * 40) + 3, turn * 14) - 0.42f, 0.33f - MathF.Abs(turn)) * 0.08f, 0.02f);
        skin.Light((across, along, turn) => 0.85f * Scale(across, -along * skin.Pace, 0.088f) * Mathf.SmoothStep(0.72f, 0.64f, along) * Mathf.SmoothStep(0.4f, 0.33f, MathF.Abs(turn)));
        skin.Light((_, along, turn) => ((0.3f * MathF.Cos(along * 165)) - (0.35f * Hill(MathF.Sin(along * 82.5f) / 0.18f))) * Mathf.SmoothStep(0.36f, 0.4f, MathF.Abs(turn)) * Mathf.SmoothStep(0.72f, 0.66f, along));
        skin.Cover(mouth, (_, along, turn) => MathF.Min((MathF.Abs(turn) - 0.3f) * skin.Girth(along), (along - 0.765f) * skin.Pace), 0.008f);
        skin.Light((_, along, turn) => MathF.Abs(turn) > 0.3f && along > 0.765f ? 0.35f * MathF.Cos(along * 200) : 0);

        foreach (int side in Sides)
        {
            skin.Follow(skin.Draw([new(side * -0.02f, 0.8f), new(side * -0.045f, 0.88f), new(side * -0.01f, 0.985f)], true), side * 0.25f, 0.06f, (aside, _) => (0.35f * Hill((MathF.Abs(aside) - 0.016f) / 0.009f)) - (0.65f * Hill(aside / 0.008f)));
            skin.Follow(skin.Draw([new(side * 0.03f, 0.83f), new(side * 0.03f, 0.98f)], true), 0, 0.05f, (aside, _) => (0.4f * Hill((MathF.Abs(aside) - 0.014f) / 0.008f)) - (0.5f * Hill(aside / 0.007f)));
        }
    }

    // The jaw, which reaches further than the snout above it, and teeth like needles that stand outside of the mouth when it is shut.
    private void Bite(Sculpt sculpt, Limb upper)
    {
        Bind head = Bind.To(Head);
        Bind jaw = Bind.To(Jaw);
        Profile chin = new((0, 0.14f), (0.1f, 0.225f), (0.24f, 0.225f), (0.45f, 0.17f), (0.75f, 0.135f), (0.93f, 0.095f), (1, 0.03f));
        Profile deep = new((0, 0.1f), (0.12f, 0.14f), (0.3f, 0.115f), (0.6f, 0.075f), (0.9f, 0.06f), (1, 0.02f));
        Profile height = new((0, 0.45f), (0.3f, 0.47f), (0.7f, 0.492f), (1, 0.535f));
        Limb lower = Hull(at => new Vector3(0, height[at], Mathf.Lerp(0.46f, 1.4f, at)), at => chin[at], _ => 0.02f, at => deep[at], Along((0.06f, Head), (1, Jaw)), Vector3.Up, 0.04f);
        Sheet sheet = sculpt.Wrap(new Shell(lower, 0, 1, 30, 30, belly) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Cover(flank, (_, along, turn) => (0.35f + (0.02f * MathF.Sin(along * 30)) - MathF.Abs(turn)) * sheet.Girth(along), 0.05f);
        sheet.Cover(back, (_, along, turn) => (0.27f - MathF.Abs(turn)) * sheet.Girth(along), 0.03f);
        sheet.Cover(mouth, (_, along, turn) => (0.212f - MathF.Abs(turn)) * sheet.Girth(along), 0.005f);
        sheet.Light((_, along, turn) => MathF.Abs(turn) < 0.2f ? (-0.45f * Hill(turn / 0.05f)) - (0.5f * Mathf.SmoothStep(0.35f, 0.1f, along)) : 0.3f * MathF.Cos(along * 60) * Hill((MathF.Abs(turn) - 0.45f) / 0.1f));
        sculpt.Horn(bone, jaw, [new(0, 0.49f, 1.32f), new(0, 0.53f, 1.41f), new(0, 0.61f, 1.45f), new(0, 0.7f, 1.42f)], new Profile((0, 0.03f), (0.3f, 0.05f), (0.7f, 0.028f), (1, 0.002f)), Vector3.Back, 0.8f).Light((_, along, turn) => (0.35f * Hill((MathF.Abs(turn) - 0.12f) / 0.07f)) - (0.4f * Mathf.SmoothStep(0.35f, 0, along)));
        Sheet? needles = null;

        for (int tooth = 0; tooth < 8; tooth++)
        {
            foreach (int side in Sides)
            {
                float at = 0.825f + (tooth * 0.021f);
                float size = 0.105f + (0.035f * MathF.Sin((tooth * 2.1f) + 1)) - (0.006f * tooth);
                Vector3 top = upper.At(at, side * 0.285f, -0.01f);

                if (tooth % 2 == 0)
                {
                    needles = sculpt.Horn(ivory, head, [top, top + new Vector3(side * 0.01f, -size * 0.5f, 0.006f), top + new Vector3(side * 0.012f, -size, 0.018f)], new Profile((0, 0.018f), (0.5f, 0.0125f), (1, 0.001f)), null, 1, 6, 9, needles);
                }

                float low = 0.38f + (tooth * 0.075f);
                float long1 = 0.1f + (0.05f * MathF.Sin((tooth * 2.4f) + 2)) + (tooth == 7 ? 0.03f : 0);
                Vector3 foot = lower.At(low, side * 0.225f, -0.014f);
                needles = sculpt.Horn(ivory, jaw, [foot, foot + new Vector3(side * 0.024f, long1 * 0.5f, 0.004f), foot + new Vector3(side * 0.012f, long1, 0.014f)], new Profile((0, 0.016f), (0.5f, 0.011f), (1, 0.001f)), null, 1, 6, 9, needles);
            }
        }

        foreach (int side in Sides)
        {
            Vector3 middle = Place(Head) + (Eye with { X = side * Eye.X });
            Vector3 facing = new Vector3(side, 0.5f, 0.55f).Normalized();
            Basis turned = Basis.LookingAt(-facing, Vector3.Up);
            sculpt.Ball(back.Lit(-0.75f), head, middle - (facing * 0.012f), new Vector3(0.088f, 0.056f, 0.045f), turned, 20);
            sculpt.Ball(mint with { Color = new Color(0.75f, 1, 0.9f) }, head, middle, new Vector3(0.064f, 0.036f, 0.045f), turned, 20)
                .Cover(new Paint(new Color(0.05f, 0.16f, 0.24f)), (across, along, _) => (0.0105f * (1 - MathF.Pow((along - 0.5f) / 0.45f, 2))) - MathF.Abs(across), 0.003f);
            Vector3 ahead = (new Vector3(0, 0, 1) - (facing * facing.Z)).Normalized();
            sculpt.Horn(bone, head, [middle - (ahead * 0.17f) + (turned.Y * 0.09f), middle - (ahead * 0.03f) + (turned.Y * 0.056f) + (facing * 0.034f), middle + (ahead * 0.11f) + (turned.Y * 0.002f) + (facing * 0.018f)], new Profile((0, 0.003f), (0.3f, 0.036f), (0.7f, 0.032f), (1, 0.006f)), turned.Y, 0.6f)
                .Light((_, along, turn) => (0.35f * Hill(turn / 0.12f)) - (0.4f * Hill((MathF.Abs(turn) - 0.4f) / 0.1f)));
        }
    }

    // A plate that lies on the body in front and stands off it behind in a hook.
    private Sheet Scute(Sculpt sculpt, Limb trunk, Func<float, Bind> spine, float at, float turn, float size, Sheet? sheet)
    {
        Vector3 place = trunk.At(at, turn);
        Vector3 up = (trunk.At(at, turn, 0.1f) - place).Normalized();
        Vector3 rear = new Vector3(0, 0, -1) + (up * up.Z);
        Sheet painted = sculpt.Horn(bone, spine(at), [place - (rear * size * 1.05f) - (up * size * 0.2f), place + (up * size * 0.06f), place + (rear * size * 0.9f) + (up * size * 0.5f), place + (rear * size * 1.5f) + (up * size * 1.25f)], new Profile((0, size * 0.1f), (0.22f, size * 0.62f), (0.48f, size * 0.7f), (0.75f, size * 0.36f), (1, size * 0.02f)), up, 0.52f, 12, 14, sheet);

        if (sheet is null)
        {
            painted.Light((_, along, around) => (0.45f * Hill(around / 0.07f)) - (0.5f * Hill((MathF.Abs(around) - 0.3f) / 0.1f)) - (0.45f * Mathf.SmoothStep(0.3f, 0, along)) + (0.3f * MathF.Cos(along * 26) * Hill((along - 0.4f) / 0.3f)) + (0.2f * along));
            painted.Cover(back, (_, along, _) => (0.12f - along) * painted.Pace, 0.04f);
        }

        return painted;
    }

    private void Walk(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        Vector3 shoulder = Place(Arms[index]);
        Vector3 hand = Place(Hands[index]);
        Func<float, Bind> bones = Along((0.12f, Chest), (0.72f, Arms[index]), (1, Hands[index]));
        Profile thick = new((0, 0.15f), (0.2f, 0.165f), (0.5f, 0.115f), (0.8f, 0.08f), (0.94f, 0.062f), (1, 0.03f));
        Vector3 start = shoulder - new Vector3(side * 0.09f, -0.02f, 0);
        Vector3 elbow = shoulder.Lerp(hand, 0.5f) + new Vector3(side * 0.06f, 0.09f, -0.07f);
        Limb arm = Hull(at => start.Lerp(elbow, at).Lerp(elbow.Lerp(hand, at), at), at => thick[at], at => thick[at] * 0.8f, at => thick[at] * 0.8f, bones, Vector3.Up);
        Sheet sheet = sculpt.Wrap(new Shell(arm, 0, 1, 20, 22, flank) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Cover(back, (_, along, turn) => (0.2f - MathF.Abs(turn)) * sheet.Girth(along), 0.06f)
            .Light((across, along, turn) => 0.7f * Scale(across, along * sheet.Pace, 0.066f) * Mathf.SmoothStep(0.45f, 0.35f, MathF.Abs(turn)))
            .Shadow(0, 0.3f, 0.5f);
        Bind palm = Bind.To(Hands[index]);
        Fin(sculpt, fin, hem, (_, _) => palm, share => hand + new Vector3(side * (-0.03f + (0.05f * MathF.Sin(MathF.PI * share))), 0.02f, 0.09f - (0.18f * share)), share =>
        {
            float angle = Mathf.Lerp(-0.15f, 2.6f, share);
            return new Vector3(hand.X + (side * MathF.Sin(angle) * 0.34f), 0.012f, hand.Z + (MathF.Cos(angle) * 0.36f));
        }, 5, 0.075f, 0.32f);

        for (int claw = 0; claw <= 5; claw++)
        {
            float angle = Mathf.Lerp(-0.15f, 2.6f, claw / 5f);
            Vector3 way = new(side * MathF.Sin(angle), 0, MathF.Cos(angle));
            Vector3 knuckle = hand + new Vector3(0, -0.015f, 0);
            sculpt.Horn(bone, palm, [knuckle + (way * 0.03f), knuckle + (way * 0.17f) + (Vector3.Down * 0.02f), (knuckle + (way * 0.4f)) with { Y = 0.012f }], new Profile((0, 0.042f), (0.4f, 0.024f), (1, 0.002f)), null, 1, 8, 9);
        }
    }

    // A torn strip of fin that hangs on the hips and is dragged along.
    private void Trail(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        int[] ribbon = Ribbons[index];
        Vector3 at = Place(ribbon[0]);
        Vector3 tip = Place(ribbon[2]) + new Vector3(side * 0.04f, -0.06f, -0.3f);
        Bind hip = Bind.To(Tail[0]);
        Func<float, Bind> bones = Along((0.3f, ribbon[0]), (0.62f, ribbon[1]), (1, ribbon[2]));
        Fin(sculpt, fin, hem, (along, _) => hip.Mix(bones(along), Mathf.SmoothStep(0, 0.12f, along)), share => at + new Vector3(side * -0.05f, 0.07f - (0.11f * share), 0.1f - (0.16f * share)), share => tip + new Vector3(side * 0.06f * MathF.Sin(MathF.PI * share), 0.16f - (0.3f * share), 0.16f * share), 4, 0.045f, 0.42f, 0.03f);
    }
}
