namespace Markwardt.LingeringSky;

/// <summary>
/// The real screen of a match on a network that only exists in memory, for the tests that play it with the hands of a player and
/// read back what the display writes.
/// </summary>
/// <param name="scene">The scene the tests run in.</param>
internal sealed class Playhouse(Node scene)
{
    private readonly List<Node> shown = [];
    private Screens? screens;

    /// <summary>What the game builds when it starts.</summary>
    public Backstage Backstage { get; } = new();

    /// <summary>Knows the match everyone is sent to.</summary>
    public SimulatedMatchmaker Matchmaker { get; } = new();

    /// <summary>Lets frames pass and presses keys.</summary>
    public SceneDriver Driver { get; } = new(scene);

    /// <summary>What the engine complains about.</summary>
    public ErrorWatch Watch { get; } = new();

    /// <summary>Makes the screens.</summary>
    public Screens Screens => screens ?? throw new InvalidOperationException("The screens were not built.");

    /// <summary>Knows what was written.</summary>
    public RecordingUi Ui => Backstage.Ui;

    /// <summary>The match and everyone in it.</summary>
    public TestGame Game => Matchmaker.Game;

    /// <summary>The world as the host has it.</summary>
    public World Hosted => Matchmaker.Game.Server.World;

    /// <summary>Builds what makes the screens, as the game does when it starts, and begins to listen for errors.</summary>
    public void Build()
    {
        screens = Backstage.Screens(Matchmaker);
        scene.AddChild(screens.Sounds);
        scene.AddChild(screens.Titles);
        OS.AddLogger(Watch);
    }

    /// <summary>Takes down what plays the sounds, a moment after they have stopped, as the game does when it ends.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    public async Task Clear()
    {
        OS.RemoveLogger(Watch);
        Screens.Sounds.Hush();
        await Driver.Wait(0.2);
        Screens.Sounds.QueueFree();
        Screens.Titles.QueueFree();
    }

    /// <summary>Lets go of every key and takes down whatever a test that failed has left standing, which would go on drawing and listening.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    public async Task Strike()
    {
        await Driver.LetGo();

        foreach (Node node in shown.Where(GodotObject.IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        shown.Clear();
        Driver.EachFrame = null;
        Ui.Filling = null;
        await Driver.Frames(2);
    }

    /// <summary>Puts something on the stage, which is taken down again after the test at the latest.</summary>
    /// <typeparam name="T">What kind of node it is.</typeparam>
    /// <param name="node">The node.</param>
    /// <returns>The node.</returns>
    public T Show<T>(T node)
        where T : Node
    {
        shown.Add(node);
        scene.AddChild(node);
        return node;
    }

    /// <summary>Takes something down.</summary>
    /// <param name="node">The node.</param>
    /// <returns>A task that ends once it is gone, with nothing to complain about.</returns>
    public async Task Leave(Node node)
    {
        await Driver.LetGo();
        shown.Remove(node);
        scene.RemoveChild(node);
        node.QueueFree();
        await Driver.Frames(2);
        Driver.EachFrame = null;
        Watch.Found.ShouldBeEmpty();
    }

    /// <summary>Enters the match as a player named Ada, and lets it go on in step with real time.</summary>
    /// <param name="hero">What the player's hero brings, or null for a new one.</param>
    /// <returns>The screen, once the player is in.</returns>
    public async Task<GameScreen> Enter(HeroRecord? hero = null)
    {
        Watch.Found.Clear();
        GameScreen screen = Show(Screens.Game(Matchmaker.Join(Matchmaker.Game.Host, "Ada", Appearance.Plain.With(LookPart.Outfit, 1), hero)));
        Driver.EachFrame = Game.KeepPace;
        (await Reads("Reaching the host")).ShouldBeTrue();
        (await Driver.Until(() => screen.Client.Status == ClientStatus.Playing && screen.World.Self is not null)).ShouldBeTrue();
        await Driver.Frames(3);
        return screen;
    }

    /// <summary>Finds the only node of its kind on a screen.</summary>
    /// <typeparam name="T">The kind.</typeparam>
    /// <param name="screen">The screen.</param>
    /// <returns>The node.</returns>
    public T Find<T>(Node screen)
        where T : Node
        => Driver.Below(screen).OfType<T>().Single();

    /// <summary>Lists what the display writes right now.</summary>
    /// <returns>Everything written on the next frames.</returns>
    public async Task<List<string>> Shown()
    {
        Ui.Written.Clear();
        await Driver.Frames(2);
        return Ui.Written;
    }

    /// <summary>Waits until the display writes something that contains a text, and leaves what it wrote on that frame to be looked at.</summary>
    /// <param name="text">The text.</param>
    /// <param name="seconds">The longest to wait.</param>
    /// <returns>Whether it was written in time.</returns>
    public async Task<bool> Reads(string text, double seconds = 5)
    {
        Stopwatch time = Stopwatch.StartNew();

        do
        {
            Ui.Written.Clear();
            await Driver.Frames();

            if (Ui.Written.Any(written => written.Contains(text, StringComparison.Ordinal)))
            {
                return true;
            }
        }
        while (time.Elapsed.TotalSeconds < seconds * Driver.Patience);

        return false;
    }
}
