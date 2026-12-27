namespace Markwardt.LingeringSky;

/// <summary>What the creatures of the void do in a fight: each of their attacks can land and can be answered, and none of them gets out of hand or out of reach.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class BeastTests(Node testScene) : TestClass(testScene)
{
    private readonly EnemyKind[] beasts = [EnemyKind.Darter, EnemyKind.Brood, EnemyKind.Longjaw, EnemyKind.Toller, EnemyKind.Magpie, EnemyKind.Sack];
    private readonly HitDefinition cut = new() { Start = 0, End = 1, Reach = 1.4f, Height = 0.95f, Radius = 0.9f, Power = 12, Push = 2, Stun = 20 };

    /// <summary>Everybody can see an attack coming for at least half a second, and is given time to answer it afterwards.</summary>
    [Test]
    public void EveryAttackWarnsAndTires()
    {
        foreach (EnemyDefinition beast in beasts.Select(kind => TestWorld.Content.Enemies[kind]))
        {
            foreach (EnemyAttackDefinition attack in beast.Attacks)
            {
                string name = $"{beast.Name}: {attack.Name}";
                attack.Windup.ShouldBeInRange(30, 60, name);
                attack.Recover.ShouldBeGreaterThanOrEqualTo(40, name);
                attack.Reaction.ShouldBe(ReactionKind.None, name);
                attack.Hits.ShouldAllBe(hit => hit.Power <= 12, name);
                (attack.FollowedBy is null || beast.Attacks.Any(next => next.Name == attack.FollowedBy)).ShouldBeTrue(name);
                (attack.Spawns is null || (attack.SpawnCount > 0 && attack.SpawnCap >= attack.SpawnCount && attack.SpawnTick < attack.Strike)).ShouldBeTrue(name);
            }

            // They belong to the story, so no round ever draws one.
            beast.Threat.ShouldBe(0, beast.Name);
        }
    }

    /// <summary>Whoever stands still is struck by every attack that is made to strike, at the range it is used at.</summary>
    [Test]
    public void EveryAttackLands()
    {
        foreach ((EnemyKind kind, EnemyAttackDefinition attack) in Attacks(attack => attack.Hits.Count > 0 || attack.Shots.Count > 0))
        {
            foreach (float share in new[] { 0.15f, 0.85f })
            {
                string name = $"{kind}: {attack.Name} at {share}";
                (TestWorld test, Player player, Enemy beast) = Face(kind, attack, Mathf.Lerp(attack.MinRange, MathF.Min(attack.MaxRange, 12), share));
                test.RunUntil(() => IsStruck(test, player), attack.Duration + 200).ShouldBeTrue(name);
                (player.State.Health < Tuning.MaxHealth).ShouldBe(attack.Hits.All(hit => hit.Power > 0), name);
                player.State.IsAlive.ShouldBeTrue(name);
            }
        }
    }

    /// <summary>A guard raised in time stops every attack, breaks off those that are not armored and sends back what was thrown.</summary>
    [Test]
    public void EveryAttackCanBeGuarded()
    {
        foreach ((EnemyKind kind, EnemyAttackDefinition attack) in Attacks(attack => attack.Hits.Count > 0))
        {
            HitDefinition hit = attack.Hits[0];
            (TestWorld test, Player player, Enemy beast) = Face(kind, attack, attack.Style == EnemyAttackStyle.Charge ? attack.MinRange + 3 : attack.MinRange);

            // A charge is met when it is close, and any other blow when it is due.
            bool isGuarded = test.RunUntil(() => Has(test, GameEventKind.Guarded, player), attack.Duration, () => player.Input = IsDue(test, player, beast, attack, hit) ? PlayerInput.From(InputButtons.Guard, Vector3.Zero) : default);
            isGuarded.ShouldBeTrue($"{kind}: {attack.Name}");
            IsStruck(test, player).ShouldBeFalse($"{kind}: {attack.Name}");
            (beast.State.Action == EnemyAction.Stagger).ShouldBe(!attack.IsArmored, $"{kind}: {attack.Name}");
        }

        foreach ((EnemyKind kind, EnemyAttackDefinition attack) in Attacks(attack => attack.Shots.Count > 0))
        {
            (TestWorld test, Player player, Enemy beast) = Face(kind, attack, 7);
            int health = beast.State.Health;
            test.RunUntil(() => Has(test, GameEventKind.Reflected, player), attack.Duration + 200, () => player.Input = test.World.Projectiles.Any(shot => shot.State.IsHostile && shot.State.Position.DistanceTo(player.State.Center) < 2.4f) ? PlayerInput.From(InputButtons.Guard, Vector3.Zero) : default).ShouldBeTrue($"{kind}: {attack.Name}");
            player.Input = default;
            test.RunUntil(() => beast.State.Health < health, 240, () => player.State.SafeUntil = int.MaxValue).ShouldBeTrue($"{kind}: {attack.Name}");

            // The bell reels from its own sound.
            (kind != EnemyKind.Toller || beast.State.Action == EnemyAction.Stagger).ShouldBeTrue($"{kind}: {attack.Name}");
        }
    }

    /// <summary>One step aside, once it has set off, is enough to let a charge go by.</summary>
    [Test]
    public void AChargeCanBeSidestepped()
    {
        foreach ((EnemyKind kind, EnemyAttackDefinition attack) in Attacks(attack => attack.Style == EnemyAttackStyle.Charge))
        {
            (TestWorld test, Player player, Enemy beast) = Face(kind, attack, MathF.Max(attack.MinRange, 4));
            test.RunUntil(() => beast.State.Action == EnemyAction.Strike, attack.Windup + 2).ShouldBeTrue();
            test.Tap(player, InputButtons.Guard, Vector3.Right);
            player.State.Action.ShouldBe(PlayerAction.Dodge, $"{kind}: {attack.Name}");
            test.Run(attack.Strike);
            IsStruck(test, player).ShouldBeFalse($"{kind}: {attack.Name}");
            beast.State.Action.ShouldNotBe(EnemyAction.Roam, $"{kind}: {attack.Name}");
        }
    }

    /// <summary>The rings that run over the ground strike whoever stands in their way and pass beneath whoever jumps.</summary>
    [Test]
    public void WavesCanBeJumped()
    {
        foreach ((EnemyKind kind, EnemyAttackDefinition attack) in Attacks(attack => attack.Zone is not null))
        {
            foreach (bool jumps in new[] { false, true })
            {
                string name = $"{kind}: {attack.Name}, {(jumps ? "jumping" : "standing")}";
                (TestWorld test, Player player, Enemy beast) = Face(kind, attack, 4);
                test.RunUntil(() => test.World.Zones.Count > 0, attack.Duration, () =>
                {
                    // It comes down on whoever it is after, so the player keeps away from that place until it has.
                    player.State.Position = beast.State.Position + new Vector3(0, 0, 5);
                }).ShouldBeTrue(name);
                Zone wave = test.World.Zones[0];
                float speed = TestWorld.Content.Zones[wave.State.Kind].WaveSpeed;
                float Left()
                    => Heading.FlatDistance(wave.State.Position, player.State.Position) - (speed * (test.World.Tick - wave.State.StartTick) * SimTime.Delta);
                test.RunUntil(() => Left() < 1.6f, 120).ShouldBeTrue(name);
                IsStruck(test, player).ShouldBeFalse(name);
                test.Hold(player, 14, jumps ? InputButtons.Jump : InputButtons.None);
                test.Run(30);
                IsStruck(test, player).ShouldBe(!jumps, name);
            }
        }
    }

    /// <summary>A brood lets motes out two at a time, and never more than it may have around it, however long nobody deals with them.</summary>
    [Test]
    public void ABroodKnowsWhenItIsEnough()
    {
        (TestWorld test, Player player, Enemy brood) = Meet(EnemyKind.Brood, 6);
        EnemyAttackDefinition spill = brood.Definition.Attacks.Single(attack => attack.Spawns is not null);
        int most = 0;
        int before = 0;

        for (int tick = 0; tick < SimTime.Ticks(120); tick++)
        {
            player.State.SafeUntil = int.MaxValue;
            test.Run();
            int motes = test.World.Enemies.Count(enemy => enemy.Definition.Kind == EnemyKind.Mote && enemy.State.Action != EnemyAction.Dying);
            (motes - before).ShouldBeInRange(-spill.SpawnCap, spill.SpawnCount);
            before = motes;
            most = Math.Max(most, motes);
        }

        most.ShouldBe(spill.SpawnCap);
        Enemy gone = test.World.Enemies.First(enemy => enemy.Definition.Kind == EnemyKind.Mote);
        test.World.Combat.StrikeEnemy(gone, test.Deathblow, test.Deathblow.Power, player, player.State.Position, gone.Center);
        test.RunUntil(() => test.World.Enemies.Count(enemy => enemy.Definition.Kind == EnemyKind.Mote && enemy.State.Action != EnemyAction.Dying) == spill.SpawnCap, 1800, () => player.State.SafeUntil = int.MaxValue).ShouldBeTrue("one that falls makes room for another");
    }

    /// <summary>Two minutes against the Magpie, first whole and then desperate: whoever stays with it on foot can always strike it again within three seconds.</summary>
    [Test]
    public void TheMagpieStaysInReach()
    {
        (TestWorld test, Player player, Enemy magpie) = Meet(EnemyKind.Magpie, 6);
        HashSet<string> seen = [];
        int since = 0;
        int longest = 0;
        int open = 0;
        int ticks = SimTime.Ticks(120);

        for (int tick = 0; tick < ticks; tick++)
        {
            if (tick == ticks / 3)
            {
                magpie.State.Health = magpie.State.MaxHealth / 2;
            }

            player.State.Health = Tuning.MaxHealth;
            Vector3 toward = Heading.Toward(player.State.Position, magpie.State.Position, Vector3.Back);
            player.Input = PlayerInput.From(InputButtons.None, Heading.FlatDistance(player.State.Position, magpie.State.Position) > 1.9f ? toward : Vector3.Zero);
            test.Run();
            seen.Add(magpie.State.Action is EnemyAction.Strike ? magpie.Attack?.Name ?? "" : "");
            Vector3 blow = Heading.Flat(player.State.Position) + (Heading.Toward(player.State.Position, magpie.State.Position, Vector3.Back) * cut.Reach) + new Vector3(0, cut.Height, 0);
            bool isInReach = magpie.State.IsTargetable && test.World.Tick >= magpie.SafeUntil && test.World.Combat.Touches(blow, cut.Radius, magpie.State.Position, magpie.Definition.Radius, magpie.Definition.Height, out Vector3 _);
            since = isInReach ? 0 : since + 1;
            longest = Math.Max(longest, since);
            open += isInReach ? 1 : 0;
        }

        seen.ShouldBeSubsetOf([.. magpie.Definition.Attacks.Select(attack => attack.Name), ""]);
        seen.Count.ShouldBeGreaterThanOrEqualTo(6, string.Join(", ", seen));
        seen.ShouldContain("Shine Dive");
        longest.ShouldBeLessThanOrEqualTo(SimTime.Ticks(3));
        ((float)open / ticks).ShouldBeGreaterThan(0.4f);
    }

    /// <summary>The Magpie comes down where whoever it is after stands and is dazed for about two seconds, in which it does nothing.</summary>
    [Test]
    public void ADiveEndsInADaze()
    {
        EnemyDefinition definition = TestWorld.Content.Enemies[EnemyKind.Magpie];
        EnemyAttackDefinition dive = definition.Attacks.Single(attack => attack.Style == EnemyAttackStyle.Leap);
        (TestWorld test, Player player, Enemy magpie) = Face(EnemyKind.Magpie, dive, 6);
        player.State.SafeUntil = int.MaxValue;
        float highest = 0;
        test.RunUntil(() => magpie.State.Action == EnemyAction.Recover, dive.Windup + dive.Strike + 2, () => highest = MathF.Max(highest, magpie.State.Position.Y)).ShouldBeTrue();
        highest.ShouldBe(dive.Arc, 0.3f);
        magpie.State.Position.Y.ShouldBe(0, 0.01f);
        (magpie.State.ActionEnd - test.World.Tick).ShouldBeInRange(SimTime.Ticks(1.9f), SimTime.Ticks(2.3f));
        int health = magpie.State.Health;
        test.World.Combat.StrikeEnemy(magpie, cut, cut.Power, player, player.State.Position, magpie.Center).ShouldBe(StrikeOutcome.Landed);
        magpie.State.Health.ShouldBeLessThan(health);
    }

    /// <summary>Those that are strong shake themselves free when they are struck again and again, and stand their ground for a while. A finisher does nothing to them then but harm.</summary>
    [Test]
    public void NoneCanBeHeldHelpless()
    {
        foreach (EnemyKind kind in new[] { EnemyKind.Brood, EnemyKind.Longjaw, EnemyKind.Toller, EnemyKind.Magpie })
        {
            (TestWorld test, Player player, Enemy beast) = Meet(kind, 2);
            beast.NextThink = int.MaxValue;
            HitDefinition finisher = cut with { Flags = HitFlags.Finisher };
            Strike(finisher);
            beast.State.Action.ShouldBe(EnemyAction.Stagger, kind.ToString());

            for (int blow = 1; blow < beast.Definition.Poise; blow++)
            {
                Strike(cut);
                beast.State.Action.ShouldBe(EnemyAction.Stagger, $"{kind} after {blow}");
            }

            Strike(cut);
            beast.State.Action.ShouldBe(EnemyAction.Roam, kind.ToString());
            test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Revenge && happened.Source == beast.Id, kind.ToString());
            test.World.Zones.Any(zone => zone.State.Kind == ZoneKind.WingBurst).ShouldBe(kind == EnemyKind.Magpie, kind.ToString());
            test.Run(60);
            int health = beast.State.Health;
            Strike(finisher);
            beast.State.Health.ShouldBeLessThan(health, kind.ToString());
            beast.State.Action.ShouldNotBe(EnemyAction.Stagger, kind.ToString());
            test.Run(SimTime.Ticks(5));
            Strike(finisher);
            beast.State.Action.ShouldBe(EnemyAction.Stagger, kind.ToString());

            void Strike(HitDefinition hit)
            {
                player.State.SafeUntil = int.MaxValue;
                test.World.Combat.StrikeEnemy(beast, hit, hit.Power, player, player.State.Position, beast.Center);
                test.Run(4);
            }
        }
    }

    /// <summary>The Magpie is only beaten by a finisher, and then takes its time to leave.</summary>
    [Test]
    public void TheMagpieLeavesWhenItIsBeaten()
    {
        (TestWorld test, Player player, Enemy magpie) = Meet(EnemyKind.Magpie, 3);
        test.World.Combat.StrikeEnemy(magpie, cut, 100000, player, player.State.Position, magpie.Center);
        magpie.State.Health.ShouldBe(1);
        test.Slay(player);
        magpie.State.Action.ShouldBe(EnemyAction.Dying);
        test.Run(magpie.Definition.FallTicks - 5);
        test.World.Enemies.ShouldContain(magpie);
        test.Run(10);
        test.World.Enemies.ShouldNotContain(magpie);
    }

    /// <summary>The second lunge of a desperate longjaw comes right after the first one, without a rest in between.</summary>
    [Test]
    public void ALongjawLungesTwice()
    {
        EnemyAttackDefinition first = TestWorld.Content.Enemies[EnemyKind.Longjaw].Attacks.Single(attack => attack.FollowedBy is not null);
        (TestWorld test, Player player, Enemy longjaw) = Face(EnemyKind.Longjaw, first, 5);
        player.State.SafeUntil = int.MaxValue;
        test.RunUntil(() => longjaw.Attack?.Name == first.FollowedBy, first.Windup + first.Strike + 3).ShouldBeTrue();
        longjaw.State.Action.ShouldBe(EnemyAction.Windup);
        test.RunUntil(() => longjaw.State.Action == EnemyAction.Recover, 200, () => player.State.SafeUntil = int.MaxValue).ShouldBeTrue();
    }

    /// <summary>The sack goes for whoever comes near although nothing is at stake, floors them, and hangs where it hangs whatever is done to it.</summary>
    [Test]
    public void TheSackStaysWhereItHangs()
    {
        (TestWorld test, Player player, Enemy sack) = Meet(EnemyKind.Sack, 1);
        Vector3 place = sack.State.Position;
        test.RunUntil(() => player.State.Action is PlayerAction.Tumble or PlayerAction.Down, 600).ShouldBeTrue();
        (Tuning.MaxHealth - player.State.Health).ShouldBeLessThanOrEqualTo(1);
        HitFlags[] ways = [HitFlags.None, HitFlags.Finisher, HitFlags.Launch | HitFlags.Finisher, HitFlags.Slam | HitFlags.Finisher, HitFlags.Magic, HitFlags.Tumble | HitFlags.Finisher];

        for (int blow = 0; blow < 60; blow++)
        {
            HitDefinition hit = cut with { Power = 900, Push = 15, Lift = 8, Flags = ways[blow % ways.Length] };
            test.World.Combat.StrikeEnemy(sack, hit, hit.Power, player, player.State.Position, sack.Center);
            test.Run(9);
            sack.State.Position.ShouldBe(place, $"after blow {blow}");
        }

        sack.State.IsTargetable.ShouldBeTrue();
        sack.State.Health.ShouldBeGreaterThan(0);
        test.Place(player, place + new Vector3(0, 0, 12));
        int swings = 0;

        for (int tick = 0; tick < 1200; tick++)
        {
            test.Run();
            swings += sack.State.Action == EnemyAction.Windup ? 1 : 0;
        }

        swings.ShouldBe(0, "it has nobody to swing at");
        sack.State.Health.ShouldBe(sack.State.MaxHealth);
    }

    private IEnumerable<(EnemyKind Kind, EnemyAttackDefinition Attack)> Attacks(Func<EnemyAttackDefinition, bool> isMeant)
        => beasts.SelectMany(kind => TestWorld.Content.Enemies[kind].Attacks.Where(isMeant).Select(attack => (kind, attack)));

    // A creature and a player who has it in front of them.
    private (TestWorld Test, Player Player, Enemy Beast) Meet(EnemyKind kind, float gap)
    {
        TestWorld test = new();
        test.World.Clear();
        Player player = test.Join();
        Enemy beast = test.Spawn(kind, new Vector3(0, 0, -6));
        beast.State.Yaw = 0;
        test.Place(player, beast.State.Position + new Vector3(0, 0, gap + beast.Definition.Radius + Tuning.PlayerRadius), MathF.PI);
        return (test, player, beast);
    }

    // The same with one of its attacks begun.
    private (TestWorld Test, Player Player, Enemy Beast) Face(EnemyKind kind, EnemyAttackDefinition attack, float gap)
    {
        (TestWorld test, Player player, Enemy beast) = Meet(kind, gap);
        beast.State.Target = player.Id;
        beast.State.Action = EnemyAction.Windup;
        beast.State.Attack = beast.Definition.Attacks.TakeWhile(other => other != attack).Count();
        beast.State.ActionStart = test.World.Tick;
        beast.State.ActionEnd = test.World.Tick + attack.Windup;
        beast.AttackStart = test.World.Tick;
        test.Events.Clear();
        return (test, player, beast);
    }

    private bool IsDue(TestWorld test, Player player, Enemy beast, EnemyAttackDefinition attack, HitDefinition hit)
    {
        int time = beast.State.Action switch
        {
            EnemyAction.Windup => test.World.Tick - beast.State.ActionEnd,
            EnemyAction.Strike => test.World.Tick - beast.State.ActionStart,
            _ => int.MinValue
        };
        float gap = Heading.FlatDistance(player.State.Position, beast.State.Position) - beast.Definition.Radius;
        return attack.Style == EnemyAttackStyle.Charge ? time >= 0 && gap < 3.4f : time >= hit.Start - 4;
    }

    private bool IsStruck(TestWorld test, Player player)
        => Has(test, GameEventKind.Hit, player);

    private bool Has(TestWorld test, GameEventKind kind, Player player)
        => test.Events.Any(happened => happened.Kind == kind && (kind == GameEventKind.Reflected ? happened.Source : happened.Target) == player.Id);
}
