namespace Markwardt.LingeringSky;

/// <summary>How the talks of the first day are played: in the bakery, at the slip, in the chandlery, on the boards, at the box and in the hulk.</summary>
/// <param name="places">The places they are played in.</param>
internal sealed class FirstDayDramas(PlaceBook places) : DramaScript(places)
{
    /// <inheritdoc />
    public override IEnumerable<Drama> All => [DotMorning, DotDone, MaudParcels, ChandlerParcels, ChandlerDone, PosyReeds, PosyPegs, PosyPath, BoxWound, PosyShelf, PosyNight];

    private float BakeryYaw => Town.House(HouseUse.Bakery).FacingYaw;

    private float ChandleryYaw => Town.House(HouseUse.Chandlery).FacingYaw;

    private Footmark[] AtTheCounter => [new(0, 2.4f, 180), new(1, 2.7f, 200), new(1.9f, 2.3f, 220)];

    private Footmark[] InTheChandlery => [new(-1.9f, -2, 245), new(-1.8f, -3.1f, 285), new(-1.1f, -2.6f, 265)];

    private Footmark[] OnTheBoards => [new(0, 2, 180), new(-1.1f, 2.4f, 160), new(1.1f, 2.4f, 200)];

    private Drama DotMorning => new(TalkId.DotMorning, StoryBeat.BreadRound, Town.Bakery, BakeryYaw)
    {
        Heroes = AtTheCounter,
        Cast = [new(Townsfolk.Dot, new(1.6f, -0.8f, 180), FolkGesture.Work)],
        Blocking =
        [
            Walk(0, 0.5f, Townsfolk.Dot, 1.5f, new Footmark(0.2f, 0, 0)), new(0, 0.5f, Townsfolk.Dot) { Holds = PropKind.Basket }, .. Together(0, 2.6f, FolkGesture.Wave),
            Do(1, 0.4f, Townsfolk.Dot, FolkGesture.Point), Do(1, 3.2f, Hero, FolkGesture.Nod),
            Do(2, 0.8f, Townsfolk.Dot, FolkGesture.Hips), Do(2, 1.6f, Actor.Second, FolkGesture.Think),
            new(3, 0.3f, Townsfolk.Dot) { Gesture = FolkGesture.Give, Holds = PropKind.None, Sound = SoundKind.HandOver }, Do(3, 1.2f, Hero, FolkGesture.Give), Do(3, 2.4f, Townsfolk.Dot, FolkGesture.Wave)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(-3.6f, 2.1f, 3), V(0.4f, 1.1f, 0.2f)), (V(-2.6f, 1.7f, 2.9f), V(0.3f, 1.2f, 0.3f))),
            Over(1, 0, Hero, Townsfolk.Dot, 1, 1),
            Close(2, 0, Townsfolk.Dot, -28, 1.8f, -0.12f),
            Pair(3, 0, Townsfolk.Dot, Hero, 100, 2.4f)
        ]
    };

    private Drama DotDone => new(TalkId.DotDone, StoryBeat.BreadRound, Town.Bakery, BakeryYaw)
    {
        Heroes = AtTheCounter,
        Cast = [new(Townsfolk.Dot, new(0, 0, 0), FolkGesture.Hips)],
        Blocking =
        [
            Do(0, 0.3f, Townsfolk.Dot, FolkGesture.Cheer), Do(0, 1.4f, Hero, FolkGesture.Nod), new(0, 3, Townsfolk.Dot) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver },
            Do(1, 0.3f, Townsfolk.Dot, FolkGesture.Think), Do(1, 2.6f, Townsfolk.Dot, FolkGesture.Shrug), Do(1, 3.2f, Hero, FolkGesture.Give),
            Do(2, 0.6f, Townsfolk.Dot, FolkGesture.Point), .. Together(2, 2.4f, FolkGesture.Nod)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Dot, 26, 2, 0.12f),
            Close(0, 2.8f, Hero, 148, 1.7f, 0.1f),
            Pair(1, 0, Townsfolk.Dot, Hero, -95, 2.5f),
            Over(2, 0, Hero, Townsfolk.Dot, 1, 1)
        ]
    };

    private Drama MaudParcels => new(TalkId.MaudParcels, StoryBeat.Parcels, Town.Slip, 0.6f)
    {
        Heroes = [new(0, 2, 180), new(-1.1f, 2.4f, 160), new(1.1f, 2.4f, 200)],
        Cast = [new(Townsfolk.Maud, new(0.6f, -0.6f, 90), FolkGesture.Tar)],
        Blocking =
        [
            Turn(0, 0.6f, Townsfolk.Maud, 0), Keep(0, 0.6f, Townsfolk.Maud, FolkGesture.Hips), Do(0, 1.8f, Hero, FolkGesture.Shrug), Do(0, 3, Townsfolk.Maud, FolkGesture.Shrug),
            Walk(1, 0.2f, Townsfolk.Maud, 1.3f, new Footmark(1.3f, 1, 20)), Walk(1, 0.8f, Hero, 1.2f, new Footmark(0.2f, 1.8f, 20)), Do(1, 2.2f, Townsfolk.Maud, FolkGesture.Hold),
            Turn(2, 0.1f, Townsfolk.Maud, -60), Do(2, 0.4f, Townsfolk.Maud, FolkGesture.Point), Turn(2, 0.8f, Hero, -20), Look(2, 0.8f, Hero, Townsfolk.Maud), .. Together(2, 2.8f, FolkGesture.Nod)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(4.2f, 2.4f, 3.6f), V(0.2f, 1.1f, 0.4f)), (V(3, 1.8f, 3.4f), V(0.3f, 1.2f, 0.5f))),
            Close(0, 2.8f, Townsfolk.Maud, 18, 1.9f, 0.1f),
            Pair(1, 0, Townsfolk.Maud, Hero, 60, 3),
            Wide(2, 0, 6, (V(-2, 1.6f, -1.2f), V(1, 1.2f, 2.6f)), (V(-2.6f, 2.2f, -2), V(0.6f, 1.1f, 3.4f)))
        ]
    };

    private Drama ChandlerParcels => new(TalkId.ChandlerParcels, StoryBeat.Parcels, Town.Chandlery, ChandleryYaw)
    {
        Heroes = InTheChandlery,
        Cast = [new(Townsfolk.Chandler, new(-3.4f, -2.6f, 65), FolkGesture.Work) { Holds = PropKind.Parcel }],
        Blocking =
        [
            Do(0, 0.3f, Townsfolk.Chandler, FolkGesture.Cheer), Do(0, 2, Townsfolk.Chandler, FolkGesture.Work), Do(0, 2.4f, Hero, FolkGesture.Think),
            Do(1, 0.4f, Townsfolk.Chandler, FolkGesture.Work), Do(1, 2.8f, Townsfolk.Chandler, FolkGesture.Point), Do(1, 3.8f, Hero, FolkGesture.Nod),
            new(2, 0.2f, Townsfolk.Chandler) { Holds = PropKind.None, Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(2, 1, Hero, FolkGesture.Give), Do(2, 2.6f, Townsfolk.Chandler, FolkGesture.Nod)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Chandler, 40, 1.8f, 0.1f),
            Wide(1, 0, 6, (V(-1.8f, 1.9f, -5), V(-2.7f, 1.1f, -2.3f)), (V(-2, 1.7f, -4.6f), V(-2.7f, 1.2f, -2.3f)), 50),
            Close(2, 0, Townsfolk.Chandler, 128, 1.6f, -0.12f)
        ]
    };

    private Drama ChandlerDone => new(TalkId.ChandlerDone, StoryBeat.Parcels, Town.Chandlery, ChandleryYaw)
    {
        Heroes = InTheChandlery,
        Cast = [new(Townsfolk.Chandler, new(-3.4f, -2.6f, 65), FolkGesture.Hips)],
        Blocking =
        [
            Do(0, 0.2f, Townsfolk.Chandler, FolkGesture.Cheer), .. Together(0, 1.2f, FolkGesture.Cheer), new(0, 3, Townsfolk.Chandler) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(0, 3.4f, Hero, FolkGesture.Give),
            Do(1, 0.3f, Townsfolk.Chandler, FolkGesture.Think), Turn(1, 1, Townsfolk.Chandler, 110), Do(1, 2.8f, Hero, FolkGesture.Shrug)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Chandler, 40, 2, 0.12f),
            Wide(0, 2.8f, 5, (V(-1.8f, 1.9f, -5), V(-2.7f, 1.1f, -2.3f)), (V(-2, 1.7f, -4.6f), V(-2.7f, 1.2f, -2.3f)), 50),
            Close(1, 0, Townsfolk.Chandler, 132, 1.6f, -0.12f)
        ]
    };

    private Drama PosyReeds => new(TalkId.PosyReeds, StoryBeat.Reeds, Town.Boards, -1.2f)
    {
        Heroes = OnTheBoards,
        Cast = [new(Townsfolk.Posy, new(0, -1.6f, 0), FolkGesture.Wave)],
        Blocking =
        [
            Walk(0, 0.3f, Townsfolk.Posy, 2.2f, new Footmark(0, 0.2f, 0)), Keep(0, 0.4f, Townsfolk.Posy, FolkGesture.Stand), .. Together(0, 0.6f, FolkGesture.Wave), Do(0, 2, Townsfolk.Posy, FolkGesture.Beckon),
            Do(1, 0.3f, Townsfolk.Posy, FolkGesture.Shrug), Do(1, 1.2f, Hero, FolkGesture.Shake),
            new(2, 0.3f, Townsfolk.Posy) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(2, 0.8f, Hero, FolkGesture.Give), Turn(2, 2.4f, Townsfolk.Posy, 90), Do(2, 2.6f, Townsfolk.Posy, FolkGesture.Point)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(-3.4f, 1, 1.6f), V(0, 1.2f, 0)), (V(-2.6f, 1.4f, 2), V(0, 1.3f, 0.6f))),
            Close(1, 0, Townsfolk.Posy, 24, 1.7f, 0.12f),
            Pair(2, 0, Townsfolk.Posy, Hero, -75, 2.8f)
        ]
    };

    private Drama PosyPegs => new(TalkId.PosyPegs, StoryBeat.Reeds, Town.Boards, -1.2f)
    {
        Heroes = OnTheBoards,
        Cast = [new(Townsfolk.Posy, new(0, 0.2f, 180), FolkGesture.Stand) { Stays = true }],
        Blocking =
        [
            Do(0, 0.2f, Townsfolk.Posy, FolkGesture.Hips), Turn(0, 1.4f, Townsfolk.Posy, 0), Do(0, 2.6f, Townsfolk.Posy, FolkGesture.Shrug), Do(0, 3, Hero, FolkGesture.Nod),
            new(1, 0.2f, Townsfolk.Posy) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(1, 0.8f, Hero, FolkGesture.Give), Do(1, 3.2f, Townsfolk.Posy, FolkGesture.Cheer)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(1.8f, 0.8f, -2.6f), V(0, 1.2f, 0.6f)), (V(1.5f, 1.4f, -2), V(0, 1.3f, 0.8f))),
            Over(1, 0, Hero, Townsfolk.Posy, 1, 1.1f)
        ]
    };

    private Drama PosyPath => new(TalkId.PosyPath, StoryBeat.Reeds, Town.Boards, -1.2f)
    {
        Heroes = [new(0.5f, 0.4f, -90), new(0.7f, 1.5f, -100), new(0.7f, -0.8f, -80)],
        Cast = [new(Townsfolk.Posy, new(-0.7f, 0.4f, -90), FolkGesture.Hips) { Stays = true }],
        Blocking =
        [
            Do(0, 0.8f, Hero, FolkGesture.Nod),
            Turn(1, 0.2f, Townsfolk.Posy, 90), Do(1, 0.8f, Townsfolk.Posy, FolkGesture.Point), Do(1, 2.4f, Hero, FolkGesture.Nod),
            Walk(2, 0.2f, Townsfolk.Posy, 1.6f, new Footmark(-0.4f, -1.4f, 40)), Do(2, 1.6f, Townsfolk.Posy, FolkGesture.Beckon), Turn(2, 0.6f, Hero, 200), .. Together(2, 2.4f, FolkGesture.Wave)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(-3.4f, 1.2f, 2), V(0, 1.2f, 0.4f)), (V(-3, 1.3f, 1.6f), V(0, 1.2f, 0.4f))),
            Close(1, 0, Townsfolk.Posy, 108, 1.7f, 0.1f),
            Wide(2, 0, 6, (V(-1.6f, 1.6f, -3.4f), V(0, 1.2f, 0)), (V(-2, 2.2f, -4), V(0, 1.2f, 0)))
        ]
    };

    private Drama BoxWound => new(TalkId.BoxWound, StoryBeat.FirstDusk, Town.BoxFront, Town.WaitingRoom.Yaw)
    {
        Heroes = [new(0, 0, 0), new(-1.2f, -0.6f, 20), new(1.2f, -0.6f, -20)],
        Cast = [],
        Blocking = [Do(0, 0.2f, Hero, FolkGesture.Give), Do(0, 2.6f, Hero, FolkGesture.Startle), Walk(1, 0.3f, Hero, 0.7f, new Footmark(0, -0.7f, 0)), .. Together(1, 2.2f, FolkGesture.Heart)],
        Takes =
        [
            Wide(0, 0, 5, (V(0.9f, 1.7f, 0.8f), V(-0.1f, 1.4f, 0.2f)), (V(1, 1.7f, 0.9f), V(-0.1f, 1.45f, -0.1f)), 50),
            Wide(1, 0, 8, (V(1.6f, 1.9f, -1.8f), V(0, 1.4f, 0.8f)), (V(2.6f, 2.2f, -3.2f), V(0, 1.3f, 0.6f)))
        ]
    };

    private Drama PosyShelf => new(TalkId.PosyShelf, StoryBeat.Shelf, Town.Hulk.At(-0.9f, 1.5f, -6.38f), Town.Hulk.Yaw)
    {
        Heroes = [new(-1.1f, 2, 160), new(-2.1f, 2.4f, 150), new(-2.4f, 1.3f, 120)],
        Cast = [new(Townsfolk.Posy, new(0, 0), FolkGesture.Sit)],
        Blocking =
        [
            Do(0, 1, Hero, FolkGesture.Heart), Do(0, 3, Actor.Second, FolkGesture.Nod),
            Walk(1, 0.4f, Hero, 1, new Footmark(-1, 0.9f, 130)), Do(1, 3.2f, Actor.Second, FolkGesture.Think),
            Turn(2, 0.4f, Hero, 170), Do(2, 1.8f, Hero, FolkGesture.Shrug)
        ],
        Takes =
        [
            Wide(0, 0, 7, (V(1.7f, 1.7f, 4.4f), V(-0.4f, 0.9f, 0)), (V(1.2f, 1.5f, 3.2f), V(-0.3f, 0.9f, 0))),
            Close(1, 0, Townsfolk.Posy, 18, 1.9f, 0.12f),
            Wide(2, 0, 6, (V(1, 1.6f, 1.8f), V(-0.6f, 1, -1.4f)), (V(0.7f, 1.7f, 1), V(-0.5f, 1.3f, -2)))
        ]
    };

    private Drama PosyNight => new(TalkId.PosyNight, StoryBeat.Shelf, Town.Hulk.At(-0.9f, 1.5f, -6.38f), Town.Hulk.Yaw)
    {
        Heroes = [new(-1.1f, 0.9f, 130), new(-2.1f, 1.5f, 130), new(-2.3f, 0.5f, 100)],
        Cast = [new(Townsfolk.Posy, new(0, 0), FolkGesture.Sit)],
        Blocking = [Do(0, 2.4f, Hero, FolkGesture.Think), Do(1, 0.6f, Hero, FolkGesture.Nod)],
        Takes =
        [
            Close(0, 0, Townsfolk.Posy, 15, 1.8f, 0.1f),
            Pair(0, 3, Townsfolk.Posy, Hero, 25, 2.6f),
            Close(1, 0, Townsfolk.Posy, -25, 1.6f, -0.1f)
        ]
    };
}
