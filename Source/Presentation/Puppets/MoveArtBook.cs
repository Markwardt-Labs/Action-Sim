namespace Markwardt.ActionSim;

/// <summary>How every move of the hero is shown.</summary>
internal interface IMoveArtBook
{
    /// <summary>Gets how a move is shown.</summary>
    /// <param name="move">The move.</param>
    /// <returns>Its animations, or a plain slash for a move nobody drew.</returns>
    MoveArt Find(MoveId move);
}

/// <inheritdoc cref="IMoveArtBook" />
internal sealed class MoveArtBook : IMoveArtBook
{
    /// <summary>Draws every move.</summary>
    public MoveArtBook()
    {
        arts = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Slash1] = Art([Step(0, rise, (0, 0.08f), (6, 0.24f), (10, 0.33f), (16, 0.43f)), Step(16, riseEnd, (16, 0), (24, 0.3f))]),
            [MoveId.Slash2] = Art([Step(0, sweep, (0, 0.06f), (6, 0.24f), (10, 0.34f), (17, 0.53f)), Step(17, sweepEnd, (17, 0), (24, 0.28f))]),
            [MoveId.Slash3] = Art([Step(0, thrust, (0, 0.1f), (7, 0.3f), (11, 0.4f), (26, 0.8f))]),
            [MoveId.BreakFinish] = Art([Step(0, smash, (0, 0.05f), (14, 0.63f), (19, 0.75f), (46, 1.6f))]),
            [MoveId.NovaFinish] = Art([Step(0, sweep, (0, 0), (8, 0.22f), (13, 0.27f), (31, 0.3f), (40, 0.53f)), Step(40, sweepEnd, (40, 0), (54, 0.6f))], new Twirl(8, 19, -1), new Twirl(21, 32, -1)),
            [MoveId.Rush] = Art([Step(0, thrust, (0, 0.12f), (5, 0.28f), (13, 0.42f), (28, 0.85f))]),
            [MoveId.Rising] = Art([Step(0, rise, (0, 0.08f), (7, 0.24f), (13, 0.36f), (20, 0.43f)), Step(20, riseEnd, (20, 0), (30, 0.35f))], new Twirl(2, 13, 1)),
            [MoveId.Launch] = Art([Step(0, rise, (0, 0.1f), (6, 0.24f), (11, 0.36f), (18, 0.43f)), Step(18, riseEnd, (18, 0), (30, 0.4f))]),
            [MoveId.Air1] = Art([Step(0, rise, (0, 0.1f), (5, 0.24f), (9, 0.34f), (15, 0.43f)), Step(15, riseEnd, (15, 0), (22, 0.2f))]),
            [MoveId.Air2] = Art([Step(0, sweep, (0, 0.08f), (5, 0.24f), (9, 0.34f), (16, 0.53f)), Step(16, sweepEnd, (16, 0), (22, 0.2f))]),
            [MoveId.Air3] = Art([Step(0, sweep, (0, 0.05f), (6, 0.24f), (11, 0.3f), (18, 0.53f)), Step(18, sweepEnd, (18, 0), (24, 0.2f))], new Twirl(1, 11, -1)),
            [MoveId.AirFinish] = Art([Step(0, combo, (0, 0.1f), (7, 0.25f), (10, 0.4f), (13, 0.72f), (16, 0.9f), (22, 1.55f), (27, 1.68f), (44, 2.2f))]),
            [MoveId.AirDash] = Art([Step(0, thrust, (0, 0.12f), (4, 0.28f), (12, 0.42f), (26, 0.8f))], new Twirl(0, 10, 0, 0, 1)),
            [MoveId.AirSweep] = Art([Step(0, sweep, (0, 0.05f), (7, 0.24f), (12, 0.3f), (20, 0.53f)), Step(20, sweepEnd, (20, 0), (28, 0.25f))], new Twirl(3, 13, -1)),
            [MoveId.Counter] = Art([Step(0, rise, (0, 0.12f), (5, 0.24f), (11, 0.36f), (18, 0.43f)), Step(18, riseEnd, (18, 0), (34, 0.5f))], new Twirl(1, 11, 1)),
            [MoveId.Retaliate] = Art([Step(0, sweep, (0, 0.08f), (6, 0.24f), (12, 0.34f), (20, 0.53f)), Step(20, sweepEnd, (20, 0), (30, 0.3f))], new Twirl(0, 7, 0, -1)),
            [MoveId.Twin1] = Art([Step(0, rise, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, rise, true, (6, 0.16f), (9, 0.25f), (12, 0.36f), (20, 0.43f))]),
            [MoveId.Twin2] = Art([Step(0, sweep, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, sweep, true, (6, 0.16f), (9, 0.25f), (12, 0.36f), (20, 0.53f))]),
            [MoveId.Twin3] = Art([Step(0, sweep, (0, 0.14f), (4, 0.25f), (11, 0.3f), (20, 0.5f))], new Twirl(1, 11, -1)),
            [MoveId.Twin4] = Art([Step(0, rise, true, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, sweep, (6, 0.16f), (9, 0.25f), (12, 0.36f), (22, 0.53f))]),
            [MoveId.Twin5] = Art([Step(0, thrust, (0, 0.16f), (4, 0.3f), (7, 0.36f)), Step(6, thrust, true, (6, 0.2f), (9, 0.3f), (22, 0.6f))]),
            [MoveId.BlazeFinish] = Art([Step(0, rise, (0, 0.1f), (8, 0.25f), (11, 0.34f)), Step(10, sweep, true, (10, 0.15f), (13, 0.25f), (16, 0.34f)), Step(15, rise, true, (15, 0.15f), (18, 0.25f), (21, 0.34f)), Step(20, sweep, (20, 0.15f), (23, 0.25f), (27, 0.36f)), Step(27, smash, (27, 0.1f), (36, 0.63f), (42, 0.76f), (58, 1.5f))]),
            [MoveId.TwinAir1] = Art([Step(0, rise, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, rise, true, (6, 0.16f), (9, 0.25f), (12, 0.36f), (20, 0.43f))]),
            [MoveId.TwinAir2] = Art([Step(0, sweep, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, sweep, true, (6, 0.16f), (9, 0.25f), (12, 0.36f), (20, 0.53f))]),
            [MoveId.TwinAir3] = Art([Step(0, sweep, (0, 0.14f), (4, 0.25f), (11, 0.3f), (20, 0.5f))], new Twirl(1, 11, -1)),
            [MoveId.TwinAir4] = Art([Step(0, rise, true, (0, 0.14f), (4, 0.25f), (7, 0.34f)), Step(6, sweep, (6, 0.16f), (9, 0.25f), (12, 0.36f), (22, 0.53f))]),
            [MoveId.MeteorFinish] = Art([Step(0, rise, (0, 0.12f), (6, 0.25f), (9, 0.34f)), Step(8, sweep, true, (8, 0.15f), (11, 0.25f), (14, 0.34f)), Step(13, rise, true, (13, 0.15f), (16, 0.25f), (19, 0.34f)), Step(19, smash, (19, 0.2f), (26, 0.63f), (32, 0.76f), (50, 1.5f))]),
            [MoveId.Shot1] = Art([Upper(0, "UAL1/Punch_Cross", (0, 0.1f), (4, 0.26f), (18, 0.75f))]),
            [MoveId.Shot2] = Art([Upper(0, "UAL1/Punch_Jab", (0, 0.12f), (4, 0.27f), (18, 0.7f))]),
            [MoveId.Shot3] = Art([Upper(0, "UAL2/OverhandThrow", (0, 0.14f), (4, 0.36f), (20, 0.9f))]),
            [MoveId.TideFinish] = Art([Upper(0, "UAL1/Spell_Simple_Enter", (0, 0.1f), (9, 0.53f)), Upper(10, "UAL1/Spell_Simple_Shoot", (10, 0), (24, 0.5f)), Upper(26, "UAL1/Spell_Simple_Exit", (26, 0), (40, 0.43f))]),
            [MoveId.Vault] = Art([Step(0, tuck, (0, 0), (16, 0.4f)), Step(15, sweep, (15, 0.1f), (20, 0.24f), (27, 0.36f), (34, 0.53f)), Step(34, sweepEnd, (34, 0), (46, 0.5f))], new Twirl(0, 16, 0, 1)),
            [MoveId.Topple] = Art([Step(0, rise, (0, 0), (8, 0.12f), (12, 0.24f), (18, 0.36f), (26, 0.43f)), Step(26, riseEnd, (26, 0), (50, 0.8f))]),
            [MoveId.Rebound] = Art([Step(0, sweep, (0, 0.18f), (3, 0.25f), (10, 0.3f), (18, 0.53f)), Step(18, sweepEnd, (18, 0), (26, 0.3f))], new Twirl(0, 10, -1)),
            [MoveId.Clash] = Art([Step(0, thrust, (0, 0.12f), (8, 0.3f), (13, 0.36f), (30, 0.5f)), Step(28, smash, (28, 0.15f), (40, 0.63f), (46, 0.76f), (60, 1.3f))])
        };
        fallback = arts[MoveId.Slash1];
    }

    private readonly string rise = "UAL2/Sword_Regular_A";
    private readonly string riseEnd = "UAL2/Sword_Regular_A_Rec";
    private readonly string sweep = "UAL2/Sword_Regular_B";
    private readonly string sweepEnd = "UAL2/Sword_Regular_B_Rec";
    private readonly string smash = "UAL2/Sword_Regular_C";
    private readonly string combo = "UAL2/Sword_Regular_Combo";
    private readonly string thrust = "UAL2/Sword_Dash_RM";
    private readonly string tuck = "UAL2/NinjaJump_Idle";
    private readonly Dictionary<MoveId, MoveArt> arts;
    private readonly MoveArt fallback;

    /// <inheritdoc />
    public MoveArt Find(MoveId move)
        => arts.GetValueOrDefault(move, fallback);

    private MoveArt Art(ClipStep[] steps, params Twirl[] twirls)
        => new(steps, twirls);

    private ClipStep Step(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats);

    private ClipStep Step(int tick, string clip, bool isMirrored, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, isMirrored);

    private ClipStep Upper(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, false, true);
}
