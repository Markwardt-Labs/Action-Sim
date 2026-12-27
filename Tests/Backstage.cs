namespace Markwardt.LingeringSky;

/// <summary>
/// What the game builds once when it starts, built by hand for the tests that show its screens. The settings are kept in memory and
/// what the display writes is recorded.
/// </summary>
internal sealed class Backstage
{
    /// <summary>Builds everything and installs the input actions.</summary>
    public Backstage()
    {
        Keys.Install();
        Folk = new FolkBook(Wardrobe);
        Graphics = new Graphics(Settings);
        ClipLibrary clips = new();
        Views = new WorldViews(Content, Kit, clips, new MoveArtBook(), new FoeArtBook(), new HeroLook(new CharacterForge(clips, Wardrobe), Kit), Wardrobe, Folk, new PropMaker(Kit, new UiKit()), new SetPieceMaker(Kit, new UiKit()), Graphics);
    }

    /// <summary>The game content.</summary>
    public IGameContent Content { get; } = TestWorld.Content;

    /// <summary>The shapes and materials.</summary>
    public ModelKit Kit { get; } = new();

    /// <summary>What players pick their looks from.</summary>
    public Wardrobe Wardrobe { get; } = new();

    /// <summary>The people of the story.</summary>
    public FolkBook Folk { get; }

    /// <summary>Makes the bodies.</summary>
    public WorldViews Views { get; }

    /// <summary>The input actions.</summary>
    public InputBindings Keys { get; } = new();

    /// <summary>What the player has set.</summary>
    public FakeSettings Settings { get; } = new();

    /// <summary>Draws the picture as the settings have it.</summary>
    public Graphics Graphics { get; }

    /// <summary>The player's journeys through the story.</summary>
    public FakeJourneys Journeys { get; } = new();

    /// <summary>The fonts and colors, and what was written with them.</summary>
    public RecordingUi Ui { get; } = new(new UiKit());

    /// <summary>The sounds.</summary>
    public SoundBank Bank { get; } = new();

    /// <summary>The music.</summary>
    public TuneBook Tunes { get; } = new();

    /// <summary>Makes what makes the screens, with a stage for the sounds of its own.</summary>
    /// <param name="matchmaker">What the screens host, join and look for matches with.</param>
    /// <returns>The maker of screens.</returns>
    public Screens Screens(IMatchmaker matchmaker)
        => new(Content, Kit, Views, Keys, Settings, Ui, Wardrobe, Folk, Bank, Tunes, matchmaker, Journeys, Graphics);
}
