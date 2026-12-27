#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>What a guard does for as long as it is held, what wears it down and what comes of one that breaks.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class GuardTests(Node testScene) : TestClass(testScene)
{
    private readonly Vector3 open = new(0, 0, -15);
    private readonly HitDefinition light = new() { Start = 0, End = 1, Power = 8, Push = 3, Stun = 16 };
    private readonly HitDefinition heavy = new() { Start = 0, End = 1, Power = 18, Push = 3, Stun = 20 };

    /// <summary>A guard stands from its first tick for as long as the button is held and is lowered soon after it is let go, while the shortest press still gives all of its first moments.</summary>
    [Test]
    public void AGuardStandsWhileItIsHeld()
    {
        (TestWorld test, Player player) = Stand();
        player.Input = PlayerInput.From(InputButtons.Guard, default);
        test.Run();
        player.State.IsGuarding.ShouldBeTrue();
        Strike(test, player, light).ShouldBe(StrikeOutcome.Parried);
        test.Run(600);
        player.State.IsGuarding.ShouldBeTrue();
        Strike(test, player, light).ShouldBe(StrikeOutcome.Guarded);
        player.Input = default;
        test.Run();
        player.State.Action.ShouldBe(PlayerAction.Guard);
        player.State.IsGuarding.ShouldBeFalse();
        Strike(test, player, light with { Stun = 0 }).ShouldBe(StrikeOutcome.Landed);
        test.Run(Tuning.GuardLowerTicks + 1);
        player.State.Action.ShouldBe(PlayerAction.Idle);

        test.Run(Tuning.GuardRestTicks);
        test.Tap(player, InputButtons.Guard);
        test.Run(Tuning.GuardFreshTicks - 3);
        player.State.IsGuarding.ShouldBeTrue();
        test.Run(Tuning.GuardLowerTicks + 4);
        player.State.Action.ShouldBe(PlayerAction.Idle);
    }

    /// <summary>A guard that is whole holds four to six ordinary blows and two or three heavy ones, in the story as well, where everybody has less health and monsters strike less hard. A light weapon holds less, a heavy one more, and the knot of twine adds to any.</summary>
    [Test]
    public void AGuardHoldsAFewBlows()
    {
        Blows(light).ShouldBeInRange(4, 6);
        Blows(light with { Power = 11 }).ShouldBeInRange(4, 6);
        Blows(heavy).ShouldBeInRange(2, 3);
        Blows(light with { Power = 4 }, Tuning.StoryHealth).ShouldBeInRange(4, 6);
        Blows(light with { Power = 9 }, Tuning.StoryHealth).ShouldBeInRange(2, 3);
        Blows(light with { Power = 0 }).ShouldBeInRange(6, 9);
        int knife = Blows(light, weapon: WeaponId.Knife);
        int pole = Blows(light, weapon: WeaponId.Pole);
        int mallet = Blows(light, weapon: WeaponId.Mallet);
        knife.ShouldBeLessThan(pole);
        pole.ShouldBeLessThan(mallet);
        Blows(light, weapon: WeaponId.Knife, charm: CharmId.TwineKnot).ShouldBeGreaterThan(knife);

        int Blows(HitDefinition hit, int health = 120, WeaponId weapon = WeaponId.Blade, CharmId charm = CharmId.None)
        {
            (TestWorld test, Player player) = Stand();
            player.State.MaxHealth = player.State.Health = health;
            player.State.Weapon = weapon;
            player.State.Charms = (int)charm;
            Hold(test, player);
            int held = 0;

            while (Strike(test, player, hit) == StrikeOutcome.Guarded)
            {
                held++;
                player.State.Health.ShouldBe(health);
                test.Run(20);
            }

            return held;
        }
    }

    /// <summary>The blow that empties a guard lands with all it has and staggers for longer than any other, and the guard cannot be raised again until a good part of it has mended.</summary>
    [Test]
    public void ABrokenGuardTakesTheBlow()
    {
        (TestWorld test, Player player) = Stand();
        Hold(test, player);
        Strike(test, player, heavy).ShouldBe(StrikeOutcome.Guarded);
        Strike(test, player, heavy).ShouldBe(StrikeOutcome.Guarded);
        Strike(test, player, heavy).ShouldBe(StrikeOutcome.Guarded);
        Strike(test, player, heavy).ShouldBe(StrikeOutcome.Landed);
        player.State.Health.ShouldBe(Tuning.MaxHealth - (int)heavy.Power);
        player.State.Action.ShouldBe(PlayerAction.Flinch);
        (player.State.ActionEnd - player.State.ActionStart).ShouldBe(Tuning.GuardBreakStun);
        test.Run();
        test.Events.Count(happened => happened.Kind == GameEventKind.GuardBroken && happened.Target == player.Id).ShouldBe(1);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Target == player.Id && happened.Value == (int)heavy.Power);
        int broke = test.World.Tick;
        player.Input = PlayerInput.From(InputButtons.Guard, default);
        test.Run(Tuning.GuardBreakStun + 10);
        player.State.Action.ShouldBe(PlayerAction.Idle);
        player.State.IsGuardBroken(Tuning.GuardStrength, test.World.Tick).ShouldBeTrue();

        // Whoever goes on holding the button guards again as soon as there is a guard to raise.
        test.RunUntil(() => player.State.IsGuarding, 400).ShouldBeTrue();
        (test.World.Tick - broke).ShouldBeInRange(Tuning.GuardPauseTicks + (Tuning.GuardStrength * Tuning.GuardReadyShare / 100 * Tuning.GuardMendTicks) - 4, Tuning.GuardPauseTicks + (Tuning.GuardStrength * Tuning.GuardReadyShare / 100 * Tuning.GuardMendTicks) + 4);
        Strike(test, player, light).ShouldBe(StrikeOutcome.Guarded);
    }

    /// <summary>A guard mends by itself after a pause, slower while it is raised, and all of it comes back.</summary>
    [Test]
    public void AGuardMends()
    {
        int Left(bool isHeld)
        {
            (TestWorld test, Player player) = Stand();
            Hold(test, player);
            Strike(test, player, heavy);
            Strike(test, player, heavy);
            int worn = player.State.WearAt(test.World.Tick);
            player.Input = isHeld ? player.Input : default;
            test.Run(Tuning.GuardPauseTicks - 2);
            player.State.WearAt(test.World.Tick).ShouldBe(worn);
            test.Run(90);
            int left = player.State.WearAt(test.World.Tick);
            left.ShouldBeInRange(1, worn - 1);

            // Letting go does not make what mended slowly count as mended fast.
            player.Input = default;
            test.Run(Tuning.GuardLowerTicks + 2);
            player.State.WearAt(test.World.Tick).ShouldBeInRange(left - 4, left);
            test.Run(400);
            player.State.WearAt(test.World.Tick).ShouldBe(0);
            return left;
        }

        Left(true).ShouldBeGreaterThan(Left(false) + 10);
    }

    /// <summary>Blows from behind and those that cannot be guarded land in spite of a guard, and leave it as it was.</summary>
    [Test]
    public void AGuardHasItsLimits()
    {
        foreach ((HitDefinition hit, float side) in new[] { (light, -1f), (light with { Flags = HitFlags.Unblockable }, 1f) })
        {
            (TestWorld test, Player player) = Stand();
            Hold(test, player);
            Strike(test, player, hit, side).ShouldBe(StrikeOutcome.Landed);
            player.State.Health.ShouldBe(Tuning.MaxHealth - (int)hit.Power);
            player.State.WearAt(test.World.Tick).ShouldBe(0);
            test.Events.ShouldNotContain(happened => happened.Kind == GameEventKind.GuardBroken);

            // With the button still held the guard goes up again after the blow, though it no longer throws anybody back.
            test.RunUntil(() => player.State.IsGuarding, 40).ShouldBeTrue();
            Strike(test, player, light).ShouldBe(StrikeOutcome.Guarded);
        }
    }

    /// <summary>A blow is only thrown back by a guard that was raised for it: not by one that stood already, nor by one of many raised in a row.</summary>
    [Test]
    public void OnlyAFreshGuardThrowsBack()
    {
        (TestWorld test, Player player) = Stand();
        Enemy mote = test.Spawn(EnemyKind.Mote, new Vector3(0, 0, -13.4f));
        mote.ReadyAt[1] = int.MaxValue;
        test.Place(player, open);
        Hold(test, player);
        test.RunUntil(() => test.Events.Any(happened => happened.Kind == GameEventKind.Guarded), 900, () => player.Input = PlayerInput.From(InputButtons.Guard, default, mote.Id)).ShouldBeTrue();
        test.Events.Single(happened => happened.Kind == GameEventKind.Guarded).Value.ShouldBe(0);
        mote.State.Action.ShouldBe(EnemyAction.Strike);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.WearAt(test.World.Tick).ShouldBeGreaterThan(0);

        // The answer is on offer all the same.
        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Counter);

        (test, player) = Stand();
        test.Tap(player, InputButtons.Guard);
        Strike(test, player, light).ShouldBe(StrikeOutcome.Parried);
        player.State.WearAt(test.World.Tick).ShouldBe(0);
        test.Run(Tuning.GuardFreshTicks);
        test.Tap(player, InputButtons.Guard);
        player.State.Param.ShouldBe((int)GuardStance.Hasty);
        Strike(test, player, light).ShouldBe(StrikeOutcome.Guarded);
        test.Run(Tuning.GuardFreshTicks + Tuning.GuardLowerTicks + Tuning.GuardRestTicks);
        test.Tap(player, InputButtons.Guard);
        Strike(test, player, light).ShouldBe(StrikeOutcome.Parried);
    }

    /// <summary>A projectile is sent back by a fresh guard and ends at one that stood already.</summary>
    [Test]
    public void AStandingGuardSwallowsAProjectile()
    {
        (TestWorld test, Player player) = Stand();
        Hold(test, player);
        test.World.SpawnProjectiles(new ShotDefinition(0, ProjectileKind.WispBolt), player.State.Center + new Vector3(0, 0, 2), Vector3.Forward, 0, true, player.Id);
        Projectile bolt = test.World.Projectiles[0];
        test.RunUntil(() => bolt.IsSpent, 60).ShouldBeTrue();
        bolt.State.IsReflected.ShouldBeFalse();
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.WearAt(test.World.Tick).ShouldBeGreaterThan(0);
    }

    /// <summary>Out of a guard one turns toward whoever is locked on to or where one pushes, jumps, strikes, and dodges with a direction and a new press.</summary>
    [Test]
    public void AGuardLeadsOn()
    {
        (TestWorld test, Player player) = Stand();
        Enemy mote = test.Spawn(EnemyKind.Mote, new Vector3(3, 0, -15));
        mote.NextThink = int.MaxValue;
        test.Place(player, open);
        Hold(test, player);
        player.Input = PlayerInput.From(InputButtons.Guard, default, mote.Id);
        test.Run(30);
        Heading.Forward(player.State.Yaw).Dot(Heading.Toward(player.State.Position, mote.State.Position, Vector3.Zero)).ShouldBeGreaterThan(0.98f);
        player.Input = PlayerInput.From(InputButtons.Guard, Vector3.Forward);
        test.Run(6);
        Heading.Forward(player.State.Yaw).Dot(Vector3.Forward).ShouldBeInRange(-0.3f, 0.6f);
        test.Run(40);
        Heading.Forward(player.State.Yaw).Dot(Vector3.Forward).ShouldBeGreaterThan(0.98f);
        player.State.IsGuarding.ShouldBeTrue();
        Heading.FlatDistance(player.State.Position, open).ShouldBeLessThan(0.1f);
        test.Hold(player, 2, InputButtons.None, Vector3.Left);
        test.Hold(player, 1, InputButtons.Guard, Vector3.Left);
        player.State.Action.ShouldBe(PlayerAction.Dodge);

        (test, player) = Stand();
        Hold(test, player);
        test.Hold(player, 2, InputButtons.Guard | InputButtons.Jump);
        player.State.Grounded.ShouldBeFalse();

        (test, player) = Stand();
        Hold(test, player);
        test.Hold(player, 1, InputButtons.Guard | InputButtons.Attack);
        player.State.Action.ShouldBe(PlayerAction.Move);
        ((MoveId)player.State.Param).ShouldNotBe(MoveId.Counter);
    }

    /// <summary>Against another player a guard that stands wears down blow by blow until it breaks, while the one who strikes goes on, and only a fresh one throws them back.</summary>
    [Test]
    public void ARivalWearsAGuardDown()
    {
        TestWorld test = new();
        Player attacker = test.Join("Attacker");
        Player victim = test.Join("Victim");
        test.Feud();
        test.Place(attacker, open);
        test.Place(victim, new Vector3(0, 0, -13.4f), MathF.PI);
        test.RunUntil(() => test.Events.Any(happened => happened.Kind == GameEventKind.GuardBroken), 1500, () =>
        {
            victim.Input = PlayerInput.From(InputButtons.Guard, default, attacker.Id);
            attacker.Input = PlayerInput.From(test.World.Tick % 6 < 3 ? InputButtons.Attack : InputButtons.None, default, victim.Id);
        }).ShouldBeTrue();
        GameEvent[] guarded = [.. test.Events.Where(happened => happened.Kind == GameEventKind.Guarded)];
        guarded.Length.ShouldBeInRange(4, 9);
        guarded.ShouldAllBe(happened => happened.Value == 0);
        victim.State.Health.ShouldBeInRange(Tuning.MaxHealth - 20, Tuning.MaxHealth - 1);
        attacker.State.Action.ShouldBe(PlayerAction.Move);
        attacker.State.FoughtTick.ShouldBe(test.World.Tick);
    }

    /// <summary>A client that holds, lowers and raises a guard under blows ends up with the same state as the host, wear and all, without being moved.</summary>
    [Test]
    public void AWornGuardIsPredicted()
    {
        TestGame game = new();
        game.Network.Delay = 0.05;
        int tick = 0;
        GameClient client = game.Join("Ada", new ScriptedInput(_ => PlayerInput.From(++tick % 200 < 150 ? InputButtons.Guard : InputButtons.None, default)));
        game.Run(40);
        World world = game.Server.World;
        world.Match.Phase = MatchPhase.Intro;
        world.Match.PhaseEnd = int.MaxValue;
        world.Clear();
        Player player = game.PlayerOf(client);
        game.Run(120);
        int guarded = 0;

        for (int blow = 0; blow < 12; blow++)
        {
            player.State.SafeUntil = 0;
            guarded += world.Combat.StrikePlayer(player, light, light.Power, 0, player.State.Position + Heading.Forward(player.State.Yaw), player.State.Center) == StrikeOutcome.Guarded ? 1 : 0;
            game.Run(70);
        }

        guarded.ShouldBeGreaterThan(4);
        game.RunUntil(() => player.State.Action == PlayerAction.Idle, 400).ShouldBeTrue();
        game.Run(30);
        ClientPrediction prediction = client.Prediction.ShouldNotBeNull();
        (prediction.State.GuardWear, prediction.State.GuardFrom).ShouldBe((player.State.GuardWear, player.State.GuardFrom));
        player.State.GuardWear.ShouldBeGreaterThan(0);
        prediction.State.Position.DistanceTo(player.State.Position).ShouldBeLessThan(0.05f);
    }

    private (TestWorld Test, Player Player) Stand()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, open);
        return (test, player);
    }

    // Raises a guard and lets its first moments go by.
    private void Hold(TestWorld test, Player player)
    {
        player.Input = PlayerInput.From(InputButtons.Guard, default);
        test.Run(Tuning.GuardFreshTicks + 2);
        player.State.IsGuarding.ShouldBeTrue();
    }

    private StrikeOutcome Strike(TestWorld test, Player player, HitDefinition hit, float side = 1)
    {
        Vector3 from = player.State.Position + (Heading.Forward(player.State.Yaw) * side);
        return test.World.Combat.StrikePlayer(player, hit, hit.Power, 0, from, from);
    }
}
#endif
