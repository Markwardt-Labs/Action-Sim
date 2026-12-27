namespace Markwardt.LingeringSky;

/// <summary>
/// How the boat mallet is held and swung. All of it is weight: it rests on the shoulder, is heaved up slowly with the whole body
/// beneath it, comes down faster than it went up, and stays where it fell until it is dragged out again.
/// </summary>
internal sealed class MalletArt : ToolDraft
{
    /// <summary>Draws every hold and every blow.</summary>
    /// <param name="smith">Who knows how long the mallet is.</param>
    public MalletArt(Toolsmith smith)
    {
        Holds = new ToolArt
        {
            Length = smith.MalletLength,
            Girth = 0.05f,
            Stand = shouldered,
            Ease = shouldered with { Grip = new(-0.24f, -0.04f, 0.27f), Way = new(-0.2f, 0.52f, -0.83f), Both = 0, Follow = 0.6f },
            Run = shouldered with { Grip = new(-0.23f, -0.03f, 0.28f), Way = new(-0.2f, 0.54f, -0.82f), Both = 0, Follow = 0.6f },
            Air = shouldered with { Grip = new(-0.22f, 0.02f, 0.28f), Way = new(-0.36f, 0.82f, -0.42f) },
            Guard = new(new(-0.24f, 0.02f, 0.4f), new(-0.72f, 0.66f, 0.12f), new(0.1f, 0.1f, 1), -0.34f, 1, 0, 0.35f),
            Step = shouldered with { Grip = new(-0.2f, -0.02f, 0.28f), Way = new(-0.42f, 0.86f, -0.28f) },
            Struck = new(new(-0.2f, -0.06f, 0.3f), new(-0.6f, 0.72f, -0.2f), ahead, -0.26f),
            Roll = new(new(-0.24f, -0.3f, 0.34f), new(-1, 0, 0.05f), new(0, 0.1f, 1), -0.32f, 1, -0.1f, 1),
            Charge = coiled,
            Coil = new(new(0, -0.2f, -0.11f), new(-42, 0, 0), new(-58, 2, 8), Fore, Aft, 8, 40)
        };
        StanceBeat ready = Body(0, new(0, -0.1f, 0), new(-20, 0, 0), new(-18, 6, 0));

        Moves = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Mallet1] = Move(
                ready,
                Body(8, new(0, -0.17f, -0.08f), new(-38, 0, 0), new(-48, 4, 6)),
                Body(14, new(0, -0.2f, -0.11f), new(-42, 0, 0), new(-58, 2, 8)),
                Body(20, new(0, -0.06f, 0), new(-28, -5, 0), new(-34, -13, 2), left: new(0.14f, 0, 0.4f)),
                Body(25, new(0, -0.07f, 0.1f), new(-5, 0, 0), new(-8, -8, 0), left: far),
                Body(29, new(0, -0.27f, 0.16f), new(8, 14, 0), new(12, 36, 0), left: far, nod: 6),
                Body(32, new(0, -0.35f, 0.16f), new(10, 18, 0), new(14, 50, 0), left: far, nod: 10),
                Body(36, new(0, -0.32f, 0.15f), new(10, 16, 0), new(13, 46, 0), left: far, nod: 8),
                Body(46, new(0, -0.33f, 0.14f), new(9, 16, 0), new(12, 47, 0), left: far, nod: 6),
                Body(62, new(0, -0.18f, 0.02f), new(-8, 5, 0), new(-10, 20, 0), left: Fore),
                ready with { Tick = 78 }) with
            {
                Lands = 31,
                Wield = new(
                    new(0, shouldered),
                    Hold(8, new(-0.32f, -0.02f, 0.06f), new(-0.34f, 0.5f, -0.8f), back, close),
                    new(14, coiled),
                    Hold(20, new(-0.24f, 0.24f, 0.04f), new(-0.2f, 0.72f, -0.66f), back, close),
                    Hold(24, new(-0.12f, 0.4f, 0.16f), new(-0.05f, 0.99f, 0.05f), ahead, close),
                    Hold(27, new(-0.03f, 0.2f, 0.42f), new(0, 0.46f, 0.88f), new(0, -0.8f, 0.4f), close),
                    Hold(29, new(0, -0.06f, 0.47f), new(0, -0.3f, 0.95f), under, close),
                    Hold(31, new(0, -0.28f, 0.4f), new(0.02f, -0.76f, 0.65f), under, close),
                    Hold(34, new(0, -0.24f, 0.42f), new(0.02f, -0.68f, 0.73f), under, close),
                    Hold(37, new(0, -0.27f, 0.41f), new(0.02f, -0.76f, 0.65f), under, close),
                    Hold(46, new(0, -0.26f, 0.4f), new(0.04f, -0.75f, 0.66f), under, close),
                    Hold(60, new(-0.08f, -0.1f, 0.4f), new(-0.44f, 0.3f, 0.85f), new(0.1f, -0.9f, 0.3f), close),
                    Hold(68, new(-0.16f, 0, 0.34f), new(-0.6f, 0.78f, 0.05f), ahead, close),
                    new(78, shouldered))
            },
            [MoveId.Mallet2] = Move(
                Body(0, new(0, -0.3f, 0.12f), new(6, 14, 0), new(10, 40, 0), left: far, nod: 6),
                Body(9, new(0.03f, -0.24f, 0.02f), new(24, 8, 0), new(38, 24, -4), left: far),
                Body(19, new(0.05f, -0.21f, -0.02f), new(34, 0, 0), new(62, 10, -8), left: far),
                Body(26, new(0.02f, -0.2f, 0.06f), new(16, 0, 0), new(36, 10, -4), left: far, right: near),
                Body(31, new(-0.02f, -0.24f, 0.14f), new(-6, 4, 0), new(-4, 16, 2), left: far, right: near),
                Body(35, new(-0.05f, -0.22f, 0.12f), new(-26, 2, 0), new(-40, 10, 6), left: far, right: near),
                Body(43, new(-0.08f, -0.16f, 0.06f), new(-38, 0, 0), new(-66, 2, 8), left: far, right: near),
                Body(58, new(-0.06f, -0.15f, 0.04f), new(-34, 0, 0), new(-56, 4, 7), left: far, right: near),
                ready with { Tick = 86 }) with
            {
                Wield = new(
                    Hold(0, new(0, -0.26f, 0.38f), new(0.06f, -0.66f, 0.75f), under, close),
                    Hold(9, new(0.12f, -0.26f, 0.3f), new(0.72f, -0.56f, 0.4f), new(0.4f, -0.7f, -0.6f), close),
                    Hold(19, new(0.17f, -0.12f, 0.2f), new(0.92f, 0.04f, -0.38f), new(0, -0.8f, -0.5f), close),
                    Hold(24, new(0.15f, -0.1f, 0.3f), new(0.97f, 0, 0.22f), new(0.2f, -0.7f, -0.6f), close),
                    Hold(28, new(0.07f, -0.11f, 0.42f), new(0.66f, -0.02f, 0.75f), new(0.78f, -0.3f, -0.6f), close),
                    Hold(31, new(-0.04f, -0.1f, 0.47f), new(0, 0.02f, 1), new(1, -0.3f, 0.1f), close),
                    Hold(34, new(-0.17f, -0.05f, 0.4f), new(-0.7f, 0.08f, 0.7f), new(0.7f, -0.2f, 0.7f), close),
                    Hold(38, new(-0.27f, 0, 0.2f), new(-0.98f, 0.18f, -0.04f), new(0.1f, -0.1f, 1), close),
                    Hold(44, new(-0.3f, 0.04f, 0.1f), new(-0.8f, 0.34f, -0.5f), new(-0.3f, 0.2f, 1), close),
                    Hold(58, new(-0.28f, 0.03f, 0.14f), new(-0.6f, 0.5f, -0.62f), new(0, 0.5f, 0.9f), close),
                    new(86, shouldered))
            },
            [MoveId.MalletHalf] = Move(
                Body(0, new(0, -0.23f, -0.13f), new(-42, 0, 0), new(-60, 2, 8)),
                Body(6, new(0, -0.08f, 0), new(-26, -5, 0), new(-30, -12, 2), left: new(0.14f, 0, 0.4f)),
                Body(10, new(0, -0.1f, 0.12f), new(-2, 2, 0), new(-4, -2, 0), left: far),
                Body(14, new(0, -0.32f, 0.17f), new(9, 16, 0), new(12, 42, 0), left: far, nod: 8),
                Body(17, new(0, -0.37f, 0.17f), new(10, 18, 0), new(14, 52, 0), left: far, nod: 10),
                Body(22, new(0, -0.33f, 0.15f), new(10, 16, 0), new(13, 46, 0), left: far, nod: 8),
                Body(38, new(0, -0.34f, 0.14f), new(9, 16, 0), new(12, 47, 0), left: far, nod: 6),
                Body(54, new(0, -0.16f, 0.02f), new(-8, 4, 0), new(-10, 16, 0)),
                ready with { Tick = 66 }) with
            {
                Lands = 16,
                Wield = Fall(0, 5, 9, 12, 14, 16, 38, 66)
            },
            [MoveId.MalletSmash] = Move(
                Body(0, new(0, -0.27f, -0.16f), new(-44, 0, 0), new(-64, 2, 8)),
                Body(5, new(0, 0.06f, -0.02f), new(-24, -8, 0), new(-28, -24, 2), left: new(0.14f, 0.16f, 0.34f), right: new(-0.16f, 0.1f, -0.16f)),
                Body(9, new(0, 0.1f, 0.12f), new(-2, -4, 0), new(-4, -12, 0), left: far + new Vector3(0, 0.18f, 0), right: new(-0.17f, 0.2f, -0.2f)),
                Body(13, new(0, -0.3f, 0.2f), new(9, 18, 0), new(12, 44, 0), left: farther, right: wide, nod: 8),
                Body(16, new(0, -0.45f, 0.2f), new(10, 24, 0), new(14, 60, 0), left: farther, right: wide, nod: 12),
                Body(21, new(0, -0.4f, 0.18f), new(10, 20, 0), new(13, 54, 0), left: farther, right: wide, nod: 10),
                Body(44, new(0, -0.42f, 0.17f), new(9, 20, 0), new(12, 55, 0), left: farther, right: wide, nod: 6),
                Body(62, new(0, -0.18f, 0.02f), new(-8, 4, 0), new(-10, 18, 0)),
                ready with { Tick = 76 }) with
            {
                Lands = 16,
                Wield = Fall(0, 5, 9, 12, 14, 16, 44, 76)
            },
            [MoveId.MalletAir] = Move(
                Body(0, new(0, 0, 0), new(-16, 0, 0), new(-18, 0, 0)),
                Body(10, new(0, 0, 0), new(-26, -6, 0), new(-46, -16, 4)),
                Body(16, new(0, 0, 0), new(-10, -8, 0), new(-14, -20, 0)),
                Body(21, new(0, 0, 0), new(4, 10, 0), new(8, 30, 0), nod: 8),
                Body(26, new(0, 0, 0), new(6, 16, 0), new(10, 46, 0), nod: 12),
                Body(40, new(0, 0, 0), new(4, 12, 0), new(6, 38, 0), nod: 8),
                Body(56, new(0, -0.06f, 0), new(-12, 0, 0), new(-14, 8, 0))) with
            {
                Wield = Fall(0, 11, 16, 19, 21, 25, 40, 56),
                Flight = new(new(0, Gathered, Gathered, 4), new(10, Raised, Trailing, -14), new(16, Raised, Trailing, -10), new(23, Stretched, Gathered, 22), new(40, Gathered, Trailing, 16), new(56, Hanging, Trailing, 6))
            },
            [MoveId.Riposte] = Move(
                Body(0, new(0, -0.14f, -0.04f), new(-24, 0, 0), new(-30, 0, 4)),
                Body(5, new(0, -0.04f, 0.04f), new(-14, -4, 0), new(-16, -10, 0), left: far),
                Body(9, new(0, -0.24f, 0.16f), new(8, 14, 0), new(10, 36, 0), left: far, nod: 6),
                Body(13, new(0, -0.35f, 0.16f), new(10, 18, 0), new(14, 50, 0), left: far, nod: 10),
                Body(24, new(0, -0.32f, 0.14f), new(9, 16, 0), new(12, 46, 0), left: far, nod: 6),
                ready with { Tick = 46 }) with
            {
                Lands = 12,
                Wield = new(
                    new(0, new(new(-0.24f, 0.02f, 0.4f), new(-0.5f, 0.82f, 0.1f), new(0.1f, 0.1f, 1), -0.26f, 1, 0, 0.35f)),
                    Hold(6, new(-0.16f, 0.24f, 0.27f), new(-0.2f, 0.96f, -0.1f), ahead, close),
                    Hold(9, new(-0.03f, 0.16f, 0.44f), new(0, 0.3f, 0.95f), new(0, -0.9f, 0.3f), close),
                    Hold(12, new(0, -0.27f, 0.4f), new(0.02f, -0.74f, 0.67f), under, close),
                    Hold(23, new(0, -0.26f, 0.4f), new(0.03f, -0.72f, 0.7f), under, close),
                    Hold(38, new(-0.14f, -0.02f, 0.36f), new(-0.6f, 0.66f, 0.4f), new(0.1f, -0.4f, 0.9f), close),
                    new(46, shouldered))
            },
            [MoveId.SpringUp] = Whirl(new(-16, 0, 0), 1) with
            {
                Wield = new(
                    Hold(0, new(-0.14f, -0.16f, 0.36f), new(-0.5f, 0.3f, 0.8f), new(1, 0, 0.6f), close),
                    Hold(6, new(-0.06f, -0.14f, 0.45f), new(-0.05f, 0, 1), new(1, -0.3f, 0), close),
                    Hold(16, new(-0.06f, -0.12f, 0.45f), new(0.1f, 0.05f, 1), new(1, -0.3f, 0), close),
                    Hold(26, new(-0.12f, -0.1f, 0.38f), new(-0.24f, 0.6f, 0.75f), new(0.5f, -0.4f, 0.7f), close),
                    new(44, shouldered))
            }
        };
    }

    private readonly float close = -0.24f;
    private readonly Vector3 ahead = new(0.05f, 0.05f, 1);
    private readonly Vector3 back = new(0.2f, 0.8f, 0.55f);
    private readonly Vector3 under = new(0, -0.8f, -0.55f);
    private readonly Vector3 far = new(0.15f, 0, 0.46f);
    private readonly Vector3 farther = new(0.17f, 0, 0.52f);
    private readonly Vector3 near = new(-0.17f, 0, -0.08f);
    private readonly Vector3 wide = new(-0.19f, 0, -0.34f);
    private readonly Grasp shouldered = new(new(-0.2f, -0.02f, 0.24f), new(-0.3f, 0.66f, -0.68f), new(0, 0.8f, 0.6f), -0.22f, 1, 0, 0.25f);
    private readonly Grasp coiled = new(new(-0.33f, -0.06f, 0), new(-0.34f, 0.36f, -0.87f), new(0.2f, 0.85f, 0.45f), -0.24f, 1, 0, 0);

    /// <inheritdoc />
    public override ToolArt? Holds { get; }

    /// <inheritdoc />
    public override IReadOnlyDictionary<MoveId, MoveArt> Moves { get; }

    // From behind the shoulder over the head and down before the feet, where it stays for a while.
    private Wield Fall(int start, int rising, int top, int over, int level, int down, int drawn, int end)
        => new(
            new(start, coiled with { Grip = coiled.Grip + new Vector3(0, -0.03f, -0.02f) }),
            Hold(rising, new(-0.22f, 0.28f, 0.04f), new(-0.18f, 0.78f, -0.6f), back, close),
            Hold(top, new(-0.1f, 0.42f, 0.18f), new(-0.04f, 0.99f, 0.14f), ahead, close),
            Hold(over, new(-0.02f, 0.18f, 0.43f), new(0, 0.42f, 0.9f), new(0, -0.8f, 0.4f), close),
            Hold(level, new(0, -0.08f, 0.47f), new(0, -0.34f, 0.94f), under, close),
            Hold(down, new(0, -0.28f, 0.4f), new(0.02f, -0.78f, 0.63f), under, close),
            Hold(down + 3, new(0, -0.24f, 0.42f), new(0.02f, -0.68f, 0.73f), under, close),
            Hold(down + 6, new(0, -0.27f, 0.41f), new(0.02f, -0.77f, 0.64f), under, close),
            Hold(drawn, new(0, -0.26f, 0.4f), new(0.03f, -0.76f, 0.65f), under, close),
            Hold(Mathf.RoundToInt(Mathf.Lerp(drawn, end, 0.55f)), new(-0.12f, -0.06f, 0.38f), new(-0.6f, 0.55f, 0.58f), new(0.1f, -0.7f, 0.6f), close),
            new(end, shouldered));
}
