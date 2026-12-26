namespace Markwardt.ActionSim;

/// <summary>
/// How bodies look in everything they do, measured at their hands, feet and weapons: a weapon keeps clear of whoever carries it and
/// out of its sight, a runner carries its blade ahead, a blade is out in front when it strikes, a shot is aimed ahead at a run,
/// neither a limb nor a weapon jumps from one tick to the next, and a hero in the air flies instead of standing there.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class PoseTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ClipLibrary clips = new();
    private readonly ModelKit kit = new();
    private readonly MoveArtBook arts = new();
    private readonly FoeArtBook foes = new();
    private readonly Wardrobe wardrobe = new();
    private readonly ErrorWatch watch = new();
    private readonly List<string> wrong = [];
    private readonly BodyBone[] ends = [BodyBone.Head, BodyBone.LeftHand, BodyBone.RightHand, BodyBone.LeftFoot, BodyBone.RightFoot, BodyBone.LeftLowerArm, BodyBone.RightLowerArm, BodyBone.LeftLowerLeg, BodyBone.RightLowerLeg];
    private HeroLook? heroes;
    private Node3D? stage;

    private HeroLook Heroes => heroes ??= new HeroLook(new CharacterForge(clips, wardrobe), kit);

    // The moves of the blade, and what each tool can do.
    private IEnumerable<MoveDefinition> Blows => content.Moves.All.Where(move => !Tools.Any(tool => tool.Moves.Contains(move)));

    private IEnumerable<(WeaponDefinition Weapon, MoveDefinition[] Moves)> Tools
        => content.Weapons.All.Where(weapon => weapon.Style is { GroundChain.Count: > 0 }).Select(weapon => (weapon, (MoveDefinition[])[.. new[] { weapon.ChargeHalf, weapon.ChargeFull, MoveId.Riposte, MoveId.SpringUp }.Concat(weapon.Style?.GroundChain ?? []).Concat(weapon.Style?.AirChain ?? []).Append(weapon.Style?.GroundFinisher ?? MoveId.None).Select(content.Moves.Find).OfType<MoveDefinition>().Distinct()]));

    private Node3D Stage => stage ?? throw new InvalidOperationException("The test has no stage.");

    /// <summary>Gives a test an empty stage and listens for what the engine complains about.</summary>
    [Setup]
    public void Open()
    {
        stage = new Node3D();
        TestScene.AddChild(stage);
        wrong.Clear();
        watch.Found.Clear();
        OS.AddLogger(watch);
    }

    /// <summary>Clears the stage.</summary>
    [Cleanup]
    public void Close()
    {
        OS.RemoveLogger(watch);
        stage?.QueueFree();
        stage = null;
    }

    /// <summary>Whatever a hero of either body does, its blades keep clear of its head and its trunk and out of the ground it is on, and while it runs, jumps, glides and rolls they are nowhere near its face.</summary>
    [Test]
    public void BladesKeepClearOfTheHero()
    {
        foreach ((FormId form, int body) in new[] { (FormId.Base, 0), (FormId.Ember, 0), (FormId.Base, 1), (FormId.Ember, 1) })
        {
            (Puppet puppet, PuppetGear gear) = Hero(form, body);
            Node3D[] blades = [.. new[] { gear.Blade, gear.OffBlade }.OfType<Node3D>()];
            blades.Length.ShouldBe(form == FormId.Ember ? 2 : 1);

            void Case(string name, int last, Func<int, PlayerState> state, float least = 0.3f, float pace = 0, Func<int, float>? rise = null, int first = 0)
            {
                HeroAnimator animator = new(clips, arts, content);

                for (int tick = first; tick <= last; tick++)
                {
                    PlayerState now = state(tick);
                    Pose(puppet, animator, now, form, tick, pace, rise?.Invoke(tick) ?? 0);

                    foreach (Node3D blade in blades)
                    {
                        Check($"{form}, body {body}: {name} at {tick}", puppet, blade, gear.BladeLength, least, 0.14f, now.Grounded);
                    }
                }
            }

            foreach (float pace in new[] { 0, 0.5f, 1.5f, 3.4f, 5, 7.2f, 8.6f, 10.8f })
            {
                Case($"moving at {pace}", 160, _ => new PlayerState(), 0.65f, pace);
            }

            Case("jump", 60, _ => new PlayerState { Grounded = false }, 0.65f, 3, tick => 11 - (tick * 0.5f));
            Case("second jump", 60, _ => new PlayerState { Grounded = false, DoubleJumped = true }, 0.65f, 3, tick => 10 - (tick * 0.5f));
            Case("glide", 120, _ => new PlayerState { Grounded = false, DoubleJumped = true, JumpTick = -60, Gliding = true }, 0.65f, 9.5f, _ => -1.5f);
            Case("slide", Tuning.SlideTicks, _ => new PlayerState { Action = PlayerAction.Slide, Grounded = false }, 0.65f);
            Case("roll", Tuning.DodgeTicks, _ => new PlayerState { Action = PlayerAction.Dodge }, 0.65f);
            Case("guard", 90, _ => new PlayerState { Action = PlayerAction.Guard });
            Case("item", Tuning.ItemTicks, _ => new PlayerState { Action = PlayerAction.Item });
            Case("change of form", Tuning.TransformTicks, _ => new PlayerState { Action = PlayerAction.Transform });
            Case("struck", 30, tick => new PlayerState { Action = tick < 0 ? PlayerAction.Idle : PlayerAction.Flinch }, 0.6f, first: -20);
            Case("broken guard", Tuning.GuardBreakStun, tick => new PlayerState { Action = tick < 0 ? PlayerAction.Guard : PlayerAction.Flinch, Param = tick < 0 ? 0 : 1 }, 0.6f, first: -20);
            Case("struck again", 30, tick => new PlayerState { Action = tick < 0 ? PlayerAction.Idle : PlayerAction.Flinch, ActionStart = -1 }, 0.6f, first: -20);
            Case("tumble", 40, _ => new PlayerState { Action = PlayerAction.Tumble, Grounded = false });
            Case("down", Tuning.DownTicks, _ => new PlayerState { Action = PlayerAction.Down });
            Case("fallen", 100, _ => new PlayerState { Action = PlayerAction.Fallen });

            foreach (SpellDefinition spell in content.Spells.All)
            {
                Case(spell.Name, spell.Duration, _ => new PlayerState { Action = PlayerAction.Cast, Param = (int)spell.Id });
            }

            foreach (MoveDefinition move in Blows.Where(move => FormOf(move) == FormId.Base || FormOf(move) == form))
            {
                bool isAloft = IsAloft(move);
                Case(move.Name, move.Duration + 14, tick => tick < 0 || tick > move.Duration ? new PlayerState { Grounded = !isAloft } : new PlayerState { Action = PlayerAction.Move, Param = (int)move.Id, Grounded = !isAloft }, first: -20);
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The hands hang beside the hips, so that the guard of a blade held in one never cuts into a leg, on either body, standing or running.</summary>
    [Test]
    public void GuardsKeepOutOfTheLegs()
    {
        MeasureBook measures = new();

        foreach ((int number, BodyMeasures of) in new[] { (0, measures.Man), (1, measures.Woman) })
        {
            Physique body = new(clips.Rig, of);

            foreach (FormId form in new[] { FormId.Base, FormId.Ember })
            {
                (Puppet puppet, PuppetGear gear) = Hero(form, number);
                MeshInstance3D sword = gear.Blade.ShouldNotBeNull().GetChildren().OfType<MeshInstance3D>().Single();
                Vector3[] guard = [.. sword.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array().Where(corner => corner.Y is > 0.05f and < 0.3f)];
                guard.Length.ShouldBeGreaterThan(200);

                foreach (float pace in new[] { 0, 3.4f, 7.2f, 10.8f })
                {
                    HeroAnimator animator = new(clips, arts, content);
                    float deepest = float.MinValue;

                    for (int tick = 0; tick < (pace > 0 ? 160 : 900); tick++)
                    {
                        Pose(puppet, animator, new PlayerState(), form, tick, pace);

                        if (tick >= 40 && tick % 5 == 0)
                        {
                            foreach (int side in new[] { 1, -1 })
                            {
                                Limb leg = body.Leg(side);
                                BodyBone thigh = side > 0 ? BodyBone.LeftUpperLeg : BodyBone.RightUpperLeg;
                                Transform3D back = new Transform3D(clips.Rig.GlobalRests[(int)thigh].Basis, body.Joints[(int)thigh]) * puppet.Bone(thigh).GlobalTransform.AffineInverse();

                                foreach (Node3D blade in new[] { gear.Blade, gear.OffBlade }.OfType<Node3D>())
                                {
                                    deepest = MathF.Max(deepest, guard.Max(corner => Depth(body, leg, side, back * (blade.GlobalTransform * corner))));
                                }
                            }
                        }
                    }

                    deepest.ShouldBeLessThan(0, $"body {number}, {form} at {pace}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();

        // How deep a place lies inside a thigh in loose trousers, seen where the leg is at rest.
        float Depth(Physique body, Limb leg, int side, Vector3 at)
        {
            float along = body.LegAt(at.Y);

            if (along is < 0.05f or > 0.55f)
            {
                return float.MinValue;
            }

            Vector3 middle = leg.At(along, 0).Lerp(leg.At(along, 0.5f), 0.5f);
            Vector3 way = at - middle;
            float turn = MathF.Atan2(way.X * side, way.Z) / MathF.Tau;
            return new Vector2(leg.At(along, turn, 0.022f).X - middle.X, leg.At(along, turn, 0.022f).Z - middle.Z).Length() - new Vector2(way.X, way.Z).Length();
        }
    }

    /// <summary>The weapons of the monsters with a skeleton keep clear of their heads and trunks as well, in every attack and between them.</summary>
    [Test]
    public void WeaponsKeepClearOfTheMonsters()
    {
        foreach ((EnemyKind kind, IFoeLook look) in Fighters())
        {
            EnemyDefinition definition = content.Enemies[kind];
            FoeArt art = foes.Find(kind).ShouldNotBeNull();
            Puppet puppet = Stand();
            PuppetGear gear = look.Dress(puppet);
            puppet.Scale = Vector3.One;
            Node3D[] weapons = [gear.Blade.ShouldNotBeNull(), .. new[] { gear.OffBlade }.OfType<Node3D>()];
            weapons.Length.ShouldBe(art.OffHand is null ? 1 : 2);

            void Case(string name, float pace, float least, bool isClear, params (EnemyAction Action, int Span)[] parts)
            {
                FoeAnimator animator = new(clips, art, definition);
                animator.Measure(puppet);
                int start = 0;

                foreach ((EnemyAction action, int span) in parts)
                {
                    int attack = Math.Max(definition.Attacks.ToList().FindIndex(attack => attack.Name == name), 0);

                    for (int tick = 0; tick < span; tick++)
                    {
                        Pose(puppet, animator, new EnemyState { Kind = kind, Action = action, Attack = attack, ActionStart = start }, tick, span, pace, gear);

                        foreach (Node3D weapon in weapons)
                        {
                            Check($"{kind}: {name}, {action} at {tick}", puppet, weapon, gear.BladeLength, art.Hold is null ? least : MathF.Min(least, 0.2f), art.Hold is null ? 0.18f : 0.12f, isClear);
                        }
                    }

                    start += span;
                }
            }

            foreach (float pace in new[] { 0, 0.5f, 1.5f, 2.5f, 3.4f, 4.4f, 6 })
            {
                Case($"moving at {pace}", pace, 0.7f, true, (EnemyAction.Roam, 200));
            }

            Case("entering", 0, 0.7f, true, (EnemyAction.Spawn, definition.SpawnTicks), (EnemyAction.Roam, 30));
            Case("struck", 0, 0.5f, true, (EnemyAction.Roam, 20), (EnemyAction.Stagger, 25), (EnemyAction.Stagger, 50), (EnemyAction.Roam, 30));
            Case("felled", 0, 0.3f, true, (EnemyAction.Launched, 40), (EnemyAction.Down, 60), (EnemyAction.Roam, 30));
            Case("dying", 0, 0.3f, true, (EnemyAction.Roam, 20), (EnemyAction.Dying, 50));

            foreach (EnemyAttackDefinition attack in definition.Attacks)
            {
                // A blow that comes down on somebody may end in the ground.
                Case(attack.Name, 0, 0.3f, false, (EnemyAction.Roam, 20), (EnemyAction.Windup, attack.Windup), (EnemyAction.Strike, attack.Strike), (EnemyAction.Recover, attack.Recover), (EnemyAction.Roam, 30));
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Nobody has a weapon come up right before the face, neither standing there, casting, using an item nor being struck or felled, which throws the arms wide.</summary>
    [Test]
    public void WeaponsLeaveTheFaceFree()
    {
        foreach ((FormId form, int body) in new[] { (FormId.Base, 0), (FormId.Ember, 0), (FormId.Base, 1), (FormId.Ember, 1) })
        {
            (Puppet puppet, PuppetGear gear) = Hero(form, body);
            (string Name, PlayerAction Action, int Param, int Start, int Ticks)[] deeds =
            [
                ("standing", PlayerAction.Idle, 0, 0, 240),
                ("struck", PlayerAction.Flinch, 0, 0, 30),
                ("struck again", PlayerAction.Flinch, 0, 1, 30),
                ("broken guard", PlayerAction.Flinch, 1, 0, Tuning.GuardBreakStun),
                ("felled", PlayerAction.Fallen, 0, 0, 60),
                ("item", PlayerAction.Item, 0, 0, Tuning.ItemTicks),
                .. content.Spells.All.Where(spell => spell.Id != SpellId.Mirror).Select(spell => (spell.Name, PlayerAction.Cast, (int)spell.Id, 0, spell.Duration))
            ];

            foreach ((string name, PlayerAction action, int param, int start, int ticks) in deeds)
            {
                HeroAnimator animator = new(clips, arts, content);
                float width = Widest($"{form}, body {body}: {name}", puppet, [gear.Blade, gear.OffBlade], gear.BladeLength, start, ticks, 2, tick => Pose(puppet, animator, tick < start || tick >= start + ticks ? new PlayerState { ActionStart = tick < start ? -20 : start + ticks } : new PlayerState { Action = action, Param = param, ActionStart = start }, form, tick));
                (action == PlayerAction.Flinch && width < (param == 1 ? 0.45f : 0.6f)).ShouldBeFalse($"{form}, body {body}: {name}");
            }
        }

        foreach ((EnemyKind kind, IFoeLook look) in Fighters())
        {
            Puppet puppet = Stand();
            PuppetGear gear = look.Dress(puppet);
            puppet.Scale = Vector3.One;

            foreach (int start in new[] { 0, 1 })
            {
                FoeAnimator animator = new(clips, foes.Find(kind).ShouldNotBeNull(), content.Enemies[kind]);
                animator.Measure(puppet);
                Widest($"{kind}: struck", puppet, [gear.Blade, gear.OffBlade], gear.BladeLength, start, 40, foes.Find(kind)?.Hold is null ? 2 : 0.7f, tick => Pose(puppet, animator, new EnemyState { Kind = kind, Action = tick < start || tick >= start + 40 ? EnemyAction.Roam : EnemyAction.Stagger, ActionStart = tick < start + 40 ? start : start + 40 }, Math.Max(tick - start, 0), 40, 0, gear)).ShouldBeGreaterThan(foes.Find(kind)?.Hold is null ? 0.55f : 0.2f, kind.ToString());
            }
        }

        watch.Found.ShouldBeEmpty();

        // Follows the weapons from before an action until after it, and returns how far to the side they were soon after it began. The far end of a pole may cross what its bearer looks at.
        float Widest(string name, Puppet puppet, Node3D?[] weapons, float length, int start, int ticks, float sight, Action<int> show)
        {
            float width = 0;

            for (int tick = -20; tick < start + ticks + 20; tick++)
            {
                show(tick);
                Transform3D head = puppet.Bone(BodyBone.Head).GlobalTransform;

                foreach (Node3D weapon in weapons.OfType<Node3D>())
                {
                    Vector3[] nearest = Geometry3D.GetClosestPointsBetweenSegments(weapon.GlobalTransform * new Vector3(0, 0.14f, 0), Tip(weapon, length), head * new Vector3(0, 0.12f, 0.02f), head * new Vector3(0, 0.12f, sight));
                    width = tick >= start && tick < start + 8 ? MathF.Max(width, MathF.Abs(weapon.GlobalPosition.X)) : width;
                    nearest[0].DistanceTo(nearest[1]).ShouldBeGreaterThan(0.2f, $"{name} at {tick}");
                }
            }

            return width;
        }
    }

    /// <summary>Whoever runs, on either body and in every pace, carries its blades beside it with the points ahead and swings the arms in time with the legs, and a leap out of the run does not whip the blades around.</summary>
    [Test]
    public void BladesAreCarriedAhead()
    {
        foreach ((FormId form, int body) in new[] { (FormId.Base, 0), (FormId.Ember, 0), (FormId.Base, 1), (FormId.Ember, 1) })
        {
            (Puppet puppet, PuppetGear gear) = Hero(form, body);

            foreach (float pace in new[] { 1.5f, 3.4f, 5, 7.2f, 8.6f, 10.8f })
            {
                HeroAnimator animator = new(clips, arts, content);
                List<(float Hand, float Foot)> right = [];
                List<(float Hand, float Foot)> left = [];

                for (int tick = 0; tick < 280; tick++)
                {
                    int leap = tick - 220;
                    bool isAloft = leap is >= 0 and < 44;
                    Pose(puppet, animator, new PlayerState { Grounded = !isAloft, JumpTick = 220 }, form, tick, pace, isAloft ? Tuning.JumpSpeed - (Tuning.Gravity * leap * SimTime.Delta) : 0);
                    string name = $"{form}, body {body} at {pace}, tick {tick}";

                    if (tick < 20)
                    {
                        continue;
                    }

                    foreach ((Node3D? blade, int side) in new[] { (gear.Blade, -1), (gear.OffBlade, 1) })
                    {
                        if (blade is not null)
                        {
                            blade.GlobalBasis.Y.Normalized().Z.ShouldBeGreaterThan(0.45f, name);
                            (blade.GlobalPosition.X * side).ShouldBeGreaterThan(0.1f, name);
                        }
                    }

                    if (leap < 0)
                    {
                        right.Add((Place(puppet, BodyBone.RightHand).Z, Place(puppet, BodyBone.LeftFoot).Z));
                        left.Add((Place(puppet, BodyBone.LeftHand).Z, Place(puppet, BodyBone.RightFoot).Z));
                    }
                }

                // A hand comes forward together with the foot of the other side.
                foreach (List<(float Hand, float Foot)> swing in form == FormId.Ember ? new[] { right, left } : [right])
                {
                    float hand = swing.Average(place => place.Hand);
                    float foot = swing.Average(place => place.Foot);
                    (swing.Max(place => place.Hand) - swing.Min(place => place.Hand)).ShouldBeGreaterThan(0.2f, $"{form}, body {body} at {pace}");
                    swing.Sum(place => (place.Hand - hand) * (place.Foot - foot)).ShouldBeGreaterThan(0, $"{form}, body {body} at {pace}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The blade that is said to cut comes by in front of the hero in every blow of every move, and none cuts between the blows.</summary>
    [Test]
    public void BladesStrikeInFront()
    {
        foreach (MoveDefinition move in Blows.Where(move => move.Hits.Count > 0))
        {
            (Puppet puppet, PuppetGear gear) = Hero(FormOf(move));
            HeroAnimator animator = new(clips, arts, content);
            Dictionary<HitDefinition, float> reach = move.Hits.ToDictionary(hit => hit, _ => 0f);

            for (int tick = 0; tick <= move.Duration; tick++)
            {
                Pose(puppet, animator, new PlayerState { Action = PlayerAction.Move, Param = (int)move.Id, Grounded = !IsAloft(move) }, FormOf(move), tick);
                HitDefinition? now = move.Hits.FirstOrDefault(hit => tick >= hit.Start - 1 && tick <= hit.End);
                (animator.IsSlashing || animator.IsOffSlashing).ShouldBe(now is not null, $"{move.Name} at {tick}");

                foreach ((Node3D? blade, bool isCutting) in new[] { (gear.Blade, animator.IsSlashing), (gear.OffBlade, animator.IsOffSlashing) })
                {
                    if (blade is not null && isCutting && now is not null)
                    {
                        reach[now] = MathF.Max(reach[now], Tip(blade, gear.BladeLength).Z);
                    }
                }
            }

            reach.Values.ShouldAllBe(far => far > 0.9f, move.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// The animations were made on the ground, with both feet planted. On the ground they stay so, but in the air no move, spell or
    /// item and no blow taken leaves both feet side by side on one level, as if there was a floor, except in passing.
    /// </summary>
    [Test]
    public void HeroesFlyInTheAir()
    {
        (string Name, FormId Form, PlayerAction Action, int Param, int Ticks)[] deeds =
        [
            .. Blows.Where(IsAloft).Select(move => (move.Name, FormOf(move), PlayerAction.Move, (int)move.Id, move.Duration)),
            .. content.Spells.All.Select(spell => (spell.Name, FormId.Base, PlayerAction.Cast, (int)spell.Id, spell.Duration)),
            ("item", FormId.Base, PlayerAction.Item, 0, Tuning.ItemTicks),
            ("recoil", FormId.Base, PlayerAction.Flinch, 0, 22),
            ("felled", FormId.Base, PlayerAction.Fallen, 0, 12),
            ("jump", FormId.Base, PlayerAction.Idle, 0, 40)
        ];

        foreach ((string name, FormId form, PlayerAction action, int param, int ticks) in deeds)
        {
            Puppet puppet = Hero(form).Puppet;
            Share(false).ShouldBeLessThan(0.4f, name);

            // Whoever is felled does not keep its feet on the ground either.
            if (action != PlayerAction.Fallen)
            {
                Share(true).ShouldBeGreaterThan(0.6f, name);
            }

            float Share(bool isGrounded)
            {
                HeroAnimator animator = new(clips, arts, content);
                int planted = 0;

                for (int tick = 0; tick <= ticks; tick++)
                {
                    Pose(puppet, animator, new PlayerState { Action = action, Param = param, Grounded = isGrounded }, form, tick);
                    float left = Drop(BodyBone.LeftUpperLeg, BodyBone.LeftFoot);
                    float right = Drop(BodyBone.RightUpperLeg, BodyBone.RightFoot);
                    planted += MathF.Min(left, right) > 0.32f && MathF.Abs(Place(puppet, BodyBone.LeftFoot).Y - Place(puppet, BodyBone.RightFoot).Y) < 0.12f ? 1 : 0;
                }

                return planted / (ticks + 1f);
            }

            float Drop(BodyBone hip, BodyBone foot)
                => Place(puppet, hip).Y - Place(puppet, foot).Y;
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Whatever a hero of either body does with a tool, it keeps clear of the head and the trunk at both of its ends, and what is held
    /// in both hands is held in both: the left hand is on it and never lets go in the middle of a blow.
    /// </summary>
    [Test]
    public void ToolsKeepClearOfTheHero()
    {
        foreach ((WeaponDefinition weapon, MoveDefinition[] moves) in Tools)
        {
            foreach (int body in new[] { 0, 1 })
            {
                (Puppet puppet, PuppetGear gear) = Hero(FormId.Base, body, weapon.Id);
                Node3D tool = gear.Blade.ShouldNotBeNull();
                gear.OffBlade.ShouldBeNull();
                bool isLong = arts.Tool(weapon.Id) is not null;

                void Case(string name, int last, Func<int, PlayerState> state, float least = 0.2f, float pace = 0, Func<int, float>? rise = null, float aim = 0, bool isClear = true, bool isJoined = false)
                {
                    HeroAnimator animator = new(clips, arts, content);
                    animator.Measure(puppet);

                    for (int tick = -20; tick <= last; tick++)
                    {
                        PlayerState now = tick < 0 ? new PlayerState { Grounded = state(0).Grounded } : state(tick);
                        now.Weapon = weapon.Id;
                        Pose(puppet, animator, now, FormId.Base, tick, pace, rise?.Invoke(tick) ?? 0, gear, aim);
                        string moment = $"{weapon.Name}, body {body}: {name} at {tick}";
                        Check(moment, puppet, tool, gear.BladeLength, least, isLong ? 0.12f : 0.14f, isClear && now.Grounded, gear.Butt);

                        if (isJoined && isLong && tick >= 0)
                        {
                            Vector3 hand = puppet.Grip(1);
                            float off = Geometry3D.GetClosestPointToSegment(hand, tool.GlobalTransform * new Vector3(0, -gear.Butt, 0), Tip(tool, gear.BladeLength)).DistanceTo(hand);

                            if (off > 0.09f)
                            {
                                wrong.Add($"{moment}: the left hand is {off:0.00} m off");
                            }
                        }
                    }
                }

                foreach (float pace in new[] { 0, 0.5f, 1.5f, 3.4f, 5, 7.2f, 8.6f, 10.8f })
                {
                    Case($"moving at {pace}", pace > 0 ? 160 : 320, _ => new PlayerState(), pace: pace);
                }

                foreach (float aim in new[] { 0, 0.5f, 1, 1.5f })
                {
                    Case($"side step to {aim}", weapon.StepTicks + 10, tick => tick > weapon.StepTicks ? new PlayerState { ActionStart = weapon.StepTicks } : new PlayerState { Action = PlayerAction.Dodge }, aim: aim * MathF.PI, pace: 6);
                }

                Case("jump", 60, _ => new PlayerState { Grounded = false }, pace: 3, rise: tick => 11 - (tick * 0.5f));
                Case("roll", Tuning.DodgeTicks, _ => new PlayerState { Action = PlayerAction.Dodge, Param = 1 }, 0.15f);
                Case("guard", 90, _ => new PlayerState { Action = PlayerAction.Guard }, isJoined: true);
                Case("talk", 60, _ => new PlayerState { Action = PlayerAction.Talk });
                Case("bread", Tuning.ItemTicks, _ => new PlayerState { Action = PlayerAction.Item });
                Case("struck", 30, _ => new PlayerState { Action = PlayerAction.Flinch });
                Case("broken guard", Tuning.GuardBreakStun, _ => new PlayerState { Action = PlayerAction.Flinch, Param = 1 });
                Case("tumble", 40, _ => new PlayerState { Action = PlayerAction.Tumble, Grounded = false }, 0.1f);

                if (weapon.ChargeTicks > 0)
                {
                    Case("charge", weapon.ChargeTicks + 40, _ => new PlayerState { Action = PlayerAction.Charge }, isJoined: true);
                }

                foreach (MoveDefinition move in moves)
                {
                    // The great blow and the ones that come down from the air end in the ground.
                    Case(move.Name, move.Duration + 14, tick => tick > move.Duration ? new PlayerState { Grounded = !IsAloft(move) } : new PlayerState { Action = PlayerAction.Move, Param = (int)move.Id, Grounded = !IsAloft(move) }, isClear: false, isJoined: true);
                }
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A tool that is said to strike comes by in front of the hero, or all around one who spins, about as far out as the blow is said to reach, and leaves no streak between the blows. In the air the legs fly with it.</summary>
    [Test]
    public void ToolsStrikeInFront()
    {
        foreach ((WeaponDefinition weapon, MoveDefinition[] moves) in Tools)
        {
            (Puppet puppet, PuppetGear gear) = Hero(FormId.Base, 0, weapon.Id);

            foreach (MoveDefinition move in moves)
            {
                HeroAnimator animator = new(clips, arts, content);
                animator.Measure(puppet);
                float reach = 0;
                int planted = 0;

                for (int tick = 0; tick <= move.Duration; tick++)
                {
                    Pose(puppet, animator, new PlayerState { Action = PlayerAction.Move, Param = (int)move.Id, Weapon = weapon.Id, Grounded = !IsAloft(move) }, FormId.Base, tick, gear: gear);
                    bool isStriking = move.Hits.Any(hit => tick >= hit.Start - 1 && tick <= hit.End);
                    animator.IsSlashing.ShouldBe(isStriking, $"{weapon.Name}, {move.Name} at {tick}");
                    animator.IsOffSlashing.ShouldBe(move.Hits.Any(hit => tick >= hit.Start - 1 && tick <= hit.End) && arts.Find(move.Id, weapon.Id).Twirls.Any(twirl => twirl.Share(tick) is > 0 and < 1), $"{weapon.Name}, {move.Name} at {tick}");
                    Vector3 tip = Tip(gear.Blade.ShouldNotBeNull(), gear.BladeLength);
                    bool isSpinning = arts.Find(move.Id, weapon.Id).Twirls.Any(twirl => twirl.Yaw != 0);
                    reach = isStriking ? MathF.Max(reach, isSpinning ? new Vector2(tip.X, tip.Z).Length() : tip.Z) : reach;
                    planted += MathF.Abs(Place(puppet, BodyBone.LeftFoot).Y - Place(puppet, BodyBone.RightFoot).Y) < 0.12f && Place(puppet, BodyBone.LeftUpperLeg).Y - Place(puppet, BodyBone.LeftFoot).Y > 0.32f ? 1 : 0;
                }

                reach.ShouldBeGreaterThan(weapon.Id switch { WeaponId.Knife => 0.7f, WeaponId.Pole => 2.1f, _ => 1.1f }, $"{weapon.Name}, {move.Name}");

                if (IsAloft(move))
                {
                    (planted / (move.Duration + 1f)).ShouldBeLessThan(0.4f, $"{weapon.Name}, {move.Name}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Neither a limb nor the end of a tool jumps from one tick to the next, through a whole combo, from a charge into its blow, into a block, a side step, a bite of bread or a blow taken and back again.</summary>
    [Test]
    public void ToolsDoNotJump()
    {
        foreach ((WeaponDefinition weapon, MoveDefinition[] moves) in Tools)
        {
            (Puppet puppet, PuppetGear gear) = Hero(FormId.Base, 0, weapon.Id);
            FormDefinition style = weapon.Style.ShouldNotBeNull();
            MoveDefinition[] combo = [.. style.GroundChain.Append(style.GroundFinisher).Select(id => content.Moves[id])];
            (PlayerAction Action, int Param, int Ticks) idle = (PlayerAction.Idle, 0, 30);
            Follow("combo", 0, 0, [idle, .. combo.Select(move => (PlayerAction.Move, (int)move.Id, move == combo[^1] ? move.Duration : move.Cancel)), idle]);

            foreach (float pace in new[] { 0, 7.2f })
            {
                foreach (MoveDefinition move in moves)
                {
                    Follow($"{move.Name} at {pace}", pace, 0, idle, (PlayerAction.Move, (int)move.Id, move.Duration), idle);
                }

                Follow($"guard at {pace}", pace, 0, idle, (PlayerAction.Guard, 0, 90), (PlayerAction.Guard, (int)GuardStance.Lowered, Tuning.GuardLowerTicks), idle);
                Follow($"broken guard at {pace}", pace, 0, idle, (PlayerAction.Guard, 0, 40), (PlayerAction.Flinch, 1, Tuning.GuardBreakStun), idle);
                Follow($"bread at {pace}", pace, 0, idle, (PlayerAction.Item, 0, Tuning.ItemTicks), idle);
                Follow($"struck at {pace}", pace, 0, idle, (PlayerAction.Flinch, 0, 24), idle);
                Follow($"roll at {pace}", pace, 0, idle, (PlayerAction.Dodge, 1, Tuning.DodgeTicks), idle);

                foreach (float aim in new[] { 0, 0.5f, 1, 1.5f })
                {
                    Follow($"side step to {aim} at {pace}", pace, aim * MathF.PI, idle, (PlayerAction.Dodge, 0, weapon.StepTicks), idle);
                }
            }

            foreach ((MoveId blow, int built) in new[] { (weapon.ChargeHalf, 12), (weapon.ChargeFull, weapon.ChargeTicks) })
            {
                if (content.Moves.Find(blow) is { } move)
                {
                    Follow(move.Name, 0, 0, idle, (PlayerAction.Move, (int)weapon.ChargeFrom, weapon.ChargeStart), (PlayerAction.Charge, 0, built), (PlayerAction.Move, (int)blow, move.Duration), idle);
                }
            }

            void Follow(string name, float pace, float aim, params (PlayerAction Action, int Param, int Ticks)[] parts)
            {
                HeroAnimator animator = new(clips, arts, content);
                animator.Measure(puppet);
                List<Vector3[]> places = [];
                int start = 0;

                foreach ((PlayerAction action, int param, int ticks) in parts)
                {
                    for (int tick = start; tick < start + ticks; tick++)
                    {
                        Pose(puppet, animator, new PlayerState { Action = action, Param = param, ActionStart = start, Weapon = weapon.Id, JumpTick = -100 }, FormId.Base, tick, action == PlayerAction.Idle ? pace : 0, 0, gear, action == PlayerAction.Dodge ? aim : 0);
                        places.Add(Ends(puppet, gear));
                    }

                    start += ticks;
                }

                FindJumps($"{weapon.Name}: {name}", places);
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A shot in Tide is aimed as well at a run as it is while standing, with the legs running on beneath it.</summary>
    [Test]
    public void ShotsLeaveTheLegsRunning()
    {
        Puppet puppet = Hero(FormId.Tide).Puppet;

        foreach (MoveDefinition move in content.Moves.All.Where(move => move.IsMobile))
        {
            Vector3[] standing = Shoot(move, 0);

            foreach (float pace in new[] { 3.4f, 5, 7.2f })
            {
                Vector3[] running = Shoot(move, pace);
                running[0].DistanceTo(standing[0]).ShouldBeLessThan(0.25f, $"{move.Name} at {pace}");
                running[1].DistanceTo(standing[1]).ShouldBeLessThan(0.25f, $"{move.Name} at {pace}");
                (running[2].DistanceTo(standing[2]) + running[3].DistanceTo(standing[3])).ShouldBeGreaterThan(0.2f, $"{move.Name} at {pace}");
            }
        }

        watch.Found.ShouldBeEmpty();

        // Where the hands and the feet are, seen from the hips, as the first shot leaves.
        Vector3[] Shoot(MoveDefinition move, float pace)
        {
            HeroAnimator animator = new(clips, arts, content);

            for (int tick = -20; tick <= move.Shots[0].Tick; tick++)
            {
                Pose(puppet, animator, tick < 0 ? new PlayerState() : new PlayerState { Action = PlayerAction.Move, Param = (int)move.Id }, FormId.Tide, tick, pace);
            }

            return [.. new[] { BodyBone.LeftHand, BodyBone.RightHand, BodyBone.LeftFoot, BodyBone.RightFoot }.Select(bone => Place(puppet, bone) - Place(puppet, BodyBone.Hips))];
        }
    }

    /// <summary>Neither a limb of a hero nor the tip of its blade jumps from one tick to the next: not where an action begins or ends, be it out of a stance, a run or a leap, not from one blow of a move to the next, not when the next move of a chain takes over, and not when the hero meets the ground in the middle of something.</summary>
    [Test]
    public void LimbsDoNotJump()
    {
        (PlayerAction Action, int Param, int Ticks) idle = (PlayerAction.Idle, 0, 30);
        (string Name, PlayerAction Action, int Param, int Ticks)[] deeds =
        [
            ("guard", PlayerAction.Guard, 0, 90),
            ("roll", PlayerAction.Dodge, 0, Tuning.DodgeTicks),
            ("slide", PlayerAction.Slide, 0, Tuning.SlideTicks),
            ("item", PlayerAction.Item, 0, Tuning.ItemTicks),
            ("change of form", PlayerAction.Transform, 0, Tuning.TransformTicks),
            ("struck", PlayerAction.Flinch, 0, 24),
            ("broken guard", PlayerAction.Flinch, 1, Tuning.GuardBreakStun),
            ("tumble", PlayerAction.Tumble, 0, 40),
            ("down", PlayerAction.Down, 0, Tuning.DownTicks),
            ("felled", PlayerAction.Fallen, 0, 60),
            ("standing", PlayerAction.Idle, 0, 200),
            .. content.Spells.All.Select(spell => (spell.Name, PlayerAction.Cast, (int)spell.Id, spell.Duration))
        ];

        foreach (FormDefinition form in content.Forms.All)
        {
            (Puppet puppet, PuppetGear gear) = Hero(form.Id);

            MoveId[][] chains = [[.. form.GroundChain, form.GroundFinisher], [.. form.AirChain, form.AirFinisher], .. Blows.Where(move => FormOf(move) == form.Id).Select(move => new[] { move.Id })];

            foreach (MoveId[] chain in chains)
            {
                MoveDefinition[] moves = [.. chain.Select(id => content.Moves[id])];

                foreach (int landing in IsAloft(moves[0]) ? new[] { 40, int.MaxValue } : [0])
                {
                    Follow($"{moves[0].Name} and {moves.Length - 1} more", 0, landing, 0, [idle, .. moves.Select(move => (PlayerAction.Move, (int)move.Id, move == moves[^1] ? move.Duration : move.Cancel)), idle]);
                }
            }

            foreach ((string name, PlayerAction action, int param, int ticks) in deeds)
            {
                foreach ((int leaving, int landing) in new[] { (0, 0), (0, 36), (0, int.MaxValue), (24, 60) })
                {
                    foreach (float pace in new[] { 0, 3.4f, 7.2f })
                    {
                        // Which of two ways a hero is struck in is up to the tick.
                        Follow(name, leaving, landing, pace, idle, (action, param, ticks), idle);
                        Follow(name, leaving, landing, pace, idle with { Ticks = 31 }, (action, param, ticks), idle);
                    }
                }
            }

            void Follow(string name, int leaving, int landing, float pace, params (PlayerAction Action, int Param, int Ticks)[] parts)
            {
                HeroAnimator animator = new(clips, arts, content);
                List<Vector3[]> places = [];
                int start = 0;

                foreach ((PlayerAction action, int param, int ticks) in parts)
                {
                    for (int tick = start; tick < start + ticks; tick++)
                    {
                        Pose(puppet, animator, new PlayerState { Action = action, Param = param, ActionStart = start, JumpTick = -100, Grounded = tick < leaving || tick >= landing }, form.Id, tick, action == PlayerAction.Idle ? pace : 0);
                        places.Add(Ends(puppet, gear));
                    }

                    start += ticks;
                }

                FindJumps($"{form.Name}: {name} at {pace} m/s, in the air from {leaving} to {landing}", places);
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>No limb and no weapon of a monster with a skeleton jumps either, from its stance through an attack to a stagger, a fall and back.</summary>
    [Test]
    public void LimbsOfMonstersDoNotJump()
    {
        foreach ((EnemyKind kind, IFoeLook look) in Fighters())
        {
            EnemyDefinition definition = content.Enemies[kind];
            Puppet puppet = Stand();
            PuppetGear gear = look.Dress(puppet);
            puppet.Scale = Vector3.One;

            for (int index = 0; index < definition.Attacks.Count; index++)
            {
                EnemyAttackDefinition attack = definition.Attacks[index];
                FoeAnimator animator = new(clips, foes.Find(kind).ShouldNotBeNull(), definition);
                animator.Measure(puppet);
                List<Vector3[]> places = [];
                int start = 0;

                foreach ((EnemyAction action, int span) in new[] { (EnemyAction.Roam, 20), (EnemyAction.Windup, attack.Windup), (EnemyAction.Strike, attack.Strike), (EnemyAction.Recover, attack.Recover), (EnemyAction.Stagger, 40), (EnemyAction.Launched, 30), (EnemyAction.Down, 60), (EnemyAction.Roam, 30) })
                {
                    for (int tick = 0; tick < span; tick++)
                    {
                        Pose(puppet, animator, new EnemyState { Kind = kind, Action = action, Attack = index, ActionStart = start }, tick, span, 0, gear);
                        places.Add(Ends(puppet, gear));
                    }

                    start += span;
                }

                FindJumps($"{kind}: {attack.Name}", places);
            }
        }

        wrong.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A lancer warns with its elbow drawn back behind the shoulder and the point of its lance on whoever it faces, and thrusts from there.</summary>
    [Test]
    public void TheLanceIsDrawnBackAsAWarning()
    {
        EnemyDefinition definition = content.Enemies[EnemyKind.Lancer];
        Puppet puppet = Stand();
        PuppetGear gear = new LancerLook().Dress(puppet);
        puppet.Scale = Vector3.One;
        Node3D lance = gear.Blade.ShouldNotBeNull();

        foreach (EnemyAttackDefinition attack in definition.Attacks)
        {
            FoeAnimator animator = new(clips, foes.Find(EnemyKind.Lancer).ShouldNotBeNull(), definition);
            int index = definition.Attacks.ToList().IndexOf(attack);
            Act(EnemyAction.Roam, 30);
            Act(EnemyAction.Windup, attack.Windup);
            lance.GlobalBasis.Y.Normalized().Z.ShouldBeGreaterThan(0.95f, attack.Name);
            (Place(puppet, BodyBone.RightUpperArm).Z - Place(puppet, BodyBone.RightLowerArm).Z).ShouldBeGreaterThan(0.12f, attack.Name);
            float drawn = Point();
            Act(EnemyAction.Strike, attack.Strike, attack.Hits[0].Start + 1);
            lance.GlobalBasis.Y.Normalized().Z.ShouldBeGreaterThan(0.9f, attack.Name);
            (Point() - drawn).ShouldBeGreaterThan(index == 0 ? 0.3f : -0.05f, attack.Name);

            void Act(EnemyAction action, int span, int ticks = int.MaxValue)
            {
                for (int tick = 0; tick < Math.Min(span, ticks); tick++)
                {
                    Pose(puppet, animator, new EnemyState { Kind = EnemyKind.Lancer, Action = action, Attack = index, ActionStart = (int)action * 100 }, tick, span);
                }
            }
        }

        watch.Found.ShouldBeEmpty();

        float Point()
            => (lance.GlobalTransform * new Vector3(0, gear.BladeLength, 0)).Z;
    }

    /// <summary>A leg is held by the angles of its joints and an arm by where it points, alike on both sides, no matter what the animation had them do, and as far as asked.</summary>
    [Test]
    public void LimbsAreHeldByHand()
    {
        PoseBender bender = new(clips.Rig);
        (Puppet puppet, PuppetGear gear) = Hero(FormId.Ember);
        BodyPose pose = new();

        foreach ((int side, BodyBone thigh, BodyBone shin, BodyBone foot) in new[] { (1, BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg, BodyBone.LeftFoot), (-1, BodyBone.RightUpperLeg, BodyBone.RightLowerLeg, BodyBone.RightFoot) })
        {
            Leg(new LegPose(90, 90, 0, 0), 1);
            Way(thigh, shin).Dot(Vector3.Back).ShouldBeGreaterThan(0.99f);
            Way(shin, foot).Dot(Vector3.Down).ShouldBeGreaterThan(0.99f);
            Leg(new LegPose(-45, 0, 0, 0), 1);
            Way(thigh, shin).Dot(new Vector3(0, -1, -1).Normalized()).ShouldBeGreaterThan(0.99f);
            Way(shin, foot).Dot(Way(thigh, shin)).ShouldBeGreaterThan(0.99f);
            Leg(new LegPose(0, 0, 0, 30), 1);
            Way(thigh, shin).Dot(new Vector3(side * 0.5f, -MathF.Sqrt(0.75f), 0)).ShouldBeGreaterThan(0.99f);
            Leg(new LegPose(90, 90, 0, 0), 0);
            Way(thigh, shin).Dot(Vector3.Down).ShouldBeGreaterThan(0.99f);
            Leg(new LegPose(90, 0, 0, 0), 0.5f);
            Way(thigh, shin).Dot(new Vector3(0, -1, 1).Normalized()).ShouldBeGreaterThan(0.99f);

            void Leg(LegPose leg, float weight)
            {
                clips.Clip("UAL1/A_TPose").Sample(0, pose);
                bender.Leg(pose, side, leg, weight);
                puppet.Apply(pose);
            }
        }

        // The arm is told apart from the turn of the chest, which it takes over by none, half or all of it.
        ArmPose arm = new(new Vector3(-0.6f, -0.8f, 0), new Vector3(-0.3f, -0.4f, 0.9f), new Vector3(0, 0.6f, 0.8f), 0);
        Quaternion turned = new(Vector3.Up, 1.2f);

        foreach (float follow in new[] { 0, 0.5f, 1 })
        {
            foreach ((int side, BodyBone upper, BodyBone lower, BodyBone hand, Node3D? blade) in new[] { (1, BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand, gear.OffBlade), (-1, BodyBone.RightUpperArm, BodyBone.RightLowerArm, BodyBone.RightHand, gear.Blade) })
            {
                clips.Clip("UAL2/Sword_Regular_B").Sample(0.2f, pose);
                pose.Rotations[(int)BodyBone.Hips] = turned * clips.Rig.Rests[(int)BodyBone.Hips].Basis.GetRotationQuaternion();

                foreach (BodyBone bone in new[] { BodyBone.Spine, BodyBone.Chest, BodyBone.UpperChest })
                {
                    pose.Rotations[(int)bone] = clips.Rig.Rests[(int)bone].Basis.GetRotationQuaternion();
                }

                bender.Arm(pose, side, arm with { Follow = follow }, 1);
                puppet.Apply(pose);
                Way(upper, lower).Dot(Asked(arm.Upper)).ShouldBeGreaterThan(0.99f);
                Way(lower, hand).Dot(Asked(arm.Lower)).ShouldBeGreaterThan(0.99f);
                blade.ShouldNotBeNull().GlobalBasis.Y.Normalized().Dot(Asked(arm.Blade)).ShouldBeGreaterThan(0.97f);

                Vector3 Asked(Vector3 way)
                    => (Quaternion.Identity.Slerp(turned, follow) * new Vector3(-side * way.X, way.Y, way.Z)).Normalized();
            }
        }

        arm.Toward(arm with { Upper = Vector3.Zero, Follow = 1 }, 0.5f).ShouldBe(arm with { Upper = arm.Upper * 0.5f, Follow = 0.5f });
        watch.Found.ShouldBeEmpty();

        Vector3 Way(BodyBone from, BodyBone to)
            => (Place(puppet, to) - Place(puppet, from)).Normalized();
    }

    /// <summary>The arms of a body that lies there or gets up rest beside it with the hands on the ground and the blades flat.</summary>
    [Test]
    public void LyingArmsRestOnTheGround()
    {
        PoseBender bender = new(clips.Rig);
        (Puppet puppet, PuppetGear gear) = Hero(FormId.Ember);
        BodyPose pose = new();

        foreach ((string clip, float time, float rise) in new[] { ("UAL2/LayToIdle", 0, 0), ("UAL2/LayToIdle", 0.25f, 0.5f), ("UAL2/LayToIdle", 0.4f, 1), ("UAL1/Death01", 2.3f, 0) })
        {
            clips.Clip(clip).Sample(time, pose);
            bender.Lay(pose, 1, rise, 1);
            bender.Lay(pose, -1, rise, 1);
            puppet.Apply(pose);

            foreach ((BodyBone hand, Node3D? blade) in new[] { (BodyBone.LeftHand, gear.OffBlade), (BodyBone.RightHand, gear.Blade) })
            {
                string name = $"{hand}: {clip} at {time}";
                Place(puppet, hand).Y.ShouldBeInRange(0, 0.14f, name);
                Tip(blade.ShouldNotBeNull(), gear.BladeLength).Y.ShouldBeInRange(-0.05f, 0.25f, name);
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    private Puppet Stand()
    {
        Puppet puppet = new(clips.Rig, kit);
        Stage.AddChild(puppet);
        return puppet;
    }

    private (Puppet Puppet, PuppetGear Gear) Hero(FormId form, int body = 0, WeaponId weapon = WeaponId.Blade)
    {
        Puppet puppet = Stand();
        PuppetGear gear = Heroes.Dress(puppet, wardrobe.Pick(wardrobe.Starter, LookPart.Body, body), form, weapon);
        puppet.Scale = Vector3.One;
        return (puppet, gear);
    }

    // The form a move belongs to, which decides what the hero holds while it is performed.
    private FormId FormOf(MoveDefinition move)
        => move.Shots.Count > 0 ? FormId.Tide : move.Id is >= MoveId.Twin1 and <= MoveId.MeteorFinish ? FormId.Ember : FormId.Base;

    private bool IsAloft(MoveDefinition move)
        => move.IsAerial || move.RiseTick >= 0;

    private void Pose(Puppet puppet, HeroAnimator animator, PlayerState state, FormId form, int tick, float pace = 0, float rise = 0, PuppetGear? gear = null, float aim = 0)
    {
        state.Form = form;
        animator.Update(state, tick, pace, rise, SimTime.Delta, aim);
        gear?.Slide(animator.Slide);
        puppet.Apply(animator.Pose, 1 - animator.Both);
        puppet.Swing(animator.Turn, animator.Lift);
    }

    // Everyone among the monsters who has a skeleton, and what they wear.
    private IEnumerable<(EnemyKind Kind, IFoeLook Look)> Fighters()
    {
        FolkBook people = new(wardrobe);
        return
        [
            (EnemyKind.Lancer, new LancerLook()),
            (EnemyKind.Regent, new RegentLook()),
            (EnemyKind.Cas, new PersonLook(Heroes, people[Townsfolk.Cas], EnemyKind.Cas)),
            (EnemyKind.Vell, new PersonLook(Heroes, people[Townsfolk.Vell], EnemyKind.Vell)),
            (EnemyKind.Outsider, new PersonLook(Heroes, people[Townsfolk.Outsider], EnemyKind.Outsider)),
            (EnemyKind.Tipper, new PersonLook(Heroes, people[Townsfolk.Posy], EnemyKind.Tipper))
        ];
    }

    private void Pose(Puppet puppet, FoeAnimator animator, EnemyState state, int time, int span, float pace = 0, PuppetGear? gear = null)
    {
        animator.Update(state, time, span, pace, SimTime.Delta);
        gear?.Slide(animator.Slide);
        puppet.Apply(animator.Pose, 1 - animator.Both);
        puppet.Swing(new Quaternion(Vector3.Up, animator.Yaw), animator.Lift);
    }

    private Vector3 Place(Puppet puppet, BodyBone bone)
        => puppet.Bone(bone).GlobalPosition;

    private Vector3 Tip(Node3D blade, float length)
        => blade.GlobalTransform * new Vector3(0, length, 0);

    // Where everything is that can jump: the head, the limbs and, behind them, the tips of the weapons.
    private Vector3[] Ends(Puppet puppet, PuppetGear gear)
        => [.. ends.Select(bone => Place(puppet, bone)), .. new[] { gear.Blade, gear.OffBlade }.OfType<Node3D>().Select(blade => Tip(blade, gear.BladeLength))];

    // Notes when a weapon comes too near to the middle of the head or to the line from the hips to the neck, or enters the ground.
    private void Check(string name, Puppet puppet, Node3D weapon, float length, float leastHead, float leastTrunk, bool isAboveGround, float butt = 0)
    {
        Vector3 guard = weapon.GlobalTransform * new Vector3(0, 0.14f, 0);
        Vector3 foot = weapon.GlobalTransform * new Vector3(0, -butt, 0);
        Vector3 tip = Tip(weapon, length);
        Vector3 middle = puppet.Bone(BodyBone.Head).GlobalTransform * new Vector3(0, 0.12f, 0.02f);
        Vector3[] nearest = Geometry3D.GetClosestPointsBetweenSegments(guard, tip, Place(puppet, BodyBone.Hips), Place(puppet, BodyBone.Neck));
        float head = Geometry3D.GetClosestPointToSegment(middle, butt > 0 ? foot : guard, tip).DistanceTo(middle);
        float trunk = nearest[0].DistanceTo(nearest[1]);

        if (head < leastHead)
        {
            wrong.Add($"{name}: {head:0.00} m from the head");
        }

        if (trunk < leastTrunk)
        {
            wrong.Add($"{name}: {trunk:0.00} m from the trunk");
        }

        if (isAboveGround && MathF.Min(tip.Y, foot.Y) < -0.05f)
        {
            wrong.Add($"{name}: {-MathF.Min(tip.Y, foot.Y):0.00} m into the ground");
        }
    }

    // A limb that jumps goes much further in one tick than in the ones around it, unlike one that swings fast.
    private void FindJumps(string name, List<Vector3[]> places)
    {
        for (int end = 0; end < places[0].Length; end++)
        {
            bool isWeapon = end >= ends.Length;
            float[] steps = [.. places.Zip(places.Skip(1), (one, next) => one[end].DistanceTo(next[end]))];

            for (int tick = 1; tick + 1 < steps.Length; tick++)
            {
                if (steps[tick] > (2 * MathF.Max(steps[tick - 1], steps[tick + 1])) + (isWeapon ? 0.3f : 0.12f))
                {
                    wrong.Add($"{name} at {tick}: {(isWeapon ? "weapon" : ends[end])} jumps by {steps[tick]:0.00} m");
                }

                // Out and back again within a tick or two is a flick, however fast the ticks around it are.
                if (isWeapon && tick + 2 < steps.Length && steps[tick] > 0.5f && steps[tick + 1] > 0.5f && places[tick][end].DistanceTo(places[tick + 2][end]) < 0.35f * MathF.Min(steps[tick], steps[tick + 1]))
                {
                    wrong.Add($"{name} at {tick}: weapon flicks by {steps[tick]:0.00} m and back by {steps[tick + 1]:0.00} m");
                }
            }
        }
    }
}
