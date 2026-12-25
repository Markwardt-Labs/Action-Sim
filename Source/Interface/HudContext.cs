namespace Markwardt.ActionSim;

/// <summary>What the parts of the display read from.</summary>
/// <param name="Ui">The fonts and colors.</param>
/// <param name="Content">The game content.</param>
/// <param name="Styles">The colors players wear.</param>
/// <param name="Keys">The input actions.</param>
/// <param name="Menu">The command menu.</param>
/// <param name="World">The world as it is shown.</param>
/// <param name="Camera">The camera.</param>
/// <param name="Controls">The player's controls.</param>
/// <param name="Client">The connection to the host.</param>
internal sealed record HudContext(IUiKit Ui, IGameContent Content, IHeroStyles Styles, IInputBindings Keys, CommandMenu Menu, WorldView World, CameraRig Camera, PlayerControls Controls, GameClient Client);
