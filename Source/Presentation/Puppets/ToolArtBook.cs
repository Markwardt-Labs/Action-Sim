namespace Markwardt.ActionSim;

/// <summary>
/// How the tools are held and swung. A knife is led by the animations like a blade. A pole and a mallet lead themselves: their way is
/// written here, seen from the chest, and both arms follow it while the animations move the rest of the body.
/// </summary>
internal sealed class ToolArtBook
{
    /// <summary>Draws every hold and every blow.</summary>
    public ToolArtBook()
    {
        tools = new Dictionary<WeaponId, ToolArt>
        {
            [WeaponId.Pole] = new()
            {
                Length = smith.PoleLength,
                Girth = 0.04f,
                Stand = poleStand,
                Ease = new(new(-0.37f, -0.36f, 0.17f), new(0.03f, 1, -0.02f), new(0.1f, 0, 1), 0.3f, 0, -0.47f, 0.15f),
                Run = new(new(-0.33f, -0.4f, 0.05f), new(0.08f, 0.17f, 1), new(-0.1f, -1, 0.1f), 0.3f, 0, -0.35f, 0.2f),
                Air = new(new(-0.2f, -0.18f, 0.28f), new(0.5f, 0.45f, 0.75f), new(0, -0.7f, 0.6f), 0.36f),
                Guard = new(new(-0.27f, -0.04f, 0.4f), new(1, 0.3f, 0.06f), new(0, 0.35f, 1), 0.48f, 1, -0.45f, 0.35f),
                Step = new(new(-0.22f, -0.26f, 0.12f), new(0.4f, 0.4f, 0.85f), down, 0.34f, 1, -0.1f),
                Struck = new(new(-0.32f, -0.2f, 0.28f), new(-0.12f, 0.95f, 0.3f), new(0.1f, 0, 1), 0.26f, 1, -0.4f),
                Roll = new(new(-0.2f, -0.12f, 0.47f), new(1, 0, 0.05f), new(0, 0.1f, 1), 0.36f, 1, -0.6f, 1),
                Charge = poleStand
            },
            [WeaponId.Mallet] = new()
            {
                Length = smith.MalletLength,
                Girth = 0.05f,
                Stand = malletStand,
                Ease = new(new(-0.24f, -0.05f, 0.27f), new(-0.2f, 0.5f, -0.85f), new(0, 0.85f, 0.5f), -0.26f, 0, 0, 0.6f),
                Run = new(new(-0.23f, -0.04f, 0.28f), new(-0.2f, 0.52f, -0.83f), new(0, 0.85f, 0.5f), -0.26f, 0, 0, 0.6f),
                Air = new(new(-0.16f, -0.08f, 0.32f), new(-0.55f, 0.75f, 0.2f), forward, -0.28f),
                Guard = new(new(-0.24f, 0.02f, 0.4f), new(-0.72f, 0.66f, 0.12f), new(0.1f, 0.1f, 1), -0.38f, 1, 0, 0.35f),
                Step = new(new(-0.16f, -0.14f, 0.28f), new(-0.5f, 0.84f, 0.05f), forward, -0.28f),
                Struck = new(new(-0.2f, -0.06f, 0.3f), new(-0.6f, 0.72f, -0.2f), forward, -0.28f),
                Roll = new(new(-0.24f, -0.3f, 0.34f), new(-1, 0, 0.05f), new(0, 0.1f, 1), -0.34f, 1, -0.1f, 1),
                Charge = new(new(-0.31f, 0.12f, 0.17f), new(-0.36f, 0.5f, -0.78f), new(0.2f, 0.84f, 0.5f), -0.26f)
            }
        };
        Flight falling = new(new(0, gathered, gathered, 6), new(8, raised, gathered, -8), new(15, raised, trailing, 22), new(24, gathered, trailing, 18), new(40, hanging, trailing, 6));

        arts = new Dictionary<(MoveId, WeaponId), MoveArt>
        {
            [(MoveId.Knife1, WeaponId.Knife)] = Art([Step(0, rise, (0, 0.06f), (7, 0.19f), (13, 0.33f), (20, 0.43f)), Step(20, riseEnd, (20, 0), (34, 0.3f))]),
            [(MoveId.Knife2, WeaponId.Knife)] = Art([Step(0, sweep, (0, 0.05f), (7, 0.2f), (13, 0.34f), (21, 0.53f)), Step(21, sweepEnd, (21, 0), (34, 0.26f))]),
            [(MoveId.Knife3, WeaponId.Knife)] = Art([Step(0, rise, (0, 0.04f), (12, 0.18f), (19, 0.33f), (28, 0.43f)), Step(28, riseEnd, (28, 0), (50, 0.4f))], new Twirl(1, 14, 1)),
            [(MoveId.KnifeAir, WeaponId.Knife)] = Art([Step(0, sweep, (0, 0.05f), (7, 0.2f), (14, 0.32f), (22, 0.53f)), Step(22, sweepEnd, (22, 0), (34, 0.22f))]) with
            {
                Flight = new(new(0, gathered, gathered, 8, -8), new(7, gathered, raised, -2, -14), new(13, stretched, raised, 22, 12), new(22, trailing, gathered, 18, 8), new(34, trailing, hanging, 6))
            },
            [(MoveId.Riposte, WeaponId.Knife)] = Art([Step(0, thrust, (0, 0.12f), (8, 0.28f), (16, 0.4f), (28, 0.65f), (46, 1))], new Twirl(0, 9, 1)),
            [(MoveId.SpringUp, WeaponId.Knife)] = Art([Step(0, sweep, (0, 0.05f), (6, 0.2f), (15, 0.3f), (26, 0.53f)), Step(26, sweepEnd, (26, 0), (44, 0.3f))], new Twirl(2, 17, -1)),
            [(MoveId.Pole1, WeaponId.Pole)] = Art([Step(0, thrust, (0, 0.05f), (7, 0.17f), (12, 0.28f), (18, 0.4f), (30, 0.7f), (44, 1))]) with
            {
                Wield = new(new(0, poleStand), new(7, poleDrawn), new(12, poleOut), new(18, poleOut with { Grip = new(-0.1f, -0.08f, 0.46f) }), new(28, poleStand with { Slide = 0.1f }), new(44, poleStand))
            },
            [(MoveId.Pole2, WeaponId.Pole)] = Art([Step(0, rise, (0, 0.05f), (12, 0.19f), (20, 0.33f), (30, 0.43f)), Step(30, riseEnd, (30, 0), (48, 0.4f))]) with
            {
                Wield = new(
                    new(0, poleStand with { Slide = 0.1f }),
                    new(8, new(new(-0.26f, -0.16f, 0.24f), new(-0.8f, 0.14f, 0.5f), new(0.5f, -0.6f, 0.6f), 0.34f, 1, 0.22f)),
                    new(13, new(new(-0.2f, -0.18f, 0.34f), new(-0.36f, -0.02f, 0.93f), down, 0.34f, 1, 0.24f)),
                    new(17, new(new(-0.1f, -0.2f, 0.38f), new(0.34f, -0.08f, 0.93f), down, 0.32f, 1, 0.24f)),
                    new(21, new(new(-0.02f, -0.2f, 0.34f), new(0.84f, -0.06f, 0.5f), down, 0.3f, 1, 0.2f)),
                    new(30, new(new(-0.08f, -0.24f, 0.28f), new(0.8f, 0.05f, 0.55f), down, 0.3f, 1, 0.1f)),
                    new(48, poleStand))
            },
            [(MoveId.PoleLunge, WeaponId.Pole)] = Art([Step(0, thrust, (0, 0.03f), (9, 0.2f), (13, 0.3f), (26, 0.42f), (42, 0.75f), (58, 1.05f))]) with
            {
                Wield = new(new(0, poleStand with { Slide = 0.05f }), new(9, poleDrawn with { Grip = new(-0.27f, -0.2f, -0.12f), Slide = 0.05f }), new(13, poleOut with { Slide = 0.2f }), new(26, poleOut with { Grip = new(-0.08f, -0.05f, 0.47f), Slide = 0.24f }), new(40, poleStand with { Slide = 0.08f }), new(58, poleStand))
            },
            [(MoveId.PoleAir, WeaponId.Pole)] = Art([Step(0, thrust, (0, 0.05f), (10, 0.27f), (18, 0.4f), (40, 0.8f))]) with
            {
                Wield = new(
                    new(0, new(new(-0.22f, -0.1f, 0.2f), new(0.35f, 0.4f, 0.85f), down, 0.36f)),
                    new(7, new(new(-0.3f, -0.06f, -0.04f), new(0.2f, -0.06f, 1), new(0, -0.6f, 0.8f), 0.44f)),
                    new(12, new(new(-0.12f, -0.06f, 0.44f), new(0.06f, -0.42f, 0.9f), new(0, -0.9f, -0.3f), 0.3f, 1, 0.1f)),
                    new(18, new(new(-0.1f, -0.1f, 0.44f), new(0.05f, -0.46f, 0.88f), new(0, -0.9f, -0.3f), 0.3f, 1, 0.1f)),
                    new(40, new(new(-0.2f, -0.2f, 0.26f), new(0.4f, 0.3f, 0.85f), down, 0.36f))),
                Flight = falling
            },
            [(MoveId.Riposte, WeaponId.Pole)] = Art([Step(0, sweep, (0, 0.05f), (7, 0.18f), (16, 0.33f), (28, 0.53f)), Step(28, sweepEnd, (28, 0), (46, 0.35f))]) with
            {
                Wield = new(
                    new(0, new(new(-0.27f, -0.04f, 0.4f), new(1, 0.3f, 0.06f), new(0, 0.35f, 1), 0.44f, 1, -0.4f, 0.35f)),
                    new(5, new(new(-0.14f, -0.12f, 0.38f), new(0.95f, 0.12f, 0.35f), new(0, -0.4f, 1), 0.36f, 1, 0)),
                    new(9, new(new(-0.12f, -0.16f, 0.4f), new(0.45f, 0, 0.9f), down, 0.32f, 1, 0.2f)),
                    new(13, new(new(-0.16f, -0.16f, 0.4f), new(-0.3f, -0.02f, 0.95f), down, 0.32f, 1, 0.24f)),
                    new(17, new(new(-0.24f, -0.16f, 0.32f), new(-0.82f, 0.06f, 0.55f), new(0.5f, -0.6f, 0.6f), 0.32f, 1, 0.2f)),
                    new(28, new(new(-0.24f, -0.2f, 0.26f), new(-0.5f, 0.2f, 0.8f), new(0.2f, -0.8f, 0.4f), 0.34f, 1, 0.1f)),
                    new(46, poleStand))
            },
            [(MoveId.SpringUp, WeaponId.Pole)] = Art([Step(0, sweep, (0, 0.08f), (6, 0.2f), (15, 0.3f), (26, 0.53f)), Step(26, sweepEnd, (26, 0), (44, 0.3f))], new Twirl(2, 18, -1)) with
            {
                Wield = new(new(0, new(new(-0.24f, -0.16f, 0.3f), new(-0.2f, 0.2f, 0.95f), down, 0.34f, 1, 0)), new(6, new(new(-0.18f, -0.22f, 0.38f), new(0.1f, -0.1f, 1), down, 0.32f, 1, 0.2f)), new(16, new(new(-0.18f, -0.2f, 0.38f), new(-0.15f, -0.06f, 1), down, 0.32f, 1, 0.2f)), new(28, poleStand with { Slide = 0.1f }), new(44, poleStand))
            },
            [(MoveId.Mallet1, WeaponId.Mallet)] = Art([Step(0, smash, (0, 0.05f), (12, 0.38f), (18, 0.56f), (25, 0.72f), (38, 1), (56, 1.5f))]) with
            {
                Wield = new(new(0, malletStand), new(9, malletBack), new(15, malletTop), new(20, malletAhead), new(25, malletLow), new(38, malletLow with { Grip = new(0, -0.24f, 0.38f), Way = new(0.16f, -0.35f, 0.9f) }), new(56, malletStand))
            },
            [(MoveId.Mallet2, WeaponId.Mallet)] = Art([Step(0, sweep, (0, 0.02f), (13, 0.15f), (20, 0.22f), (28, 0.36f), (42, 0.53f)), Step(42, sweepEnd, (42, 0), (64, 0.5f))]) with
            {
                Wield = new(
                    new(0, malletLow with { Grip = new(0, -0.24f, 0.38f), Way = new(0.16f, -0.35f, 0.9f) }),
                    new(8, new(new(0.04f, -0.24f, 0.34f), new(0.75f, -0.3f, 0.55f), new(0.6f, -0.6f, -0.5f), -0.26f)),
                    new(14, new(new(0.06f, -0.17f, 0.32f), new(0.96f, 0, 0.1f), new(0.1f, -0.7f, -0.6f), -0.24f)),
                    new(20, new(new(0.02f, -0.14f, 0.42f), new(0.62f, 0.02f, 0.78f), new(0.78f, -0.3f, -0.6f), -0.24f)),
                    new(24, new(new(-0.08f, -0.12f, 0.46f), new(-0.1f, 0.06f, 1), new(1, -0.3f, 0.1f), -0.26f)),
                    new(28, new(new(-0.18f, -0.08f, 0.4f), new(-0.78f, 0.16f, 0.6f), new(0.6f, -0.2f, 0.78f), -0.28f)),
                    new(38, new(new(-0.22f, -0.05f, 0.32f), new(-0.8f, 0.55f, 0.05f), new(0.2f, 0, 1), -0.28f)),
                    new(64, malletStand))
            },
            [(MoveId.MalletHalf, WeaponId.Mallet)] = Art([Step(0, smash, (0, 0.44f), (8, 0.57f), (14, 0.72f), (28, 1), (50, 1.55f))]) with
            {
                Wield = new(new(0, malletBack), new(5, malletTop), new(9, malletAhead), new(14, malletLow), new(28, malletLow with { Grip = new(0, -0.26f, 0.4f) }), new(50, malletStand))
            },
            [(MoveId.MalletSmash, WeaponId.Mallet)] = Art([Step(0, smash, (0, 0.44f), (9, 0.58f), (15, 0.74f), (36, 0.95f), (62, 1.6f))]) with
            {
                Wield = new(new(0, malletBack with { Way = new(-0.3f, 0.3f, -0.9f) }), new(6, malletTop with { Grip = new(-0.16f, 0.38f, 0.14f) }), new(10, malletAhead), new(15, malletGround), new(36, malletGround), new(62, malletStand))
            },
            [(MoveId.MalletAir, WeaponId.Mallet)] = Art([Step(0, smash, (0, 0.3f), (13, 0.57f), (22, 0.74f), (34, 1), (46, 1.3f))]) with
            {
                Wield = new(new(0, new(new(-0.16f, -0.08f, 0.32f), new(-0.55f, 0.75f, 0.2f), forward, -0.28f, Around: 1)), new(7, malletBack), new(12, malletTop), new(16, malletAhead), new(22, malletLow), new(34, malletLow), new(46, malletStand)),
                Flight = new(new(0, gathered, gathered, 4), new(8, raised, trailing, -16), new(13, raised, trailing, -10), new(20, stretched, gathered, 30), new(34, gathered, trailing, 22), new(46, hanging, trailing, 6))
            },
            [(MoveId.Riposte, WeaponId.Mallet)] = Art([Step(0, smash, (0, 0.4f), (8, 0.58f), (16, 0.74f), (28, 1), (46, 1.5f))]) with
            {
                Wield = new(new(0, new(new(-0.24f, 0.02f, 0.4f), new(-0.72f, 0.66f, 0.12f), new(0.1f, 0.1f, 1), -0.34f)), new(4, malletTop with { Way = new(-0.35f, 0.9f, -0.25f) }), new(9, malletAhead), new(16, malletLow), new(28, malletLow with { Grip = new(0, -0.26f, 0.4f) }), new(46, malletStand))
            },
            [(MoveId.SpringUp, WeaponId.Mallet)] = Art([Step(0, sweep, (0, 0.08f), (6, 0.2f), (15, 0.3f), (28, 0.53f)), Step(28, sweepEnd, (28, 0), (44, 0.3f))], new Twirl(2, 18, 1)) with
            {
                Wield = new(new(0, new(new(-0.14f, -0.16f, 0.36f), new(-0.5f, 0.3f, 0.8f), new(1, 0, 0.6f), -0.26f)), new(6, new(new(-0.06f, -0.16f, 0.45f), new(-0.05f, 0, 1), new(1, -0.3f, 0), -0.26f)), new(16, new(new(-0.06f, -0.14f, 0.45f), new(0.1f, 0.05f, 1), new(1, -0.3f, 0), -0.26f)), new(26, new(new(-0.1f, -0.14f, 0.38f), new(-0.2f, 0.5f, 0.8f), new(0.5f, -0.4f, 0.7f), -0.26f)), new(44, malletStand))
            }
        };
    }

    private readonly Toolsmith smith = new();
    private readonly string rise = "UAL2/Sword_Regular_A";
    private readonly string riseEnd = "UAL2/Sword_Regular_A_Rec";
    private readonly string sweep = "UAL2/Sword_Regular_B";
    private readonly string sweepEnd = "UAL2/Sword_Regular_B_Rec";
    private readonly string smash = "UAL2/Sword_Regular_C";
    private readonly string thrust = "UAL2/Sword_Dash_RM";
    private readonly LegPose hanging = new(10, 28, 35);
    private readonly LegPose gathered = new(56, 94, 25, 8);
    private readonly LegPose raised = new(72, 92, 35, 10);
    private readonly LegPose trailing = new(-30, 50, 45, 6);
    private readonly LegPose stretched = new(-22, 12, 60);
    private readonly Vector3 forward = new(0.1f, 0, 1);
    private readonly Vector3 down = new(0, -1, 0.1f);
    private readonly Grasp poleStand = new(new(-0.21f, -0.28f, 0.08f), new(0.3f, 0.14f, 0.95f), new(0, -1, 0.1f), 0.36f, 1, 0, 0.3f);
    private readonly Grasp poleDrawn = new(new(-0.27f, -0.22f, -0.1f), new(0.14f, 0.04f, 1), new(0, -1, 0.1f), 0.5f, 1, 0, 0.3f);
    private readonly Grasp poleOut = new(new(-0.12f, -0.07f, 0.44f), new(0.04f, 0.02f, 1), new(0, -1, -0.1f), 0.2f, 1, 0.1f, 0.2f);
    private readonly Grasp malletStand = new(new(-0.15f, -0.12f, 0.3f), new(-0.5f, 0.82f, 0.12f), new(0.1f, 0, 1), -0.28f, Around: 1);
    private readonly Grasp malletBack = new(new(-0.31f, 0.15f, 0.17f), new(-0.34f, 0.6f, -0.72f), new(0.2f, 0.8f, 0.55f), -0.26f, Around: 1);
    private readonly Grasp malletTop = new(new(-0.19f, 0.32f, 0.16f), new(-0.14f, 1, 0.05f), new(0.05f, 0.1f, 1), -0.26f, Around: 1);
    private readonly Grasp malletAhead = new(new(-0.06f, 0.08f, 0.46f), new(0, 0.12f, 1), new(0, -1, 0.1f), -0.26f);
    private readonly Grasp malletLow = new(new(0, -0.24f, 0.44f), new(0.1f, -0.55f, 0.83f), new(0, -0.85f, -0.5f), -0.26f);
    private readonly Grasp malletGround = new(new(0, -0.32f, 0.42f), new(0.06f, -0.72f, 0.7f), new(0, -0.7f, -0.7f), -0.26f);
    private readonly Dictionary<WeaponId, ToolArt> tools;
    private readonly Dictionary<(MoveId Move, WeaponId Weapon), MoveArt> arts;

    /// <summary>Gets how a tool is held.</summary>
    /// <param name="weapon">The tool.</param>
    /// <returns>Its holds, or null for whatever one hand is enough for.</returns>
    public ToolArt? Tool(WeaponId weapon)
        => tools.GetValueOrDefault(weapon);

    /// <summary>Gets how a move is shown with a tool.</summary>
    /// <param name="move">The move.</param>
    /// <param name="weapon">The tool.</param>
    /// <returns>Its animations with that tool, or else with the first one it was drawn with, or null for a move that belongs to no tool.</returns>
    public MoveArt? Find(MoveId move, WeaponId weapon)
        => arts.TryGetValue((move, weapon), out MoveArt? art) ? art : arts.FirstOrDefault(entry => entry.Key.Move == move).Value;

    private MoveArt Art(ClipStep[] steps, params Twirl[] twirls)
        => new(steps, twirls);

    private ClipStep Step(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats);
}
