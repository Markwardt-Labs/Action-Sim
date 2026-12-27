#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>When a hero sprints, how it comes into a sprint and out of it, and how a sprint ends at the water.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SprintTests(Node testScene) : TestClass(testScene)
{
    private readonly InputButtons both = InputButtons.Guard | InputButtons.Sprint;
    private readonly float run = Tuning.RunSpeed;
    private readonly float sprint = Tuning.RunSpeed * Tuning.SprintPace;

    /// <summary>Holding the button while running sprints, without a dodge at the beginning and without a jump in the pace, and letting go returns to the run.</summary>
    [Test]
    public void HoldingSprints()
    {
        foreach (InputButtons button in new[] { both, InputButtons.Sprint })
        {
            (TestWorld test, Player player) = Stand();
            Go(test, player, InputButtons.None, 20);
            Pace(player).ShouldBe(run, 0.1f);
            float last = Pace(player);
            int ticks = 0;

            while (Pace(player) < sprint - 0.05f && ticks < 60)
            {
                Go(test, player, button);
                player.State.Action.ShouldBe(PlayerAction.Idle);
                (Pace(player) - last).ShouldBeInRange(0, 0.4f);
                last = Pace(player);
                ticks++;
            }

            ticks.ShouldBeInRange(8, 25);
            Go(test, player, button, 20);
            Pace(player).ShouldBe(sprint, 0.1f);
            Go(test, player, InputButtons.None);
            Pace(player).ShouldBeGreaterThan(run + 2);
            Go(test, player, InputButtons.None, 20);
            Pace(player).ShouldBe(run, 0.1f);
        }
    }

    /// <summary>A sprint is led around in a wider turn than a run, and one that is turned back on itself stops first.</summary>
    [Test]
    public void ASprintTurnsWide()
    {
        float Wide(InputButtons button)
        {
            (TestWorld test, Player player) = Stand();
            Go(test, player, button, 40);
            float from = player.State.Position.X;
            test.RunUntil(() => Heading.Flat(player.State.Velocity).Normalized().Dot(Vector3.Back) > 0.95f, 120, () => player.Input = PlayerInput.From(button, Vector3.Back)).ShouldBeTrue();
            Pace(player).ShouldBeGreaterThan(run * 0.8f);
            return player.State.Position.X - from;
        }

        Wide(InputButtons.Sprint).ShouldBeInRange(Wide(InputButtons.None) + 0.8f, 3.5f);
        (TestWorld test, Player player) = Stand();
        Go(test, player, both, 40);
        float before = player.State.Position.X;
        player.Input = PlayerInput.From(both, Vector3.Left);
        test.Run(40);
        player.State.Velocity.X.ShouldBeLessThan(-run);
        player.State.Position.X.ShouldBeLessThan(before);
    }

    /// <summary>With somebody to fight near, somebody locked on to or a blow just taken the same button dodges and nobody sprints, and it sprints again once that is over.</summary>
    [Test]
    public void NobodySprintsInAFight()
    {
        (TestWorld test, Player player) = Stand();
        Enemy mote = test.Spawn(EnemyKind.Mote, player.State.Position + new Vector3(4, 0, 0));
        mote.NextThink = int.MaxValue;
        Go(test, player, InputButtons.Sprint, 30);
        Pace(player).ShouldBeLessThan(run + 0.1f);
        (test, player) = Stand();
        mote = test.Spawn(EnemyKind.Mote, player.State.Position + new Vector3(4, 0, 0));
        mote.NextThink = int.MaxValue;
        Go(test, player, both);
        player.State.Action.ShouldBe(PlayerAction.Dodge);

        // Out of reach it only counts when it is locked on to.
        (test, player) = Stand();
        mote = test.Spawn(EnemyKind.Mote, player.State.Position + new Vector3(0, 0, 14));
        mote.NextThink = int.MaxValue;
        Go(test, player, both, 30);
        Pace(player).ShouldBeGreaterThan(run + 2);
        player.Input = PlayerInput.From(both, Vector3.Right, mote.Id);
        test.Run(30);
        Pace(player).ShouldBe(run, 0.1f);
        player.State.Action.ShouldBe(PlayerAction.Idle);

        // A blow is remembered for some seconds.
        (test, player) = Stand();
        test.World.Combat.StrikePlayer(player, new HitDefinition { Start = 0, End = 1, Power = 5 }, 5, 0, Vector3.Zero, player.State.Center);
        Go(test, player, InputButtons.Sprint, 40);
        Pace(player).ShouldBe(run, 0.1f);
        player.Input = default;
        test.Run(Tuning.FightTicks);
        test.Place(player, Start);
        Go(test, player, InputButtons.Sprint, 40);
        Pace(player).ShouldBe(sprint, 0.1f);
    }

    /// <summary>A fight that begins during a sprint eases it into the run. The button that is still held neither dodges nor guards by itself, and does both when pressed anew.</summary>
    [Test]
    public void AFightEndsASprint()
    {
        (TestWorld test, Player player) = Stand();
        Go(test, player, both, 40);
        player.State.FoughtTick = test.World.Tick;
        float last = Pace(player);

        for (int tick = 0; tick < 30; tick++)
        {
            Go(test, player, both);
            player.State.Action.ShouldBe(PlayerAction.Idle);
            (last - Pace(player)).ShouldBeLessThan(0.4f);
            last = Pace(player);
        }

        last.ShouldBe(run, 0.1f);
        player.Input = PlayerInput.From(both, default);
        test.Run(20);
        player.State.Action.ShouldBe(PlayerAction.Idle);
        player.Input = default;
        test.Run();
        player.Input = PlayerInput.From(both, default);
        test.Run();
        player.State.Action.ShouldBe(PlayerAction.Guard);
    }

    /// <summary>Outside of a fight the shared button guards whoever stands still and lets go of the guard for a sprint, while the one that only guards dodges out of a run and out of a sprint.</summary>
    [Test]
    public void TheButtonsKeepApart()
    {
        (TestWorld test, Player player) = Stand();
        player.Input = PlayerInput.From(both, default);
        test.Run(30);
        player.State.IsGuarding.ShouldBeTrue();
        Go(test, player, both, 40);
        player.State.Action.ShouldBe(PlayerAction.Idle);
        Pace(player).ShouldBe(sprint, 0.1f);
        Go(test, player, InputButtons.Guard);
        player.State.Action.ShouldBe(PlayerAction.Dodge);
        (test, player) = Stand();
        Go(test, player, InputButtons.None, 20);
        Go(test, player, InputButtons.Guard);
        player.State.Action.ShouldBe(PlayerAction.Dodge);
    }

    /// <summary>A jump keeps the pace of the sprint it was made from, also in its second half, and gives nobody a sprint who had none. Whoever carries something, or poles a punt, does not sprint.</summary>
    [Test]
    public void AJumpKeepsTheSprint()
    {
        (TestWorld test, Player player) = Stand();
        Go(test, player, InputButtons.Sprint, 40);
        Go(test, player, InputButtons.Sprint | InputButtons.Jump, 15);
        player.State.Grounded.ShouldBeFalse();
        Pace(player).ShouldBe(sprint, 0.1f);
        Go(test, player, InputButtons.Sprint, 2);
        Go(test, player, InputButtons.Sprint | InputButtons.Jump, 4);
        player.State.DoubleJumped.ShouldBeTrue();
        Pace(player).ShouldBe(sprint, 0.2f);
        (test, player) = Stand();
        Go(test, player, InputButtons.None, 20);
        Go(test, player, InputButtons.Sprint | InputButtons.Jump, 20);
        Pace(player).ShouldBeLessThan(run + 0.6f);

        (test, player) = Stand();
        player.State.Carry = PropKind.Basket;
        Go(test, player, both, 40);
        Pace(player).ShouldBe(run * Tuning.CarryPace, 0.1f);
    }

    /// <summary>A client that sprints, turns, jumps and stops predicts what the host makes of it without a single correction.</summary>
    [Test]
    public void ASprintIsPredicted()
    {
        TestGame game = new();
        game.Network.Delay = 0.06;
        float fastest = 0;
        GameClient client = game.Join("Ada", tick => tick < 90 ? default : PlayerInput.From((tick % 200 < 150 ? InputButtons.Sprint : InputButtons.None) | (tick % 400 < 200 ? InputButtons.Guard : InputButtons.None) | (tick % 170 < 12 ? InputButtons.Jump : InputButtons.None), new Vector3(MathF.Sin(tick * 0.016f), 0, MathF.Cos(tick * 0.016f))));
        game.Run(40);
        game.Server.World.Match.Phase = MatchPhase.Intro;
        game.Server.World.Match.PhaseEnd = int.MaxValue;
        game.Server.World.Clear();

        for (int tick = 0; tick < 1500; tick++)
        {
            game.Run(1);
            Player player = game.PlayerOf(client);
            fastest = MathF.Max(fastest, Pace(player));
        }

        fastest.ShouldBeInRange(sprint - 0.1f, Tuning.SlideSpeed + 0.1f);
        client.Prediction.ShouldNotBeNull().Corrections.ShouldBe(0);
    }

    /// <summary>Whoever walks or sprints down a shore, head on or at a slant, stops at the edge of the deep water without ever being thrown back, and slides along it.</summary>
    [Test]
    public void AShoreStopsEverybody()
    {
        Ground ground = Shore();

        foreach (float pace in new[] { 2, run, sprint })
        {
            foreach (float slant in new[] { 0, 0.5f, 1.1f, -0.8f })
            {
                Vector3 way = Vector3.Right.Rotated(Vector3.Up, slant);
                Vector3 place = new(-2, 0, 0);
                float farthest = place.X;

                for (int tick = 0; tick < 18 / (pace * SimTime.Delta); tick++)
                {
                    Vector3 next = ground.Move(place, place + (way * pace * SimTime.Delta), Tuning.PlayerRadius, Tuning.PlayerHeight, 0.5f, true, 0, true);
                    next.Y = ground.Floor(next, 0.5f);
                    ground.IsDeep(next).ShouldBeFalse($"{pace} at {slant}, tick {tick}: {next}");
                    Heading.FlatDistance(next, place).ShouldBeLessThan((pace * SimTime.Delta) + 0.01f, $"{pace} at {slant}, tick {tick}: {place} to {next}");
                    next.X.ShouldBeGreaterThan(farthest - 0.02f, $"{pace} at {slant}, tick {tick}");
                    farthest = MathF.Max(farthest, next.X);
                    place = next;
                }

                farthest.ShouldBeInRange(3.4f, 4.6f, $"{pace} at {slant}");
                (MathF.Abs(place.Z) > 2).ShouldBe(MathF.Abs(slant) > 0.3f, $"{pace} at {slant}: {place}");
            }
        }
    }

    /// <summary>A jump over deep water goes on where there is something to land on ahead, at a run and at a sprint, and ends at the water's edge where there is only more of it.</summary>
    [Test]
    public void JumpsNeedSomewhereToLand()
    {
        foreach (float pace in new[] { run, sprint })
        {
            foreach (float gap in new[] { 1.5f, 3, 4 })
            {
                Vector3 landed = Leap(Shore(gap), pace);
                landed.X.ShouldBeGreaterThan(4 + gap - 0.5f, $"{pace} over {gap}");
                landed.Y.ShouldBeGreaterThan(-0.5f, $"{pace} over {gap}");
            }

            Vector3 stopped = Leap(Shore(), pace);
            stopped.X.ShouldBeInRange(3, 4.6f, $"{pace}");
            stopped.Y.ShouldBeGreaterThan(-0.6f, $"{pace}");

            // Whoever overshoots what they could have landed on is held above it instead of being let out over the water behind.
            Vector3 held = Leap(Shore(2.5f, 1.4f), pace);
            held.X.ShouldBeInRange(6, 8.2f, $"{pace}");
            held.Y.ShouldBeGreaterThan(-0.5f, $"{pace}");
        }
    }

    private Vector3 Start => new(-9, 0, -14);

    private float Pace(Player player)
        => Heading.Flat(player.State.Velocity).Length();

    private void Go(TestWorld test, Player player, InputButtons buttons, int ticks = 1)
    {
        player.Input = PlayerInput.From(buttons, Vector3.Right);
        test.Run(ticks);
    }

    // The posts of the lobby are taken away, since practicing on them is a fight as well.
    private (TestWorld Test, Player Player) Stand()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.World.Clear();
        test.World.Match.PhaseEnd = int.MaxValue;
        test.Run();
        test.World.Enemies.ShouldBeEmpty();
        test.Place(player, Start, MathF.PI * 0.5f);
        return (test, player);
    }

    // A shore that slopes down into deep water at about four meters, with an island behind a gap if there is to be one.
    private Ground Shore(float? gap = null, float island = 9)
    {
        List<Solid> steps = [Box(-15, 15, 0), .. Enumerable.Range(0, 80).Select(step => Box((step * 0.125f) + 0.0625f, 0.0625f, -0.0125f * (step + 1) * (step < 32 ? 1 : 3)))];
        steps.AddRange(gap is { } wide ? [Box(4 + wide + (island * 0.5f), island * 0.5f, 0)] : []);
        return new Ground(null, steps, new Rect2(-30, -30, 60, 60), -0.5f, true, []);

        Solid Box(float middle, float half, float top)
            => new() { Middle = new Vector2(middle, 0), Half = new Vector2(half, 25), Yaw = 0, Bottom = -9, Top = top, Surface = Surface.Grass };
    }

    // Runs down to the water, jumps a little before it and flies as the motor would have it.
    private Vector3 Leap(Ground ground, float pace)
    {
        Vector3 place = new(0, 0, 0);
        float rise = 0;
        bool isGrounded = true;

        for (int tick = 0; tick < 240; tick++)
        {
            if (isGrounded && rise == 0 && place.X is > 3.2f and < 3.6f)
            {
                rise = Tuning.JumpSpeed;
                isGrounded = false;
            }

            rise -= isGrounded ? 0 : Tuning.Gravity * SimTime.Delta;
            Vector3 next = ground.Move(place, place + (new Vector3(place.X > 3.6f && isGrounded ? 0 : pace, rise, 0) * SimTime.Delta), Tuning.PlayerRadius, Tuning.PlayerHeight, isGrounded ? 0.5f : 0.25f, isGrounded, 0, true);
            float floor = ground.Floor(next with { Y = MathF.Max(next.Y, place.Y) }, 0.25f);
            isGrounded = isGrounded || next.Y <= floor;
            rise = isGrounded ? 0 : rise;
            place = isGrounded ? next with { Y = floor } : next;
        }

        isGrounded.ShouldBeTrue();
        return place;
    }
}
#endif
