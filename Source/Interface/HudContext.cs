namespace Markwardt.LingeringSky;

/// <summary>What the parts of the display read from.</summary>
/// <param name="Ui">The fonts and colors.</param>
/// <param name="Content">The game content.</param>
/// <param name="Wardrobe">What players pick their looks from.</param>
/// <param name="Folk">The people of the story.</param>
/// <param name="Keys">The input actions.</param>
/// <param name="Settings">What the player has set.</param>
/// <param name="Menu">The command menu.</param>
/// <param name="World">The world as it is shown.</param>
/// <param name="Camera">The camera.</param>
/// <param name="Controls">The player's controls.</param>
/// <param name="Client">The connection to the host.</param>
internal sealed record HudContext(IUiKit Ui, IGameContent Content, IWardrobe Wardrobe, IFolkBook Folk, IInputBindings Keys, ISettingsStore Settings, CommandMenu Menu, WorldView World, CameraRig Camera, PlayerControls Controls, GameClient Client);
