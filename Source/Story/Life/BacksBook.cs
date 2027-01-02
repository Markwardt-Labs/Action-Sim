namespace Markwardt.LingeringSky;

/// <summary>How the people of the Backs spend their days.</summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class BacksBook(TownGuide town, ScenePlan plan) : QuarterBook(town, plan)
{
    /// <inheritdoc />
    public override IReadOnlyList<Routine> Write()
        => [Orla(), Silas(), Ronan(), Elsbeth(), Sorrel(), Ingram()];

    // News for the bees.
    private Routine Orla()
        => Round(Townsfolk.Orla, 1.05f, TalkId.OrlaDay, TalkId.OrlaFair,
            [Beside(FixtureKind.Hives, -74.4f, -46.4f, 0, 1, 50, FolkGesture.Talk), Home(33, 300), Beside(FixtureKind.Hives, -73.4f, -50.8f, 0, -1, 30, FolkGesture.Talk)],
            [Home(33, 320), Meet(Townsfolk.Orla, Townsfolk.Silas, -65.4f, -36.2f, 18, FolkGesture.Fold), Beside(FixtureKind.Hives, -74.4f, -46.4f, 0, 1, 40, FolkGesture.Talk)],
            [Meet(Townsfolk.Orla, Townsfolk.Merle, -58.4f, -39, 18, FolkGesture.Fold), Beside(FixtureKind.Hives, -73.4f, -50.8f, 0, -1, 44, FolkGesture.Talk), Home(33, 300)],
            [Home(33, 300), Front(33, -2.2f, 22, FolkGesture.Hold), Beside(FixtureKind.Hives, -74.4f, -46.4f, 0, 1, 20, FolkGesture.Stand)],
            [At(-38.4f, -24.6f, 47, FolkGesture.Fold, (-35, -27)), At(-29.8f, -27.6f, 43, FolkGesture.LookUp), At(-17.4f, -9.4f, 43, FolkGesture.Hold)]);

    // Every hedge, and the gaps in them.
    private Routine Silas()
        => Round(Townsfolk.Silas, 1.1f, TalkId.SilasDay, TalkId.SilasFair,
            [At(-87, 8.4f, 40, FolkGesture.Work, (-84.6f, 8.6f)), Home(34, 270), At(-93, 11.9f, 30, FolkGesture.Work, (-93, 13.2f))],
            [Meet(Townsfolk.Silas, Townsfolk.Orla, -65.4f, -36.2f, 18, FolkGesture.Fold), Home(34, 320), At(-67, 6.6f, 36, FolkGesture.Work, (-67, 8.2f))],
            [Home(34, 280), At(-105.6f, -2, 40, FolkGesture.Work, (-108, -3)), At(-88.4f, -9.4f, 14, FolkGesture.LookUp)],
            [Home(34, 300), Front(34, -2.4f, 22, FolkGesture.LookUp, true), At(-70.4f, -23.6f, 14, FolkGesture.Fold)],
            [At(24.6f, 8.8f, 47, FolkGesture.Fold, (30, 12)), At(10.6f, 6.6f, 43, FolkGesture.Stand, (8, 20)), At(29.6f, 14, 43, FolkGesture.LookUp)]);

    // Boards, and a blue door.
    private Routine Ronan()
        => Round(Townsfolk.Ronan, 1.15f, TalkId.RonanDay, TalkId.RonanFair,
            [Front(35, 2.2f, 44, FolkGesture.Work, true), Beside(FixtureKind.Wood, -60.6f, -36, 0, 1, 16, FolkGesture.Work, FolkGesture.Carry), Meet(Townsfolk.Ronan, Townsfolk.Elsbeth, -69.8f, -28.6f, 18, FolkGesture.Fold), Home(35, 300)],
            [Home(35, 320), Beside(FixtureKind.Wood, -60.6f, -36, 0, 1, 26, FolkGesture.Work, FolkGesture.Carry), Front(35, 2.2f, 30, FolkGesture.Work, true)],
            [Home(35, 300), Front(35, 2.2f, 44, FolkGesture.Work, true), Beside(FixtureKind.Dovecote, -58.6f, -22, -1.4f, 0, 26, FolkGesture.LookUp)],
            [Meet(Townsfolk.Ronan, Townsfolk.Elsbeth, -69.8f, -28.6f, 24, FolkGesture.Fold), Home(35, 280), At(-66, -35.6f, 14, FolkGesture.LookUp)],
            [Meet(Townsfolk.Ronan, Townsfolk.Elsbeth, -39.6f, 22.4f, 47, FolkGesture.Fold), At(-17.8f, 17.2f, 43, FolkGesture.LookUp), At(-2.4f, 9, 43, FolkGesture.Fold, (4, 20))]);

    // Signs, and a green door.
    private Routine Elsbeth()
        => Round(Townsfolk.Elsbeth, 1.2f, TalkId.ElsbethDay, TalkId.ElsbethFair,
            [Meet(Townsfolk.Elsbeth, Townsfolk.Ronan, -69.8f, -28.6f, 18, FolkGesture.Fold), Home(35, 270), Beside(FixtureKind.Sign, -48, -40.6f, -0.9f, 0, 36, FolkGesture.Tar)],
            [Home(35, 300), Beside(FixtureKind.Sign, 11.6f, 5.3f, 0, -0.9f, 34, FolkGesture.Tar), Beside(FixtureKind.Board, -47.6f, -31.6f, 0, 1, 20, FolkGesture.Tar)],
            [Home(35, 320), Front(35, -2.2f, 40, FolkGesture.Tar, true), At(-45.6f, -31.4f, 20, FolkGesture.Fold, (-47.6f, -31.6f))],
            [Meet(Townsfolk.Elsbeth, Townsfolk.Ronan, -69.8f, -28.6f, 24, FolkGesture.Fold), Home(35, 270), Front(35, -2.2f, 20, FolkGesture.LookUp)],
            [Meet(Townsfolk.Elsbeth, Townsfolk.Ronan, -39.6f, 22.4f, 47, FolkGesture.Fold), At(-6.8f, 10.8f, 43, FolkGesture.LookUp), At(-23.4f, 21.6f, 43, FolkGesture.Fold, (-20, 34))]);

    // The beds of the Backs, and the lane behind them.
    private Routine Sorrel()
        => Round(Townsfolk.Sorrel, 1.15f, TalkId.SorrelDay, TalkId.SorrelFair,
            [Home(36, 35), Bed(-75, 0, 34), At(-86.6f, -9, 10, FolkGesture.LookUp), Bed(-60, -15, 28)],
            [Bed(-66, 11, 34), Home(36, 50), At(-88.6f, -1, 10, FolkGesture.Fold, (-96, 0)), At(-80, 24.4f, 14, FolkGesture.Stand, (-78, 40), FolkGesture.Carry)],
            [Home(36, 40), Meet(Townsfolk.Sorrel, Townsfolk.Hob, -69.6f, -25.6f, 20, FolkGesture.Fold), Bed(-75, 0, 30), At(-87.4f, 6, 9, FolkGesture.LookUp, null, FolkGesture.Carry)],
            [Home(36, 75), At(-71.4f, -18.6f, 14, FolkGesture.Fold, (-60, -10)), At(-52, -40.4f, 10, FolkGesture.Stand, (-44, -34), FolkGesture.Carry)],
            [At(-41.4f, -28.6f, 18, FolkGesture.Fold, (-36, -27)), At(-29, -26.2f, 18, FolkGesture.Stand, (-34, -26)), At(-23.6f, -20, 14, FolkGesture.LookUp)]);

    // The wheel on the step, and a town that will not hold still.
    private Routine Ingram()
        => Round(Townsfolk.Ingram, 1.0f, TalkId.IngramDay, TalkId.IngramFair,
            [Home(37, 390), Front(37, 2.6f, 36, FolkGesture.Work), At(-88, 3.2f, 14, FolkGesture.LookUp)],
            [Home(37, 440), Front(37, 2.6f, 30, FolkGesture.Work), At(-88.8f, -4.4f, 16, FolkGesture.Hold)],
            [Meet(Townsfolk.Ingram, Townsfolk.Edda, -78.4f, -14.4f, 18, FolkGesture.Fold), Home(37, 340), Front(37, -2.6f, 28, FolkGesture.Work)],
            [Home(37, 330), Front(37, 2.6f, 20, FolkGesture.Fold), At(-86.6f, -8.2f, 12, FolkGesture.LookUp)],
            [At(-43.4f, -33, 50, FolkGesture.LookUp), At(-35.6f, -31.4f, 43, FolkGesture.Fold, (-34, -26)), At(-50, -42.4f, 43, FolkGesture.Hold)]);
}
