namespace Markwardt.ActionSim;

/// <summary>The courses the camera takes by itself, in the place each is seen in.</summary>
internal sealed class ShotBook
{
    private readonly ShotCourse none = new(1, [new ShotKey(0, new Vector3(0, 3, 6), Vector3.Zero)]);
    private readonly Dictionary<ShotId, ShotCourse> shots = new()
    {
        [ShotId.Arrival] = new(600,
        [
            new(0, new Vector3(74, 26, 92), new Vector3(-6, 6, 8), 52), new(300, new Vector3(16, 21, 60), new Vector3(-34, 6, -20), 48), new(300, new Vector3(-26, 13, -6), new Vector3(-74, 24, -96), 42), new(600, new Vector3(-31, 9, -14), new Vector3(-46, 5.6f, -27), 46)
        ]),
        [ShotId.BoxPlays] = new(560,
        [
            new(0, new Vector3(103.4f, 4.7f, -0.6f), new Vector3(102.1f, 4.35f, 2.2f), 34), new(200, new Vector3(103, 4.6f, 0.2f), new Vector3(102.1f, 4.35f, 2.2f), 30), new(200, new Vector3(84, 7, 22), new Vector3(20, 6, -6), 50), new(560, new Vector3(62, 15, 44), new Vector3(-30, 10, -30), 44)
        ]),
        [ShotId.Mill] = new(330,
        [
            new(0, new Vector3(-58, 22, -62), new Vector3(-76.5f, 28, -98.5f), 40), new(330, new Vector3(-53, 19, -56), new Vector3(-76.5f, 29, -98.5f), 34)
        ]),
        [ShotId.SkyCracks] = new(420,
        [
            new(0, new Vector3(-43, 9.2f, -33), new Vector3(-26, 6.4f, -16), 48), new(170, new Vector3(-41, 10.4f, -31), new Vector3(4, 22, 0), 52), new(420, new Vector3(-38, 12, -28), new Vector3(70, 66, -30), 54)
        ]),
        [ShotId.SkyBreaks] = new(610,
        [
            new(0, new Vector3(30, 5, 14), new Vector3(82, 46, -76), 58), new(196, new Vector3(32, 5, 13), new Vector3(83, 53, -80), 48), new(230, new Vector3(32.4f, 4.9f, 13.2f), new Vector3(82, 48, -72), 48), new(330, new Vector3(36, 9.4f, 15), new Vector3(83, 35, -46), 53), new(610, new Vector3(52, 13.5f, 19), new Vector3(105, 28, -34), 52)
        ])
        { Reveal = 200, Blows = [46, 106, 158] },
        [ShotId.Descent] = new(330,
        [
            new(0, new Vector3(78, 9, 20), new Vector3(108, 20, -26), 50), new(330, new Vector3(84, 6, 14), new Vector3(108, 9, -16), 46)
        ]),
        [ShotId.Window] = new(420,
        [
            new(0, new Vector3(101, 4.8f, -8.6f), new Vector3(102.3f, 4.2f, 0.4f), 40), new(420, new Vector3(101.7f, 4.5f, -5.8f), new Vector3(102.3f, 4.25f, 0.6f), 28)
        ]),
        [ShotId.BoxTaken] = new(330,
        [
            new(0, new Vector3(87, 7, 1), new Vector3(105.6f, 18, -24), 52), new(330, new Vector3(85, 6.2f, 4), new Vector3(108, 40, -36), 56)
        ]),
        [ShotId.Folding] = new(480,
        [
            new(0, new Vector3(90, 5, -5), new Vector3(20, 7, -6), 50), new(480, new Vector3(86, 7.4f, -2), new Vector3(-10, 12, -14), 40)
        ]),
        [ShotId.Waking] = new(480,
        [
            new(0, new Vector3(100.6f, 4.4f, -10.2f), new Vector3(104.6f, 3.2f, -7), 44), new(180, new Vector3(99.4f, 4.9f, -9.4f), new Vector3(104.4f, 3.5f, -7), 46), new(180, new Vector3(88, 6, 0), new Vector3(10, 10, -8), 50), new(480, new Vector3(84, 8, 3), new Vector3(-10, 14, -12), 42)
        ]),
        [ShotId.Engine] = new(360,
        [
            new(0, new Vector3(116.4f, 5, -4.6f), new Vector3(119.4f, 3.6f, -9), 40), new(360, new Vector3(118.4f, 4.6f, -5.4f), new Vector3(119.4f, 3.5f, -8.8f), 32)
        ]),
        [ShotId.MagpieComes] = new(360,
        [
            new(0, new Vector3(82, 3.2f, 1.6f), new Vector3(74, 34, -30), 56), new(170, new Vector3(81, 3.2f, 1), new Vector3(68, 14, -4), 50), new(360, new Vector3(79.6f, 3.4f, 0.4f), new Vector3(66, 3.4f, 1.6f), 44)
        ]),
        [ShotId.MagpieFlees] = new(300,
        [
            new(0, new Vector3(74.4f, 3.3f, 4.4f), new Vector3(66.6f, 4, 0), 54), new(300, new Vector3(76.4f, 3, 5.2f), new Vector3(74, 34, -34), 56)
        ]),
        [ShotId.Whistle] = new(240,
        [
            new(0, new Vector3(113.8f, 4.7f, -7), new Vector3(117.6f, 4.4f, -3.6f), 38), new(240, new Vector3(114.8f, 4.6f, -6.2f), new Vector3(117.6f, 4.45f, -3.6f), 30)
        ]),
        [ShotId.Leaving] = new(720,
        [
            new(0, new Vector3(136, 5, -13), new Vector3(121, 4, -7.4f), 50), new(260, new Vector3(152, 7, -8), new Vector3(140, 4, -3), 48), new(260, new Vector3(9, 7, 13), new Vector3(0, 1.6f, -6), 54), new(720, new Vector3(6.4f, 4.4f, 12), new Vector3(0, 2, -10), 48)
        ])
        { Follows = PropKind.Engine, FollowsFrom = 260 },
        [ShotId.Rising] = new(420,
        [
            new(0, new Vector3(14, -1.6f, -11), new Vector3(0, 2, 0), 54), new(420, new Vector3(11, 5.4f, 14), new Vector3(0, 3, -14), 58)
        ])
        { Follows = PropKind.Engine },
        [ShotId.EndOfPlanks] = new(330,
        [
            new(0, new Vector3(3, 5, 13), new Vector3(0, 9, -40), 54), new(110, new Vector3(2, 8, 2), new Vector3(0, 11, -60), 52), new(330, new Vector3(4, 16, -48), new Vector3(0, 13.4f, -100), 44)
        ]),
        [ShotId.Boathouse] = new(330,
        [
            new(0, new Vector3(4, 5, 17), new Vector3(-2, 4, -20), 54), new(110, new Vector3(5, 9, -6), new Vector3(0, 5, -60), 52), new(330, new Vector3(5, 9, -92), new Vector3(0, 3.2f, -119), 46)
        ]),
        [ShotId.MillTop] = new(330,
        [
            new(0, new Vector3(2, 3.6f, 13), new Vector3(1, 7, -20), 54), new(110, new Vector3(-1, 9, 2), new Vector3(2, 14, -60), 52), new(330, new Vector3(-7, 19, -84), new Vector3(0, 20, -127), 46)
        ]),
        [ShotId.Raft] = new(210,
        [
            new(0, new Vector3(39.6f, 3.4f, 24), new Vector3(46.4f, 1.1f, 30.6f), 50), new(210, new Vector3(41.4f, 2.2f, 34.6f), new Vector3(46.4f, 1.3f, 30.6f), 46)
        ]),
        [ShotId.Tools] = new(300,
        [
            new(0, new Vector3(-36.7f, 6.75f, -26.9f), new Vector3(-39.6f, 5.85f, -27.4f), 46), new(300, new Vector3(-36.5f, 6.85f, -29.9f), new Vector3(-39.6f, 5.85f, -30.7f), 44)
        ])
        { EndsBehind = true },
        [ShotId.Away] = new(420,
        [
            new(0, new Vector3(5.6f, 3.4f, 13), new Vector3(-1, 7.4f, -27), 52), new(420, new Vector3(10, 6.4f, 25), new Vector3(-4, 13, -45), 44)
        ])
        { Follows = PropKind.Engine }
    };

    /// <summary>Gets a course.</summary>
    /// <param name="id">Which one.</param>
    /// <returns>The course, or one that is over at once for a number no course has.</returns>
    public ShotCourse this[ShotId id] => shots.GetValueOrDefault(id, none);

    /// <summary>Every course.</summary>
    public IReadOnlyDictionary<ShotId, ShotCourse> All => shots;
}
