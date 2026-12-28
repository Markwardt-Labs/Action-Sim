namespace Markwardt.LingeringSky;

/// <summary>Makes the screens of the game, each with the services it needs.</summary>
internal interface IScreens
{
    /// <summary>What plays the sounds and the music, which outlives every screen.</summary>
    SoundStage Sounds { get; }

    /// <summary>What lies behind the title screen, which outlives every screen as well.</summary>
    TitleStage Titles { get; }

    /// <summary>Makes what is seen while the game starts.</summary>
    /// <returns>The screen.</returns>
    LoadingScreen Loading();

    /// <summary>Makes the screen of a match.</summary>
    /// <param name="ticket">Where the match is and who enters.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="keeper">What writes down how far a story comes, or null for a match.</param>
    /// <returns>The screen.</returns>
    GameScreen Game(MatchTicket ticket, IInputSource? pilot = null, JourneyKeeper? keeper = null);

    /// <summary>Makes the title screen.</summary>
    /// <param name="notice">Something to tell the player, or nothing.</param>
    /// <param name="isArriving">Whether the game has just begun, so that the camera comes down to the scene.</param>
    /// <returns>The screen.</returns>
    MenuScreen Menu(string notice, bool isArriving = false);
}

/// <inheritdoc cref="IScreens" />
internal sealed class Screens(IGameContent content, IModelKit kit, IWorldViews views, IInputBindings keys, ISettingsStore settings, IUiKit ui, IWardrobe wardrobe, IFolkBook folk, ISoundBank bank, ITuneBook tunes, IMatchmaker matchmaker, IJourneyStore journeys, IGraphics graphics) : IScreens
{
    private SoundStage? sounds;
    private TitleStage? titles;

    /// <inheritdoc />
    public SoundStage Sounds => sounds ??= new SoundStage(bank, tunes, settings);

    /// <inheritdoc />
    public TitleStage Titles => titles ??= new TitleStage(content, kit, views);

    /// <inheritdoc />
    public LoadingScreen Loading()
        => new(ui, Titles, views, Sounds);

    /// <inheritdoc />
    public GameScreen Game(MatchTicket ticket, IInputSource? pilot = null, JourneyKeeper? keeper = null)
        => new(ticket, pilot, keeper, content, kit, views, keys, settings, ui, wardrobe, folk, Sounds, matchmaker, graphics);

    /// <inheritdoc />
    public MenuScreen Menu(string notice, bool isArriving = false)
        => new(notice, isArriving, Titles, ui, keys, settings, Sounds, matchmaker, journeys, graphics);
}
