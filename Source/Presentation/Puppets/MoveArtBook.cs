namespace Markwardt.ActionSim;

/// <summary>How every move of the hero is shown.</summary>
internal interface IMoveArtBook
{
    /// <summary>How the hero carries itself through any action in the air that has no flight of its own.</summary>
    Flight Hover { get; }

    /// <summary>Gets how a move is shown.</summary>
    /// <param name="move">The move.</param>
    /// <param name="weapon">What the hero holds, for the moves that every tool has its own way with.</param>
    /// <returns>Its animations, or a plain slash for a move nobody drew.</returns>
    MoveArt Find(MoveId move, WeaponId weapon = WeaponId.Blade);

    /// <summary>Gets how a tool that takes both hands is held apart from the moves.</summary>
    /// <param name="weapon">The tool.</param>
    /// <returns>Its holds, or null for whatever one hand is enough for.</returns>
    ToolArt? Tool(WeaponId weapon);
}

/// <inheritdoc cref="IMoveArtBook" />
internal sealed class MoveArtBook : IMoveArtBook
{
    /// <summary>Draws every move.</summary>
    public MoveArtBook()
    {
        Flight crossing = new(new(0, gathered, gathered, 2, 10), new(7, raised, gathered, 0, 14), new(13, raised, stretched, 22, -8), new(22, trailing, raised, 24, 8), new(31, trailing, hanging, 14, 4), new(40, trailing, hanging, 5));
        Flight turning = new(new(0, gathered, gathered, 4, -6), new(9, raised, trailing, 22, -12), new(23, raised, trailing, 26, -8), new(40, hanging, trailing, 6));

        arts = new Dictionary<MoveId, MoveArt>
        {
            [MoveId.Slash1] = Art([Step(0, rise, (0, 0.05f), (10, 0.19f), (17, 0.31f), (25, 0.43f)), Step(25, riseEnd, (25, 0), (42, 0.3f))]),
            [MoveId.Slash2] = Art([Step(0, sweep, (0, 0.04f), (10, 0.2f), (17, 0.32f), (27, 0.53f)), Step(27, sweepEnd, (27, 0), (44, 0.3f))]),
            [MoveId.Slash3] = Art([Step(0, thrust, (0, 0.05f), (12, 0.265f), (19, 0.38f), (30, 0.62f), (48, 1))]),
            [MoveId.BreakFinish] = Art([Step(0, smash, (0, 0.05f), (25, 0.59f), (32, 0.71f), (46, 1), (74, 1.7f))]),
            [MoveId.NovaFinish] = Art([Step(0, sweep, (0, 0), (13, 0.17f), (20, 0.26f), (47, 0.3f), (58, 0.53f)), Step(58, sweepEnd, (58, 0), (82, 0.5f))], new Twirl(11, 30, -1), new Twirl(31, 50, -1)),
            [MoveId.Rush] = Art([Step(0, thrust, (0, 0.08f), (8, 0.265f), (18, 0.4f), (28, 0.65f), (44, 1))]),
            [MoveId.Rising] = Art([Step(0, rise, (0, 0.05f), (11, 0.19f), (19, 0.33f), (28, 0.43f)), Step(28, riseEnd, (28, 0), (46, 0.3f))], new Twirl(5, 22, 1)) with
            {
                Flight = new(new(4, gathered, gathered, 6), new(11, raised, stretched, -6, 6), new(19, raised, stretched, -16, -6), new(30, hanging, trailing, -4), new(46, hanging, trailing, 4))
            },
            [MoveId.Launch] = Art([Step(0, rise, (0, 0.04f), (11, 0.19f), (18, 0.32f), (28, 0.43f)), Step(28, riseEnd, (28, 0), (46, 0.35f))]),
            [MoveId.Air1] = Art([Step(0, rise, (0, 0.06f), (9, 0.19f), (16, 0.31f), (24, 0.43f)), Step(24, riseEnd, (24, 0), (40, 0.22f))]) with
            {
                Flight = new(new(0, gathered, gathered, 4, 6), new(8, raised, gathered, -4, 16), new(14, raised, stretched, 24, -10), new(24, gathered, trailing, 20, -8), new(40, hanging, trailing, 6))
            },
            [MoveId.Air2] = Art([Step(0, sweep, (0, 0.05f), (9, 0.2f), (16, 0.32f), (25, 0.53f)), Step(25, sweepEnd, (25, 0), (40, 0.22f))]) with
            {
                Flight = new(new(0, gathered, gathered, 10, -8), new(8, gathered, raised, -2, -16), new(14, stretched, raised, 24, 12), new(24, trailing, gathered, 20, 8), new(40, trailing, hanging, 6))
            },
            [MoveId.Air3] = Art([Step(0, sweep, (0, 0.04f), (10, 0.2f), (18, 0.3f), (27, 0.53f)), Step(27, sweepEnd, (27, 0), (44, 0.22f))], new Twirl(3, 21, -1)) with
            {
                Flight = new(new(0, gathered, gathered, 8, -8), new(9, raised, trailing, 30, -16), new(20, raised, trailing, 34, -12), new(29, gathered, trailing, 16, -4), new(44, hanging, trailing, 6))
            },
            [MoveId.AirFinish] = Art([Step(0, rise, (0, 0.06f), (10, 0.19f), (17, 0.32f)), Step(16, sweep, (16, 0.1f), (20, 0.2f), (27, 0.33f), (31, 0.42f)), Step(30, smash, (30, 0.47f), (37, 0.6f), (45, 0.72f), (56, 1), (72, 1.5f))], new Twirl(27, 42, 0, 1)) with
            {
                Flight = new(new(0, gathered, gathered, 4, 6), new(9, raised, gathered, -4, 12), new(15, raised, stretched, 20, -8), new(24, stretched, raised, 18, 10), new(31, tucked, tucked, 4), new(37, tucked, tucked, 10), new(43, trailing, stretched, 40), new(56, stretched, trailing, 26), new(72, hanging, trailing, 6))
            },
            [MoveId.AirDash] = Art([Step(0, thrust, (0, 0.08f), (7, 0.265f), (17, 0.4f), (28, 0.6f), (44, 0.9f))], new Twirl(4, 20, -1)) with
            {
                Flight = new(new(0, gathered, gathered, 10), new(7, trailing, stretched, 56), new(18, stretched, trailing, 60), new(28, gathered, trailing, 20), new(44, hanging, trailing, 6))
            },
            [MoveId.AirSweep] = Art([Step(0, sweep, (0, 0.04f), (11, 0.2f), (19, 0.3f), (29, 0.53f)), Step(29, sweepEnd, (29, 0), (48, 0.25f))], new Twirl(4, 24, -1)) with
            {
                Flight = new(new(0, gathered, gathered, 4), new(10, raised, trailing, 14, 8), new(22, raised, trailing, 16, 8), new(32, gathered, trailing, 8), new(48, hanging, trailing, 4))
            },
            [MoveId.Counter] = Art([Step(0, rise, (0, 0.08f), (7, 0.19f), (15, 0.34f), (24, 0.43f)), Step(24, riseEnd, (24, 0), (54, 0.5f))], new Twirl(2, 18, 1)),
            [MoveId.Retaliate] = Art([Step(0, sweep, (0, 0.04f), (15, 0.2f), (23, 0.32f), (34, 0.53f)), Step(34, sweepEnd, (34, 0), (52, 0.25f))], new Twirl(0, 17, 0, -1)) with
            {
                Flight = new(new(0, tucked, tucked), new(12, tucked, raised, 0, -6), new(19, stretched, raised, 28, 10), new(33, trailing, gathered, 18, 6), new(52, trailing, hanging, 6))
            },
            [MoveId.Twin1] = Art([Step(0, rise, (0, 0.06f), (7, 0.19f), (12, 0.31f)), Step(11, rise, true, (11, 0.05f), (16, 0.19f), (22, 0.33f), (33, 0.43f))]),
            [MoveId.Twin2] = Art([Step(0, sweep, true, (0, 0.06f), (7, 0.2f), (12, 0.32f)), Step(11, rise, (11, 0.05f), (16, 0.19f), (22, 0.33f), (33, 0.43f))]),
            [MoveId.Twin3] = Art([Step(0, sweep, (0, 0.05f), (8, 0.2f), (22, 0.3f), (34, 0.5f))], new Twirl(3, 24, -1)),
            [MoveId.Twin4] = Art([Step(0, rise, true, (0, 0.06f), (7, 0.19f), (12, 0.31f)), Step(11, rise, (11, 0.05f), (16, 0.19f), (22, 0.33f), (34, 0.43f))]),
            [MoveId.Twin5] = Art([Step(0, thrust, (0, 0.1f), (7, 0.27f), (12, 0.38f)), Step(11, thrust, true, (11, 0.12f), (16, 0.27f), (22, 0.4f), (42, 0.75f))]),
            [MoveId.BlazeFinish] = Art([Step(0, rise, (0, 0.06f), (9, 0.19f), (15, 0.32f)), Step(13, rise, true, (13, 0.05f), (19, 0.19f), (25, 0.32f)), Step(23, sweep, true, (23, 0.06f), (29, 0.2f), (35, 0.33f)), Step(33, rise, (33, 0.05f), (39, 0.19f), (46, 0.34f)), Step(45, smash, (45, 0.2f), (59, 0.59f), (67, 0.73f), (78, 1), (96, 1.5f))]),
            [MoveId.TwinAir1] = Art([Step(0, rise, (0, 0.06f), (7, 0.19f), (12, 0.31f)), Step(11, rise, true, (11, 0.05f), (16, 0.19f), (22, 0.33f), (33, 0.43f))]) with { Flight = crossing },
            [MoveId.TwinAir2] = Art([Step(0, sweep, true, (0, 0.06f), (7, 0.2f), (12, 0.32f)), Step(11, rise, (11, 0.05f), (16, 0.19f), (22, 0.33f), (33, 0.43f))]) with { Flight = crossing },
            [MoveId.TwinAir3] = Art([Step(0, sweep, (0, 0.05f), (8, 0.2f), (22, 0.3f), (34, 0.5f))], new Twirl(3, 24, -1)) with { Flight = turning },
            [MoveId.TwinAir4] = Art([Step(0, rise, true, (0, 0.06f), (7, 0.19f), (12, 0.31f)), Step(11, rise, (11, 0.05f), (16, 0.19f), (22, 0.33f), (34, 0.43f))]) with { Flight = crossing },
            [MoveId.MeteorFinish] = Art([Step(0, rise, (0, 0.06f), (9, 0.19f), (15, 0.32f)), Step(13, sweep, (13, 0.06f), (19, 0.2f), (25, 0.33f)), Step(23, rise, true, (23, 0.05f), (29, 0.19f), (35, 0.33f)), Step(36, smash, (36, 0.45f), (47, 0.6f), (55, 0.73f), (68, 1), (84, 1.5f))], new Twirl(36, 52, 0, 1)) with
            {
                Flight = new(new(0, gathered, gathered, 4, 6), new(8, raised, gathered, -2, 10), new(14, raised, stretched, 20, -8), new(24, stretched, raised, 20, 8), new(34, raised, stretched, 18, -8), new(40, tucked, tucked, 4), new(46, tucked, tucked, 10), new(53, trailing, stretched, 40), new(68, stretched, trailing, 26), new(84, hanging, trailing, 6))
            },
            [MoveId.Shot1] = Art([Upper(0, "UAL1/Punch_Cross", (0, 0.05f), (7, 0.26f), (28, 0.8f))]),
            [MoveId.Shot2] = Art([Upper(0, "UAL1/Punch_Jab", (0, 0.06f), (7, 0.27f), (28, 0.75f))]),
            [MoveId.Shot3] = Art([Upper(0, "UAL2/OverhandThrow", (0, 0.08f), (8, 0.36f), (32, 0.95f))]),
            [MoveId.TideFinish] = Art([Upper(0, "UAL1/Spell_Simple_Enter", (0, 0.05f), (16, 0.53f)), Upper(17, "UAL1/Spell_Simple_Shoot", (17, 0), (36, 0.5f)), Upper(38, "UAL1/Spell_Simple_Exit", (38, 0), (58, 0.43f))]),
            [MoveId.Vault] = Art([Step(0, tuck, (0, 0), (22, 0.4f)), Step(20, sweep, (20, 0.05f), (26, 0.2f), (34, 0.34f), (44, 0.53f)), Step(44, sweepEnd, (44, 0), (60, 0.45f))], new Twirl(2, 25, 0, 1)) with
            {
                Flight = new(new(2, gathered, gathered, 6), new(12, tucked, tucked), new(20, tucked, raised), new(29, stretched, raised, 12, 8), new(40, trailing, hanging, 6))
            },
            [MoveId.Topple] = Art([Step(0, rise, (0, 0), (10, 0.12f), (15, 0.19f), (23, 0.34f), (34, 0.43f)), Step(34, riseEnd, (34, 0), (66, 0.9f))]),
            [MoveId.Rebound] = Art([Step(0, sweep, (0, 0.14f), (4, 0.22f), (14, 0.3f), (24, 0.53f)), Step(24, sweepEnd, (24, 0), (38, 0.3f))], new Twirl(0, 16, -1)),
            [MoveId.Clash] = Art([Step(0, thrust, (0, 0.08f), (11, 0.3f), (18, 0.38f), (40, 0.5f)), Step(27, smash, (27, 0), (54, 0.59f), (62, 0.73f), (86, 1.3f))])
        };
        fallback = arts[MoveId.Slash1];
        Hover = new(new FlightBeat(0, gathered with { Lift = 40, Knee = 70 }, trailing with { Lift = -12 }, 6));
    }

    private readonly string rise = "UAL2/Sword_Regular_A";
    private readonly string riseEnd = "UAL2/Sword_Regular_A_Rec";
    private readonly string sweep = "UAL2/Sword_Regular_B";
    private readonly string sweepEnd = "UAL2/Sword_Regular_B_Rec";
    private readonly string smash = "UAL2/Sword_Regular_C";
    private readonly string thrust = "UAL2/Sword_Dash_RM";
    private readonly string tuck = "UAL2/NinjaJump_Idle";
    private readonly LegPose hanging = new(10, 28, 35);
    private readonly LegPose gathered = new(56, 94, 25, 8);
    private readonly LegPose raised = new(72, 92, 35, 10);
    private readonly LegPose trailing = new(-30, 50, 45, 6);
    private readonly LegPose stretched = new(-22, 12, 60);
    private readonly LegPose tucked = new(90, 118, 20, 10);
    private readonly Dictionary<MoveId, MoveArt> arts;
    private readonly MoveArt fallback;
    private readonly ToolArtBook tools = new();

    /// <inheritdoc />
    public Flight Hover { get; }

    /// <inheritdoc />
    public MoveArt Find(MoveId move, WeaponId weapon = WeaponId.Blade)
        => arts.TryGetValue(move, out MoveArt? art) ? art : tools.Find(move, weapon) ?? fallback;

    /// <inheritdoc />
    public ToolArt? Tool(WeaponId weapon)
        => tools.Tool(weapon);

    private MoveArt Art(ClipStep[] steps, params Twirl[] twirls)
        => new(steps, twirls);

    private ClipStep Step(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats);

    private ClipStep Step(int tick, string clip, bool isMirrored, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, isMirrored);

    private ClipStep Upper(int tick, string clip, params (int Tick, float Time)[] beats)
        => new(tick, clip, beats, false, true);
}
