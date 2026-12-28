namespace Markwardt.LingeringSky;

/// <summary>What a match or the story happens in front of: an arena under its sky, or the places of the story, each built beside the game before the picture comes back.</summary>
/// <param name="kit">The shapes and materials.</param>
/// <param name="views">Makes the places.</param>
/// <param name="places">The plans of the places.</param>
internal sealed partial class Backdrop(IModelKit kit, IWorldViews views, PlaceBook places) : Node3D
{
    private readonly Dictionary<SceneId, SceneView> scenes = [];
    private Atmosphere? dusk;
    private ArenaView? arena;
    private StorySky? sky;
    private SceneId shown;

    /// <summary>Whether everything of the place that is shown is there.</summary>
    public bool IsReady => sky is null ? arena is not null : scenes.TryGetValue(shown, out SceneView? scene) && scene.IsReady;

    /// <summary>The ground of the place that is shown, or null in an arena, which is open to all sides.</summary>
    public Ground? Ground => sky is null ? null : places.Ground(shown);

    /// <summary>The room that is shown, or null in the open.</summary>
    public Aabb? Room => sky is null ? null : places.Plan(shown)?.Room;

    /// <summary>Tells whether everything of a place is there, shown or not.</summary>
    /// <param name="id">Which place.</param>
    /// <returns>Whether it is.</returns>
    public bool IsBuilt(SceneId id)
        => scenes.TryGetValue(id, out SceneView? scene) && scene.IsReady;

    /// <summary>Shows an arena.</summary>
    /// <param name="definition">Which one.</param>
    /// <returns>What is seen of it.</returns>
    public ArenaView ShowArena(ArenaDefinition definition)
    {
        if (arena?.Scene == definition.Scene)
        {
            return arena;
        }

        if (dusk is null)
        {
            Clear();
            Part(Vector3.Zero, Vector4.Zero);
            dusk = views.Dusk();
            AddChild(dusk);
        }

        arena?.QueueFree();
        arena = new ArenaView(kit, definition);
        AddChild(arena);
        return arena;
    }

    /// <summary>Has a place built before the story comes to it.</summary>
    /// <param name="id">Which place.</param>
    public void Prepare(SceneId id)
        => Find(id).Visible = id == shown && sky is not null;

    /// <summary>Shows the place the story is in.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    /// <param name="focus">What the camera is on, with how wide that is as the fourth number.</param>
    public void Show(StoryState story, float tick, float step, Vector3 eye, Vector4 focus)
    {
        // Until the story has begun it is nowhere yet.
        if (places.Plan(story.Scene) is null)
        {
            return;
        }

        ShowSky(story, tick, step, eye);
        shown = story.Scene;

        foreach (SceneId ahead in Ahead(story))
        {
            Find(ahead);
        }

        // The town comes back again and again and takes the longest to build, so it is kept.
        foreach (SceneId gone in scenes.Keys.Where(id => id != shown && id != SceneId.Town && !Ahead(story).Contains(id)).ToArray())
        {
            scenes[gone].QueueFree();
            scenes.Remove(gone);
        }

        foreach ((SceneId id, SceneView view) in scenes)
        {
            view.Visible = id == shown;
        }

        SceneView scene = Find(shown);
        scene.Show(story, tick, step, eye);
        Part(eye, focus);
    }

    /// <summary>Shows no more than the sky over the place the story is in, as long as nothing else is known of the place.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    public void ShowSky(StoryState story, float tick, float step, Vector3 eye)
    {
        if (sky is null)
        {
            // Only an arena goes, not a place that is being built ahead of time.
            if (dusk is not null)
            {
                Clear();
            }

            sky = views.Sky();
            AddChild(sky);
        }

        sky.Show(story, tick, step, eye);
    }

    /// <summary>Takes the sky of the story down for another scene to put up its own, and keeps the places for when they are shown again.</summary>
    public void Rest()
    {
        if (sky is not null)
        {
            // Taken out at once, since the engine only knows one sky at a time.
            RemoveChild(sky);
            sky.QueueFree();
            sky = null;
        }

        Part(Vector3.Zero, Vector4.Zero);
    }

    /// <inheritdoc />
    public override void _ExitTree()
        => Part(Vector3.Zero, Vector4.Zero);

    // Whatever stands between the camera and what it is on parts, so that nothing hides it. All shaders of places and pieces ask for the same two numbers.
    private void Part(Vector3 eye, Vector4 focus)
    {
        RenderingServer.GlobalShaderParameterSet("eye_place", eye);
        RenderingServer.GlobalShaderParameterSet("eye_goal", focus);
    }

    // The places the party may go to next, which are built while it is still where it is.
    private IReadOnlyList<SceneId> Ahead(StoryState story)
        => story.Beat switch
        {
            StoryBeat.Defeat or StoryBeat.Halt => [SceneId.FoldedPlanks, SceneId.DryMere, SceneId.LongRise],
            StoryBeat.FoldedPlanks or StoryBeat.DryMere or StoryBeat.LongRise => [SceneId.Town],
            StoryBeat.Magpie or StoryBeat.Departure => [SceneId.Train],
            _ => []
        };

    private SceneView Find(SceneId id)
    {
        if (!scenes.TryGetValue(id, out SceneView? scene))
        {
            scene = views.Scene(places.Plan(id)!);
            scenes.Add(id, scene);
            AddChild(scene);
        }

        return scene;
    }

    private void Clear()
    {
        foreach (SceneView scene in scenes.Values)
        {
            scene.QueueFree();
        }

        sky?.QueueFree();
        dusk?.QueueFree();
        arena?.QueueFree();
        sky = null;
        dusk = null;
        arena = null;
        scenes.Clear();
    }
}
