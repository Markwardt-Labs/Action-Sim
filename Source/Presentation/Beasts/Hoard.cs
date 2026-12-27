namespace Markwardt.LingeringSky;

/// <summary>What a magpie has picked up: broken glass, spoons, coins, keys and a cracked mirror, each of which hangs down from a place.</summary>
/// <param name="sculpt">What they are made of. The pieces of one kind share a sheet.</param>
internal sealed class Hoard(Sculpt sculpt)
{
    private readonly Paint gold = new(new Color(1, 0.76f, 0.3f), 0.6f, 0.12f);
    private readonly Paint silver = new(new Color(0.8f, 0.86f, 0.95f), 0.7f, 0.08f);
    private readonly Paint glass = new(new Color(0.55f, 0.95f, 1), 0.7f, 0.55f);
    private readonly Paint pane = new(new Color(0.84f, 0.95f, 1), 0.8f, 0.4f);
    private readonly Paint dark = new(new Color(0.16f, 0.13f, 0.27f), 0.2f);
    private Sheet? shards;
    private Sheet? bowls;
    private Sheet? handles;
    private Sheet? coins;

    /// <summary>Hangs up a splinter of glass.</summary>
    /// <param name="bind">The joints it follows.</param>
    /// <param name="top">Where it hangs.</param>
    /// <param name="size">How long it is, in meters.</param>
    /// <param name="turn">Which way it is turned about its length, in radians.</param>
    public void Shard(Bind bind, Vector3 top, float size, float turn)
    {
        Vector3 facing = new(MathF.Sin(turn), 0, MathF.Cos(turn));
        Vector3 aside = Vector3.Up.Cross(facing);
        bool isFirst = shards is null;
        shards = sculpt.Horn(glass, bind, [top, top + new Vector3(0, -size * 0.35f, 0) + (aside * size * 0.07f), top + new Vector3(0, -size * 0.7f, 0) + (aside * size * 0.02f), top + new Vector3(0, -size, 0) - (aside * size * 0.08f)], new Profile((0, size * 0.03f), (0.25f, size * 0.17f), (0.55f, size * 0.15f), (1, size * 0.005f)), facing, 0.32f, 9, 6, shards);

        if (isFirst)
        {
            shards.Light((_, along, around) => (0.5f * MathF.Cos(around * MathF.Tau * 3)) + (0.3f * MathF.Sin((along * 7) + (around * 12))));
        }
    }

    /// <summary>Hangs up a spoon by the end of its handle.</summary>
    /// <param name="bind">The joints it follows.</param>
    /// <param name="top">Where it hangs.</param>
    /// <param name="size">How long it is, in meters.</param>
    /// <param name="turn">Which way it faces, in radians.</param>
    public void Spoon(Bind bind, Vector3 top, float size, float turn)
    {
        Vector3 facing = new(MathF.Sin(turn), 0, MathF.Cos(turn));
        handles = sculpt.Horn(silver, bind, [top, top + new Vector3(0, -size * 0.12f, 0), top + new Vector3(0, -size * 0.4f, 0) + (facing * size * 0.03f), top + new Vector3(0, -size * 0.7f, 0)], new Profile((0, size * 0.03f), (0.15f, size * 0.055f), (0.5f, size * 0.026f), (1, size * 0.03f)), facing, 0.45f, 12, 8, handles);
        bowls = Bowl(bind, top + new Vector3(0, -size * 0.82f, 0), size, facing);
    }

    /// <summary>Hangs up a coin.</summary>
    /// <param name="bind">The joints it follows.</param>
    /// <param name="top">Where it hangs.</param>
    /// <param name="radius">Its radius in meters.</param>
    /// <param name="turn">Which way it faces, in radians.</param>
    public void Coin(Bind bind, Vector3 top, float radius, float turn)
    {
        Vector3 facing = new(MathF.Sin(turn), 0, MathF.Cos(turn));
        Vector3 middle = top + new Vector3(0, -radius, 0);
        bool isFirst = coins is null;
        Limb disc = Limb.Path(along => middle + (facing * radius * 0.22f * (along - 0.5f)), along => radius * MathF.Pow(MathF.Max(MathF.Sin(MathF.PI * Math.Clamp(along, 0.02f, 0.98f)), 0), 0.12f), _ => bind, Vector3.Up);
        coins = sculpt.Wrap(new Shell(disc, 0, 1, 6, 22, gold) { Sheet = coins, IsClosedAtStart = true, IsClosedAtEnd = true });
        sculpt.Hoop(gold, bind, middle + (facing * radius * 0.11f), facing, radius * 0.68f, radius * 0.07f, 1, 22, 6);
        sculpt.Hoop(gold, bind, middle - (facing * radius * 0.11f), facing, radius * 0.68f, radius * 0.07f, 1, 22, 6);

        if (isFirst)
        {
            coins.Light((_, _, around) => 0.35f * MathF.Cos((around - 0.1f) * MathF.Tau * 2));
        }
    }

    /// <summary>Hangs up a key by its ring.</summary>
    /// <param name="bind">The joints it follows.</param>
    /// <param name="top">Where it hangs.</param>
    /// <param name="size">How long it is, in meters.</param>
    /// <param name="turn">Which way it faces, in radians.</param>
    public void Key(Bind bind, Vector3 top, float size, float turn)
    {
        Vector3 facing = new(MathF.Sin(turn), 0, MathF.Cos(turn));
        Vector3 aside = Vector3.Up.Cross(facing);
        sculpt.Hoop(gold, bind, top + new Vector3(0, -size * 0.18f, 0), facing, size * 0.15f, size * 0.04f, 1, 24, 8);
        sculpt.Turned(gold, bind, top + new Vector3(0, -size * 0.32f, 0), top + new Vector3(0, -size, 0), new Profile((0, size * 0.055f), (0.1f, size * 0.035f), (1, size * 0.035f)), null, 1, 6, 8);

        foreach (float at in new[] { 0.78f, 0.92f })
        {
            Vector3 root = top + new Vector3(0, -size * at, 0);
            sculpt.Turned(gold, bind, root, root + (aside * size * 0.2f), new Profile((0, size * 0.035f), (1, size * 0.03f)), null, 1, 3, 7);
        }
    }

    /// <summary>Hangs up a hand mirror whose pane is cracked.</summary>
    /// <param name="bind">The joints it follows.</param>
    /// <param name="top">Where it hangs.</param>
    /// <param name="radius">The radius of the pane, in meters.</param>
    /// <param name="turn">Which way it faces, in radians.</param>
    public void Mirror(Bind bind, Vector3 top, float radius, float turn)
    {
        Vector3 facing = new(MathF.Sin(turn), 0, MathF.Cos(turn));
        Basis turned = new(Vector3.Up, turn);
        Vector3 middle = top + new Vector3(0, -radius * 1.75f, 0);
        sculpt.Turned(gold, bind, top, top + new Vector3(0, -radius * 0.75f, 0), new Profile((0, radius * 0.16f), (0.2f, radius * 0.22f), (0.5f, radius * 0.12f), (1, radius * 0.17f)), null, 1, 10, 10);
        sculpt.Ball(dark, bind, middle, new Vector3(radius * 0.96f, radius * 0.96f, radius * 0.1f), turned, 26);
        Sheet face = sculpt.Ball(pane, bind, middle + (facing * radius * 0.05f), new Vector3(radius * 0.88f, radius * 0.88f, radius * 0.1f), turned, 26);
        float wide = radius * 0.03f;
        Paint crack = dark with { Glow = pane.Glow };

        // The crack runs from one blow near the middle out to the frame in six arms.
        foreach ((Vector2 through, Vector2 to) in new[] { (new Vector2(0.2f, 0.62f), new Vector2(0.45f, 0.84f)), (new Vector2(-0.18f, 0.66f), new Vector2(-0.28f, 0.88f)), (new Vector2(0.32f, 0.46f), new Vector2(0.75f, 0.4f)), (new Vector2(-0.34f, 0.44f), new Vector2(-0.7f, 0.52f)), (new Vector2(0.1f, 0.34f), new Vector2(0.24f, 0.14f)), (new Vector2(-0.2f, 0.32f), new Vector2(-0.32f, 0.16f)) })
        {
            face.Line(crack, 0, wide, [new(0.04f * radius, 0.52f), new(through.X * radius, through.Y), new(to.X * radius, to.Y)], false, 0.5f);
        }

        face.Light((across, along, _) => 0.55f * Hill(((across / radius) + (along * 2) - 1.35f) / 0.16f) * (MathF.Abs(across) < radius ? 1 : 0));
        sculpt.Hoop(gold, bind, middle, facing, radius, radius * 0.14f, 1, 40, 10);
    }

    private Sheet Bowl(Bind bind, Vector3 middle, float size, Vector3 facing)
    {
        Limb bowl = Limb.Path(along => middle + new Vector3(0, size * 0.18f * (1 - (2 * along)), 0) - (facing * size * 0.04f * MathF.Sin(MathF.PI * along)), along => size * 0.105f * MathF.Pow(MathF.Max(MathF.Sin(MathF.PI * Math.Clamp(along, 0.03f, 0.97f)), 0), 0.6f), _ => bind, facing, 0.3f);
        bool isFirst = bowls is null;
        Sheet sheet = sculpt.Wrap(new Shell(bowl, 0, 1, 10, 14, silver) { Sheet = bowls, IsClosedAtStart = true, IsClosedAtEnd = true });
        return isFirst ? sheet.Light((_, along, around) => (0.6f * Hill((along - 0.35f) / 0.12f)) - (0.5f * Hill((along - 0.62f) / 0.14f)) - (0.35f * Hill(around / 0.08f))) : sheet;
    }

    private float Hill(float distance)
        => MathF.Exp(-distance * distance);
}
