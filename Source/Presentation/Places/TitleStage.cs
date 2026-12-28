namespace Markwardt.LingeringSky;

/// <summary>
/// The scenes that lie behind the title screen, one for each way to play. It outlives the screens, so that a scene is built only once
/// and is there at once whenever it is wanted again.
/// </summary>
internal sealed partial class TitleStage : Node
{
    /// <summary>Builds the stage, on which no scene stands yet.</summary>
    /// <param name="content">The game content.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the places.</param>
    public TitleStage(IGameContent content, IModelKit kit, IWorldViews views)
        => makers = new()
        {
            [GameMode.Story] = () => new HarborTitle(kit, views, content.Places),
            [GameMode.Battle] = () => new CourtTitle(kit, views, content.Arenas)
        };

    private readonly Dictionary<GameMode, Func<TitleScene>> makers;
    private readonly Dictionary<GameMode, TitleScene> scenes = [];

    /// <summary>Gets the scene of a way to play, and starts to build it when nobody has asked for it before.</summary>
    /// <param name="mode">Which.</param>
    /// <returns>The scene.</returns>
    public TitleScene Find(GameMode mode)
    {
        if (!scenes.TryGetValue(mode, out TitleScene? scene))
        {
            scene = makers[mode]();
            scenes.Add(mode, scene);
            AddChild(scene);
        }

        return scene;
    }

    /// <summary>Shows the scene of a way to play and no other.</summary>
    /// <param name="mode">Which.</param>
    /// <param name="isArriving">Whether the camera begins in the sky and comes down, rather than standing where it ends.</param>
    /// <returns>The scene.</returns>
    public TitleScene Show(GameMode mode, bool isArriving = false)
    {
        TitleScene shown = Find(mode);

        foreach (TitleScene scene in scenes.Values.Where(scene => scene != shown))
        {
            scene.Rest();
        }

        shown.Open(isArriving);
        return shown;
    }

    /// <summary>Puts every scene away.</summary>
    public void Rest()
    {
        foreach (TitleScene scene in scenes.Values)
        {
            scene.Rest();
        }
    }
}
