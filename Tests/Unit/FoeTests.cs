namespace Markwardt.LingeringSky;

/// <summary>The people one can fight in the story: the outsiders, who are not to be beaten, and a friend who only shoves.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class FoeTests(Node testScene) : TestClass(testScene)
{
    private readonly EnemyKind[] outsiders = [EnemyKind.Cas, EnemyKind.Vell, EnemyKind.Outsider];
    private readonly HitDefinition jab = new() { Start = 0, End = 1, Power = 20, Push = 3 };

    /// <summary>The outsiders hurt little, but floor a hero with every attack, each of which is announced well ahead and can be blocked or stepped out of. The friend does no harm at all and pushes the harder.</summary>
    [Test]
    public void TheyHurtLittle()
    {
        foreach (EnemyKind kind in outsiders)
        {
            EnemyDefinition foe = TestWorld.Content.Enemies[kind];
            foe.Kind.ShouldBe(kind);
            foe.IsUnbeatable.ShouldBeTrue(foe.Name);
            foe.IsFoe.ShouldBeTrue(foe.Name);
            foe.Parry.ShouldBeInRange(0.5f, 0.95f, foe.Name);
            foe.Attacks.Count.ShouldBeInRange(2, 3, foe.Name);

            foreach (EnemyAttackDefinition attack in foe.Attacks)
            {
                attack.Windup.ShouldBeGreaterThanOrEqualTo(30, attack.Name);
                attack.Hits.ShouldAllBe(hit => hit.Power >= 3 && hit.Power <= 8 && !hit.Flags.HasFlag(HitFlags.Unblockable), attack.Name);
                attack.Hits[^1].Flags.HasFlag(HitFlags.Tumble).ShouldBeTrue(attack.Name);
            }
        }

        EnemyDefinition friend = TestWorld.Content.Enemies[EnemyKind.Tipper];
        (friend.Kind, friend.IsFoe, friend.IsPlayful, friend.Health).ShouldBe((EnemyKind.Tipper, false, true, 9999));
        friend.Attacks.Select(attack => (attack.Name, attack.Windup)).ShouldBe([("Shove", 36), ("Long Shove", 44)]);
        friend.Attacks.SelectMany(attack => attack.Hits).ShouldAllBe(hit => hit.Power == 0 && hit.Push >= 9 && !hit.Flags.HasFlag(HitFlags.Tumble) && !hit.Flags.HasFlag(HitFlags.Unblockable));
    }

    /// <summary>No blow, however hard, fells an outsider.</summary>
    [Test]
    public void AnOutsiderIsNotBeaten()
    {
        foreach (EnemyKind kind in outsiders)
        {
            TestWorld test = new();
            Player player = test.Join();
            Enemy foe = test.Spawn(kind, new Vector3(0, 0, 4));

            for (int blow = 0; blow < 12; blow++)
            {
                foe.SafeUntil = 0;
                test.World.Combat.StrikeEnemy(foe, test.Deathblow, test.Deathblow.Power, player, foe.State.Position - Heading.Forward(foe.State.Yaw), foe.State.Position);
            }

            foe.State.Health.ShouldBe(1, foe.Definition.Name);
            foe.State.Action.ShouldNotBe(EnemyAction.Dying, foe.Definition.Name);
            test.Run(120);
            test.World.Enemies.ShouldContain(foe);
            foe.State.Action.ShouldNotBe(EnemyAction.Dying, foe.Definition.Name);
        }
    }

    /// <summary>An outsider who waits turns aside most blows from the front, and stands as if nothing had been. One from behind, one that meets them in an attack of their own and magic all land.</summary>
    [Test]
    public void AnOutsiderTurnsBlowsAside()
    {
        foreach (EnemyKind kind in outsiders)
        {
            float parry = TestWorld.Content.Enemies[kind].Parry;
            Parried(kind, EnemyAction.Roam, 1).ShouldBe(parry, 0.12f, kind.ToString());
            Parried(kind, EnemyAction.Roam, -1).ShouldBe(0, kind.ToString());
            Parried(kind, EnemyAction.Windup, 1).ShouldBe(0, kind.ToString());
            Parried(kind, EnemyAction.Recover, 1).ShouldBe(0, kind.ToString());
            Parried(kind, EnemyAction.Roam, 1, HitFlags.Magic).ShouldBe(0, kind.ToString());
        }

        Parried(EnemyKind.Lancer, EnemyAction.Roam, 1).ShouldBe(0);
    }

    /// <summary>A friend shoves whoever is near, harder than a jab, and takes no health with it. A guard holds against it, and no blow ever fells them.</summary>
    [Test]
    public void AFriendOnlyShoves()
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy friend = test.Spawn(EnemyKind.Tipper, new Vector3(0, 0, 3));
        test.Place(player, new Vector3(0, 0, 1));
        float farthest = 0;
        test.RunUntil(() => friend.State.Action == EnemyAction.Windup, 600).ShouldBeTrue();

        for (int tick = 0; tick < 500; tick++)
        {
            test.Run();
            farthest = MathF.Max(farthest, Heading.Flat(player.State.Velocity).Length());
        }

        farthest.ShouldBeGreaterThan(5);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && happened.Source == friend.Id && happened.Target == player.Id);

        test.Place(player, new Vector3(0, 0, -15));
        Vector3 front = player.State.Position + Heading.Forward(player.State.Yaw);
        test.RunUntil(() => player.State.Action == PlayerAction.Idle, 120).ShouldBeTrue();
        test.Place(player, new Vector3(0, 0, -15));
        test.Tap(player, InputButtons.Guard);
        HitDefinition shove = friend.Definition.Attacks[0].Hits[0];
        test.World.Combat.StrikePlayer(player, shove, shove.Power, friend.Id, front, front).ShouldBe(StrikeOutcome.Parried);

        for (int blow = 0; blow < 30; blow++)
        {
            test.World.Combat.StrikeEnemy(friend, test.Deathblow, test.Deathblow.Power, player, player.State.Position, friend.State.Position);
        }

        friend.State.Action.ShouldNotBe(EnemyAction.Dying);
        friend.State.Health.ShouldBeGreaterThan(0);

        // The post in the lobby is no foe either, and strikes nobody.
        test.Place(player, test.Post.State.Position + new Vector3(0, 0, 1.5f));
        test.Run(300);
        test.Post.State.Action.ShouldBe(EnemyAction.Roam);
    }

    // The share of many blows that do nothing to somebody who does something, from the front or from behind.
    private float Parried(EnemyKind kind, EnemyAction action, int side, HitFlags flags = HitFlags.None)
    {
        TestWorld test = new();
        Player player = test.Join();
        Enemy foe = test.Spawn(kind, new Vector3(0, 0, 4));
        int blows = 200;
        int parried = 0;

        for (int blow = 0; blow < blows; blow++)
        {
            foe.State.Action = action;
            foe.State.Health = foe.State.MaxHealth;
            foe.SafeUntil = 0;
            test.World.Combat.StrikeEnemy(foe, jab with { Flags = flags }, jab.Power, player, foe.State.Position + (Heading.Forward(foe.State.Yaw) * side), foe.State.Position);
            bool isWhole = foe.State.Health == foe.State.MaxHealth;
            isWhole.ShouldBe(foe.State.Action == action && action == EnemyAction.Roam && isWhole);
            parried += isWhole ? 1 : 0;
        }

        test.Run();
        test.Events.Count(happened => happened.Kind == GameEventKind.Deflected && happened.Target == foe.Id).ShouldBe(parried);
        return parried / (float)blows;
    }
}
