namespace Markwardt.LingeringSky;

/// <summary>How the people of the Planks spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class PlanksBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Mabel(), Leopold(), Rafe(), Philippa(), Coralie(), Pim(), Agnes(), Barrow(), Tuck(), Lucan(), Pell(), Isaura(), Dunstan(), Cuthbert()];

    // Every loose board on the Planks.
    private Routine Mabel()
        => Round(Townsfolk.Mabel, 1.25f, TalkId.MabelDay, TalkId.MabelFair,
            [Home(41, 210), Walk(-60.6f, 46.4f, 26, FolkGesture.Mend), Meet(Townsfolk.Mabel, Townsfolk.Dunstan, Over(-8.6f, 42), 16, FolkGesture.Fold), Walk(-35, 41.9f, 24, FolkGesture.Mend)],
            [Home(41, 280), Walk(-39, 54.6f, 28, FolkGesture.Mend), Walk(-60.2f, 60.4f, 20, FolkGesture.Stand)],
            [Home(41, 250), Walk(-22.6f, 53.7f, 28, FolkGesture.Mend), Walk(-29, 59, 22, FolkGesture.Mend)],
            [Home(41, 260), Meet(Townsfolk.Mabel, Townsfolk.Lucan, Over(-53, 55.9f), 20, FolkGesture.Fold), Front(41, 1.8f, 20, FolkGesture.Lantern)],
            [At(-50.8f, 23.4f, 47, FolkGesture.Fold, (-50, 40)), At(-30.4f, 23.4f, 43, FolkGesture.Stand, (-30, 40)), At(-11.8f, 13.6f, 43, FolkGesture.LookUp)]);

    // All of it once more on foot, to be sure.
    private Routine Leopold()
        => Round(Townsfolk.Leopold, 1.25f, TalkId.LeopoldDay, TalkId.LeopoldFair,
            [Home(43, 300), Walk(-27.4f, 30, 16, FolkGesture.Hold), At(-48.8f, 23, 14, FolkGesture.Hold), At(-14.4f, 15.4f, 14, FolkGesture.Hold)],
            [Home(43, 280), At(-57.8f, -66.6f, 18, FolkGesture.Hold), At(-80.6f, -91, 30, FolkGesture.Hold, (-40, 0))],
            [Home(43, 280), Walk(61.4f, 3.4f, 18, FolkGesture.Hold, (80, 10)), At(91.6f, -18.6f, 20, FolkGesture.Hold)],
            [Home(43, 300), Front(43, -2, 20, FolkGesture.LookUp), Walk(-26.6f, 38.6f, 14, FolkGesture.Hold)],
            [At(-34.4f, 22.6f, 50, FolkGesture.Hold), At(-9.4f, 12, 43, FolkGesture.Hold), At(3.6f, 8.2f, 43, FolkGesture.Hold)]);

    // Thinks about a boat, on the quay, on Low Street and out on the Planks.
    private Routine Rafe()
        => Round(Townsfolk.Rafe, 1.25f, TalkId.RafeDay, TalkId.RafeFair,
            [Home(44, 40), At(31.6f, 12, 22, FolkGesture.Work, (32, 10.3f)), At(3.4f, 8.4f, 12, FolkGesture.Fold, (6, 20)), At(26.4f, 14, 14, FolkGesture.Fold, (30.6f, 14.8f))],
            [At(27.6f, 12.6f, 16, FolkGesture.LookUp), Meet(Townsfolk.Rafe, Townsfolk.Gil, 27.6f, 11.4f, 18, FolkGesture.Fold), Home(44, 55), At(-24.6f, 22.8f, 12, FolkGesture.Fold, (-20, 40))],
            [Home(44, 45), Meet(Townsfolk.Rafe, Townsfolk.Cuthbert, Over(-26.5f, 40.5f), 20, FolkGesture.Fold), Lean(-43, 71.7f, 24), At(-29, 24.2f, 10, FolkGesture.LookUp)],
            [Home(44, 65), At(-16, 15.6f, 16, FolkGesture.Fold, (-8, 30)), At(1, 8, 14, FolkGesture.Stand, (6, 24))],
            [At(12.2f, 2.6f, 18, FolkGesture.LookUp), At(20.6f, 10.4f, 22, FolkGesture.Fold, (26, 24)), At(-22.8f, -15.6f, 14, FolkGesture.Stand, (-32, -24))]);

    // Aired rooms, and a platform to look for guests on.
    private Routine Philippa()
        => Round(Townsfolk.Philippa, 1.1f, TalkId.PhilippaDay, TalkId.PhilippaFair,
            [Home(45, 310), Walk(-25.4f, 41.4f, 24, FolkGesture.Sweep), At(-30.4f, 22.8f, 14, FolkGesture.Stand, (-10, 10))],
            [At(Town.Along(8, -0.3f), 40, FolkGesture.Stand, (150, 2), FolkGesture.Stand), Seat(121.9f, -1.7f, 0.4f, 40), Home(45, 320)],
            [Meet(Townsfolk.Philippa, Townsfolk.Tobit, Town.Along(20, 0.1f), 18, FolkGesture.Fold), Home(45, 300), At(-27.6f, 22.8f, 12, FolkGesture.Wave, (-10, 12))],
            [Home(45, 300), Walk(-25.4f, 41.4f, 30, FolkGesture.Lantern), Walk(-26.4f, 42, 14, FolkGesture.Fold)],
            [At(12.6f, 6.4f, 47, FolkGesture.Stand, (6, -1)), At(41, 14.4f, 47, FolkGesture.Stand, (60, 6)), At(27.4f, 11, 40, FolkGesture.Wave, (20, 9))]);

    // What the water brought in the night.
    private Routine Coralie()
        => Round(Townsfolk.Coralie, 1.15f, TalkId.CoralieDay, TalkId.CoralieFair,
            [At(-78.2f, 27, 30, FolkGesture.Garden, (-79, 34)), Home(46, 310), At(-47.8f, 25, 24, FolkGesture.Garden, (-47, 34))],
            [Home(46, 340), Meet(Townsfolk.Coralie, Townsfolk.Agnes, Over(-50.4f, 42), 18, FolkGesture.Fold), Front(46, 1.6f, 36, FolkGesture.Work, true)],
            [At(-20.8f, 22.6f, 26, FolkGesture.Garden, (-19, 28)), Front(46, 1.6f, 36, FolkGesture.Work, true), Home(46, 300)],
            [Home(46, 300), Front(46, 1.6f, 20, FolkGesture.Hold), Walk(-28.2f, 61.6f, 16, FolkGesture.LookUp)],
            [At(-42.4f, 22.2f, 47, FolkGesture.Hold), At(-19.4f, 18.6f, 43, FolkGesture.LookUp), At(1.4f, 8.8f, 43, FolkGesture.Fold, (4, 22))]);

    // Wherever there might be ducks.
    private Routine Pim()
        => Round(Townsfolk.Pim, 1.7f, TalkId.PimDay, TalkId.PimFair,
            [Home(47, 30), At(-22.8f, -70.6f, 22, FolkGesture.Stand, (-19.4f, -68)), Walk(-26.5f, 40.5f, 18, FolkGesture.Stand, (-24, 46)), At(-20.6f, 19.6f, 16, FolkGesture.Stand, (-14, 32)), At(-4, 9.2f, 14, FolkGesture.Stand, (0, 24))],
            [Meet(Townsfolk.Pim, Townsfolk.Linnet, -45, 22.2f, 14, FolkGesture.Stand), Walk(-43, 43.5f, 18, FolkGesture.Stand, (-38, 50)), Home(47, 30), At(-61, 26.8f, 12, FolkGesture.LookUp)],
            [Home(47, 30), Walk(-48.5f, 72.5f, 18, FolkGesture.Stand, (-42, 60)), At(6.6f, 8.6f, 14, FolkGesture.Stand, (9, 24)), Walk(-58.5f, 40.5f, 8, FolkGesture.Wave)],
            [Home(47, 50), Meet(Townsfolk.Pim, Townsfolk.Linnet, -34, 22.8f, 16, FolkGesture.Stand), Walk(-27.5f, 25, 14, FolkGesture.Stand, (-30, 40))],
            [Meet(Townsfolk.Pim, Townsfolk.Linnet, -36.8f, -23, 12, FolkGesture.Stand), At(-34, -31.2f, 16, FolkGesture.Stand, (-35.2f, -29.4f)), At(-27, -24.4f, 9, FolkGesture.LookUp)]);

    // Knitting on the porch, and an eye on next door, where the ducks are.
    private Routine Agnes()
        => Round(Townsfolk.Agnes, 0.8f, TalkId.AgnesDay, TalkId.AgnesFair,
            [Front(47, 1.2f, 70, FolkGesture.Work), Home(47, 310), Walk(-46.6f, 42.4f, 18, FolkGesture.Stand, (-45, 46))],
            [Meet(Townsfolk.Agnes, Townsfolk.Coralie, Over(-50.4f, 42), 18, FolkGesture.Fold), Home(47, 340), Front(47, 1.2f, 60, FolkGesture.Work)],
            [Front(47, 1.2f, 60, FolkGesture.Work), Home(47, 320), Walk(-55, 41.1f, 20, FolkGesture.Stand, (-52, 46))],
            [Home(47, 330), Front(47, 1.2f, 22, FolkGesture.Fold), Walk(-50.4f, 42, 14, FolkGesture.LookUp)],
            [At(-41, 21.6f, 72, FolkGesture.Fold, (-38, 36)), At(-36.4f, 22.2f, 54, FolkGesture.Work), At(-31.8f, 23.6f, 61, FolkGesture.LookUp)]);

    // Out with the lanterns, home with the light.
    private Routine Barrow()
        => Round(Townsfolk.Barrow, 1.2f, TalkId.BarrowDay, TalkId.BarrowFair,
            [Beside(FixtureKind.FishRack, 26.8f, 6.9f, 0, 0.95f, 18, FolkGesture.Work, FolkGesture.Carry), Walk(-29.6f, 48.2f, 10, FolkGesture.LookUp), Home(48, 320)],
            [Home(48, 600)],
            [Home(48, 600)],
            [Meet(Townsfolk.Barrow, Townsfolk.Tuck, Over(-31.8f, 81.6f), 30, FolkGesture.Fold), Beside(FixtureKind.Creels, -47.4f, 71.3f, 0, 1, 26, FolkGesture.Work, FolkGesture.Lantern), Home(48, 90)],
            [Meet(Townsfolk.Barrow, Townsfolk.Tuck, 34.6f, 16.8f, 54, FolkGesture.Fold), At(41, 13.2f, 50, FolkGesture.Fold, (54, 20)), At(35.4f, 11, 43, FolkGesture.LookUp)]);

    // Behind Barrow, with the traps.
    private Routine Tuck()
        => Round(Townsfolk.Tuck, 1.1f, TalkId.TuckDay, TalkId.TuckFair,
            [Beside(FixtureKind.Creels, -59.7f, 40.7f, 1.2f, 0, 22, FolkGesture.Work), Walk(-48.4f, 42.6f, 10, FolkGesture.LookUp), Home(48, 340)],
            [Home(48, 600)],
            [Home(48, 600)],
            [Meet(Townsfolk.Tuck, Townsfolk.Barrow, Over(-31.8f, 81.6f), 30, FolkGesture.Fold), Beside(FixtureKind.Creels, -14.6f, 56.7f, 0, -1, 24, FolkGesture.Work, FolkGesture.Lantern), Home(48, 80)],
            [Meet(Townsfolk.Tuck, Townsfolk.Barrow, 34.6f, 16.8f, 54, FolkGesture.Fold), At(29.2f, 13.2f, 47, FolkGesture.Stand, (22, 9)), At(38.6f, 16, 43, FolkGesture.LookUp)]);

    // Tuning whatever is on the porch, and then the porch.
    private Routine Lucan()
        => Round(Townsfolk.Lucan, 1.1f, TalkId.LucanDay, TalkId.LucanFair,
            [Front(49, 1.6f, 44, FolkGesture.Fiddle), Walk(-22.6f, 53.7f, 18, FolkGesture.LookUp), Home(49, 280), Front(49, -1.6f, 30, FolkGesture.Work, true)],
            [Home(49, 320), Meet(Townsfolk.Lucan, Townsfolk.Pell, Over(-51.6f, 56.3f), 18, FolkGesture.Fold), Front(49, 1.6f, 34, FolkGesture.Fiddle)],
            [Home(49, 300), Front(49, -1.6f, 44, FolkGesture.Oil, true), Walk(-61.4f, 57.4f, 20, FolkGesture.LookUp)],
            [Meet(Townsfolk.Lucan, Townsfolk.Mabel, Over(-53, 55.9f), 20, FolkGesture.Fold), Home(49, 280), Front(49, 1.6f, 30, FolkGesture.Fiddle)],
            [At(-7.8f, 11.6f, 50, FolkGesture.LookUp), At(-24.8f, 22.4f, 43, FolkGesture.Fold), At(-0.6f, 8.4f, 43, FolkGesture.LookUp)]);

    // A chair on the porch and a question for whoever goes by.
    private Routine Pell()
        => Round(Townsfolk.Pell, 1.0f, TalkId.PellDay, TalkId.PellFair,
            [Front(50, 1.1f, 50, FolkGesture.Fold), Home(50, 300), Walk(-44.2f, 56.8f, 16, FolkGesture.Wave, (-34, 52))],
            [Meet(Townsfolk.Pell, Townsfolk.Lucan, Over(-51.6f, 56.3f), 18, FolkGesture.Fold), Front(50, 1.1f, 34, FolkGesture.Sweep), Home(50, 320)],
            [Home(50, 300), Front(50, 2.4f, 46, FolkGesture.Work), Walk(-34.6f, 53, 20, FolkGesture.LookUp)],
            [Home(50, 300), Front(50, 1.1f, 20, FolkGesture.Fold), Walk(-46.6f, 58.2f, 14, FolkGesture.LookUp)],
            [At(-6.4f, -4.4f, 47, FolkGesture.Fold, (-12, -4)), At(3.2f, -0.4f, 43, FolkGesture.LookUp), At(14.4f, 8.2f, 43, FolkGesture.Stand, (20, 8))]);

    // The same water from the same place, every day.
    private Routine Isaura()
        => Round(Townsfolk.Isaura, 1.0f, TalkId.IsauraDay, TalkId.IsauraFair,
            [Beside(FixtureKind.Easel, 72.4f, 3.4f, 0, 0.8f, 110, FolkGesture.Tar), Lean(68.6f, 5.2f, 40), At(Town.WalkMiddle, 16, FolkGesture.LookUp, (70, 30), FolkGesture.Stand)],
            [Beside(FixtureKind.Easel, 72.4f, 3.4f, 0, 0.8f, 120, FolkGesture.Tar), At(Town.WalkMiddle, 20, FolkGesture.Fold, (72.4f, 3.4f), FolkGesture.Stand), Lean(68.6f, 5.2f, 40)],
            [Beside(FixtureKind.Easel, 72.4f, 3.4f, 0, 0.8f, 130, FolkGesture.Tar), Lean(68.6f, 5.2f, 40), At(Town.WalkMiddle, 16, FolkGesture.LookUp, (70, 30), FolkGesture.Stand)],
            [Home(51, 300), Front(51, 1.4f, 22, FolkGesture.LookUp), Walk(-13.4f, 54.4f, 16, FolkGesture.Fold, (0, 70))],
            [At(26.4f, 13.8f, 50, FolkGesture.LookUp, (32, 30)), At(38.8f, 13.4f, 43, FolkGesture.LookUp), At(20.6f, 9.2f, 43, FolkGesture.Hold)]);

    // Stripes on the buoys, and one ring for everything.
    private Routine Dunstan()
        => Round(Townsfolk.Dunstan, 1.1f, TalkId.DunstanDay, TalkId.DunstanFair,
            [Meet(Townsfolk.Dunstan, Townsfolk.Mabel, Over(-8.6f, 42), 16, FolkGesture.Fold), Front(52, 1.4f, 32, FolkGesture.Tar, true), Home(52, 270)],
            [Home(52, 320), At(-10.6f, 13.4f, 20, FolkGesture.LookUp, (-10, 30)), Beside(FixtureKind.Floats, -11, 35.5f, 0, 0.9f, 30, FolkGesture.Work)],
            [Meet(Townsfolk.Dunstan, Townsfolk.Alwin, 36.4f, 13.4f, 18, FolkGesture.Fold), Home(52, 280), Front(52, 1.4f, 36, FolkGesture.Tar, true)],
            [Home(52, 280), Front(52, 1.4f, 24, FolkGesture.Lantern), Walk(-8.8f, 40.4f, 20, FolkGesture.Stand, (0, 60))],
            [At(27.2f, 17, 47, FolkGesture.Stand, (30, 34)), At(33.2f, 14.2f, 43, FolkGesture.Fold, (26, 12)), At(9.2f, 8.6f, 43, FolkGesture.LookUp)]);

    // From rail to rail.
    private Routine Cuthbert()
        => Round(Townsfolk.Cuthbert, 0.95f, TalkId.CuthbertDay, TalkId.CuthbertFair,
            [Home(53, 35), Lean(-60.8f, 58.6f, 36), Walk(-58.5f, 64.5f, 10, FolkGesture.Fold), Lean(-43, 71.7f, 30)],
            [Lean(-53.4f, 68.6f, 38), Walk(-37.5f, 71, 12, FolkGesture.LookUp), Home(53, 50), Lean(-60.8f, 58.6f, 26)],
            [Home(53, 40), Lean(-53.4f, 68.6f, 26), Meet(Townsfolk.Cuthbert, Townsfolk.Rafe, Over(-26.5f, 40.5f), 20, FolkGesture.Fold), Walk(-43, 43.5f, 10, FolkGesture.Stand)],
            [Home(53, 70), Lean(-43, 71.7f, 36), Walk(-58.5f, 64.5f, 12, FolkGesture.LookUp)],
            [At(-47, -30.4f, 30, FolkGesture.Fold, (-38, -27)), At(-22.8f, -17.4f, 26, FolkGesture.Fold, (-32, -25)), At(-2.6f, -3, 20, FolkGesture.LookUp)]);
}
