namespace Markwardt.LingeringSky;

/// <summary>
/// How the reed knife is used: five cuts that run into each other, each beginning where the one before ends, with a step in every
/// one of them. The free hand is up before the chest, pulls back with every cut and never hangs in the way.
/// </summary>
internal sealed class KnifeArt : ToolDraft
{
    /// <summary>Draws every blow.</summary>
    public KnifeArt()
    {
        StanceBeat ready = Body(0, new(0, -0.1f, 0), new(-20, 0, 0), new(-16, 8, 0));
        ArmBeat end = new(0, Poised);
        ArmBeat rest = new(0, Warding);

        Moves = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Knife1] = Move(
                ready,
                Body(4, new(-0.02f, -0.15f, -0.02f), new(-30, 0, 0), new(-46, 6, 4)),
                Body(7, new(0, -0.19f, 0.06f), new(-14, 3, 0), new(-18, 13, 1), right: RightAhead, left: LeftBehind),
                Body(11, new(0.03f, -0.2f, 0.1f), new(10, 3, 0), new(34, 13, -4), right: RightAhead, left: LeftBehind),
                Body(15, new(0.03f, -0.18f, 0.08f), new(16, 1, 0), new(46, 9, -5), right: RightAhead, left: LeftBehind),
                ready with { Tick = 30 }) with
            {
                Right = new(end, cocked, new(7, opening), new(9, middle), new(11, closing), new(15, across), new(30, Poised)),
                Left = new(rest, new(4, Reaching), new(9, Warding), new(13, Pulled), new(30, Warding))
            },
            [MoveId.Knife2] = Move(
                Body(0, new(0.03f, -0.18f, 0.08f), new(16, 1, 0), new(44, 9, -5), right: RightAhead, left: LeftBehind),
                Body(4, new(0.03f, -0.19f, 0.04f), new(18, 1, 0), new(50, 9, -5), right: RightAhead, left: LeftBehind),
                Body(7, new(0, -0.2f, 0.08f), new(2, 3, 0), new(18, 12, -1), right: RightBehind, left: LeftAhead),
                Body(11, new(-0.03f, -0.19f, 0.1f), new(-20, 3, 0), new(-34, 10, 3), right: RightBehind, left: LeftAhead),
                Body(15, new(-0.03f, -0.17f, 0.07f), new(-28, 0, 0), new(-48, 7, 5), right: RightBehind, left: LeftAhead),
                ready with { Tick = 30 }) with
            {
                Right = new(new(0, across), new(4, wound), new(7, unwinding), new(9, backhand), new(11, opened), new(15, flung), new(30, Poised)),
                Left = new(new(0, Pulled), new(5, Pulled), new(9, Warding), new(13, Reaching), new(30, Warding))
            },
            [MoveId.KnifeStab] = Move(
                Body(0, new(-0.03f, -0.17f, 0.07f), new(-28, 0, 0), new(-46, 7, 5), right: RightBehind, left: LeftAhead),
                Body(4, new(-0.02f, -0.2f, -0.02f), new(-36, 0, 0), new(-58, 6, 4), right: RightBehind, left: LeftAhead),
                Body(8, new(0, -0.25f, 0.2f), new(4, 6, 0), new(34, 16, 0), right: RightLunge, left: LeftBehind, nod: -4),
                Body(12, new(0, -0.27f, 0.22f), new(8, 7, 0), new(42, 18, 0), right: RightLunge, left: LeftBehind, nod: -4),
                Body(18, new(0, -0.2f, 0.1f), new(2, 3, 0), new(24, 12, 0), right: RightAhead, left: LeftBehind),
                ready with { Tick = 32 }) with
            {
                Right = new(new(0, flung), new(4, drawn), new(8, thrust), new(12, thrust), new(18, middle), new(32, Poised)),
                Left = new(new(0, Reaching), new(4, Reaching), new(8, Pulled), new(13, Pulled), new(32, Warding))
            },
            [MoveId.KnifeCross] = Move(
                Body(0, new(0, -0.2f, 0.1f), new(4, 3, 0), new(26, 12, 0), right: RightAhead, left: LeftBehind),
                Body(3, new(0, -0.1f, 0.04f), new(-16, -3, 0), new(-30, -4, 3), right: RightAhead, left: LeftBehind),
                Body(6, new(0, -0.18f, 0.08f), new(-6, 4, 0), new(-8, 14, 0), right: RightAhead, left: LeftAhead),
                Body(10, new(0.03f, -0.28f, 0.1f), new(14, 8, 0), new(36, 28, -5), right: RightAhead, left: LeftAhead, nod: 4),
                Body(13, new(0.02f, -0.27f, 0.1f), new(10, 6, 0), new(28, 22, -4), right: RightAhead, left: LeftAhead),
                Body(17, new(-0.03f, -0.1f, 0.1f), new(-18, -4, 0), new(-36, -8, 5), right: RightAhead, left: LeftAhead),
                Body(23, new(-0.03f, -0.1f, 0.06f), new(-24, -2, 0), new(-44, -5, 6), right: RightAhead, left: LeftAhead),
                ready with { Tick = 38 }) with
            {
                Right = new(new(0, middle), new(3, overhead), new(6, falling), new(8, chopping), new(10, chopped), new(12, turned), new(14, rising), new(17, risen), new(23, high), new(38, Poised)),
                Left = new(new(0, Pulled), new(4, Reaching), new(9, Pulled), new(13, Warding), new(18, Low), new(38, Warding))
            },
            [MoveId.Knife3] = (Move(
                Body(0, new(-0.03f, -0.12f, 0.06f), new(-24, 0, 0), new(-44, 0, 6), right: RightAhead, left: LeftAhead),
                Body(5, new(0, -0.24f, 0), new(-20, 4, 0), new(-40, 12, 2), right: new(-0.15f, 0, -0.05f), left: new(0.15f, 0, 0.08f)),
                Body(12, new(0, -0.26f, 0.06f), new(-22, 4, 0), new(-34, 14, 2), right: RightBehind, left: LeftAhead),
                Body(16, new(0.03f, -0.32f, 0.18f), new(12, 8, 0), new(30, 22, -4), right: RightBehind, left: LeftLunge, nod: 4),
                Body(20, new(0.04f, -0.33f, 0.18f), new(20, 7, 0), new(50, 20, -6), right: RightBehind, left: LeftLunge),
                Body(31, new(0.04f, -0.3f, 0.15f), new(20, 5, 0), new(50, 16, -6), right: RightBehind, left: LeftLunge),
                ready with { Tick = 48 }) with
            {
                Right = new(new(0, high), new(5, trailing), new(11, trailing), new(14, opening), new(16, middle), new(18, closing), new(22, across), new(31, across), new(48, Poised)),
                Left = new(new(0, Low), new(6, Warding), new(13, Reaching), new(18, Pulled), new(31, Pulled), new(48, Warding))
            }) with
            { Twirls = [new Twirl(1, 13, 1)] },
            [MoveId.KnifeAir] = Move(
                Body(0, new(0, 0, 0), new(-14, 0, 0), new(-14, 0, 0)),
                Body(5, new(0, 0, 0), new(-28, -4, 0), new(-50, -4, 5)),
                Body(8, new(0, 0, 0), new(-10, 2, 0), new(-12, 10, 1)),
                Body(13, new(0, 0, 0), new(12, 6, 0), new(44, 16, -6)),
                Body(20, new(0, 0, 0), new(14, 4, 0), new(48, 12, -6)),
                Body(34, new(0, 0, 0), new(-10, 0, 0), new(-8, 6, 0))) with
            {
                Right = new(end, new(5, cocked.Pose), new(8, opening), new(10, middle), new(13, closing), new(20, across), new(34, Poised)),
                Left = new(new(0, Floating), new(5, Reaching), new(10, Warding), new(14, Pulled), new(34, Floating)),
                Flight = new(new(0, Gathered, Gathered, 6, 6), new(6, Raised, Gathered, -4, 10), new(13, Stretched, Raised, 14, -8), new(22, Trailing, Gathered, 12, -4), new(34, Trailing, Hanging, 6))
            },
            [MoveId.Riposte] = Move(
                Body(0, new(0, -0.16f, 0), new(-16, 0, 0), new(-20, 6, 0)),
                Body(5, new(0, -0.22f, 0.02f), new(-30, 2, 0), new(-50, 8, 2), right: RightBehind, left: LeftAhead),
                Body(9, new(0, -0.28f, 0.22f), new(4, 8, 0), new(36, 20, 0), right: RightLunge, left: LeftBehind, nod: -4),
                Body(16, new(0, -0.3f, 0.24f), new(8, 8, 0), new(44, 21, 0), right: RightLunge, left: LeftBehind, nod: -4),
                Body(28, new(0, -0.22f, 0.14f), new(4, 4, 0), new(30, 14, 0), right: RightLunge, left: LeftBehind),
                ready with { Tick = 46 }) with
            {
                Right = new(end, new(5, drawn), new(9, thrust), new(16, thrust), new(28, middle), new(46, Poised)),
                Left = new(rest, new(5, Reaching), new(9, Pulled), new(28, Pulled), new(46, Warding))
            },
            [MoveId.SpringUp] = Whirl(new(-24, 0, 0), -1) with
            {
                Right = new(new(0, closing), new(5, backhand), new(9, opened), new(18, opened), new(28, flung), new(44, Poised)),
                Left = new(new(0, Low), new(8, Reaching), new(20, Reaching), new(44, Warding))
            }
        };
    }

    private readonly ArmBeat cocked = new(4, new(new(-0.86f, -0.08f, -0.46f), new(-0.34f, 0.5f, 0.55f), new(-0.62f, 0.62f, -0.4f), 0));
    private readonly ArmPose opening = new(new(-0.78f, -0.2f, 0.55f), new(-0.55f, 0, 0.84f), new(-0.8f, 0.2f, 0.56f), 0);
    private readonly ArmPose middle = new(new(-0.3f, -0.3f, 0.9f), new(0.08f, -0.18f, 0.98f), new(0.16f, 0, 1), 0);
    private readonly ArmPose closing = new(new(0.12f, -0.42f, 0.88f), new(0.7f, -0.3f, 0.62f), new(0.94f, -0.14f, 0.24f), 0);
    private readonly ArmPose across = new(new(0.14f, -0.6f, 0.78f), new(0.86f, -0.24f, 0.4f), new(0.86f, 0, -0.36f), 0);
    private readonly ArmPose wound = new(new(0.12f, -0.4f, 0.9f), new(0.88f, 0.2f, 0.36f), new(0.66f, 0.5f, -0.5f), 0);
    private readonly ArmPose unwinding = new(new(-0.06f, -0.3f, 0.95f), new(0.58f, 0.06f, 0.8f), new(0.8f, 0.14f, 0.58f), 0);
    private readonly ArmPose backhand = new(new(-0.4f, -0.24f, 0.88f), new(-0.12f, -0.02f, 0.99f), new(-0.08f, 0.04f, 1), 0);
    private readonly ArmPose opened = new(new(-0.76f, -0.2f, 0.62f), new(-0.78f, 0, 0.62f), new(-0.94f, 0.1f, 0.3f), 0);
    private readonly ArmPose flung = new(new(-0.84f, -0.3f, 0.2f), new(-0.84f, 0.04f, 0.5f), new(-0.76f, 0.4f, -0.46f), 0);
    private readonly ArmPose drawn = new(new(-0.4f, -0.52f, -0.74f), new(-0.12f, -0.22f, 0.96f), new(0.04f, 0.04f, 1), 0);
    private readonly ArmPose thrust = new(new(-0.06f, -0.16f, 0.98f), new(0.04f, 0.02f, 1), new(0.02f, 0.02f, 1), 0);
    private readonly ArmPose overhead = new(new(-0.62f, 0.62f, 0.2f), new(-0.2f, 0.94f, 0.14f), new(-0.3f, 0.68f, -0.62f), 0);
    private readonly ArmPose falling = new(new(-0.46f, 0.3f, 0.82f), new(-0.24f, 0.26f, 0.93f), new(-0.34f, 0.54f, 0.76f), 0);
    private readonly ArmPose chopping = new(new(-0.18f, -0.24f, 0.95f), new(0.14f, -0.34f, 0.92f), new(0.22f, -0.3f, 0.93f), 0);
    private readonly ArmPose chopped = new(new(0.12f, -0.6f, 0.78f), new(0.56f, -0.66f, 0.5f), new(0.74f, -0.64f, 0.2f), 0);
    private readonly ArmPose turned = new(new(0.1f, -0.56f, 0.8f), new(0.56f, -0.54f, 0.62f), new(0.7f, -0.5f, 0.48f), 0);
    private readonly ArmPose rising = new(new(-0.22f, -0.2f, 0.95f), new(0.06f, -0.02f, 1), new(0.1f, 0.1f, 0.99f), 0);
    private readonly ArmPose risen = new(new(-0.66f, 0.36f, 0.62f), new(-0.52f, 0.72f, 0.46f), new(-0.5f, 0.84f, 0.12f), 0);
    private readonly ArmPose high = new(new(-0.74f, 0.32f, 0.3f), new(-0.52f, 0.82f, 0.1f), new(-0.36f, 0.74f, -0.56f), 0);
    private readonly ArmPose trailing = new(new(-0.84f, -0.3f, -0.4f), new(-0.84f, -0.12f, -0.4f), new(-0.7f, 0.04f, -0.7f), 0);

    /// <inheritdoc />
    public override IReadOnlyDictionary<MoveId, MoveArt> Moves { get; }
}
