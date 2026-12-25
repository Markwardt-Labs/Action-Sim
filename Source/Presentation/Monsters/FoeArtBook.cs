namespace Markwardt.ActionSim;

/// <summary>How the humanoid monsters are shown: which animation plays at which tick of which attack.</summary>
internal interface IFoeArtBook
{
    /// <summary>Gets how a kind of monster is shown.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>How it is shown, or null for a kind that is no humanoid.</returns>
    FoeArt? Find(EnemyKind kind);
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
        string smash = "UAL2/Sword_Regular_C";
        string combo = "UAL2/Sword_Regular_Combo";
        ArmPose trailing = new(new Vector3(-0.36f, -0.84f, -0.4f), new Vector3(-0.28f, -0.82f, -0.48f), new Vector3(-0.5f, -0.1f, -0.86f));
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
            ])
        };
    }

    private readonly Dictionary<EnemyKind, FoeArt> arts;

    /// <inheritdoc />
    public FoeArt? Find(EnemyKind kind)
        => arts.GetValueOrDefault(kind);

    private ClipStep Step(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats);

    private ClipStep Couched(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, false, false, 1);
}
