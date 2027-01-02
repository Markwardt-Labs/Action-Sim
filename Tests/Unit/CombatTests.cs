namespace Markwardt.LingeringSky;

/// <summary>What blows do to those they land on.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CombatTests(Node testScene) : TestClass(testScene)
{
    private readonly Vector3 near = new(0, 0, -2);
    private readonly HitDefinition jab = new() { Start = 0, End = 1, Power = 20, Push = 3 };

    /// <summary>An attack hurts the enemy it reaches, once.</summary>
    [Test]
    public void AnAttackHurtsWhatItReaches()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, near);
        test.Tap(player, InputButtons.Attack);
        test.RunTo(player, move => move.Hits[0].End);
        MoveDefinition slash = TestWorld.Content.Moves[MoveId.Slash1];
        test.Post.State.Health.ShouldBe(test.Post.State.MaxHealth - (int)slash.Hits[0].Power);
        test.Events.Count(happened => happened.Kind == GameEventKind.Hit && happened.Source == player.Id && happened.Target == test.Post.Id).ShouldBe(1);
        player.State.Surge.ShouldBe(Tuning.StartSurge + Tuning.SurgePerHit);
        player.State.Damage.ShouldBe((int)slash.Hits[0].Power);
    }

    /// <summary>A sweep reaches everybody in the cone before the hero and nobody beside or behind it.</summary>
    [Test]
    public void ASweepIsACone()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Slay();
        test.Place(player, new Vector3(0, 0, -4));
        Wield(player, WeaponId.Pole);
        HitDefinition sweep = TestWorld.Content.Moves[MoveId.Pole2].Hits[0];
        sweep.Spread.ShouldBeInRange(30, 60);
        Dictionary<int, Enemy> ring = Enumerable.Range(0, 8).ToDictionary(side => side * 45, side => test.Spawn(EnemyKind.Dummy, player.State.Position + (Heading.Forward(Mathf.DegToRad(side * 45)) * 2.6f)));
        player.State.Action = PlayerAction.Move;
        player.State.Param = (int)MoveId.Pole2;
        player.State.ActionStart = test.World.Tick;
        player.State.ActionEnd = test.World.Tick + TestWorld.Content.Moves[MoveId.Pole2].Duration;
        player.State.MoveYaw = 0;
        test.RunTo(player, move => move.Hits[0].End);
        ring.Where(pair => pair.Value.State.Health < pair.Value.State.MaxHealth).Select(pair => pair.Key).ShouldBe([0, 45, 315], true);
    }

    /// <summary>The first three tools each have a strength of their own. Whoever keeps striking one enemy brings it down first with the knife and last with the pole, no blow is as hard as the full one of the mallet, and the pole strikes from the farthest and the most at once.</summary>
    [Test]
    public void TheToolsPlayDifferently()
    {
        Dictionary<WeaponId, float> flow = [];
        Dictionary<WeaponId, float> reach = [];
        Dictionary<WeaponId, int> struck = [];
        float hardest = Hits(WeaponId.Mallet).Max(hit => hit.Power);

        foreach (WeaponId weapon in new[] { WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            TestWorld test = new();
            Player player = test.Join();
            test.Slay();
            Enemy one = test.Spawn(EnemyKind.Dummy, new Vector3(0, 0, 0));
            one.State.Health = one.State.MaxHealth = 5000;
            test.Place(player, new Vector3(0, 0, -1.8f));
            Wield(player, weapon);
            int time = SimTime.Ticks(12);

            for (int tick = 0; tick < time; tick++)
            {
                player.Input = PlayerInput.From(tick % 4 == 0 ? InputButtons.Attack : InputButtons.None, Vector3.Zero) with { Target = one.Id };
                test.Run();
            }

            flow[weapon] = (5000 - one.State.Health) / 12f / TestWorld.Content.Weapons[weapon].BattleScale;
            reach[weapon] = TestWorld.Content.Weapons[weapon].Style!.GroundChain.SelectMany(move => TestWorld.Content.Moves[move].Hits).Max(hit => hit.Reach + hit.Radius);

            TestWorld crowd = new();
            Player other = crowd.Join();
            crowd.Slay();
            crowd.Place(other, new Vector3(0, 0, -4));
            Wield(other, weapon);
            Enemy[] many = [.. Enumerable.Range(-2, 5).Select(side => crowd.Spawn(EnemyKind.Dummy, other.State.Position + (Heading.Forward(side * 0.36f) * 2.5f)))];
            crowd.Tap(other, InputButtons.Attack);
            crowd.RunTo(other, move => move.Cancel);
            crowd.Tap(other, InputButtons.Attack);
            crowd.RunTo(other, move => move.Cancel);
            struck[weapon] = many.Count(enemy => enemy.State.Health < enemy.State.MaxHealth);
        }

        flow[WeaponId.Knife].ShouldBeGreaterThan(flow[WeaponId.Mallet] * 1.1f);
        flow[WeaponId.Mallet].ShouldBeGreaterThan(flow[WeaponId.Pole] * 1.15f);
        flow[WeaponId.Pole].ShouldBeGreaterThan(flow[WeaponId.Knife] * 0.45f, "it is weaker, but not useless");
        hardest.ShouldBeGreaterThan(Hits(WeaponId.Knife).Max(hit => hit.Power) * 3);
        hardest.ShouldBeGreaterThan(Hits(WeaponId.Pole).Max(hit => hit.Power) * 3);
        reach[WeaponId.Pole].ShouldBeGreaterThan(MathF.Max(reach[WeaponId.Knife], reach[WeaponId.Mallet]) * 1.2f);
        struck[WeaponId.Pole].ShouldBe(5);
        struck[WeaponId.Knife].ShouldBeLessThan(4);

        IEnumerable<HitDefinition> Hits(WeaponId id)
        {
            WeaponDefinition weapon = TestWorld.Content.Weapons[id];
            FormDefinition style = weapon.Style.ShouldNotBeNull();
            return style.GroundChain.Append(style.GroundFinisher).Append(weapon.ChargeFull).Where(move => move != MoveId.None).SelectMany(move => TestWorld.Content.Moves[move].Hits);
        }
    }

    /// <summary>The guard button during a chain launches a light enemy, attacks in the air keep it up, and the finisher slams it back to the ground.</summary>
    [Test]
    public void ALauncherStartsAJuggle()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, near);
        test.Tap(player, InputButtons.Attack);
        test.RunTo(player, move => move.Cancel);
        test.Tap(player, InputButtons.Guard);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Launch);
        test.RunUntil(() => test.Post.State.Action == EnemyAction.Launched, 30).ShouldBeTrue();
        test.RunTo(player, move => move.Cancel);
        test.Hold(player, 14, InputButtons.Jump);
        int health = test.Post.State.Health;

        foreach (MoveId next in new[] { MoveId.Air2, MoveId.Air3 })
        {
            test.Tap(player, InputButtons.Attack);
            ((MoveId)player.State.Param).ShouldBe(next);
            test.RunTo(player, move => move.Cancel);
            test.Post.State.Health.ShouldBeLessThan(health);
            test.Post.State.Position.Y.ShouldBeGreaterThan(2);
            player.State.Position.Y.ShouldBeGreaterThan(2);
            health = test.Post.State.Health;
        }

        test.Tap(player, InputButtons.Attack);
        MoveDefinition finish = TestWorld.Content.Moves[MoveId.AirFinish];
        ((MoveId)player.State.Param).ShouldBe(finish.Id);
        test.RunTo(player, move => move.Duration);
        (health - test.Post.State.Health).ShouldBe((int)finish.Hits.Sum(hit => hit.Power));
        test.Post.State.Position.Y.ShouldBe(0);
        test.Post.State.Action.ShouldBe(EnemyAction.Down);
    }

    /// <summary>A guard stops a blow from the front and opens a counter, but not a blow from behind.</summary>
    [Test]
    public void AGuardStopsABlowFromTheFront()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        Vector3 front = player.State.Position + Heading.Forward(player.State.Yaw);
        Vector3 back = player.State.Position - Heading.Forward(player.State.Yaw);
        test.Tap(player, InputButtons.Guard);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, front, front).ShouldBe(StrikeOutcome.Parried);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Counter);
        test.Run(60);
        test.Tap(player, InputButtons.Guard);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, back, back).ShouldBe(StrikeOutcome.Landed);
        player.State.Health.ShouldBe(Tuning.MaxHealth - (int)jab.Power);
        player.State.Action.ShouldBe(PlayerAction.Flinch);
    }

    /// <summary>A roll passes through a blow.</summary>
    [Test]
    public void ARollPassesThroughABlow()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        test.Tap(player, InputButtons.Guard, Vector3.Right);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Evaded);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
    }

    /// <summary>A blow in the air or a heavy one sends the player tumbling, and a jump catches the fall.</summary>
    [Test]
    public void ATumbleCanBeCaught()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        HitDefinition heavy = jab with { Lift = 9, Flags = HitFlags.Tumble };
        test.World.Combat.StrikePlayer(player, heavy, heavy.Power, 0, Vector3.Zero, player.State.Center);
        player.State.Action.ShouldBe(PlayerAction.Tumble);
        test.Run(Tuning.RecoverTicks + 2);
        test.Tap(player, InputButtons.Jump);
        player.State.Action.ShouldBe(PlayerAction.Idle);
        test.World.Combat.StrikePlayer(player, heavy, heavy.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Evaded);
        test.Run(40);
        test.World.Combat.StrikePlayer(player, heavy, heavy.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Landed);
        test.RunUntil(() => player.State.Action == PlayerAction.Down, 200).ShouldBeTrue();
        test.RunUntil(() => player.State.Action == PlayerAction.Idle, 200).ShouldBeTrue();
    }

    /// <summary>A fallen player leaves orbs behind and comes back after a while, somewhere else and safe for a moment.</summary>
    [Test]
    public void TheFallenComeBack()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id).ShouldBeTrue();
        Vector3 place = new(0, 0, -15);
        test.Place(player, place);
        test.World.Combat.StrikePlayer(player, test.Deathblow, test.Deathblow.Power, 0, Vector3.Zero, player.State.Center);
        player.State.IsAlive.ShouldBeFalse();
        test.World.Orbs.Count.ShouldBe(Tuning.KnockoutOrbs * Enum.GetValues<OrbKind>().Length);
        test.Run(2);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Downed && happened.Target == player.Id);
        test.Tap(player, InputButtons.Attack);
        player.State.Action.ShouldBe(PlayerAction.Fallen);
        test.Run(Tuning.RespawnTicks);
        player.State.IsAlive.ShouldBeTrue();
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.Falls.ShouldBe(1);
        player.State.Position.DistanceTo(place).ShouldBeGreaterThan(1);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Evaded);
        test.Run(Tuning.RespawnSafeTicks);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Landed);
    }

    /// <summary>Players can strike each other, for a share of the damage a monster would take.</summary>
    [Test]
    public void PlayersStrikeEachOther()
    {
        TestWorld test = new();
        Player attacker = test.Join("Attacker");
        Player victim = test.Join("Victim");
        test.Feud();
        test.Place(attacker, new Vector3(0, 0, -15));
        test.Place(victim, new Vector3(0, 0, -13.4f), MathF.PI / 2);
        test.Tap(attacker, InputButtons.Attack);
        attacker.State.Target.ShouldBe(victim.Id);
        test.RunTo(attacker, move => move.Hits[0].End);
        int damage = (int)MathF.Round(TestWorld.Content.Moves[MoveId.Slash1].Hits[0].Power * Tuning.RivalHarm);
        victim.State.Health.ShouldBe(Tuning.MaxHealth - damage);
        victim.State.Action.ShouldBe(PlayerAction.Flinch);
        attacker.State.Health.ShouldBe(Tuning.MaxHealth);
        attacker.State.Damage.ShouldBe(damage);
        attacker.State.Surge.ShouldBe(Tuning.StartSurge + Tuning.SurgePerHit);
        test.Events.Count(happened => happened.Kind == GameEventKind.Hit && happened.Source == attacker.Id && happened.Target == victim.Id).ShouldBe(1);
    }

    /// <summary>Whoever fells another player is given the credit.</summary>
    [Test]
    public void AKnockoutCounts()
    {
        TestWorld test = new();
        Player attacker = test.Join("Attacker");
        Player victim = test.Join("Victim");
        test.Feud();
        test.Place(attacker, new Vector3(0, 0, -15));
        test.Place(victim, new Vector3(0, 0, -13.4f));
        victim.State.Health = 1;
        test.Tap(attacker, InputButtons.Attack);
        test.RunTo(attacker, move => move.Hits[0].End);
        victim.State.IsAlive.ShouldBeFalse();
        attacker.State.Knockouts.ShouldBe(1);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Downed && happened.Source == attacker.Id && happened.Target == victim.Id);
    }

    /// <summary>Two players who strike each other in the same tick both land their blow, and can fell one another, whichever of them came first.</summary>
    [Test]
    public void BlowsCanCross()
    {
        foreach (int health in new[] { Tuning.MaxHealth, 1 })
        {
            TestWorld test = new();
            Player first = test.Join("First");
            Player second = test.Join("Second");
            test.Feud();
            test.Place(first, new Vector3(0, 0, -15));
            test.Place(second, new Vector3(0, 0, -13.4f), MathF.PI);
            first.State.Health = health;
            second.State.Health = health;
            first.Input = PlayerInput.From(InputButtons.Attack, Vector3.Zero);
            second.Input = PlayerInput.From(InputButtons.Attack, Vector3.Zero);
            test.Run();
            first.Input = default;
            second.Input = default;
            test.RunUntil(() => first.State.Health < health, 40).ShouldBeTrue();
            second.State.Health.ShouldBe(first.State.Health);
            (first.State.IsAlive, second.State.IsAlive).ShouldBe((health > 1, health > 1));
            (first.State.Knockouts, second.State.Knockouts).ShouldBe(health > 1 ? (0, 0) : (1, 1));
        }
    }

    /// <summary>No weapon holds another player fast for good: the last blow of every combo throws them out of its reach.</summary>
    [Test]
    public void EveryComboLetsGo()
    {
        foreach (WeaponId weapon in new[] { WeaponId.Blade, WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            TestWorld test = new();
            Player attacker = test.Join("Attacker");
            Player victim = test.Join("Victim");
            test.Feud();
            test.Place(attacker, new Vector3(0, 0, -15));
            test.Place(victim, new Vector3(0, 0, -13.4f), MathF.PI);
            Wield(attacker, weapon);
            int held = 0;
            int longest = 0;

            for (int tick = 0; tick < SimTime.Ticks(12); tick++)
            {
                victim.State.Health = Tuning.MaxHealth;
                attacker.Input = PlayerInput.From(tick % 4 == 0 ? InputButtons.Attack : InputButtons.None, Vector3.Zero) with { Target = victim.Id };
                test.Run();
                held = victim.State.Action == PlayerAction.Flinch ? held + 1 : 0;
                longest = Math.Max(longest, held);
            }

            longest.ShouldBeInRange(1, SimTime.Ticks(2), weapon.ToString());
        }
    }

    /// <summary>A blow that meets another player's guard throws the attacker back.</summary>
    [Test]
    public void AGuardThrowsARivalBack()
    {
        TestWorld test = new();
        Player attacker = test.Join("Attacker");
        Player victim = test.Join("Victim");
        test.Feud();
        test.Place(attacker, new Vector3(0, 0, -15));
        test.Place(victim, new Vector3(0, 0, -13.4f), MathF.PI);
        test.Tap(attacker, InputButtons.Attack);
        test.Run(2);
        test.Tap(victim, InputButtons.Guard);
        test.RunUntil(() => attacker.State.Action == PlayerAction.Flinch, 22).ShouldBeTrue();
        victim.State.Health.ShouldBe(Tuning.MaxHealth);
        victim.State.GuardedTick.ShouldBeGreaterThan(0);
        test.Tap(victim, InputButtons.Attack);
        ((MoveId)victim.State.Param).ShouldBe(MoveId.Counter);
        test.RunTo(victim, move => move.Hits[0].End);
        attacker.State.Health.ShouldBeLessThan(Tuning.MaxHealth);
    }

    /// <summary>Spells and shots strike the other players but never the one who cast them.</summary>
    [Test]
    public void SpellsStrikeRivals()
    {
        TestWorld test = new();
        Player caster = test.Join("Caster");
        Player victim = test.Join("Victim");
        test.Feud();
        test.Place(caster, new Vector3(0, 0, -15));
        test.Place(victim, new Vector3(0, 0, -13));
        test.Order(caster, CommandCode.Flare);
        test.Run(40);
        victim.State.Health.ShouldBeLessThan(Tuning.MaxHealth);
        caster.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Place(victim, new Vector3(0, 0, -7));
        test.Run(120);
        int health = victim.State.Health;
        test.Order(caster, CommandCode.Frost);
        caster.State.Target.ShouldBe(victim.Id);
        test.RunUntil(() => victim.State.Health < health, 90).ShouldBeTrue();
        caster.State.Health.ShouldBe(Tuning.MaxHealth);
        health = victim.State.Health;
        caster.State.Health = 50;
        test.Run(60);
        test.Order(caster, CommandCode.Mend);
        test.Run(30);
        caster.State.Health.ShouldBeGreaterThan(100);
        victim.State.Health.ShouldBe(health);
    }

    /// <summary>A monster wanders until a player comes into its sight or strikes it.</summary>
    [Test]
    public void MonstersWanderUntilTheyNotice()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -17));
        Vector3 spawn = new(0, 0, 15);
        Enemy mote = test.Spawn(EnemyKind.Mote, spawn);
        test.Run(400);
        mote.State.Target.ShouldBe(0);
        mote.State.Action.ShouldBe(EnemyAction.Roam);
        mote.State.Position.DistanceTo(spawn).ShouldBeGreaterThan(1);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.World.Combat.StrikeEnemy(mote, jab with { Stun = 0 }, 1, player, player.State.Position, mote.Center);
        test.Run(20);
        mote.State.Target.ShouldBe(player.Id);
        test.Run(SimTime.Ticks(12));
        Enemy other = test.Spawn(EnemyKind.Mote, spawn);
        test.Place(player, other.State.Position + new Vector3(4, 0, 0));
        test.Run(20);
        other.State.Target.ShouldBe(player.Id);
    }

    /// <summary>A boss is left with a sliver of health by anything but a finisher or magic.</summary>
    [Test]
    public void ABossOnlyFallsToAFinisher()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy regent = test.Spawn(EnemyKind.Regent, new Vector3(0, 0, 12));
        regent.State.Health = 5;
        test.World.Combat.StrikeEnemy(regent, jab, jab.Power, player, player.State.Position, regent.Center);
        regent.State.Health.ShouldBe(1);
        regent.State.Action.ShouldNotBe(EnemyAction.Dying);
        test.World.Combat.StrikeEnemy(regent, jab with { Flags = HitFlags.Finisher }, jab.Power, player, player.State.Position, regent.Center);
        regent.State.Action.ShouldBe(EnemyAction.Dying);
        player.State.Defeats.ShouldBe(1);
        test.World.Orbs.Count.ShouldBe(regent.Definition.HealthOrbs + regent.Definition.MagicOrbs + regent.Definition.SurgeOrbs);
        test.Run(200);
        test.World.Enemies.ShouldNotContain(regent);
    }

    /// <summary>A boss that is struck too often while helpless breaks free with a burst.</summary>
    [Test]
    public void ABossBreaksFree()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy regent = test.Spawn(EnemyKind.Regent, new Vector3(0, 0, 12));
        test.RunUntil(() => test.Events.Any(happened => happened.Kind == GameEventKind.Revenge), 40, () => test.World.Combat.StrikeEnemy(regent, jab, 1, player, player.State.Position, regent.Center)).ShouldBeTrue();
        test.World.Zones.ShouldContain(zone => zone.State.Kind == ZoneKind.RevengeBurst && zone.State.IsHostile);
        test.World.Combat.StrikeEnemy(regent, jab, 1, player, player.State.Position, regent.Center).ShouldBe(StrikeOutcome.Missed);
    }

    /// <summary>Armor turns blows from the front, but not from behind and not magic.</summary>
    [Test]
    public void ArmorTurnsBlowsFromTheFront()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy bulwark = test.Spawn(EnemyKind.Bulwark, new Vector3(0, 0, 10));
        Vector3 front = bulwark.State.Position + (Heading.Forward(bulwark.State.Yaw) * 2);
        Vector3 back = bulwark.State.Position - (Heading.Forward(bulwark.State.Yaw) * 2);
        int health = bulwark.State.Health;
        test.World.Combat.StrikeEnemy(bulwark, jab, jab.Power, player, front, bulwark.Center);
        (health - bulwark.State.Health).ShouldBe((int)(jab.Power * bulwark.Definition.FrontArmor));
        bulwark.State.Action.ShouldNotBe(EnemyAction.Stagger);
        health = bulwark.State.Health;
        test.World.Combat.StrikeEnemy(bulwark, jab, jab.Power, player, back, bulwark.Center);
        (health - bulwark.State.Health).ShouldBe((int)jab.Power);
        health = bulwark.State.Health;
        test.World.Combat.StrikeEnemy(bulwark, jab with { Flags = HitFlags.Magic }, jab.Power, player, front, bulwark.Center);
        (health - bulwark.State.Health).ShouldBe((int)jab.Power);
        test.Run();
        test.Events.Count(happened => happened.Kind == GameEventKind.Deflected).ShouldBe(1);
    }

    /// <summary>A guard sends a projectile back at the one who sent it.</summary>
    [Test]
    public void AGuardTurnsAProjectile()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        Enemy wisp = test.Spawn(EnemyKind.Wisp, new Vector3(0, 0, -5));
        wisp.NextThink = int.MaxValue;
        test.Tap(player, InputButtons.Guard);
        test.World.SpawnProjectiles(new ShotDefinition(0, ProjectileKind.WispBolt), player.State.Center + new Vector3(0, 0, 2), Vector3.Forward, wisp.Id, true, player.Id);
        Projectile bolt = test.World.Projectiles[0];
        test.RunUntil(() => bolt.State.IsReflected, 30).ShouldBeTrue();
        bolt.State.IsHostile.ShouldBeFalse();
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        int health = wisp.State.Health;
        test.RunUntil(() => bolt.IsSpent, 300).ShouldBeTrue();
        wisp.State.Health.ShouldBeLessThan(health);
    }

    /// <summary>The mirror spell takes a blow and answers it with a burst.</summary>
    [Test]
    public void TheMirrorAnswersABlow()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        test.Order(player, CommandCode.Mirror);
        test.Run(TestWorld.Content.Spells[SpellId.Mirror].Release + 1);
        test.World.Combat.StrikePlayer(player, jab, jab.Power, 0, Vector3.Zero, player.State.Center).ShouldBe(StrikeOutcome.Absorbed);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.RunUntil(() => test.World.Zones.Any(zone => zone.State.Kind == ZoneKind.MirrorBurst), 20).ShouldBeTrue();
    }

    /// <summary>The pull spell gathers the light enemies and holds them in the air.</summary>
    [Test]
    public void ThePullGathers()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        Enemy left = test.Spawn(EnemyKind.Mote, new Vector3(-4, 0, -11));
        Enemy right = test.Spawn(EnemyKind.Mote, new Vector3(4, 0, -11));
        test.Order(player, CommandCode.Pull);
        test.Run(80);
        Heading.FlatDistance(left.State.Position, right.State.Position).ShouldBeLessThan(2.5f);
        left.State.Position.Y.ShouldBeGreaterThan(0.6f);
        left.State.Action.ShouldBe(EnemyAction.Launched);
    }

    /// <summary>Orbs fly to a player who comes near and fill what they are for.</summary>
    [Test]
    public void OrbsAreCollected()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        player.State.Health = 50;
        player.State.Magic = 50;
        test.World.SpawnOrb(OrbKind.Health, player.State.Center);
        test.World.SpawnOrb(OrbKind.Magic, player.State.Center);
        test.World.SpawnOrb(OrbKind.Surge, player.State.Center);
        test.Run(OrbSystem.SettleTicks + OrbSystem.FlightTicks + 3);
        test.World.Orbs.ShouldBeEmpty();
        player.State.Health.ShouldBe(50 + Tuning.HealthPerOrb);
        player.State.Magic.ShouldBe(50 + Tuning.MagicPerOrb);
        player.State.Surge.ShouldBe(Tuning.StartSurge + Tuning.SurgePerOrb);
    }

    /// <summary>An enemy left alone with a player attacks, and its blow lands on one who just stands there.</summary>
    [Test]
    public void EnemiesAttack()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -12));
        test.Spawn(EnemyKind.Mote, new Vector3(3, 0, -12));
        test.RunUntil(() => player.State.Health < Tuning.MaxHealth, 900).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Target == player.Id);
    }

    /// <summary>A charging lancer can be vaulted, which leaves it stunned.</summary>
    [Test]
    public void AChargeCanBeVaulted()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -14));
        Enemy lancer = test.Spawn(EnemyKind.Lancer, new Vector3(0, 0, -5));
        lancer.ReadyAt[0] = int.MaxValue;
        test.RunUntil(() => player.State.Reaction == ReactionKind.Vault, 900).ShouldBeTrue();
        player.State.ReactionTarget.ShouldBe(lancer.Id);
        test.Tap(player, InputButtons.Reaction);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Vault);
        test.RunUntil(() => lancer.State.Action == EnemyAction.Stagger, 60).ShouldBeTrue();
        (lancer.State.ActionEnd - lancer.State.ActionStart).ShouldBeGreaterThan(120);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Reacted && happened.Value == (int)ReactionKind.Vault);
    }

    /// <summary>A reaction breaks off whatever the hero is in the middle of: a swing, a guard or a spell.</summary>
    [Test]
    public void AReactionBreaksOffWhatTheHeroDoes()
    {
        (PlayerAction Busy, InputButtons Held, CommandCode Command)[] openings =
        [
            (PlayerAction.Move, InputButtons.Attack, CommandCode.None),
            (PlayerAction.Guard, InputButtons.Guard, CommandCode.None),
            (PlayerAction.Cast, InputButtons.None, CommandCode.Flare)
        ];

        foreach ((PlayerAction busy, InputButtons held, CommandCode command) in openings)
        {
            TestWorld test = new();
            Player player = test.Join();
            test.Place(player, new Vector3(0, 0, -14));
            Enemy lancer = test.Spawn(EnemyKind.Lancer, new Vector3(0, 0, -5));
            lancer.ReadyAt[0] = int.MaxValue;
            test.RunUntil(() => player.State.Reaction == ReactionKind.Vault, 900).ShouldBeTrue();
            player.Input = PlayerInput.From(held, default, 0, command);
            test.Run();
            player.State.Action.ShouldBe(busy);
            player.Input = PlayerInput.From(held | InputButtons.Reaction, default);
            test.Run();
            player.Input = default;
            player.State.Action.ShouldBe(PlayerAction.Move);
            ((MoveId)player.State.Param).ShouldBe(MoveId.Vault);
            test.RunUntil(() => lancer.State.Action == EnemyAction.Stagger, 60).ShouldBeTrue();
            player.State.Health.ShouldBe(Tuning.MaxHealth);
        }
    }

    /// <summary>A shockwave runs outward along the ground and strikes whoever its ring passes once: jumping over it or standing beyond its reach avoids it, and a wave that is not a monster's harms nobody.</summary>
    [Test]
    public void AShockwaveIsJumpedOver()
    {
        TestWorld test = new();
        Player near = test.Join("Near");
        Player high = test.Join("High");
        Player far = test.Join("Far");
        test.Place(near, new Vector3(3, 0, 0));
        test.Place(high, new Vector3(-6, 0, 0));
        test.Place(far, new Vector3(0, 0, 12));
        Zone wave = test.World.SpawnZone(ZoneKind.Shockwave, Vector3.Zero, 0, true);
        test.Run(5);
        near.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Run(10);
        int hurt = near.State.Health;
        hurt.ShouldBeLessThan(Tuning.MaxHealth);
        near.State.IsReeling.ShouldBeTrue();
        test.Hold(high, wave.Definition.Duration, InputButtons.Jump);
        high.State.Health.ShouldBe(Tuning.MaxHealth);
        far.State.Health.ShouldBe(Tuning.MaxHealth);
        near.State.Health.ShouldBe(hurt);
        wave.Struck.ShouldBe([near.Id]);
        test.Events.Count(happened => happened.Kind == GameEventKind.Hit && happened.Target == near.Id).ShouldBe(1);

        test.Run(120);
        test.Place(near, new Vector3(3, 0, 0));
        test.Place(high, new Vector3(-6, 0, 0));
        Zone friendly = test.World.SpawnZone(ZoneKind.Shockwave, Vector3.Zero, far.Id, false);
        test.Run(friendly.Definition.Duration + 1);
        friendly.Struck.ShouldBeEmpty();
        near.State.Health.ShouldBe(hurt);
        high.State.Health.ShouldBe(Tuning.MaxHealth);

        Zone second = test.World.SpawnZone(ZoneKind.Shockwave, Vector3.Zero, 0, true);
        test.Run(second.Definition.Duration + 1);
        second.Struck.ShouldBe([near.Id, high.Id], ignoreOrder: true);
        high.State.Health.ShouldBeLessThan(Tuning.MaxHealth);
    }

    /// <summary>A spell that stays around its caster moves along with the caster and ends at once when the caster falls.</summary>
    [Test]
    public void ASpellEndsWithItsCaster()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -12));
        test.Order(player, CommandCode.Flare);
        test.RunUntil(() => test.World.Zones.Any(zone => zone.State.Kind == ZoneKind.FlareRing), 30).ShouldBeTrue();
        Zone ring = test.World.Zones.First(zone => zone.State.Kind == ZoneKind.FlareRing);
        ring.State.EndTick.ShouldBeGreaterThan(test.World.Tick + 5);
        test.Hold(player, 4, InputButtons.None, Vector3.Right);
        ring.State.Position.DistanceTo(player.State.Position).ShouldBeLessThan(0.05f);
        test.World.Combat.StrikePlayer(player, test.Deathblow, test.Deathblow.Power, 0, Vector3.Zero, player.State.Center);
        player.State.IsAlive.ShouldBeFalse();
        test.Run();
        ring.State.EndTick.ShouldBeLessThanOrEqualTo(test.World.Tick);
        test.Run(2);
        test.World.Zones.ShouldNotContain(ring);
    }

    /// <summary>A monster whose blow is guarded is thrown back and staggers, which leaves it open to an answer.</summary>
    [Test]
    public void AGuardedMonsterStaggers()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -12));
        Enemy mote = test.Spawn(EnemyKind.Mote, new Vector3(0, 0, -10.4f));
        mote.ReadyAt[1] = int.MaxValue;
        test.RunUntil(() => mote.State.Action == EnemyAction.Windup, 900).ShouldBeTrue();
        test.Run(mote.Attack.ShouldNotBeNull().Windup - 3);
        player.State.Yaw = Heading.Of(Heading.Flat(mote.State.Position - player.State.Position));
        test.Tap(player, InputButtons.Guard);
        test.RunUntil(() => test.Events.Any(happened => happened.Kind == GameEventKind.Guarded && happened.Target == player.Id), 40).ShouldBeTrue();
        mote.State.Action.ShouldBe(EnemyAction.Stagger);
        Heading.Flat(mote.Velocity).Dot(Heading.Flat(mote.State.Position - player.State.Position)).ShouldBeGreaterThan(0);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.GuardedTick.ShouldBeGreaterThan(0);
    }

    /// <summary>A heavy monster shrugs off ordinary blows and only reels from a finisher, and even then it is hardly pushed.</summary>
    [Test]
    public void TheHeavyOnlyYieldToFinishers()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy bulwark = test.Spawn(EnemyKind.Bulwark, new Vector3(0, 0, 10));
        Enemy mote = test.Spawn(EnemyKind.Mote, new Vector3(8, 0, 10));
        HitDefinition shove = jab with { Push = 6, Lift = 0, Stun = 30 };
        Vector3 back = bulwark.State.Position - (Heading.Forward(bulwark.State.Yaw) * 2);
        test.World.Combat.StrikeEnemy(bulwark, shove, shove.Power, player, back, bulwark.Center).ShouldBe(StrikeOutcome.Landed);
        bulwark.State.Action.ShouldNotBe(EnemyAction.Stagger);
        bulwark.State.Health.ShouldBeLessThan(bulwark.State.MaxHealth);
        test.World.Combat.StrikeEnemy(bulwark, shove with { Flags = HitFlags.Finisher }, shove.Power, player, back, bulwark.Center).ShouldBe(StrikeOutcome.Landed);
        bulwark.State.Action.ShouldBe(EnemyAction.Stagger);
        test.World.Combat.StrikeEnemy(mote, shove, shove.Power, player, mote.State.Position + Vector3.Back, mote.Center).ShouldBe(StrikeOutcome.Landed);
        mote.State.Action.ShouldBe(EnemyAction.Stagger);
        bulwark.Velocity.Length().ShouldBe(mote.Velocity.Length() * 0.3f, 0.05f);
    }

    /// <summary>A light blow does not wake a monster that lies open for longer than the blow would stop it, but one that throws it up does what it always does. Once a bulwark is back on its feet its armor turns blows again.</summary>
    [Test]
    public void AnOpeningLasts()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy mote = test.Spawn(EnemyKind.Mote, new Vector3(8, 0, 10));
        HitDefinition stun = jab with { Power = 1, Stun = 90 };
        test.World.Combat.StrikeEnemy(mote, stun, stun.Power, player, mote.State.Position + Vector3.Back, mote.Center).ShouldBe(StrikeOutcome.Landed);
        int end = mote.State.ActionEnd;
        end.ShouldBe(test.World.Tick + 90);
        test.Run(20);
        test.World.Combat.StrikeEnemy(mote, stun with { Stun = 20 }, stun.Power, player, mote.State.Position + Vector3.Back, mote.Center).ShouldBe(StrikeOutcome.Landed);
        (mote.State.Action, mote.State.ActionEnd).ShouldBe((EnemyAction.Stagger, end));
        test.World.Combat.StrikeEnemy(mote, stun with { Stun = 20, Lift = 7, Flags = HitFlags.Launch }, stun.Power, player, mote.State.Position + Vector3.Back, mote.Center).ShouldBe(StrikeOutcome.Landed);
        mote.State.Action.ShouldBe(EnemyAction.Launched);

        Enemy bulwark = test.Spawn(EnemyKind.Bulwark, new Vector3(0, 0, 10));
        bulwark.IsToppled = true;
        bulwark.State.Action = EnemyAction.Stagger;
        bulwark.State.ActionEnd = test.World.Tick + 10;
        test.Run(11);
        bulwark.State.Action.ShouldNotBe(EnemyAction.Stagger);
        bulwark.IsToppled.ShouldBeFalse();
        int health = bulwark.State.Health;
        test.World.Combat.StrikeEnemy(bulwark, jab, jab.Power, player, bulwark.State.Position + Heading.Forward(bulwark.State.Yaw), bulwark.Center);
        (health - bulwark.State.Health).ShouldBeLessThan((int)jab.Power);
    }

    /// <summary>A monster that cannot be harmed for a moment still stands in the way.</summary>
    [Test]
    public void AnUntouchableMonsterIsStillThere()
    {
        foreach (bool isSafe in new[] { false, true })
        {
            TestWorld test = new();
            Player player = test.Join();
            test.Post.SafeUntil = isSafe ? int.MaxValue : 0;
            test.Place(player, new Vector3(0, 0, -3));
            Vector3 post = test.Post.State.Position;
            test.RunUntil(() => false, 60, () => player.Input = PlayerInput.From(InputButtons.None, Heading.Toward(player.State.Position, post, Vector3.Back)));
            Heading.Flat(player.State.Position - post).Length().ShouldBe(Tuning.PlayerRadius + test.Post.Definition.Radius, 0.1f, isSafe.ToString());
        }
    }

    /// <summary>A bulwark's slam shakes the ground and sends a shockwave out, and it leaves the bulwark open: the reaction command topples it.</summary>
    [Test]
    public void ASlamCanBeAnswered()
    {
        TestWorld test = new();
        Player player = test.Join();
        Player bystander = test.Join("Bystander");
        test.Place(player, new Vector3(0, 0, -12));
        test.Place(bystander, new Vector3(0, 0, -3));
        player.State.SafeUntil = int.MaxValue;
        Enemy bulwark = test.Spawn(EnemyKind.Bulwark, new Vector3(0, 0, -9.5f));
        bulwark.ReadyAt[1] = int.MaxValue;
        test.RunUntil(() => test.World.Zones.Any(zone => zone.State.Kind == ZoneKind.Shockwave && zone.State.IsHostile && zone.State.Owner == bulwark.Id), 900).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Quake && happened.Source == bulwark.Id);
        bulwark.State.Target.ShouldBe(player.Id);
        test.RunUntil(() => player.State.Reaction == ReactionKind.Topple, 200).ShouldBeTrue();
        player.State.ReactionTarget.ShouldBe(bulwark.Id);
        bulwark.IsToppled.ShouldBeFalse();
        test.Tap(player, InputButtons.Reaction);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Topple);
        test.RunUntil(() => bulwark.IsToppled, 60).ShouldBeTrue();
        bulwark.State.Action.ShouldBe(EnemyAction.Launched);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Reacted && happened.Value == (int)ReactionKind.Topple);
        test.Run(TestWorld.Content.Zones[ZoneKind.Shockwave].Duration);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Source == bulwark.Id && happened.Target == bystander.Id);
        bystander.State.Health.ShouldBeLessThan(Tuning.MaxHealth);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
    }

    /// <summary>A wisp shoots from afar: its bolt hurts whoever it reaches, and the reaction command sends the next one back at the wisp.</summary>
    [Test]
    public void ABoltCanBeSentBack()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -12));
        Enemy wisp = test.Spawn(EnemyKind.Wisp, new Vector3(0, 0, -4));
        wisp.ReadyAt[1] = int.MaxValue;
        test.RunUntil(() => test.World.Projectiles.Any(shot => shot.State.Owner == wisp.Id && shot.State.IsHostile), 900).ShouldBeTrue();
        test.RunUntil(() => player.State.Health < Tuning.MaxHealth, 240).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Source == wisp.Id && happened.Target == player.Id);
        int health = player.State.Health;

        test.RunUntil(() => player.State.Reaction == ReactionKind.None && !player.State.IsReeling, 120).ShouldBeTrue();
        test.RunUntil(() => player.State.Reaction == ReactionKind.Rebound, 900).ShouldBeTrue();
        test.Tap(player, InputButtons.Reaction);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Rebound);
        test.RunUntil(() => test.Events.Any(happened => happened.Kind == GameEventKind.Reflected && happened.Source == player.Id && happened.Target == wisp.Id), 30).ShouldBeTrue();
        Projectile bolt = test.World.Projectiles.Single(shot => shot.State.IsReflected);
        bolt.State.Owner.ShouldBe(player.Id);
        bolt.State.IsHostile.ShouldBeFalse();
        test.RunUntil(() => wisp.State.Health < wisp.State.MaxHealth, 240).ShouldBeTrue();
        player.State.Health.ShouldBe(health);
    }

    /// <summary>A wisp that someone stays close to blinks away, even with that someone right beneath it: it cannot be struck while it is going, and it turns up elsewhere on the plaza, well away from whoever chased it.</summary>
    [Test]
    public void AWispBlinksAway()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -6));
        Enemy wisp = test.Spawn(EnemyKind.Wisp, new Vector3(0, 0, -4));
        EnemyAttackDefinition blink = wisp.Definition.Attacks.Single(attack => attack.Style == EnemyAttackStyle.Blink);
        Only(wisp, blink);
        test.RunUntil(
            () => wisp.State.Action == EnemyAction.Strike && wisp.Attack == blink,
            900,
            () => player.Input = PlayerInput.From(InputButtons.None, Heading.Toward(player.State.Position, wisp.State.Position, Vector3.Forward))).ShouldBeTrue();
        player.Input = default;
        Vector3 from = wisp.State.Position;
        test.World.Combat.StrikeEnemy(wisp, test.Deathblow, test.Deathblow.Power, player, player.State.Position, wisp.Center).ShouldBe(StrikeOutcome.Missed);
        test.RunUntil(() => wisp.State.Action != EnemyAction.Strike, 60).ShouldBeTrue();
        Heading.FlatDistance(from, wisp.State.Position).ShouldBeGreaterThan(4);
        Heading.FlatDistance(player.State.Position, wisp.State.Position).ShouldBeInRange(6, 12);
        Heading.Flat(wisp.State.Position).Length().ShouldBeLessThanOrEqualTo(Tuning.ArenaRadius - 1.9f);
        wisp.State.Health.ShouldBe(wisp.State.MaxHealth);
        test.World.Combat.StrikeEnemy(wisp, test.Deathblow, test.Deathblow.Power, player, player.State.Position, wisp.Center).ShouldBe(StrikeOutcome.Landed);
    }

    /// <summary>The regent's dash can be met head-on with the reaction command, which stops it short.</summary>
    [Test]
    public void ADashCanBeMet()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -14));
        player.State.SafeUntil = int.MaxValue;
        Enemy regent = test.Spawn(EnemyKind.Regent, new Vector3(0, 0, -4));

        for (int attack = 0; attack < regent.ReadyAt.Length; attack++)
        {
            if (regent.Definition.Attacks[attack].Reaction != ReactionKind.Clash)
            {
                regent.ReadyAt[attack] = int.MaxValue;
            }
        }

        test.RunUntil(() => player.State.Reaction == ReactionKind.Clash, 900).ShouldBeTrue();
        player.State.ReactionTarget.ShouldBe(regent.Id);
        test.Tap(player, InputButtons.Reaction);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Clash);
        test.RunUntil(() => regent.State.Action is EnemyAction.Stagger or EnemyAction.Launched, 60).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Reacted && happened.Value == (int)ReactionKind.Clash);
        regent.State.Health.ShouldBeLessThan(regent.State.MaxHealth);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
    }

    /// <summary>Every blow of a reaction lands no matter how early or late it is taken, even on a monster that runs while the hero is in the middle of it.</summary>
    [Test]
    public void EveryReactionLands()
    {
        foreach ((EnemyKind kind, int attack, float distance) in new[] { (EnemyKind.Lancer, 1, 9), (EnemyKind.Bulwark, 0, 2.6f), (EnemyKind.Bulwark, 1, 8), (EnemyKind.Regent, 1, 10) })
        {
            List<int> missed = [];
            int taken = 0;

            for (int wait = 0; wait < 80; wait += 2)
            {
                TestWorld test = new();
                Player player = test.Join();
                test.Place(player, new Vector3(0, 0, -14));
                player.State.SafeUntil = int.MaxValue;
                Enemy enemy = test.Spawn(kind, new Vector3(0, 0, distance - 14));
                enemy.State.Health = enemy.State.MaxHealth = 9999;

                for (int other = 0; other < enemy.ReadyAt.Length; other++)
                {
                    enemy.ReadyAt[other] = other == attack ? 0 : int.MaxValue;
                }

                test.RunUntil(() => player.State.Reaction != ReactionKind.None, 900).ShouldBeTrue();
                test.Run(wait);

                if (player.State.Reaction == ReactionKind.None)
                {
                    continue;
                }

                taken++;
                test.Events.Clear();
                test.Tap(player, InputButtons.Reaction);
                MoveDefinition move = TestWorld.Content.Moves[(MoveId)player.State.Param];
                test.Run(move.Duration);

                if (test.Events.Count(happened => happened.Kind == GameEventKind.Hit && happened.Source == player.Id && happened.Target == enemy.Id) != move.Hits.Count)
                {
                    missed.Add(wait);
                }
            }

            taken.ShouldBeGreaterThan(5);
            missed.ShouldBeEmpty($"{kind} {attack}");
        }
    }

    /// <summary>The regent strikes from afar with a fan of stars that seek whoever it has chosen, and comes down from a leap with a shockwave.</summary>
    [Test]
    public void TheRegentStrikesFromAfar()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -14));
        Enemy regent = test.Spawn(EnemyKind.Regent, new Vector3(0, 0, -2));
        EnemyAttackDefinition volley = regent.Definition.Attacks.Single(attack => attack.Shots.Count > 0);
        EnemyAttackDefinition leap = regent.Definition.Attacks.Single(attack => attack.Zone is not null);
        Only(regent, volley);
        test.RunUntil(() => test.World.Projectiles.Count > 0, 900).ShouldBeTrue();
        Projectile[] stars = [.. test.World.Projectiles];
        stars.Length.ShouldBe(volley.Shots[0].Count);
        stars.Length.ShouldBeGreaterThan(1);
        stars.ShouldAllBe(star => star.State.Owner == regent.Id && star.State.IsHostile && star.Target == player.Id);
        stars.Select(star => MathF.Round(Heading.Of(star.State.Velocity), 2)).Distinct().Count().ShouldBe(stars.Length);
        test.RunUntil(() => player.State.Health < Tuning.MaxHealth, 300).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Source == regent.Id && happened.Target == player.Id);

        test.RunUntil(() => test.World.Projectiles.Count == 0, 400).ShouldBeTrue();
        test.Place(player, new Vector3(0, 0, -14));
        player.State.SafeUntil = int.MaxValue;
        Only(regent, leap);
        test.RunUntil(() => test.World.Zones.Any(zone => zone.State.Kind == ZoneKind.Shockwave && zone.State.Owner == regent.Id), 900).ShouldBeTrue();
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Quake && happened.Source == regent.Id);
        Heading.FlatDistance(regent.State.Position, player.State.Position).ShouldBeLessThan(4);
    }

    /// <summary>
    /// In the tide form the attack lets bolts fly at the target instead of swinging the blade, while the hero keeps walking and may
    /// jump: two single bolts, a fan of three and a burst of five to finish, which hurt what they reach.
    /// </summary>
    [Test]
    public void TheTideFormShoots()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy post = test.Post;
        Vector3 place = new(0, 0, -8);
        test.Place(player, place, Heading.Of(post.State.Position - place));
        player.State.Surge = Tuning.MaxSurge;
        test.Order(player, CommandCode.Tide);
        test.RunUntil(() => player.State.Form == FormId.Tide && player.State.Action == PlayerAction.Idle, 200).ShouldBeTrue();
        List<MoveId> moves = [];
        List<int> shots = [];

        for (int press = 0; press < 4; press++)
        {
            int pressed = test.World.Tick;
            test.Tap(player, InputButtons.Attack);
            moves.Add((MoveId)player.State.Param);
            player.State.Target.ShouldBe(post.Id);
            float from = player.State.Position.X;
            test.Hold(player, TestWorld.Content.Moves[moves[press]].Shots[0].Tick, InputButtons.None, Vector3.Right);
            player.State.Position.X.ShouldBeGreaterThan(from + 0.2f);
            Projectile[] flying = [.. test.World.Projectiles.Where(shot => shot.State.StartTick >= pressed)];
            flying.ShouldAllBe(shot => shot.State.Owner == player.Id && !shot.State.IsHostile && shot.Target == post.Id);
            shots.Add(flying.Length);
            test.RunTo(player, move => press == 3 ? move.Duration : move.Cancel);
        }

        moves.ShouldBe([MoveId.Shot1, MoveId.Shot2, MoveId.Shot3, MoveId.TideFinish]);
        shots.ShouldBe([1, 1, 3, 5]);
        test.RunUntil(() => test.World.Projectiles.Count == 0, 120).ShouldBeTrue();
        test.Events.Count(happened => happened.Kind == GameEventKind.Hit && happened.Source == player.Id && happened.Target == post.Id).ShouldBeGreaterThanOrEqualTo(6);

        test.Tap(player, InputButtons.Attack);
        ((MoveId)player.State.Param).ShouldBe(MoveId.Shot1);
        test.Tap(player, InputButtons.Jump);
        player.State.Grounded.ShouldBeFalse();
        ((MoveId)player.State.Param).ShouldBe(MoveId.Shot1);
        test.RunUntil(() => player.State.Grounded && player.State.Action == PlayerAction.Idle, 200).ShouldBeTrue();

        int end = player.State.FormEnd;
        int surge = player.State.Surge;
        test.World.SpawnOrb(OrbKind.Surge, player.State.Center);
        test.RunUntil(() => test.World.Orbs.Count == 0, 120).ShouldBeTrue();
        player.State.FormEnd.ShouldBe(end + Tuning.FormTicksPerOrb);
        player.State.Surge.ShouldBe(surge);
    }

    /// <summary>An orb nobody comes near fades after a while, and one on its way to someone who falls is lost.</summary>
    [Test]
    public void OrbsDoNotLast()
    {
        TestWorld test = new();
        Player player = test.Join();
        test.Place(player, new Vector3(0, 0, -15));
        player.State.Health = 50;
        test.World.SpawnOrb(OrbKind.Health, new Vector3(0, 1, 15));
        test.Run(SimTime.Ticks(20));
        test.World.Orbs.Count.ShouldBe(1);
        test.World.Orbs[0].State.Collector.ShouldBe(0);
        test.Run(SimTime.Ticks(6));
        test.World.Orbs.ShouldBeEmpty();
        player.State.Health.ShouldBe(50);

        test.World.SpawnOrb(OrbKind.Health, player.State.Center);
        Orb flying = test.World.Orbs[0];
        test.RunUntil(() => flying.State.Collector == player.Id, 120).ShouldBeTrue();
        test.World.Combat.StrikePlayer(player, test.Deathblow, test.Deathblow.Power, 0, Vector3.Zero, player.State.Center);
        test.Run(OrbSystem.FlightTicks + 2);
        test.World.Orbs.ShouldNotContain(flying);
        player.State.Health.ShouldBe(0);
    }

    // Leaves an enemy a single attack, which it may use at once.
    private void Only(Enemy enemy, EnemyAttackDefinition wanted)
    {
        for (int attack = 0; attack < enemy.ReadyAt.Length; attack++)
        {
            enemy.ReadyAt[attack] = enemy.Definition.Attacks[attack] == wanted ? 0 : int.MaxValue;
        }
    }

    private void Wield(Player player, WeaponId weapon)
    {
        player.State.Kit |= Kit.Knife | Kit.Pole | Kit.Mallet;
        player.State.Weapon = weapon;
    }
}
