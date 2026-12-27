namespace Markwardt.LingeringSky;

/// <summary>How the talks around the breach are played: at the fair, at the box, below the broken sky and before the two from outside.</summary>
/// <param name="places">The places they are played in.</param>
internal sealed class BreachDramas(PlaceBook places) : DramaScript(places)
{
    /// <inheritdoc />
    public override IEnumerable<Drama> All => [PosyFair, OrrinForgets, BoxLid, FairReturn, SkyBroken, PosyTools, OutsidersMeet, OutsidersLeave];

    private float HaltYaw => Town.Look(Town.Along(20, 0), Town.Along(8, 0));

    private Drama PosyFair => new(TalkId.PosyFair, StoryBeat.Fair, Town.On(-34.8f, -23.4f), 1.4f)
    {
        Heroes = [new(-0.3f, -1.7f, 5), new(-1.5f, -1.5f, 20), new(0.9f, -1.6f, -15)],
        Cast = [new(Townsfolk.Posy, new(0, 0, -10), FolkGesture.LookUp)],
        Blocking =
        [
            Face(0, 2.8f, Townsfolk.Posy, Hero), Do(0, 2.8f, Townsfolk.Posy, FolkGesture.Shrug), Do(0, 4, Hero, FolkGesture.Shake),
            Turn(1, 0.1f, Townsfolk.Posy, -10), Do(1, 0.3f, Townsfolk.Posy, FolkGesture.Point), .. Together(1, 0.8f, FolkGesture.LookUp), Do(1, 3, Townsfolk.Posy, FolkGesture.Heart),
            Face(2, 0.1f, Townsfolk.Posy, Hero), Do(2, 0.4f, Townsfolk.Posy, FolkGesture.Give), Do(2, 2.4f, Hero, FolkGesture.Nod), Do(2, 3.4f, Townsfolk.Posy, FolkGesture.Wave), .. Together(2, 4.2f, FolkGesture.Wave)
        ],
        Takes =
        [
            Wide(0, 0, 4, (V(-1.8f, 2.6f, -5.4f), V(0.4f, 1.8f, 1)), (V(-1.2f, 2, -4.2f), V(0.2f, 1.6f, 1))),
            Over(0, 2.9f, Hero, Townsfolk.Posy, 1, 1.1f),
            Wide(1, 0, 3, (V(0.3f, 0.9f, -2.1f), V(0.1f, 3, 4)), (V(0.3f, 0.9f, -1.9f), V(0.1f, 4, 4)), 54),
            Wide(1, 2.8f, 5, (V(0.9f, 0.9f, 2.4f), V(-0.2f, 1.6f, -0.8f)), (V(0.7f, 1, 2), V(-0.2f, 1.6f, -0.8f))),
            Pair(2, 0, Townsfolk.Posy, Hero, -85, 2.6f)
        ]
    };

    private Drama OrrinForgets => new(TalkId.OrrinForgets, StoryBeat.Fair, Town.WaitingRoom.Doorstep(1.5f, 1.4f), Town.WaitingRoom.FacingYaw)
    {
        Heroes = [new(-2, 0.3f, 90), new(-2.6f, -0.6f, 80), new(-2.7f, 1.1f, 100)],
        Cast = [new(Townsfolk.Orrin, new(0, 0, -20), FolkGesture.Sweep)],
        Blocking =
        [
            Turn(0, 0.8f, Townsfolk.Orrin, -90), Keep(0, 0.8f, Townsfolk.Orrin, FolkGesture.Stand), Do(0, 1, Townsfolk.Orrin, FolkGesture.Nod), Do(0, 3, Townsfolk.Orrin, FolkGesture.Point),
            Do(1, 0.1f, Townsfolk.Orrin, FolkGesture.Think), Turn(1, 1, Townsfolk.Orrin, -20),
            Turn(2, 0.2f, Townsfolk.Orrin, -90), Do(2, 0.3f, Townsfolk.Orrin, FolkGesture.Shrug), Do(2, 2.6f, Townsfolk.Orrin, FolkGesture.Think), Do(2, 3.4f, Hero, FolkGesture.Think),
            Turn(3, 0.1f, Townsfolk.Orrin, -130), Do(3, 0.2f, Townsfolk.Orrin, FolkGesture.Point), Do(3, 1.4f, Hero, FolkGesture.Nod), Keep(3, 2.2f, Townsfolk.Orrin, FolkGesture.Sweep)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(-4.6f, 1.9f, 1.8f), V(-0.4f, 1.2f, 0)), (V(-4, 1.7f, 1.6f), V(-0.4f, 1.3f, 0))),
            Close(1, 0, Townsfolk.Orrin, -45, 1.7f, 0.08f),
            Over(2, 0, Hero, Townsfolk.Orrin, 1, 1.1f),
            Close(2, 3.2f, Hero, 60, 1.7f, 0.1f),
            Pair(3, 0, Townsfolk.Orrin, Hero, 0, 2.1f)
        ]
    };

    private Drama BoxLid => new(TalkId.BoxLid, StoryBeat.Fair, Town.BoxFront, Town.WaitingRoom.Yaw)
    {
        Heroes = [new(0, 0.3f, 0), new(-1.2f, -0.6f, 20), new(1.2f, -0.6f, -20)],
        Cast = [],
        Blocking = [Do(0, 0.1f, Hero, FolkGesture.Give), Do(0, 1.7f, Hero, FolkGesture.Startle), Walk(0, 1.9f, Hero, 0.8f, new Footmark(0, -0.3f, 0)), Do(0, 2.8f, Hero, FolkGesture.Think)],
        Takes = [Wide(0, 0, 4, (V(-1.1f, 1.7f, 0.9f), V(0.1f, 1.4f, 0.6f)), (V(-1.2f, 1.65f, 0.95f), V(0, 1.45f, 0)), 46)]
    };

    private Drama FairReturn => new(TalkId.FairReturn, StoryBeat.Fair, Town.Crook, 1.4f)
    {
        Heroes = [new(0.1f, -0.7f, 0), new(1.2f, -0.9f, -15), new(-1, -0.9f, 15)],
        Cast = [new(Townsfolk.Posy, new(0, 1.2f, 180), FolkGesture.Wave)],
        Blocking =
        [
            Keep(0, 0.9f, Townsfolk.Posy, FolkGesture.Heart), .. Together(0, 0.4f, FolkGesture.Wave), Do(0, 2.8f, Hero, FolkGesture.Nod),
            Keep(1, 0, Townsfolk.Posy, FolkGesture.Startle), Turn(1, 0.7f, Townsfolk.Posy, -128), Do(1, 1.2f, Townsfolk.Posy, FolkGesture.Point), Turn(1, 1.2f, Hero, -128), Turn(1, 1.4f, Actor.Second, -128), Turn(1, 1.5f, Actor.Third, -128)
        ],
        Takes =
        [
            Over(0, 0, Hero, Townsfolk.Posy, 1, 1.4f),
            Close(1, 0, Townsfolk.Posy, 195, 1.6f, 0.1f),
            Wide(1, 1.5f, 4, (V(2.6f, 1.5f, 2.6f), V(-2.4f, 2, -2)), (V(2.3f, 1.4f, 2.3f), V(-2.4f, 2.3f, -2)), 48)
        ],
        IsLedOn = true
    };

    private Drama SkyBroken => new(TalkId.SkyBroken, StoryBeat.Breach, Town.Crook, 1.4f)
    {
        Heroes = [new(-0.9f, -0.8f, -5), new(0.9f, -0.8f, -15), new(0, -1.7f, -10)],
        Cast = [new(Townsfolk.Posy, new(0, 0.4f, -12), FolkGesture.LookUp)],
        Blocking =
        [
            Do(0, 0, Townsfolk.Posy, FolkGesture.Startle), .. Together(0, 0.2f, FolkGesture.LookUp), Do(0, 1.1f, Townsfolk.Posy, FolkGesture.Point),
            Do(1, 0.1f, Townsfolk.Posy, FolkGesture.Point), Do(1, 0.1f, Hero, FolkGesture.LookUp), Face(1, 3, Townsfolk.Posy, Hero), Do(1, 3, Townsfolk.Posy, FolkGesture.Think), Do(1, 4, Hero, FolkGesture.Shrug),
            Do(2, 0, Townsfolk.Posy, FolkGesture.Startle), Turn(2, 0, Townsfolk.Posy, 70), Do(2, 0.6f, Townsfolk.Posy, FolkGesture.Point), Turn(2, 0.4f, Hero, 70), .. Together(2, 0.6f, FolkGesture.Startle), Turn(2, 0.5f, Actor.Second, 70), Turn(2, 0.6f, Actor.Third, 70)
        ],
        Takes =
        [
            Wide(0, 0, 3, (V(-2.3f, 1.6f, -2.6f), V(-1.1f, 2.4f, 4)), (V(-2.3f, 1.6f, -2.3f), V(-1.1f, 2.7f, 4)), 50),
            Close(0, 2.4f, Townsfolk.Posy, 15, 1.7f, 0.12f),
            Wide(1, 0, 6, (V(1.4f, 0.9f, 3.2f), V(-0.1f, 1.5f, -0.4f)), (V(1.1f, 1.1f, 2.6f), V(-0.1f, 1.5f, -0.4f))),
            Close(2, 0, Townsfolk.Posy, 50, 1.6f, 0.1f)
        ],
        IsLedOn = true
    };

    private Drama PosyTools => new(TalkId.PosyTools, StoryBeat.Breach, Town.Crook, 1.4f)
    {
        Heroes = [new(0, -0.7f, 0), new(1.2f, -1, -15), new(-1.2f, -1, 15)],
        Cast = [new(Townsfolk.Posy, new(0.4f, 2.6f, 180), FolkGesture.Stand)],
        Blocking =
        [
            Walk(0, 0, Townsfolk.Posy, 3.4f, new Footmark(0.1f, 1.1f, 180)), Do(0, 0.8f, Townsfolk.Posy, FolkGesture.Startle), Do(0, 2.6f, Townsfolk.Posy, FolkGesture.Point), Do(0, 4, Townsfolk.Posy, FolkGesture.Think), Do(0, 4.4f, Hero, FolkGesture.Shrug),
            Do(1, 0.2f, Townsfolk.Posy, FolkGesture.Shake), .. Together(1, 1.8f, FolkGesture.Nod), Do(1, 2.4f, Townsfolk.Posy, FolkGesture.Beckon), Turn(1, 3, Townsfolk.Posy, 60)
        ],
        Takes =
        [
            Wide(0, 0, 3, (V(-2.8f, 1.2f, 1.6f), V(0, 1.2f, 0.4f)), (V(-2.4f, 1.3f, 1.2f), V(0, 1.3f, 0.3f))),
            Over(0, 2.4f, Hero, Townsfolk.Posy, 1, 1.1f),
            Close(1, 0, Townsfolk.Posy, 205, 1.7f, 0.1f),
            Pair(1, 2.2f, Townsfolk.Posy, Hero, 75, 2.5f)
        ],
        IsArmed = true
    };

    private Drama OutsidersMeet => new(TalkId.OutsidersMeet, StoryBeat.Defeat, Town.Along(20, 0), HaltYaw)
    {
        Heroes = [new(0, 10.4f, 180), new(-1.2f, 11.2f, 180), new(1.2f, 11.2f, 180)],
        Cast =
        [
            new(Townsfolk.Vell, new(-0.4f, 0, 180)), new(Townsfolk.Cas, new(0.9f, -2.2f, 0), FolkGesture.Hold) { Holds = PropKind.MusicBox }, new(Townsfolk.Outsider, new(-0.9f, -5, 0)),
            new(Townsfolk.Posy, new(1, 9, 180))
        ],
        Blocking =
        [
            Walk(0, 0, Hero, 3, new Footmark(0, 7, 180)), Walk(0, 0.1f, Actor.Second, 3, new Footmark(-1.3f, 7.8f, 180)), Walk(0, 0.2f, Actor.Third, 3, new Footmark(1.4f, 8.2f, 180)),
            Walk(0, 0, Townsfolk.Posy, 3.4f, new Footmark(0.9f, 6, 180)), Do(0, 0.9f, Townsfolk.Posy, FolkGesture.Point),
            Turn(1, 0.2f, Townsfolk.Vell, 0), Walk(1, 1.4f, Townsfolk.Vell, 0.9f, new Footmark(-0.4f, 1.2f, 0)), Do(1, 1.6f, Townsfolk.Posy, FolkGesture.Shake),
            Look(2, 0, Townsfolk.Cas, Townsfolk.Vell), Do(2, 0.6f, Hero, FolkGesture.Shake),
            Do(3, 0.4f, Townsfolk.Vell, FolkGesture.Nod), Do(3, 1.2f, Townsfolk.Posy, FolkGesture.Startle)
        ],
        Takes =
        [
            Wide(0, 0, 3, (V(1.7f, 1.5f, -3.8f), V(-0.2f, 1.2f, 6)), (V(1.5f, 1.4f, -2.8f), V(0, 1.2f, 6))),
            Close(0, 1.8f, Townsfolk.Posy, 168, 1.8f, -0.12f),
            Wide(1, 0, 5, (V(-1.5f, 0.8f, 3.6f), V(0, 1.4f, -0.8f)), (V(-1.3f, 0.9f, 3.9f), V(-0.1f, 1.4f, -0.6f)), 40),
            Close(2, 0, Townsfolk.Cas, -20, 1.8f, 0.12f),
            Over(3, 0, Townsfolk.Posy, Townsfolk.Vell, -1, 1.2f)
        ],
        IsArmed = true,
        IsLedOn = true
    };

    private Drama OutsidersLeave => new(TalkId.OutsidersLeave, StoryBeat.Defeat, Town.Along(20, 0), HaltYaw)
    {
        Heroes = [new(0, 7, 180), new(-1.2f, 7.7f, 180), new(-1.8f, 6.6f, 170)],
        Cast = [new(Townsfolk.Cas, new(0.2f, 2.6f, 0), FolkGesture.Hold) { Holds = PropKind.MusicBox }, new(Townsfolk.Vell, new(-0.7f, -1.4f, 180))],
        Blocking =
        [
            Keep(0, 0, Hero, FolkGesture.Crouch), Keep(0, 0, Actor.Second, FolkGesture.Crouch), Keep(0, 0, Actor.Third, FolkGesture.Crouch), Walk(0, 0.1f, Townsfolk.Cas, 1.1f, new Footmark(0.2f, 4.9f, 0)),
            Turn(1, 0, Townsfolk.Vell, 20), Do(1, 0.4f, Townsfolk.Vell, FolkGesture.Beckon), Walk(1, 0.9f, Townsfolk.Cas, 1.4f, new Footmark(0.3f, -0.6f, 180))
        ],
        Takes =
        [
            Wide(0, 0, 4, (V(1.5f, 0.6f, 8.8f), V(0, 1.1f, 3.4f)), (V(1.3f, 0.7f, 8.4f), V(0, 1.2f, 4))),
            Close(0, 2.2f, Townsfolk.Cas, 14, 1.8f, 0.1f),
            Wide(1, 0, 4, (V(-1.6f, 1.6f, 9.4f), V(0, 1, 2)), (V(-1.5f, 1.7f, 9.8f), V(0, 1, 2)), 38)
        ],
        IsArmed = true,
        IsLedOn = true
    };
}
