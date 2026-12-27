namespace Markwardt.LingeringSky;

/// <summary>How state turns into the integers that travel and back.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class StateTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A state that was rounded to what travels comes back exactly as it was written.</summary>
    [Test]
    public void StatesRoundTrip()
    {
        PlayerState player = new()
        {
            Position = new Vector3(1.23456f, 7.891f, -3.3333f),
            Yaw = 2.5f,
            Action = PlayerAction.Cast,
            Param = 3,
            Velocity = new Vector3(-4.4444f, 9.99f, 0.123f),
            Health = 77,
            Form = FormId.Tide,
            Held = InputButtons.Attack | InputButtons.Guard,
            Reaction = ReactionKind.Clash,
            MoveYaw = -1.1f,
            Gliding = true
        };
        StateCodec<PlayerState>.Round(player);
        int[] values = StateCodec<PlayerState>.Write(player);
        values.Length.ShouldBe(StateCodec<PlayerState>.FieldCount);
        StateCodec<PlayerState>.Write(StateCodec<PlayerState>.Read(values)).ShouldBe(values);
        player.Position.X.ShouldBe(1.23456f, 1f / 128);
        (player.Position.X * 128).ShouldBe(MathF.Round(player.Position.X * 128), 0.001f);
        player.Yaw.ShouldBe(2.5f, MathF.Tau / FieldStream.AngleSteps);

        EnemyState enemy = new() { Kind = EnemyKind.Wisp, Position = new Vector3(3, 1.7f, 4), Yaw = -3, Health = 12, MaxHealth = 75, Action = EnemyAction.Windup, Attack = 1, Target = 2 };
        StateCodec<EnemyState>.Round(enemy);
        StateCodec<EnemyState>.Write(StateCodec<EnemyState>.Read(StateCodec<EnemyState>.Write(enemy))).ShouldBe(StateCodec<EnemyState>.Write(enemy));
    }

    /// <summary>Only a player has state that is kept from the other players.</summary>
    [Test]
    public void OnlyPlayersHavePrivateState()
    {
        StateCodec<PlayerState>.PublicCount.ShouldBeLessThan(StateCodec<PlayerState>.FieldCount);
        StateCodec<EnemyState>.PublicCount.ShouldBe(StateCodec<EnemyState>.FieldCount);
        StateCodec<ProjectileState>.PublicCount.ShouldBe(StateCodec<ProjectileState>.FieldCount);
        StateCodec<ZoneState>.PublicCount.ShouldBe(StateCodec<ZoneState>.FieldCount);
        StateCodec<OrbState>.PublicCount.ShouldBe(StateCodec<OrbState>.FieldCount);
        StateCodec<MatchState>.PublicCount.ShouldBe(StateCodec<MatchState>.FieldCount);
        StateCodec<PlayerState>.FieldCount.ShouldBeLessThanOrEqualTo(64);
    }

    /// <summary>An input is cleaned of anything a player could not have pressed.</summary>
    [Test]
    public void InputsAreSanitized()
    {
        PlayerInput input = new PlayerInput { Buttons = (InputButtons)255, MoveX = 9000, MoveZ = -9000, Target = -4, Command = (CommandCode)77 }.Sanitize();
        input.Buttons.ShouldBe(InputButtons.All);
        input.MoveX.ShouldBe(PlayerInput.MoveSteps);
        input.MoveZ.ShouldBe(-PlayerInput.MoveSteps);
        input.Target.ShouldBe(0);
        input.Command.ShouldBe(CommandCode.None);
        input.Wish.Length().ShouldBe(1, 0.001f);
        PlayerInput.From(InputButtons.Jump, new Vector3(3, 5, 0)).Wish.ShouldBe(Vector3.Right);
    }

    /// <summary>Headings wrap, turn the short way and face where they say.</summary>
    [Test]
    public void HeadingsTurnTheShortWay()
    {
        Heading.Forward(0).ShouldBe(Vector3.Back);
        Heading.Of(Vector3.Right).ShouldBe(MathF.PI / 2, 0.0001f);
        Heading.Wrap(MathF.Tau + 0.5f).ShouldBe(0.5f, 0.0001f);
        Heading.Turn(3, -3, 1).ShouldBe(Heading.Wrap(3 + (MathF.Tau - 6)), 0.0001f);
        Heading.Turn(0, 1, 0.25f).ShouldBe(0.25f, 0.0001f);
        Heading.Right(0).Dot(Heading.Forward(0)).ShouldBe(0, 0.0001f);
    }
}
