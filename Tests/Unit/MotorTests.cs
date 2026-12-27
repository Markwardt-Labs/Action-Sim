namespace Markwardt.LingeringSky;

/// <summary>How a player moves and what the buttons start.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class MotorTests(Node testScene) : TestClass(testScene)
{
    private readonly Vector3 open = new(0, 0, -15);

    /// <summary>Pushing a direction runs that way.</summary>
    [Test]
    public void PushingRunsThatWay()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Hold(player, 60, wish: Vector3.Right);
        player.State.Position.X.ShouldBeGreaterThan(5);
        player.State.Position.Z.ShouldBe(open.Z, 0.05f);
        Heading.Forward(player.State.Yaw).Dot(Vector3.Right).ShouldBeGreaterThan(0.99f);
    }

    /// <summary>The plaza has an edge that cannot be crossed.</summary>
    [Test]
    public void ThePlazaHasAnEdge()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Hold(player, 600, wish: Vector3.Right);
        Heading.Flat(player.State.Position).Length().ShouldBeLessThanOrEqualTo(Tuning.ArenaRadius);
    }

    /// <summary>A jump leaves the ground and comes back to it.</summary>
    [Test]
    public void AJumpComesBackDown()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Hold(player, 12, InputButtons.Jump);
        player.State.Grounded.ShouldBeFalse();
        player.State.Position.Y.ShouldBeGreaterThan(1);
        test.Run(120);
        player.State.Grounded.ShouldBeTrue();
        player.State.Position.Y.ShouldBe(0);
    }

    /// <summary>Letting go of the jump early makes it lower.</summary>
    [Test]
    public void AShortPressJumpsLower()
    {
        float Peak(int held)
        {
            TestWorld test = new();
            Player player = test.Join();
            test.Place(player, open);
            float peak = 0;
            player.Input = PlayerInput.From(InputButtons.Jump, default);

            for (int tick = 0; tick < 90; tick++)
            {
                if (tick == held)
                {
                    player.Input = default;
                }

                test.Run();
                peak = MathF.Max(peak, player.State.Position.Y);
            }

            return peak;
        }

        Peak(3).ShouldBeLessThan(Peak(40) - 0.5f);
    }

    /// <summary>A second jump in the air is allowed once, and holding it glides.</summary>
    [Test]
    public void ASecondJumpGlides()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Hold(player, 14, InputButtons.Jump);
        test.Run(4);
        test.Hold(player, 2, InputButtons.Jump);
        player.State.DoubleJumped.ShouldBeTrue();
        test.Run(3);
        player.Input = PlayerInput.From(InputButtons.Jump, Vector3.Right);
        test.RunUntil(() => player.State.Gliding, 120).ShouldBeTrue();
        float height = player.State.Position.Y;
        test.Run(30);
        (height - player.State.Position.Y).ShouldBeLessThan(1.2f);
        player.Input = default;
        test.RunUntil(() => player.State.Grounded, 300).ShouldBeTrue();
        player.State.Gliding.ShouldBeFalse();
        player.State.DoubleJumped.ShouldBeFalse();
    }

    /// <summary>Attacks chain into each other and end in a finisher, after which the chain starts over.</summary>
    [Test]
    public void AttacksChainIntoAFinisher()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        List<MoveId> moves = [];

        for (int press = 0; press < 5; press++)
        {
            test.Tap(player, InputButtons.Attack);
            moves.Add((MoveId)player.State.Param);
            test.RunTo(player, move => move.Cancel);
        }

        moves.ShouldBe([MoveId.Slash1, MoveId.Slash2, MoveId.Slash3, MoveId.BreakFinish, MoveId.Slash1]);
    }

    /// <summary>A chain can still be continued for a moment after an attack, and starts over once that has passed.</summary>
    [Test]
    public void AChainLapses()
    {
        foreach ((int late, MoveId next) in new[] { (-1, MoveId.Slash2), (0, MoveId.Slash1) })
        {
            TestWorld test = new();
            Player player = test.Join();
            test.Place(player, open);
            test.Tap(player, InputButtons.Attack);
            test.RunTo(player, move => move.Duration + Tuning.ComboTicks + late);
            player.State.Action.ShouldBe(PlayerAction.Idle);
            test.Tap(player, InputButtons.Attack);
            ((MoveId)player.State.Param).ShouldBe(next);
        }
    }

    /// <summary>A press that comes a little too early is remembered, and the next attack begins as soon as the one before lets go.</summary>
    [Test]
    public void AnEarlyPressIsRemembered()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Tap(player, InputButtons.Attack);
        int first = player.State.ActionStart;
        MoveDefinition slash = TestWorld.Content.Moves[MoveId.Slash1];
        test.RunTo(player, move => move.Cancel - Tuning.BufferTicks);
        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Slash1);
        test.Run(slash.Duration);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Slash2);
        player.State.ActionStart.ShouldBe(first + slash.Cancel);
    }

    /// <summary>In the air the chain is the aerial one, and each of its attacks is a small hop: it rises, is back where it began when the next one may follow, and sinks if none does.</summary>
    [Test]
    public void AirAttacksHop()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Hold(player, 16, InputButtons.Jump);
        float height = player.State.Position.Y;
        List<MoveId> moves = [];

        for (int press = 0; press < 2; press++)
        {
            test.Tap(player, InputButtons.Attack);
            moves.Add((MoveId)player.State.Param);
            test.RunTo(player, move => move.Cancel / 2);
            player.State.Position.Y.ShouldBeInRange(height + 0.12f, height + 0.6f);
            test.RunTo(player, move => move.Cancel);
            player.State.Position.Y.ShouldBe(height, 0.12f);
        }

        moves.ShouldBe([MoveId.Air1, MoveId.Air2]);
        test.RunTo(player, move => move.Duration);
        player.State.Position.Y.ShouldBeLessThan(height - 0.5f);
        test.RunUntil(() => player.State.Grounded, 60).ShouldBeTrue();
    }

    /// <summary>Whoever fights from above a target that stands on the ground stays above it: the blade reaches down, and no attack sets the player on the ground.</summary>
    [Test]
    public void AirAttacksStayAbove()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, test.Post.State.Position + new Vector3(0, 0, -2.4f));
        test.Hold(player, 14, InputButtons.Jump);

        for (int press = 0; press < 3; press++)
        {
            int health = test.Post.State.Health;
            test.Tap(player, InputButtons.Attack);
            test.RunTo(player, move => move.Cancel);
            player.State.Grounded.ShouldBeFalse();
            player.State.Position.Y.ShouldBeGreaterThan(0.5f);
            test.Post.State.Health.ShouldBeLessThan(health);
        }
    }

    /// <summary>A far target is closed in on with a rush.</summary>
    [Test]
    public void AFarTargetIsRushed()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -7));
        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Rush);
        test.RunTo(player, move => move.LungeEnd);
        Heading.FlatDistance(player.State.Position, test.Post.State.Position).ShouldBeLessThan(2.2f);
    }

    /// <summary>The guard button guards when standing still and rolls when a direction is pushed.</summary>
    [Test]
    public void GuardOrRoll()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Tap(player, InputButtons.Guard);
        player.State.Action.ShouldBe(PlayerAction.Guard);
        test.Run(Tuning.GuardFreshTicks + Tuning.GuardLowerTicks + 1);
        player.State.Action.ShouldBe(PlayerAction.Idle);
        test.Tap(player, InputButtons.Guard, Vector3.Right);
        player.State.Action.ShouldBe(PlayerAction.Dodge);
        test.Run(Tuning.DodgeTicks + 2);
        player.State.Position.X.ShouldBeGreaterThan(2.5f);
    }

    /// <summary>A step with a tool goes to any side and leaves the hero facing where it did: a target it is locked on to, or else what it looked at before the direction was pressed. Whoever sees the hero is told to which side it went.</summary>
    [Test]
    public void AStepAsideKeepsItsFacing()
    {
        foreach (WeaponId weapon in new[] { WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            for (int side = 0; side < 8; side++)
            {
                foreach ((bool isLocked, int before) in new[] { (false, 0), (false, 5), (true, 0), (true, 18) })
                {
                    string name = $"{weapon} to {side}, locked {isLocked}, pressed {before} before";
                    float aim = Heading.Wrap(side * MathF.PI / 4);
                    TestWorld test = new();
                    Player player = test.Join();
                    test.Place(player, open);
                    player.State.Kit |= Kit.Knife | Kit.Pole | Kit.Mallet;
                    player.State.Weapon = weapon;
                    int target = isLocked ? test.Post.Id : 0;
                    float facing = isLocked ? Heading.Of(Heading.Toward(player.State.Position, test.Post.State.Position, Vector3.Back)) : 0.4f;
                    player.State.Yaw = facing;
                    Vector3 way = Heading.Forward(facing + aim);
                    Push(before, InputButtons.None);
                    Vector3 from = player.State.Position;
                    facing = isLocked ? Heading.Of(Heading.Toward(from, test.Post.State.Position, Vector3.Back)) : facing;
                    Push(1, InputButtons.Guard);
                    player.State.Action.ShouldBe(PlayerAction.Dodge, name);
                    MathF.Abs(Heading.Wrap(player.State.StepAim - Heading.Wrap(Heading.Of(way) - facing))).ShouldBeLessThan(0.06f, name);
                    player.Input = default;
                    test.Run(TestWorld.Content.Weapons[weapon].StepTicks - 3);
                    Vector3 gone = Heading.Flat(player.State.Position - from);
                    gone.Length().ShouldBeInRange(1.6f, 4.8f, $"{name}: {from} to {player.State.Position}");
                    gone.Normalized().Dot(way).ShouldBeGreaterThan(0.97f, $"{name}: {from} to {player.State.Position}, {way}");
                    MathF.Abs(Heading.Wrap(player.State.Yaw - facing)).ShouldBeLessThan(0.1f, name);

                    void Push(int ticks, InputButtons buttons)
                    {
                        for (int tick = 0; tick < ticks; tick++)
                        {
                            player.Input = PlayerInput.From(buttons, way) with { Target = target };
                            test.Run();
                        }
                    }
                }
            }
        }
    }

    /// <summary>After a step aside there is a short rest before the next, however fast the button is hammered, while a press at its very end is still remembered.</summary>
    [Test]
    public void StepsAsideNeedARest()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        int length = TestWorld.Content.Weapons[player.State.Wielded].StepTicks;
        List<int> starts = [];

        for (int tick = 0; tick < 4 * (length + Tuning.DodgeRestTicks); tick++)
        {
            player.Input = PlayerInput.From(tick % 2 == 0 ? InputButtons.Guard : InputButtons.None, tick / 60 % 2 == 0 ? Vector3.Right : Vector3.Left);
            test.Run();

            if (player.State.Action == PlayerAction.Dodge && !starts.Contains(player.State.ActionStart))
            {
                starts.Add(player.State.ActionStart);
            }
        }

        starts.Count.ShouldBeInRange(3, 4);
        starts.Zip(starts.Skip(1), (first, second) => second - first).ShouldAllBe(gap => gap >= length + Tuning.DodgeRestTicks);
        player.Input = default;
        test.Run(Tuning.DodgeRestTicks + length);
        test.Hold(player, 2, InputButtons.None, Vector3.Right);
        test.Hold(player, 1, InputButtons.Guard, Vector3.Right);
        player.State.Action.ShouldBe(PlayerAction.Dodge);
    }

    /// <summary>A spell costs magic and takes effect a moment later.</summary>
    [Test]
    public void ASpellCostsMagic()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        test.Order(player, CommandCode.Flare);
        player.State.Action.ShouldBe(PlayerAction.Cast);
        player.State.Magic.ShouldBe(Tuning.MaxMagic - TestWorld.Content.Spells[SpellId.Flare].Cost);
        test.Run(TestWorld.Content.Spells[SpellId.Flare].Release + 1);
        test.World.Zones.ShouldContain(zone => zone.State.Kind == ZoneKind.FlareRing && zone.State.Owner == player.Id);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Cast && happened.Source == player.Id);
    }

    /// <summary>Spending the last of the magic starts a recharge, during which nothing can be cast.</summary>
    [Test]
    public void EmptyMagicRecharges()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        player.State.Health = 10;
        test.Order(player, CommandCode.Mend);
        player.State.Magic.ShouldBe(0);
        player.State.IsCharging.ShouldBeTrue();
        test.Run(60);
        player.State.Health.ShouldBeGreaterThan(60);
        test.Order(player, CommandCode.Flare);
        player.State.Action.ShouldNotBe(PlayerAction.Cast);
        test.Run(Tuning.MagicChargeTicks);
        player.State.Magic.ShouldBe(Tuning.MaxMagic);
        player.State.IsCharging.ShouldBeFalse();
    }

    /// <summary>A form costs surge, lasts a while, and the ember form cannot cast.</summary>
    [Test]
    public void AFormCostsSurge()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        FormDefinition ember = TestWorld.Content.Forms[FormId.Ember];
        player.State.Surge = ember.Cost - 1;
        test.Order(player, CommandCode.Ember);
        player.State.Action.ShouldNotBe(PlayerAction.Transform);
        player.State.Surge = ember.Cost + 20;
        player.State.Health = 30;
        test.Order(player, CommandCode.Ember);
        player.State.Action.ShouldBe(PlayerAction.Transform);
        player.State.Surge.ShouldBe(20);
        test.Run(Tuning.TransformTicks + 2);
        player.State.Form.ShouldBe(FormId.Ember);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Order(player, CommandCode.Flare);
        player.State.Action.ShouldNotBe(PlayerAction.Cast);
        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Twin1);
        test.Run(ember.Duration);
        player.State.Form.ShouldBe(FormId.Base);
    }

    /// <summary>Items restore what they say, and run out.</summary>
    [Test]
    public void ItemsRestoreAndRunOut()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);

        for (int used = 0; used < Tuning.Tonics + 1; used++)
        {
            player.State.Health = 20;
            test.Order(player, CommandCode.Tonic);
            test.Run(Tuning.ItemTicks + 2);
            player.State.Health.ShouldBe(used < Tuning.Tonics ? 20 + Tuning.TonicHealth : 20);
        }

        player.State.Tonics.ShouldBe(0);
    }

    /// <summary>Everyone is moved by how the tick before left the others, so two who run into each other end up alike, whoever joined first.</summary>
    [Test]
    public void PlayersMeetOnEqualTerms()
    {
        TestWorld test = new();
        Player first = test.Join("First");
        Player second = test.Join("Second");
        test.Place(first, new Vector3(-3, 0, -10), Heading.Of(Vector3.Right));
        test.Place(second, new Vector3(3, 0, -10), Heading.Of(Vector3.Left));
        first.Input = PlayerInput.From(InputButtons.None, Vector3.Right);
        second.Input = PlayerInput.From(InputButtons.None, Vector3.Left);

        float least = Tuning.PlayerRadius * 2;

        for (int tick = 0; tick < 90; tick++)
        {
            float before = first.State.Position.X;
            test.Run();
            first.State.Position.X.ShouldBe(-second.State.Position.X, 0.0001f);
            first.State.Velocity.X.ShouldBe(-second.State.Velocity.X, 0.0001f);

            // They may touch a little too closely for a tick when they meet, but neither is thrown back and forth after that.
            (second.State.Position.X - first.State.Position.X).ShouldBeGreaterThan(least - 0.13f);

            if (tick > 60)
            {
                first.State.Position.X.ShouldBe(before, 0.0001f);
            }
        }

        (second.State.Position.X - first.State.Position.X).ShouldBe(least, 0.03f);
        first.State.Position.Z.ShouldBe(-10, 0.02f);

        // One who stands still is not shoved along by one who pushes.
        second.Input = default;
        test.Run(40);
        float held = second.State.Position.X;
        test.Run(40);
        second.State.Position.X.ShouldBe(held, 0.0001f);
        (second.State.Position.X - first.State.Position.X).ShouldBe(least, 0.03f);
    }

    /// <summary>The same inputs always give the same result, down to the last bit that travels.</summary>
    [Test]
    public void TheMotorIsDeterministic()
    {
        int[] Play()
        {
            PlayerMotor motor = new(TestWorld.Content);
            PlayerState state = new();
            Random random = new(11);
            BodyInfo[] bodies = [new(20, BodyKind.Enemy, new Vector3(2, 0, 3), 0.5f, 1.7f)];

            for (int tick = 1; tick <= 900; tick++)
            {
                InputButtons buttons = (InputButtons)random.Next(16);
                Vector3 wish = new(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f);
                CommandCode command = random.Next(40) == 0 ? (CommandCode)random.Next(1, 7) : CommandCode.None;
                motor.Step(state, PlayerInput.From(random.Next(3) == 0 ? buttons : InputButtons.None, wish * 2, 0, command), tick, bodies);
            }

            return StateCodec<PlayerState>.Write(state);
        }

        Play().ShouldBe(Play());
    }
}
