namespace Markwardt.LingeringSky;

/// <summary>How the punt pole is held and swung: always between its holder and whoever comes near, thrust out from the hip and drawn back, or swept across with the turn of the whole trunk.</summary>
internal sealed class PoleArt : ToolDraft
{
    /// <summary>Draws every hold and every blow.</summary>
    /// <param name="smith">Who knows how long the pole is.</param>
    public PoleArt(Toolsmith smith)
    {
        Holds = new ToolArt
        {
            Length = smith.PoleLength,
            Girth = 0.04f,
            Stand = stand,
            Ease = new(new(-0.37f, -0.36f, 0.17f), new(0.03f, 1, -0.02f), new(0.1f, 0, 1), 0.3f, 0, -0.47f, 0.15f),
            Run = new(new(-0.33f, -0.4f, 0.05f), new(0.08f, 0.17f, 1), new(-0.1f, -1, 0.1f), 0.3f, 0, -0.35f, 0.2f),
            Air = new(new(-0.2f, -0.18f, 0.28f), new(0.5f, 0.45f, 0.75f), new(0, -0.7f, 0.6f), 0.36f),
            Guard = new(new(-0.27f, -0.04f, 0.4f), new(1, 0.3f, 0.06f), new(0, 0.35f, 1), 0.48f, 1, -0.45f, 0.35f),
            Step = new(new(-0.22f, -0.26f, 0.12f), new(0.24f, 0.24f, 0.94f), down, 0.34f, 1, -0.1f, 0.2f),
            Struck = new(new(-0.32f, -0.2f, 0.28f), new(-0.12f, 0.95f, 0.3f), new(0.1f, 0, 1), 0.26f, 1, -0.4f),
            Roll = new(new(-0.2f, -0.12f, 0.47f), new(1, 0, 0.05f), new(0, 0.1f, 1), 0.36f, 1, -0.6f, 1),
            Charge = stand
        };
        StanceBeat ready = Body(0, new(0, -0.1f, 0), new(-24, 0, 0), new(-22, 6, 0));

        Moves = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Pole1] = Move(
                ready,
                Body(7, new(0, -0.17f, -0.09f), new(-44, 0, 0), new(-46, 4, 0)),
                Body(12, new(0, -0.24f, 0.2f), new(-6, 6, 0), new(14, 18, 0), left: lunge, nod: -4),
                Body(17, new(0, -0.26f, 0.22f), new(-4, 7, 0), new(18, 20, 0), left: lunge, nod: -4),
                Body(28, new(0, -0.18f, 0.06f), new(-20, 2, 0), new(-16, 10, 0), left: Fore + new Vector3(0, 0, 0.08f)),
                ready with { Tick = 44 }) with
            {
                Wield = new(
                    new(0, stand),
                    Hold(7, new(-0.2f, -0.2f, -0.12f), new(0.1f, 0.05f, 1), down, 0.4f),
                    Hold(12, new(-0.05f, -0.08f, 0.38f), new(0.01f, 0, 1), down, 0.12f, 0.12f),
                    Hold(17, new(-0.05f, -0.09f, 0.39f), new(0.01f, 0, 1), down, 0.12f, 0.12f),
                    Hold(28, new(-0.18f, -0.22f, 0.1f), new(0.2f, 0.1f, 0.97f), down, 0.34f, 0.04f),
                    new(44, stand))
            },
            [MoveId.Pole2] = Move(
                ready,
                Body(9, new(-0.03f, -0.16f, -0.06f), new(-40, 0, 0), new(-58, 6, 4)),
                Body(13, new(-0.02f, -0.2f, 0.03f), new(-28, 2, 0), new(-40, 10, 2), left: step),
                Body(17, new(0, -0.22f, 0.08f), new(-6, 3, 0), new(0, 13, 0), left: step),
                Body(21, new(0.03f, -0.21f, 0.08f), new(12, 2, 0), new(38, 11, -3), left: step),
                Body(28, new(0.03f, -0.18f, 0.05f), new(18, 0, 0), new(50, 8, -4), left: step),
                ready with { Tick = 50 }) with
            {
                Wield = new(
                    new(0, stand),
                    Hold(9, new(-0.23f, -0.13f, 0.18f), new(-0.78f, 0.1f, 0.62f), side, 0.14f, 0.2f),
                    Hold(13, new(-0.2f, -0.16f, 0.27f), new(-0.66f, 0.01f, 0.75f), side, 0.14f, 0.24f),
                    Hold(17, new(-0.05f, -0.17f, 0.36f), new(0.02f, -0.05f, 1), down, 0.12f, 0.24f),
                    Hold(20, new(0.07f, -0.16f, 0.32f), new(0.66f, -0.02f, 0.75f), down, 0.1f, 0.24f),
                    Hold(27, new(0.1f, -0.15f, 0.27f), new(0.84f, 0.05f, 0.54f), down, 0.1f, 0.2f),
                    Hold(38, new(-0.06f, -0.2f, 0.2f), new(0.56f, 0.12f, 0.8f), down, 0.26f, 0.1f),
                    new(50, stand))
            },
            [MoveId.PoleFan] = Move(
                Body(0, new(0.03f, -0.18f, 0.05f), new(16, 0, 0), new(44, 8, -4), left: step),
                Body(10, new(0.05f, -0.22f, -0.05f), new(26, 0, 0), new(66, 8, -7), left: step),
                Body(16, new(0.04f, -0.24f, 0.05f), new(14, 3, 0), new(44, 12, -4), left: step, right: stride),
                Body(21, new(0, -0.27f, 0.13f), new(-8, 5, 0), new(-2, 16, 0), left: step, right: stride),
                Body(26, new(-0.04f, -0.24f, 0.13f), new(-30, 3, 0), new(-46, 12, 5), left: step, right: stride),
                Body(38, new(-0.05f, -0.19f, 0.09f), new(-38, 0, 0), new(-60, 6, 7), left: step, right: stride),
                Body(52, new(-0.01f, -0.12f, 0.02f), new(-26, 0, 0), new(-32, 6, 2)),
                ready with { Tick = 64 }) with
            {
                Wield = new(
                    Hold(0, new(0.08f, -0.16f, 0.28f), new(0.8f, 0.04f, 0.6f), down, 0.1f, 0.2f),
                    Hold(10, new(0.1f, -0.1f, 0.2f), new(0.96f, 0.12f, 0.24f), down, 0.12f, 0.2f),
                    Hold(16, new(0.09f, -0.13f, 0.3f), new(0.86f, 0.02f, 0.5f), down, 0.1f, 0.3f),
                    Hold(19, new(0.03f, -0.16f, 0.36f), new(0.4f, -0.05f, 0.92f), down, 0.12f, 0.34f),
                    Hold(22, new(-0.1f, -0.16f, 0.35f), new(-0.3f, -0.05f, 0.95f), down, 0.13f, 0.34f),
                    Hold(26, new(-0.22f, -0.13f, 0.22f), new(-0.88f, 0.03f, 0.48f), side, 0.13f, 0.28f),
                    Hold(38, new(-0.24f, -0.1f, 0.15f), new(-0.95f, 0.16f, 0.2f), side, 0.14f, 0.2f),
                    Hold(52, new(-0.24f, -0.18f, 0.16f), new(-0.4f, 0.4f, 0.84f), side, 0.22f, 0.08f),
                    new(64, stand))
            },
            [MoveId.PoleLunge] = Move(
                ready,
                Body(9, new(0, -0.22f, -0.13f), new(-48, 0, 0), new(-52, 4, 0)),
                Body(14, new(0, -0.24f, 0.24f), new(-4, 8, 0), new(16, 24, 0), left: longest + new Vector3(0, 0.05f, 0), right: pushing, nod: -6),
                Body(26, new(0, -0.32f, 0.27f), new(-2, 9, 0), new(18, 27, 0), left: longest, right: pushing, nod: -6),
                Body(42, new(0, -0.22f, 0.1f), new(-16, 3, 0), new(-10, 14, 0), left: lunge),
                ready with { Tick = 58 }) with
            {
                Wield = new(
                    new(0, stand),
                    Hold(9, new(-0.2f, -0.19f, -0.16f), new(0.1f, 0.03f, 1), down, 0.4f),
                    Hold(13, new(-0.05f, -0.07f, 0.38f), new(0.01f, 0, 1), down, 0.12f, 0.2f),
                    Hold(26, new(-0.05f, -0.07f, 0.4f), new(0.01f, -0.01f, 1), down, 0.12f, 0.24f),
                    Hold(42, new(-0.18f, -0.22f, 0.12f), new(0.2f, 0.1f, 0.97f), down, 0.32f, 0.06f),
                    new(58, stand))
            },
            [MoveId.PoleAir] = Move(
                Body(0, new(0, 0, 0), new(-14, 0, 0), new(-18, 0, 0)),
                Body(7, new(0, 0, 0), new(-24, -4, 0), new(-46, -8, 0)),
                Body(12, new(0, 0, 0), new(0, 4, 0), new(14, 14, 0), nod: 10),
                Body(18, new(0, 0, 0), new(2, 6, 0), new(18, 20, 0), nod: 12),
                Body(40, new(0, 0, 0), new(-14, 0, 0), new(-14, 6, 0))) with
            {
                Wield = new(
                    new(0, new(new(-0.22f, -0.1f, 0.2f), new(0.35f, 0.4f, 0.85f), down, 0.36f)),
                    Hold(7, new(-0.24f, 0.02f, -0.06f), new(0.14f, -0.2f, 0.97f), new(0, -0.6f, 0.8f), 0.38f),
                    Hold(12, new(-0.05f, -0.12f, 0.38f), new(0.02f, -0.56f, 0.83f), new(0, -0.9f, -0.3f), 0.14f, 0.1f),
                    Hold(18, new(-0.05f, -0.16f, 0.37f), new(0.02f, -0.6f, 0.8f), new(0, -0.9f, -0.3f), 0.14f, 0.1f),
                    new(40, new(new(-0.2f, -0.2f, 0.26f), new(0.4f, 0.3f, 0.85f), down, 0.36f))),
                Flight = new(new(0, Gathered, Gathered, 6), new(8, Raised, Gathered, -8), new(15, Raised, Trailing, 14), new(24, Gathered, Trailing, 12), new(40, Hanging, Trailing, 6))
            },
            [MoveId.Riposte] = Move(
                Body(0, new(0, -0.14f, -0.02f), new(10, 0, 0), new(30, 4, -2)),
                Body(5, new(0.03f, -0.2f, 0), new(18, 2, 0), new(50, 8, -5), left: step),
                Body(12, new(0, -0.25f, 0.1f), new(-8, 5, 0), new(-4, 14, 0), left: step),
                Body(17, new(-0.03f, -0.23f, 0.1f), new(-28, 3, 0), new(-44, 11, 4), left: step),
                Body(28, new(-0.03f, -0.18f, 0.06f), new(-34, 0, 0), new(-54, 6, 6), left: step),
                ready with { Tick = 46 }) with
            {
                Wield = new(
                    new(0, new(new(-0.27f, -0.04f, 0.4f), new(1, 0.3f, 0.06f), new(0, 0.35f, 1), 0.44f, 1, -0.4f, 0.35f)),
                    Hold(5, new(0.02f, -0.12f, 0.32f), new(0.92f, 0.08f, 0.38f), new(0, -0.8f, 0.4f), 0.16f, 0.1f),
                    Hold(9, new(0.04f, -0.15f, 0.36f), new(0.5f, 0, 0.87f), down, 0.12f, 0.26f),
                    Hold(13, new(-0.09f, -0.16f, 0.36f), new(-0.26f, -0.03f, 0.96f), down, 0.12f, 0.28f),
                    Hold(17, new(-0.22f, -0.13f, 0.23f), new(-0.86f, 0.03f, 0.5f), side, 0.13f, 0.24f),
                    Hold(28, new(-0.23f, -0.12f, 0.17f), new(-0.88f, 0.14f, 0.44f), side, 0.15f, 0.16f),
                    new(46, stand))
            },
            [MoveId.SpringUp] = Whirl(new(-20, 0, 0), -1) with
            {
                Wield = new(
                    Hold(0, new(-0.2f, -0.16f, 0.24f), new(-0.2f, 0.2f, 0.95f), down, 0.24f),
                    Hold(6, new(-0.14f, -0.18f, 0.33f), new(0.1f, -0.08f, 1), down, 0.16f, 0.2f),
                    Hold(16, new(-0.14f, -0.17f, 0.33f), new(-0.15f, -0.05f, 1), down, 0.16f, 0.2f),
                    Hold(28, new(-0.18f, -0.22f, 0.14f), new(0.2f, 0.1f, 0.97f), down, 0.3f, 0.06f),
                    new(44, stand))
            }
        };
    }

    private readonly Vector3 down = new(0, -1, 0.1f);
    private readonly Vector3 side = new(0.4f, -0.7f, 0.6f);
    private readonly Vector3 step = new(0.16f, 0, 0.4f);
    private readonly Vector3 stride = new(-0.17f, 0, -0.1f);
    private readonly Vector3 lunge = new(0.13f, 0, 0.54f);
    private readonly Vector3 longest = new(0.13f, 0, 0.66f);
    private readonly Vector3 pushing = new(-0.16f, 0, -0.42f);
    private readonly Grasp stand = new(new(-0.21f, -0.28f, 0.08f), new(0.26f, 0.12f, 0.96f), new(0, -1, 0.1f), 0.36f, 1, 0, 0.3f);

    /// <inheritdoc />
    public override ToolArt? Holds { get; }

    /// <inheritdoc />
    public override IReadOnlyDictionary<MoveId, MoveArt> Moves { get; }
}
