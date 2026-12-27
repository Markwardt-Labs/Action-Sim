namespace Markwardt.LingeringSky;

/// <summary>Makes the bodies of the things in the story that are used, carried, struck or watched.</summary>
internal interface IPropMaker
{
    /// <summary>Has every model built beside the game, so that none of them holds it up when it is seen for the first time.</summary>
    void Prepare();

    /// <summary>Makes the body of a thing.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>The body. Whoever shows it sets its place and its turn from the state and then has it show itself.</returns>
    PropView Make(PropKind kind);

    /// <summary>Makes a thing as it is carried in both arms.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>The thing, whose origin is where the forearms are under it and whose front looks away from whoever carries it. The music box is a <see cref="MusicBoxBody" />, which can be opened and played. For what nobody could carry it is an empty node.</returns>
    Node3D MakeCarried(PropKind kind);
}

/// <inheritdoc cref="IPropMaker" />
/// <param name="kit">The shapes and materials.</param>
/// <param name="ui">The font the name of the train is written in.</param>
internal sealed class PropMaker(IModelKit kit, IUiKit ui) : IPropMaker
{
    private readonly Fitter fitter = new(kit);
    private readonly Storeroom models = new(kit);
    private readonly Skywright sky = new();
    private readonly Trainwright train = new();
    private readonly Clockmaker clocks = new();
    private readonly Handyman handyman = new();
    private TrainRun? run;

    /// <inheritdoc />
    public void Prepare()
        => models.PrepareProps();

    /// <inheritdoc />
    public PropView Make(PropKind kind)
        => kind switch
        {
            PropKind.Basket => new ThingView(fitter, _ => models.Basket, new Vector3(0, 0.22f, 0), new Vector3(0.3f, 0.22f, 0.24f)),
            PropKind.Loaf => new ThingView(fitter, _ => models.Loaf, new Vector3(0, 0.09f, 0), new Vector3(0.17f, 0.09f, 0.11f)),
            PropKind.Parcel => new ThingView(fitter, _ => models.Parcel, new Vector3(0, 0.22f, 0), new Vector3(0.25f, 0.22f, 0.19f)),
            PropKind.Punt => new PuntView(fitter, models.Punt),
            PropKind.Reeds => new ReedsView(fitter, models.Reeds, handyman.CutHeight),
            PropKind.Peg => new PegView(fitter, models.Peg),
            PropKind.MusicBox => new MusicBoxView(fitter, new MusicBoxBody(fitter, models.MusicBox, clocks)),
            PropKind.Lantern => new LanternView(fitter, models.Lantern),
            PropKind.Drop => new DropView(fitter, models.Drop, handyman.DropPlace),
            PropKind.Tray => new ThingView(fitter, _ => models.Tray, new Vector3(0, 0.07f, 0), new Vector3(0.33f, 0.07f, 0.2f)),
            PropKind.Knife => new ToolView(fitter, new ThingView(fitter, _ => models.Knife, Vector3.Zero, new Vector3(0.15f, 0.05f, 0.38f), -0.02f), () => (models.Knife, models.Barrel), Standing(1.33f, MathF.PI * 0.5f, -0.3f, 1.3f)),
            PropKind.Pole => new ToolView(fitter, new ThingView(fitter, _ => models.Pole, Vector3.Zero, new Vector3(0.09f, 0.05f, 1.1f), -0.012f), () => (models.Pole, models.Barrel), Standing(1.3f, MathF.PI * -0.5f, 0.07f, 1.1f)),
            PropKind.Mallet => new ToolView(fitter, new ThingView(fitter, _ => models.Mallet, Vector3.Zero, new Vector3(0.2f, 0.1f, 0.45f), 0.055f), () => (models.Mallet, models.Barrel), Standing(1.445f, MathF.PI * 0.5f, 0, 1.2f)),
            PropKind.Top => new ThingView(fitter, _ => models.Top, new Vector3(0, 0.15f, 0), new Vector3(0.13f, 0.15f, 0.13f), 0, true),
            PropKind.OarBlade => new ThingView(fitter, _ => models.OarBlade, new Vector3(0, 0.27f, 0), new Vector3(0.1f, 0.27f, 0.05f), 0, true),
            PropKind.Doll => new ThingView(fitter, _ => models.Doll, new Vector3(0, 0.17f, 0), new Vector3(0.12f, 0.17f, 0.12f), 0, true),
            PropKind.ToolBag => new ThingView(fitter, _ => models.ToolBag, new Vector3(0, 0.22f, 0), new Vector3(0.28f, 0.22f, 0.16f)),
            PropKind.LampGlass => new ThingView(fitter, _ => models.LampGlass, new Vector3(0, 0.17f, 0), new Vector3(0.27f, 0.17f, 0.2f)),
            PropKind.Key => new ThingView(fitter, _ => models.Key, new Vector3(0, 0, -0.1f), new Vector3(0.1f, 0.15f, 0.36f)),
            PropKind.Glint => new GlintView(fitter, models.Charm),
            PropKind.Food => new ThingView(fitter, _ => models.Food, new Vector3(0, 0.09f, 0), new Vector3(0.24f, 0.09f, 0.15f)),
            PropKind.Slate => new ThingView(fitter, models.Slate, new Vector3(0, 0, 0.05f), new Vector3(0.24f, 0.28f, 0.03f)),
            PropKind.Line => new LineView(fitter, models.Line, models.Hook),
            PropKind.Passage => new PassageView(fitter, models.Vista),
            PropKind.Memory => new MemoryView(fitter, models.Figure),
            PropKind.Core => new CoreView(fitter, models.Core, models.Key, clocks),
            PropKind.Paint => new ThingView(fitter, models.Paints, new Vector3(0, 0.2f, 0), new Vector3(0.5f, 0.2f, 0.2f)),
            PropKind.Lamp => new LampView(fitter, models.Lamp, clocks.Wayside),
            PropKind.Door => new DoorView(fitter, models.Door, handyman.DoorHinge),
            PropKind.Float => new FloatView(fitter, models.Float, handyman.FloatHook),
            PropKind.Airship => new AirshipView(fitter, models.Airship, models.Hook, sky),
            PropKind.Engine or PropKind.Car => new TrainView(fitter, run ??= new LullmerePlan().Departure, train, part => new TrainBody(fitter, models, train, ui, part)),
            PropKind.Shed => new ShedView(fitter),
            _ => new BlankView(fitter)
        };

    /// <inheritdoc />
    public Node3D MakeCarried(PropKind kind)
    {
        if (kind == PropKind.MusicBox)
        {
            return new MusicBoxBody(fitter, models.MusicBox, clocks);
        }

        Node3D arms = new();

        // What lies in the arms has its underside on them. Long things lie across, and small ones are held in the middle.
        switch (kind)
        {
            case PropKind.Pole:
                fitter.Fit(arms, models.Pole, 0, new Vector3(0, 0.04f, 0)).Rotation = new Vector3(0, MathF.PI * 0.5f, 0);
                break;

            case PropKind.Lantern:
                fitter.Fit(arms, models.Lantern, 0, new Vector3(0, 0.33f, 0)).SetInstanceShaderParameter("lamps", 0.9f);
                break;

            case PropKind.Key:
                fitter.Fit(arms, models.Key, 0, new Vector3(0.12f, 0.03f, 0.05f)).Rotation = new Vector3(0, MathF.PI * 0.5f, MathF.PI * 0.5f);
                break;

            default:
                if (Carried(kind) is { } model)
                {
                    fitter.Fit(arms, model, 0, new Vector3(0, kind is PropKind.Knife ? 0.03f : kind is PropKind.Mallet ? 0.1f : 0, 0));
                }

                break;
        }

        return arms;
    }

    private PaintedModel? Carried(PropKind kind)
        => kind switch
        {
            PropKind.Basket => models.Basket,
            PropKind.Loaf => models.Loaf,
            PropKind.Parcel => models.Parcel,
            PropKind.Tray => models.Tray,
            PropKind.ToolBag => models.ToolBag,
            PropKind.LampGlass => models.LampGlass,
            PropKind.Food => models.Food,
            PropKind.Paint => models.Paints(1),
            PropKind.Top => models.Top,
            PropKind.OarBlade => models.OarBlade,
            PropKind.Doll => models.Doll,
            PropKind.Knife => models.Knife,
            PropKind.Mallet => models.Mallet,
            _ => null
        };

    // How a tool that lies along Z is set upright on a barrel: how high its middle is, how far it is turned up, how much it leans, and how much larger it is.
    private Transform3D Standing(float height, float turn, float lean, float scale)
        => new((new Basis(Vector3.Back, lean) * new Basis(Vector3.Right, turn)).Scaled(Vector3.One * scale), new Vector3(0, height, 0));
}
