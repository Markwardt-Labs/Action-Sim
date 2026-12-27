namespace Markwardt.LingeringSky;

/// <summary>A toller: a tall body bent like a crook, wrapped in torn dusk, that goes on long arms and carries a cracked bell where others have a head.</summary>
internal sealed class TollerBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public TollerBody()
    {
        Hips = Joint(-1, new Vector3(0, 0.95f, -0.15f));
        Spine = Chain(Hips, new(0, 1.02f, -0.17f), new(0, 1.5f, -0.38f), new(0, 2.1f, -0.36f), new(0, 2.55f, -0.08f), new(0, 2.68f, 0.34f));
        Bell = Joint(Spine[4], new Vector3(0, 2.6f, 0.62f));
        Clapper = Joint(Bell, new Vector3(0, 2.32f, 0.62f));
        Arms = [.. Sides.Select(side => Joint(Spine[2], new Vector3(side * 0.33f, 1.98f, -0.32f)))];
        Elbows = [.. Sides.Select((side, index) => Joint(Arms[index], new Vector3(side * 0.74f, 1.22f, -0.34f)))];
        Hands = [.. Sides.Select((side, index) => Joint(Elbows[index], new Vector3(side * 0.66f, 0.2f, 0.4f)))];
        Legs = [.. Sides.Select(side => Joint(Hips, new Vector3(side * 0.18f, 0.88f, -0.16f)))];
        Knees = [.. Sides.Select((side, index) => Joint(Legs[index], new Vector3(side * 0.27f, 0.5f, 0.08f)))];
        Feet = [.. Sides.Select((side, index) => Joint(Knees[index], new Vector3(side * 0.26f, 0.1f, -0.22f)))];
        Rags = [.. Sides.Select(side => Chain(Spine[1], new(side * 0.15f, 1.5f, -0.62f), new(side * 0.2f, 1.08f, -0.78f), new(side * 0.24f, 0.68f, -0.9f)))];
    }

    private readonly Paint dusk = new(new Color(0.34f, 0.27f, 0.54f), 0.1f);
    private readonly Paint deep = new(new Color(0.24f, 0.19f, 0.42f), 0.1f);
    private readonly Paint glowing = new(new Color(0.9f, 0.42f, 0.55f));
    private readonly Paint hide = new(new Color(0.42f, 0.36f, 0.6f), 0.2f);
    private readonly Paint verdigris = new(new Color(0.4f, 0.73f, 0.64f), 0.35f);
    private readonly Paint copper = new(new Color(0.78f, 0.45f, 0.3f), 0.4f);
    private readonly Paint gold = new(new Color(0.9f, 0.66f, 0.26f), 0.4f);
    private readonly Paint wood = new(new Color(0.5f, 0.33f, 0.3f), 0.1f);
    private readonly Paint rose = new(new Color(1, 0.38f, 0.58f), 0, 1);
    private readonly Paint hollow = new(new Color(0.13f, 0.07f, 0.2f));

    /// <summary>The hips, which everything hangs on.</summary>
    public int Hips { get; }

    /// <summary>The back, from the hips up to the end of the neck.</summary>
    public int[] Spine { get; }

    /// <summary>What the bell swings on.</summary>
    public int Bell { get; }

    /// <summary>What the clapper swings on inside of the bell.</summary>
    public int Clapper { get; }

    /// <summary>The shoulders, the left one first.</summary>
    public int[] Arms { get; }

    /// <summary>The elbows.</summary>
    public int[] Elbows { get; }

    /// <summary>The hands it leans on.</summary>
    public int[] Hands { get; }

    /// <summary>Where the legs grow, the left one first.</summary>
    public int[] Legs { get; }

    /// <summary>The knees.</summary>
    public int[] Knees { get; }

    /// <summary>The feet.</summary>
    public int[] Feet { get; }

    /// <summary>The two long rags that hang down its back, the left one first.</summary>
    public int[][] Rags { get; }

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        Profile y = new((0, 0.74f), (0.09f, 0.95f), (0.31f, 1.5f), (0.535f, 2.1f), (0.73f, 2.54f), (0.9f, 2.7f), (1, 2.68f));
        Profile z = new((0, -0.12f), (0.09f, -0.16f), (0.31f, -0.38f), (0.535f, -0.36f), (0.73f, -0.08f), (0.9f, 0.36f), (1, 0.64f));
        Profile wide = new((0, 0.2f), (0.09f, 0.25f), (0.3f, 0.25f), (0.5f, 0.36f), (0.58f, 0.34f), (0.7f, 0.17f), (0.85f, 0.105f), (1, 0.09f));
        Profile deepness = new((0, 0.18f), (0.09f, 0.21f), (0.3f, 0.22f), (0.5f, 0.28f), (0.58f, 0.26f), (0.7f, 0.17f), (0.85f, 0.12f), (1, 0.1f));
        Func<float, Bind> bones = Along((0.13f, Hips), (0.31f, Spine[0]), (0.535f, Spine[1]), (0.73f, Spine[2]), (0.9f, Spine[3]), (1, Spine[4]));
        Limb body = Hull(at => new Vector3(0, y[at], z[at]), at => deepness[at], at => wide[at], at => wide[at], bones, Vector3.Right);
        Sheet skin = sculpt.Wrap(new Shell(body, 0, 1, 54, 32, hide) { IsClosedAtStart = true, IsClosedAtEnd = true });
        skin.Light((_, along, turn) => (0.3f * MathF.Cos((turn * 7 * MathF.Tau) + (along * 5))) + (0.22f * Rough(turn * 14, along * 26)) - (0.3f * Hill(MathF.Sin(along * 58) / 0.25f)));

        for (int hook = 0; hook < 5; hook++)
        {
            float at = 0.44f + (hook * 0.105f);
            Vector3 root = body.At(at, -0.25f, -0.03f);
            Vector3 outward = (body.At(at, -0.25f, 0.1f) - root).Normalized();
            float size = 0.3f - (0.035f * hook);
            sculpt.Horn(copper, bones(at), [root, root + (outward * size * 0.6f) + (Vector3.Up * size * 0.05f), root + (outward * size) + (Vector3.Up * size * 0.45f), root + (outward * size * 0.95f) + (Vector3.Up * size * 0.95f)], new Profile((0, 0.07f), (0.3f, 0.05f), (0.7f, 0.03f), (1, 0.002f)), null, 1, 12, 12)
                .Cover(verdigris, (across, along, _) => (0.55f + (0.3f * Rough(across * 40, along * 9)) - along) * 0.2f, 0.03f)
                .Light((_, along, turn) => (0.3f * Hill((MathF.Abs(turn) - 0.2f) / 0.1f)) + (0.2f * along));
        }

        Cloak(sculpt, body, bones);
        Ring(sculpt);

        for (int index = 0; index < 2; index++)
        {
            Arm(sculpt, index);
            Leg(sculpt, index);
            Rag(sculpt, index);
        }
    }

    // A long skirt and a short cape over it, both torn into tongues at the hem, with the last light of the day in their edges.
    private void Cloak(Sculpt sculpt, Limb body, Func<float, Bind> bones)
    {
        foreach ((float top, float low, float wide, int tongues, float ease, Paint paint) in new[] { (0.42f, -0.02f, 0.2f, 9, 0.03f, deep), (0.68f, 0.42f, 0.2f, 11, 0.055f, dusk) })
        {
            float Hem(float turn)
            {
                float place = (turn + 0.5f) * tongues;
                float within = Mathf.PosMod(place, 1);
                float tongue = MathF.Pow(MathF.Sin(MathF.PI * within), 0.8f);
                return (0.1f + (0.07f * Roll((int)place + (tongues * 3)))) * tongue;
            }

            Limb cloth = new(
                (along, turn, outward) =>
                {
                    float at = Mathf.Lerp(top, low - Hem(turn), along);
                    float fold = 0.5f + (0.5f * MathF.Cos(turn * tongues * MathF.Tau));
                    float flare = ease + (wide * MathF.Pow(along, 1.5f)) - (0.075f * along * fold) + outward;
                    Vector3 place = body.At(MathF.Max(at, 0), turn, flare);
                    return at < 0 ? place + new Vector3(0, at * 2.7f, 0) : place;
                },
                (along, turn) => bones(MathF.Max(Mathf.Lerp(top, low - Hem(turn), along), 0)));
            Sheet sheet = sculpt.Wrap(new Shell(cloth, 0, 1, 26, tongues * 10, paint) { Thickness = 0.02f, Lining = deep.Lit(-0.5f) });
            sheet.Cover(glowing, (across, along, turn) => (along - 0.78f + (0.08f * Rough(turn * 60, along * 6))) * sheet.Pace, 0.3f);
            sheet.Light((_, along, turn) => (-0.55f * along * MathF.Cos(turn * tongues * MathF.Tau)) + (0.2f * Rough(turn * 50, along * 7)));
            sheet.Trim(glowing.Lit(0.35f), 0.012f, Edges.End, 0.5f);

            if (paint == deep)
            {
                sheet.Shadow(0, 0.4f, 0.6f);
            }
        }

        // What holds the cape together at the neck.
        sculpt.Hoop(copper, bones(0.68f), body.At(0.68f, 0).Lerp(body.At(0.68f, 0.5f), 0.5f), body.At(0.71f, 0).Lerp(body.At(0.71f, 0.5f), 0.5f) - body.At(0.68f, 0).Lerp(body.At(0.68f, 0.5f), 0.5f), 0.225f, 0.034f, 1.2f, 44, 12)
            .Cover(verdigris, (across, along, _) => (0.1f + (0.6f * Rough(along * 14, across * 30))) * 0.05f, 0.015f);
    }

    // The beam it carries and the bell that swings on it: green with age, bright along the lip, with two slits to look out of and a crack from the lip up through one of them.
    private void Ring(Sculpt sculpt)
    {
        Bind hook = Bind.To(Spine[4]);
        Bind swing = Bind.To(Bell);
        Vector3 middle = Place(Bell);
        Sheet beam = sculpt.Turned(wood, hook, middle + new Vector3(-0.44f, 0.05f, 0), middle + new Vector3(0.44f, 0.05f, 0), new Profile((0, 0.07f), (0.03f, 0.085f), (0.3f, 0.095f), (0.5f, 0.115f), (0.7f, 0.095f), (0.97f, 0.085f), (1, 0.07f)), Vector3.Up, 1.15f, 26, 20);
        beam.Light((across, along, _) => 0.4f * Rough(across * 55, along * 5));

        foreach (float at in new[] { 0.09f, 0.3f, 0.7f, 0.91f })
        {
            beam.Band(gold, at - 0.028f, at + 0.028f).Ring(at - 0.028f, 1).Ring(at + 0.028f, 1);

            for (int stud = 0; stud < 6; stud++)
            {
                beam.Stud(gold.Lit(0.4f), stud / 6f, new Vector2(0, at), 0.011f);
            }
        }

        sculpt.Hoop(gold, swing, middle + new Vector3(0, -0.12f, 0), Vector3.Back, 0.085f, 0.032f, 1, 30, 10);
        Profile girth = new((0, 0.03f), (0.03f, 0.16f), (0.08f, 0.225f), (0.17f, 0.262f), (0.32f, 0.29f), (0.5f, 0.325f), (0.68f, 0.375f), (0.83f, 0.445f), (0.93f, 0.52f), (0.98f, 0.558f), (1, 0.56f));
        Limb bell = new((along, turn, ease) => middle + new Vector3(MathF.Sin(turn * MathF.Tau) * (girth[along] + ease), -0.18f - (0.96f * along), MathF.Cos(turn * MathF.Tau) * (girth[along] + ease)), (_, _) => swing);
        Sheet bronze = sculpt.Wrap(new Shell(bell, 0, 1, 48, 64, verdigris) { Thickness = 0.05f, Lining = hollow });
        bronze.Cover(copper, (across, along, turn) => (Rough(turn * 24, along * 9) - 0.38f + (0.5f * Hill((along - 0.12f) / 0.1f)) + (0.35f * Hill((along - 0.78f) / 0.05f))) * 0.08f, 0.02f)
            .Light((_, along, turn) => (0.18f * Rough(turn * 40, along * 22)) - (0.26f * MathF.Max(Rough((turn * 34) + 5, along * 2.2f), 0)) + (0.3f * Hill((along - 0.36f) / 0.13f)) - (0.3f * Hill((along - 0.75f) / 0.06f)))
            .Band(gold, 0.9f, 1).Band(gold, 0.15f, 0.185f).Band(gold, 0.62f, 0.645f).Band(gold, 0.735f, 0.755f)
            .Ring(0.9f, 1).Ring(0.15f, 1).Ring(0.185f, 1).Ring(0.62f, 1).Ring(0.645f, 1).Ring(0.735f, 0.9f).Ring(0.755f, 0.9f)
            .Light((_, along, turn) => (0.45f * Hill((along - 0.945f) / 0.02f)) - (0.35f * Hill((along - 0.99f) / 0.015f)) + (along > 0.9f ? 0.25f * MathF.Sin(turn * MathF.Tau * 3) : 0));

        // A row of waves is cast into the band between the two narrow ones.
        for (int wave = 0; wave < 16; wave++)
        {
            bronze.Line(gold, wave / 16f, 0.014f, [new(-0.05f, 0.7f), new(-0.02f, 0.675f), new(0.02f, 0.705f), new(0.05f, 0.68f)]);
        }

        foreach (int side in Sides)
        {
            float slant = side * 0.34f;
            Patch(sculpt, bell, hollow, new Vector2(side * 0.082f, 0.43f), new Vector2(0.1f, 0.05f), slant, 0.35f, 0.004f).Light((_, along, _) => 0.3f * Hill((along - 0.97f) / 0.04f));
            Patch(sculpt, bell, rose, new Vector2(side * 0.08f, 0.435f), new Vector2(0.07f, 0.03f), slant, 0.35f, 0.01f).Light((_, along, _) => 0.7f * (1 - along));
        }

        // The crack: dark along its edges, with the sound still glowing in it.
        (float At, float Turn)[] way = [(0.3f, 0.128f), (0.38f, 0.098f), (0.46f, 0.112f), (0.55f, 0.07f), (0.63f, 0.088f), (0.72f, 0.05f), (0.8f, 0.066f), (0.88f, 0.03f), (1.01f, 0.044f)];
        float Turn(float along)
        {
            int next = 1;

            while (next < way.Length - 1 && way[next].At < along)
            {
                next++;
            }

            return Mathf.Lerp(way[next - 1].Turn, way[next].Turn, Math.Clamp((along - way[next - 1].At) / (way[next].At - way[next - 1].At), 0, 1));
        }

        foreach ((Paint paint, float half, float lift) in new[] { (hollow, 0.0125f, 0.0035f), (rose, 0.0065f, 0.007f) })
        {
            sculpt.Wrap(new Shell(bell, 0.3f, 1, 48, 4, paint) { Ease = (_, _) => lift, Span = along => (Turn(along) - (half * Grow(along)), Turn(along) + (half * Grow(along))) });
        }

        float Grow(float along)
            => (0.12f + (1.1f * Mathf.SmoothStep(0.3f, 1, along))) * (0.85f + (0.3f * MathF.Sin(along * 57)));

        Bind tongue = Bind.To(Clapper);
        Vector3 top = Place(Clapper);
        sculpt.Turned(copper, tongue, top, top + new Vector3(0, -0.8f, 0), new Profile((0, 0.025f), (1, 0.03f)), null, 1, 4, 10);
        sculpt.Ball(gold, tongue, top + new Vector3(0, -0.8f, 0), new Vector3(0.12f, 0.085f, 0.12f), null, 20).Band(copper, 0.42f, 0.58f).Ring(0.42f, 1).Ring(0.58f, 1);
        sculpt.Ball(rose, tongue, top + new Vector3(0, -0.92f, 0), new Vector3(0.078f, 0.1f, 0.078f), null, 18).Dab(0.6f, 0, new Vector2(0, 0.5f), new Vector2(0.06f, 0.3f));
    }

    private void Arm(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        Vector3 shoulder = Place(Arms[index]);
        Vector3 elbow = Place(Elbows[index]);
        Vector3 wrist = Place(Hands[index]);
        float bend = 0.44f;
        Vector3 start = shoulder - new Vector3(side * 0.16f, -0.02f, 0);
        Vector3 Way(float at)
            => at < bend ? start.Lerp(elbow, at / bend) : elbow.Lerp(wrist, (at - bend) / (1 - bend));
        Profile thick = new((0, 0.15f), (0.12f, 0.155f), (0.3f, 0.105f), (bend, 0.1f), (0.6f, 0.125f), (0.82f, 0.09f), (1, 0.082f));
        Limb arm = Hull(at => ((Way(at - 0.04f) + Way(at) + Way(at + 0.04f)) / 3).Lerp(Way(at), at is < 0.05f or > 0.95f ? 1 : 0), at => thick[at], at => thick[at], at => thick[at], Along((0.08f, Spine[2]), (bend, Arms[index]), (1, Elbows[index])), Vector3.Back);
        Sheet sheet = sculpt.Wrap(new Shell(arm, 0, 1, 42, 20, hide) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Light((_, along, turn) => (0.32f * MathF.Cos((turn * 4 * MathF.Tau) + (along * 11))) + (0.22f * Rough(turn * 10, along * 30))).Shadow(0.05f, 0.3f, 0.5f);
        Bind fore = Bind.To(Elbows[index]);

        foreach ((float at, float radius, float girth) in new[] { (0.7f, 0.118f, 0.03f), (0.94f, 0.1f, 0.036f) })
        {
            sculpt.Hoop(copper, fore, Way(at), wrist - elbow, radius, girth, 1.5f, 32, 10).Cover(verdigris, (across, along, _) => (0.15f + (0.7f * Rough(along * 9, (across * 30) + side))) * 0.05f, 0.015f);
        }

        Bind hand = Bind.To(Hands[index]);
        sculpt.Ball(hide, hand, wrist + new Vector3(0, -0.02f, 0.02f), new Vector3(0.125f, 0.105f, 0.14f), null, 20);

        for (int finger = 0; finger < 4; finger++)
        {
            float angle = finger < 3 ? ((finger - 1) * 0.55f) + (side * 0.1f) : side * -1.5f;
            Vector3 ahead = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            Vector3 root = wrist + (ahead * 0.06f) + new Vector3(0, -0.02f, 0.02f);
            float size = finger < 3 ? 0.36f : 0.25f;
            sculpt.Horn(hide, hand, [root, root + (ahead * size * 0.45f) + (Vector3.Up * 0.035f), (root + (ahead * size * 0.85f)) with { Y = 0.075f }, (root + (ahead * size * 1.05f)) with { Y = 0.012f }], new Profile((0, 0.07f), (0.45f, 0.056f), (0.8f, 0.044f), (1, 0.012f)), Vector3.Up, 1, 16, 14)
                .Cover(copper, (_, along, _) => (along - 0.74f) * 0.4f, 0.02f)
                .Light((_, along, turn) => (0.3f * Hill(turn / 0.12f)) - (0.4f * Hill((along - 0.42f) / 0.03f)) - (0.4f * Hill((along - 0.73f) / 0.02f)));
        }
    }

    private void Leg(Sculpt sculpt, int index)
    {
        Vector3 hip = Place(Legs[index]);
        Vector3 knee = Place(Knees[index]);
        Vector3 ankle = Place(Feet[index]);
        float bend = 0.48f;
        Profile thick = new((0, 0.14f), (0.25f, 0.13f), (bend, 0.09f), (0.75f, 0.075f), (1, 0.07f));
        Limb leg = Hull(at => at < bend ? hip.Lerp(knee, at / bend) : knee.Lerp(ankle, (at - bend) / (1 - bend)), at => thick[at], at => thick[at], at => thick[at], Along((bend, Legs[index]), (1, Knees[index])), Vector3.Back);
        sculpt.Wrap(new Shell(leg, 0, 1, 26, 16, hide) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, turn) => (0.3f * MathF.Cos((turn * 4 * MathF.Tau) + (along * 8))) + (0.2f * Rough(turn * 10, along * 20)));
        Bind foot = Bind.To(Feet[index]);
        sculpt.Ball(hide.Lit(-0.2f), foot, ankle + new Vector3(0, -0.02f, 0.05f), new Vector3(0.12f, 0.085f, 0.17f), null, 18);

        foreach (float across in new[] { -0.07f, 0, 0.07f })
        {
            Vector3 root = ankle + new Vector3(across, -0.04f, 0.15f);
            sculpt.Horn(copper, foot, [root, root + new Vector3(across * 0.4f, 0, 0.09f), (root + new Vector3(across * 0.8f, 0, 0.17f)) with { Y = 0.012f }], new Profile((0, 0.04f), (0.5f, 0.032f), (1, 0.003f)), null, 1, 8, 10);
        }
    }

    private void Rag(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        int[] rag = Rags[index];
        Vector3 at = Place(rag[0]);
        Vector3 tip = Place(rag[2]) + new Vector3(side * 0.04f, -0.36f, -0.1f);
        Func<float, Bind> bones = Along((0.34f, rag[0]), (0.68f, rag[1]), (1, rag[2]));
        Fin(sculpt, deep, glowing, (along, _) => Bind.To(Spine[1]).Mix(bones(along), Mathf.SmoothStep(0, 0.12f, along)), share => at + new Vector3((share - 0.5f) * 0.26f, 0.2f, 0.12f), share => tip + new Vector3((share - 0.5f) * 0.34f, 0.12f * MathF.Sin(share * 9), 0), 4, 0.035f, 0.28f, 0.03f);
    }
}
