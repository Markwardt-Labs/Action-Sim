namespace Markwardt.LingeringSky;

/// <summary>Makes the large things a place is known by: the windmill, the hulk, the train and whatever else has a part in the story.</summary>
internal interface ISetPieceMaker : IPieceMaker
{
    /// <summary>Has every model built beside the game, so that none of them holds it up when it is seen for the first time.</summary>
    void Prepare();
}

/// <inheritdoc cref="ISetPieceMaker" />
/// <param name="kit">The shapes and materials.</param>
/// <param name="ui">The font the name of the train is written in.</param>
internal sealed class SetPieceMaker(IModelKit kit, IUiKit ui) : ISetPieceMaker
{
    private readonly Fitter fitter = new(kit);
    private readonly Storeroom models = new(kit);
    private readonly Millwright mill = new();
    private readonly Trainwright train = new();
    private readonly Shipwright ships = new();
    private readonly Haltwright halt = new();
    private readonly Clockmaker clocks = new();

    /// <inheritdoc />
    public void Prepare()
        => models.PreparePieces();

    /// <inheritdoc />
    public Node3D? Make(Fixture fixture)
        => fixture.Kind switch
        {
            FixtureKind.Windmill => new MillPiece(fitter, models.Windmill, mill),
            FixtureKind.Gears => new GearsPiece(fitter, models.Gears, models.Key),
            FixtureKind.Sail => new SailPiece(fitter, models.Sail, fixture),
            FixtureKind.Engine => new TrainPiece(new TrainBody(fitter, models, train, ui, TrainPart.Engine)),
            FixtureKind.Car => new TrainPiece(new TrainBody(fitter, models, train, ui, fixture.Variant == 0 ? TrainPart.Coach : TrainPart.Van)),
            FixtureKind.Hulk => new LampPiece(fitter, models.Hulk, ships.HulkLamp, 5.5f),
            FixtureKind.WaterTower => new LampPiece(fitter, models.WaterTower, halt.WorkshopLamp, 6),
            FixtureKind.Clock => new ClockPiece(fitter, models.Clock, clocks),
            FixtureKind.Cabin => new CabinPiece(fitter, models.Cabin, halt, train.Colors),
            FixtureKind.Raft => new RaftPiece(fitter, models.Raft),
            FixtureKind.Boat => Still(models.Boat),
            FixtureKind.Wreck => Still(models.Wreck),
            _ => null
        };

    private Node3D Still(PaintedModel model)
    {
        Node3D piece = new();
        fitter.Fit(piece, model);
        return piece;
    }
}
