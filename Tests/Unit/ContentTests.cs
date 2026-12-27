namespace Markwardt.LingeringSky;

/// <summary>The game content hangs together.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ContentTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;

    /// <summary>Every move there is a name for is defined, and its timing makes sense.</summary>
    [Test]
    public void MovesAreComplete()
    {
        foreach (MoveId id in Enum.GetValues<MoveId>().Where(id => id != MoveId.None))
        {
            MoveDefinition move = content.Moves[id];
            move.Id.ShouldBe(id);
            move.Name.ShouldNotBeNullOrWhiteSpace();
            move.Cancel.ShouldBeLessThanOrEqualTo(move.Duration);
            move.LungeEnd.ShouldBeLessThanOrEqualTo(move.Duration);

            // A move is performed from the tick after the one it begins in, so nothing can happen at tick zero.
            move.RiseTick.ShouldNotBe(0);
            move.Hop.ShouldBeGreaterThan(0);

            foreach (HitDefinition hit in move.Hits)
            {
                hit.Start.ShouldBeGreaterThan(0);
                hit.End.ShouldBeGreaterThan(hit.Start);
                hit.End.ShouldBeLessThanOrEqualTo(move.Duration);
            }

            foreach (ShotDefinition shot in move.Shots)
            {
                shot.Tick.ShouldBeLessThan(move.Cancel);
                shot.Count.ShouldBeGreaterThan(0);
            }
        }

        content.Moves.Find(MoveId.None).ShouldBeNull();
    }

    /// <summary>Every form names moves that exist and ends its chains in finishers.</summary>
    [Test]
    public void FormsAreComplete()
    {
        foreach (FormId id in Enum.GetValues<FormId>())
        {
            FormDefinition form = content.Forms[id];
            form.Id.ShouldBe(id);
            form.GroundChain.ShouldNotBeEmpty();
            form.AirChain.ShouldNotBeEmpty();

            foreach (MoveId move in form.GroundChain.Concat(form.AirChain))
            {
                content.Moves[move].IsFinisher.ShouldBeFalse();
            }

            content.Moves[form.GroundFinisher].IsFinisher.ShouldBeTrue();
            content.Moves[form.CrowdFinisher].IsFinisher.ShouldBeTrue();
            content.Moves[form.AirFinisher].IsFinisher.ShouldBeTrue();

            if (id != FormId.Base)
            {
                form.Cost.ShouldBeInRange(1, Tuning.MaxSurge);
                form.Duration.ShouldBeGreaterThan(0);
            }
        }
    }

    /// <summary>Every spell can be found by the command that casts it and does something.</summary>
    [Test]
    public void SpellsAreComplete()
    {
        foreach (SpellId id in Enum.GetValues<SpellId>().Where(id => id != SpellId.None))
        {
            SpellDefinition spell = content.Spells[id];
            spell.Id.ShouldBe(id);
            Enum.IsDefined((CommandCode)(int)id).ShouldBeTrue();
            ((CommandCode)(int)id).ToString().ShouldBe(spell.Name);
            (spell.Zone is not null || spell.Projectile is not null).ShouldBeTrue();
            spell.Release.ShouldBeLessThan(spell.Cancel);
            spell.Cancel.ShouldBeLessThanOrEqualTo(spell.Duration);
            spell.Cost.ShouldBeLessThanOrEqualTo(Tuning.MaxMagic);
        }

        content.Spells.Find(SpellId.None).ShouldBeNull();
        content.Spells.Find((SpellId)(int)CommandCode.Tonic).ShouldBeNull();
    }

    /// <summary>Every kind of thing is found under its own kind.</summary>
    [Test]
    public void BooksAreInOrder()
    {
        foreach (ProjectileKind kind in Enum.GetValues<ProjectileKind>())
        {
            content.Projectiles[kind].Kind.ShouldBe(kind);
        }

        foreach (ZoneKind kind in Enum.GetValues<ZoneKind>())
        {
            content.Zones[kind].Kind.ShouldBe(kind);
            content.Zones[kind].Duration.ShouldBeGreaterThan(0);
        }

        foreach (EnemyKind kind in Enum.GetValues<EnemyKind>())
        {
            content.Enemies[kind].Kind.ShouldBe(kind);
        }

        foreach (ReactionKind kind in Enum.GetValues<ReactionKind>())
        {
            content.Reactions[kind].Kind.ShouldBe(kind);
        }
    }

    /// <summary>Every enemy attack has sensible timing, and its reaction can be used while it lasts.</summary>
    [Test]
    public void EnemiesAreComplete()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            enemy.Health.ShouldBeGreaterThan(0);
            enemy.Height.ShouldBeGreaterThan(enemy.Radius);
            (enemy.IsFoe ? enemy.Attacks.Count : 1).ShouldBeGreaterThan(0);

            foreach (EnemyAttackDefinition attack in enemy.Attacks)
            {
                attack.MaxRange.ShouldBeGreaterThan(attack.MinRange);

                foreach (HitDefinition hit in attack.Hits)
                {
                    hit.End.ShouldBeGreaterThan(hit.Start);
                    hit.End.ShouldBeLessThanOrEqualTo(attack.Strike);
                }

                foreach (ShotDefinition shot in attack.Shots)
                {
                    shot.Tick.ShouldBeInRange(0, attack.Strike - 1);
                    shot.Count.ShouldBeGreaterThan(0);
                }

                if (attack.Zone is not null)
                {
                    attack.ZoneTick.ShouldBeInRange(0, attack.Strike);
                }

                if (attack.Reaction != ReactionKind.None)
                {
                    content.Moves[content.Reactions[attack.Reaction].Move].Hits.ShouldNotBeEmpty();
                    attack.ReactionEnd.ShouldBeGreaterThan(attack.ReactionStart);
                    attack.ReactionEnd.ShouldBeLessThanOrEqualTo(attack.Duration);
                }
            }
        }
    }

    /// <summary>Every round can draw monsters, and only the last one has the boss.</summary>
    [Test]
    public void RoundsAreComplete()
    {
        IReadOnlyList<RoundDefinition> rounds = content.Rounds.All;
        rounds.ShouldNotBeEmpty();

        foreach (RoundDefinition round in rounds)
        {
            round.Name.ShouldNotBeNullOrWhiteSpace();
            round.Waves.ShouldBeGreaterThan(0);
            round.Pool.ShouldNotBeEmpty();
            round.Pool.ShouldAllBe(kind => content.Enemies[kind].IsFoe && content.Enemies[kind].Threat > 0);
            round.Threat.ShouldBeGreaterThanOrEqualTo(round.Pool.Min(kind => content.Enemies[kind].Threat));
            (round.Boss is not null).ShouldBe(round == rounds[^1]);
        }

        content.Enemies[rounds[^1].Boss ?? EnemyKind.Dummy].Weight.ShouldBe(EnemyWeight.Boss);
    }
}
