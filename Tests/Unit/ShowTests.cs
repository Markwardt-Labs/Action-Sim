namespace Markwardt.LingeringSky;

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

    /// <summary>A flight holds its first and last beat for good and goes from one to the next in a line without corners.</summary>
    [Test]
    public void FlightsFollowTheirBeats()
    {
        LegPose low = new(0, 10);
        LegPose high = new(80, 100, 20, 9);
        Flight flight = new(new FlightBeat(4, low, high, 10), new FlightBeat(10, high, low, 30, 5, -5), new FlightBeat(22, low, low, -10));
        flight.At(0).ShouldBe(flight.Beats[0]);
        flight.At(4).ShouldBe(flight.Beats[0]);
        flight.At(10).ShouldBe(flight.Beats[1]);
        flight.At(22).ShouldBe(flight.Beats[2]);
        flight.At(300).ShouldBe(flight.Beats[2]);
        flight.At(7).Left.Lift.ShouldBeInRange(30, 60);
        flight.At(7).Right.Lift.ShouldBeInRange(20, 60);
        FlightBeat before = flight.At(3);

        for (float tick = 3; tick < 24; tick += 0.25f)
        {
            FlightBeat now = flight.At(tick);
            MathF.Abs(now.Pitch - before.Pitch).ShouldBeLessThan(2);
            MathF.Abs(now.Left.Lift - before.Left.Lift).ShouldBeLessThan(6);
            before = now;
        }

        Flight still = new(new FlightBeat(0, low, high, 3));
        still.At(0).ShouldBe(still.Beats[0]);
        still.At(50).ShouldBe(still.Beats[0]);
    }

    /// <summary>Every move of the hero is drawn from its start, by animations that exist or by a body that goes its own way, in the order of their ticks. One that is done in the air also has a flight of its own, because the animations were made on the ground.</summary>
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

            (art.Steps.Length == 0).ShouldBe(art.Body is not null, move.Name);

            if (art.Body is not null)
            {
                Check(art, move);
            }
            else
            {
                art.Steps[0].Tick.ShouldBe(0, move.Name);
                Check(art.Steps, move.Name);
                art.StepAt(0).ShouldBe(0, move.Name);
                art.StepAt(art.Steps[^1].Tick - 0.5f).ShouldBe(Math.Max(art.Steps.Length - 2, 0), move.Name);
                art.StepAt(move.Duration).ShouldBe(art.Steps.Length - 1, move.Name);
            }

            (art.Flight is not null).ShouldBe(move.IsAerial || move.RiseTick >= 0, move.Name);

            if (art.Flight is { } flight)
            {
                flight.Beats.Length.ShouldBeGreaterThan(2, move.Name);
                flight.Beats[^1].Tick.ShouldBeLessThanOrEqualTo(move.Duration, move.Name);
                flight.Beats.Zip(flight.Beats.Skip(1)).ShouldAllBe(pair => pair.First.Tick < pair.Second.Tick, move.Name);
            }

            foreach (Twirl twirl in art.Twirls)
            {
                twirl.End.ShouldBeGreaterThan(twirl.Start, move.Name);
                twirl.End.ShouldBeLessThanOrEqualTo(move.Duration, move.Name);
            }
        }
    }

    /// <summary>Every move that is made with a tool is drawn with that tool. What takes both hands goes its own way, from the first tick to the last, and one hold flows into the next.</summary>
    [Test]
    public void EveryMoveOfAToolIsDrawn()
    {
        MoveArtBook book = new();
        MoveArt plain = book.Find(MoveId.Slash1);

        foreach (WeaponId id in new[] { WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            WeaponDefinition weapon = content.Weapons[id];
            ToolArt? tool = book.Tool(id);
            (tool is null).ShouldBe(id == WeaponId.Knife, weapon.Name);
            FormDefinition style = weapon.Style.ShouldNotBeNull(weapon.Name);
            MoveId[] moves = [.. style.GroundChain, style.GroundFinisher, style.FarOpener, .. style.AirChain, weapon.ChargeHalf, weapon.ChargeFull, MoveId.Riposte, MoveId.SpringUp];

            foreach (MoveId move in moves.Where(move => move != MoveId.None).Distinct())
            {
                string name = $"{weapon.Name}: {move}";
                int duration = content.Moves[move].Duration;
                MoveArt art = book.Find(move, id);
                art.ShouldNotBeSameAs(plain, name);
                Check(art, content.Moves[move]);
                (art.Wield is null).ShouldBe(tool is null, name);

                if (art.Wield is not { } wield)
                {
                    continue;
                }

                wield.Beats[0].Tick.ShouldBe(0, name);
                wield.Beats[^1].Tick.ShouldBeLessThanOrEqualTo(duration, name);
                wield.Beats.Zip(wield.Beats.Skip(1)).ShouldAllBe(pair => pair.First.Tick < pair.Second.Tick, name);
                Grasp before = wield.At(0);

                for (float tick = 0.25f; tick <= duration; tick += 0.25f)
                {
                    Grasp now = wield.At(tick);
                    now.Grip.DistanceTo(before.Grip).ShouldBeLessThan(0.05f, $"{name} at {tick}");
                    now.Way.Normalized().AngleTo(before.Way.Normalized()).ShouldBeLessThan(0.25f, $"{name} at {tick}");
                    before = now;
                }
            }
        }

        book.Tool(WeaponId.Blade).ShouldBeNull();
        book.Tool(WeaponId.Bare).ShouldBeNull();
    }

    /// <summary>The humanoid monsters have animations for every attack their kind lists, and the others are not drawn from the skeleton.</summary>
    [Test]
    public void EveryAttackOfAHumanoidIsDrawn()
    {
        FoeArtBook book = new();

        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            FoeArt? art = book.Find(enemy.Kind);

            if (enemy.Kind is not (EnemyKind.Lancer or EnemyKind.Regent or EnemyKind.Cas or EnemyKind.Vell or EnemyKind.Outsider or EnemyKind.Tipper))
            {
                art.ShouldBeNull(enemy.Name);
                continue;
            }

            FoeArt drawn = art.ShouldNotBeNull(enemy.Name);
            drawn.Scale.ShouldBeGreaterThan(0.5f);
            clips.Has(drawn.Stance).ShouldBeTrue(drawn.Stance);
            clips.Has(drawn.Walk).ShouldBeTrue(drawn.Walk);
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

                (attack.Wield is null).ShouldBe(drawn.Hold is null, name);

                if (attack.Wield is { } wield)
                {
                    EnemyAttackDefinition known = enemy.Attacks[index];
                    wield.Beats[0].Tick.ShouldBe(0, name);
                    wield.Beats[^1].Tick.ShouldBeLessThanOrEqualTo(known.Windup + known.Strike + known.Recover, name);
                    wield.Beats.Zip(wield.Beats.Skip(1)).ShouldAllBe(pair => pair.First.Tick < pair.Second.Tick, name);
                }
            }
        }
    }

    /// <summary>Every sound a monster is heard with belongs to an attack it has and falls into the action it names, and those of one action come in order.</summary>
    [Test]
    public void EveryCueBelongsToAnAttack()
    {
        FoeArtBook book = new();
        book.Cues(EnemyKind.Dummy).ShouldBeEmpty();

        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            foreach (FoeCue cue in book.Cues(enemy.Kind))
            {
                string name = $"{enemy.Name}: {cue}";
                EnemyAttackDefinition? attack = enemy.Attacks.SingleOrDefault(attack => attack.Name == cue.Attack);
                (attack is null).ShouldBe(cue.Attack is null, name);
                int span = cue.Action switch
                {
                    EnemyAction.Windup => attack.ShouldNotBeNull(name).Windup,
                    EnemyAction.Strike => attack.ShouldNotBeNull(name).Strike,
                    EnemyAction.Recover => attack.ShouldNotBeNull(name).Recover,
                    EnemyAction.Spawn => enemy.SpawnTicks,
                    EnemyAction.Dying => enemy.FallTicks,
                    _ => 0
                };
                cue.Tick.ShouldBeInRange(0, span - 1, name);
                Enum.IsDefined(cue.Sound).ShouldBeTrue(name);
            }

            foreach (IGrouping<(EnemyAction, string?), FoeCue> moment in book.Cues(enemy.Kind).GroupBy(cue => (cue.Action, cue.Attack)))
            {
                moment.Select(cue => cue.Tick).ShouldBe(moment.Select(cue => cue.Tick).Order(), $"{enemy.Name}: {moment.Key}");
            }

            // Whatever is meant to be answered is heard coming as well as seen.
            if (enemy.Kind is EnemyKind.Darter or EnemyKind.Brood or EnemyKind.Longjaw or EnemyKind.Toller or EnemyKind.Magpie or EnemyKind.Sack)
            {
                foreach (EnemyAttackDefinition attack in enemy.Attacks)
                {
                    book.Cues(enemy.Kind).ShouldContain(cue => cue.Attack == attack.Name && cue.Action == EnemyAction.Windup, $"{enemy.Name}: {attack.Name}");
                    book.Cues(enemy.Kind).ShouldContain(cue => cue.Attack == attack.Name && cue.Action == EnemyAction.Strike, $"{enemy.Name}: {attack.Name}");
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

    /// <summary>
    /// Animations are kept as what they turn each bone away from the pose they were made around, applied to the rest. That pose
    /// itself therefore comes out as the rest, in which bodies are built, a hero at ease stands upright with its arms down, and a
    /// mirrored animation is the same one with its sides swapped.
    /// </summary>
    [Test]
    public void ClipsAreMadeAroundTheRest()
    {
        BodyRig rig = clips.Rig;
        BodyPose pose = new();

        foreach (string file in new[] { "UAL1", "UAL2" })
        {
            clips.Has($"{file}/A_TPose").ShouldBeTrue(file);
            BodyClip ease = clips.Clip($"{file}/A_TPose");

            foreach (float time in new[] { 0, ease.Length })
            {
                ease.Sample(time, pose);

                for (int bone = 0; bone < BodyRig.Count; bone++)
                {
                    Quaternion rest = rig.Rests[bone].Basis.GetRotationQuaternion();
                    (2 * MathF.Acos(Math.Clamp(MathF.Abs(pose.Rotations[bone].Dot(rest)), 0, 1))).ShouldBeLessThan(0.01f, $"{file}: {(BodyBone)bone}");
                }
            }
        }

        clips.Clip("UAL1/Idle").Sample(0.3f, pose);
        Vector3[] joints = Joints(rig, pose);
        (joints[(int)BodyBone.Head] - joints[(int)BodyBone.Hips]).Normalized().Dot(Vector3.Up).ShouldBeGreaterThan(0.985f);
        (joints[(int)BodyBone.Head] - joints[(int)BodyBone.Neck]).Normalized().Dot(Vector3.Up).ShouldBeGreaterThan(0.9f);

        foreach (BodyBone hand in new[] { BodyBone.LeftHand, BodyBone.RightHand })
        {
            joints[(int)hand].Y.ShouldBeLessThan(joints[(int)BodyBone.Chest].Y, hand.ToString());
            MathF.Abs(joints[(int)hand].X).ShouldBeLessThan(0.5f, hand.ToString());
        }

        foreach (BodyBone foot in new[] { BodyBone.LeftFoot, BodyBone.RightFoot })
        {
            joints[(int)foot].Y.ShouldBeInRange(0, 0.25f, foot.ToString());
        }

        joints[(int)BodyBone.LeftHand].X.ShouldBeGreaterThan(joints[(int)BodyBone.RightHand].X);

        foreach (string name in new[] { "UAL1/Idle", "UAL2/Sword_Regular_Combo" })
        {
            BodyClip clip = clips.Clip(name);
            BodyClip mirrored = clips.Clip(name, true);
            BodyPose flipped = new();

            foreach (float time in new[] { 0.1f, clip.Length * 0.5f })
            {
                clip.Sample(time, pose);
                mirrored.Sample(time, flipped);
                Vector3[] plain = Joints(rig, pose);
                Vector3[] swapped = Joints(rig, flipped);

                for (int bone = 0; bone < BodyRig.Count; bone++)
                {
                    swapped[rig.Opposites[bone]].DistanceTo(plain[bone] with { X = -plain[bone].X }).ShouldBeLessThan(0.03f, $"{name} at {time}: {(BodyBone)bone}");
                }
            }
        }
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

    // Where the joints of a posed body are, seen from the ground it stands on.
    private Vector3[] Joints(BodyRig rig, BodyPose pose)
    {
        Transform3D[] placed = new Transform3D[BodyRig.Count];

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            Transform3D own = new(new Basis(pose.Rotations[bone]), bone == 0 ? pose.Hips : rig.Rests[bone].Origin);
            placed[bone] = rig.Parents[bone] < 0 ? own : placed[rig.Parents[bone]] * own;
        }

        return [.. placed.Select(bone => bone.Origin)];
    }

    // The body goes from the first tick to no later than the last, both arms with it, and a tool that takes them both leads them alone.
    private void Check(MoveArt art, MoveDefinition move)
    {
        Footwork body = art.Body.ShouldNotBeNull(move.Name);
        Rise([.. body.Beats.Select(beat => beat.Tick)]);
        (art.Right is null).ShouldBe(art.Wield is not null, move.Name);
        (art.Left is null).ShouldBe(art.Wield is not null, move.Name);
        Rise([.. (art.Right?.Beats ?? []).Select(beat => beat.Tick)]);
        Rise([.. (art.Left?.Beats ?? []).Select(beat => beat.Tick)]);
        (art.Lands ?? 0).ShouldBeInRange(0, move.Cancel, move.Name);

        void Rise(int[] ticks)
        {
            ticks.FirstOrDefault().ShouldBe(0, move.Name);
            ticks.LastOrDefault().ShouldBeLessThanOrEqualTo(move.Duration, move.Name);
            ticks.Zip(ticks.Skip(1)).ShouldAllBe(pair => pair.First < pair.Second, move.Name);
        }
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
