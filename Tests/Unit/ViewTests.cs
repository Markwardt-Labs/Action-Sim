namespace Markwardt.ActionSim;

/// <summary>
/// What a match is seen with, all of which is built in code rather than loaded: every shape, body and effect can be made, and shown
/// in every state the simulation can put it in, without the engine complaining.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ViewTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ModelKit kit = new();
    private readonly ClipLibrary clips = new();
    private readonly FoeArtBook foes = new();
    private readonly HeroStyles styles = new();
    private readonly ErrorWatch watch = new();
    private readonly float frame = SimTime.Delta;
    private WorldViews? views;
    private Node3D? stage;

    private WorldViews Views => views ??= new WorldViews(content, kit, clips, new MoveArtBook(), foes, new HeroLook(), styles);

    private Node3D Stage => stage ?? throw new InvalidOperationException("The test has no stage.");

    /// <summary>Gives a test an empty stage and listens for what the engine complains about.</summary>
    [Setup]
    public void Open()
    {
        stage = new Node3D();
        TestScene.AddChild(stage);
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

    /// <summary>The shapes made by hand are the size they were asked for, wound the way the engine's own are and closed toward the outside.</summary>
    [Test]
    public void ShapesFaceOutward()
    {
        float usual = Winding(new BoxMesh());
        MathF.Abs(usual - 0.5f).ShouldBe(0.5f, 0.001f);
        Outward(new BoxMesh()).ShouldBe(1, 0.001f);
        (string Name, Mesh Mesh)[] shapes =
        [
            ("limb", kit.Limb(0.5f, 0.1f, 0.05f)),
            ("lathe", kit.Lathe(new Vector2(0.3f, 0), new Vector2(0.5f, 0.4f), new Vector2(0, 1))),
            ("blade", kit.Blade(1, 0.2f, 0.05f)),
            ("plate", kit.Plate(0.1f, new Vector2(-1, 0), new Vector2(1, 0), new Vector2(1.2f, 0.6f), new Vector2(0, 1), new Vector2(-1.2f, 0.6f))),
            ("tube", kit.Tube(1, 2))
        ];

        foreach ((string name, Mesh mesh) in shapes)
        {
            mesh.GetSurfaceCount().ShouldBe(1, name);
            Winding(mesh).ShouldBe(usual, 0.001f, name);
            Outward(mesh).ShouldBe(1, 0.001f, name);
        }

        Aabb limb = kit.Limb(0.5f, 0.1f, 0.05f).GetAabb();
        limb.Position.Y.ShouldBe(-0.1f, 0.001f);
        limb.End.Y.ShouldBe(0.55f, 0.001f);
        limb.Size.X.ShouldBe(0.2f, 0.001f);
        Aabb blade = kit.Blade(1, 0.2f, 0.05f).GetAabb();
        blade.Position.DistanceTo(new Vector3(-0.1f, 0, -0.025f)).ShouldBeLessThan(0.001f);
        blade.End.DistanceTo(new Vector3(0.1f, 1, 0.025f)).ShouldBeLessThan(0.001f);
        Aabb plate = kit.Plate(0.1f, new Vector2(-1, 0), new Vector2(1, 0), new Vector2(1.2f, 0.6f), new Vector2(0, 1), new Vector2(-1.2f, 0.6f)).GetAabb();
        plate.Position.DistanceTo(new Vector3(-1.2f, 0, -0.05f)).ShouldBeLessThan(0.001f);
        plate.End.DistanceTo(new Vector3(1.2f, 1, 0.05f)).ShouldBeLessThan(0.001f);
        Aabb tube = kit.Tube(1, 2).GetAabb();
        tube.Position.Y.ShouldBe(0, 0.001f);
        tube.End.Y.ShouldBe(2, 0.001f);
        tube.Size.X.ShouldBe(2, 0.001f);
        kit.Box(new Vector3(1, 2, 3)).GetAabb().Size.DistanceTo(new Vector3(1, 2, 3)).ShouldBeLessThan(0.001f);
        kit.Ball.GetAabb().Size.DistanceTo(Vector3.One * 2).ShouldBeLessThan(0.05f);

        kit.Limb(0.5f, 0.1f, 0.05f).ShouldBeSameAs(shapes[0].Mesh);
        kit.Limb(0.5f, 0.1f, 0.06f).ShouldNotBeSameAs(shapes[0].Mesh);
        kit.Blade(1, 0.2f, 0.05f).ShouldBeSameAs(shapes[2].Mesh);
        kit.Ball.ShouldBeSameAs(kit.Ball);
        kit.Disc.ShouldNotBeSameAs(kit.Card);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Materials are shared by everything of the same color, and every shader of the game is there to be used.</summary>
    [Test]
    public void MaterialsAreShared()
    {
        ShaderMaterial red = kit.Toon(Colors.Red).ShouldBeOfType<ShaderMaterial>();
        kit.Toon(Colors.Red).ShouldBeSameAs(red);
        kit.Toon(Colors.Red, 0.5f).ShouldNotBeSameAs(red);
        kit.Toon(Colors.Red, 0, 1).ShouldNotBeSameAs(red);
        kit.Toon(Colors.Blue).ShouldNotBeSameAs(red);
        red.Shader.ShouldBeSameAs(kit.Shader("Toon"));
        red.GetShaderParameter("albedo").AsColor().ShouldBe(Colors.Red);
        ShaderMaterial line = red.NextPass.ShouldBeOfType<ShaderMaterial>();
        line.Shader.ShouldBeSameAs(kit.Shader("Outline"));
        kit.Toon(Colors.Blue).NextPass.ShouldBeSameAs(line);
        kit.Toon(Colors.Red, 0, 0, false).NextPass.ShouldBeNull();

        string[] shaders = [.. DirAccess.GetFilesAt("res://Shaders").Where(file => file.EndsWith(".gdshader", StringComparison.Ordinal)).Select(file => file[..^9])];
        shaders.Length.ShouldBeGreaterThanOrEqualTo(9);

        foreach (string shader in shaders)
        {
            kit.Shader(shader).ShouldNotBeNull(shader);
            kit.Shader(shader).Code.Length.ShouldBeGreaterThan(100, shader);
            kit.Shader(shader).ShouldBeSameAs(kit.Shader(shader));
        }

        kit.Effect("Aura").ShouldBeSameAs(kit.Effect("Aura"));
        kit.Effect("Aura").ShouldNotBeSameAs(kit.Effect("Ring"));
        kit.Effect("Aura").GetShaderParameter("noise").AsGodotObject().ShouldBeSameAs(kit.Noise);
        kit.Effect("Beam").GetShaderParameter("noise").AsGodotObject().ShouldBeSameAs(kit.Noise);
        kit.Effect("Ring").GetShaderParameter("noise").VariantType.ShouldBe(Variant.Type.Nil);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every style in every form is a whole body in the colors of its player, and only the form that fights without a blade puts it away.</summary>
    [Test]
    public void EveryStyleAndFormIsWorn()
    {
        for (int style = 0; style < styles.All.Count; style++)
        {
            List<Color> edges = [];

            foreach (FormDefinition form in content.Forms.All)
            {
                string name = $"{styles[style].Name} as {form.Name}";
                PlayerView view = Views.Player();
                Stage.AddChild(view);
                Vector3 place = new(style * 3, 0, (int)form.Id * 3);
                view.Show(new PlayerState { Form = form.Id }, place, 0.4f, 0, style, "Ada", frame);
                view.Position.ShouldBe(place, name);
                view.Rotation.Y.ShouldBe(0.4f, 0.0001f, name);
                view.Chest.DistanceTo(place + new Vector3(0, 0.95f, 0)).ShouldBeLessThan(0.0001f, name);
                view.Tint.ShouldBe(styles[style].Coat, name);
                edges.Add(view.Edge);
                MeshInstance3D[] parts = Parts(view);
                parts.Length.ShouldBeGreaterThan(40, name);
                parts.ShouldAllBe(part => part.Mesh != null && part.MaterialOverride != null, name);
                (view.BladeTip.DistanceTo(Bone(view, BodyBone.RightHand).GlobalPosition) > 0.5f).ShouldBe(form.Id != FormId.Tide, name);
                view.CastHand.DistanceTo(Bone(view, BodyBone.LeftHand).GlobalPosition).ShouldBeLessThan(0.0001f, name);
                Bone(view, BodyBone.Head).GlobalPosition.Y.ShouldBeInRange(Tuning.PlayerHeight * 0.65f, Tuning.PlayerHeight * 1.05f, name);
                ShouldBeSound(Joints(view), name);
            }

            edges.Distinct().Count().ShouldBe(content.Forms.All.Count, styles[style].Name);
        }

        styles[styles.All.Count].ShouldBeSameAs(styles[0]);
        styles[-1].ShouldBeSameAs(styles.All[^1]);
        styles.All.Select(style => style.Name).Distinct().Count().ShouldBe(styles.All.Count);
        styles.All.Select(style => style.Coat).Distinct().Count().ShouldBe(styles.All.Count);

        // A form that ends takes its look with it and leaves nothing of it on the body.
        PlayerView changing = Views.Player();
        Stage.AddChild(changing);
        changing.Show(new PlayerState(), Vector3.Zero, 0, 0, 0, "", frame);
        int plain = Parts(changing).Length;
        Color edge = changing.Edge;
        changing.Show(new PlayerState { Form = FormId.Ember }, Vector3.Zero, 0, 1, 0, "", frame);
        changing.Edge.ShouldNotBe(edge);
        changing.Show(new PlayerState(), Vector3.Zero, 0, 2, 0, "", frame);
        Parts(changing).Length.ShouldBe(plain);
        changing.Edge.ShouldBe(edge);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every move is performed from its first tick to its last with the body in one piece and near where the simulation has it, and a blade that strikes leaves a streak.</summary>
    [Test]
    public void EveryMoveIsPerformed()
    {
        foreach (FormDefinition form in content.Forms.All)
        {
            PlayerView view = Views.Player();
            Stage.AddChild(view);
            view.Show(new PlayerState { Form = form.Id }, Vector3.Zero, 0, 0, 0, "", frame);
            Node3D[] joints = Joints(view);
            Node3D hips = Bone(view, BodyBone.Hips);
            BladeTrail[] trails = [.. Below(view).OfType<BladeTrail>()];
            trails.Length.ShouldBe(form.Id switch { FormId.Tide => 0, FormId.Ember => 2, _ => 1 }, form.Name);
            int tick = 1;

            foreach (MoveDefinition move in content.Moves.All)
            {
                PlayerState state = new() { Form = form.Id, Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = tick, ActionEnd = tick + move.Duration };
                bool hasCut = false;

                for (int time = 0; time <= move.Duration; time++)
                {
                    string name = $"{form.Name}: {move.Name} at {time}";
                    view.Show(state, new Vector3(0, 0, -time * 0.05f), 0, tick + time, 0, "", frame);
                    ShouldBeSound(joints, name);
                    hips.Position.Y.ShouldBeInRange(0.2f, 1.3f, name);
                    new Vector2(hips.Position.X, hips.Position.Z).Length().ShouldBeLessThan(0.5f, name);
                    hasCut |= trails.Any(trail => trail.Mesh.GetSurfaceCount() > 0);
                }

                hasCut.ShouldBe(trails.Length > 0 && move.Hits.Count > 0, $"{form.Name}: {move.Name}");
                tick += move.Duration + 1;
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The hero is shown standing, running, in the air and in everything else it can do, a move or spell nobody knows included.</summary>
    [Test]
    public void TheHeroIsShownInEveryState()
    {
        PlayerView view = Views.Player();
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, 0, "", frame);
        Node3D[] joints = Joints(view);
        Node3D hips = Bone(view, BodyBone.Hips);
        int tick = 1;

        foreach (float pace in new[] { 0, 2.5f, 5, 7.2f, 12 })
        {
            Play(view, joints, hips, new PlayerState(), tick, 50, time => new Vector3(0, 0, -pace * time * frame), $"running at {pace}");
            tick += 50;
        }

        PlayerState[] flights =
        [
            new() { Grounded = false, JumpTick = tick },
            new() { Grounded = false, JumpTick = tick + 40, DoubleJumped = true },
            new() { Grounded = false, JumpTick = tick + 40, DoubleJumped = true, Gliding = true },
            new()
        ];

        foreach (PlayerState flight in flights)
        {
            float from = flight.Grounded ? 0 : 2;
            Play(view, joints, hips, flight, tick, 40, time => new Vector3(0, from + (flight.Grounded ? 0 : MathF.Sin(time * 0.08f) * 2), -time * 0.1f), $"in the air {Array.IndexOf(flights, flight)}");
            tick += 40;
        }

        foreach (PlayerAction action in Enum.GetValues<PlayerAction>())
        {
            int[] choices = action switch
            {
                PlayerAction.Cast => [.. content.Spells.All.Select(spell => (int)spell.Id), 0, 99],
                PlayerAction.Move => [0, 9999],
                PlayerAction.Item => [(int)CommandCode.Tonic, (int)CommandCode.Ether],
                PlayerAction.Transform => [(int)FormId.Ember, (int)FormId.Tide],
                _ => [0]
            };

            foreach (int choice in choices)
            {
                // A flinch takes one of two animations by the tick it began on.
                for (int turn = 0; turn < (action == PlayerAction.Flinch ? 2 : 1); turn++)
                {
                    PlayerState state = new() { Action = action, Param = choice, ActionStart = tick, ActionEnd = tick + 45, Grounded = action != PlayerAction.Slide };
                    Play(view, joints, hips, state, tick, 70, _ => Vector3.Zero, $"{action} {choice}");
                    tick += 71;
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero that falls fades, one that returns flickers while nothing can strike it, one that is struck lights up, and its name is shown to others while it stands.</summary>
    [Test]
    public void TheHeroShowsHowItFares()
    {
        PlayerView view = Views.Player();
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, 0, "Ada", frame);
        MeshInstance3D part = Parts(view)[0];
        Label3D label = Below(view).OfType<Label3D>().Single();
        label.Visible.ShouldBeTrue();
        label.Text.ShouldBe("Ada");
        view.Show(new PlayerState(), Vector3.Zero, 0, 1, 0, "", frame);
        label.Visible.ShouldBeFalse();

        view.Hurt();
        view.Show(new PlayerState(), Vector3.Zero, 0, 2, 0, "Ada", frame);
        Color struck = part.GetInstanceShaderParameter("flash").AsColor();
        struck.R.ShouldBe(1);
        struck.A.ShouldBeInRange(0.7f, 0.9f);

        for (int tick = 3; tick < 20; tick++)
        {
            view.Show(new PlayerState(), Vector3.Zero, 0, tick, 0, "Ada", frame);
        }

        part.GetInstanceShaderParameter("flash").AsColor().A.ShouldBe(0);

        PlayerState fallen = new() { Action = PlayerAction.Fallen, ActionStart = 20, Health = 0 };

        for (int tick = 20; tick <= 70; tick++)
        {
            view.Show(fallen, Vector3.Zero, 0, tick, 0, "Ada", frame);
        }

        part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0.4f, 0.001f);
        label.Visible.ShouldBeFalse();

        List<float> flicker = [];

        for (int tick = 71; tick < 71 + Tuning.RespawnSafeTicks - 2; tick++)
        {
            view.Show(new PlayerState(), new Vector3(8, 0, 0), 0, tick, 0, "Ada", frame);
            flicker.Add(part.GetInstanceShaderParameter("fade").AsSingle());
        }

        flicker.ShouldAllBe(fade => fade >= 0.19f && fade <= 0.91f);
        (flicker.Max() - flicker.Min()).ShouldBeGreaterThan(0.5f);
        label.Visible.ShouldBeTrue();

        for (int tick = 0; tick < 10; tick++)
        {
            view.Show(new PlayerState(), new Vector3(8, 0, 0), 0, 300 + tick, 0, "Ada", frame);
        }

        part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(1, 0.001f);

        // A form glows in its color for as long as it lasts.
        view.Show(new PlayerState { Form = FormId.Ember }, new Vector3(8, 0, 0), 0, 320, 0, "Ada", frame);
        Color glow = Parts(view)[0].GetInstanceShaderParameter("flash").AsColor();
        glow.A.ShouldBeInRange(0.05f, 0.3f);
        glow.R.ShouldBeGreaterThan(glow.B);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero that is somewhere else all of a sudden, as after a fall, draws no streak across the gap.</summary>
    [Test]
    public void AStreakDoesNotCrossAJump()
    {
        PlayerView view = Views.Player();
        Stage.AddChild(view);
        MoveDefinition move = content.Moves[MoveId.Slash1];
        HitDefinition hit = move.Hits[0];
        PlayerState state = new() { Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = 10, ActionEnd = 10 + move.Duration };

        for (int time = 0; time < hit.Start + 2; time++)
        {
            view.Show(state, Vector3.Zero, 0, 10 + time, 0, "", frame);
        }

        BladeTrail trail = Below(view).OfType<BladeTrail>().Single();
        trail.Mesh.GetSurfaceCount().ShouldBe(1);
        view.Show(state, new Vector3(12, 0, 0), 0, 10 + hit.Start + 2, 0, "", frame);
        trail.Mesh.GetSurfaceCount().ShouldBe(0);
        view.Show(state, new Vector3(12, 0, 0.05f), 0, 10 + hit.Start + 3, 0, "", frame);
        trail.Mesh.GetSurfaceCount().ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every kind of monster has a body of its own that stands on the ground and is about as tall as the simulation takes it to be.</summary>
    [Test]
    public void EveryMonsterHasABody()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            view.Definition.ShouldBeSameAs(enemy);
            (view is DummyView).ShouldBe(enemy.Kind == EnemyKind.Dummy, enemy.Name);
            (view is PuppetEnemyView).ShouldBe(foes.Find(enemy.Kind) is not null, enemy.Name);
            Vector3 place = new((int)enemy.Kind * 5, 0, -2);
            view.Show(Doing(enemy, EnemyAction.Roam, 0, 40), place, 0.7f, 0, frame);
            view.Position.ShouldBe(place, enemy.Name);
            view.Rotation.Y.ShouldBe(0.7f, 0.0001f, enemy.Name);
            view.Center.DistanceTo(place + new Vector3(0, enemy.Height * 0.5f, 0)).ShouldBeLessThan(0.0001f, enemy.Name);
            Parts(view).Length.ShouldBeGreaterThan(5, enemy.Name);
            Aabb box = Extent(view);
            box.End.Y.ShouldBeInRange(enemy.Height * 0.9f, enemy.Height * 1.4f, enemy.Name);
            box.Position.Y.ShouldBeInRange(-0.4f, 0.3f, enemy.Name);
            (box.GetCenter() - place).Length().ShouldBeLessThan(enemy.Height, enemy.Name);
            ShouldBeSound(Joints(view), enemy.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every monster can be shown doing everything it does, with every attack it has and with one it does not have.</summary>
    [Test]
    public void EveryMonsterActs()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            int tick = 0;

            foreach (EnemyAction action in Enum.GetValues<EnemyAction>())
            {
                bool isAttack = action is EnemyAction.Windup or EnemyAction.Strike or EnemyAction.Recover;
                int[] attacks = isAttack ? [.. Enumerable.Range(0, enemy.Attacks.Count), -1, 99] : [0];

                foreach (int attack in attacks)
                {
                    EnemyAttackDefinition? known = attack >= 0 && attack < enemy.Attacks.Count ? enemy.Attacks[attack] : null;
                    int span = action switch
                    {
                        EnemyAction.Windup => known?.Windup ?? 20,
                        EnemyAction.Strike => known?.Strike ?? 20,
                        EnemyAction.Recover => known?.Recover ?? 20,
                        EnemyAction.Spawn => enemy.SpawnTicks,
                        _ => 40
                    };
                    EnemyState state = Doing(enemy, action, tick, span, attack);

                    for (int time = 0; time <= span + 5; time++)
                    {
                        float height = action == EnemyAction.Launched ? MathF.Sin(MathF.PI * time / (span + 5)) * 3 : 0;
                        view.Show(state, new Vector3(time * 0.06f, height, 0), 0.3f, tick + time, frame);
                        ShouldBeSound(joints, $"{enemy.Name}: {action} {attack} at {time}");
                    }

                    tick += span + 6;
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A monster fades in as it enters and out as it falls, warns before it strikes and lights up when it is struck.</summary>
    [Test]
    public void AMonsterShowsHowItFares()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            MeshInstance3D part = Parts(view)[0];
            view.Show(Doing(enemy, EnemyAction.Spawn, 0, 40), Vector3.Zero, 0, 10, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0.25f, 0.001f, enemy.Name);
            view.Show(Doing(enemy, EnemyAction.Roam, 40, 80), Vector3.Zero, 0, 41, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(1, 0.001f, enemy.Name);

            view.Show(Doing(enemy, EnemyAction.Windup, 41, 30), Vector3.Zero, 0, 45, frame);
            Color warning = part.GetInstanceShaderParameter("flash").AsColor();
            warning.R.ShouldBe(1, enemy.Name);
            warning.G.ShouldBeLessThan(0.5f, enemy.Name);
            warning.A.ShouldBeInRange(0, 0.33f, enemy.Name);

            view.Hurt();
            view.Show(Doing(enemy, EnemyAction.Stagger, 46, 20), Vector3.Zero, 0, 47, frame);
            Color struck = part.GetInstanceShaderParameter("flash").AsColor();
            struck.G.ShouldBe(1, enemy.Name);
            struck.A.ShouldBeInRange(0.6f, 0.85f, enemy.Name);

            for (int tick = 48; tick < 66; tick++)
            {
                view.Show(Doing(enemy, EnemyAction.Stagger, 46, 20), Vector3.Zero, 0, tick, frame);
            }

            part.GetInstanceShaderParameter("flash").AsColor().A.ShouldBe(0, enemy.Name);
            view.Show(Doing(enemy, EnemyAction.Dying, 66, 40), Vector3.Zero, 0, 96, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0.25f, 0.001f, enemy.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Sparks, rings, shells, pillars and lights appear, fade and make room, and when a pool is used up the one with the least left to show gives way.</summary>
    [Test]
    public void EffectsComeAndGo()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        MultiMesh sparks = Sparks(effects);
        MeshInstance3D[] shapes = Shapes(effects);
        OmniLight3D[] lights = [.. effects.GetChildren().OfType<OmniLight3D>()];
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(0);
        shapes.ShouldAllBe(shape => !shape.Visible);
        lights.ShouldAllBe(light => !light.Visible);

        effects.Emit(Vector3.Up, Vector3.Right * 2, Colors.Red, 0.5f, 0.1f, SparkShape.Star, 4, 1, 0.2f, 1);
        effects.Burst(Vector3.Zero, Colors.Blue, 20, 3, 0.4f, 0.1f, SparkShape.Glow, 9, 1);
        effects.Flash(Vector3.Zero, Colors.White, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(22);
        effects._Process(0.15f);
        sparks.VisibleInstanceCount.ShouldBe(21);
        effects._Process(0.5f);
        sparks.VisibleInstanceCount.ShouldBe(0);

        // More sparks than there is room for are dropped rather than written past the end.
        effects.Burst(Vector3.Zero, Colors.Blue, sparks.InstanceCount + 300, 3, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(sparks.InstanceCount);
        effects._Process(2);
        sparks.VisibleInstanceCount.ShouldBe(0);

        effects.Ring(new Vector3(1, 0, 1), Colors.Red, 0.5f, 4, 1);
        MeshInstance3D ring = shapes.Single(shape => shape.Visible);
        ring.Position.ShouldBe(new Vector3(1, 0, 1));
        ring.Scale.X.ShouldBe(0.5f, 0.001f);
        ring.GetInstanceShaderParameter("tint").AsColor().ShouldBe(Colors.Red);
        effects._Process(0.5f);
        ring.Scale.X.ShouldBeInRange(2.25f, 4);
        ring.GetInstanceShaderParameter("strength").AsSingle().ShouldBeInRange(0.1f, 1);
        effects._Process(0.6f);
        ring.Visible.ShouldBeFalse();

        effects.Ring(Vector3.Zero, Colors.Red, 1.5f, 2, 1, 0.5f, Vector3.Back);
        ring = shapes.Single(shape => shape.Visible);
        (ring.Basis.Y.Normalized() - Vector3.Back).Length().ShouldBeLessThan(0.001f);
        ring.Scale.X.ShouldBe(1.5f, 0.001f);
        effects.Ring(Vector3.Zero, Colors.Red, 1, 2, 1, 0.5f, Vector3.Up);
        effects.Ring(Vector3.Zero, Colors.Red, 1, 2, 1, 0.5f, Vector3.Zero);
        shapes.Where(shape => shape.Visible).ShouldAllBe(shape => shape.Transform.IsFinite());
        effects._Process(2);

        effects.Shell(Vector3.Up, Colors.Green, 1, 3, 0.5f, 0.4f);
        MeshInstance3D shell = shapes.Single(shape => shape.Visible);
        shell.ShouldNotBeSameAs(ring);
        shell.GetInstanceShaderParameter("fill").AsSingle().ShouldBe(0.4f, 0.001f);
        effects.Pillar(Vector3.Zero, Colors.Yellow, 1.5f, 8, 0.5f, 0.7f);
        MeshInstance3D pillar = shapes.Single(shape => shape.Visible && shape != shell);
        pillar.Scale.DistanceTo(new Vector3(1.5f, 8, 1.5f)).ShouldBeLessThan(0.001f);
        effects._Process(0.25f);
        pillar.Scale.Y.ShouldBe(8, 0.001f);
        pillar.Scale.X.ShouldBeInRange(0.75f, 1.4f);
        effects._Process(1);
        shapes.ShouldAllBe(shape => !shape.Visible);

        // The rings are used up one by one; the next ring takes the place of the one that is nearly over.
        int count = 0;

        while (shapes.Count(shape => shape.Visible) == count)
        {
            effects.Ring(new Vector3(count, 0, 0), Colors.Red, 1, 2, 5 - (count * 0.1f));
            count++;
        }

        count--;
        count.ShouldBeGreaterThan(10);
        shapes.Count(shape => shape.Visible).ShouldBe(count);
        shapes.Count(shape => shape.Visible && shape.Position.X == count - 1).ShouldBe(0);
        shapes.Count(shape => shape.Visible && shape.Position.X == count).ShouldBe(1);
        shapes.Count(shape => shape.Visible && shape.Position.X == 0).ShouldBe(1);
        effects._Process(6);

        effects.Light(Vector3.Up, Colors.Orange, 4, 10, 1);
        OmniLight3D light = lights.Single(lamp => lamp.Visible);
        light.LightEnergy.ShouldBe(4, 0.001f);
        light.OmniRange.ShouldBe(10, 0.001f);
        effects._Process(0.5f);
        light.LightEnergy.ShouldBe(2, 0.01f);
        effects._Process(0.6f);
        light.Visible.ShouldBeFalse();

        for (int index = 0; index < lights.Length + 2; index++)
        {
            effects.Light(Vector3.Up * index, Colors.Orange, 4, 10, 1);
        }

        lights.Count(lamp => lamp.Visible).ShouldBe(lights.Length);

        for (int index = 0; index < 200; index++)
        {
            effects.Between(-2, 3).ShouldBeInRange(-2, 3);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every zone is shown from its first tick to its last, where it is, by shapes of its own or by what it sends to the effects.</summary>
    [Test]
    public void EveryZoneIsShown()
    {
        foreach (ZoneDefinition zone in content.Zones.All)
        {
            string name = zone.Kind.ToString();
            EffectLayer effects = new(kit);
            Stage.AddChild(effects);
            MultiMesh sparks = Sparks(effects);
            MeshInstance3D[] shapes = Shapes(effects);
            ZoneView view = Views.Zone(zone.Kind, effects);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            Vector3 place = new(2, 0, -3);
            ZoneState state = new() { Kind = zone.Kind, Position = place, StartTick = 50, EndTick = 50 + zone.Duration };
            bool isSeen = Parts(view).Length > 0;

            for (int time = 0; time <= zone.Duration + 3; time++)
            {
                view.Show(state, place, 50 + time, frame);
                effects._Process(frame);
                ShouldBeSound(joints, $"{name} at {time}");
                isSeen |= sparks.VisibleInstanceCount > 0 || shapes.Any(shape => shape.Visible);
            }

            view.Position.ShouldBe(place, name);
            isSeen.ShouldBeTrue(name);
            view.Tint.A.ShouldBe(1, name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Everything that flies is shown where it is, leaves sparks, changes color when it is sent back and bursts where it ends.</summary>
    [Test]
    public void EveryProjectileIsShown()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        MultiMesh sparks = Sparks(effects);
        MeshInstance3D[] shapes = Shapes(effects);

        foreach (ProjectileDefinition projectile in content.Projectiles.All)
        {
            string name = projectile.Kind.ToString();
            ProjectileView view = Views.Projectile(projectile.Kind, effects);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            ProjectileState state = new() { Kind = projectile.Kind, Velocity = new Vector3(0, 0, -projectile.Speed) };
            effects._Process(3);

            for (int time = 0; time < 20; time++)
            {
                Vector3 place = new(0, 1, -projectile.Speed * time * frame);
                view.Show(state, place, frame);
                view.Position.ShouldBe(place, name);
                ShouldBeSound(joints, name);
            }

            effects._Process(frame);
            sparks.VisibleInstanceCount.ShouldBeGreaterThan(0, name);
            Color own = view.Tint;
            state.IsReflected = true;

            foreach (Vector3 way in new[] { Vector3.Back, Vector3.Up, Vector3.Down, Vector3.Zero })
            {
                state.Velocity = way * projectile.Speed;
                view.Show(state, view.Position, frame);
                ShouldBeSound(joints, name);
            }

            view.Tint.ShouldNotBe(own, name);
            int before = shapes.Count(shape => shape.Visible);
            view.Burst();
            shapes.Count(shape => shape.Visible).ShouldBe(before + 1, name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>An orb leaps from where its monster fell, settles above the ground and flies to whoever gathers it.</summary>
    [Test]
    public void OrbsSettleAndFlyToWhoeverGathersThem()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        List<Color> tints = [];

        foreach (OrbKind kind in Enum.GetValues<OrbKind>())
        {
            string name = kind.ToString();
            OrbView view = Views.Orb(kind, effects);
            Stage.AddChild(view);
            tints.Add(view.Tint);
            OrbState state = new() { Kind = kind, Origin = new Vector3(1, 1, 1), Position = new Vector3(3, 0, 2), StartTick = 10 };
            view.Show(state, 10, null, frame);
            view.Position.DistanceTo(state.Origin).ShouldBeLessThan(0.001f, name);
            view.Show(state, 10 + (OrbSystem.SettleTicks * 0.5), null, frame);
            view.Position.Y.ShouldBeGreaterThan(1.5f, name);
            view.Show(state, 10 + OrbSystem.SettleTicks + 40, null, frame);
            new Vector2(view.Position.X - 3, view.Position.Z - 2).Length().ShouldBeLessThan(0.001f, name);
            view.Position.Y.ShouldBeInRange(0.3f, 0.5f, name);

            Vector3 chest = new(5, 0.95f, 5);
            state.Collector = 7;
            state.CollectTick = 100;
            view.Show(state, 100 + (OrbSystem.FlightTicks * 0.5), chest, frame);
            float halfway = view.Position.DistanceTo(chest);
            halfway.ShouldBeInRange(0.5f, 4, name);
            view.Show(state, 100 + OrbSystem.FlightTicks, chest, frame);
            view.Position.DistanceTo(chest).ShouldBeLessThan(0.001f, name);

            // Whoever gathers it may be gone from the picture already; the orb then waits where it lies.
            view.Show(state, 100 + OrbSystem.FlightTicks, null, frame);
            view.Position.Y.ShouldBeInRange(0.3f, 0.5f, name);
        }

        tints.Distinct().Count().ShouldBe(tints.Count);
        effects._Process(frame);
        Sparks(effects).VisibleInstanceCount.ShouldBeGreaterThan(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The plaza is as large as the floor of the simulation, and nothing that stands on it is where anybody can walk.</summary>
    [Test]
    public void ThePlazaIsOutOfTheWay()
    {
        ArenaView arena = new(kit);
        Stage.AddChild(arena);
        Atmosphere sky = new(kit);
        Stage.AddChild(sky);
        MeshInstance3D floor = arena.GetChildren().OfType<MeshInstance3D>().First(part => part.Mesh is CylinderMesh);
        CylinderMesh slab = (CylinderMesh)floor.Mesh;
        slab.TopRadius.ShouldBeInRange(Tuning.ArenaRadius, Tuning.ArenaRadius + 2);
        (floor.Position.Y + (slab.Height * 0.5f)).ShouldBe(0, 0.001f);
        int standing = 0;

        foreach (MeshInstance3D part in Below(arena).OfType<MeshInstance3D>())
        {
            for (int surface = 0; surface < part.Mesh.GetSurfaceCount(); surface++)
            {
                foreach (Vector3 corner in part.Mesh.SurfaceGetArrays(surface)[(int)Mesh.ArrayType.Vertex].AsVector3Array())
                {
                    Vector3 place = part.GlobalTransform * corner;

                    if (place.Y is > 0.05f and < 4)
                    {
                        standing++;

                        if (new Vector2(place.X, place.Z).Length() < Tuning.ArenaRadius)
                        {
                            throw new ShouldAssertException($"A part of the plaza stands in the way at {place}.");
                        }
                    }
                }
            }
        }

        standing.ShouldBeGreaterThan(100);
        arena.Pulse();
        arena._Process(0.25f);
        ShaderMaterial stone = floor.MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        stone.GetShaderParameter("pulse").AsSingle().ShouldBe(0.6f, 0.001f);
        arena._Process(2);
        stone.GetShaderParameter("pulse").AsSingle().ShouldBe(0);
        ShouldBeSound(Joints(arena), "the plaza");

        Godot.Environment air = Below(sky).OfType<WorldEnvironment>().Single().Environment;
        air.Sky.SkyMaterial.ShouldBeOfType<ShaderMaterial>().Shader.ShouldBeSameAs(kit.Shader("Sky"));
        Below(sky).OfType<DirectionalLight3D>().Count(sun => sun.ShadowEnabled).ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Poses are blended bone by bone, and a pose for the upper body leaves the legs and the hips alone.</summary>
    [Test]
    public void PosesBlend()
    {
        Quaternion turn = new(Vector3.Up, 1);
        BodyPose bent = new() { Hips = new Vector3(0, 0.5f, 0.2f) };
        Array.Fill(bent.Rotations, turn);
        BodyPose pose = new();
        pose.Hips.ShouldBe(new Vector3(0, 0.9f, 0));
        pose.Rotations.Length.ShouldBe(BodyRig.Count);
        pose.Blend(bent, 0);
        pose.Rotations.ShouldAllBe(rotation => rotation == Quaternion.Identity);
        pose.Blend(bent, 0.5f);
        pose.Rotations.ShouldAllBe(rotation => rotation.IsNormalized() && MathF.Abs(rotation.GetAngle() - 0.5f) < 0.001f);
        pose.Hips.DistanceTo(new Vector3(0, 0.7f, 0.1f)).ShouldBeLessThan(0.0001f);
        pose.Blend(bent, 1);
        pose.Rotations.ShouldAllBe(rotation => rotation == turn);
        pose.Hips.ShouldBe(bent.Hips);

        BodyPose upper = new();
        upper.Overlay(bent, BodyPose.Upper, 0);
        upper.Rotations.ShouldAllBe(rotation => rotation == Quaternion.Identity);
        upper.Overlay(bent, BodyPose.Upper, 2);
        upper.Hips.ShouldBe(new Vector3(0, 0.9f, 0));

        foreach (BodyBone bone in Enum.GetValues<BodyBone>())
        {
            bool isUpper = bone is not (BodyBone.Hips or >= BodyBone.LeftUpperLeg);
            BodyPose.Upper[(int)bone].ShouldBe(isUpper, bone.ToString());
            upper.Rotations[(int)bone].IsEqualApprox(isUpper ? turn : Quaternion.Identity).ShouldBeTrue(bone.ToString());
        }

        upper.Copy(pose);
        upper.Rotations.ShouldBe(pose.Rotations);
        upper.Hips.ShouldBe(pose.Hips);
    }

    /// <summary>Cloth hangs where it rests, trails behind a wearer who runs and does not fly off when a frame takes long.</summary>
    [Test]
    public void ClothTrailsBehind()
    {
        Node3D hinge = new();
        Stage.AddChild(hinge);
        Streamer cloth = new(hinge, 0.2f, 0.1f, 2);

        for (int step = 0; step < 180; step++)
        {
            cloth.Update(0, 0, step * frame, frame);
        }

        hinge.Basis.GetEuler().X.ShouldBe(0.2f, 0.07f);

        for (int step = 0; step < 180; step++)
        {
            cloth.Update(8, 0, step * frame, frame);
        }

        hinge.Basis.GetEuler().X.ShouldBe(1, 0.07f);

        for (int step = 0; step < 40; step++)
        {
            cloth.Update(-30, 20, step, 1.5f);
            hinge.Basis.IsFinite().ShouldBeTrue();
            hinge.Basis.GetEuler().X.ShouldBeInRange(-1, 2.5f);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A whole match is shown as one of its players sees it: both heroes, the monsters, what is cast and shot and the orbs appear, the
    /// player's own hero where it is predicted to be and everyone else close to where the host has them.
    /// </summary>
    [Test]
    public void AMatchIsShown()
    {
        TestGame game = new();
        BotInput ada = new(1) { FightsPlayers = false };
        BotInput bo = new(2) { FightsPlayers = false };
        GameClient own = game.Join("Ada", ada);
        GameClient other = game.Join("Bo", bo);
        bo.World = new ClientSight(other, content);
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        WorldView world = new(Views, content, effects);
        Stage.AddChild(world);
        ada.World = world;
        int gathered = 0;
        world.Gathered += _ => gathered++;
        world.Update(own, frame);
        world.Self.ShouldBeNull();
        world.Targets.ShouldBeEmpty();
        game.RunUntil(() => own.Status == ClientStatus.Playing && other.Status == ClientStatus.Playing && own.Prediction is not null).ShouldBeTrue();
        own.Start();
        other.Start();
        HashSet<Type> seen = [];
        CommandCode[] spells = [CommandCode.Flare, CommandCode.Frost, CommandCode.Volt, CommandCode.Pull, CommandCode.Mirror];
        float farthest = 0;
        float ahead = 0;
        int ticks = 0;

        while (ticks < 9000 && !(gathered > 0 && seen.Contains(typeof(ZoneView)) && seen.Contains(typeof(ProjectileView)) && seen.Contains(typeof(OrbView)) && ticks > 900))
        {
            if (ticks % 120 == 60)
            {
                ada.Wanted = spells[ticks / 120 % spells.Length];
            }

            game.Run(1);
            world.Update(own, frame);
            effects._Process(frame);
            ticks++;

            foreach (Node child in world.GetChildren())
            {
                seen.Add(child.GetType());
            }

            if (world.Player(other.PlayerId) is { } rival && game.Server.World.FindPlayer(other.PlayerId) is { State.IsAlive: true } there)
            {
                farthest = MathF.Max(farthest, rival.Position.DistanceTo(there.State.Position));
            }

            if (game.Server.World.FindPlayer(own.PlayerId) is { State.IsAlive: true } self)
            {
                ahead = MathF.Max(ahead, world.SelfPosition.DistanceTo(self.State.Position));
            }
        }

        gathered.ShouldBeGreaterThan(0);
        seen.ShouldContain(typeof(PlayerView));
        seen.ShouldContain(typeof(ZoneView));
        seen.ShouldContain(typeof(ProjectileView));
        seen.ShouldContain(typeof(OrbView));
        seen.Count(type => type.IsSubclassOf(typeof(EnemyView))).ShouldBeGreaterThan(1);
        world.Self.ShouldNotBeNull();
        world.SelfId.ShouldBe(own.PlayerId);
        world.Match.Round.ShouldBeGreaterThan(0);
        world.Tick.ShouldBeInRange(game.Server.World.Tick - 20, game.Server.World.Tick);
        world.Scores.Select(line => line.Name).ShouldBe(["Ada", "Bo"], ignoreOrder: true);
        world.Scores[0].State.Score.ShouldBeGreaterThanOrEqualTo(world.Scores[1].State.Score);
        world.Player(own.PlayerId).ShouldNotBeNull();
        world.Player(other.PlayerId).ShouldNotBeNull();
        world.Player(9999).ShouldBeNull();
        world.Enemy(9999).ShouldBeNull();
        world.CenterOf(9999).ShouldBeNull();
        world.CenterOf(own.PlayerId).ShouldNotBeNull();
        world.EdgeOf(own.PlayerId).ShouldNotBe(Colors.White);
        world.EdgeOf(9999).ShouldBe(Colors.White);
        world.Targets.ShouldContain(target => target.Id == other.PlayerId && target.IsPlayer && target.Name == "Bo");
        world.Targets.ShouldNotContain(target => target.Id == own.PlayerId);

        foreach (Enemy enemy in game.Server.World.Enemies.Where(enemy => game.Server.World.Tick - enemy.State.ActionStart > 30 && enemy.State.IsTargetable))
        {
            world.Enemy(enemy.Id).ShouldNotBeNull(enemy.Definition.Name).Position.DistanceTo(enemy.State.Position).ShouldBeLessThan(6, enemy.Definition.Name);
        }

        // Others are shown a few ticks in the past and the own hero a few ticks ahead, so neither is exactly where the host has it right now.
        farthest.ShouldBeLessThan(6);
        ahead.ShouldBeLessThan(4);
        ShouldBeSound(Joints(world), "the world");
        watch.Found.ShouldBeEmpty();
    }

    private void Play(PlayerView view, Node3D[] joints, Node3D hips, PlayerState state, int from, int ticks, Func<int, Vector3> place, string name)
    {
        for (int time = 0; time < ticks; time++)
        {
            string moment = $"{name} at {time}";
            view.Show(state, place(time), 0, from + time, 0, "", frame);
            ShouldBeSound(joints, moment);
            hips.Position.Y.ShouldBeInRange(-0.1f, 1.6f, moment);
            new Vector2(hips.Position.X, hips.Position.Z).Length().ShouldBeLessThan(0.8f, moment);
        }
    }

    private EnemyState Doing(EnemyDefinition enemy, EnemyAction action, int start, int span, int attack = 0)
        => new() { Kind = enemy.Kind, Action = action, Attack = attack, ActionStart = start, ActionEnd = start + span, Health = 5, MaxHealth = 10 };

    private IEnumerable<Node> Below(Node node)
    {
        yield return node;

        foreach (Node child in node.GetChildren())
        {
            foreach (Node deeper in Below(child))
            {
                yield return deeper;
            }
        }
    }

    private Node3D[] Joints(Node body)
        => [.. Below(body).OfType<Node3D>()];

    // What a body is made of, without the streaks its blades leave.
    private MeshInstance3D[] Parts(Node body)
        => [.. Below(body).OfType<MeshInstance3D>().Where(part => part is not BladeTrail)];

    private Node3D Bone(PlayerView view, BodyBone bone)
        => Below(view).OfType<Node3D>().First(node => node.Name == bone.ToString());

    private MultiMesh Sparks(EffectLayer effects)
        => effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;

    private MeshInstance3D[] Shapes(EffectLayer effects)
        => [.. effects.GetChildren().OfType<MeshInstance3D>()];

    private void ShouldBeSound(Node3D[] joints, string name)
    {
        foreach (Node3D joint in joints)
        {
            if (!joint.Transform.IsFinite())
            {
                throw new ShouldAssertException($"{name}: {joint.Name} is nowhere.");
            }
        }
    }

    // The box around everything a body is made of, in the space of the stage.
    private Aabb Extent(Node3D body)
    {
        Aabb? whole = null;

        foreach (MeshInstance3D part in Parts(body))
        {
            Aabb box = part.GlobalTransform * part.Mesh.GetAabb();
            whole = whole?.Merge(box) ?? box;
        }

        return whole ?? default;
    }

    private IEnumerable<(Vector3[] Corners, Vector3 Normal)> Triangles(Mesh mesh)
    {
        for (int surface = 0; surface < mesh.GetSurfaceCount(); surface++)
        {
            Godot.Collections.Array arrays = mesh.SurfaceGetArrays(surface);
            Vector3[] corners = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            int[] order = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();

            if (order.Length == 0)
            {
                order = [.. Enumerable.Range(0, corners.Length)];
            }

            for (int index = 0; index + 2 < order.Length; index += 3)
            {
                Vector3[] triangle = [corners[order[index]], corners[order[index + 1]], corners[order[index + 2]]];

                if ((triangle[2] - triangle[0]).Cross(triangle[1] - triangle[0]).Length() > 0.0000001f)
                {
                    yield return (triangle, normals[order[index]] + normals[order[index + 1]] + normals[order[index + 2]]);
                }
            }
        }
    }

    // The share of a mesh's triangles whose corners run clockwise seen from where their normals point.
    private float Winding(Mesh mesh)
    {
        (Vector3[] Corners, Vector3 Normal)[] triangles = [.. Triangles(mesh)];
        return triangles.Length == 0 ? 0.5f : triangles.Count(triangle => (triangle.Corners[2] - triangle.Corners[0]).Cross(triangle.Corners[1] - triangle.Corners[0]).Dot(triangle.Normal) > 0) / (float)triangles.Length;
    }

    // The share of a mesh's triangles whose normals point away from its middle.
    private float Outward(Mesh mesh)
    {
        Vector3 middle = mesh.GetAabb().GetCenter();
        (Vector3[] Corners, Vector3 Normal)[] triangles = [.. Triangles(mesh)];
        return triangles.Length == 0 ? 0 : triangles.Count(triangle => (((triangle.Corners[0] + triangle.Corners[1] + triangle.Corners[2]) / 3) - middle).Dot(triangle.Normal) > -0.0001f) / (float)triangles.Length;
    }
}
