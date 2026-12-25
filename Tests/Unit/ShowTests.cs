namespace Markwardt.ActionSim;

/// <summary>The data a match is shown from: which animation belongs to which moment, and what a frame holds.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ShowTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ClipLibrary clips = new();

    /// <summary>A step of an animation ties ticks of an action to moments of its clip and runs on slowly past its last beat.</summary>
    [Test]
    public void StepsFollowTheirBeats()
    {
        ClipStep step = new(0, "UAL1/Idle", [(0, 0.1f), (10, 0.5f), (20, 0.6f)]);
        step.TimeAt(-5).ShouldBe(0.1f);
        step.TimeAt(0).ShouldBe(0.1f);
        step.TimeAt(5).ShouldBe(0.3f, 0.0001f);
        step.TimeAt(10).ShouldBe(0.5f, 0.0001f);
        step.TimeAt(15).ShouldBe(0.55f, 0.0001f);
        step.TimeAt(20).ShouldBe(0.6f, 0.0001f);
        step.TimeAt(26).ShouldBe(0.6f + (6 * SimTime.Delta * 0.5f), 0.0001f);
        new ClipStep(4, "UAL1/Idle", [(4, 0.2f)]).TimeAt(4).ShouldBe(0.2f);
    }

    /// <summary>A twirl starts at nothing, ends at the whole turn and is halfway in the middle.</summary>
    [Test]
    public void TwirlsEaseInAndOut()
    {
        Twirl twirl = new(10, 20, 1);
        twirl.Share(0).ShouldBe(0);
        twirl.Share(10).ShouldBe(0);
        twirl.Share(15).ShouldBe(0.5f, 0.0001f);
        twirl.Share(12).ShouldBeLessThan(0.2f);
        twirl.Share(20).ShouldBe(1);
        twirl.Share(90).ShouldBe(1);
        new Twirl(5, 5).Share(5).ShouldBe(0);
    }

    /// <summary>Every move of the hero has animations of its own that exist, in the order of their ticks, and cover the move from its start.</summary>
    [Test]
    public void EveryMoveIsDrawn()
    {
        MoveArtBook book = new();
        MoveArt plain = book.Find(MoveId.Slash1);
        book.Find(MoveId.None).ShouldBeSameAs(plain);

        foreach (MoveDefinition move in content.Moves.All)
        {
            MoveArt art = book.Find(move.Id);

            if (move.Id != MoveId.Slash1)
            {
                art.ShouldNotBeSameAs(plain, move.Name);
            }

            art.Steps.ShouldNotBeEmpty(move.Name);
            art.Steps[0].Tick.ShouldBe(0, move.Name);
            Check(art.Steps, move.Name);

            foreach (Twirl twirl in art.Twirls)
            {
                twirl.End.ShouldBeGreaterThan(twirl.Start, move.Name);
                twirl.End.ShouldBeLessThanOrEqualTo(move.Duration, move.Name);
            }
        }
    }

    /// <summary>The humanoid monsters have animations for every attack their kind lists, and the others are not drawn from the skeleton.</summary>
    [Test]
    public void EveryAttackOfAHumanoidIsDrawn()
    {
        FoeArtBook book = new();

        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            FoeArt? art = book.Find(enemy.Kind);

            if (enemy.Kind is not (EnemyKind.Lancer or EnemyKind.Regent))
            {
                art.ShouldBeNull(enemy.Name);
                continue;
            }

            FoeArt drawn = art.ShouldNotBeNull(enemy.Name);
            drawn.Scale.ShouldBeGreaterThan(0.5f);
            clips.Has(drawn.Stance).ShouldBeTrue(drawn.Stance);
            drawn.Attacks.Length.ShouldBe(enemy.Attacks.Count, enemy.Name);

            for (int index = 0; index < drawn.Attacks.Length; index++)
            {
                AttackArt attack = drawn.Attacks[index];
                string name = $"{enemy.Name} attack {index}";

                foreach (ClipStep[] part in new[] { attack.Windup, attack.Strike, attack.Recover })
                {
                    part.ShouldNotBeEmpty(name);
                    part[0].Tick.ShouldBe(0, name);
                    Check(part, name);
                }
            }
        }
    }

    /// <summary>The animation files hold what the game asks them for, and say so when they do not.</summary>
    [Test]
    public void ClipsAreFoundByName()
    {
        clips.Has("UAL1/Idle").ShouldBeTrue();
        clips.Has("UAL2/Sword_Regular_Combo").ShouldBeTrue();
        clips.Has("UAL1/No_Such_Clip").ShouldBeFalse();
        clips.Has("UAL9/Idle").ShouldBeFalse();
        clips.Has("Idle").ShouldBeFalse();
        BodyClip idle = clips.Clip("UAL1/Idle");
        idle.Length.ShouldBeGreaterThan(0.5f);
        clips.Clip("UAL1/Idle").ShouldBeSameAs(idle);
        clips.Clip("UAL1/Idle", true).ShouldNotBeSameAs(idle);
        BodyPose pose = new();
        idle.Sample(0.2f, pose);
        pose.Hips.Y.ShouldBeGreaterThan(0.5f);
        pose.Rotations.ShouldAllBe(rotation => rotation.IsNormalized());
    }

    /// <summary>A frame is read into states once, however often it is shown, and old frames are forgotten.</summary>
    [Test]
    public void FramesAreReadOnce()
    {
        TestWorld world = new();
        Player player = world.Join("Ada");
        world.Run(3);
        WorldFrame frame = world.World.Capture();
        FrameReader reader = new();
        DecodedFrame decoded = reader.Read(frame);
        reader.Read(frame).ShouldBeSameAs(decoded);
        decoded.Tick.ShouldBe(world.World.Tick);
        decoded.Match.Phase.ShouldBe(world.World.Match.Phase);
        decoded.Players.Keys.ShouldBe([player.Id]);
        decoded.Players[player.Id].Position.ShouldBe(player.State.Position);
        decoded.Enemies.Keys.ShouldBe([world.Post.Id]);
        decoded.Enemies[world.Post.Id].Kind.ShouldBe(EnemyKind.Dummy);
        decoded.Projectiles.ShouldBeEmpty();
        decoded.Zones.ShouldBeEmpty();
        decoded.Orbs.ShouldBeEmpty();

        world.Run(200);
        reader.Read(world.World.Capture());
        reader.Read(frame).ShouldNotBeSameAs(decoded);
    }

    /// <summary>A body is reckoned to go on as it went, but never through the ground.</summary>
    [Test]
    public void BodiesAreReckoned()
    {
        BodyInfo walker = new(7, BodyKind.Enemy, new Vector3(1, 0, 2), 0.5f, 1.2f, Drift: new Vector3(3, 0, -6));
        walker.After(0).Position.ShouldBe(walker.Position);
        walker.After(0.5f).Position.ShouldBe(new Vector3(2.5f, 0, -1));
        walker.After(0.5f).Id.ShouldBe(7);
        BodyInfo faller = new(8, BodyKind.Player, new Vector3(0, 0.4f, 0), 0.4f, 1.7f, Drift: new Vector3(0, -8, 2));
        faller.After(0.025f).Position.Y.ShouldBe(0.2f, 0.0001f);
        faller.After(0.5f).Position.ShouldBe(new Vector3(0, 0, 1));
        new BodyInfo(9, BodyKind.Enemy, new Vector3(0, 2, 0), 0.5f, 1, Drift: new Vector3(0, 4, 0)).After(0.5f).Position.Y.ShouldBe(4);
    }

    private void Check(ClipStep[] steps, string name)
    {
        for (int index = 0; index < steps.Length; index++)
        {
            ClipStep step = steps[index];
            clips.Has(step.Clip).ShouldBeTrue($"{name}: {step.Clip}");
            step.Beats.ShouldNotBeEmpty(name);
            step.Beats[0].Tick.ShouldBe(step.Tick, name);
            step.Beats[0].Time.ShouldBeGreaterThanOrEqualTo(0, name);
            step.Beats[^1].Time.ShouldBeLessThanOrEqualTo(clips.Clip(step.Clip).Length + 0.05f, $"{name}: {step.Clip}");

            for (int beat = 1; beat < step.Beats.Length; beat++)
            {
                step.Beats[beat].Tick.ShouldBeGreaterThan(step.Beats[beat - 1].Tick, name);
                step.Beats[beat].Time.ShouldBeGreaterThanOrEqualTo(step.Beats[beat - 1].Time, name);
            }

            if (index > 0)
            {
                step.Tick.ShouldBeGreaterThan(steps[index - 1].Tick, name);
            }
        }
    }
}
