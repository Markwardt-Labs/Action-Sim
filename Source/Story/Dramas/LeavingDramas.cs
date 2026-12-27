namespace Markwardt.LingeringSky;

/// <summary>How the talks of leaving are played: at the lit engine, on the Long Walk, before the train and in it.</summary>
/// <param name="places">The places they are played in.</param>
internal sealed class LeavingDramas(PlaceBook places) : DramaScript(places)
{
    /// <inheritdoc />
    public override IEnumerable<Drama> All => [EngineCatches, MagpieFlees, Coats, Outside, PosyCars, PosySack, PosyTomorrow];

    private Vector3 Seat => Spot(SceneId.Train, "posy");

    private float AcrossYaw => -MathF.PI * 0.5f;

    private Drama EngineCatches => new(TalkId.EngineCatches, StoryBeat.Magpie, Town.Along(25.6f, -0.8f), Town.PlatformYaw)
    {
        Heroes = [new(-1.4f, -0.5f, 60), new(-2.2f, 0.4f, 75), new(-2.4f, -1.3f, 60)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 40), FolkGesture.Mend), new(Townsfolk.Orrin, new(2.8f, -0.8f, -60), FolkGesture.Hold)],
        Blocking =
        [
            Keep(0, 0.2f, Townsfolk.Posy, FolkGesture.Cheer), .. Together(0, 0.6f, FolkGesture.Cheer), Keep(0, 0.8f, Townsfolk.Orrin, FolkGesture.Heart),
            Keep(1, 0, Townsfolk.Posy, FolkGesture.Stand), Face(1, 0.2f, Townsfolk.Posy, Hero), Do(1, 0.6f, Townsfolk.Posy, FolkGesture.Hips), Turn(1, 2.6f, Townsfolk.Posy, -60), Do(1, 2.6f, Townsfolk.Posy, FolkGesture.LookUp),
            Do(2, 0, Townsfolk.Posy, FolkGesture.Startle), Turn(2, 0.2f, Hero, -70), Turn(2, 0.3f, Actor.Second, -70), Turn(2, 0.4f, Actor.Third, -70), Do(2, 0.7f, Hero, FolkGesture.LookUp), Do(2, 0.8f, Actor.Second, FolkGesture.LookUp), Do(2, 1.4f, Townsfolk.Posy, FolkGesture.Point)
        ],
        Takes =
        [
            Wide(0, 0, 4, (V(-1.8f, 1.5f, -2.3f), V(0.4f, 1.4f, 0.6f)), (V(-1.3f, 1.6f, -2.1f), V(0.6f, 1.5f, 0.8f)), 48),
            Close(1, 0, Townsfolk.Posy, -152, 1.8f, 0.12f),
            Wide(2, 0, 4, (V(-4.5f, 0.9f, -0.1f), V(-0.4f, 1.4f, -0.1f)), (V(-4.2f, 1, -0.1f), V(-0.4f, 1.5f, -0.1f)), 40)
        ],
        IsLedOn = true
    };

    private Drama MagpieFlees => new(TalkId.MagpieFlees, StoryBeat.Magpie, new Vector3(79.6f, 1.95f, -2.4f), -1.4f)
    {
        Heroes = [new(0, 0.7f, 0), new(-1.2f, 1.4f, 15), new(1.2f, 1.4f, -15)],
        Cast = [new(Townsfolk.Posy, new(0.6f, -5.2f, 0))],
        Blocking =
        [
            .. Together(0, 0.2f, FolkGesture.Startle), .. Together(0, 2.6f, FolkGesture.Heart),
            Do(1, 0, Hero, FolkGesture.LookUp), Do(1, 0.3f, Actor.Second, FolkGesture.Heart), Do(1, 0.4f, Actor.Third, FolkGesture.LookUp),
            Walk(2, 0, Townsfolk.Posy, 4, new Footmark(0.1f, -0.9f, 0)), Turn(2, 0.6f, Hero, 180), Turn(2, 0.8f, Actor.Second, 160), Turn(2, 0.9f, Actor.Third, 200), Do(2, 1.5f, Townsfolk.Posy, FolkGesture.Startle), Do(2, 1.8f, Hero, FolkGesture.Give), Do(2, 3.4f, Townsfolk.Posy, FolkGesture.Shake),
            Do(3, 0.1f, Townsfolk.Posy, FolkGesture.Beckon), Turn(3, 1.2f, Townsfolk.Posy, 180), Do(3, 1.4f, Townsfolk.Posy, FolkGesture.Point), Do(3, 1, Hero, FolkGesture.Nod)
        ],
        Takes =
        [
            Close(0, 0, Hero, 25, 2, -0.12f),
            Wide(1, 0, 6, (V(2.6f, 1, 3), V(0, 1.4f, 0.4f)), (V(1.6f, 3.4f, 4.6f), V(0, 1.2f, 0.4f))),
            Pair(2, 0, Townsfolk.Posy, Hero, 95, 3),
            Over(3, 0, Hero, Townsfolk.Posy, -1, 1.2f)
        ]
    };

    private Drama Coats => new(TalkId.Coats, StoryBeat.Departure, Town.Along(20, 0), Town.Look(Town.Along(20, 0), Town.Along(8, 0)))
    {
        Heroes = [new(0, 2.2f, 180), new(-1.1f, 2.7f, 165), new(1.1f, 2.7f, 195)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 0), FolkGesture.Hold) { Holds = PropKind.Parcel }, new(Townsfolk.Orrin, new(1, -3.4f, 0), FolkGesture.Sweep)],
        Blocking =
        [
            new(0, 1.8f, Townsfolk.Posy) { Gesture = FolkGesture.Give, Holds = PropKind.None, Sound = SoundKind.HandOver }, Keep(0, 1.8f, Townsfolk.Posy, FolkGesture.Stand), Do(0, 1.9f, Townsfolk.Posy, FolkGesture.Give), .. Together(0, 2.3f, FolkGesture.Give), Do(0, 4, Townsfolk.Posy, FolkGesture.Shrug),
            Do(1, 0.2f, Townsfolk.Posy, FolkGesture.Hips), Keep(1, 0.4f, Townsfolk.Orrin, FolkGesture.Wave), .. Together(1, 1.6f, FolkGesture.Shake), Turn(1, 2.4f, Townsfolk.Posy, 60)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(0.7f, 1.8f, 5.4f), V(0.1f, 1.1f, 0)), (V(0.6f, 1.7f, 4.6f), V(0.1f, 1.2f, 0))),
            Over(0, 3.2f, Hero, Townsfolk.Posy, 1, 1.1f),
            Close(1, 0, Townsfolk.Posy, -20, 1.8f, 0.12f),
            Close(1, 1.8f, Hero, 200, 1.8f, 0.1f)
        ]
    };

    private Drama Outside => new(TalkId.Outside, StoryBeat.Memories, Seat, AcrossYaw)
    {
        Heroes = [new(-1.6f, 1.2f, 70), new(-2.6f, 0.9f, 80), new(-2.7f, 1.9f, 85)],
        Cast = [new(Townsfolk.Posy, new(0.4f, 1.4f, 30), FolkGesture.LookUp), new(Townsfolk.Orrin, new(2.6f, 1.6f, -90), FolkGesture.Stand)],
        Blocking =
        [
            Do(0, 1, Hero, FolkGesture.LookUp), Turn(0, 2.4f, Townsfolk.Posy, -90), Do(0, 2.4f, Townsfolk.Posy, FolkGesture.Shrug),
            Turn(1, 0.1f, Townsfolk.Posy, 80), Do(1, 0.4f, Townsfolk.Orrin, FolkGesture.Think), Do(1, 2.4f, Townsfolk.Orrin, FolkGesture.Shrug), .. Together(1, 2.6f, FolkGesture.Think)
        ],
        Takes =
        [
            Wide(0, 0, 5, (V(2.5f, 1.6f, 0.5f), V(-1, 1.3f, 1.6f)), (V(2.1f, 1.6f, 0.5f), V(-1, 1.35f, 1.6f))),
            Close(1, 0, Townsfolk.Orrin, -75, 1.9f, 0.1f)
        ],
        IsLedOn = true
    };

    private Drama PosyCars => new(TalkId.PosyCars, StoryBeat.Memories, Seat, AcrossYaw)
    {
        Heroes = [new(-0.9f, 1.4f, 140), new(-2, 1, 110), new(-1.9f, 2, 125)],
        Cast = [new(Townsfolk.Posy, new(0, 0), FolkGesture.Sit)],
        Blocking =
        [
            Turn(0, 1.6f, Hero, -15), Do(0, 2.4f, Hero, FolkGesture.Give), Do(0, 4, Hero, FolkGesture.Startle),
            Turn(1, 0.2f, Hero, 140), Do(1, 1.8f, Hero, FolkGesture.Heart), Do(1, 2, Actor.Second, FolkGesture.Nod)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Posy, 30, 1.9f, 0.12f),
            Wide(0, 2.2f, 5, (V(0.8f, 1.7f, 0.9f), V(-0.8f, 1, 2.8f)), (V(0.6f, 1.6f, 1), V(-0.8f, 1, 2.8f))),
            Pair(1, 0, Townsfolk.Posy, Hero, 40, 2.4f)
        ]
    };

    private Drama PosySack => new(TalkId.PosySack, StoryBeat.Memories, Seat, AcrossYaw)
    {
        Heroes = [new(-1.4f, 1.6f, 120), new(-2.6f, 1, 95), new(-2.7f, 2, 110)],
        Cast = [new(Townsfolk.Posy, new(0.2f, 1, -60), FolkGesture.Stand)],
        Blocking =
        [
            Do(0, 0.4f, Townsfolk.Posy, FolkGesture.Hips), Do(0, 1.8f, Hero, FolkGesture.Nod),
            Turn(1, 0.1f, Townsfolk.Posy, -78), Do(1, 0.3f, Townsfolk.Posy, FolkGesture.Point), Do(1, 3, Townsfolk.Posy, FolkGesture.Startle), Do(1, 4.4f, Hero, FolkGesture.Nod)
        ],
        Takes =
        [
            Over(0, 0, Hero, Townsfolk.Posy, -1, 1),
            Pair(1, 0, Townsfolk.Posy, Hero, 175, 1.6f)
        ]
    };

    private Drama PosyTomorrow => new(TalkId.PosyTomorrow, StoryBeat.Memories, Seat, AcrossYaw)
    {
        Heroes = [new(-1.2f, 1.9f, 60), new(-2.1f, 1.7f, 65), new(-3, 1.8f, 70)],
        Cast = [new(Townsfolk.Posy, new(0, 1.8f, 0), FolkGesture.LookUp), new(Townsfolk.Orrin, new(3, 1.6f, -90), FolkGesture.Stand)],
        Blocking =
        [
            Do(0, 0.6f, Townsfolk.Posy, FolkGesture.Point), Turn(0, 0.4f, Hero, 20), Do(0, 2, Hero, FolkGesture.Nod),
            Turn(1, 0.1f, Townsfolk.Posy, 90), Turn(1, 0.6f, Hero, 80), Keep(1, 0, Townsfolk.Posy, FolkGesture.Stand),
            Do(2, 0.1f, Townsfolk.Orrin, FolkGesture.Think),
            Do(3, 0.6f, Townsfolk.Orrin, FolkGesture.Nod), Do(3, 1.8f, Townsfolk.Posy, FolkGesture.Heart), .. Together(3, 2, FolkGesture.Heart)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Posy, -60, 1.8f, 0.1f),
            Wide(1, 0, 4, (V(-3.6f, 1.6f, 0.6f), V(1.4f, 1.3f, 1.6f)), (V(-3.4f, 1.6f, 0.7f), V(1.4f, 1.3f, 1.6f))),
            Close(2, 0, Townsfolk.Orrin, -70, 1.7f, 0.1f),
            Wide(3, 0, 5, (V(1.6f, 1.5f, 0.6f), V(3.4f, 1.4f, 1.7f)), (V(-4.2f, 1.7f, 0.7f), V(2.6f, 1.3f, 1.7f)), 46)
        ]
    };
}
