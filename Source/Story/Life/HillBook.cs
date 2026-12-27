namespace Markwardt.LingeringSky;

/// <summary>How the people up the lane, on Mill Lane and on Over Lane spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class HillBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Hob(), Marnie(), Fenner(), Merle(), Sunniva(), Thane()];

    // Looks at roofs from below for longer than he is on them.
    private Routine Hob()
        => Round(Townsfolk.Hob, 1.1f, TalkId.HobDay, TalkId.HobFair,
            [Home(12, 35), At(-50.4f, -43.6f, 14, FolkGesture.LookUp), Meet(Townsfolk.Hob, Townsfolk.Bess, -30.5f, -22.6f, 16, FolkGesture.Fold), At(-45.6f, -34, 12, FolkGesture.LookUp)],
            [At(-69, -31.4f, 16, FolkGesture.LookUp), At(-70.4f, -21, 12, FolkGesture.Fold), Home(12, 50), At(-48.8f, -54, 14, FolkGesture.LookUp)],
            [Home(12, 40), Meet(Townsfolk.Hob, Townsfolk.Sorrel, -69.6f, -25.6f, 20, FolkGesture.Fold), At(-55, -39.6f, 12, FolkGesture.LookUp), At(-41, -31, 14, FolkGesture.Fold, (-34, -26))],
            [Home(12, 70), At(-49.6f, -38.6f, 14, FolkGesture.Fold, (-40, -30)), At(-36.6f, -30.6f, 18, FolkGesture.LookUp)],
            [Meet(Townsfolk.Hob, Townsfolk.Bess, -30.4f, -27.4f, 24, FolkGesture.Fold), At(-37.6f, -21.4f, 20, FolkGesture.LookUp), At(-47, -34.4f, 16, FolkGesture.Fold, (-38, -28))]);

    // Whatever is written down, and wherever she put it.
    private Routine Marnie()
        => Round(Townsfolk.Marnie, 1.0f, TalkId.MarnieDay, TalkId.MarnieFair,
            [Home(13, 390), Front(13, 2.6f, 26, FolkGesture.Hold), Meet(Townsfolk.Marnie, Townsfolk.Fenner, -58.6f, -66, 18, FolkGesture.Fold), At(-46.2f, -33.6f, 16, FolkGesture.Hold, (-47.6f, -31.6f))],
            [Home(13, 440), At(-53.6f, -42, 14, FolkGesture.Hold), At(-50, -55.4f, 12, FolkGesture.LookUp)],
            [Home(13, 370), Front(13, -3.4f, 24, FolkGesture.Hold), At(-33.4f, -30.4f, 12, FolkGesture.Stand, (-32, -36), FolkGesture.Carry)],
            [Home(13, 330), Front(13, 2.6f, 22, FolkGesture.LookUp), At(-52.6f, -60.8f, 14, FolkGesture.Lantern, (-46, -40), FolkGesture.Lantern)],
            [At(-45.2f, -33.6f, 54, FolkGesture.Hold, (-47.6f, -31.6f)), At(-49.6f, -39, 43, FolkGesture.LookUp), At(-38.6f, -32.2f, 47, FolkGesture.Hold, (-34, -26))]);

    // A lion that was meant to be a dog, and every wall and step in town.
    private Routine Fenner()
        => Round(Townsfolk.Fenner, 1.05f, TalkId.FennerDay, TalkId.FennerFair,
            [Home(14, 270), Front(14, 1.8f, 38, FolkGesture.Mend, true), Meet(Townsfolk.Fenner, Townsfolk.Marnie, -58.6f, -66, 18, FolkGesture.Fold), At(-50.4f, -46.6f, 14, FolkGesture.Fold, (-57, -49))],
            [Front(14, 1.8f, 40, FolkGesture.Mend, true), Home(14, 340), At(-40.4f, -21.8f, 22, FolkGesture.Mend, (-40, -18))],
            [Home(14, 300), Meet(Townsfolk.Fenner, Townsfolk.Thane, -108.6f, -68, 20, FolkGesture.Fold), At(-96.6f, -62.6f, 30, FolkGesture.Mend, (-96.6f, -60))],
            [Home(14, 300), Front(14, -1.4f, 24, FolkGesture.Fold), At(-55.6f, -63, 14, FolkGesture.LookUp)],
            [At(1.6f, -3, 47, FolkGesture.Lean, (3, -10)), At(-17, -7, 43, FolkGesture.Fold, (-10, -4)), At(12.6f, 2, 40, FolkGesture.LookUp)]);

    // Beds of mint, and of what will taste of it.
    private Routine Merle()
        => Round(Townsfolk.Merle, 1.1f, TalkId.MerleDay, TalkId.MerleFair,
            [Home(38, 310), Front(38, -2.8f, 34, FolkGesture.Garden), Meet(Townsfolk.Merle, Townsfolk.Sunniva, -27.6f, -64.8f, 16, FolkGesture.Fold)],
            [Home(38, 370), At(-42.6f, -66, 30, FolkGesture.Garden, (-44, -67.6f)), At(-49, -50.4f, 12, FolkGesture.LookUp, null, FolkGesture.Carry)],
            [Home(38, 300), Meet(Townsfolk.Merle, Townsfolk.Orla, -58.4f, -39, 18, FolkGesture.Fold, FolkGesture.Carry), Front(38, 3, 30, FolkGesture.Garden)],
            [Home(38, 310), Front(38, -2.8f, 20, FolkGesture.Fold), At(-31, -61.4f, 12, FolkGesture.LookUp)],
            [At(-8.6f, -5, 47, FolkGesture.Hold), At(-16.2f, -6.4f, 43, FolkGesture.Fold, (-10, -4)), At(-1.4f, -3.2f, 40, FolkGesture.LookUp)]);

    // Lessons in the morning, or until somebody asks a good question.
    private Routine Sunniva()
        => Round(Townsfolk.Sunniva, 1.2f, TalkId.SunnivaDay, TalkId.SunnivaFair,
            [Meet(Townsfolk.Sunniva, Townsfolk.Linnet, -20.6f, -71.4f, 20, FolkGesture.Point), Front(39, -1.6f, 34, FolkGesture.Talk), Home(39, 260), Meet(Townsfolk.Sunniva, Townsfolk.Merle, -27.6f, -64.8f, 16, FolkGesture.Fold)],
            [Home(39, 410), Front(39, 1.6f, 24, FolkGesture.Fold), At(-33.4f, -59, 12, FolkGesture.LookUp)],
            [Home(39, 300), Meet(Townsfolk.Sunniva, Townsfolk.Ferris, -15.4f, -35.8f, 18, FolkGesture.Fold), At(-6.4f, -33.8f, 10, FolkGesture.Wave, (-4, -28))],
            [Home(39, 300), Front(39, -1.6f, 22, FolkGesture.LookUp), At(-25.4f, -66.6f, 14, FolkGesture.Fold)],
            [At(-2.6f, -0.8f, 43, FolkGesture.Point, (4, -1)), At(-15.6f, -5.6f, 43, FolkGesture.LookUp), At(10.4f, 8.4f, 40, FolkGesture.Fold, (12, 22))]);

    // The end of Over Lane, and nothing coming out of it.
    private Routine Thane()
        => Round(Townsfolk.Thane, 0.95f, TalkId.ThaneDay, TalkId.ThaneFair,
            [Home(40, 210), Front(40, -3.4f, 60, FolkGesture.Fold), At(-133.4f, -60.6f, 26, FolkGesture.Stand, (-160, -67)), At(-121, -67.6f, 30, FolkGesture.Mend, (-121, -64))],
            [Front(40, -3.4f, 50, FolkGesture.Stand), Home(40, 320), At(-94.6f, -64, 20, FolkGesture.LookUp)],
            [Home(40, 210), Meet(Townsfolk.Thane, Townsfolk.Fenner, -108.6f, -68, 20, FolkGesture.Fold), At(-141.6f, -60.8f, 30, FolkGesture.Stand, (-165, -67)), Front(40, -3.4f, 40, FolkGesture.Fold)],
            [Front(40, 3, 60, FolkGesture.Lantern), At(-131.4f, -62, 40, FolkGesture.Lantern, (-160, -66), FolkGesture.Lantern), Home(40, 190)],
            [At(-55.4f, 24.6f, 54, FolkGesture.Fold, (-70, 50)), At(-46.2f, 21.6f, 50, FolkGesture.LookUp), At(-33.8f, 22.4f, 47, FolkGesture.Fold, (-30, 40))]);
}
