namespace Markwardt.LingeringSky;

/// <summary>How the talks in the changed town are played: on the platform after waking, at the engine, and at the end of each errand.</summary>
/// <param name="places">The places they are played in.</param>
internal sealed class HollowDramas(PlaceBook places) : DramaScript(places)
{
    /// <inheritdoc />
    public override IEnumerable<Drama> All => [WakePlatform, PosyFirstBack, PosySecondBack, NameTrain, ChandlerFree, MaudFree, DotHolds, KeyFound, DotFree];

    private Vector3 AtTheEngine => Town.Along(25.6f, -0.8f);

    private Drama WakePlatform => new(TalkId.WakePlatform, StoryBeat.Halt, Town.Along(13, 0), Town.PlatformYaw)
    {
        Heroes = [new(0, -0.9f, 0), new(1.2f, -1.2f, -10), new(2.2f, -0.5f, -50)],
        Cast = [new(Townsfolk.Posy, new(0.1f, 0.4f, 180), FolkGesture.Crouch), new(Townsfolk.Orrin, new(4.4f, 0.5f, -80), FolkGesture.Sweep)],
        Blocking =
        [
            Do(0, 0, Hero, FolkGesture.Crouch), Do(0, 0, Actor.Second, FolkGesture.Crouch), Do(0, 0, Actor.Third, FolkGesture.Crouch), Keep(0, 1.8f, Townsfolk.Posy, FolkGesture.Stand), Do(0, 2, Townsfolk.Posy, FolkGesture.Give),
            Turn(1, 0.1f, Hero, -80), Turn(1, 0.3f, Actor.Second, -80), Turn(1, 0.5f, Actor.Third, -80), .. Together(1, 1.4f, FolkGesture.Heart), Turn(1, 0.6f, Townsfolk.Posy, -100),
            Turn(2, 0.2f, Hero, 60), Turn(2, 0.4f, Townsfolk.Posy, 85), Turn(2, 0.5f, Actor.Second, 60), Turn(2, 0.5f, Actor.Third, 80), Walk(2, 0.2f, Townsfolk.Orrin, 0.6f, new Footmark(3.6f, 0.6f, -80)),
            Turn(3, 0.1f, Townsfolk.Posy, 180), Turn(3, 0.1f, Hero, 0), Turn(3, 0.1f, Actor.Second, -10), Turn(3, 0.1f, Actor.Third, -50), Do(3, 0.8f, Townsfolk.Posy, FolkGesture.Shrug),
            Do(4, 0.2f, Townsfolk.Posy, FolkGesture.Point), Do(4, 0.8f, Hero, FolkGesture.LookUp), Do(4, 2.6f, Townsfolk.Posy, FolkGesture.Heart), .. Together(4, 4.4f, FolkGesture.Nod), Turn(4, 6, Townsfolk.Posy, 85), Do(4, 6.2f, Townsfolk.Posy, FolkGesture.Point), Turn(4, 6.8f, Hero, 80)
        ],
        Takes =
        [
            Wide(0, 0, 4, (V(-2.4f, 0.8f, 0.2f), V(0, 0.8f, -0.4f)), (V(-2.2f, 1.1f, 0.4f), V(0, 1.1f, -0.3f))),
            Wide(1, 0, 5, (V(4, 2, -0.2f), V(-6, 1.6f, 0)), (V(3.6f, 2.2f, -0.2f), V(-6, 2, 0)), 46),
            Close(2, 0, Townsfolk.Orrin, -70, 2.3f, 0.12f),
            Pair(3, 0, Townsfolk.Posy, Hero, -95, 2.4f),
            Close(4, 0, Townsfolk.Posy, 200, 1.8f, -0.1f),
            Over(4, 3.8f, Townsfolk.Posy, Hero, 1, 1),
            Wide(4, 6.1f, 5, (V(-2.6f, 1.7f, -1.4f), V(6, 1.8f, 1.6f)), (V(-2.2f, 1.7f, -1.3f), V(6, 2, 1.8f)), 40)
        ],
        IsLedOn = true
    };

    private Drama PosyFirstBack => new(TalkId.PosyFirstBack, StoryBeat.Halt, AtTheEngine, Town.PlatformYaw)
    {
        Heroes = [new(-4.6f, -0.6f, 90), new(-5.4f, -1.4f, 90), new(-5.6f, 0.2f, 90)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 0), FolkGesture.Mend)],
        Blocking =
        [
            Walk(0, 0, Hero, 2, new Footmark(-2, -0.5f, 80)), Walk(0, 0.1f, Actor.Second, 2, new Footmark(-2.6f, -1.7f, 60)), Walk(0, 0.2f, Actor.Third, 2, new Footmark(-3, 0.3f, 95)),
            Turn(0, 0.5f, Townsfolk.Posy, -100), Keep(0, 0.5f, Townsfolk.Posy, FolkGesture.Stand), Do(0, 0.7f, Townsfolk.Posy, FolkGesture.Cheer), Walk(0, 1.5f, Townsfolk.Posy, 1.8f, new Footmark(-0.6f, -0.3f, -100)), Do(0, 3, Hero, FolkGesture.Give), Do(0, 3.8f, Townsfolk.Posy, FolkGesture.Think),
            Turn(1, 0.2f, Townsfolk.Posy, 150), Do(1, 0.4f, Townsfolk.Posy, FolkGesture.Point), Turn(1, 2.6f, Townsfolk.Posy, -100), Do(1, 2.6f, Townsfolk.Posy, FolkGesture.Hips), .. Together(1, 3.6f, FolkGesture.Nod)
        ],
        Takes =
        [
            Wide(0, 0, 3, (V(2.2f, 1.7f, -1.9f), V(-1.6f, 1.2f, 0)), (V(1.8f, 1.6f, -1.7f), V(-1.4f, 1.2f, 0))),
            Over(0, 2.9f, Hero, Townsfolk.Posy, 1, 1.1f),
            Pair(1, 0, Townsfolk.Posy, Hero, 180, 2)
        ]
    };

    private Drama PosySecondBack => new(TalkId.PosySecondBack, StoryBeat.Halt, AtTheEngine, Town.PlatformYaw)
    {
        Heroes = [new(-1.9f, -0.5f, 80), new(-2.8f, -1.3f, 70), new(-2.9f, 0.3f, 95)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 70), FolkGesture.Mend)],
        Blocking =
        [
            Turn(0, 0.8f, Townsfolk.Posy, -100), Keep(0, 0.8f, Townsfolk.Posy, FolkGesture.Stand), Do(0, 1.6f, Townsfolk.Posy, FolkGesture.Think), Do(0, 3.8f, Townsfolk.Posy, FolkGesture.Shrug), Do(0, 4.2f, Hero, FolkGesture.Nod),
            Do(1, 0.2f, Townsfolk.Posy, FolkGesture.Hips), Do(1, 2, Townsfolk.Posy, FolkGesture.Shake)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(3.2f, 1.6f, -1.8f), V(-0.4f, 1.2f, 0)), (V(2.4f, 1.6f, -1.6f), V(-0.6f, 1.2f, 0))),
            Close(1, 0, Townsfolk.Posy, -70, 1.8f, 0.12f)
        ],
        IsLedOn = true
    };

    private Drama NameTrain => new(TalkId.NameTrain, StoryBeat.Halt, AtTheEngine, Town.PlatformYaw)
    {
        Heroes = [new(-1.9f, -0.5f, 80), new(-2.8f, -1.3f, 70), new(-2.9f, 0.3f, 95)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 20), FolkGesture.Hips)],
        Blocking = [Turn(0, 1.6f, Townsfolk.Posy, -100), Do(0, 1.8f, Hero, FolkGesture.Think), Do(0, 2.2f, Actor.Second, FolkGesture.Think)],
        Takes = [Pair(0, 0, Townsfolk.Posy, Hero, 175, 2.2f)]
    };

    private Drama ChandlerFree => new(TalkId.ChandlerFree, StoryBeat.FoldedPlanks, Spot(SceneId.FoldedPlanks, "shop") + new Vector3(2.4f, 0, -7.4f), 0)
    {
        Heroes = [new(0, 2.1f, 180), new(-1.2f, 2.5f, 165), new(1.2f, 2.5f, 195)],
        Cast = [new(Townsfolk.Chandler, new(0, 0, 0), FolkGesture.Work) { Holds = PropKind.Parcel }],
        Blocking =
        [
            new(0, 0.5f, Townsfolk.Chandler) { Gesture = FolkGesture.Cheer, Holds = PropKind.None }, .. Together(0, 1, FolkGesture.Cheer),
            Keep(1, 0, Townsfolk.Chandler, FolkGesture.Stand), Do(1, 0.1f, Townsfolk.Chandler, FolkGesture.Think), Do(1, 1.8f, Townsfolk.Chandler, FolkGesture.Shrug), Do(1, 2.2f, Hero, FolkGesture.Heart),
            new(2, 0.2f, Townsfolk.Chandler) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(2, 0.9f, Hero, FolkGesture.Give), Do(2, 3.8f, Townsfolk.Chandler, FolkGesture.Shrug), Do(2, 5, Hero, FolkGesture.Nod)
        ],
        Takes =
        [
            Wide(0, 0, 4, (V(-3.2f, 1.2f, 3), V(0, 1.2f, 0.6f)), (V(-2.7f, 1.4f, 2.6f), V(0, 1.2f, 0.5f))),
            Close(1, 0, Townsfolk.Chandler, 22, 1.8f, 0.12f),
            Over(2, 0, Hero, Townsfolk.Chandler, -1, 1.1f),
            Pair(2, 3.6f, Townsfolk.Chandler, Hero, 90, 2.8f)
        ]
    };

    private Drama MaudFree => new(TalkId.MaudFree, StoryBeat.DryMere, Spot(SceneId.DryMere, "lair") + new Vector3(4, 0, -5), 0.4f)
    {
        Heroes = [new(0.2f, 2.1f, 180), new(-1.1f, 2.5f, 160), new(1.4f, 2.6f, 200)],
        Cast = [new(Townsfolk.Maud, new(0, 0, 0), FolkGesture.Hips)],
        Blocking =
        [
            Do(0, 0.6f, Hero, FolkGesture.Give), Do(0, 1.4f, Townsfolk.Maud, FolkGesture.Nod),
            Turn(1, 0.2f, Townsfolk.Maud, -70), Do(1, 0.3f, Townsfolk.Maud, FolkGesture.Think), Do(1, 2.6f, Townsfolk.Maud, FolkGesture.Point), Turn(1, 4.4f, Townsfolk.Maud, 0), Do(1, 4.4f, Townsfolk.Maud, FolkGesture.Shrug), .. Together(1, 4.8f, FolkGesture.Nod)
        ],
        Takes =
        [
            Pair(0, 0, Townsfolk.Maud, Hero, 85, 3.2f),
            Close(1, 0, Townsfolk.Maud, -40, 1.9f, 0.12f),
            Wide(1, 4, 5, (V(1.6f, 1.7f, 4.6f), V(-0.4f, 1.1f, 0)), (V(2, 2.2f, 5.6f), V(-0.4f, 1.1f, 0)))
        ]
    };

    private Drama DotHolds => new(TalkId.DotHolds, StoryBeat.LongRise, Spot(SceneId.LongRise, "dot"), 0.1f)
    {
        Heroes = [new(0, 2.4f, 180), new(-1, 2.8f, 165), new(0.9f, 3.3f, 195)],
        Cast = [new(Townsfolk.Dot, new(0.3f, -2.2f, 0), FolkGesture.Carry) { Holds = PropKind.Basket, Stays = true }],
        Blocking =
        [
            Walk(0, 0, Townsfolk.Dot, 1.1f, new Footmark(0, 0.3f, 0)), .. Together(0, 1.4f, FolkGesture.Wave),
            new(1, 1.6f, Townsfolk.Dot) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(1, 2.2f, Hero, FolkGesture.Give), Do(1, 4.6f, Hero, FolkGesture.Heart),
            Turn(2, 0.3f, Townsfolk.Dot, 150), Turn(2, 3.4f, Townsfolk.Dot, 0), .. Together(2, 0.9f, FolkGesture.LookUp), Do(2, 4.2f, Hero, FolkGesture.Nod)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(2.4f, 1.2f, 2.8f), V(0, 1.3f, -0.6f)), (V(2.1f, 1.3f, 2.2f), V(0, 1.2f, 0.4f))),
            Close(1, 0, Townsfolk.Dot, 22, 1.8f, 0.12f),
            Pair(1, 3.4f, Townsfolk.Dot, Hero, -85, 2.6f),
            Wide(2, 0, 4, (V(1.2f, 0.7f, 4.2f), V(-0.4f, 3, -6)), (V(1.1f, 0.8f, 4), V(-0.4f, 3.4f, -6)), 50),
            Close(2, 3.4f, Townsfolk.Dot, -18, 1.7f, -0.12f)
        ]
    };

    private Drama KeyFound => new(TalkId.KeyFound, StoryBeat.LongRise, Spot(SceneId.LongRise, "key"), 0)
    {
        Heroes = [new(0, 1, 180, -1.1f), new(-1.3f, 1.2f, 150, -1.1f), new(1.3f, 1.2f, 210, -1.1f)],
        Cast = [],
        Blocking = [.. Together(0, 0.3f, FolkGesture.Think), Do(0, 3.6f, Actor.Second, FolkGesture.Shrug), Do(1, 0.2f, Hero, FolkGesture.Give), Do(1, 2, Hero, FolkGesture.Startle)],
        Takes =
        [
            Wide(0, 0, 7, (V(1.8f, 1.5f, -0.2f), V(0, -0.1f, 0.6f)), (V(1.6f, 0.9f, 0), V(0, 0.2f, 0.8f)), 50),
            Close(1, 0, Hero, 130, 1.5f, 0.12f)
        ]
    };

    private Drama DotFree => new(TalkId.DotFree, StoryBeat.LongRise, Spot(SceneId.LongRise, "mill") + new Vector3(3, 0, 5), 0)
    {
        Heroes = [new(-0.2f, -1.7f, 0), new(-1.4f, -2, 15), new(1.1f, -2, -15)],
        Cast = [new(Townsfolk.Dot, new(0, 2.4f, 180), FolkGesture.Carry) { Holds = PropKind.Basket }],
        Blocking =
        [
            Walk(0, 0, Townsfolk.Dot, 1.1f, new Footmark(0, 0.2f, 180)), .. Together(0, 1, FolkGesture.Wave),
            new(1, 0.3f, Townsfolk.Dot) { Gesture = FolkGesture.Give, Holds = PropKind.None, Sound = SoundKind.HandOver }, Do(1, 0.9f, Hero, FolkGesture.Give), Keep(1, 2.4f, Townsfolk.Dot, FolkGesture.Heart), Do(1, 3, Hero, FolkGesture.Heart)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(-2.6f, 1.1f, -1.4f), V(0.2f, 1.3f, 1.6f)), (V(-2.2f, 1.3f, -1.8f), V(0.1f, 1.3f, 0.6f))),
            Close(0, 2.8f, Townsfolk.Dot, 160, 1.9f, -0.1f),
            Pair(1, 0, Townsfolk.Dot, Hero, 90, 2.7f)
        ]
    };
}
