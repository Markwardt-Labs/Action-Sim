namespace Markwardt.LingeringSky;

/// <summary>
/// How a blade is led in the combos a hero fights on the ground and begins in the air. It is long, so it goes out wide around the
/// body: up from the hip, back across, and straight ahead from the shoulder, while the free arm balances it and stays clear.
/// </summary>
internal sealed class BladeArt : ToolDraft
{
    /// <summary>Draws every blow.</summary>
    public BladeArt()
    {
        StanceBeat ready = Body(0, new(0, -0.1f, 0), new(-20, 0, 0), new(-16, 8, 0));
        Vector3 leap = new(0, 0.3f, 0);

        Moves = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Slash1] = Move(
                ready,
                Body(7, new(-0.02f, -0.2f, -0.05f), new(-34, 0, 0), new(-52, 10, 5)),
                Body(11, new(0, -0.23f, 0.08f), new(-14, 4, 0), new(-20, 18, 2), left: LeftAhead),
                Body(17, new(0.03f, -0.12f, 0.15f), new(12, 0, 0), new(34, -2, -4), left: LeftLunge, right: RightBehind),
                Body(24, new(0.03f, -0.13f, 0.13f), new(16, 0, 0), new(42, -4, -5), left: LeftLunge, right: RightBehind),
                ready with { Tick = 42 }) with
            {
                Right = new(new(0, Poised), new(7, gathered), new(11, scooping), new(14, level), new(17, lifted), new(22, shouldered), new(28, shouldered), new(42, Poised)),
                Left = new(new(0, Warding), new(7, Reaching), new(13, Warding), new(18, Pulled), new(28, Pulled), new(42, Warding))
            },
            [MoveId.Slash2] = Move(
                Body(0, new(0.03f, -0.13f, 0.13f), new(16, 0, 0), new(42, -4, -5), left: LeftLunge, right: RightBehind),
                Body(6, new(0.04f, -0.16f, 0.04f), new(24, 0, 0), new(56, 0, -6), left: LeftLunge, right: RightBehind),
                Body(11, new(0.01f, -0.22f, 0.08f), new(6, 4, 0), new(22, 13, -2), right: RightAhead, left: LeftBehind),
                Body(17, new(-0.03f, -0.21f, 0.12f), new(-22, 4, 0), new(-36, 12, 4), right: RightAhead, left: LeftBehind),
                Body(24, new(-0.04f, -0.18f, 0.09f), new(-30, 0, 0), new(-52, 7, 6), right: RightAhead, left: LeftBehind),
                ready with { Tick = 44 }) with
            {
                Right = new(new(0, shouldered), new(6, wound), new(11, unwinding), new(14, level), new(17, opened), new(23, flung), new(29, flung), new(44, Poised)),
                Left = new(new(0, Pulled), new(6, Pulled), new(12, Warding), new(18, Reaching), new(29, Reaching), new(44, Warding))
            },
            [MoveId.Slash3] = Move(
                Body(0, new(-0.04f, -0.18f, 0.09f), new(-30, 0, 0), new(-50, 7, 6), right: RightAhead, left: LeftBehind),
                Body(8, new(-0.02f, -0.23f, -0.07f), new(-42, 0, 0), new(-62, 4, 4)),
                Body(13, new(0, -0.29f, 0.24f), new(-6, 7, 0), new(22, 17, 0), left: LeftLunge + new Vector3(0, 0, 0.1f), right: RightBehind + new Vector3(0, 0, -0.1f), nod: -4),
                Body(20, new(0, -0.32f, 0.27f), new(-2, 8, 0), new(30, 19, 0), left: LeftLunge + new Vector3(0, 0, 0.1f), right: RightBehind + new Vector3(0, 0, -0.1f), nod: -4),
                Body(29, new(0, -0.26f, 0.18f), new(-8, 5, 0), new(16, 14, 0), left: LeftLunge + new Vector3(0, 0, 0.1f), right: RightBehind + new Vector3(0, 0, -0.1f)),
                ready with { Tick = 48 }) with
            {
                Right = new(new(0, flung), new(8, drawn), new(13, thrust), new(21, thrust), new(30, level), new(48, Poised)),
                Left = new(new(0, Reaching), new(8, Reaching), new(13, Pulled), new(29, Pulled), new(48, Warding))
            },
            [MoveId.BreakFinish] = Move(
                Body(0, new(0, -0.26f, 0.18f), new(-6, 5, 0), new(16, 14, 0), left: LeftLunge, right: RightBehind),
                Body(9, new(0, -0.33f, 0), new(-26, 8, 0), new(-40, 22, 4)),
                Body(16, new(0, 0.2f, 0), new(-20, -6, 0), new(-30, -16, 2), left: LeftAhead + leap, right: Aft + leap),
                Body(22, new(0, 0.28f, 0.06f), new(-14, -10, 0), new(-18, -26, 0), left: LeftAhead + (leap * 1.4f), right: RightBehind + (leap * 1.5f)),
                Body(27, new(0, -0.05f, 0.16f), new(0, 8, 0), new(4, 14, 0), left: LeftLunge, right: RightBehind),
                Body(32, new(0, -0.38f, 0.2f), new(8, 18, 0), new(16, 40, 0), left: LeftLunge, right: RightBehind, nod: 8),
                Body(37, new(0, -0.34f, 0.18f), new(8, 16, 0), new(16, 35, 0), left: LeftLunge, right: RightBehind, nod: 6),
                Body(52, new(0, -0.34f, 0.17f), new(7, 15, 0), new(14, 34, 0), left: LeftLunge, right: RightBehind),
                ready with { Tick = 74 }) with
            {
                Right = new(new(0, level), new(9, gathered), new(16, hoisted), new(22, overhead), new(26, falling), new(29, level), new(32, planted), new(52, planted), new(74, Poised)),
                Left = new(new(0, Pulled), new(9, Warding), new(16, upheld), new(22, upheld), new(29, spread), new(33, trailing), new(52, trailing), new(74, Warding))
            },
            [MoveId.NovaFinish] = Move(
                ready,
                Body(10, new(0.02f, -0.26f, 0), new(26, 4, 0), new(58, 14, -4), left: wideLeft, right: wideRight),
                Body(17, new(0, -0.3f, 0), new(0, 6, 0), new(-4, 16, 2), left: wideLeft, right: wideRight),
                Body(29, new(0, -0.24f, 0), new(-10, 4, 0), new(-24, 10, 4), left: wideLeft, right: wideRight),
                Body(38, new(0, -0.1f, 0), new(-6, 0, 0), new(-10, 0, 2), left: wideLeft, right: wideRight),
                Body(47, new(-0.02f, -0.3f, 0.08f), new(-22, 5, 0), new(-40, 14, 6), left: LeftLunge, right: RightBehind),
                Body(62, new(-0.02f, -0.29f, 0.07f), new(-24, 4, 0), new(-46, 12, 7), left: LeftLunge, right: RightBehind),
                ready with { Tick = 82 }) with
            {
                Right = new(new(0, Poised), new(10, wound), new(16, unwinding), new(20, opened), new(29, lowered), new(38, opened), new(47, opened), new(53, flung), new(62, flung), new(82, Poised)),
                Left = new(new(0, Warding), new(10, Pulled), new(20, spread), new(47, spread), new(62, Reaching), new(82, Warding)),
                Twirls = [new Twirl(11, 30, -1), new Twirl(31, 50, -1)]
            },
            [MoveId.Rush] = Move(
                ready,
                Body(4, new(-0.02f, -0.22f, -0.05f), new(-40, 0, 0), new(-58, 6, 4)),
                Body(9, new(0, -0.27f, 0.26f), new(-4, 12, 0), new(20, 26, 0), left: LeftLunge, right: RightBehind + new Vector3(0, 0.05f, -0.22f), nod: -10),
                Body(20, new(0, -0.3f, 0.28f), new(-2, 13, 0), new(26, 28, 0), left: LeftLunge, right: RightBehind + new Vector3(0, 0, -0.22f), nod: -10),
                Body(28, new(0, -0.22f, 0.14f), new(-8, 5, 0), new(14, 14, 0), left: LeftLunge, right: RightBehind),
                ready with { Tick = 44 }) with
            {
                Right = new(new(0, Poised), new(4, drawn), new(9, thrust), new(20, thrust), new(28, level), new(44, Poised)),
                Left = new(new(0, Warding), new(4, Reaching), new(9, trailing), new(20, trailing), new(28, Pulled), new(44, Warding))
            },
            [MoveId.Rising] = (Move(
                ready,
                Body(6, new(0, -0.3f, 0), new(-26, 6, 0), new(-44, 18, 4)),
                Body(12, new(0, -0.08f, 0), new(-8, 0, 0), new(-6, 4, 0)),
                Body(20, new(0, 0, 0), new(6, -4, 0), new(22, -16, -3)),
                Body(30, new(0, 0, 0), new(4, -2, 0), new(18, -10, -3)),
                ready with { Tick = 46 }) with
            {
                Right = new(new(0, Poised), new(6, gathered), new(11, scooping), new(14, opened), new(18, hoisted), new(22, aloft), new(29, aloft), new(46, Poised)),
                Left = new(new(0, Warding), new(6, Reaching), new(14, spread), new(24, Low), new(46, Floating)),
                Flight = new(new(4, Gathered, Gathered, 6), new(11, Raised, Stretched, -4, 6), new(20, Raised, Stretched, -12, -6), new(30, Hanging, Trailing, -4), new(46, Hanging, Trailing, 4))
            }) with
            { Twirls = [new Twirl(5, 22, 1)] },
            [MoveId.Launch] = Move(
                Body(0, new(0, -0.12f, 0.08f), new(-10, 0, 0), new(-6, 6, 0)),
                Body(8, new(-0.02f, -0.34f, -0.02f), new(-34, 4, 0), new(-50, 22, 6), left: LeftAhead),
                Body(12, new(0, -0.3f, 0.1f), new(-14, 8, 0), new(-18, 26, 2), left: LeftLunge),
                Body(19, new(0, 0.02f, 0.18f), new(8, -4, 0), new(22, -12, -3), left: LeftLunge, right: RightBehind + new Vector3(0, 0, 0.12f), nod: -8),
                Body(27, new(0, 0, 0.16f), new(8, -4, 0), new(20, -14, -3), left: LeftLunge, right: RightBehind + new Vector3(0, 0, 0.12f), nod: -8),
                ready with { Tick = 46 }) with
            {
                Right = new(new(0, Poised), new(8, gathered), new(12, scooping), new(15, level), new(19, hoisting), new(24, aloft), new(30, aloft), new(46, Poised)),
                Left = new(new(0, Warding), new(8, Reaching), new(14, Warding), new(20, Low), new(30, Low), new(46, Warding))
            },
            [MoveId.Air1] = Move(
                Body(0, Vector3.Zero, new(-10, 0, 0), new(-16, 0, 0)),
                Body(6, Vector3.Zero, new(-26, -2, 0), new(-50, 6, 5)),
                Body(10, Vector3.Zero, new(-8, 2, 0), new(-18, 14, 2)),
                Body(17, Vector3.Zero, new(14, 0, 0), new(38, 0, -5)),
                Body(24, Vector3.Zero, new(16, 0, 0), new(44, -2, -6)),
                Body(40, Vector3.Zero, new(-6, 0, 0), new(-6, 6, 0))) with
            {
                Right = new(new(0, Poised), new(6, gathered), new(10, scooping), new(13, level), new(17, lifted), new(21, shouldered), new(25, shouldered), new(40, Poised)),
                Left = new(new(0, Floating), new(6, Reaching), new(12, Warding), new(18, Pulled), new(25, Pulled), new(40, Floating)),
                Flight = new(new(0, Gathered, Gathered, 4, 6), new(8, Raised, Gathered, -4, 12), new(14, Raised, Stretched, 14, -8), new(24, Gathered, Trailing, 12, -6), new(40, Hanging, Trailing, 6))
            },
            [MoveId.Air2] = Move(
                Body(0, Vector3.Zero, new(16, 0, 0), new(42, -2, -6)),
                Body(6, Vector3.Zero, new(24, 0, 0), new(56, 2, -6)),
                Body(10, Vector3.Zero, new(8, 3, 0), new(26, 12, -2)),
                Body(17, Vector3.Zero, new(-20, 3, 0), new(-36, 12, 4)),
                Body(24, Vector3.Zero, new(-26, 0, 0), new(-50, 6, 6)),
                Body(40, Vector3.Zero, new(-10, 0, 0), new(-10, 6, 0))) with
            {
                Right = new(new(0, shouldered), new(6, wound), new(10, unwinding), new(13, level), new(17, opened), new(22, flung), new(26, flung), new(40, Poised)),
                Left = new(new(0, Pulled), new(6, Pulled), new(12, Warding), new(18, Reaching), new(26, Reaching), new(40, Floating)),
                Flight = new(new(0, Gathered, Gathered, 8, -8), new(8, Gathered, Raised, -2, -12), new(14, Stretched, Raised, 16, 10), new(24, Trailing, Gathered, 14, 8), new(40, Trailing, Hanging, 6))
            },
            [MoveId.Air3] = Move(
                Body(0, Vector3.Zero, new(-22, 0, 0), new(-44, 6, 5)),
                Body(7, Vector3.Zero, new(12, 2, 0), new(36, 10, -4)),
                Body(12, Vector3.Zero, new(-4, 3, 0), new(-8, 12, 0)),
                Body(20, Vector3.Zero, new(-16, 3, 0), new(-34, 12, 4)),
                Body(28, Vector3.Zero, new(-22, 0, 0), new(-46, 6, 6)),
                Body(44, Vector3.Zero, new(-10, 0, 0), new(-10, 6, 0))) with
            {
                Right = new(new(0, flung), new(7, wound), new(11, unwinding), new(14, opened), new(20, opened), new(25, flung), new(29, flung), new(44, Poised)),
                Left = new(new(0, Reaching), new(7, Pulled), new(13, spread), new(20, spread), new(29, Reaching), new(44, Floating)),
                Twirls = [new Twirl(3, 21, -1)],
                Flight = new(new(0, Gathered, Gathered, 8, -8), new(9, Raised, Trailing, 22, -12), new(20, Raised, Trailing, 26, -10), new(29, Gathered, Trailing, 14, -4), new(44, Hanging, Trailing, 6))
            },
            [MoveId.Counter] = Move(
                Body(0, new(0, -0.2f, 0), new(-20, 0, 0), new(-30, 8, 4)),
                Body(5, new(0, -0.28f, 0), new(-14, 4, 0), new(-34, 16, 4), left: wideLeft, right: wideRight),
                Body(10, new(0, -0.24f, 0), new(-4, 4, 0), new(-10, 12, 2), left: wideLeft, right: wideRight),
                Body(17, new(0.02f, -0.22f, 0.1f), new(12, 3, 0), new(36, 8, -5), left: LeftLunge, right: RightBehind),
                Body(32, new(0.02f, -0.2f, 0.1f), new(14, 2, 0), new(42, 4, -5), left: LeftLunge, right: RightBehind),
                ready with { Tick = 54 }) with
            {
                Right = new(new(0, Poised), new(5, spread with { Blade = new(-0.9f, 0.05f, 0.4f) }), new(12, opened), new(17, lifted), new(23, shouldered), new(33, shouldered), new(54, Poised)),
                Left = new(new(0, Warding), new(6, spread), new(14, spread), new(19, Pulled), new(33, Pulled), new(54, Warding)),
                Twirls = [new Twirl(2, 18, 1)]
            }
        };
    }

    private readonly ArmPose gathered = new(new(-0.62f, -0.66f, -0.42f), new(-0.6f, -0.62f, 0.3f), new(-0.62f, -0.12f, -0.78f), 0);
    private readonly ArmPose scooping = new(new(-0.62f, -0.6f, 0.5f), new(-0.42f, -0.44f, 0.8f), new(-0.72f, -0.36f, 0.6f), 0);
    private readonly ArmPose level = new(new(-0.3f, -0.34f, 0.9f), new(0, -0.08f, 1), new(0.04f, 0.02f, 1), 0);
    private readonly ArmPose lifted = new(new(0.12f, 0, 0.98f), new(0.55f, 0.4f, 0.74f), new(0.76f, 0.58f, 0.3f), 0);
    private readonly ArmPose shouldered = new(new(0.24f, -0.08f, 0.96f), new(0.74f, 0.44f, 0.5f), new(0.5f, 0.84f, -0.2f), 0);
    private readonly ArmPose wound = new(new(0.24f, -0.16f, 0.95f), new(0.86f, 0.3f, 0.4f), new(0.66f, 0.42f, -0.62f), 0);
    private readonly ArmPose unwinding = new(new(-0.04f, -0.24f, 0.96f), new(0.56f, 0, 0.83f), new(0.88f, 0.1f, 0.46f), 0);
    private readonly ArmPose opened = new(new(-0.76f, -0.26f, 0.6f), new(-0.8f, -0.12f, 0.58f), new(-0.96f, -0.06f, 0.26f), 0);
    private readonly ArmPose lowered = new(new(-0.78f, -0.46f, 0.42f), new(-0.82f, -0.32f, 0.46f), new(-0.96f, -0.18f, 0.2f), 0);
    private readonly ArmPose flung = new(new(-0.84f, -0.36f, 0.16f), new(-0.86f, -0.04f, 0.46f), new(-0.82f, 0.22f, -0.52f), 0);
    private readonly ArmPose drawn = new(new(-0.82f, 0, -0.56f), new(-0.2f, 0.14f, 0.97f), new(0.05f, 0, 1), 0);
    private readonly ArmPose thrust = new(new(-0.08f, -0.12f, 0.98f), new(0.02f, 0.02f, 1), new(0, 0.02f, 1), 0);
    private readonly ArmPose hoisting = new(new(-0.24f, 0.34f, 0.9f), new(-0.12f, 0.74f, 0.66f), new(-0.06f, 0.9f, 0.42f), 0);
    private readonly ArmPose hoisted = new(new(-0.6f, 0.5f, 0.5f), new(-0.32f, 0.92f, 0.2f), new(-0.4f, 0.9f, -0.1f), 0);
    private readonly ArmPose aloft = new(new(-0.46f, 0.72f, 0.46f), new(-0.24f, 0.96f, 0.1f), new(-0.2f, 0.92f, -0.32f), 0);
    private readonly ArmPose overhead = new(new(-0.44f, 0.8f, 0.3f), new(-0.12f, 0.94f, -0.1f), new(-0.12f, 0.46f, -0.88f), 0);
    private readonly ArmPose falling = new(new(-0.34f, 0.5f, 0.8f), new(-0.14f, 0.56f, 0.82f), new(-0.08f, 0.84f, 0.54f), 0);
    private readonly ArmPose planted = new(new(-0.06f, -0.5f, 0.86f), new(0.1f, -0.5f, 0.86f), new(0.1f, -0.36f, 0.93f), 0);
    private readonly ArmPose upheld = new(new(-0.6f, 0.3f, 0.74f), new(-0.3f, 0.6f, 0.74f), new(0.3f, 0.9f, 0), 0);
    private readonly ArmPose trailing = new(new(-0.7f, -0.36f, -0.62f), new(-0.62f, -0.2f, -0.76f), new(-0.4f, 0.4f, -0.82f), 0);
    private readonly ArmPose spread = new(new(-0.92f, -0.24f, 0.28f), new(-0.9f, -0.06f, 0.42f), new(-0.5f, 0.84f, 0.2f), 0);
    private readonly Vector3 wideLeft = new(0.22f, 0, 0.18f);
    private readonly Vector3 wideRight = new(-0.22f, 0, -0.18f);

    /// <inheritdoc />
    public override IReadOnlyDictionary<MoveId, MoveArt> Moves { get; }
}
