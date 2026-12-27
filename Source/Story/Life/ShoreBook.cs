namespace Markwardt.LingeringSky;

/// <summary>How the people of the Stair, Low Street and the edge of the reeds spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class ShoreBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Linnet(), Tobit(), Corwin(), Hester(), Osgood(), Isolde(), Basil(), Edda(), Bettany()];

    // Everywhere, and not running.
    private Routine Linnet()
        => Round(Townsfolk.Linnet, 2.1f, TalkId.LinnetDay, TalkId.LinnetFair,
            [Home(16, 30), At(-41, 21.6f, 8, FolkGesture.Wave, (-40, 32)), At(-37.4f, -24, 9, FolkGesture.Stand, (-34.5f, -26.5f)), Meet(Townsfolk.Linnet, Townsfolk.Sunniva, -20.6f, -71.4f, 20, FolkGesture.Stand), At(-24.4f, -20.6f, 7, FolkGesture.LookUp), At(5, 7.6f, 10, FolkGesture.Lean, (6, 20))],
            [Meet(Townsfolk.Linnet, Townsfolk.Pim, -45, 22.2f, 14, FolkGesture.Stand), Walk(-63, 53, 8, FolkGesture.Wave), Walk(-37.5f, 71, 9, FolkGesture.LookUp), Home(16, 30)],
            [Home(16, 25), At(-75, 25.8f, 10, FolkGesture.Stand, (-76, 40)), At(-86.8f, 10, 7, FolkGesture.LookUp), At(-70.6f, -19.6f, 7, FolkGesture.Wave), At(-30.4f, -27.4f, 9, FolkGesture.Stand, (-34.5f, -26.5f))],
            [Meet(Townsfolk.Linnet, Townsfolk.Pim, -34, 22.8f, 16, FolkGesture.Stand), At(-12, 13, 9, FolkGesture.LookUp), Home(16, 50)],
            [Meet(Townsfolk.Linnet, Townsfolk.Pim, -36.8f, -23, 12, FolkGesture.Stand), At(-28.8f, -28.2f, 7, FolkGesture.Stand, (-29, -30.4f)), At(-45.4f, -29.4f, 8, FolkGesture.LookUp), At(-24.2f, -23, 8, FolkGesture.Wave, (-36, -28))]);

    // From clock to clock, the longest round in town.
    private Routine Tobit()
        => Round(Townsfolk.Tobit, 0.9f, TalkId.TobitDay, TalkId.TobitFair,
            [Home(16, 350), Front(16, -2.4f, 22, FolkGesture.LookUp, true), At(-33.8f, -30, 20, FolkGesture.LookUp, (-32, -36))],
            [Home(16, 440), Front(16, 1.6f, 22, FolkGesture.Hold), At(-55, 23.8f, 14, FolkGesture.LookUp)],
            [Home(16, 280), Meet(Townsfolk.Tobit, Townsfolk.Philippa, Town.Along(20, 0.1f), 18, FolkGesture.Hold), Beside(FixtureKind.Clock, 116, -3.1f, 0, 0.8f, 24, FolkGesture.Oil), Seat(68.3f, -3.1f, -0.45f, 26)],
            [Home(16, 300), Front(16, -2.4f, 18, FolkGesture.LookUp, true), At(-49.6f, 22, 14, FolkGesture.Lantern, (-40, 30), FolkGesture.Lantern)],
            [At(-19.4f, -11.2f, 50, FolkGesture.Hold), At(-9.6f, -4.4f, 43, FolkGesture.LookUp), At(-23.6f, -18.6f, 43, FolkGesture.Hold, (-32, -26))]);

    // The flag, the weather, and the water where the boats came in.
    private Routine Corwin()
        => Round(Townsfolk.Corwin, 1.0f, TalkId.CorwinDay, TalkId.CorwinFair,
            [Front(17, -2.6f, 20, FolkGesture.LookUp), Home(17, 300), At(-66.4f, 28.6f, 26, FolkGesture.Stand, (-66, 50)), Meet(Townsfolk.Corwin, Townsfolk.Basil, -89, 23.8f, 18, FolkGesture.Fold)],
            [Home(17, 340), Lean(-57, 36, 30), At(-71, 27, 20, FolkGesture.Stand, (-72.5f, 28.9f))],
            [Home(17, 280), At(41.4f, 13.8f, 28, FolkGesture.LookUp, (52, 26)), At(28.4f, 13, 18, FolkGesture.Stand, (34, 30))],
            [Home(17, 280), Front(17, -2.6f, 22, FolkGesture.LookUp), At(-69.4f, 27.4f, 30, FolkGesture.Fold, (-70, 50))],
            [At(34.6f, 17, 54, FolkGesture.Stand, (44, 34)), At(39.4f, 15, 47, FolkGesture.LookUp), At(28, 12.2f, 40, FolkGesture.Fold, (22, 10))]);

    // Eggs to the bakery, and the right money in the box.
    private Routine Hester()
        => Round(Townsfolk.Hester, 1.15f, TalkId.HesterDay, TalkId.HesterFair,
            [Front(18, 3.6f, 24, FolkGesture.Garden), Meet(Townsfolk.Hester, Townsfolk.Perrin, -21.4f, -14.6f, 16, FolkGesture.Fold, FolkGesture.Carry), Home(18, 270)],
            [Home(18, 390), Meet(Townsfolk.Hester, Townsfolk.Osgood, -92.8f, 24.2f, 20, FolkGesture.Fold), At(-86.4f, 12.6f, 14, FolkGesture.LookUp)],
            [Home(18, 320), Meet(Townsfolk.Hester, Townsfolk.Isolde, -104.6f, 27.2f, 18, FolkGesture.Fold), Front(18, 3.6f, 26, FolkGesture.Garden)],
            [Home(18, 310), Front(18, 3.6f, 20, FolkGesture.Stand), At(-90.2f, 24.6f, 12, FolkGesture.LookUp)],
            [Meet(Townsfolk.Hester, Townsfolk.Osgood, -20.2f, -12.6f, 43, FolkGesture.Fold), At(-24.8f, -28, 47, FolkGesture.LookUp), At(-31.8f, -32, 40, FolkGesture.Stand, (-29, -30.4f), FolkGesture.Carry)]);

    // Hens on one side of the house and the broom on the other.
    private Routine Osgood()
        => Round(Townsfolk.Osgood, 1.05f, TalkId.OsgoodDay, TalkId.OsgoodFair,
            [Front(18, -3, 28, FolkGesture.Sweep), Home(18, 350), At(-98.4f, 26.6f, 12, FolkGesture.LookUp)],
            [Meet(Townsfolk.Osgood, Townsfolk.Hester, -92.8f, 24.2f, 20, FolkGesture.Fold), Home(18, 390), Front(18, 3.6f, 30, FolkGesture.Garden)],
            [Home(18, 340), At(-87.2f, 2.2f, 10, FolkGesture.Stand, (-81, -5), FolkGesture.Carry), Bed(-99, 10.5f, 30)],
            [Home(18, 300), Front(18, -3, 20, FolkGesture.Fold), At(-103.4f, 27.6f, 12, FolkGesture.Lantern, (-100, 45), FolkGesture.Lantern)],
            [Meet(Townsfolk.Osgood, Townsfolk.Hester, -20.2f, -12.6f, 43, FolkGesture.Fold), At(17, 9.2f, 47, FolkGesture.Fold, (22, 6)), At(12.6f, 7.8f, 40, FolkGesture.LookUp)]);

    // Fish she cannot stand and a fire she can.
    private Routine Isolde()
        => Round(Townsfolk.Isolde, 1.15f, TalkId.IsoldeDay, TalkId.IsoldeFair,
            [Home(19, 260), Beside(FixtureKind.FishRack, -93.6f, 29.8f, 0, -0.95f, 28, FolkGesture.Work), Front(19, 2, 26, FolkGesture.Work, true)],
            [Home(19, 340), Front(19, 2, 34, FolkGesture.Work, true), At(-116.4f, 23.6f, 14, FolkGesture.LookUp)],
            [Home(19, 300), Meet(Townsfolk.Isolde, Townsfolk.Hester, -104.6f, 27.2f, 18, FolkGesture.Fold), Front(19, 2, 34, FolkGesture.Fold)],
            [Front(19, 2, 40, FolkGesture.Fold), Home(19, 260), At(-107.4f, 27, 14, FolkGesture.LookUp)],
            [At(25.2f, 9.6f, 50, FolkGesture.Fold, (26.8f, 6.9f)), At(16.4f, 8.6f, 43, FolkGesture.Stand, (18, 20)), At(33.4f, 13.2f, 43, FolkGesture.LookUp)]);

    // Wherever the heron has just gone from.
    private Routine Basil()
        => Round(Townsfolk.Basil, 0.9f, TalkId.BasilDay, TalkId.BasilFair,
            [Home(20, 230), At(-157.4f, 12.8f, 50, FolkGesture.LookUp, (-160, 40)), At(-169.2f, 20.6f, 40, FolkGesture.Hold), Meet(Townsfolk.Basil, Townsfolk.Corwin, -89, 23.8f, 18, FolkGesture.Fold)],
            [Home(20, 320), At(-139, 13, 40, FolkGesture.LookUp, (-136, 40)), At(-128.4f, 17.6f, 24, FolkGesture.Hold)],
            [Home(20, 280), At(-163.2f, 16.2f, 46, FolkGesture.LookUp, (-170, 50)), At(-151.4f, 12, 26, FolkGesture.Hold)],
            [Home(20, 260), At(-153, 12.2f, 40, FolkGesture.LookUp, (-150, 50)), Front(20, 3, 24, FolkGesture.Hold)],
            [At(-58.4f, 25.8f, 54, FolkGesture.LookUp), At(-44.8f, 21.8f, 50, FolkGesture.Hold), At(-28.6f, 23.6f, 47, FolkGesture.LookUp)]);

    // Cloth to be fetched, and hems to be looked at. There is always enough to do outside on a day without a door.
    private Routine Edda()
        => Round(Townsfolk.Edda, 1.1f, TalkId.EddaDay, TalkId.EddaFair,
            [Home(21, 380), Front(21, -2.4f, 26, FolkGesture.Work), At(2.6f, -44, 14, FolkGesture.Stand, (5.5f, -44.7f), FolkGesture.Carry), At(-41.4f, -3.4f, 16, FolkGesture.Hold, (-40, -9))],
            [Home(21, 320), Meet(Townsfolk.Edda, Townsfolk.Bettany, -44.8f, 1.2f, 18, FolkGesture.Fold), Front(21, -2.4f, 28, FolkGesture.Work), At(-40.2f, -13.6f, 12, FolkGesture.LookUp)],
            [Home(21, 300), Meet(Townsfolk.Edda, Townsfolk.Ingram, -78.4f, -14.4f, 18, FolkGesture.Fold, FolkGesture.Carry), Front(21, 2.6f, 24, FolkGesture.Hold)],
            [Home(21, 310), Front(21, 2.6f, 20, FolkGesture.Fold), At(-40.4f, 7.6f, 12, FolkGesture.LookUp)],
            [At(-47.8f, -34.8f, 47, FolkGesture.Fold, (-40, -30)), At(-30.4f, -26, 47, FolkGesture.Hold), At(-21.6f, -13.4f, 43, FolkGesture.LookUp)]);

    // Lemonade where people run out of breath.
    private Routine Bettany()
        => Round(Townsfolk.Bettany, 1.1f, TalkId.BettanyDay, TalkId.BettanyFair,
            [Front(22, 1.5f, 44, FolkGesture.Fold), Home(22, 270), At(-41, 16, 12, FolkGesture.Stand, (-43, 21), FolkGesture.Carry)],
            [Meet(Townsfolk.Bettany, Townsfolk.Edda, -44.8f, 1.2f, 18, FolkGesture.Fold), Front(22, 1.5f, 50, FolkGesture.Wave), Home(22, 300)],
            [Front(22, 1.5f, 46, FolkGesture.Fold), Home(22, 300), At(-42.4f, -4.2f, 14, FolkGesture.Stand, (-40, -9), FolkGesture.Carry)],
            [Home(22, 280), Front(22, 1.5f, 26, FolkGesture.Lantern), At(-40, -10.4f, 12, FolkGesture.LookUp)],
            [At(14.8f, 5.8f, 47, FolkGesture.Stand, (18, 9), FolkGesture.Carry), At(8.4f, 6.2f, 40, FolkGesture.Fold, (10, 20)), At(-12.4f, -3.6f, 43, FolkGesture.Stand, (-18, -10), FolkGesture.Carry)]);
}
