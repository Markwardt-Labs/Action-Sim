namespace Markwardt.LingeringSky;

/// <summary>How the people of Threadside and Wash Lane spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class ThreadBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Aldous(), Greta(), Barnaby(), Yara(), Ferris(), Bess()];

    // Pans that ring, and a kettle nobody has fetched.
    private Routine Aldous()
        => Round(Townsfolk.Aldous, 1.05f, TalkId.AldousDay, TalkId.AldousFair,
            [Front(24, -2.6f, 44, FolkGesture.Work, true), Home(24, 300), At(8.8f, -24, 14, FolkGesture.LookUp)],
            [Home(24, 370), Meet(Townsfolk.Aldous, Townsfolk.Yara, 2.6f, -61, 18, FolkGesture.Fold), Front(24, 2.6f, 30, FolkGesture.Work, true)],
            [Home(24, 280), Front(24, -2.6f, 50, FolkGesture.Oil, true), At(10.4f, -7.4f, 12, FolkGesture.Fold)],
            [Home(24, 300), Front(24, -2.6f, 22, FolkGesture.Fold), Meet(Townsfolk.Aldous, Townsfolk.Ferris, 4.4f, -70.4f, 18, FolkGesture.Fold)],
            [At(-5.8f, -1.4f, 47, FolkGesture.Fold, (2, 0)), At(11.4f, 3.4f, 43, FolkGesture.LookUp), At(-22.6f, -14.8f, 43, FolkGesture.Fold, (-26, -20))]);

    // Cloth, up and down the stream.
    private Routine Greta()
        => Round(Townsfolk.Greta, 1.25f, TalkId.GretaDay, TalkId.GretaFair,
            [Home(26, 40), Meet(Townsfolk.Greta, Townsfolk.Barnaby, 6.2f, -35.6f, 18, FolkGesture.Fold), At(8.8f, -21, 10, FolkGesture.Hold), At(-0.6f, -52, 12, FolkGesture.LookUp, null, FolkGesture.Carry)],
            [At(4.6f, -72, 14, FolkGesture.Stand, (-2, -73)), Home(26, 50), At(9.2f, -9, 10, FolkGesture.Fold, null, FolkGesture.Carry), At(-0.4f, -47, 12, FolkGesture.Stand, (-8, -50))],
            [Home(26, 35), Meet(Townsfolk.Greta, Townsfolk.Bess, -8.6f, -34.2f, 18, FolkGesture.Fold), At(3.4f, -63.6f, 12, FolkGesture.LookUp, null, FolkGesture.Carry), At(0, -88, 12, FolkGesture.Stand, (-8, -90), FolkGesture.Carry)],
            [Home(26, 70), At(8.4f, -30.6f, 14, FolkGesture.Fold, (2, -30)), At(9.2f, -4, 12, FolkGesture.LookUp)],
            [At(-33.4f, -29.8f, 22, FolkGesture.Fold, (-35.2f, -29.4f)), At(-39, -21.8f, 14, FolkGesture.Stand, (-41, -21.8f)), At(-16, -7.6f, 14, FolkGesture.LookUp)]);

    // Barrels, and where they have rolled.
    private Routine Barnaby()
        => Round(Townsfolk.Barnaby, 1.1f, TalkId.BarnabyDay, TalkId.BarnabyFair,
            [Step(27, 28, FolkGesture.Work), Meet(Townsfolk.Barnaby, Townsfolk.Greta, 6.2f, -35.6f, 18, FolkGesture.Fold), At(4.6f, -67, 10, FolkGesture.Fold), Home(27, 35)],
            [Home(27, 45), At(-0.6f, -45, 20, FolkGesture.Work, (-1.6f, -45)), At(9, -14, 12, FolkGesture.LookUp), Step(27, 24, FolkGesture.Work)],
            [Step(27, 26, FolkGesture.Work), At(1.4f, -96.4f, 14, FolkGesture.Fold, (-6, -96)), At(5.6f, -106, 12, FolkGesture.LookUp), Home(27, 40)],
            [Home(27, 50), Meet(Townsfolk.Barnaby, Townsfolk.Gil, -30, -25.4f, 20, FolkGesture.Fold), At(8.8f, -26, 12, FolkGesture.Lantern, null, FolkGesture.Lantern)],
            [Meet(Townsfolk.Barnaby, Townsfolk.Gil, -25.4f, -27.2f, 22, FolkGesture.Fold), At(-32.2f, -32.5f, 24, FolkGesture.Work, (-34.6f, -32.6f)), At(-41.6f, -34.2f, 18, FolkGesture.Fold, (-35, -28))]);

    // Clay from the bank, and a shelf for the crooked ones.
    private Routine Yara()
        => Round(Townsfolk.Yara, 1.1f, TalkId.YaraDay, TalkId.YaraFair,
            [Front(28, 2.4f, 46, FolkGesture.Work, true), Home(28, 300), Beside(FixtureKind.Pump, 15.8f, -70.6f, 0, 1.2f, 16, FolkGesture.Work, FolkGesture.Carry)],
            [Meet(Townsfolk.Yara, Townsfolk.Aldous, 2.6f, -61, 18, FolkGesture.Fold), Home(28, 340), Front(28, -2.4f, 30, FolkGesture.Hold)],
            [Home(28, 280), Front(28, 2.4f, 40, FolkGesture.Work, true), At(1.2f, -84.4f, 30, FolkGesture.Garden, (-5, -85))],
            [Home(28, 300), Front(28, -2.4f, 22, FolkGesture.Fold), At(4.4f, -74, 14, FolkGesture.LookUp)],
            [At(18.4f, 7.4f, 47, FolkGesture.Hold, (21.6f, 5.6f)), At(37.4f, 13, 43, FolkGesture.Fold, (30, 12)), At(12.4f, 8.4f, 43, FolkGesture.LookUp)]);

    // Sheets on the line, and one kite too many on the roof.
    private Routine Ferris()
        => Round(Townsfolk.Ferris, 1.35f, TalkId.FerrisDay, TalkId.FerrisFair,
            [Home(29, 270), At(2.8f, -100, 26, FolkGesture.LookUp), Front(29, 2.2f, 36, FolkGesture.Work, true)],
            [Home(29, 300), At(20.4f, -66, 30, FolkGesture.LookUp), Front(29, -2.2f, 24, FolkGesture.Work, true)],
            [Home(29, 250), Meet(Townsfolk.Ferris, Townsfolk.Sunniva, -15.4f, -35.8f, 18, FolkGesture.Fold, FolkGesture.Carry), At(4.6f, -66.4f, 16, FolkGesture.LookUp)],
            [Home(29, 280), Meet(Townsfolk.Ferris, Townsfolk.Aldous, 4.4f, -70.4f, 18, FolkGesture.Fold), Front(29, 2.2f, 20, FolkGesture.LookUp)],
            [At(36.4f, 11, 47, FolkGesture.LookUp), At(19.2f, 8.8f, 40, FolkGesture.Fold, (26, 12)), At(30.8f, 12.8f, 43, FolkGesture.LookUp)]);

    // Washing, from the stream to the Crook and back.
    private Routine Bess()
        => Round(Townsfolk.Bess, 1.15f, TalkId.BessDay, TalkId.BessFair,
            [Home(31, 50), At(-7, -34.4f, 12, FolkGesture.Stand, (-4, -27), FolkGesture.Carry), Meet(Townsfolk.Bess, Townsfolk.Hob, -30.5f, -22.6f, 16, FolkGesture.Fold), Step(8, 9, FolkGesture.Wave, FolkGesture.Carry)],
            [Home(31, 40), At(-15.6f, -34.2f, 14, FolkGesture.Fold, (-20, -31)), At(8, -34.4f, 16, FolkGesture.Fold, (2, -30)), At(-26.8f, -26.2f, 12, FolkGesture.Stand, (-34, -26), FolkGesture.Carry)],
            [Home(31, 50), Meet(Townsfolk.Bess, Townsfolk.Greta, -8.6f, -34.2f, 18, FolkGesture.Fold), At(-31.6f, -21.4f, 14, FolkGesture.Stand, (-34, -26), FolkGesture.Carry), At(-20.6f, -31, 9, FolkGesture.LookUp)],
            [Home(31, 90), At(-14.6f, -34.6f, 14, FolkGesture.Fold, (-20, -30)), At(-28, -23.4f, 18, FolkGesture.Stand, (-34, -26), FolkGesture.Carry)],
            [Meet(Townsfolk.Bess, Townsfolk.Hob, -30.4f, -27.4f, 24, FolkGesture.Fold), At(-26.6f, -21, 20, FolkGesture.LookUp), At(-38, -32.4f, 22, FolkGesture.Stand, (-35, -29))]);
}
