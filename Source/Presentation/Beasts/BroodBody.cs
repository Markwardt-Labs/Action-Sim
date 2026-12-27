namespace Markwardt.LingeringSky;

/// <summary>A brood: the paper husk of a lantern fruit on four legs like twigs, lit from within, whose lobes hang open below and let motes out.</summary>
internal sealed class BroodBody : BeastBody
{
    /// <summary>Lays out its joints.</summary>
    public BroodBody()
    {
        Trunk = Joint(-1, new Vector3(0, 0.95f, 0));
        Husk = Joint(Trunk, new Vector3(0, 1.3f, 0));
        Stem = Chain(Husk, new(0, 2.14f, 0), new(0.01f, 2.34f, -0.03f), new(0.04f, 2.5f, 0.03f));
        Lobes = [.. Enumerable.Range(0, 5).Select(lobe => Joint(Husk, Round(Middle(lobe), 0.8f, 1.16f)))];
        Hips = [.. feet.Select(turn => Joint(Trunk, Round(turn, 0.3f, 0.82f)))];
        Knees = [.. feet.Select((turn, leg) => Joint(Hips[leg], Round(turn, 0.93f, 1.02f)))];
        Feet = [.. feet.Select(turn => Round(turn, 1.12f, 0.015f))];
    }

    private readonly Paint paper = new(new Color(0.93f, 0.78f, 0.82f), 0.05f, 0.16f);
    private readonly Paint warm = new(new Color(1, 0.7f, 0.42f));
    private readonly Paint rim = new(new Color(0.86f, 0.3f, 0.47f));
    private readonly Paint vein = new(new Color(0.56f, 0.26f, 0.5f));
    private readonly Paint bark = new(new Color(0.33f, 0.24f, 0.5f), 0.15f);
    private readonly Paint ember = new(new Color(1, 0.76f, 0.32f), 0, 1);
    private readonly Paint spark = new(new Color(1, 0.42f, 0.2f), 0, 0.9f);
    private readonly Paint inside = new(new Color(1, 0.45f, 0.4f), 0, 0.75f);
    private readonly Profile girth = new((0, 0.03f), (0.03f, 0.13f), (0.08f, 0.25f), (0.16f, 0.45f), (0.28f, 0.68f), (0.42f, 0.84f), (0.54f, 0.87f), (0.66f, 0.8f), (0.8f, 0.64f), (0.92f, 0.5f), (1.1f, 0.38f));
    private readonly float[] feet = [0.18f, -0.18f, 0.4f, -0.4f];

    /// <summary>The middle of the body, which everything hangs on.</summary>
    public int Trunk { get; }

    /// <summary>The husk, which can swell and shrink by itself.</summary>
    public int Husk { get; }

    /// <summary>The stem on top, from the husk to its end.</summary>
    public int[] Stem { get; }

    /// <summary>The five lobes the husk opens with, from the left one of the two in front around it.</summary>
    public int[] Lobes { get; }

    /// <summary>Where the legs grow: the left and the right one in front, and those behind.</summary>
    public int[] Hips { get; }

    /// <summary>The knees in the same order.</summary>
    public int[] Knees { get; }

    /// <summary>Where the feet stand at rest in the same order.</summary>
    public Vector3[] Feet { get; }

    /// <summary>Gets which way a lobe faces.</summary>
    /// <param name="lobe">The number of the lobe.</param>
    /// <returns>The direction, level with the ground.</returns>
    public Vector3 Facing(int lobe)
        => Round(Middle(lobe), 1, 0);

    /// <inheritdoc />
    public override void Build(Sculpt sculpt)
    {
        Bind husk = Bind.To(Husk);
        Limb fruit = new(
            (along, turn, ease) =>
            {
                float ridge = MathF.Cos((turn - 0.1f) * MathF.Tau * 5);
                float full = Mathf.SmoothStep(0, 0.3f, along);
                float radius = (girth[along] * (1 + (0.085f * full * ridge) + (0.03f * full * MathF.Pow(MathF.Max(ridge, 0), 6)))) + ease;
                return new Vector3(MathF.Sin(turn * MathF.Tau) * radius, Mathf.Lerp(2.2f, 0.62f, along) + (0.03f * MathF.Sin((turn * MathF.Tau) + 1) * full), MathF.Cos(turn * MathF.Tau) * radius);
            },
            (_, _) => husk);
        Sheet dome = sculpt.Wrap(new Shell(fruit, 0, 0.63f, 40, 100, paper) { Thickness = 0.02f, Lining = inside });
        Paper(dome, 0);
        Sheet? lobes = null;

        for (int lobe = 0; lobe < 5; lobe++)
        {
            float middle = Middle(lobe);
            Bind leaf = Bind.To(Lobes[lobe]);
            Limb blade = new((along, turn, ease) => fruit.At(along, middle + turn, ease), (along, _) => husk.Mix(leaf, Mathf.SmoothStep(0.56f, 0.72f, along)));
            bool isFirst = lobes is null;
            lobes = sculpt.Wrap(new Shell(blade, 0.55f, 1.12f, 24, 18, paper)
            {
                Sheet = lobes,
                Thickness = 0.018f,
                Lining = inside,
                Ease = (along, turn) => 0.002f + (0.016f * Mathf.SmoothStep(0.56f, 0.66f, along)) + (0.17f * MathF.Pow(Math.Clamp((along - 0.6f) / 0.52f, 0, 1), 3)) + (0.014f * Mathf.SmoothStep(0.66f, 0.8f, along) * MathF.Sin(along * 40) * MathF.Abs(turn) * 10),
                Span = along =>
                {
                    float share = Math.Clamp((along - 0.55f) / 0.57f, 0, 1);
                    float reach = MathF.Max(0.1f * MathF.Pow(1 - MathF.Pow(share, 2.4f), 0.85f), 0.0015f);
                    return (-reach, reach);
                }
            });

            if (isFirst)
            {
                Paper(lobes, 0.1f);
                lobes.Trim(rim, 0.02f, Edges.Sides, 0.5f);
            }
        }

        Look(sculpt, fruit);
        sculpt.Ball(ember, husk, new Vector3(0, 1.32f, 0), new Vector3(0.36f, 0.42f, 0.36f), null, 22).Light((_, along, turn) => 0.4f * Rough(turn * 14, along * 6));
        Crown(sculpt, fruit, husk);

        for (int leg = 0; leg < feet.Length; leg++)
        {
            Leg(sculpt, leg);
        }
    }

    // Paper that was folded and smoothed out again: a rib down each ridge, veins that branch off it, creases in between, and the light of the inside that shines through further down.
    private void Paper(Sheet sheet, float shift)
    {
        // How far from the nearest rib a place is, in shares of the way to the next valley.
        float Off(float turn)
        {
            float place = Mathf.PosMod((turn + shift) * 5, 1) - 0.5f;
            return place * 2;
        }

        sheet.Cover(warm, (_, along, _) => (along - 0.52f) * sheet.Pace, 0.55f);
        sheet.Cover(rim, (_, along, _) => (along - 1.02f) * sheet.Pace, 0.22f);
        sheet.Cover(new Paint(new Color(0.72f, 0.56f, 0.8f)), (_, along, _) => (0.13f - along) * sheet.Pace, 0.4f);
        sheet.Light((_, along, turn) => (0.32f * Rough(turn * 55, along * 13)) + (0.16f * Rough(turn * 130, (along * 40) + 7)) - (0.3f * MathF.Pow(MathF.Abs(Off(turn)), 6)) + (0.2f * Hill(Off(turn) / 0.5f)));
        sheet.Cover(vein, (_, along, turn) =>
        {
            float off = Off(turn);
            float arm = MathF.Abs(off) * sheet.Girth(along) * 0.1f;
            float rib = 0.0085f - (arm * 1.1f);
            float rows = (along * 11) - (MathF.Abs(off) * 1.4f) + (0.12f * Rough(turn * 40, along * 9));
            float branch = 0.0042f * (1.15f - MathF.Abs(off)) - (MathF.Abs(rows - MathF.Round(rows)) / 11 * sheet.Pace * 0.62f);
            float fork = (along * 26) + (off * 3.6f) + (0.35f * Rough((turn * 60) + 9, along * 22));
            float net = 0.0017f - (MathF.Abs(fork - MathF.Round(fork)) / 26 * sheet.Pace * 0.6f);
            return MathF.Max(rib, MathF.Max(branch, net));
        }, 0.004f);
        sheet.Light((_, along, turn) =>
        {
            float arm = MathF.Abs(Off(turn)) * sheet.Girth(along) * 0.1f;
            return (0.55f * Hill((arm - 0.017f) / 0.008f)) - (0.3f * Hill((arm - 0.036f) / 0.012f));
        });
    }

    // Two torn holes that slant toward each other and a few that moths have eaten, all with the light behind them.
    private void Look(Sculpt sculpt, Limb fruit)
    {
        Paint burnt = new(new Color(0.3f, 0.12f, 0.3f));

        foreach (int side in Sides)
        {
            Hole(new Vector2(side * 0.06f, 0.37f), new Vector2(0.15f, 0.085f), side * 0.42f, 0.55f, side * 3);
        }

        (float Turn, float Along, float Size)[] moths = [(0.012f, 0.27f, 0.024f), (-0.125f, 0.5f, 0.034f), (0.16f, 0.31f, 0.028f), (0.215f, 0.47f, 0.04f), (-0.23f, 0.3f, 0.036f), (-0.33f, 0.45f, 0.042f), (0.36f, 0.35f, 0.034f), (0.46f, 0.5f, 0.03f), (-0.44f, 0.24f, 0.024f)];

        foreach ((float turn, float along, float size) in moths)
        {
            Hole(new Vector2(turn, along), new Vector2(size, size * 0.85f), turn * 9, 0, turn * 50);
        }

        void Hole(Vector2 at, Vector2 radii, float slant, float lid, float seed)
        {
            Patch(sculpt, fruit, burnt, at, radii * 1.28f, slant, lid, 0.004f, 0.16f, seed).Light((_, along, _) => 0.4f * Hill((along - 0.93f) / 0.05f));
            Patch(sculpt, fruit, spark, at, radii * 0.92f, slant, lid, 0.009f, 0.16f, seed).Cover(ember, (_, along, _) => (0.5f - along) * 0.1f, 0.05f);
        }
    }

    // The stem it once hung by, bent into a hook, and the withered leaves around its foot.
    private void Crown(Sculpt sculpt, Limb fruit, Bind husk)
    {
        Func<float, Bind> bones = Along((0.12f, Husk), (0.4f, Stem[0]), (0.7f, Stem[1]), (1, Stem[2]));
        Profile thick = new((0, 0.13f), (0.12f, 0.085f), (0.35f, 0.05f), (0.7f, 0.042f), (0.93f, 0.062f), (1, 0.03f));
        Profile x = new((0, 0), (0.4f, 0.01f), (0.75f, 0.05f), (1, 0.09f));
        Profile y = new((0, 2.1f), (0.35f, 2.33f), (0.65f, 2.52f), (0.85f, 2.55f), (1, 2.47f));
        Profile z = new((0, 0), (0.35f, -0.035f), (0.65f, 0.02f), (0.85f, 0.12f), (1, 0.19f));
        Limb stem = Hull(at => new Vector3(x[at], y[at], z[at]), at => thick[at], at => thick[at], at => thick[at], bones, Vector3.Back);
        sculpt.Wrap(new Shell(stem, 0, 1, 26, 16, bark) { IsClosedAtStart = true, IsClosedAtEnd = true })
            .Light((_, along, turn) => (0.35f * MathF.Cos((turn * 5 * MathF.Tau) + (along * 9))) + (0.25f * Rough(turn * 9, along * 16)));
        Sheet? sheet = null;

        for (int leaf = 0; leaf < 5; leaf++)
        {
            float middle = leaf / 5f;
            float reach = 0.3f + (0.09f * Roll(leaf + 3));
            Limb blade = new((along, turn, ease) => fruit.At(along, middle + turn, ease), (_, _) => husk);
            sheet = sculpt.Wrap(new Shell(blade, 0.02f, reach, 14, 10, bark)
            {
                Sheet = sheet,
                Thickness = 0.014f,
                Lining = bark.Lit(-0.15f),
                Ease = (along, turn) => 0.014f + (0.13f * MathF.Pow(along / reach, 3)) + (0.03f * MathF.Pow(MathF.Abs(turn) / 0.08f, 2)),
                Span = along =>
                {
                    float share = Math.Clamp((along - 0.02f) / (reach - 0.02f), 0, 1);
                    float half = MathF.Max((0.085f - (0.02f * share)) * MathF.Pow(1 - MathF.Pow(share, 1.7f), 0.8f), 0.002f);
                    return (-half, half);
                }
            });
        }

        sheet!.Light((across, along, _) => (0.5f * along) - (0.6f * Hill(across / 0.007f)) + (0.3f * Hill((MathF.Abs(across) - 0.017f) / 0.009f)) + (0.2f * MathF.Cos((MathF.Abs(across) * 90) - (along * 60)))).Trim(rim, 0.008f, Edges.Sides, 0.4f);
    }

    private void Leg(Sculpt sculpt, int leg)
    {
        Vector3 hip = Place(Hips[leg]);
        Vector3 knee = Place(Knees[leg]);
        Vector3 foot = Feet[leg];
        Vector3 outward = Round(feet[leg], 1, 0);
        Vector3 start = hip - (outward * 0.12f);
        float bend = start.DistanceTo(knee) / (start.DistanceTo(knee) + knee.DistanceTo(foot));
        Func<float, Bind> bones = Along((bend, Hips[leg]), (1, Knees[leg]));
        Profile thick = new((0, 0.07f), (bend * 0.5f, 0.045f), (bend - 0.05f, 0.05f), (bend, 0.066f), (bend + 0.06f, 0.05f), (bend + 0.25f, 0.034f), (0.92f, 0.022f), (1, 0.003f));
        Vector3 Way(float at)
            => at < bend ? start.Lerp(knee, at / bend) + (Vector3.Up * 0.05f * MathF.Sin(MathF.PI * at / bend)) : knee.Lerp(foot, (at - bend) / (1 - bend)) + (outward * 0.07f * MathF.Sin(MathF.PI * (at - bend) / (1 - bend)));
        Limb limb = Hull(Way, at => thick[at], at => thick[at], at => thick[at], bones, Vector3.Up.Cross(outward));
        Sheet sheet = sculpt.Wrap(new Shell(limb, 0, 1, 44, 14, bark) { IsClosedAtStart = true, IsClosedAtEnd = true });
        sheet.Light((_, along, turn) => (0.3f * MathF.Cos((turn * 4 * MathF.Tau) + (along * 14))) + (0.25f * Rough(turn * 8, along * 30)));
        sheet.Cover(rim, (_, along, _) => (along - 0.86f) * sheet.Pace, 0.16f);

        foreach ((float at, float size) in new[] { (bend, 0.15f), (bend + 0.2f, 0.08f), (bend * 0.55f, 0.07f) })
        {
            Vector3 root = Way(at);
            Vector3 up = (outward * 0.65f) + (Vector3.Up * (at <= bend ? 0.9f : 0.25f));
            sculpt.Horn(bark, bones(at), [root, root + (up * size * 0.6f), root + (up * size) + (Vector3.Up * size * 0.35f)], new Profile((0, 0.032f), (0.5f, 0.019f), (1, 0.001f)), null, 1, 7, 9).Light((_, along, _) => 0.4f * along);
        }
    }

    // Where around the husk the rib of a lobe runs: the mouth in front is a gap between two of them.
    private float Middle(int lobe)
        => (lobe + 0.5f) / 5;

    private Vector3 Round(float turn, float radius, float height)
        => new(MathF.Sin(turn * MathF.Tau) * radius, height, MathF.Cos(turn * MathF.Tau) * radius);
}
