namespace Markwardt.LingeringSky;

/// <summary>How the talks of the second day are played: below the roofs, on the slip, at the bread stall, in the Crook and at the edge of the water.</summary>
/// <param name="places">The places they are played in.</param>
internal sealed class SecondDayDramas(PlaceBook places) : DramaScript(places)
{
    /// <inheritdoc />
    public override IEnumerable<Drama> All => [HaleLantern, LanternCaught, MaudTipping, TippingDone, DotSharing, PosyKnock, PosyReflections];

    private Drama HaleLantern => new(TalkId.HaleLantern, StoryBeat.Lantern, Town.On(-34, -16.4f), 2.6f)
    {
        Heroes = [new(-2.4f, 0.5f, 90), new(-2.8f, -0.6f, 80), new(-2.7f, 1.6f, 100)],
        Cast = [new(Townsfolk.Hale, new(-0.5f, 0, 90), FolkGesture.Point), new(Townsfolk.Posy, new(-3.6f, -1.6f, 80), FolkGesture.LookUp)],
        Blocking =
        [
            .. Together(0, 0.4f, FolkGesture.LookUp), Turn(0, 2.4f, Townsfolk.Hale, -80), Do(0, 2.4f, Townsfolk.Hale, FolkGesture.Beckon),
            Turn(1, 0.1f, Townsfolk.Hale, 90), Do(1, 0.1f, Townsfolk.Hale, FolkGesture.Point), Turn(1, 2.4f, Townsfolk.Hale, -58), Do(1, 2.4f, Townsfolk.Hale, FolkGesture.Think), Do(1, 5, Townsfolk.Hale, FolkGesture.Shrug),
            Turn(2, 0.1f, Townsfolk.Hale, -80), Do(2, 0.2f, Townsfolk.Hale, FolkGesture.Point), Do(2, 2.6f, Townsfolk.Hale, FolkGesture.Shrug), Do(2, 1.4f, Hero, FolkGesture.Nod), Do(2, 2.4f, Townsfolk.Posy, FolkGesture.Cheer)
        ],
        Takes =
        [
            Wide(0, 0, 3.2f, (V(-5, 1.2f, -2.4f), V(4.6f, 6.4f, 0.4f)), (V(-4.6f, 1.5f, -2.2f), V(-0.8f, 1.5f, 0.2f)), 48),
            Close(1, 0, Townsfolk.Hale, 14, 2, 0.12f),
            Pair(1, 4, Townsfolk.Hale, Hero, 5, 3),
            Over(2, 0, Hero, Townsfolk.Hale, 1, 1.2f)
        ]
    };

    private Drama LanternCaught => new(TalkId.LanternCaught, StoryBeat.Lantern, Town.On(-15.4f, 18.4f), 0)
    {
        Heroes = [new(0.8f, 0.8f, 180), new(1.9f, 1.1f, 195), new(-0.2f, 1.2f, 165)],
        Cast = [new(Townsfolk.Posy, new(1.2f, -4.6f, 0)) { Stays = true }],
        Blocking =
        [
            Walk(0, 0, Townsfolk.Posy, 4, new Footmark(0.7f, -0.9f, 0)), Do(0, 1.6f, Townsfolk.Posy, FolkGesture.Cheer), .. Together(0, 1.8f, FolkGesture.Cheer), Do(0, 4, Townsfolk.Posy, FolkGesture.Hips),
            Do(1, 0.2f, Townsfolk.Posy, FolkGesture.LookUp), Do(1, 0.8f, Hero, FolkGesture.LookUp), Do(1, 2.4f, Townsfolk.Posy, FolkGesture.Shrug), Turn(1, 3.6f, Townsfolk.Posy, -80), Do(1, 3.6f, Townsfolk.Posy, FolkGesture.Point)
        ],
        Takes =
        [
            Wide(0, 0, 3, (V(-1.6f, 1, 2.8f), V(0.9f, 1, -2)), (V(-1.4f, 1.4f, 2.4f), V(0.8f, 1.2f, -0.8f))),
            Close(0, 3, Townsfolk.Posy, -22, 1.8f, -0.12f),
            Pair(1, 0, Townsfolk.Posy, Hero, -85, 2.6f)
        ]
    };

    private Drama MaudTipping => new(TalkId.MaudTipping, StoryBeat.Tipping, Town.SlipEnd, -2.3f)
    {
        Heroes = [new(0.3f, 1.8f, 180), new(1.3f, 2.3f, 200), new(0, 2.9f, 175)],
        Cast = [new(Townsfolk.Maud, new(0, -0.3f, 0), FolkGesture.Hips), new(Townsfolk.Posy, new(1.1f, 0.6f, -50), FolkGesture.Stand)],
        Blocking =
        [
            Do(0, 0.4f, Townsfolk.Maud, FolkGesture.Point), Do(0, 2.2f, Townsfolk.Maud, FolkGesture.Shake), Do(0, 4, Townsfolk.Maud, FolkGesture.Hips), Do(0, 3.4f, Hero, FolkGesture.Nod),
            Do(1, 0.4f, Townsfolk.Posy, FolkGesture.Cheer), Do(1, 2.4f, Townsfolk.Posy, FolkGesture.Hips), Look(1, 0.3f, Hero, Townsfolk.Posy), Do(1, 1, Townsfolk.Maud, FolkGesture.Hold), Do(1, 3.6f, Townsfolk.Maud, FolkGesture.Give),
            Do(2, 0.1f, Townsfolk.Maud, FolkGesture.Cheer), Do(2, 0.4f, Townsfolk.Posy, FolkGesture.Beckon), .. Together(2, 0.7f, FolkGesture.Nod)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(-4.6f, 1.9f, 3.4f), V(0.3f, 1, 0.6f)), (V(-3.4f, 1.6f, 2.6f), V(0.4f, 1.1f, 0.6f))),
            Over(0, 3.4f, Hero, Townsfolk.Maud, -1, 1.2f),
            Close(1, 0, Townsfolk.Posy, -75, 1.9f, 0.12f),
            Close(1, 3.4f, Townsfolk.Maud, 20, 1.8f, -0.1f),
            Wide(2, 0, 4, (V(2.4f, 2.2f, 3.8f), V(-0.6f, 0.6f, -3)), (V(2.2f, 2, 3.4f), V(-0.6f, 0.7f, -3)))
        ]
    };

    private Drama TippingDone => new(TalkId.TippingDone, StoryBeat.Tipping, Town.SlipEnd, -2.3f)
    {
        Heroes = [new(0, 1.9f, 180), new(1, 2.6f, 195), new(0, 3.1f, 175)],
        Cast = [new(Townsfolk.Posy, new(0.2f, 0, 0), FolkGesture.Crouch), new(Townsfolk.Maud, new(1, 0.9f, -110), FolkGesture.Hips)],
        Blocking =
        [
            Keep(0, 1.2f, Townsfolk.Posy, FolkGesture.Stand), Do(0, 1.3f, Townsfolk.Posy, FolkGesture.Shrug), .. Together(0, 1.6f, FolkGesture.Cheer), Do(0, 3, Townsfolk.Posy, FolkGesture.Shake),
            Do(1, 0.3f, Townsfolk.Maud, FolkGesture.Nod), Do(1, 2.2f, Townsfolk.Maud, FolkGesture.Point), Do(1, 1.4f, Townsfolk.Posy, FolkGesture.Hips), Do(1, 3, Hero, FolkGesture.Nod)
        ],
        Takes =
        [
            Close(0, 0, Townsfolk.Posy, -25, 2.1f, -0.1f),
            Wide(1, 0, 6, (V(-3.4f, 1.5f, 3), V(0.7f, 1.1f, 0.8f)), (V(-3, 1.7f, 2.4f), V(0.7f, 1.1f, 0.8f)))
        ]
    };

    private Drama DotSharing => new(TalkId.DotSharing, StoryBeat.Sharing, Town.BreadStall.At(0, 0, -0.75f), Town.BreadStall.Yaw)
    {
        Heroes = [new(0.2f, 2.3f, 180), new(-1, 2.6f, 165), new(1.4f, 2.6f, 195)],
        Cast = [new(Townsfolk.Dot, new(0.4f, 0.1f, 0), FolkGesture.Work)],
        Blocking =
        [
            Do(0, 0.4f, Townsfolk.Dot, FolkGesture.Cheer), Do(0, 1, Hero, FolkGesture.Startle), Do(0, 3, Townsfolk.Dot, FolkGesture.Think),
            new(1, 0.2f, Townsfolk.Dot) { Gesture = FolkGesture.Give, Sound = SoundKind.HandOver }, Do(1, 0.8f, Hero, FolkGesture.Give), Do(1, 3, Townsfolk.Dot, FolkGesture.Shrug),
            Do(2, 0.2f, Townsfolk.Dot, FolkGesture.Hips), Do(2, 2.4f, Hero, FolkGesture.Shrug)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(-3.6f, 1.9f, 4.6f), V(0.2f, 1.1f, 0.8f)), (V(-2.8f, 1.6f, 3.8f), V(0.2f, 1.1f, 0.6f))),
            Over(1, 0, Hero, Townsfolk.Dot, 1, 1.1f),
            Close(2, 0, Townsfolk.Dot, -18, 1.9f, 0.1f),
            Close(2, 2, Hero, 150, 1.8f, -0.1f)
        ]
    };

    private Drama PosyKnock => new(TalkId.PosyKnock, StoryBeat.Sharing, Town.On(-36.6f, -24.2f), 2.6f)
    {
        Heroes = [new(-1.5f, 0.6f, 100), new(-1.3f, -0.9f, 70), new(-2.7f, -0.6f, 85)],
        Cast = [new(Townsfolk.Posy, new(0, 0, 59), FolkGesture.LookUp)],
        Blocking =
        [
            new(0, 0.2f, Townsfolk.Posy) { Gesture = FolkGesture.LookUp, Sound = SoundKind.SkyKnock }, .. Together(0, 0.4f, FolkGesture.Startle), Face(0, 1.6f, Townsfolk.Posy, Hero), Do(0, 1.6f, Townsfolk.Posy, FolkGesture.Heart),
            Turn(1, 0.1f, Townsfolk.Posy, 59), Do(1, 0.2f, Townsfolk.Posy, FolkGesture.Point), Do(1, 0.6f, Hero, FolkGesture.LookUp), Face(1, 3.2f, Townsfolk.Posy, Hero), Do(1, 3.2f, Townsfolk.Posy, FolkGesture.Stand),
            Do(2, 0.3f, Townsfolk.Posy, FolkGesture.Shake), Do(2, 1.2f, Hero, FolkGesture.LookUp)
        ],
        Takes =
        [
            Wide(0, 0, 2.5f, (V(1.7f, 1, 1.8f), V(-0.5f, 1.6f, 0.1f)), (V(1.4f, 1.1f, 1.5f), V(-0.4f, 1.5f, 0.1f))),
            Over(0, 1.8f, Hero, Townsfolk.Posy, -1, 1.1f),
            Wide(1, 0, 4, (V(-0.9f, 0.7f, -2.2f), V(1.4f, 3.4f, 1.4f)), (V(-0.8f, 0.8f, -2), V(1.4f, 3.7f, 1.4f)), 50),
            Pair(1, 3.2f, Townsfolk.Posy, Hero, -10, 2.8f),
            Close(2, 0, Townsfolk.Posy, -40, 1.7f, 0.12f)
        ]
    };

    private Drama PosyReflections => new(TalkId.PosyReflections, StoryBeat.Sharing, Town.On(31.4f, 17.6f), 0.6f)
    {
        Heroes = [new(2.3f, 0.7f, 45), new(3, -0.3f, 45), new(0.3f, 2.6f, 45)],
        Cast = [new(Townsfolk.Posy, new(1.3f, 1.7f, 45), FolkGesture.Lean)],
        Blocking =
        [
            Do(0, 1.4f, Hero, FolkGesture.Wave), Do(0, 1.9f, Actor.Second, FolkGesture.Wave), Do(0, 3.6f, Townsfolk.Posy, FolkGesture.Point),
            Keep(1, 0.1f, Townsfolk.Posy, FolkGesture.Stand), Do(1, 0.1f, Townsfolk.Posy, FolkGesture.Startle), .. Together(1, 0.5f, FolkGesture.Startle),
            Face(2, 0.3f, Townsfolk.Posy, Hero), Face(2, 0.7f, Hero, Townsfolk.Posy), Do(2, 2.6f, Townsfolk.Posy, FolkGesture.Give), Do(2, 4.8f, Hero, FolkGesture.Nod),
            Do(3, 0.2f, Townsfolk.Posy, FolkGesture.Shake)
        ],
        Takes =
        [
            Wide(0, 0, 6, (V(5, 0.9f, 4.4f), V(1.7f, 1, 1.2f)), (V(4.2f, 1, 3.8f), V(1.8f, 1.1f, 1.2f))),
            Wide(0, 3.4f, 4, (V(0.6f, 3, -0.8f), V(3, -0.6f, 2.6f)), (V(0.7f, 2.8f, -0.5f), V(3, -0.6f, 2.6f)), 50),
            Close(1, 0, Townsfolk.Posy, 25, 1.7f, 0.1f),
            Pair(2, 0, Townsfolk.Posy, Hero, 45, 2.7f),
            Close(3, 0, Townsfolk.Posy, 95, 1.7f, 0.1f)
        ]
    };
}
