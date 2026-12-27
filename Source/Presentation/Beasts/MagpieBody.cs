namespace Markwardt.LingeringSky;

/// <summary>
/// The Magpie: a great bird of dark glossy plates with a white flash on its breast and shoulders, light that leaks out where its
/// feathers are torn, and strings of everything shiny it has picked up behind it. It is built with its wings spread flat, so that a
/// wing folds and unfolds by turning each of its joints and feathers within one plane.
/// </summary>
internal sealed class MagpieBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public MagpieBody()
    {
        Trunk = Joint(-1, new Vector3(0, 1.32f, -0.12f));
        Chest = Joint(Trunk, new Vector3(0, 1.48f, 0.12f));
        Neck = Chain(Chest, new(0, 1.78f, 0.3f), new(0, 2.02f, 0.38f));
        Head = Joint(Neck[1], new Vector3(0, 2.24f, 0.44f));
        Jaw = Joint(Head, new Vector3(0, 2.2f, 0.56f));
        Crest = Joint(Head, new Vector3(0, 2.4f, 0.36f));
        Rump = Joint(Trunk, new Vector3(0, 1.22f, -0.5f));
        Tail = [.. Enumerable.Range(0, 5).Select(feather => Joint(Rump, new Vector3((feather - 2) * 0.05f, 1.2f - (0.012f * MathF.Abs(feather - 2)), -0.62f)))];
        Strings = [.. new[] { 0.2f, -0.2f, 0.09f, -0.09f }.Select((x, index) => Chain(Rump, new(x, 1.12f, -0.6f), new(x * 1.7f, 0.82f, -0.92f - (0.05f * index)), new(x * 2.3f, 0.5f, -1.24f - (0.07f * index)), new(x * 2.7f, 0.2f, -1.55f - (0.1f * index)), new(x * 3, 0.12f, -1.95f - (0.12f * index))))];
        Legs = [.. Sides.Select(side => Joint(Trunk, new Vector3(side * 0.22f, 1.14f, -0.04f)))];
        Ankles = [.. Sides.Select((side, index) => Joint(Legs[index], new Vector3(side * 0.27f, 0.6f, -0.24f)))];
        Feet = [.. Sides.Select((side, index) => Joint(Ankles[index], new Vector3(side * 0.28f, 0.07f, 0.04f)))];
        Arms = [.. Sides.Select(side => Joint(Chest, new Vector3(side * 0.3f, 1.72f, 0.1f)))];
        Elbows = [.. Sides.Select((side, index) => Joint(Arms[index], new Vector3(side * 0.94f, 1.72f, -0.08f)))];
        Wrists = [.. Sides.Select((side, index) => Joint(Elbows[index], new Vector3(side * 1.68f, 1.72f, 0.14f)))];
        Feathers = [.. Sides.Select((side, index) => Enumerable.Range(0, FeatherCount).Select(feather => Joint(Carrier(index, feather), Root(side, feather))).ToArray())];
    }

    private readonly Paint night = new(new Color(0.16f, 0.17f, 0.34f), 0.75f);
    private readonly Paint teal = new(new Color(0.14f, 0.46f, 0.58f));
    private readonly Paint violet = new(new Color(0.42f, 0.24f, 0.62f));
    private readonly Paint snow = new(new Color(0.93f, 0.93f, 0.99f), 0.3f);
    private readonly Paint torn = new(new Color(0.4f, 0.62f, 0.98f), 0, 0.55f);
    private readonly Paint horn = new(new Color(0.22f, 0.2f, 0.33f), 0.6f);
    private readonly Paint shank = new(new Color(0.3f, 0.27f, 0.42f), 0.4f);
    private readonly Paint gold = new(new Color(1, 0.76f, 0.3f), 0.5f);
    private readonly Paint cord = new(new Color(0.74f, 0.3f, 0.42f), 0.1f);
    private readonly Paint mouth = new(new Color(0.9f, 0.34f, 0.46f));
    private Sheet? quills;
    private Sheet? shoulders;
    private Sheet? covers;
    private Sheet? lights;

    /// <summary>How many feathers a wing has: three on the upper arm, six on the forearm and seven on the hand.</summary>
    public int FeatherCount => 16;

    /// <summary>The middle of the body, which everything hangs on.</summary>
    public int Trunk { get; }

    /// <summary>The breast, which the neck and the wings grow from.</summary>
    public int Chest { get; }

    /// <summary>The two joints of the neck, the lower one first.</summary>
    public int[] Neck { get; }

    /// <summary>The head with the upper half of the beak.</summary>
    public int Head { get; }

    /// <summary>The lower half of the beak.</summary>
    public int Jaw { get; }

    /// <summary>The feathers on the crown.</summary>
    public int Crest { get; }

    /// <summary>What the tail grows from.</summary>
    public int Rump { get; }

    /// <summary>The feathers of the tail, from its right to its left.</summary>
    public int[] Tail { get; }

    /// <summary>The strings with what it has picked up, each from the tail on.</summary>
    public int[][] Strings { get; }

    /// <summary>Where the legs grow, the left one first.</summary>
    public int[] Legs { get; }

    /// <summary>The ankles, which bend backward as a bird's do.</summary>
    public int[] Ankles { get; }

    /// <summary>The feet.</summary>
    public int[] Feet { get; }

    /// <summary>The shoulders, the left one first.</summary>
    public int[] Arms { get; }

    /// <summary>The elbows.</summary>
    public int[] Elbows { get; }

    /// <summary>The wrists.</summary>
    public int[] Wrists { get; }

    /// <summary>The feathers of each wing, from the body to the tip.</summary>
    public int[][] Feathers { get; }

    /// <summary>Where its left eye is at rest, seen from the head.</summary>
    public Vector3 Eye { get; } = new(0.165f, 0.06f, 0.1f);

    /// <summary>Gets how far back a feather points while the wing is spread, as an angle against straight aside.</summary>
    /// <param name="feather">The number of the feather, from the body to the tip.</param>
    /// <returns>The angle in radians.</returns>
    public float Spread(int feather)
        => Mathf.DegToRad(feather < 3 ? 97 - (3 * feather) : feather < 9 ? 88 - (3 * (feather - 3)) : 66 - (9.4f * (feather - 9)));

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        Func<float, Bind> bones = Along((0.18f, Rump), (0.4f, Trunk), (0.62f, Chest), (0.74f, Neck[0]), (0.85f, Neck[1]), (1, Head));
        Profile y = new((0, 1.19f), (0.2f, 1.25f), (0.4f, 1.4f), (0.55f, 1.6f), (0.68f, 1.84f), (0.8f, 2.06f), (0.91f, 2.25f), (1, 2.42f));
        Profile z = new((0, -0.72f), (0.2f, -0.4f), (0.4f, -0.05f), (0.55f, 0.18f), (0.68f, 0.31f), (0.8f, 0.37f), (0.91f, 0.42f), (1, 0.42f));
        Profile wide = new((0, 0.05f), (0.08f, 0.14f), (0.22f, 0.29f), (0.4f, 0.4f), (0.55f, 0.39f), (0.68f, 0.26f), (0.79f, 0.19f), (0.9f, 0.205f), (0.96f, 0.15f), (1, 0.03f));
        Profile deep = new((0, 0.04f), (0.08f, 0.11f), (0.22f, 0.27f), (0.4f, 0.4f), (0.55f, 0.38f), (0.68f, 0.26f), (0.79f, 0.2f), (0.9f, 0.225f), (0.96f, 0.17f), (1, 0.03f));
        Limb trunk = Hull(at => new Vector3(0, y[at], z[at]), at => deep[at], at => wide[at], at => wide[at], bones, Vector3.Right);
        Sheet skin = sculpt.Wrap(new Shell(trunk, 0, 1, 72, 48, night) { IsClosedAtStart = true, IsClosedAtEnd = true });
        Plumage(skin);
        Face(sculpt);

        for (int row = 0; row < 3; row++)
        {
            Ruff(sculpt, trunk, bones, row);
        }

        for (int feather = 0; feather < Tail.Length; feather++)
        {
            float off = feather - 2;
            Vector3 way = new Vector3(off * 0.075f, -0.13f, -1).Normalized();
            Vector3 normal = new Vector3(off * -0.12f, 1, -0.13f).Normalized();
            float size = 1.62f - (0.17f * MathF.Abs(off));
            Bind bind = Bind.To(Tail[feather]);
            Vector3 root = Place(Tail[feather]) + (normal * (0.02f - (0.014f * MathF.Abs(off))));
            Plume(sculpt, ref quills, night, bind, root - (way * 0.1f), way, normal, size, 0.125f, 0.02f, 0.16f);
            Glint(sculpt, bind, root - (way * 0.1f) - (normal * 0.02f), way, normal, size, 0.105f, 0.16f);
        }

        Hoard hoard = new(sculpt);

        for (int side = 0; side < 2; side++)
        {
            Wing(sculpt, side);
            Leg(sculpt, side);
        }

        for (int line = 0; line < Strings.Length; line++)
        {
            Treasure(sculpt, hoard, line);
        }

        Necklace(sculpt, hoard, trunk, bones);
    }

    // Plates like tiles of dark glass that shimmer between blue and violet, a white bib that ends in points, and a throat as dark as the back.
    private void Plumage(Sheet skin)
    {
        // How far around from the breast a place is, from zero in front to one on the back.
        float Behind(float turn)
            => MathF.Abs(Mathf.PosMod(turn - 0.25f + 0.5f, 1) - 0.5f) * 2;

        skin.Cover(teal, (_, along, turn) => (0.4f - MathF.Abs(along - 0.86f) - (0.5f * MathF.Abs(Behind(turn) - 0.62f)) + (0.14f * Rough(turn * 9, along * 12))) * 0.35f, 0.12f);
        skin.Cover(violet, (_, along, turn) => (0.2f - MathF.Abs(along - 0.3f) + (0.25f * (Behind(turn) - 0.7f)) + (0.12f * Rough(turn * 9, along * 9))) * 0.4f, 0.14f);
        skin.Cover(snow, (_, along, turn) =>
        {
            float jag = 0.028f * MathF.Abs(MathF.Sin(turn * MathF.Tau * 9));
            float height = MathF.Min(along - 0.2f - jag, 0.63f - jag - along);
            return MathF.Min(height * skin.Pace, (0.42f + (0.02f * MathF.Sin(along * 90)) - Behind(turn)) * skin.Girth(along) * 0.5f);
        }, 0.012f);
        skin.Light((across, along, turn) => Scale(across, -along * skin.Pace, Mathf.Lerp(0.13f, 0.075f, Mathf.SmoothStep(0.45f, 0.85f, along))) * Mathf.SmoothStep(0.95f, 0.88f, along));
        skin.Light((_, along, turn) => (0.3f * Hill((Behind(turn) - 0.72f) / 0.16f)) - (0.35f * Hill((along - 0.665f) / 0.03f) * (1 - Behind(turn))));
    }

    // Three rows of pointed plates around the neck and over the shoulders, which stand off the body like a collar.
    private void Ruff(Sculpt sculpt, Limb trunk, Func<float, Bind> bones, int row)
    {
        float at = 0.775f - (row * 0.075f);
        int count = 9 + (row * 2);
        float size = 0.24f + (row * 0.07f);

        for (int plate = 0; plate < count; plate++)
        {
            // The breast is left open, so that the white of it is seen.
            float share = (plate + 0.5f) / count;
            float turn = 0.25f + 0.17f + (row * 0.045f) + (share * (0.66f - (row * 0.09f)));
            Vector3 root = trunk.At(at, turn, -0.02f);
            Vector3 normal = (trunk.At(at, turn, 0.1f) - root).Normalized();
            Vector3 below = trunk.At(at - 0.06f, turn) - trunk.At(at, turn);
            Vector3 way = (below.Normalized() + (normal * 0.26f)).Normalized();
            Vector3 up = (normal - (way * normal.Dot(way))).Normalized();
            bool isWhite = row == 2 && share is < 0.3f or > 0.7f;

            if (isWhite)
            {
                Plume(sculpt, ref shoulders, snow, bones(at), root, way, up, size, 0.1f, 0.022f, 0);
            }
            else
            {
                Plume(sculpt, ref covers, night, bones(at), root, way, up, size, 0.095f, 0.022f, 0);
            }
        }
    }

    private void Face(Sculpt sculpt)
    {
        Bind head = Bind.To(Head);
        Bind jaw = Bind.To(Jaw);
        Vector3 middle = Place(Head);
        Sheet upper = sculpt.Horn(horn, head, [middle + new Vector3(0, 0.03f, 0.08f), middle + new Vector3(0, 0.045f, 0.3f), middle + new Vector3(0, 0.005f, 0.52f), middle + new Vector3(0, -0.11f, 0.72f)], new Profile((0, 0.13f), (0.2f, 0.115f), (0.5f, 0.08f), (0.8f, 0.044f), (1, 0.004f)), Vector3.Up, 0.95f, 24, 18);
        upper.Light((_, along, turn) => (0.6f * Hill((MathF.Abs(turn) - 0.09f) / 0.04f)) - (0.45f * Hill((MathF.Abs(turn) - 0.3f) / 0.05f)) - (0.2f * along))
            .Cover(mouth, (_, along, turn) => (MathF.Abs(turn) - 0.4f) * upper.Girth(along), 0.004f)
            .Cover(new Paint(new Color(0.07f, 0.05f, 0.14f)), (_, along, turn) => MathF.Min(0.05f - MathF.Abs(along - 0.3f), 0.022f - MathF.Abs(MathF.Abs(turn) - 0.17f)) * 0.3f, 0.004f);
        Sheet lower = sculpt.Horn(horn, jaw, [middle + new Vector3(0, -0.05f, 0.08f), middle + new Vector3(0, -0.055f, 0.27f), middle + new Vector3(0, -0.085f, 0.44f), middle + new Vector3(0, -0.135f, 0.61f)], new Profile((0, 0.105f), (0.25f, 0.085f), (0.6f, 0.05f), (1, 0.004f)), Vector3.Up, 0.62f, 18, 16);
        lower.Cover(mouth, (_, along, turn) => (0.14f - MathF.Abs(turn)) * lower.Girth(along), 0.004f).Light((_, _, turn) => 0.35f * Hill((MathF.Abs(turn) - 0.28f) / 0.05f));

        foreach (int side in Sides)
        {
            // An eye as round and as wide open as that of somebody who has just seen something shine.
            Vector3 eye = middle + (Eye with { X = side * Eye.X });
            Vector3 facing = new Vector3(side, 0.12f, 0.45f).Normalized();
            Basis turned = Basis.LookingAt(-facing, Vector3.Up);
            sculpt.Ball(night.Lit(-0.75f), head, eye - (facing * 0.02f), new Vector3(0.108f, 0.108f, 0.05f), turned, 26);
            sculpt.Hoop(gold, head, eye + (facing * 0.004f), facing, 0.09f, 0.0125f, 1, 36, 10);
            sculpt.Ball(gold with { Color = new Color(1, 0.76f, 0.26f), Glow = 0.6f, Gloss = 0.3f }, head, eye, new Vector3(0.08f, 0.08f, 0.058f), turned, 28)
                .Cover(new Paint(new Color(1, 0.94f, 0.6f)), (across, along, _) => 0.056f - Off(across, along).Length(), 0.02f);
            sculpt.Ball(new Paint(new Color(0.09f, 0.06f, 0.2f), 0.6f), head, eye + (facing * 0.045f), new Vector3(0.039f, 0.039f, 0.019f), turned, 22);
            sculpt.Ball(new Paint(new Color(1, 1, 1), 0, 0.9f), head, eye + (facing * 0.06f) + (turned.Y * 0.015f) + (turned.X * 0.012f), new Vector3(0.011f, 0.011f, 0.007f), turned, 10);
            Vector3 ahead = (Vector3.Back - (facing * facing.Z)).Normalized();
            Vector3[] lid = [eye - (ahead * 0.17f) + (turned.Y * 0.055f), eye - (ahead * 0.05f) + (turned.Y * 0.108f) + (facing * 0.022f), eye + (ahead * 0.06f) + (turned.Y * 0.088f) + (facing * 0.02f), eye + (ahead * 0.14f) + (turned.Y * 0.03f)];
            sculpt.Horn(night, head, lid, new Profile((0, 0.004f), (0.35f, 0.034f), (0.7f, 0.03f), (1, 0.006f)), turned.Y, 0.55f).Light((_, _, turn) => 0.5f * Hill(turn / 0.12f));
        }

        Bind crest = Bind.To(Crest);

        for (int plume = 0; plume < 5; plume++)
        {
            float off = plume - 2;
            Vector3 root = Place(Crest) + new Vector3(off * 0.036f, -0.035f - (0.012f * MathF.Abs(off)), -0.02f * (plume % 2));
            Vector3 way = new Vector3(off * 0.17f, 0.5f - (0.09f * MathF.Abs(off)), -1).Normalized();
            Vector3 normal = (Vector3.Up - (way * way.Y)).Normalized();
            float size = 0.5f - (0.06f * MathF.Abs(off));
            Plume(sculpt, ref covers, night, crest, root, way, normal, size, 0.052f, 0.02f, -0.12f);
            Glint(sculpt, crest, root - (normal * 0.008f), way, normal, size - 0.02f, 0.044f, -0.12f);
        }

        Vector2 Off(float across, float along)
            => new(across, (along - 0.5f) * 0.25f);
    }

    private void Wing(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        Vector3 shoulder = Place(Arms[index]);
        Vector3 elbow = Place(Elbows[index]);
        Vector3 wrist = Place(Wrists[index]);
        Vector3 tip = wrist + new Vector3(side * 0.5f, 0, -0.06f);
        Vector3 start = shoulder - new Vector3(side * 0.12f, 0.04f, 0.02f);
        Profile x = new((0, start.X), (0.32f, elbow.X), (0.72f, wrist.X), (1, tip.X));
        Profile z = new((0, start.Z), (0.32f, elbow.Z), (0.72f, wrist.Z), (1, tip.Z));
        Profile thick = new((0, 0.12f), (0.12f, 0.11f), (0.32f, 0.078f), (0.6f, 0.06f), (0.72f, 0.064f), (0.9f, 0.036f), (1, 0.008f));
        Limb arm = Hull(at => new Vector3(x[at], shoulder.Y, z[at]), at => thick[at], at => thick[at] * 0.72f, at => thick[at] * 0.6f, Along((0.05f, Chest), (0.32f, Arms[index]), (0.72f, Elbows[index]), (1, Wrists[index])), Vector3.Up);
        Sheet sheet = sculpt.Wrap(new Shell(arm, 0, 1, 52, 18, night) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Cover(teal, (_, along, turn) => (0.2f - MathF.Abs(turn) + (0.08f * Rough(along * 20, turn * 9))) * 0.2f, 0.05f).Light((across, along, _) => Scale(across, along * sheet.Pace, 0.062f));

        for (int feather = 0; feather < FeatherCount; feather++)
        {
            float angle = Spread(feather);
            Vector3 way = new(side * MathF.Cos(angle), 0, -MathF.Sin(angle));
            float layer = (7 - feather) * 0.0075f;
            Vector3 root = Place(Feathers[index][feather]) + new Vector3(0, layer, 0);
            Vector3 up = Vector3.Up;
            bool isHand = feather >= 9;
            float size = feather < 3 ? 0.66f + (0.06f * feather) : !isHand ? 0.82f + (0.025f * (feather - 3)) : new[] { 1.02f, 1.12f, 1.2f, 1.22f, 1.17f, 1.05f, 0.88f }[feather - 9];
            Bind bind = Bind.To(Feathers[index][feather]);
            Plume(sculpt, ref quills, night, bind, root - (way * 0.03f), way, up, size, isHand ? 0.092f : 0.108f, 0.017f, 0.05f);

            if (isHand || feather % 2 == 0)
            {
                Glint(sculpt, bind, root - (up * 0.011f), way, up, size, isHand ? 0.076f : 0.09f, 0.05f);
            }

            // Two layers of shorter plates lie over the roots. They are white from the shoulder to the wrist, which is the flash everybody sees first.
            Plume(sculpt, ref covers, night, bind, root - (way * 0.045f) + (up * 0.013f), way, up, size * 0.52f, 0.098f, 0.02f, 0.02f);

            if (feather < 11)
            {
                Plume(sculpt, ref shoulders, snow, bind, root - (way * 0.06f) + (up * 0.03f), way, up, 0.33f - (0.012f * MathF.Abs(feather - 5)), 0.095f, 0.024f, 0);
            }
            else
            {
                Plume(sculpt, ref covers, night, bind, root - (way * 0.05f) + (up * 0.028f), way, up, 0.27f, 0.08f, 0.02f, 0);
            }
        }
    }

    // One feather: a long plate with a ridge down its middle, painted with fine barbs and a shimmer that changes along it.
    private void Plume(Sculpt sculpt, ref Sheet? sheet, Paint paint, Bind bind, Vector3 root, Vector3 way, Vector3 normal, float size, float half, float thick, float droop)
    {
        Profile width = new((0, half * 0.3f), (0.12f, half * 0.75f), (0.4f, half), (0.72f, half * 0.94f), (0.9f, half * 0.6f), (0.97f, half * 0.28f), (1, half * 0.04f));
        Limb blade = Hull(at => root + (way * size * at) - (normal * size * droop * at * at), at => width[at], at => thick * (1 - (0.8f * at)), at => thick * 0.45f * (1 - (0.8f * at)), _ => bind, normal);
        bool isFirst = sheet is null;
        sheet = sculpt.Wrap(new Shell(blade, 0, 1, 12, 10, paint) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true, Fineness = 1.4f });

        if (!isFirst)
        {
            return;
        }

        if (paint == night)
        {
            sheet.Cover(teal, (across, along, turn) => (0.27f - MathF.Abs(along - 0.48f) + (0.12f * MathF.Cos(turn * MathF.Tau))) * 0.3f, 0.09f);
            sheet.Cover(violet, (_, along, _) => (along - 0.72f) * 0.4f, 0.09f);
        }

        // Around the plate the edges are a quarter of a turn from the ridge.
        sheet.Light((_, along, turn) =>
        {
            float edge = MathF.Abs(MathF.Abs(turn) - 0.25f) * 4;
            float barb = MathF.Cos(((along * size * 95) - ((1 - edge) * 2.2f)) * 2);
            float rim = paint == snow ? -0.55f : 0.75f;
            return (0.13f * barb * (1 - Hill((1 - edge) / 0.2f))) + (rim * Hill((1 - edge) / 0.09f)) - (0.4f * Hill((1 - edge - 0.22f) / 0.1f)) + ((paint == snow ? 0.15f : 0.5f) * Hill(edge / 0.13f)) - ((paint == snow ? 0.75f : 0.5f) * Mathf.SmoothStep(paint == snow ? 0.6f : 0.25f, 0, along));
        });
    }

    // The light that leaks out under a torn feather: a ragged strip that is longer than the plate above it.
    private void Glint(Sculpt sculpt, Bind bind, Vector3 root, Vector3 way, Vector3 normal, float size, float half, float droop)
    {
        Vector3 aside = way.Cross(normal).Normalized();
        Profile width = new((0, half * 0.5f), (0.25f, half * 1.1f), (0.6f, half * 1.06f), (0.86f, half * 0.7f), (0.95f, half * 0.3f), (1, half * 0.02f));
        float fall = size * droop;
        Limb strip = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float ragged = 1 + (0.16f * MathF.Sin((along * 37) + (MathF.Sign(turn) * 2)) * along);
                return root + (way * size * (0.35f + (0.74f * along))) + (aside * MathF.Sin(angle) * ((width[along] * ragged) + ease)) + (normal * ((MathF.Cos(angle) * (0.004f + ease)) - (fall * (0.35f + (0.74f * along)) * (0.35f + (0.74f * along)))));
            },
            (_, _) => bind);
        bool isFirst = lights is null;
        lights = sculpt.Wrap(new Shell(strip, 0, 1, 14, 8, torn) { Sheet = lights, IsClosedAtStart = true, IsClosedAtEnd = true });

        if (isFirst)
        {
            // Dim blue where it comes out from under the plate and nearly white at its torn hem.
            lights.Cover(new Paint(new Color(0.72f, 0.9f, 1)), (_, along, turn) => along - 0.7f + (0.05f * MathF.Sin(turn * MathF.Tau * 7)), 0.3f);
            lights.Light((_, along, turn) => (0.16f * MathF.Cos((along * 90) + (MathF.Abs(MathF.Abs(turn) - 0.25f) * 14))) - (0.4f * Mathf.SmoothStep(0.5f, 0, along)));
        }
    }

    private void Leg(Sculpt sculpt, int index)
    {
        int side = Sides[index];
        Vector3 hip = Place(Legs[index]);
        Vector3 ankle = Place(Ankles[index]);
        Vector3 foot = Place(Feet[index]);
        float bend = 0.52f;
        Profile thick = new((0, 0.2f), (0.15f, 0.215f), (0.32f, 0.15f), (0.45f, 0.078f), (bend, 0.055f), (0.6f, 0.042f), (0.9f, 0.04f), (1, 0.05f));
        Vector3 start = hip + new Vector3(side * -0.03f, 0.08f, 0);
        Limb leg = Hull(at => at < bend ? start.Lerp(ankle, at / bend) : ankle.Lerp(foot, (at - bend) / (1 - bend)), at => thick[at] * 0.86f, at => thick[at], at => thick[at], Along((bend, Legs[index]), (1, Ankles[index])), Vector3.Back);
        Sheet sheet = sculpt.Wrap(new Shell(leg, 0, 1, 44, 22, shank) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Cover(night, (_, along, turn) => 0.44f + (0.03f * MathF.Sin(turn * MathF.Tau * 5)) - along, 0.012f);
        sheet.Light((across, along, turn) => along < 0.46f ? Scale(across, along * sheet.Pace, 0.085f) : (0.4f * MathF.Cos(along * 110) * Hill(turn / 0.2f)) + (0.2f * Hill(turn / 0.08f)));
        Bind toes = Bind.To(Feet[index]);
        sculpt.Ball(shank, toes, foot, new Vector3(0.058f, 0.05f, 0.062f), null, 14);

        for (int toe = 0; toe < 4; toe++)
        {
            float angle = toe < 3 ? (toe - 1) * 0.5f : MathF.PI;
            float size = toe switch { 1 => 0.3f, 3 => 0.2f, _ => 0.26f };
            Vector3 ahead = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            sculpt.Horn(shank, toes, [foot, foot + (ahead * size * 0.4f) + (Vector3.Up * 0.02f), (foot + (ahead * size * 0.75f)) with { Y = 0.045f }, (foot + (ahead * size)) with { Y = 0.04f }], new Profile((0, 0.04f), (0.4f, 0.034f), (0.8f, 0.031f), (1, 0.02f)), Vector3.Up, 1, 12, 10).Light((_, along, turn) => 0.35f * MathF.Cos(along * 34) * Hill(turn / 0.2f));
            sculpt.Horn(gold, toes, [(foot + (ahead * size * 0.92f)) with { Y = 0.045f }, (foot + (ahead * (size + 0.055f))) with { Y = 0.055f }, (foot + (ahead * (size + 0.12f))) with { Y = 0.008f }], new Profile((0, 0.024f), (0.5f, 0.018f), (1, 0.001f)), null, 1, 7, 8);
        }
    }

    private void Treasure(Sculpt sculpt, Hoard hoard, int line)
    {
        int[] links = Strings[line];
        Vector3[] places = [.. links.Select(Place)];
        Profile x = new([.. places.Select((place, index) => (index / 4f, place.X))]);
        Profile y = new([.. places.Select((place, index) => (index / 4f, place.Y))]);
        Profile z = new([.. places.Select((place, index) => (index / 4f, place.Z))]);
        Func<float, Bind> bones = Along((0.25f, links[0]), (0.5f, links[1]), (0.75f, links[2]), (1, links[3]));
        Limb thread = Limb.Path(at => new Vector3(x[at], y[at], z[at]), _ => 0.013f, bones, Vector3.Right);
        sculpt.Wrap(new Shell(thread, 0, 1, 36, 7, cord) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 34) + (turn * 2)) * MathF.Tau));

        for (int knot = 1; knot < 9; knot++)
        {
            float at = knot / 8f;
            Bind bind = bones(at);
            Vector3 top = thread.At(at, 0.25f, -0.013f) + new Vector3(0, -0.01f, 0);
            sculpt.Ball(cord, bind, top + new Vector3(0, 0.01f, 0), Vector3.One * 0.026f, null, 10);
            float turn = (knot * 1.7f) + line;

            switch (((knot * 3) + (line * 5)) % 9)
            {
                case 0 or 5:
                    hoard.Coin(bind, top, 0.065f + (0.012f * Roll(knot + line)), turn);
                    break;

                case 1 or 4 or 7:
                    hoard.Shard(bind, top, 0.2f + (0.1f * Roll((knot * 7) + line)), turn);
                    break;

                case 2:
                    hoard.Key(bind, top, 0.2f, turn);
                    break;

                case 3 or 6:
                    hoard.Spoon(bind, top, 0.27f, turn);
                    break;

                default:
                    hoard.Mirror(bind, top, 0.1f, turn);
                    break;
            }
        }
    }

    // The pieces it likes best hang around its neck.
    private void Necklace(Sculpt sculpt, Hoard hoard, Limb trunk, Func<float, Bind> bones)
    {
        float Low(float turn)
            => 0.735f - (0.075f * MathF.Pow(MathF.Max(MathF.Cos((turn - 0.25f) * MathF.Tau), 0), 2));
        Limb loop = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                return trunk.At(Low(along) + (MathF.Sin(angle) * (0.011f + ease)), along, 0.022f + (MathF.Cos(angle) * (0.013f + ease)));
            },
            (along, _) => bones(Low(along)));
        sculpt.Wrap(new Shell(loop, 0, 1, 60, 8, cord)).Light((_, along, turn) => 0.5f * MathF.Sin(((along * 60) + (turn * 2)) * MathF.Tau));

        foreach ((float turn, int kind) in new[] { (0.25f, 0), (0.2f, 1), (0.305f, 1), (0.15f, 2), (0.355f, 3) })
        {
            Vector3 top = trunk.At(Low(turn) - 0.008f, turn, 0.05f);
            Bind bind = bones(Low(turn));
            float facing = MathF.Atan2(top.X, top.Z - 0.3f) * 0.8f;

            switch (kind)
            {
                case 0:
                    hoard.Mirror(bind, top, 0.085f, facing);
                    break;

                case 1:
                    hoard.Shard(bind, top, 0.17f, facing);
                    break;

                case 2:
                    hoard.Coin(bind, top, 0.055f, facing);
                    break;

                default:
                    hoard.Key(bind, top, 0.15f, facing);
                    break;
            }
        }
    }

    private int Carrier(int wing, int feather)
        => feather < 3 ? Arms[wing] : feather < 9 ? Elbows[wing] : Wrists[wing];

    // Where a feather grows: spread evenly along the bone that carries it.
    private Vector3 Root(int side, int feather)
    {
        (Vector3 from, Vector3 to, float share) = feather < 3
            ? (new Vector3(0.36f, 1.72f, 0.05f), new Vector3(0.94f, 1.72f, -0.08f), (feather + 0.5f) / 3)
            : feather < 9
                ? (new Vector3(0.94f, 1.72f, -0.08f), new Vector3(1.68f, 1.72f, 0.14f), (feather - 2.6f) / 6)
                : (new Vector3(1.68f, 1.72f, 0.14f), new Vector3(2.16f, 1.72f, 0.09f), (feather - 8.7f) / 7);
        Vector3 place = from.Lerp(to, share);
        return new Vector3(side * place.X, place.Y, place.Z);
    }
}
