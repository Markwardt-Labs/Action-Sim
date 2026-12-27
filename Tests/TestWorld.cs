namespace Markwardt.LingeringSky;

/// <summary>A world whose players the test drives directly, without any network.</summary>
internal sealed class TestWorld
{
    /// <summary>The game content.</summary>
    public static IGameContent Content { get; } = new GameContent();

    /// <summary>Makes a world.</summary>
    /// <param name="isQuiet">Whether the match is held still, so that nothing enters and nothing is restored on its own.</param>
    /// <param name="seed">The seed of everything left to chance.</param>
    /// <param name="journey">How far the story has come, or null for a match.</param>
    public TestWorld(bool isQuiet = true, uint seed = 7, JourneyRecord? journey = null)
    {
        World = new World(Content, seed, journey);

        if (isQuiet && journey is null)
        {
            Run(30);
            World.Match.Phase = MatchPhase.Intro;
            World.Match.PhaseEnd = int.MaxValue;
        }
    }

    /// <summary>The world under test.</summary>
    public World World { get; }

    /// <summary>Everything that has happened.</summary>
    public List<GameEvent> Events { get; } = [];

    /// <summary>The post in the middle of the lobby.</summary>
    public Enemy Post => World.Enemies.First(enemy => enemy.Definition.Kind == EnemyKind.Dummy);

    /// <summary>A blow that fells anything.</summary>
    public HitDefinition Deathblow { get; } = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };

    /// <summary>Adds a player.</summary>
    /// <param name="name">The player's name.</param>
    /// <returns>The player.</returns>
    public Player Join(string name = "Tester")
        => World.Add(name, Appearance.Plain) ?? throw new InvalidOperationException("The match is full.");

    /// <summary>Sets everyone who is there against everyone else, as a battle does in which everybody fights for themselves.</summary>
    public void Feud()
    {
        for (int index = 0; index < World.Players.Count; index++)
        {
            World.Players[index].State.Side = new Side(1, index + 1).Code;
        }
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="ticks">The number of ticks.</param>
    public void Run(int ticks = 1)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            World.Step();
            Events.AddRange(World.TakeEvents());
        }
    }

    /// <summary>Lets time pass until a player's move has come to one of its ticks, so that a test keeps up with a move whose timing is changed.</summary>
    /// <param name="player">The player, who performs a move.</param>
    /// <param name="moment">The tick of the move to wait for.</param>
    public void RunTo(Player player, Func<MoveDefinition, int> moment)
        => Run(player.State.ActionStart + moment(Content.Moves[(MoveId)player.State.Param]) - World.Tick);

    /// <summary>Fills the lobby and begins a battle.</summary>
    /// <param name="kind">The kind of battle.</param>
    /// <param name="players">How many players there are to be.</param>
    /// <param name="rules">What the leader sets beforehand.</param>
    /// <returns>The players, the leader first.</returns>
    public IReadOnlyList<Player> Begin(BattleKind kind, int players, params (RequestKind Kind, int Value)[] rules)
    {
        while (World.Players.Count < players)
        {
            Join($"Player {World.Players.Count + 1}");
        }

        foreach ((RequestKind rule, int value) in rules.Prepend((RequestKind.Battle, (int)kind)))
        {
            World.Director.Obey(World.Players[0], rule, value);
        }

        World.Director.Start(World.Match.Leader).ShouldBeTrue();
        return [.. World.Players];
    }

    /// <summary>Lets time pass until the battle is under way.</summary>
    public void RunToFight()
        => RunUntil(() => World.Match.Phase == MatchPhase.Fight, SimTime.Ticks(10)).ShouldBeTrue();

    /// <summary>Fells a player, whether they are safe or not.</summary>
    /// <param name="player">Who falls.</param>
    /// <param name="by">The player who gets the credit, or null for nobody.</param>
    public void Fell(Player player, Player? by = null)
    {
        player.State.SafeUntil = 0;
        World.Combat.StrikePlayer(player, Deathblow, Deathblow.Power, by?.Id ?? 0, player.State.Position + Vector3.Back, player.State.Center);
        player.State.IsAlive.ShouldBeFalse();
    }

    /// <summary>Lets time pass while a player holds an input.</summary>
    /// <param name="player">The player.</param>
    /// <param name="ticks">The number of ticks.</param>
    /// <param name="buttons">The buttons held.</param>
    /// <param name="wish">The direction pushed.</param>
    public void Hold(Player player, int ticks, InputButtons buttons = InputButtons.None, Vector3 wish = default)
    {
        player.Input = PlayerInput.From(buttons, wish);
        Run(ticks);
        player.Input = default;
    }

    /// <summary>Lets a player press buttons for one tick and let go for another.</summary>
    /// <param name="player">The player.</param>
    /// <param name="buttons">The buttons pressed.</param>
    /// <param name="wish">The direction pushed meanwhile.</param>
    public void Tap(Player player, InputButtons buttons, Vector3 wish = default)
    {
        Hold(player, 1, buttons, wish);
        Hold(player, 1, InputButtons.None, wish);
    }

    /// <summary>Lets a player choose a command from the menu.</summary>
    /// <param name="player">The player.</param>
    /// <param name="command">The command.</param>
    public void Order(Player player, CommandCode command)
    {
        player.Input = PlayerInput.From(InputButtons.None, default, 0, command);
        Run();
        player.Input = default;
    }

    /// <summary>Puts a player somewhere, standing still.</summary>
    /// <param name="player">The player.</param>
    /// <param name="position">Where.</param>
    /// <param name="yaw">The way the player faces.</param>
    public void Place(Player player, Vector3 position, float yaw = 0)
    {
        player.State.Position = position;
        player.State.Yaw = yaw;
        player.State.Velocity = Vector3.Zero;
        player.State.SafeUntil = 0;
    }

    /// <summary>Lets an enemy enter and waits until it can be struck.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="position">Where it enters.</param>
    /// <returns>The enemy.</returns>
    public Enemy Spawn(EnemyKind kind, Vector3 position)
    {
        Enemy enemy = World.SpawnEnemy(kind, position);
        Run(enemy.Definition.SpawnTicks + 1);
        return enemy;
    }

    /// <summary>Fells every enemy that can be struck.</summary>
    /// <param name="by">The player who gets the credit.</param>
    public void Slay(Player? by = null)
    {
        foreach (Enemy enemy in World.Enemies.ToArray())
        {
            if (enemy.Definition.IsFoe)
            {
                World.Combat.StrikeEnemy(enemy, Deathblow, Deathblow.Power, by, enemy.State.Position + Vector3.Back, enemy.Center);
            }
        }
    }

    /// <summary>Lets time pass until something is true.</summary>
    /// <param name="condition">What to wait for.</param>
    /// <param name="limit">The most ticks to wait.</param>
    /// <param name="each">What to do before every tick.</param>
    /// <returns>Whether it became true in time.</returns>
    public bool RunUntil(Func<bool> condition, int limit = 6000, Action? each = null)
    {
        for (int tick = 0; tick < limit && !condition(); tick++)
        {
            each?.Invoke();
            Run();
        }

        return condition();
    }
}
