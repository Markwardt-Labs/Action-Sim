namespace Markwardt.LingeringSky;

/// <summary>How the humanoid monsters are shown: which animation plays at which tick of which attack. What any monster is heard doing is here too.</summary>
internal interface IFoeArtBook
{
    /// <summary>Gets how a kind of monster is shown.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>How it is shown, or null for a kind that is no humanoid.</returns>
    FoeArt? Find(EnemyKind kind);

    /// <summary>Gets what a kind of monster is heard doing besides landing its blows.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The sounds, those of one action and attack in the order they are heard in.</returns>
    IReadOnlyList<FoeCue> Cues(EnemyKind kind);
}

/// <inheritdoc cref="IFoeArtBook" />
internal sealed class FoeArtBook : IFoeArtBook
{
    /// <summary>Lays the book out.</summary>
    public FoeArtBook()
    {
        string stance = "UAL1/Sword_Idle";
        string dash = "UAL2/Sword_Dash_RM";
        string ready = "UAL1/Punch_Enter";
        string thrust = "UAL1/Punch_Cross";
        string rise = "UAL2/Sword_Regular_A";
        string riseEnd = "UAL2/Sword_Regular_A_Rec";
        string sweep = "UAL2/Sword_Regular_B";
        string sweepEnd = "UAL2/Sword_Regular_B_Rec";
        string smash = "UAL2/Sword_Regular_C";
        string combo = "UAL2/Sword_Regular_Combo";
        ArmPose trailing = new(new Vector3(-0.36f, -0.84f, -0.4f), new Vector3(-0.28f, -0.82f, -0.48f), new Vector3(-0.5f, -0.1f, -0.86f));
        ArmPose lowered = new(new Vector3(-0.32f, -0.94f, -0.08f), new Vector3(-0.28f, -0.94f, 0.18f), new Vector3(-0.4f, -0.5f, 0.77f));
        ArmPose beside = new(new Vector3(-0.44f, -0.82f, -0.36f), new Vector3(-0.42f, -0.62f, 0.66f), new Vector3(-0.38f, -0.06f, 0.92f), 0.3f);
        ArmPose paired = new(new Vector3(-0.42f, -0.88f, -0.2f), new Vector3(-0.42f, -0.62f, 0.66f), new Vector3(-0.36f, 0.2f, 0.9f));
        Grasp hookStand = new(new(-0.26f, -0.3f, 0.24f), new(-0.08f, 0.95f, 0.22f), new(0.1f, -0.2f, 1), 0.32f, 1, -0.06f, 0.3f);
        Grasp hookWalk = new(new(-0.35f, -0.3f, 0.13f), new(-0.14f, 0.9f, 0.4f), new(0.1f, -0.4f, 0.9f), 0.3f, 0, -0.14f, 0.2f);
        Grasp poleStand = new(new(-0.21f, -0.28f, 0.08f), new(0.3f, 0.14f, 0.95f), new(0, -1, 0.1f), 0.36f, 1, 0, 0.3f);
        Grasp poleDrawn = new(new(-0.27f, -0.22f, -0.1f), new(0.14f, 0.04f, 1), new(0, -1, 0.1f), 0.5f, 1, 0, 0.3f);
        Grasp poleOut = new(new(-0.12f, -0.07f, 0.44f), new(0.04f, 0.02f, 1), new(0, -1, -0.1f), 0.2f, 1, 0.1f, 0.2f);
        ArmPose shouldered = new(new Vector3(-0.42f, -0.86f, -0.28f), new Vector3(-0.28f, -0.5f, 0.82f), new Vector3(-0.24f, 0.24f, 0.94f));
        ArmPose leveled = new(new Vector3(-0.46f, -0.74f, -0.48f), new Vector3(-0.16f, -0.28f, 0.94f), new Vector3(-0.02f, 0.05f, 1), 0);
        ArmPose drawn = new(new Vector3(-0.5f, -0.4f, -0.77f), new Vector3(-0.2f, -0.34f, 0.92f), new Vector3(-0.1f, 0.08f, 0.99f), 0);

        arts = new()
        {
            [EnemyKind.Lancer] = new FoeArt(0.94f, stance, shouldered, 0,
            [
                new AttackArt(
                    [Step(0, ready, (0, 0.22f), (32, 0.87f))],
                    [Couched(0, thrust, (0, 0.13f), (5, 0.27f), (12, 0.45f)), Step(13, rise, (13, 0.05f), (19, 0.19f), (26, 0.31f), (34, 0.43f))],
                    [Step(0, riseEnd, (0, 0), (30, 0.9f))],
                    [],
                    Gather: drawn),
                new AttackArt(
                    [Step(0, ready, (0, 0.22f), (22, 0.87f), (48, 0.87f))],
                    [Couched(0, thrust, (0, 0.13f), (4, 0.3f), (44, 0.42f))],
                    [Couched(0, thrust, (0, 0.45f), (24, 0.55f)), Step(24, stance, (24, 0), (50, 0.43f))],
                    [],
                    leveled,
                    Gather: drawn)
            ]),
            [EnemyKind.Regent] = new FoeArt(1.38f, stance, trailing, 5,
            [
                new AttackArt(
                    [Step(0, combo, (0, 0), (34, 0.1f))],
                    [Step(0, combo, (0, 0.1f), (6, 0.25f), (17, 0.5f), (28, 0.72f), (36, 1), (52, 1.44f), (61, 1.66f), (80, 2))],
                    [Step(0, combo, (0, 2), (40, 2.95f))],
                    []),
                new AttackArt(
                    [Step(0, dash, (0, 0), (44, 0.2f))],
                    [Step(0, dash, (0, 0.2f), (8, 0.27f), (16, 0.36f), (22, 0.5f))],
                    [Step(0, dash, (0, 0.5f), (50, 1.5f))],
                    []),
                new AttackArt(
                    [Step(0, "UAL1/Jump_Start", (0, 0), (36, 0.25f))],
                    [Step(0, smash, (0, 0.12f), (20, 0.45f), (30, 0.65f), (40, 0.9f))],
                    [Step(0, smash, (0, 0.9f), (56, 1.95f))],
                    []),
                new AttackArt(
                    [Step(0, "UAL1/Spell_Simple_Enter", (0, 0), (40, 0.53f))],
                    [Step(0, "UAL1/Spell_Simple_Shoot", (0, 0), (30, 0.5f))],
                    [Step(0, "UAL1/Spell_Simple_Exit", (0, 0), (40, 0.43f))],
                    [],
                    null,
                    0.55f),
                new AttackArt(
                    [Step(0, sweep, (0, 0), (40, 0.12f))],
                    [Step(0, sweep, (0, 0.12f), (8, 0.25f), (56, 0.3f)), Step(56, rise, (56, 0.03f), (64, 0.25f), (76, 0.43f))],
                    [Step(0, riseEnd, (0, 0), (60, 0.95f))],
                    [new Twirl(0, 14, -1), new Twirl(14, 28, -1), new Twirl(28, 42, -1), new Twirl(42, 56, -1)])
            ]),
            [EnemyKind.Cas] = new FoeArt(0.875f, stance, paired, 3.5f,
            [
                new AttackArt(
                    [Step(0, rise, (0, 0), (20, 0.07f), (32, 0.08f))],
                    [Step(0, rise, (0, 0.08f), (5, 0.19f), (10, 0.33f), (14, 0.43f)), Mirrored(14, rise, (14, 0.06f), (20, 0.19f), (26, 0.33f), (34, 0.43f))],
                    [Mirrored(0, riseEnd, (0, 0), (34, 0.92f))],
                    []),
                new AttackArt(
                    [Step(0, dash, (0, 0), (40, 0.2f))],
                    [Step(0, dash, (0, 0.2f), (4, 0.28f), (15, 0.4f), (22, 0.52f))],
                    [Step(0, dash, (0, 0.52f), (44, 1.5f))],
                    []),
                new AttackArt(
                    [Step(0, sweep, (0, 0), (36, 0.11f))],
                    [Step(0, sweep, (0, 0.11f), (6, 0.24f), (18, 0.33f), (26, 0.5f))],
                    [Step(0, sweepEnd, (0, 0), (42, 0.95f))],
                    [new Twirl(2, 20, -1)])
            ])
            {
                Walk = "UAL1/Walk_Formal",
                OffHand = paired,
                Stillness = 0.7f
            },
            [EnemyKind.Vell] = new FoeArt(0.999f, "UAL1/Idle", beside, 3.5f,
            [
                new AttackArt(
                    [Step(0, sweep, (0, 0), (26, 0.1f), (40, 0.11f))],
                    [Step(0, sweep, (0, 0.11f), (7, 0.21f), (14, 0.35f), (24, 0.53f))],
                    [Step(0, sweepEnd, (0, 0), (40, 0.98f))],
                    []),
                new AttackArt(
                    [Step(0, ready, (0, 0.22f), (26, 0.87f), (46, 0.87f))],
                    [Couched(0, thrust, (0, 0.13f), (5, 0.3f), (15, 0.42f), (22, 0.46f))],
                    [Couched(0, thrust, (0, 0.46f), (24, 0.58f)), Step(24, "UAL1/Idle", (24, 0), (50, 0.43f))],
                    [],
                    Gather: drawn),
                new AttackArt(
                    [Step(0, smash, (0, 0), (34, 0.42f), (50, 0.45f))],
                    [Step(0, smash, (0, 0.45f), (11, 0.58f), (18, 0.73f), (28, 0.9f))],
                    [Step(0, smash, (0, 0.9f), (56, 1.95f))],
                    [])
            ])
            {
                Walk = "UAL1/Walk_Formal",
                Rest = lowered,
                Stillness = 0.7f
            },
            [EnemyKind.Outsider] = new FoeArt(0.927f, "UAL1/Idle", trailing, 3.5f,
            [
                new AttackArt(
                    [Step(0, sweep, (0, 0), (40, 0.1f))],
                    [Step(0, sweep, (0, 0.1f), (7, 0.2f), (15, 0.35f), (26, 0.53f))],
                    [Step(0, sweepEnd, (0, 0), (42, 0.98f))],
                    [])
                {
                    Wield = new(
                        new(0, hookStand),
                        new(24, new(new(-0.3f, -0.14f, 0.04f), new(-0.85f, 0.1f, -0.42f), new(-0.3f, -0.3f, 0.85f), 0.34f, 1, 0.1f)),
                        new(40, new(new(-0.3f, -0.14f, 0), new(-0.8f, 0.05f, -0.55f), new(-0.45f, -0.25f, 0.85f), 0.34f, 1, 0.1f)),
                        new(47, new(new(-0.2f, -0.2f, 0.34f), new(-0.4f, -0.3f, 0.85f), new(0.85f, -0.2f, 0.4f), 0.34f, 1, 0.14f)),
                        new(52, new(new(-0.08f, -0.2f, 0.38f), new(0.45f, -0.28f, 0.85f), new(0.85f, -0.1f, -0.45f), 0.32f, 1, 0.14f)),
                        new(57, new(new(0, -0.18f, 0.32f), new(0.92f, -0.1f, 0.35f), new(0.35f, 0, -0.93f), 0.3f, 1, 0.1f)),
                        new(66, new(new(0, -0.18f, 0.3f), new(0.95f, 0, 0.2f), new(0.2f, 0, -0.95f), 0.3f, 1, 0.06f)),
                        new(80, new(new(-0.12f, -0.28f, 0.3f), new(0.45f, 0.1f, 0.85f), new(0.3f, -0.9f, 0), 0.3f, 1, 0)),
                        new(92, new(new(-0.23f, -0.3f, 0.27f), new(0.06f, 0.65f, 0.7f), new(0.1f, -0.6f, 0.7f), 0.32f, 1, -0.04f)),
                        new(108, hookStand))
                },
                new AttackArt(
                    [Step(0, dash, (0, 0), (44, 0.19f))],
                    [Step(0, dash, (0, 0.19f), (9, 0.32f), (20, 0.4f), (32, 0.62f))],
                    [Step(0, dash, (0, 0.62f), (44, 1.5f))],
                    [])
                {
                    Wield = new(
                        new(0, hookStand),
                        new(28, new(new(-0.28f, -0.16f, -0.08f), new(0.12f, 0.16f, 1), new(0, -1, 0.15f), 0.46f)),
                        new(44, new(new(-0.28f, -0.16f, -0.12f), new(0.12f, 0.14f, 1), new(0, -1, 0.15f), 0.46f)),
                        new(54, new(new(-0.12f, -0.04f, 0.44f), new(0.05f, 0.3f, 1), new(0, -1, 0), 0.22f, 1, 0.3f)),
                        new(58, new(new(-0.12f, -0.07f, 0.44f), new(0.05f, 0.18f, 1), new(0, -1, 0), 0.22f, 1, 0.3f)),
                        new(67, new(new(-0.27f, -0.22f, -0.02f), new(0.12f, 0.2f, 1), new(0, -1, 0.1f), 0.42f, 1, 0.05f)),
                        new(80, new(new(-0.27f, -0.24f, 0), new(0.14f, 0.1f, 1), new(0, -1, 0.1f), 0.42f)),
                        new(120, hookStand))
                },
                new AttackArt(
                    [Step(0, rise, (0, 0), (32, 0.08f))],
                    [Step(0, rise, (0, 0.08f), (5, 0.2f), (10, 0.32f), (18, 0.43f))],
                    [Step(0, riseEnd, (0, 0), (36, 0.95f))],
                    [])
                {
                    Wield = new(
                        new(0, hookStand),
                        new(20, new(new(-0.3f, -0.06f, 0.24f), new(-0.2f, 0.94f, 0.2f), new(0.1f, -0.2f, 1), 0.32f)),
                        new(32, new(new(-0.32f, -0.04f, 0.2f), new(-0.24f, 0.92f, 0.28f), new(0.1f, -0.3f, 1), 0.32f)),
                        new(37, new(new(-0.3f, -0.16f, 0.4f), new(-0.34f, 0.34f, -0.86f), new(0, 0.86f, 0.4f), 0.32f, 0, -0.16f, 0.3f)),
                        new(42, new(new(-0.3f, -0.12f, 0.47f), new(-0.34f, 0.2f, -0.92f), new(0, 0.95f, 0.3f), 0.32f, 0, -0.16f, 0.3f)),
                        new(52, new(new(-0.32f, -0.16f, 0.4f), new(-0.45f, 0.45f, -0.75f), new(0, 0.78f, 0.6f), 0.32f, 0, -0.12f, 0.3f)),
                        new(68, new(new(-0.3f, -0.24f, 0.3f), new(-0.4f, 0.9f, -0.1f), new(0.1f, 0.1f, 1), 0.32f, 0, -0.08f, 0.3f)),
                        new(86, hookStand))
                }
            ])
            {
                Walk = "UAL1/Walk_Formal",
                Hold = new(smith.HookLength, 0.04f, hookStand, hookWalk, new(new(-0.36f, -0.16f, 0.24f), new(-0.34f, 0.9f, 0.1f), new(0.1f, 0, 1), 0.28f, 1, -0.1f), new(new(-0.26f, 0.02f, 0.38f), new(0.85f, 0.5f, 0.1f), new(0, 0.2f, 1), 0.42f, 1, -0.2f, 0.35f)),
                Stillness = 0.7f
            },
            [EnemyKind.Tipper] = new FoeArt(0.875f, stance, trailing, 0,
            [
                new AttackArt(
                    [Step(0, dash, (0, 0), (36, 0.17f))],
                    [Step(0, dash, (0, 0.17f), (6, 0.29f), (11, 0.38f), (18, 0.5f))],
                    [Step(0, dash, (0, 0.5f), (34, 1.4f))],
                    [])
                {
                    Wield = new(new(0, poleStand), new(20, poleDrawn), new(36, poleDrawn with { Grip = new(-0.27f, -0.21f, -0.13f) }), new(42, poleOut), new(48, poleOut), new(58, poleStand with { Slide = 0.1f }), new(88, poleStand))
                },
                new AttackArt(
                    [Step(0, dash, (0, 0), (44, 0.2f))],
                    [Step(0, dash, (0, 0.2f), (5, 0.3f), (17, 0.4f), (26, 0.55f))],
                    [Step(0, dash, (0, 0.55f), (46, 1.5f))],
                    [])
                {
                    Wield = new(new(0, poleStand), new(26, poleDrawn with { Grip = new(-0.27f, -0.24f, -0.12f), Way = new(0.12f, 0.1f, 1) }), new(44, poleDrawn with { Grip = new(-0.27f, -0.24f, -0.16f), Way = new(0.12f, 0.08f, 1) }), new(49, poleOut with { Slide = 0.2f }), new(62, poleOut with { Slide = 0.24f }), new(74, poleStand with { Slide = 0.1f }), new(116, poleStand))
                }
            ])
            {
                Hold = new(smith.PoleLength, 0.04f, poleStand, new(new(-0.24f, -0.26f, 0.14f), new(0.42f, 0.4f, 0.82f), new(0, -1, 0.1f), 0.36f, 1, -0.1f, 0.3f), new(new(-0.34f, -0.26f, 0.16f), new(-0.45f, -0.02f, 0.88f), new(0.1f, -0.9f, 0.3f), 0.3f, 0, -0.1f), new(new(-0.27f, -0.04f, 0.4f), new(1, 0.3f, 0.06f), new(0, 0.35f, 1), 0.48f, 1, -0.45f, 0.35f))
            }
        };

        cues = new()
        {
            [EnemyKind.Darter] =
            [
                Warn("Dart", 0, SoundKind.Rustle, -4, 1.3f),
                Warn("Dart", 26, SoundKind.ChargeFull, -6, 1.5f),
                Beat("Dart", 0, SoundKind.Whoosh, 0, 1.25f),
                Beat("Dart", 15, SoundKind.Snap, -5, 1.6f)
            ],
            [EnemyKind.Brood] =
            [
                Warn("Spill", 0, SoundKind.Rustle, 0, 0.7f),
                Warn("Spill", 26, SoundKind.Rustle, 0, 0.85f),
                Beat("Spill", 8, SoundKind.Spill),
                Warn("Shake Off", 0, SoundKind.Spill, -6, 0.8f),
                Beat("Shake Off", 3, SoundKind.HeavySwing, 0, 0.8f),
                Beat("Shake Off", 21, SoundKind.HeavySwing, 0, 0.75f),
                Warn("Lurch", 0, SoundKind.Rustle, 0, 0.6f),
                Beat("Lurch", 0, SoundKind.Whoosh, 0, 0.7f),
                Beat("Lurch", 10, SoundKind.Quake, -5, 1.2f)
            ],
            [EnemyKind.Longjaw] =
            [
                Warn("Lunge", 4, SoundKind.Roar, -8, 1.5f),
                Beat("Lunge", 0, SoundKind.Whoosh, 2, 0.6f),
                Beat("Lunge", 35, SoundKind.Snap),
                Warn("Double Lunge", 4, SoundKind.Roar, -5, 1.6f),
                Beat("Double Lunge", 0, SoundKind.Whoosh, 2, 0.6f),
                Beat("Double Lunge", 31, SoundKind.Snap),
                Warn("Second Lunge", 4, SoundKind.Roar, -5, 1.35f),
                Beat("Second Lunge", 0, SoundKind.Whoosh, 2, 0.55f),
                Beat("Second Lunge", 35, SoundKind.Snap),
                Warn("Tail Sweep", 6, SoundKind.Rustle, -2, 0.7f),
                Beat("Tail Sweep", 4, SoundKind.HeavySwing, 0, 0.7f),
                Warn("Snap", 0, SoundKind.Roar, -12, 1.8f),
                Beat("Snap", 5, SoundKind.Snap, 2)
            ],
            [EnemyKind.Toller] =
            [
                Warn("Toll", 0, SoundKind.Line, -4, 0.6f),
                Beat("Toll", 5, SoundKind.Toll),
                Warn("Peal", 0, SoundKind.Line, -2, 0.5f),
                Beat("Peal", 5, SoundKind.Toll),
                Beat("Peal", 45, SoundKind.Toll, 0, 1.12f),
                Beat("Peal", 85, SoundKind.Toll, 0, 1.25f),
                Warn("Drop", 0, SoundKind.Line, -2, 0.45f),
                Beat("Drop", 1, SoundKind.HeavySwing, 0, 0.6f),
                Beat("Drop", 6, SoundKind.Toll, 3, 0.7f)
            ],
            [EnemyKind.Magpie] =
            [
                Warn("Peck", 0, SoundKind.Caw, -8, 1.35f),
                Beat("Peck", 4, SoundKind.Snap, -4, 1.5f),
                Beat("Peck", 24, SoundKind.Snap, -2, 1.35f),
                Warn("Wing Sweep", 0, SoundKind.Rustle, -2, 0.8f),
                Beat("Wing Sweep", 2, SoundKind.Wings, 0, 1.2f),
                Warn("Snatch", 0, SoundKind.Caw, -3, 0.9f),
                Beat("Snatch", 0, SoundKind.Wings, 1),
                Beat("Snatch", 12, SoundKind.Whoosh, 0, 0.7f),
                Warn("Glitter", 0, SoundKind.Bell, -6, 1.4f),
                Beat("Glitter", 2, SoundKind.Ice, -4, 1.5f),
                Warn("Gust", 0, SoundKind.Caw, -5, 0.75f),
                Beat("Gust", 2, SoundKind.Wings, 3, 0.8f),
                Beat("Gust", 24, SoundKind.Wings, 4, 0.75f),
                Warn("Shine Dive", 0, SoundKind.Caw, 2, 0.8f),
                Beat("Shine Dive", 0, SoundKind.Wings, 2, 0.9f),
                Beat("Shine Dive", 24, SoundKind.Wings, 0, 1.05f),
                Beat("Shine Dive", 42, SoundKind.Wings, 0, 1.1f),
                Beat("Shine Dive", 60, SoundKind.ChargeFull, 0, 0.8f),
                Beat("Shine Dive", 77, SoundKind.Whoosh, 4, 0.6f),
                Warn("Glitter Storm", 0, SoundKind.Caw, 0, 1.1f),
                Beat("Glitter Storm", 2, SoundKind.Ice, -4, 1.5f),
                Beat("Glitter Storm", 26, SoundKind.Ice, -4, 1.4f),
                Beat("Glitter Storm", 50, SoundKind.Ice, -4, 1.6f),
                Beat("Glitter Storm", 74, SoundKind.Ice, -4, 1.45f),
                new(EnemyAction.Spawn, null, 8, SoundKind.Wings, 0, 0.9f),
                new(EnemyAction.Spawn, null, 68, SoundKind.Caw, 3),
                new(EnemyAction.Dying, null, 0, SoundKind.Caw, 2, 0.7f),
                new(EnemyAction.Dying, null, 74, SoundKind.Wings, 2, 0.9f),
                new(EnemyAction.Dying, null, 92, SoundKind.Wings, 0, 0.95f),
                new(EnemyAction.Dying, null, 110, SoundKind.Wings, -2),
                new(EnemyAction.Dying, null, 128, SoundKind.Caw, -4, 1.1f)
            ],
            [EnemyKind.Sack] =
            [
                Warn("Swing", 0, SoundKind.Line, -6, 0.7f),
                Warn("Swing", 34, SoundKind.Line, -8, 0.55f),
                Beat("Swing", 2, SoundKind.HeavySwing, -2, 0.7f)
            ]
        };
    }

    private readonly Toolsmith smith = new();
    private readonly Dictionary<EnemyKind, FoeArt> arts;
    private readonly Dictionary<EnemyKind, FoeCue[]> cues;

    /// <inheritdoc />
    public FoeArt? Find(EnemyKind kind)
        => arts.GetValueOrDefault(kind);

    /// <inheritdoc />
    public IReadOnlyList<FoeCue> Cues(EnemyKind kind)
        => cues.GetValueOrDefault(kind) ?? [];

    private FoeCue Warn(string attack, int tick, SoundKind sound, float volume = 0, float pitch = 1)
        => new(EnemyAction.Windup, attack, tick, sound, volume, pitch);

    private FoeCue Beat(string attack, int tick, SoundKind sound, float volume = 0, float pitch = 1)
        => new(EnemyAction.Strike, attack, tick, sound, volume, pitch);

    private ClipStep Step(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats);

    // The same animation with its sides swapped, for a blow with the left hand.
    private ClipStep Mirrored(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, true);

    private ClipStep Couched(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, false, false, 1);
}
