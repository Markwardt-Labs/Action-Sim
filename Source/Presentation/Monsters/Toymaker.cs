namespace Markwardt.LingeringSky;

/// <summary>
/// Makes the bodies of the monsters that are no humans. Each is put together from rigid parts, every one of which has a number and is
/// laid out around the joint it hangs on, so that whoever moves the body can move them one by one.
/// </summary>
internal sealed class Toymaker
{
    private readonly Grain grain = new();
    private readonly Paint gold = new(new Color(0.9f, 0.66f, 0.26f), 0.4f);
    private readonly Paint rose = new(new Color(1, 0.36f, 0.65f), 0, 1);
    private readonly Paint hollow = new(new Color(0.1f, 0.06f, 0.17f));
    private readonly int[] sides = [1, -1];

    /// <summary>Gets the body of a kind of monster.</summary>
    /// <param name="kind">The kind. Every one that is not known here is a training post.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <returns>The model.</returns>
    public PaintedModel Make(EnemyKind kind, IModelKit kit)
        => kind switch
        {
            EnemyKind.Mote => kit.Painted("Mote", Mote),
            EnemyKind.Wisp => kit.Painted("Wisp", Wisp),
            EnemyKind.Bulwark => kit.Painted("Bulwark", Bulwark, 1024),
            EnemyKind.Darter => kit.Painted("Darter", new DarterBody().Build, 1024),
            EnemyKind.Brood => kit.Painted("Brood", new BroodBody().Build, 2048),
            EnemyKind.Longjaw => kit.Painted("Longjaw", new LongjawBody().Build, 2048),
            EnemyKind.Toller => kit.Painted("Toller", new TollerBody().Build, 2048),
            EnemyKind.Magpie => kit.Painted("Magpie", new MagpieBody().Build, 2048),
            EnemyKind.Sack => kit.Painted("Sack", new SackBody().Build, 1024),
            _ => kit.Painted("Dummy", Dummy)
        };

    /// <summary>Makes a mote: the bud of a flower that hops, with leaves around its foot, ember eyes and a sprout on its head.</summary>
    /// <param name="sculpt">What it is made of: part zero is the body, one and two are the left and the right hand, three and four the feet.</param>
    public void Mote(Sculpt sculpt)
    {
        Paint skin = new(new Color(0.41f, 0.33f, 0.69f), 0.12f);
        Paint leaf = new(new Color(0.25f, 0.21f, 0.49f), 0.12f);
        Paint bloom = new(new Color(0.93f, 0.38f, 0.6f), 0.05f);
        Paint ember = new(new Color(1, 0.76f, 0.28f), 0, 1);
        Bind body = Bind.To(0);
        Profile girth = new((0, 0.02f), (0.03f, 0.13f), (0.08f, 0.225f), (0.17f, 0.305f), (0.28f, 0.346f), (0.42f, 0.36f), (0.55f, 0.336f), (0.68f, 0.266f), (0.8f, 0.166f), (0.9f, 0.084f), (0.97f, 0.036f), (1, 0.004f));
        Limb bud = Limb.Path(along => new Vector3(0, -0.36f + (0.92f * along), 0), along => girth[along], _ => body, Vector3.Back);
        Sheet sheet = sculpt.Wrap(new Shell(bud, 0, 1, 30, 36, skin) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Cover(bloom, (_, along, _) => (along - 0.9f) * sheet.Pace, 0.17f).Dab(0.28f, 0, new Vector2(0, 0.4f), new Vector2(0.24f, 0.24f));

        for (int petal = 0; petal < 6; petal++)
        {
            float turn = (petal + 0.5f) / 6;
            sheet.Follow(sheet.Draw([new(0.05f, 0.42f), new(0.045f, 0.62f), new(0.02f, 0.8f), new(0, 1)], true), turn, 0.05f, (aside, way) => MathF.Min(way * 5, 1) * ((0.3f * Bell((aside - 0.016f) / 0.012f)) - (0.75f * Bell(aside / 0.006f))));
        }

        // Each eye is an almond that rises outward, with a lid that cuts across its top.
        Vector2 middle = new(0.142f, 0.5f);
        float slant = 0.45f;
        float Tall(float across)
            => 0.05f * (1 - MathF.Pow(MathF.Min(MathF.Abs(across) / 0.09f, 1), 2));
        Vector2 Turned(float across, float up, float angle)
            => new((across * MathF.Cos(angle)) + (up * MathF.Sin(angle)), (up * MathF.Cos(angle)) - (across * MathF.Sin(angle)));
        float Inside(float across, float along)
        {
            Vector2 at = Turned(MathF.Abs(across) - middle.X, (along - middle.Y) * sheet.Pace, slant);
            return MathF.Min(MathF.Min(Tall(at.X) - MathF.Abs(at.Y), 0.026f - at.Y), 0.09f - MathF.Abs(at.X));
        }

        sheet.Cover(leaf.Lit(-0.5f), (across, along, _) => Inside(across, along) + 0.013f, 0.003f, 0, (-0.3f, 0.3f), (0.3f, 0.7f));
        sheet.Light((across, along, _) => 0.4f * Bell((Inside(across, along) + 0.024f) / 0.008f), 0, (-0.3f, 0.3f), (0.3f, 0.7f));

        foreach (int side in sides)
        {
            Limb eye = new(
                (along, turn, ease) =>
                {
                    float across = Mathf.Lerp(-0.088f, 0.088f, turn);
                    Vector2 at = Turned(across, Mathf.Lerp(-Tall(across), MathF.Min(Tall(across), 0.026f), along), -slant);
                    float height = middle.Y + (at.Y / sheet.Pace);
                    return bud.At(height, side * (middle.X + at.X) / sheet.Girth(height), 0.004f + ease);
                },
                (_, _) => body);
            sculpt.Wrap(new Shell(eye, 0, 1, 6, 14, ember) { Span = _ => (0, 1) }).Light((_, along, turn) => (0.5f * Bell((along - 0.35f) / 0.3f) * Bell((turn - 0.5f) / 0.3f)) - (0.5f * Mathf.SmoothStep(0.6f, 1, along)));
        }

        Leaves(sculpt, leaf, bud, body, 0.42f, 0.09f, 0.009f, 0.5f);
        Leaves(sculpt, leaf.Lit(0.18f), bud, body, 0.31f, 0.095f, 0.024f, 0);
        Profile blade = new((0, 0.022f), (0.2f, 0.04f), (0.5f, 0.06f), (0.8f, 0.036f), (1, 0.001f));

        foreach (Vector3[] way in new Vector3[][]
        {
            [new(0, 0.5f, 0), new(0.004f, 0.63f, -0.01f), new(0, 0.76f, -0.07f), new(-0.01f, 0.83f, -0.19f)],
            [new(0, 0.49f, 0.01f), new(0.07f, 0.61f, 0.02f), new(0.18f, 0.67f, 0.01f), new(0.29f, 0.62f, -0.03f)],
            [new(0, 0.49f, 0.01f), new(-0.07f, 0.61f, 0.02f), new(-0.18f, 0.67f, 0.01f), new(-0.29f, 0.62f, -0.03f)]
        })
        {
            sculpt.Horn(bloom, body, way, blade, new Vector3(0, 0.6f, 0.8f), 0.24f).Light((_, along, turn) => (0.35f * Bell((MathF.Abs(turn) - 0.13f) / 0.07f)) - (0.6f * Bell(turn / 0.02f)) - (0.35f * Mathf.SmoothStep(0.3f, 0, along)) + (0.25f * along));
        }

        foreach (int side in sides)
        {
            int hand = side > 0 ? 1 : 2;
            Sheet mitten = sculpt.Ball(skin.Lit(0.12f), Bind.To(hand), Vector3.Zero, new Vector3(0.105f, 0.095f, 0.122f), null, 18);
            sculpt.Ball(skin.Lit(0.12f), Bind.To(hand), new Vector3(side * -0.066f, 0.056f, 0.052f), new Vector3(0.042f, 0.052f, 0.046f));

            foreach (float across in new[] { -0.034f, 0.034f })
            {
                mitten.Seam(0, [new(across, 0.66f), new(across, 0.4f)], false, 1);
            }

            Sheet foot = sculpt.Ball(skin.Lit(0.12f), Bind.To(hand + 2), Vector3.Zero, new Vector3(0.112f, 0.07f, 0.16f), null, 20);
            foot.Band(leaf, 0, 0.27f).Ring(0.27f, 0.9f);

            foreach (float across in new[] { -0.036f, 0.036f })
            {
                foot.Seam(0, [new(across, 0.3f), new(across, 0.6f)], false, 1);
            }
        }
    }

    /// <summary>Makes a wisp: a bell of pearl with a spark inside and one eye under a pointed cap, a ring around it and ribbons below.</summary>
    /// <param name="sculpt">What it is made of: part zero is the bell, one the ring and two a ribbon.</param>
    public void Wisp(Sculpt sculpt)
    {
        Paint pearl = new(new Color(0.8f, 0.88f, 0.95f), 0.35f, 0.1f);
        Paint cap = new(new Color(0.34f, 0.28f, 0.6f), 0.2f);
        Paint silk = new(new Color(0.96f, 0.46f, 0.68f));
        Bind body = Bind.To(0);
        Bind ring = Bind.To(1);
        Profile girth = new((0, 0.004f), (0.04f, 0.09f), (0.12f, 0.155f), (0.3f, 0.235f), (0.55f, 0.302f), (0.8f, 0.342f), (0.93f, 0.374f), (1, 0.4f));
        float Lobe(float turn)
            => MathF.Cos(turn * MathF.Tau * 6);
        Limb bell = new(
            (along, turn, ease) =>
            {
                float open = Mathf.SmoothStep(0.55f, 1, along);
                float radius = girth[along] + (0.02f * open * Lobe(turn)) + ease;
                return new Vector3(MathF.Sin(turn * MathF.Tau) * radius, 0.43f - (0.73f * along) - (0.04f * open * open * Lobe(turn)), MathF.Cos(turn * MathF.Tau) * radius);
            },
            (_, _) => body);
        Sheet shell = sculpt.Wrap(new Shell(bell, 0, 1, 28, 60, pearl) { Thickness = 0.022f, Lining = rose with { Glow = 0.5f, Color = new Color(0.95f, 0.5f, 0.72f) } });
        shell.Cover(silk.Lit(0.35f), (_, along, _) => (along - 0.95f) * shell.Pace, 0.2f)
            .Light((_, along, turn) => 0.24f * Lobe(turn) * Mathf.SmoothStep(0.25f, 0.9f, along))
            .Trim(gold, 0.017f, Edges.End);

        for (int petal = 0; petal < 6; petal++)
        {
            shell.Seam((petal + 0.5f) / 6, [new(0, 0.42f), new(0, 1)], false, 0.8f).Line(cap, petal / 6f, 0.05f, [new(0, 0.16f), new(0, petal == 0 ? 0.2f : 0.36f)], false, 0.85f);
        }

        Sheet hat = sculpt.Horn(cap, body, [new(0, 0.29f, 0), new(0, 0.45f, 0), new(0.008f, 0.6f, -0.02f), new(0.045f, 0.74f, -0.09f)], new Profile((0, 0.2f), (0.14f, 0.18f), (0.4f, 0.1f), (0.7f, 0.044f), (1, 0.001f)), null, 1, 20, 24);
        hat.Light((_, along, turn) => (0.3f * MathF.Sin(((turn * 4) + (along * 1.6f)) * MathF.Tau) * Mathf.SmoothStep(0, 0.3f, along)) - (0.4f * Mathf.SmoothStep(0.25f, 0.1f, along)));
        sculpt.Hoop(gold, body, new Vector3(0, 0.305f, 0), Vector3.Up, 0.196f, 0.021f);

        Vector3 eye = bell.At(0.56f, 0);
        sculpt.Ball(hollow, body, eye, new Vector3(0.105f, 0.12f, 0.045f), new Basis(Vector3.Right, -0.2f), 24);
        sculpt.Hoop(gold, body, eye + new Vector3(0, 0, 0.012f), new Vector3(0, 0.2f, 1), 0.11f, 0.018f);
        sculpt.Ball(rose, body, eye + new Vector3(0, 0.004f, 0.034f), new Vector3(0.062f, 0.08f, 0.026f), new Basis(Vector3.Right, -0.2f), 20)
            .Cover(hollow, (across, along, _) => 0.011f * (1 - MathF.Pow((along - 0.5f) / 0.3f, 2)) - MathF.Abs(across), 0.003f)
            .Dab(0.9f, 0, new Vector2(-0.028f, 0.68f), new Vector2(0.018f, 0.1f));
        sculpt.Turned(gold, body, new Vector3(0, -0.12f, 0), new Vector3(0, 0.2f, 0), new Profile((0, 0.012f), (1, 0.012f)), null, 1, 2, 8);
        sculpt.Ball(rose, body, new Vector3(0, -0.2f, 0), new Vector3(0.082f, 0.092f, 0.082f)).Dab(0.6f, 0, new Vector2(0, 0.6f), new Vector2(0.06f, 0.3f));

        Sheet band = sculpt.Hoop(gold, ring, Vector3.Zero, Vector3.Up, 0.53f, 0.031f, 0.8f, 56, 12);
        band.Cover(cap, (_, along, turn) => 0.011f - MathF.Abs(turn * 0.19f) - (0.35f * MathF.Abs(Mathf.PosMod(along * band.Pace, 0.11f) - 0.055f)), 0.001f);

        foreach (int side in sides)
        {
            sculpt.Ball(gold, ring, new Vector3(0.528f, 0, side * 0.055f), new Vector3(0.05f, 0.05f, 0.03f));
        }

        sculpt.Ball(rose, ring, new Vector3(0.53f, 0, 0), new Vector3(0.066f, 0.066f, 0.058f)).Dab(0.7f, 0.2f, new Vector2(0, 0.66f), new Vector2(0.03f, 0.14f));

        Profile wide = new((0, 0.032f), (0.3f, 0.046f), (0.75f, 0.062f), (1, 0.05f));
        Limb strip = new(
            (along, turn, ease) =>
            {
                float place = (2 * turn) - 1;
                return new Vector3(place * wide[along], -0.54f * along * (1 - (0.12f * MathF.Abs(place))), (0.022f * MathF.Sin(along * 6)) + ease);
            },
            (_, _) => Bind.To(2));
        Sheet ribbon = sculpt.Wrap(new Shell(strip, 0, 1, 14, 6, silk) { Span = _ => (0, 1), Thickness = 0.007f });
        ribbon.Cover(pearl, (_, along, _) => (along - 0.86f) * ribbon.Pace, 0.16f).Trim(gold, 0.006f, Edges.Sides | Edges.End).Light((_, along, _) => (0.25f * MathF.Cos(along * 6)) - (0.3f * Mathf.SmoothStep(0.2f, 0, along)));
    }

    /// <summary>Makes a bulwark: a golem like a barrel of riveted plates, whose brass front has a visor and the door of a furnace, with great fists and small feet.</summary>
    /// <param name="sculpt">What it is made of: part zero is the body, one and two are the left and the right arm, three and four the legs.</param>
    public void Bulwark(Sculpt sculpt)
    {
        Paint hide = new(new Color(0.46f, 0.4f, 0.63f), 0.2f);
        Paint dark = new(new Color(0.29f, 0.24f, 0.46f), 0.15f);
        Bind body = Bind.To(0);
        Profile girth = new((0, 0.3f), (0.02f, 0.55f), (0.06f, 0.74f), (0.14f, 0.87f), (0.26f, 0.975f), (0.42f, 1.02f), (0.58f, 1.01f), (0.72f, 0.93f), (0.84f, 0.79f), (0.93f, 0.6f), (0.98f, 0.44f), (1, 0.3f));
        Limb barrel = Limb.Path(along => new Vector3(0, Mathf.Lerp(-0.85f, 1.02f, along), 0), along => girth[along], _ => body, Vector3.Back);
        Sheet shell = sculpt.Wrap(new Shell(barrel, 0, 1, 40, 56, hide) { IsClosedAtStart = true, IsClosedAtEnd = true });

        for (int seam = 0; seam < 8; seam++)
        {
            shell.Follow(shell.Draw([new(0, 0.05f), new(0, 0.95f)]), (seam + 0.5f) / 8, 0.08f, (aside, _) => (0.35f * Bell((aside - 0.026f) / 0.016f)) - (0.8f * Bell(aside / 0.009f)));
        }

        foreach (float height in new[] { 0.2f, 0.78f })
        {
            Plated(shell, dark, height, 0.035f, 20, 0.02f);
        }

        Profile wide = new((0.14f, 0.03f), (0.17f, 0.085f), (0.26f, 0.14f), (0.45f, 0.172f), (0.66f, 0.165f), (0.78f, 0.13f), (0.85f, 0.085f), (0.88f, 0.03f));
        float Bulge(float along, float turn)
            => 0.05f + (0.06f * (1 - MathF.Pow(MathF.Min(MathF.Abs(turn) / wide[along], 1), 2)));
        Sheet front = sculpt.Wrap(new Shell(barrel, 0.14f, 0.88f, 28, 28, gold) { Span = along => (-wide[along], wide[along]), Ease = Bulge, Thickness = 0.06f });
        front.Dab(0.35f, 0, new Vector2(-0.4f, 0.68f), new Vector2(0.3f, 0.16f)).Dab(-0.3f, 0, new Vector2(0, 0.2f), new Vector2(1, 0.18f)).Trim(gold.Lit(-0.25f), 0.075f, Edges.Start | Edges.End | Edges.Sides);

        foreach (int side in sides)
        {
            foreach (float along in new[] { 0.24f, 0.34f, 0.45f, 0.56f, 0.67f, 0.77f })
            {
                front.Stud(gold.Lit(0.4f), 0, new Vector2(side * ((wide[along] * front.Girth(along)) - 0.045f), along), 0.02f);
            }
        }

        // The visor is a slit in the shape of a frown, which glows across its whole width.
        float Slit(float turn)
            => 0.7f + (0.5f * MathF.Abs(turn));
        front.Cover(hollow, (_, along, turn) => MathF.Min(0.075f - (MathF.Abs(along - Slit(turn)) * front.Pace), (0.112f - MathF.Abs(turn)) * front.Girth(along)), 0.002f, 0, null, (0.6f, 0.86f));
        front.Light((_, along, turn) => 0.45f * Bell((MathF.Min(0.075f - (MathF.Abs(along - Slit(turn)) * front.Pace), (0.112f - MathF.Abs(turn)) * front.Girth(along)) + 0.02f) / 0.012f), 0, null, (0.58f, 0.87f));
        Limb gaze = new((along, turn, ease) => barrel.At(Slit(turn) + ((along - 0.5f) * 0.042f), turn, Bulge(Slit(turn), turn) + 0.006f + ease), (_, _) => body);
        sculpt.Wrap(new Shell(gaze, 0, 1, 3, 24, rose) { Span = _ => (-0.095f, 0.095f) }).Light((_, along, _) => (0.5f * Bell((along - 0.5f) / 0.25f)) - (0.3f * Bell(along / 0.15f)) - (0.3f * Bell((along - 1) / 0.15f)));

        Vector3 furnace = new(0, -0.1f, 1.09f);
        sculpt.Ball(hollow, body, furnace, new Vector3(0.33f, 0.33f, 0.07f), null, 28);
        sculpt.Ball(rose, body, furnace + new Vector3(0, -0.03f, 0.02f), new Vector3(0.24f, 0.22f, 0.07f), null, 24).Light((_, along, turn) => 0.5f * grain.At(turn * 22, along * 7));
        sculpt.Hoop(gold.Lit(-0.15f), body, furnace + new Vector3(0, 0, 0.02f), Vector3.Back, 0.335f, 0.058f, 1, 44, 12);

        foreach (float across in new[] { -0.165f, 0, 0.165f })
        {
            float tall = MathF.Sqrt((0.33f * 0.33f) - (across * across));
            sculpt.Turned(dark, body, furnace + new Vector3(across, -tall, 0.075f), furnace + new Vector3(across, tall, 0.075f), new Profile((0, 0.024f), (1, 0.024f)), null, 1, 4, 10).Polish(0.3f);
        }

        sculpt.Ball(dark, body, new Vector3(0, 0.93f, 0.05f), new Vector3(0.47f, 0.32f, 0.47f), null, 32).Light((_, _, turn) => -0.6f * Bell(MathF.Sin(turn * MathF.Tau * 4) / 0.05f));
        sculpt.Hoop(gold, body, new Vector3(0, 0.95f, 0.05f), Vector3.Up, 0.475f, 0.045f, 1, 44, 12);

        for (int spike = 0; spike < 3; spike++)
        {
            float angle = 0.9f + (spike * 0.45f);
            Vector3 way = new(0, MathF.Cos(angle), -MathF.Sin(angle));
            Vector3 root = new(0, 0.72f - (spike * 0.5f), -0.64f - (spike * 0.18f));
            sculpt.Turned(dark, body, root - (way * 0.05f), root + (way * 0.14f), new Profile((0, 0.24f), (0.5f, 0.22f), (0.85f, 0.18f), (1, 0.15f)), null, 1, 8, 20).Polish(0.4f);
            Horn(sculpt, body, [root + (way * 0.08f), root + (way * 0.3f) + new Vector3(0, 0.01f, 0), root + (way * 0.56f) + new Vector3(0, 0.07f, 0)], 0.14f);
        }

        foreach (int side in sides)
        {
            Arm(sculpt, hide, dark, side);
            Bind leg = Bind.To(side > 0 ? 3 : 4);
            sculpt.Turned(dark, leg, new Vector3(0, 0.1f, 0), new Vector3(0, -0.27f, 0), new Profile((0, 0.3f), (1, 0.29f)), null, 1, 8, 24).Light((_, along, _) => 0.45f * MathF.Cos(along * MathF.Tau * 3));
            Sheet foot = sculpt.Ball(gold, leg, new Vector3(0, -0.28f, 0.1f), new Vector3(0.36f, 0.17f, 0.47f), null, 28);
            foot.Band(dark, 0, 0.32f).Ring(0.32f, 1).Follow(foot.Draw([new(-0.36f, 0.36f), new(-0.2f, 0.62f), new(0, 0.7f), new(0.2f, 0.62f), new(0.36f, 0.36f)], true), 0, 0.06f, (aside, _) => (0.4f * Bell((aside - 0.018f) / 0.012f)) - (0.8f * Bell(aside / 0.007f)));
        }
    }

    /// <summary>Makes the training post: a post on a wooden foot that carries a sack of straw with a target on it, and a head of straw under a hat.</summary>
    /// <param name="sculpt">What it is made of: part zero is the foot, one everything that rocks on it.</param>
    public void Dummy(Sculpt sculpt)
    {
        Paint wood = new(new Color(0.6f, 0.42f, 0.28f));
        Paint sack = new(new Color(0.84f, 0.71f, 0.48f));
        Paint straw = new(new Color(0.93f, 0.77f, 0.41f));
        Paint rope = new(new Color(0.72f, 0.25f, 0.27f));
        Paint thread = new(new Color(0.3f, 0.19f, 0.15f));
        Paint chalk = new(new Color(0.94f, 0.92f, 0.87f));
        Bind foot = Bind.To(0);
        Bind post = Bind.To(1);
        Sheet Timber(Bind bind, Vector3 from, Vector3 to, Profile outline)
            => sculpt.Turned(wood, bind, from, to, outline, null, 1, 10, 20).Light((across, along, _) => 0.35f * grain.At(across * 60, along * 5));
        Timber(foot, Vector3.Zero, new Vector3(0, 0.17f, 0), new Profile((0, 0.42f), (0.35f, 0.44f), (0.5f, 0.43f), (0.6f, 0.32f), (0.8f, 0.24f), (1, 0.17f))).Ring(0.5f, 0.9f);
        Timber(post, new Vector3(0, -0.06f, 0), new Vector3(0, 1.25f, 0), new Profile((0, 0.105f), (1, 0.095f)));
        Timber(post, new Vector3(-0.55f, 0.95f, 0), new Vector3(0.55f, 0.95f, 0), new Profile((0, 0.055f), (0.03f, 0.066f), (0.97f, 0.066f), (1, 0.055f)));

        Sheet Burlap(Sheet sheet)
            => sheet.Light((across, along, _) => (0.14f * MathF.Sin(across * 420) * MathF.Sin(along * sheet.Pace * 420)) + (0.2f * grain.At(across * 14, along * sheet.Pace * 14)));
        Sheet trunk = Burlap(sculpt.Turned(sack, post, new Vector3(0, 0.33f, 0), new Vector3(0, 1.13f, 0), new Profile((0, 0.05f), (0.08f, 0.18f), (0.25f, 0.27f), (0.5f, 0.305f), (0.75f, 0.27f), (0.92f, 0.16f), (1, 0.07f)), null, 0.88f, 20, 30));
        trunk.Gathers(1, 0.7f, 0.05f, 0.5f).Gathers(0, 0.3f, 0.05f, 0.5f);

        foreach ((Paint paint, float radius) in new[] { (chalk, 0.185f), (rope, 0.145f), (chalk, 0.1f), (rope, 0.052f) })
        {
            trunk.Cover(paint, (across, along, _) => radius - new Vector2(across, (along - 0.52f) * trunk.Pace).Length() + (0.004f * grain.At(across * 50, along * 40)), 0.002f, 0, (-0.2f, 0.2f), (0.2f, 0.85f));
        }

        trunk.Area(sack.Lit(-0.25f), 0.31f, [new(-0.07f, 0.3f), new(0.06f, 0.28f), new(0.07f, 0.44f), new(-0.06f, 0.45f)]).Stitches(thread, 0.31f, 0, [new(-0.062f, 0.31f), new(0.052f, 0.29f), new(0.062f, 0.43f), new(-0.052f, 0.44f), new(-0.062f, 0.31f)], false);

        Sheet head = Burlap(sculpt.Ball(sack, post, new Vector3(0, 1.38f, 0), new Vector3(0.225f, 0.24f, 0.22f), null, 28));

        foreach (int side in sides)
        {
            head.Line(thread, 0, 0.014f, [new((side * 0.075f) - 0.03f, 0.51f), new((side * 0.075f) + 0.03f, 0.6f)], false).Line(thread, 0, 0.014f, [new((side * 0.075f) - 0.03f, 0.6f), new((side * 0.075f) + 0.03f, 0.51f)], false);
        }

        head.Line(thread, 0, 0.011f, [new(-0.08f, 0.4f), new(-0.03f, 0.365f), new(0.03f, 0.365f), new(0.08f, 0.4f)]);

        foreach (float across in new[] { -0.055f, 0, 0.055f })
        {
            head.Line(thread, 0, 0.007f, [new(across, 0.41f), new(across, 0.34f)], false);
        }

        Sheet hat = sculpt.Turned(straw, post, new Vector3(0, 1.47f, 0), new Vector3(0, 1.84f, 0), new Profile((0, 0.41f), (0.05f, 0.43f), (0.16f, 0.3f), (0.3f, 0.215f), (0.6f, 0.135f), (0.85f, 0.055f), (1, 0.004f)), null, 1, 24, 32);
        hat.Light((_, along, turn) => 0.4f * grain.At(turn * 70, along * 5)).Band(rope, 0.3f, 0.42f).Ring(0.3f, 0.8f).Ring(0.42f, 0.8f).Light((_, along, _) => -0.5f * Bell(along / 0.04f));

        foreach ((Vector3 middle, Vector3 facing, float radius) in new[] { (new Vector3(0, 1.14f, 0), Vector3.Up, 0.085f), (new Vector3(0.46f, 0.95f, 0), Vector3.Right, 0.066f), (new Vector3(-0.46f, 0.95f, 0), Vector3.Right, 0.066f) })
        {
            sculpt.Hoop(rope, post, middle, facing, radius, 0.024f, 1.5f, 32, 10).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 12) + (turn * 2)) * MathF.Tau));

            for (int blade = 0; blade < 9; blade++)
            {
                float angle = (blade + grain.Roll(blade)) * MathF.Tau / 9;
                Vector3 aside = facing == Vector3.Up ? new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)) : new Vector3(0, MathF.Sin(angle), MathF.Cos(angle));
                Vector3 outward = facing == Vector3.Up ? Vector3.Down : facing * MathF.Sign(middle.X);
                Vector3 root = middle + (aside * radius * 0.9f);
                sculpt.Horn(straw, post, [root, root + (aside * 0.05f) + (outward * 0.04f), root + (aside * (0.1f + (0.04f * grain.Roll(blade + 20)))) + (outward * 0.12f)], new Profile((0, 0.012f), (0.6f, 0.011f), (1, 0.001f)), null, 0.5f, 5, 6);
            }
        }
    }

    // A ring of pointed leaves that grow from the foot of a body and lie on it, with tips that curl away.
    private void Leaves(Sculpt sculpt, Paint paint, Limb body, Bind bind, float tall, float half, float off, float phase)
    {
        Sheet? sheet = null;

        for (int leaf = 0; leaf < 6; leaf++)
        {
            float middle = (leaf + phase) / 6;
            Limb blade = new((along, turn, ease) => body.At(along, middle + turn, ease), (_, _) => bind);
            sheet = sculpt.Wrap(new Shell(blade, 0.02f, tall, 12, 8, paint)
            {
                Sheet = sheet,
                Thickness = 0.014f,
                Ease = (along, _) => off + (0.045f * MathF.Pow(along / tall, 4)),
                Span = along =>
                {
                    float share = Math.Clamp((along - 0.02f) / (tall - 0.02f), 0, 1);
                    float reach = MathF.Max(half * MathF.Pow(1 - (share * share), 0.75f), 0.002f);
                    return (-reach, reach);
                }
            });
        }

        sheet!.Light((across, along, _) => (0.3f * along / tall) - (0.35f * Mathf.SmoothStep(0.15f, 0.02f, along)) - (0.7f * Bell(across / 0.006f)) + (0.3f * Bell((across - 0.014f) / 0.008f))).Trim(paint.Lit(0.4f), 0.009f, Edges.Sides, 0.4f);
    }

    private void Arm(Sculpt sculpt, Paint hide, Paint dark, int side)
    {
        Bind arm = Bind.To(side > 0 ? 1 : 2);
        Plated(sculpt.Ball(gold, arm, Vector3.Zero, new Vector3(0.36f, 0.36f, 0.36f), null, 28), gold.Lit(-0.25f), 0.36f, 0.04f, 12, 0.02f);
        sculpt.Turned(dark, arm, new Vector3(0, -0.2f, 0), new Vector3(0, -0.56f, 0), new Profile((0, 0.24f), (1, 0.25f)), null, 1, 10, 24).Light((_, along, _) => 0.45f * MathF.Cos(along * MathF.Tau * 3.5f));
        Sheet guard = sculpt.Turned(hide, arm, new Vector3(0, -0.44f, 0), new Vector3(0, -0.94f, 0), new Profile((0, 0.24f), (0.05f, 0.29f), (0.3f, 0.33f), (0.7f, 0.355f), (0.95f, 0.34f), (1, 0.28f)), null, 1, 16, 28);
        Plated(guard, gold, 0.13f, 0.09f, 10, 0.016f);
        Plated(guard, gold, 0.86f, 0.09f, 10, 0.016f);
        sculpt.Ball(dark, arm, new Vector3(0, -1.03f, 0), new Vector3(0.35f, 0.3f, 0.34f), null, 26);

        for (int finger = 0; finger < 4; finger++)
        {
            float across = (finger - 1.5f) * 0.165f;
            sculpt.Ball(dark.Lit(0.15f), arm, new Vector3(across, -1.14f, 0.17f - (0.12f * MathF.Abs(finger - 1.5f) * 0.4f)), new Vector3(0.088f, 0.17f, 0.18f), null, 16);
        }

        sculpt.Ball(dark.Lit(0.15f), arm, new Vector3(side * -0.31f, -1, 0.14f), new Vector3(0.095f, 0.17f, 0.13f), new Basis(Vector3.Right, -0.3f), 16);
    }

    // A band around a body with a row of rivets on it.
    private void Plated(Sheet sheet, Paint paint, float height, float half, int rivets, float size)
    {
        sheet.Band(paint, height - half, height + half).Ring(height - half, 1).Ring(height + half, 1).Light((_, along, _) => 0.3f * Bell((along - height - (half * 0.4f)) / (half * 0.5f)), 0, null, (height - half, height + half));

        for (int rivet = 0; rivet < rivets; rivet++)
        {
            sheet.Stud(gold.Lit(0.2f), (rivet + 0.5f) / rivets, new Vector2(0, height), size);
        }
    }

    private void Horn(Sculpt sculpt, Bind bind, IReadOnlyList<Vector3> way, float girth)
        => sculpt.Horn(gold, bind, way, new Profile((0, girth), (0.3f, girth * 0.84f), (0.7f, girth * 0.4f), (0.94f, girth * 0.1f), (1, 0.001f)), Vector3.Right, 1, 14, 18).Light((_, along, turn) => (0.35f * Bell((MathF.Abs(turn) - 0.25f) / 0.08f)) - (0.5f * Mathf.SmoothStep(0.3f, 0, along)) + (0.2f * along));

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
