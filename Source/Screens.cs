namespace Markwardt.ActionSim;

/// <summary>Makes the screens of the game, each with the services it needs.</summary>
internal interface IScreens
{
    /// <summary>What plays the sounds and the music, which outlives every screen.</summary>
    SoundStage Sounds { get; }

    /// <summary>Makes the screen of a match.</summary>
    /// <param name="ticket">Where the match is and who enters.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <returns>The screen.</returns>
    GameScreen Game(MatchTicket ticket, IInputSource? pilot = null);

    /// <summary>Makes the title screen.</summary>
    /// <param name="notice">Something to tell the player, or nothing.</param>
    /// <returns>The screen.</returns>
    MenuScreen Menu(string notice);
}

/// <inheritdoc cref="IScreens" />
internal sealed class Screens(IGameContent content, IModelKit kit, IWorldViews views, IInputBindings keys, ISettingsStore settings, IUiKit ui, IWardrobe wardrobe, ISoundBank bank, ITuneBook tunes, IMatchmaker matchmaker) : IScreens
{
    private SoundStage? sounds;

    /// <inheritdoc />
    public SoundStage Sounds => sounds ??= new SoundStage(bank, tunes, settings);

    /// <inheritdoc />
    public GameScreen Game(MatchTicket ticket, IInputSource? pilot = null)
        => new(ticket, pilot, content, kit, views, keys, settings, ui, wardrobe, Sounds, matchmaker);

    /// <inheritdoc />
    public MenuScreen Menu(string notice)
        => new(notice, kit, views, ui, keys, settings, wardrobe, Sounds, matchmaker);
}
