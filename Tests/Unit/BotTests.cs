namespace Markwardt.LingeringSky;

/// <summary>The bots that play heroes in scripted scenarios and fill a match.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class BotTests(Node testScene) : TestClass(testScene)
{
    private readonly TargetInfo far = new(21, false, new Vector3(0, 1, -10), 2, "Far", 10, 10, 1, true);
    private readonly TargetInfo near = new(22, false, new Vector3(6, 1, 0), 2, "Near", 10, 10, 1, true);
    private readonly TargetInfo rival = new(3, true, new Vector3(3, 1, 0), Tuning.PlayerHeight, "Rival", 10, 10, 1, false);

    /// <summary>A bot that is in no match yet, has fallen or is told to wait gives nothing but the command wanted of it, once.</summary>
    [Test]
    public void ABotWithNothingToDoStandsStill()
    {
        BotInput bot = new(1) { Wanted = CommandCode.Flare };
        PlayerInput first = bot.Sample();
        first.ShouldBe(PlayerInput.From(InputButtons.None, Vector3.Zero, 0, CommandCode.Flare));
        bot.Sample().ShouldBe(default);

        bot.World = Sight(new PlayerState { Action = PlayerAction.Fallen }, Vector3.Zero, near);
        bot.Sample().ShouldBe(default);

        bot.World = Sight(new PlayerState(), Vector3.Zero, near);
        bot.IsIdle = true;
        bot.Wanted = CommandCode.Tonic;
        bot.Sample().ShouldBe(PlayerInput.From(InputButtons.None, Vector3.Zero, 0, CommandCode.Tonic));
    }

    /// <summary>A bot goes for a rival who is the only one there, as in a bout, and not for one it is told to spare.</summary>
    [Test]
    public void ABotFightsItsRival()
    {
        BotInput bot = new(3) { World = Sight(new PlayerState(), Vector3.Zero, rival) };
        bot.Sample().Target.ShouldBe(rival.Id);
        bot.FightsPlayers = false;
        bot.Sample().Target.ShouldBe(0);
    }

    /// <summary>A bot runs at the nearest monster, locks on to it and strikes when it is in reach, and takes a rival only when one is clearly nearer and it may.</summary>
    [Test]
    public void ABotGoesForWhoeverIsNearest()
    {
        BotInput bot = new(1) { World = Sight(new PlayerState(), Vector3.Zero, far, near, rival) };
        List<PlayerInput> inputs = [.. Enumerable.Range(0, 30).Select(_ => bot.Sample())];
        inputs.ShouldAllBe(input => input.Target == near.Id);
        inputs.Count(input => input.Wish.X > 0.9f).ShouldBeGreaterThan(20);
        inputs.ShouldContain(input => input.Buttons.HasFlag(InputButtons.Attack));

        TargetInfo close = rival with { Center = new Vector3(1, 1, 0) };
        bot.World = Sight(new PlayerState(), Vector3.Zero, far, near, close);
        bot.Sample().Target.ShouldBe(rival.Id);
        bot.FightsPlayers = false;
        bot.Sample().Target.ShouldBe(near.Id);

        // Next to its target it stops running.
        bot.World = Sight(new PlayerState(), new Vector3(5, 0, 0), near);
        List<PlayerInput> beside = [.. Enumerable.Range(0, 30).Select(_ => bot.Sample())];
        beside.ShouldAllBe(input => input.Wish == Vector3.Zero && input.Target == near.Id);
    }

    /// <summary>A bot answers a reaction it is offered, jumps at what is above it and walks back to the middle when nobody is left.</summary>
    [Test]
    public void ABotReactsJumpsAndComesBack()
    {
        BotInput bot = new(4) { World = Sight(new PlayerState { Reaction = ReactionKind.Vault }, Vector3.Zero, near) };
        bot.Sample().Buttons.HasFlag(InputButtons.Reaction).ShouldBeTrue();

        bot.World = Sight(new PlayerState(), Vector3.Zero, near with { Center = new Vector3(2, 6, 0) });
        List<PlayerInput> below = [.. Enumerable.Range(0, 60).Select(_ => bot.Sample())];
        below.Count(input => input.Buttons.HasFlag(InputButtons.Jump)).ShouldBeInRange(6, 30);

        bot.World = Sight(new PlayerState(), new Vector3(10, 0, 0));
        PlayerInput home = bot.Sample();
        home.Wish.X.ShouldBeLessThan(-0.9f);
        home.Target.ShouldBe(0);
        bot.World = Sight(new PlayerState(), new Vector3(2, 0, 0));
        bot.Sample().Wish.ShouldBe(Vector3.Zero);
    }

    private FakeSight Sight(PlayerState self, Vector3 place, params TargetInfo[] targets)
        => new(self, place, targets);
}
