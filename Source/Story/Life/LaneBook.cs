namespace Markwardt.LingeringSky;

/// <summary>How the people of Long Lane and the Crook spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class LaneBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Gil(), Winnie(), Tilda(), Perrin(), Odo(), Alwin(), Avice()];

    // Baskets, from the quay to the Crook and from the Crook to the quay.
    private Routine Gil()
        => Round(Townsfolk.Gil, 1.5f, TalkId.GilDay, TalkId.GilFair,
            [At(37.4f, 13.4f, 10, FolkGesture.Work, (38.4f, 11.5f)), At(-27.4f, -28.6f, 9, FolkGesture.Work, (-29, -30.4f), FolkGesture.Carry), At(-39, -23.8f, 8, FolkGesture.Stand, (-41, -21.8f)), At(20.2f, 8, 9, FolkGesture.Fold, (21.6f, 5.6f), FolkGesture.Carry)],
            [At(38, 16, 12, FolkGesture.LookUp), Meet(Townsfolk.Gil, Townsfolk.Rafe, 27.6f, 11.4f, 18, FolkGesture.Fold), At(-14.4f, 16.6f, 9, FolkGesture.Work, (-14.6f, 18), FolkGesture.Carry), Home(2, 40, FolkGesture.Carry)],
            [At(37.4f, 13.4f, 9, FolkGesture.Work, (38.4f, 11.5f)), At(-36.6f, 21.6f, 8, FolkGesture.Stand, (-36, 30), FolkGesture.Carry), At(-32, -23.6f, 12, FolkGesture.Fold, (-34, -26)), At(9.3f, -20, 8, FolkGesture.Stand, null, FolkGesture.Carry)],
            [Home(2, 50), At(19.6f, 10.6f, 14, FolkGesture.Fold, (24, 20)), Meet(Townsfolk.Gil, Townsfolk.Barnaby, -30, -25.4f, 20, FolkGesture.Fold), At(-38.4f, -29.6f, 12, FolkGesture.LookUp)],
            [Meet(Townsfolk.Gil, Townsfolk.Barnaby, -25.4f, -27.2f, 22, FolkGesture.Fold), At(-39.4f, -23.6f, 14, FolkGesture.Stand, (-41, -21.8f), FolkGesture.Carry), At(-10, -5, 14, FolkGesture.LookUp), At(20.2f, 8, 16, FolkGesture.Stand, (21.6f, 5.6f))]);

    // Out for something that has not come to mind yet.
    private Routine Winnie()
        => Round(Townsfolk.Winnie, 0.9f, TalkId.WinnieDay, TalkId.WinnieFair,
            [Home(3, 50), Meet(Townsfolk.Winnie, Townsfolk.Tilda, -14.4f, -6.4f, 18, FolkGesture.Stand), At(-22.4f, -14.6f, 12, FolkGesture.Hold), At(-29, -22, 10, FolkGesture.Stand, (-34, -26))],
            [Home(3, 40), At(0.4f, 8.6f, 14, FolkGesture.Hold), At(-14.6f, 14.8f, 10, FolkGesture.Stand, (-14, 30)), At(-6, 9.8f, 12, FolkGesture.LookUp)],
            [Home(3, 50), Meet(Townsfolk.Winnie, Townsfolk.Tilda, -9, -4.2f, 20, FolkGesture.Stand), At(2.2f, 7.4f, 14, FolkGesture.Hold), At(16.4f, 8.6f, 12, FolkGesture.Stand, (18, 20))],
            [Home(3, 80), Meet(Townsfolk.Winnie, Townsfolk.Odo, -12.6f, -5.4f, 20, FolkGesture.Stand), At(-21.8f, -13, 12, FolkGesture.Hold)],
            [Meet(Townsfolk.Winnie, Townsfolk.Tilda, -38.8f, -27.4f, 24, FolkGesture.Stand), At(-31.4f, -28.6f, 22, FolkGesture.LookUp), At(-33, -20.6f, 14, FolkGesture.Hold)]);

    // One doorstep after the other.
    private Routine Tilda()
        => Round(Townsfolk.Tilda, 1.25f, TalkId.TildaDay, TalkId.TildaFair,
            [Step(4, 30, FolkGesture.Sweep), Meet(Townsfolk.Tilda, Townsfolk.Winnie, -14.4f, -6.4f, 18, FolkGesture.Fold), Step(5, 26, FolkGesture.Sweep), Home(4, 45)],
            [Home(4, 35), At(-21.6f, -13.6f, 24, FolkGesture.Sweep), Step(3, 24, FolkGesture.Sweep), At(-3, -3, 10, FolkGesture.Stand, (4, 2))],
            [Step(4, 22, FolkGesture.Sweep), At(1.8f, -2, 12, FolkGesture.Lean, (2, -10)), Meet(Townsfolk.Tilda, Townsfolk.Winnie, -9, -4.2f, 20, FolkGesture.Fold), Home(4, 50)],
            [Home(4, 80), Step(4, 24, FolkGesture.Sweep), At(-17.6f, -9, 14, FolkGesture.LookUp), At(-28.4f, -20.4f, 16, FolkGesture.Fold, (-34, -26))],
            [At(-29.6f, -20.4f, 26, FolkGesture.Sweep), Meet(Townsfolk.Tilda, Townsfolk.Winnie, -38.8f, -27.4f, 24, FolkGesture.Fold), At(-24.6f, -19, 16, FolkGesture.Stand, (-34, -26))]);

    // Between the oven and whoever is out of bread.
    private Routine Perrin()
        => Round(Townsfolk.Perrin, 1.35f, TalkId.PerrinDay, TalkId.PerrinFair,
            [Inside(6, 3, 0.9f, 80, FolkGesture.Work), At(-41.4f, -33.6f, 9, FolkGesture.Stand, (-43.4f, -36.4f), FolkGesture.Carry), Meet(Townsfolk.Perrin, Townsfolk.Hester, -21.4f, -14.6f, 16, FolkGesture.Fold), Front(6, -3.2f, 20, FolkGesture.LookUp)],
            [Inside(6, 3, 0.9f, 100, FolkGesture.Work), Front(6, -3.2f, 22, FolkGesture.Fold), At(19.4f, 7.6f, 10, FolkGesture.Stand, (21.6f, 5.6f), FolkGesture.Carry)],
            [Inside(6, 3, 0.9f, 90, FolkGesture.Work), At(-13.8f, -6, 9, FolkGesture.Stand, (-12.7f, -8), FolkGesture.Carry), Front(6, 2.6f, 20, FolkGesture.LookUp)],
            [Home(6, 260), Front(6, -3.2f, 24, FolkGesture.Sweep), At(-20.8f, -11.6f, 14, FolkGesture.LookUp)],
            [At(-21, -14, 47, FolkGesture.Stand, (-14, -6), FolkGesture.Carry), At(-11.6f, -4, 40, FolkGesture.Stand, (-4, -2), FolkGesture.Carry), At(-0.4f, -0.9f, 36, FolkGesture.LookUp)]);

    // Down the lane and up again, with a rest at either end.
    private Routine Odo()
        => Round(Townsfolk.Odo, 0.95f, TalkId.OdoDay, TalkId.OdoFair,
            [Home(8, 40), At(-42.4f, -32, 14, FolkGesture.Stand, (-44, -33)), Seat(-26, -31.6f, 0.4f, 34), At(-15, -6.8f, 8, FolkGesture.Stand, (-10, -4))],
            [Home(8, 50), Meet(Townsfolk.Odo, Townsfolk.Avice, -38.2f, -31, 20, FolkGesture.Fold), Seat(15, 9.6f, 0.4f, 40), At(-3.4f, 7.6f, 12, FolkGesture.LookUp, (6, 16))],
            [Seat(15, 9.6f, 0.4f, 36), At(-5.6f, -3, 10, FolkGesture.LookUp), At(-24, -19.4f, 12, FolkGesture.Stand, (-34, -26)), Home(8, 55)],
            [Home(8, 70), At(-23.6f, -17.8f, 14, FolkGesture.Lantern, (-30, -24), FolkGesture.Lantern), Meet(Townsfolk.Odo, Townsfolk.Winnie, -12.6f, -5.4f, 20, FolkGesture.Lantern, FolkGesture.Lantern), At(18.4f, 10, 16, FolkGesture.Lantern, (20, 22), FolkGesture.Lantern)],
            [Seat(-26, -31.6f, 0.4f, 60), At(-31.6f, -24.4f, 24, FolkGesture.LookUp), At(-43.4f, -31, 18, FolkGesture.Stand, (-36, -28))]);

    // Rope along the wall, and a window box that is none of his doing.
    private Routine Alwin()
        => Round(Townsfolk.Alwin, 1.05f, TalkId.AlwinDay, TalkId.AlwinFair,
            [Front(10, 3, 40, FolkGesture.Work, true), Home(10, 300), At(-37.2f, -25.2f, 12, FolkGesture.LookUp, (-43.2f, -25))],
            [Home(10, 370), Front(10, 3, 34, FolkGesture.Work, true), At(-39.6f, -30.6f, 14, FolkGesture.Fold, (-34, -26))],
            [Front(10, 3, 36, FolkGesture.Work, true), Meet(Townsfolk.Alwin, Townsfolk.Dunstan, 36.4f, 13.4f, 18, FolkGesture.Fold, FolkGesture.Carry), Home(10, 280)],
            [Home(10, 280), Front(10, 3, 26, FolkGesture.LookUp), At(-43.4f, -31, 14, FolkGesture.Fold, (-35, -27))],
            [At(-14.6f, -8.2f, 50, FolkGesture.LookUp), At(-4.2f, -3.8f, 43, FolkGesture.Fold, (2, -1)), At(10.6f, -0.6f, 40, FolkGesture.LookUp)]);

    // Between the tea room and whoever in the Crook looks thirsty.
    private Routine Avice()
        => Round(Townsfolk.Avice, 1.2f, TalkId.AviceDay, TalkId.AviceFair,
            [Step(11, 24, FolkGesture.Sweep), At(-37.6f, -30.8f, 9, FolkGesture.Stand, (-34, -26), FolkGesture.Carry), At(-42.8f, -28.4f, 8, FolkGesture.Stand, (-46, -25), FolkGesture.Carry), Home(11, 50)],
            [Home(11, 45), Meet(Townsfolk.Avice, Townsfolk.Odo, -38.2f, -31, 20, FolkGesture.Fold), At(-29.4f, -25.6f, 9, FolkGesture.Stand, (-26, -31), FolkGesture.Carry), Step(11, 12, FolkGesture.Wave)],
            [Step(11, 16, FolkGesture.Fold), At(-31, -29.4f, 9, FolkGesture.Stand, (-29, -30.4f), FolkGesture.Carry), At(-36.8f, -22.6f, 10, FolkGesture.Stand, (-38.6f, -19.4f), FolkGesture.Carry), Home(11, 50)],
            [Home(11, 60), Step(11, 16, FolkGesture.Lantern), At(-39.4f, -27.2f, 14, FolkGesture.Lantern, (-34, -26), FolkGesture.Lantern), At(-31.4f, -30.2f, 12, FolkGesture.Fold, (-34, -26), FolkGesture.Lantern)],
            [At(-37, -31.4f, 14, FolkGesture.Stand, (-34, -26), FolkGesture.Carry), At(-28.4f, -24.4f, 14, FolkGesture.Stand, (-34, -26), FolkGesture.Carry), At(-43.4f, -30, 16, FolkGesture.Fold, (-36, -28))]);
}
