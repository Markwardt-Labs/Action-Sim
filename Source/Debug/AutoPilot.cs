namespace Markwardt.LingeringSky;

/// <summary>Plays scripted scenarios and writes pictures of them, to check the game without hands or a display.</summary>
/// <param name="main">The game.</param>
/// <param name="options">The launch options.</param>
[ExcludeFromCodeCoverage]
internal sealed partial class AutoPilot(Main main, LaunchOptions options) : Node
{
    private readonly List<Action<float>> showing = [];
    private readonly List<GameClient> guests = [];
    private readonly List<BotInput> rivals = [];

    private bool IsOver => main.Game is not { } game || game.World.Match.Phase == MatchPhase.Results;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        foreach (Action<float> show in showing)
        {
            show((float)delta);
        }

        foreach (GameClient guest in guests)
        {
            guest.Update(delta);
            guest.TakeEvents();
        }
    }

    /// <inheritdoc />
    public override async void _Ready()
    {
        DirAccess.MakeDirRecursiveAbsolute(options.Out);

        try
        {
            switch (options.Auto)
            {
                case "gallery":
                    await ShowGallery();
                    break;

                case "portrait":
                    await ShowPortrait();
                    break;

                case "heads":
                    await ShowHeads();
                    break;

                case "sway":
                    await ShowSway();
                    break;

                case "moves":
                    await ShowMoves();
                    break;

                case "tools":
                    await ShowTools();
                    break;

                case "folk":
                    await ShowFolk();
                    break;

                case "monsters":
                    await ShowMonsters();
                    break;

                case "menu":
                    await ShowMenu();
                    break;

                case "pages":
                    await ShowPages();
                    break;

                case "dev":
                    await ShowDevMode();
                    break;

                case "icons":
                    ShowIcons();
                    break;

                case "fitting":
                    await ShowFitting();
                    break;

                case "match":
                    await PlayMatch();
                    break;

                case "story":
                    await PlayStory();
                    break;

                case "dramas":
                    await ShowDramas();
                    break;

                case "choice":
                    await ShowChoice();
                    break;

                case "duel":
                    await PlayDuel();
                    break;

                case "guard":
                    await ShowGuard();
                    break;

                case "magic":
                    await ShowMagic();
                    break;

                case "join":
                    await JoinMatch();
                    break;

                case "pieces":
                    await new PieceShots(main, options, Wait).Run();
                    break;

                case "map":
                    SketchPlaces();
                    break;

                case "places":
                    PlaceShots shots = new(main, options);
                    main.AddChild(shots);
                    await shots.Run();
                    break;

                default:
                    GD.PrintErr($"There is no scenario '{options.Auto}'.");
                    break;
            }
        }
        catch (Exception exception)
        {
            GD.PrintErr(exception.ToString());
        }

        foreach (GameClient guest in guests)
        {
            guest.Dispose();
        }

        // The scenario ends the way a player ends the game, by closing the window.
        GetTree().Root.PropagateNotification((int)NotificationWMCloseRequest);
    }

    // Every icon of the menus, large and as small as they are shown.
    private void ShowIcons()
    {
        IconBook book = new();
        IconId[] icons = [.. Enum.GetValues<IconId>().Where(id => id != IconId.None)];
        int columns = 9;
        Image sheet = Image.CreateEmpty(columns * 176, ((icons.Length + columns - 1) / columns) * 176, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.13f, 0.11f, 0.27f));

        for (int index = 0; index < icons.Length; index++)
        {
            Image icon = book.Paint(icons[index]).Texture.GetImage();
            icon.ClearMipmaps();
            Image small = (Image)icon.Duplicate();
            icon.Resize(128, 128, Image.Interpolation.Trilinear);
            small.Resize(36, 36, Image.Interpolation.Trilinear);
            Vector2I corner = new(index % columns * 176, index / columns * 176);
            sheet.BlendRect(icon, new Rect2I(0, 0, 128, 128), corner + new Vector2I(4, 8));
            sheet.BlendRect(small, new Rect2I(0, 0, 36, 36), corner + new Vector2I(136, 100));
        }

        sheet.SavePng($"{options.Out}/icons.png");
    }

    // Every place from straight above, as whoever walks there meets it.
    private void SketchPlaces()
    {
        PlaceBook places = new();
        MapSketch sketch = new();

        foreach (SceneId scene in places.All)
        {
            Ground ground = places.Ground(scene);
            sketch.Draw(ground, ground.Bounds, 1300 / ground.Bounds.Size.X).SavePng($"{options.Out}/map_{scene}.png");
        }
    }

    // Heroes of many looks in the middle of a few actions and in every form, and then the wardrobe itself: every outfit, every way to wear the hair and every face, seen from close by.
    private async Task ShowGallery()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(main.Views.Dusk());
        stage.AddChild(new ArenaView(main.Kit, main.Content.Arenas.All[0]));
        Camera3D camera = new() { Fov = 42, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 1.9f, 8.2f), new Vector3(0, 1.0f, 0), Vector3.Up);
        Node3D actors = new();
        stage.AddChild(actors);
        (PlayerAction Action, int Param, float Tick, FormId Form, bool Grounded)[] poses =
        [
            (PlayerAction.Idle, 0, 0, FormId.Base, true),
            (PlayerAction.Move, (int)MoveId.Slash1, 14, FormId.Base, true),
            (PlayerAction.Flinch, 0, 6, FormId.Base, true),
            (PlayerAction.Move, (int)MoveId.BreakFinish, 28, FormId.Base, true),
            (PlayerAction.Guard, 0, 10, FormId.Ember, true),
            (PlayerAction.Cast, (int)SpellId.Frost, 10, FormId.Tide, true),
            (PlayerAction.Idle, 0, 0, FormId.Ember, false)
        ];
        IWardrobe wardrobe = main.Wardrobe;
        Random random = new(options.Seed ?? 5);
        Appearance[] looks = [wardrobe.Starter, .. Enumerable.Range(1, poses.Length - 1).Select(_ => wardrobe.Shuffle(random))];

        for (int index = 0; index < poses.Length; index++)
        {
            (PlayerAction action, int param, float tick, FormId form, bool grounded) = poses[index];
            PlayerView view = main.Views.Player(true);
            actors.AddChild(view);
            PlayerState state = new() { Action = action, Param = param, ActionStart = 0, Form = form, Grounded = grounded };
            Vector3 place = new((index - ((poses.Length - 1) * 0.5f)) * 1.55f, grounded ? 0 : 0.8f, 0);
            Appearance look = looks[index];
            showing.Add(delta => view.Show(state, place, 0.35f, tick, look, wardrobe.Outfit(look).Name, delta));
        }

        await Wait(0.8);
        await Shoot("gallery_front");
        camera.LookAtFromPosition(new Vector3(-5.5f, 2.4f, -6.5f), new Vector3(0, 1.0f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_back");
        camera.Fov = 60;
        camera.LookAtFromPosition(new Vector3(0, 5.5f, 24), new Vector3(0, 2.5f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_wide");
        camera.Fov = 30;
        camera.LookAtFromPosition(new Vector3(-1.2f, 1.6f, 3.4f), new Vector3(-2.3f, 1.25f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_close");
        actors.Visible = false;
        showing.Clear();
        Appearance plain = wardrobe.Starter;
        await ShowRow(stage, camera, "gallery_bodies", [plain, wardrobe.Pick(plain, LookPart.Body, 1)], true);

        for (int first = 0; first < wardrobe.Outfits.Count; first += 6)
        {
            foreach ((string name, int body) in new[] { ("", 0), ("_other", 1) })
            {
                await ShowRow(stage, camera, $"gallery_outfits{first / 6}{name}", [.. Enumerable.Range(first, Math.Min(6, wardrobe.Outfits.Count - first)).Select(outfit => wardrobe.Pick(wardrobe.Pick(plain, LookPart.Outfit, outfit), LookPart.Body, outfit + body))], false);
            }
        }

        for (int first = 0; first < wardrobe.Hairs.Count; first += 6)
        {
            await ShowRow(stage, camera, $"gallery_hair{first / 6}", [.. Enumerable.Range(first, Math.Min(6, wardrobe.Hairs.Count - first)).Select(hair => wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(plain, LookPart.Hair, hair), LookPart.Body, hair), LookPart.HairColor, hair * 3))], true);
        }

        for (int first = 0; first < wardrobe.Faces.Count; first += 4)
        {
            await ShowRow(stage, camera, $"gallery_faces{first / 4}", [.. Enumerable.Range(first, Math.Min(4, wardrobe.Faces.Count - first)).Select(face => wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(plain, LookPart.Face, face), LookPart.Body, face), LookPart.Eyes, face), LookPart.Skin, face))], true);
        }
    }

    // One look worn by a man and a woman, first with the arms out the way bodies are built and then at ease, turned step by step, and their heads from close by.
    private async Task ShowPortrait()
    {
        (Node3D stage, Camera3D camera) = Backdrop();
        Appearance man = main.Wardrobe.Pick(options.Look ?? main.Wardrobe.Starter, LookPart.Body, 0);
        Appearance[] looks = [man, main.Wardrobe.Pick(man, LookPart.Body, 1)];
        float[] turns = [0, 0.6f, MathF.PI * 0.5f, MathF.PI];
        ClipLibrary clips = new();
        HeroLook heroes = new(new CharacterForge(clips, main.Wardrobe), main.Kit);
        BodyPose rest = new() { Hips = clips.Rig.Rests[0].Origin };

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            rest.Rotations[bone] = clips.Rig.Rests[bone].Basis.GetRotationQuaternion();
        }

        foreach (Appearance look in looks)
        {
            string name = look[LookPart.Body] == 0 ? "man" : "woman";
            Node3D row = new();
            stage.AddChild(row);

            for (int index = 0; index < turns.Length; index++)
            {
                Puppet puppet = new(clips.Rig, main.Kit);
                row.AddChild(puppet);
                heroes.Dress(puppet, look, FormId.Base);
                puppet.Apply(rest);
                puppet.Position = new Vector3((index - 1.5f) * 1.45f, 0, 0);
                puppet.Rotation = new Vector3(0, turns[index], 0);
            }

            camera.Size = 1.9f;
            camera.LookAtFromPosition(new Vector3(-0.72f, 0.86f, 20), new Vector3(-0.72f, 0.86f, 0), Vector3.Up);
            await Wait(0.4);
            await Shoot($"portrait_{name}_built");
            camera.LookAtFromPosition(new Vector3(1.6f, 0.86f, 20), new Vector3(1.6f, 0.86f, 0), Vector3.Up);
            await Wait(0.2);
            await Shoot($"portrait_{name}_built_side");
            camera.Size = 0.34f;

            for (int index = 0; index < 3; index++)
            {
                Puppet puppet = row.GetChild<Puppet>(index);
                Vector3 face = puppet.Position + (Vector3.Up * puppet.Scale.Y * (puppet.Joint(BodyBone.Head).Y + 0.075f));
                camera.LookAtFromPosition(face + (Vector3.Back * 20), face, Vector3.Up);
                await Wait(0.2);
                await Shoot($"portrait_{name}_face{index}");
            }

            Puppet armed = row.GetChild<Puppet>(2);
            Vector3 blade = armed.Transform * (armed.Joint(BodyBone.RightHand) + new Vector3(0, 0, 0.45f));
            camera.Size = 0.78f;
            camera.LookAtFromPosition(blade + (Vector3.Back * 20), blade, Vector3.Up);
            await Wait(0.2);
            await Shoot($"portrait_{name}_blade");
            stage.RemoveChild(row);
            row.QueueFree();
            Node3D line = new();
            stage.AddChild(line);
            PlayerState state = new() { Grounded = true };

            for (int index = 0; index < turns.Length; index++)
            {
                PlayerView view = main.Views.Player(true);
                line.AddChild(view);
                Vector3 place = new((index - 1.5f) * 0.8f, 0, 0);
                float turn = turns[index];
                view.Show(state, place, turn, 0, look, "", 4);
                showing.Add(delta => view.Show(state, place, turn, 0, look, "", delta));
            }

            camera.Size = 1.9f;
            camera.LookAtFromPosition(new Vector3(0, 0.86f, 20), new Vector3(0, 0.86f, 0), Vector3.Up);
            await Wait(0.4);
            await Shoot($"portrait_{name}");
            camera.Size = 0.62f;

            for (int index = 0; index < turns.Length; index++)
            {
                camera.LookAtFromPosition(new Vector3((index - 1.5f) * 0.8f, 1.42f, 20), new Vector3((index - 1.5f) * 0.8f, 1.42f, 0), Vector3.Up);
                await Wait(0.2);
                await Shoot($"portrait_{name}_head{index}");
            }

            showing.Clear();
            stage.RemoveChild(line);
            line.QueueFree();
        }
    }

    // Every way to wear the hair from close by, on the body it is made for: once around it, and then from above and from below.
    private async Task ShowHeads()
    {
        (Node3D stage, Camera3D camera) = Backdrop();
        IWardrobe wardrobe = main.Wardrobe;
        float gap = 0.44f;
        camera.Size = 0.5f;

        for (int hair = 0; hair < wardrobe.Hairs.Count; hair++)
        {
            string name = $"heads_{wardrobe.Hairs[hair].Name}";

            if (Skips(name))
            {
                continue;
            }

            Node3D row = new();
            stage.AddChild(row);
            Appearance look = wardrobe.Pick((options.Look ?? wardrobe.Starter).With(LookPart.Body, (int)wardrobe.Hairs[hair].Fashion), LookPart.Hair, hair);
            PlayerState state = new() { Grounded = true };
            float[] turns = [0, 0.7f, MathF.PI * 0.5f, MathF.PI * 0.75f, MathF.PI];
            PlayerView[] views = [.. turns.Select(_ => main.Views.Player(true))];

            for (int index = 0; index < turns.Length; index++)
            {
                PlayerView view = views[index];
                Vector3 place = new((index - 2) * gap, 0, 0);
                float turn = turns[index];
                row.AddChild(view);
                view.Show(state, place, turn, 0, look, "", 4);
                showing.Add(delta => view.Show(state, place, turn, 0, look, "", delta));
            }

            Vector3 middle = new(0, look[LookPart.Body] == 0 ? 1.52f : 1.48f, 0);

            foreach ((string side, float above) in new[] { ("", 0), ("_above", 11), ("_below", -7) })
            {
                camera.LookAtFromPosition(middle + new Vector3(0, above, 20), middle, Vector3.Up);
                await Wait(0.3);
                await Shoot($"{name}{side}");
            }

            showing.Clear();
            stage.RemoveChild(row);
            row.QueueFree();
        }
    }

    // A row of heroes standing at ease, seen from the front and from behind, or from close by for their heads.
    private async Task ShowRow(Node3D stage, Camera3D camera, string name, Appearance[] looks, bool isClose)
    {
        if (Skips(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        float gap = isClose ? 0.6f : 0.86f;
        PlayerState state = new() { Grounded = true };

        for (int index = 0; index < looks.Length; index++)
        {
            PlayerView view = main.Views.Player(true);
            row.AddChild(view);
            Appearance look = looks[index];
            Vector3 place = new((index - ((looks.Length - 1) * 0.5f)) * gap, 0, 0);
            view.Show(state, place, 0, 0, look, "", 4);
            showing.Add(delta => view.Show(state, place, 0, 0, look, "", delta));
        }

        float wide = MathF.Max(looks.Length * gap, 1.6f);
        camera.Fov = 30;

        if (isClose)
        {
            camera.LookAtFromPosition(new Vector3(wide * 0.1f, 1.5f, 0.3f + (wide * 0.82f)), new Vector3(0, 1.4f, 0), Vector3.Up);
            await Wait(0.5);
            await Shoot($"{name}_heads");
            camera.LookAtFromPosition(new Vector3(wide * 0.4f, 1.55f, -(0.3f + (wide * 0.78f))), new Vector3(0, 1.4f, 0), Vector3.Up);
            await Wait(0.3);
            await Shoot($"{name}_heads_back");
        }

        camera.LookAtFromPosition(new Vector3(wide * 0.1f, 1.15f, 1.2f + (wide * 0.9f)), new Vector3(0, 0.8f, 0), Vector3.Up);
        await Wait(0.5);
        await Shoot(name);
        camera.LookAtFromPosition(new Vector3(-wide * 0.4f, 1.4f, -(1.2f + (wide * 0.85f))), new Vector3(0, 0.8f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot($"{name}_back");
        showing.Clear();
        stage.RemoveChild(row);
        row.QueueFree();
    }

    // Moments of one movement side by side, like the frames of a film: from the side above and from the front below. First running, jumping and every other action, then every move, and at last the hilt from close by.
    private async Task ShowMoves()
    {
        (Node3D stage, Camera3D camera) = Backdrop();
        Appearance man = options.Look ?? main.Wardrobe.Starter;
        Appearance woman = main.Wardrobe.Pick(man, LookPart.Body, 1);

        foreach ((string name, FormId form, float pace, bool isWoman) in new[] { ("run", FormId.Base, 7.2f, false), ("run_woman", FormId.Base, 7.2f, true), ("jog", FormId.Base, 3.4f, false), ("run_ember", FormId.Ember, 8.6f, false), ("sprint", FormId.Base, Tuning.RunSpeed * Tuning.SprintPace, false), ("sprint_woman", FormId.Base, Tuning.RunSpeed * Tuning.SprintPace, true) })
        {
            Appearance look = isWoman ? woman : man;

            await ShowStrip(stage, $"moves_{name}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * pace * SimTime.Delta;
                int steps = 60 + (int)(share * 5 / (pace * SimTime.Delta));

                for (int index = steps; index >= 0; index--)
                {
                    view.Show(new PlayerState { Form = form }, place - (step * index), yaw, steps - index, look, "", SimTime.Delta);
                }
            });
        }

        await ShowStrip(stage, "moves_jump", () => main.Views.Player(true), (view, place, yaw, share) =>
        {
            for (int tick = -12; tick <= (int)(share * 54); tick++)
            {
                float time = Math.Max(tick, 0) * SimTime.Delta;
                float height = MathF.Max((Tuning.JumpSpeed * time) - (Tuning.Gravity * time * time * 0.5f), 0) * 0.5f;
                view.Show(new PlayerState { Grounded = height <= 0, JumpTick = 0 }, place + new Vector3(0, height, 0), yaw, tick, man, "", SimTime.Delta);
            }
        });

        (string Name, PlayerAction Action, FormId Form, int Start, int Ticks, bool IsGrounded)[] deeds =
        [
            ("stand", PlayerAction.Idle, FormId.Base, 0, 240, true),
            ("stand_ember", PlayerAction.Idle, FormId.Ember, 0, 240, true),
            ("guard", PlayerAction.Guard, FormId.Base, 0, 120, true),
            ("guard_ember", PlayerAction.Guard, FormId.Ember, 0, 120, true),
            ("item", PlayerAction.Item, FormId.Base, 0, Tuning.ItemTicks, true),
            ("item_ember", PlayerAction.Item, FormId.Ember, 0, Tuning.ItemTicks, true),
            ("cast", PlayerAction.Cast, FormId.Base, 0, 30, false),
            ("cast_ember", PlayerAction.Cast, FormId.Ember, 0, 30, true),
            ("struck", PlayerAction.Flinch, FormId.Base, 0, 24, true),
            ("struck_ember", PlayerAction.Flinch, FormId.Ember, -1, 24, true),
            ("recoil", PlayerAction.Flinch, FormId.Base, 0, 22, false),
            ("roll", PlayerAction.Dodge, FormId.Base, 0, Tuning.DodgeTicks, true),
            ("roll_ember", PlayerAction.Dodge, FormId.Ember, 0, Tuning.DodgeTicks, true),
            ("tumble", PlayerAction.Tumble, FormId.Ember, 0, 30, false),
            ("down", PlayerAction.Down, FormId.Ember, 0, Tuning.DownTicks, true),
            ("fallen", PlayerAction.Fallen, FormId.Ember, 0, 70, true)
        ];

        // A guard as a fight has it: raised, held, struck three times, and at last let go or broken.
        foreach ((string name, bool breaks) in new[] { ("guard_held", false), ("guard_broken", true) })
        {
            await ShowStrip(stage, $"moves_{name}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                int last = breaks ? 46 + (int)(share * (Tuning.GuardBreakStun + 6)) : (int)(share * 90);

                for (int tick = -12; tick <= last; tick++)
                {
                    if (tick is 20 or 34)
                    {
                        view.Jolt();
                    }

                    view.Show(tick < 0 ? new PlayerState() : breaks && tick >= 50 ? new PlayerState { Action = PlayerAction.Flinch, Param = 1, ActionStart = 50 } : new PlayerState { Action = PlayerAction.Guard, Param = tick >= 80 ? (int)GuardStance.Lowered : 0 }, place, yaw, tick, man, "", SimTime.Delta);
                }
            });
        }

        foreach ((string name, PlayerAction action, FormId form, int start, int ticks, bool isGrounded) in deeds)
        {
            await ShowStrip(stage, $"moves_{name}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                for (int tick = -12; tick <= (int)(share * ticks); tick++)
                {
                    PlayerState state = new() { Form = form, Action = tick < 0 ? PlayerAction.Idle : action, ActionStart = start, ActionEnd = ticks, JumpTick = -20, Grounded = isGrounded };
                    view.Show(state, place + new Vector3(0, isGrounded ? 0 : 0.5f, 0), yaw, tick, man, "", SimTime.Delta);
                }
            });
        }

        await ShowStrip(stage, "moves_fallen_aloft", () => main.Views.Player(true), (view, place, yaw, share) =>
        {
            for (int tick = -12; tick <= (int)(share * 42); tick++)
            {
                float time = Math.Max(tick, 0) * SimTime.Delta;
                float height = MathF.Max(1.2f - (Tuning.Gravity * time * time * 0.5f), 0);
                view.Show(new PlayerState { Action = tick < 0 ? PlayerAction.Idle : PlayerAction.Fallen, JumpTick = -20, Grounded = height <= 0 }, place + new Vector3(0, height, 0), yaw, tick, man, "", SimTime.Delta);
            }
        });

        foreach (MoveDefinition move in main.Content.Moves.All)
        {
            FormId form = move.Id is (>= MoveId.Twin1 and <= MoveId.MeteorFinish) ? FormId.Ember : move.Id is (>= MoveId.Shot1 and <= MoveId.TideFinish) ? FormId.Tide : FormId.Base;
            float height = move.IsAerial ? 0.7f : 0;

            await ShowStrip(stage, $"moves_{(int)move.Id:00}_{move.Id.ToString().ToLowerInvariant()}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                int last = (int)MathF.Round(share * move.Cancel);
                Vector3 step = move.IsMobile ? Heading.Forward(yaw) * Tuning.RunSpeed * SimTime.Delta : Vector3.Zero;

                for (int tick = -12; tick <= last; tick++)
                {
                    float hop = move.IsAerial && tick > 0 ? move.Hop * (tick - ((float)tick * tick / move.Cancel)) * SimTime.Delta : 0;
                    PlayerState state = tick < 0 ? new() { Form = form, JumpTick = -20, Grounded = !move.IsAerial } : new() { Form = form, Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = 0, ActionEnd = move.Duration, JumpTick = -20, Grounded = !move.IsAerial };
                    view.Show(state, place + new Vector3(0, height + hop, 0) - (step * (last - tick)), yaw, tick, man, "", SimTime.Delta);
                }
            });
        }

        PlayerView holder = main.Views.Player(true);
        stage.AddChild(holder);
        showing.Add(delta => holder.Show(new PlayerState(), Vector3.Zero, 0, 0, man, "", delta));
        camera.Projection = Camera3D.ProjectionType.Perspective;
        camera.Fov = 24;
        await Wait(0.4);
        Transform3D blade = holder.Blade;
        Vector3 hilt = blade * new Vector3(0, 0.12f, 0);

        // The body, which is the only part that bends, stands between the camera and the hilt from some sides.
        foreach (MeshInstance3D body in holder.FindChildren("*", nameof(MeshInstance3D), true, false).OfType<MeshInstance3D>().Where(part => part.Skin is not null))
        {
            body.Visible = false;
        }

        foreach ((string side, Vector3 from) in new[] { ("front", new Vector3(0, 0.1f, 1)), ("back", new Vector3(0, 0.1f, -1)), ("above", new Vector3(0.3f, 1, 0.5f)), ("below", new Vector3(0.3f, -1, 0.5f)), ("left", new Vector3(1, 0.2f, 0.3f)), ("right", new Vector3(-1, 0.2f, 0.3f)) })
        {
            Vector3 way = (blade.Basis * from).Normalized();
            camera.LookAtFromPosition(hilt + (way * 1.5f), hilt, MathF.Abs(way.Y) > 0.9f ? Vector3.Forward : Vector3.Up);
            await Wait(0.2);
            await Shoot($"moves_hilt_{side}");
        }
    }

    // What hangs loose on every outfit, with a different hair for each: at a run, as it comes to a stop, in a jump, in a quick turn on the spot and on the ground.
    private async Task ShowSway()
    {
        (Node3D stage, _) = Backdrop();
        IWardrobe wardrobe = main.Wardrobe;

        for (int outfit = 0; outfit < wardrobe.Outfits.Count; outfit++)
        {
            string name = $"sway_{wardrobe.Outfits[outfit].Name}";
            int body = (int)wardrobe.Outfits[outfit].Fashion;
            int[] hairs = [.. Enumerable.Range(0, wardrobe.Hairs.Count).Where(hair => (int)wardrobe.Hairs[hair].Fashion == body)];
            Appearance look = options.Look ?? wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Body, body), LookPart.Outfit, outfit), LookPart.Hair, hairs[outfit % hairs.Length]);

            await ShowStrip(stage, $"{name}_run", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * Tuning.RunSpeed * SimTime.Delta;
                int steps = 60 + (int)(share * 40);

                for (int index = steps; index >= 0; index--)
                {
                    view.Show(new PlayerState(), place - (step * index), yaw, steps - index, look, "", SimTime.Delta);
                }
            });
            await ShowStrip(stage, $"{name}_stop", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * Tuning.RunSpeed * SimTime.Delta;

                for (int tick = -60; tick <= (int)(share * 50); tick++)
                {
                    view.Show(new PlayerState(), place + (step * Math.Min(tick, 0)), yaw, tick + 60, look, "", SimTime.Delta);
                }
            });
            await ShowStrip(stage, $"{name}_jump", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                for (int tick = -20; tick <= (int)(share * 60); tick++)
                {
                    float time = Math.Max(tick, 0) * SimTime.Delta;
                    float height = MathF.Max((Tuning.JumpSpeed * time) - (Tuning.Gravity * time * time * 0.5f), 0) * 0.5f;
                    view.Show(new PlayerState { Grounded = height <= 0, JumpTick = 0 }, place + new Vector3(0, height, 0), yaw, tick, look, "", SimTime.Delta);
                }
            });
            await ShowStrip(stage, $"{name}_spin", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                for (int tick = -20; tick <= (int)(share * 60); tick++)
                {
                    view.Show(new PlayerState(), place, yaw + (MathF.Tau * Math.Clamp(tick / 30f, 0, 1)), tick, look, "", SimTime.Delta);
                }
            });
            await ShowStrip(stage, $"{name}_fall", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                for (int tick = -20; tick <= (int)(share * Tuning.DownTicks); tick++)
                {
                    view.Show(new PlayerState { Action = tick < 0 ? PlayerAction.Idle : PlayerAction.Down, ActionEnd = Tuning.DownTicks }, place, yaw, tick, look, "", SimTime.Delta);
                }
            });
        }
    }

    // The tools from close by, and then each of them in the hands of a hero: standing, running, holding off a blow, stepping aside, building up a swing and in every move, as strips of film.
    private async Task ShowTools()
    {
        (Node3D stage, Camera3D camera) = Backdrop();
        Appearance man = options.Look ?? main.Wardrobe.Pick(main.Wardrobe.Starter, LookPart.Outfit, 8);
        Appearance woman = main.Wardrobe.Pick(man, LookPart.Body, 1);
        await ShowModels(stage, camera);

        foreach (WeaponId weapon in new[] { WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            string name = $"tools_{weapon.ToString().ToLowerInvariant()}";
            float gap = weapon == WeaponId.Pole ? 2.1f : 1.5f;
            WeaponDefinition tool = main.Content.Weapons[weapon];
            camera.Size = 6.2f * gap / 1.5f;
            camera.LookAtFromPosition(new Vector3(0, 1.83f * gap, 20), new Vector3(0, 1.83f * gap, 0), Vector3.Up);

            foreach ((string side, float pace, Appearance look, float near) in new[] { ("run", 7.2f, man, 0.35f), ("run_behind", 7.2f, man, MathF.PI - 0.45f), ("jog_woman", 3.4f, woman, 0.35f) })
            {
                await ShowStrip(stage, $"{name}_{side}", () => main.Views.Player(true), (view, place, yaw, share) =>
                {
                    Vector3 step = Heading.Forward(yaw) * pace * SimTime.Delta;
                    int steps = 60 + (int)(share * 5 / (pace * SimTime.Delta));

                    for (int index = steps; index >= 0; index--)
                    {
                        view.Show(new PlayerState { Weapon = weapon }, place - (step * index), yaw, steps - index, look, "", SimTime.Delta);
                    }
                }, gap, near);
            }

            (string Name, PlayerAction Action, int Ticks, bool IsGrounded, float Aim, int Param)[] deeds =
            [
                ("stand", PlayerAction.Idle, 240, true, 0, 0),
                ("guard", PlayerAction.Guard, 120, true, 0, 0),
                ("step_ahead", PlayerAction.Dodge, tool.StepTicks, true, 0, 2),
                ("step_left", PlayerAction.Dodge, tool.StepTicks, true, MathF.PI * 0.5f, 18),
                ("step_right", PlayerAction.Dodge, tool.StepTicks, true, MathF.PI * -0.5f, 50),
                ("step_back", PlayerAction.Dodge, tool.StepTicks, true, MathF.PI, 34),
                ("roll", PlayerAction.Dodge, Tuning.DodgeTicks, true, 0, 1),
                ("struck", PlayerAction.Flinch, 24, true, 0, 0),
                ("fallen", PlayerAction.Fallen, 60, true, 0, 0),
                ("down", PlayerAction.Down, Tuning.DownTicks, true, 0, 0),
                ("tumble", PlayerAction.Tumble, 30, false, 0, 0),
                ("air", PlayerAction.Idle, 30, false, 0, 0),
                ("eat", PlayerAction.Item, Tuning.ItemTicks, true, 0, 0),
                ("talk", PlayerAction.Talk, 60, true, 0, 0),
                .. weapon == WeaponId.Mallet ? new[] { ("charge", PlayerAction.Charge, tool.ChargeTicks + 20, true, 0f, 0) } : []
            ];

            foreach ((string deed, PlayerAction action, int ticks, bool isGrounded, float aim, int param) in deeds)
            {
                await ShowStrip(stage, $"{name}_{deed}", () => main.Views.Player(true), (view, place, yaw, share) =>
                {
                    int last = (int)(share * ticks);
                    Vector3 step = action == PlayerAction.Dodge ? Heading.Forward(yaw + aim) * 0.02f : Vector3.Zero;

                    for (int tick = -12; tick <= last; tick++)
                    {
                        PlayerState state = new() { Weapon = weapon, Action = tick < 0 ? PlayerAction.Idle : action, Param = param, ActionEnd = ticks, JumpTick = -20, Grounded = isGrounded };
                        view.Show(state, place + new Vector3(0, isGrounded ? 0 : 0.5f, 0) - (tick < 0 ? step * last : step * (last - tick)), yaw, tick, man, "", SimTime.Delta);
                    }
                }, gap);
            }

            foreach (MoveDefinition move in main.Content.Moves.All.Where(move => Enum.GetName(move.Id) is { } id && (id.StartsWith(weapon.ToString(), StringComparison.Ordinal) || move.Id is MoveId.Riposte or MoveId.SpringUp)))
            {
                float height = move.IsAerial ? 0.7f : 0;

                await ShowStrip(stage, $"{name}_{move.Id.ToString().ToLowerInvariant()}", () => main.Views.Player(true), (view, place, yaw, share) =>
                {
                    int last = (int)MathF.Round(share * (move.Duration + move.Cancel) / 2);

                    for (int tick = -12; tick <= last; tick++)
                    {
                        float hop = move.IsAerial && tick > 0 ? move.Hop * (tick - ((float)tick * tick / move.Cancel)) * SimTime.Delta : 0;
                        PlayerState state = tick < 0 ? new() { Weapon = weapon, JumpTick = -20, Grounded = !move.IsAerial } : new() { Weapon = weapon, Action = PlayerAction.Move, Param = (int)move.Id, ActionEnd = move.Duration, JumpTick = -20, Grounded = !move.IsAerial };
                        view.Show(state, place + new Vector3(0, height + hop, 0), yaw, tick, man, "", SimTime.Delta);
                    }
                }, gap);
            }

            await ShowCombo(stage, name, tool, man, gap);
        }

        camera.Size = 6.2f;
        camera.LookAtFromPosition(new Vector3(0, 2.75f, 20), new Vector3(0, 2.75f, 0), Vector3.Up);

        foreach ((string name, PropKind carry, int riding, WeaponId weapon, float pace) in new[] { ("bare_stand", PropKind.None, 0, WeaponId.Bare, 0f), ("bare_run", PropKind.None, 0, WeaponId.Bare, 7.2f), ("carry_stand", PropKind.Basket, 0, WeaponId.Knife, 0), ("carry_run", PropKind.Basket, 0, WeaponId.Knife, 4.5f), ("punt", PropKind.None, 1, WeaponId.Knife, 2) })
        {
            await ShowStrip(stage, $"tools_{name}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * pace * SimTime.Delta;
                int steps = 60 + (int)(share * (riding != 0 ? 138 : pace > 0 ? 5 / (pace * SimTime.Delta) : 200));

                for (int index = steps; index >= 0; index--)
                {
                    view.Show(new PlayerState { Weapon = weapon, Carry = carry, Riding = riding }, place - (step * index), yaw, steps - index, man, "", SimTime.Delta);
                }

                if (carry != PropKind.None)
                {
                    view.Hands.AddChild(main.Views.Carried(carry));
                }
            });
        }
    }

    // A whole combo as it is fought, with every blow cut short by the next, on as many strips as it takes to see it in steps of a few ticks.
    private async Task ShowCombo(Node3D stage, string name, WeaponDefinition tool, Appearance look, float gap)
    {
        MoveDefinition[] moves = [.. tool.Style!.GroundChain.Append(tool.Style.GroundFinisher).Select(id => main.Content.Moves[id])];
        int[] starts = [.. moves.Select((_, index) => moves.Take(index).Sum(move => move.Cancel))];
        int end = starts[^1] + moves[^1].Duration;
        int span = 32;

        for (int part = 0; part * span < end; part++)
        {
            int first = part * span;

            await ShowStrip(stage, $"{name}_combo_{part + 1}", () => main.Views.Player(true), (view, place, yaw, share) =>
            {
                int last = first + (int)MathF.Round(share * span * 6 / 7);

                for (int tick = -12; tick <= last; tick++)
                {
                    int index = Math.Max(Array.FindLastIndex(starts, start => start <= tick), 0);
                    PlayerState state = tick < 0 || tick >= end ? new() { Weapon = tool.Id, JumpTick = -20 } : new() { Weapon = tool.Id, Action = PlayerAction.Move, Param = (int)moves[index].Id, ActionStart = starts[index], ActionEnd = starts[index] + moves[index].Duration, JumpTick = -20 };
                    view.Show(state, place, yaw, tick, look, "", SimTime.Delta);
                }
            }, gap);
        }
    }

    // Single models without anybody to hold them, turned a little and seen from their flat side.
    private async Task ShowModels(Node3D stage, Camera3D camera)
    {
        if (Skips("tools_models"))
        {
            return;
        }

        Toolsmith tools = new();
        Node3D table = new();
        stage.AddChild(table);
        (string Name, Action<Sculpt> Build, float Low, float High)[] models =
        [
            ("ReedKnife", tools.Knife, -0.12f, tools.KnifeLength),
            ("PuntPole", tools.Pole, -tools.PoleFoot, tools.PoleLength),
            ("BoatMallet", tools.Mallet, -tools.MalletFoot, tools.MalletLength),
            ("LongBlade", tools.LongBlade, -0.22f, tools.LongBladeLength),
            ("ShortBlade", tools.ShortBlade, -0.1f, tools.ShortBladeLength),
            ("Hook", tools.Hook, -tools.HookFoot, tools.HookLength)
        ];

        for (int index = 0; index < models.Length; index++)
        {
            PaintedModel model = main.Kit.Painted(models[index].Name, models[index].Build, 1024);
            float scale = 1.7f / (models[index].High - models[index].Low);

            foreach ((float turn, float x) in new[] { (1.2f, 0f), (0.2f, 0.28f) })
            {
                table.AddChild(new MeshInstance3D { Mesh = model.Part(0), MaterialOverride = model.Material, Position = new Vector3((index * 0.56f) - 1.52f + x, 0.1f - (models[index].Low * scale), 0), Rotation = new Vector3(0, turn, 0), Scale = Vector3.One * scale });
            }
        }

        camera.Size = 1.95f;
        camera.LookAtFromPosition(new Vector3(0, 0.95f, 20), new Vector3(0, 0.95f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("tools_models");
        camera.Size = 0.6f;

        foreach ((string part, Vector3 spot) in new[] { ("knife", new Vector3(-1.4f, 0.7f, 0)), ("fork", new Vector3(-0.8f, 1.6f, 0)), ("mallet", new Vector3(-0.25f, 1.6f, 0)), ("blades", new Vector3(0.75f, 0.6f, 0)), ("hook", new Vector3(1.4f, 1.6f, 0)) })
        {
            camera.LookAtFromPosition(spot + (Vector3.Back * 20), spot, Vector3.Up);
            await Wait(0.2);
            await Shoot($"tools_models_{part}");
        }

        stage.RemoveChild(table);
        table.QueueFree();
    }

    // Everybody in the story standing side by side, the things they use from close by, and then everything they can be busy with as strips of film.
    private async Task ShowFolk()
    {
        (Node3D stage, Camera3D camera) = Backdrop();
        Townsfolk[] everybody = Enum.GetValues<Townsfolk>();

        for (int first = 0; first < everybody.Length; first += 8)
        {
            await ShowPeople(stage, camera, $"folk_people{first / 8}", everybody[first..Math.Min(first + 8, everybody.Length)]);
        }

        await ShowThings(stage, camera);
        camera.Projection = Camera3D.ProjectionType.Orthogonal;
        camera.Size = 6.2f;
        camera.LookAtFromPosition(new Vector3(0, 2.75f, 20), new Vector3(0, 2.75f, 0), Vector3.Up);

        foreach (FolkGesture gesture in Enum.GetValues<FolkGesture>())
        {
            Townsfolk who = gesture switch
            {
                FolkGesture.Sweep or FolkGesture.Oil or FolkGesture.Whistle => Townsfolk.Orrin,
                FolkGesture.Tar or FolkGesture.Pole or FolkGesture.Climb => Townsfolk.Maud,
                FolkGesture.Carry or FolkGesture.Work => Townsfolk.Dot,
                FolkGesture.Sit => Townsfolk.Wystan,
                FolkGesture.SitTalk => Townsfolk.Ida,
                FolkGesture.Mend or FolkGesture.Hold or FolkGesture.LookUp or FolkGesture.Wave => Townsfolk.Posy,
                FolkGesture.Garden => Townsfolk.Jory,
                FolkGesture.Lantern => Townsfolk.Hale,
                FolkGesture.Fiddle => Townsfolk.Tace,
                FolkGesture.Fold => Townsfolk.Chandler,
                FolkGesture.Lean => Townsfolk.Osk,
                FolkGesture.Talk => Townsfolk.Merrin,
                _ => Townsfolk.Nell
            };
            await ShowGesture($"folk_{gesture.ToString().ToLowerInvariant()}", new FolkState { Who = who, Gesture = gesture }, 0, share => share, 150, gesture is FolkGesture.Talk or FolkGesture.SitTalk);
        }

        foreach ((string name, Townsfolk who, FolkGesture gesture, PropKind holds, float pace) in new[]
        {
            ("walk", Townsfolk.Orrin, FolkGesture.Stand, PropKind.None, 1.3f),
            ("walk_posy", Townsfolk.Posy, FolkGesture.Stand, PropKind.None, 1.6f),
            ("walk_vell", Townsfolk.Vell, FolkGesture.Stand, PropKind.None, 1.5f),
            ("run", Townsfolk.Cas, FolkGesture.Stand, PropKind.None, 4.6f),
            ("walk_broom", Townsfolk.Orrin, FolkGesture.Sweep, PropKind.None, 1.3f),
            ("walk_pole", Townsfolk.Maud, FolkGesture.Pole, PropKind.None, 1.4f),
            ("walk_lantern", Townsfolk.Hale, FolkGesture.Lantern, PropKind.None, 1.4f),
            ("walk_tray", Townsfolk.Dot, FolkGesture.Carry, PropKind.None, 1.3f),
            ("holds_box", Townsfolk.Cas, FolkGesture.Stand, PropKind.MusicBox, 0),
            ("holds_parcel", Townsfolk.Nell, FolkGesture.Stand, PropKind.Parcel, 1.4f),
            ("holds_sitting", Townsfolk.Wystan, FolkGesture.Sit, PropKind.Loaf, 0)
        })
        {
            await ShowGesture($"folk_{name}", new FolkState { Who = who, Gesture = gesture, Holds = holds }, pace, share => pace > 0 ? share * 0.8f / pace / 2.5f : share, 150, false);
        }

        await ShowStrip(stage, "folk_faint", () => main.Views.Folk(new FolkState { Who = Townsfolk.Dot }, true), (view, place, yaw, share) => view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Carry, Faint = (int)(share * 90) }, place, yaw, null, 0.5f));

        await ShowStrip(stage, "folk_look", () => main.Views.Folk(new FolkState { Who = Townsfolk.Posy }, true), (view, place, yaw, share) =>
        {
            for (int tick = 0; tick < 90; tick++)
            {
                view.Show(new FolkState { Who = Townsfolk.Posy }, place, yaw, place + (Heading.Forward(yaw + ((share - 0.5f) * 2.8f)) * 2) + new Vector3(0, 0.4f + (share * 2), 0), SimTime.Delta);
            }
        });

        async Task ShowGesture(string name, FolkState state, float pace, Func<float, float> moment, int ticks, bool isTalking)
            => await ShowStrip(stage, name, () => main.Views.Folk(state, true), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * pace * SimTime.Delta;
                int last = 60 + (int)(moment(share) * ticks);

                for (int tick = 0; tick <= last; tick++)
                {
                    view.IsTalking = isTalking;
                    view.Show(state, place - (step * (last - tick)), yaw, null, SimTime.Delta);
                }

                if (state.Holds != PropKind.None)
                {
                    view.Hands.AddChild(main.Views.Carried(state.Holds));
                }

                (Vector3 Size, Vector3 Place)? support = state.Gesture is FolkGesture.Sit or FolkGesture.SitTalk ? (new Vector3(0.6f, 0.45f, 0.42f), new Vector3(0, 0.225f, -0.21f)) : state.Gesture == FolkGesture.Lean ? (new Vector3(0.8f, 0.06f, 0.08f), new Vector3(0, 0.93f, 0.16f)) : state.Gesture == FolkGesture.Climb ? (new Vector3(0.03f, 2.4f, 0.03f), new Vector3(0, 1.2f, 0.215f)) : state.Gesture == FolkGesture.Work ? (new Vector3(0.7f, 0.04f, 0.4f), new Vector3(0, 0.78f, 0.36f)) : null;

                if (support is { } solid)
                {
                    view.AddChild(new MeshInstance3D { Mesh = new BoxMesh { Size = solid.Size }, MaterialOverride = main.Kit.Coat(new Color(0.55f, 0.42f, 0.3f)), Position = solid.Place });
                }
            });
    }

    // A row of people from the front and from behind, and their heads from close by.
    private async Task ShowPeople(Node3D stage, Camera3D camera, string name, Townsfolk[] people)
    {
        if (Skips(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        float gap = 0.86f;
        camera.Projection = Camera3D.ProjectionType.Perspective;

        for (int index = 0; index < people.Length; index++)
        {
            FolkState state = new() { Who = people[index] };
            FolkView view = main.Views.Folk(state, true);
            row.AddChild(view);
            Vector3 place = new((index - ((people.Length - 1) * 0.5f)) * gap, 0, 0);
            showing.Add(delta => view.Show(state, place, 0, null, delta));
        }

        camera.Fov = 24;
        camera.LookAtFromPosition(new Vector3(0, 1.3f, 9.4f), new Vector3(0, 0.95f, 0), Vector3.Up);
        await Wait(0.8);
        await Shoot(name);
        camera.LookAtFromPosition(new Vector3(-2.2f, 1.5f, -9.2f), new Vector3(0, 0.95f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot($"{name}_back");
        camera.Fov = 14;

        foreach (int half in new[] { -1, 1 })
        {
            Vector3 middle = new(half * gap * people.Length * 0.25f, 1.5f, 0);
            camera.LookAtFromPosition(middle + new Vector3(0.4f, 0.1f, 7.6f), middle, Vector3.Up);
            await Wait(0.3);
            await Shoot($"{name}_heads{(half + 1) / 2}");
        }

        showing.Clear();
        stage.RemoveChild(row);
        row.QueueFree();
    }

    // What the people have in their hands, by itself.
    private async Task ShowThings(Node3D stage, Camera3D camera)
    {
        if (Skips("folk_things"))
        {
            return;
        }

        Tinker things = new();
        Node3D table = new();
        stage.AddChild(table);
        (string Name, Action<Sculpt> Build, float Scale, float Lift)[] models =
        [
            ("Broom", things.Broom, 0.55f, 0.32f), ("OilCan", things.OilCan, 1.8f, 0.3f), ("TarBrush", things.TarBrush, 2, 0.25f), ("TarPot", things.TarPot, 2, 0), ("Basket", things.Basket, 1.7f, 0), ("Tray", things.Tray, 1.7f, 0.1f),
            ("Lantern", things.Lantern, 1.9f, 0.65f), ("Fiddle", things.Fiddle, 1.2f, 0.02f), ("Bow", things.Bow, 1.1f, 0.05f), ("Whistle", things.Whistle, 5, 0.2f), ("Spanner", things.Spanner, 2, 0.2f), ("Trowel", things.Trowel, 2, 0.15f), ("Letter", things.Letter, 3, 0.25f), ("Bread", things.Bread, 4, 0.2f)
        ];

        for (int index = 0; index < models.Length; index++)
        {
            PaintedModel model = main.Kit.Painted(models[index].Name, models[index].Build);
            table.AddChild(new MeshInstance3D { Mesh = model.Part(0), MaterialOverride = model.Material, Position = new Vector3(((index % 7) - 3) * 0.8f, (index < 7 ? 1 : 0) + models[index].Lift, 0), Rotation = new Vector3(0.25f, 0.7f, 0), Scale = Vector3.One * models[index].Scale });
        }

        camera.Projection = Camera3D.ProjectionType.Orthogonal;
        camera.Size = 2.4f;
        camera.LookAtFromPosition(new Vector3(-1.1f, 0.95f, 20), new Vector3(-1.1f, 0.95f, 0), Vector3.Up);
        await Wait(0.4);
        await Shoot("folk_things0");
        camera.LookAtFromPosition(new Vector3(1.1f, 0.95f, 20), new Vector3(1.1f, 0.95f, 0), Vector3.Up);
        await Wait(0.2);
        await Shoot("folk_things1");
        stage.RemoveChild(table);
        table.QueueFree();
    }

    // An empty stage seen without perspective, on which film strips are shown.
    private (Node3D Stage, Camera3D Camera) Backdrop()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(main.Views.Dusk());
        Camera3D camera = new() { Projection = Camera3D.ProjectionType.Orthogonal, Size = 6.2f, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 2.75f, 20), new Vector3(0, 2.75f, 0), Vector3.Up);
        return (stage, camera);
    }

    // Seven moments of a movement, each played up to its share of the whole by whoever knows how.
    private async Task ShowStrip<TView>(Node3D stage, string name, Func<TView> make, Action<TView, Vector3, float, float> act, float gap = 1.5f, float near = 0.35f)
        where TView : Node3D
    {
        if (Skips(name))
        {
            return;
        }

        Node3D strip = new();
        stage.AddChild(strip);
        int count = 7;
        float scale = gap / 1.5f;

        if (scale > 1 && GetViewport().GetCamera3D() is { } camera)
        {
            camera.Size = 6.2f * scale;
            camera.LookAtFromPosition(new Vector3(0, 2.75f * scale, 20), new Vector3(0, 2.75f * scale, 0), Vector3.Up);
        }

        for (int index = 0; index < count * 2; index++)
        {
            bool isSide = index < count;
            Vector3 place = new(((index % count * 1.5f) - 4.65f) * scale, isSide ? 3 * scale : 0, 0);
            TView view = make();
            strip.AddChild(view);
            act(view, place, isSide ? MathF.PI * 0.5f : near, index % count / (count - 1f));
            strip.AddChild(new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(gap - 0.1f, 0.012f, 0.012f) }, MaterialOverride = main.Kit.Coat(new Color(0.2f, 0.2f, 0.3f)), Position = place + new Vector3(0, -0.01f, 0) });
        }

        await Wait(0.15);
        await Shoot(name);
        stage.RemoveChild(strip);
        strip.QueueFree();
    }

    // Every kind of monster, at rest and in the middle of an attack, and then those with many moves walking, struck, falling and in each of their attacks from beginning to end. With a kind given, only that one is shown.
    private async Task ShowMonsters()
    {
        if (options.Foe is null)
        {
            await ShowPack();
        }

        EnemyKind[] beasts = [EnemyKind.Darter, EnemyKind.Brood, EnemyKind.Longjaw, EnemyKind.Toller, EnemyKind.Magpie, EnemyKind.Sack];

        foreach (EnemyKind kind in options.Foe is { } only ? [only] : beasts)
        {
            await ShowSides(kind);
        }

        (Node3D backdrop, Camera3D _) = Backdrop();

        await ShowFighters(backdrop);

        foreach (EnemyKind kind in options.Foe is { } single ? [single] : (EnemyKind[])[EnemyKind.Lancer, EnemyKind.Regent, EnemyKind.Cas, EnemyKind.Vell, EnemyKind.Outsider, EnemyKind.Tipper, .. beasts])
        {
            await ShowDeeds(backdrop, kind);
        }
    }

    // One monster turned four ways on the plaza, from close by and from as far as a fight begins.
    private async Task ShowSides(EnemyKind kind)
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(main.Views.Dusk());
        stage.AddChild(new ArenaView(main.Kit, main.Content.Arenas.All[0]));
        Camera3D camera = new() { Fov = 40, Current = true };
        stage.AddChild(camera);
        float gap = Room(kind);
        float[] turns = [0, 0.8f, MathF.PI * 0.5f, MathF.PI];
        string name = $"monsters_{kind.ToString().ToLowerInvariant()}";
        float tall = main.Content.Enemies[kind].Height;

        for (int index = 0; index < turns.Length; index++)
        {
            EnemyView view = main.Views.Enemy(kind);
            stage.AddChild(view);
            Vector3 place = new((index - 1.5f) * gap, 0, 0);
            float turn = turns[index];
            showing.Add(delta => view.Show(new EnemyState { Kind = kind, Action = EnemyAction.Roam, Health = 10, MaxHealth = 10 }, place, turn, 0, delta));
        }

        await Wait(0.8);

        for (int index = 0; index < turns.Length; index++)
        {
            float far = MathF.Max(MathF.Max(2, gap * 0.62f), tall * 1.35f) + 1;
            camera.LookAtFromPosition(new Vector3((index - 1.5f) * gap, MathF.Max(tall * 0.62f, 0.9f), far), new Vector3((index - 1.5f) * gap, tall * 0.52f, 0), Vector3.Up);
            await Wait(0.2);
            await Shoot($"{name}_near{index}");
        }

        camera.Fov = 60;
        camera.LookAtFromPosition(new Vector3(0, 2.4f, 12), new Vector3(0, 1.2f, 0), Vector3.Up);
        await Wait(0.2);
        await Shoot($"{name}_far");
        showing.Clear();
        stage.QueueFree();
    }

    // How wide a monster is with everything it does, so that none covers the next one.
    private float Room(EnemyKind kind)
        => kind switch
        {
            EnemyKind.Darter => 2.2f,
            EnemyKind.Brood => 3.2f,
            EnemyKind.Longjaw => 3.6f,
            EnemyKind.Toller => 3.2f,
            EnemyKind.Magpie => 5,
            EnemyKind.Sack => 2.8f,
            _ => 1.5f
        };

    private async Task ShowPack()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(main.Views.Dusk());
        stage.AddChild(new ArenaView(main.Kit, main.Content.Arenas.All[0]));
        Camera3D camera = new() { Fov = 42, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 2.6f, 11.5f), new Vector3(0, 1.3f, 0), Vector3.Up);
        (EnemyKind Kind, EnemyAction Action, int Attack, float Tick, int Span, float X, float Z)[] poses =
        [
            (EnemyKind.Dummy, EnemyAction.Roam, 0, 0, 1, -6.4f, 0),
            (EnemyKind.Mote, EnemyAction.Roam, 0, 0, 1, -5.2f, 0.6f),
            (EnemyKind.Mote, EnemyAction.Strike, 0, 5, 12, -4.2f, -0.8f),
            (EnemyKind.Wisp, EnemyAction.Roam, 0, 0, 1, -3, 0.4f),
            (EnemyKind.Wisp, EnemyAction.Windup, 0, 28, 34, -1.9f, -1),
            (EnemyKind.Lancer, EnemyAction.Roam, 0, 0, 1, -0.6f, 0.5f),
            (EnemyKind.Lancer, EnemyAction.Strike, 0, 7, 34, 0.9f, -0.9f),
            (EnemyKind.Bulwark, EnemyAction.Roam, 0, 0, 1, 3, 0),
            (EnemyKind.Bulwark, EnemyAction.Windup, 0, 44, 46, 5.6f, -1.6f),
            (EnemyKind.Regent, EnemyAction.Roam, 0, 0, 1, 7.4f, 1.2f),
            (EnemyKind.Regent, EnemyAction.Strike, 0, 53, 74, 9.8f, -1.4f)
        ];

        foreach ((EnemyKind kind, EnemyAction action, int attack, float tick, int span, float x, float z) in poses)
        {
            EnemyView view = main.Views.Enemy(kind);
            stage.AddChild(view);
            EnemyState state = new() { Kind = kind, Action = action, Attack = attack, ActionStart = 0, ActionEnd = span, Health = 10, MaxHealth = 10 };
            Vector3 place = new(x - 1.6f, view.Definition.Hover, z);
            showing.Add(delta => view.Show(state, place, 0.3f, tick, delta));
        }

        await Wait(0.8);
        await Shoot("monsters_front");
        camera.Fov = 34;
        camera.LookAtFromPosition(new Vector3(-4.2f, 1.7f, 6), new Vector3(-5.2f, 0.9f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_small");
        camera.LookAtFromPosition(new Vector3(-1.6f, 1.9f, 6.2f), new Vector3(-1.4f, 1.1f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_lancer");
        camera.LookAtFromPosition(new Vector3(5.2f, 2.6f, 8.5f), new Vector3(5.4f, 1.6f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_large");
        camera.LookAtFromPosition(new Vector3(9, 2.4f, -7), new Vector3(5.4f, 1.6f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_back");
        showing.Clear();
        stage.QueueFree();
    }

    // The film strips of one monster: walking, struck, falling and each of its attacks.
    private async Task ShowDeeds(Node3D backdrop, EnemyKind kind)
    {
        EnemyDefinition foe = main.Content.Enemies[kind];
        string name = $"monsters_{kind.ToString().ToLowerInvariant()}";
        float gap = Room(kind);

        await ShowStrip(backdrop, $"{name}_walk", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
        {
            Vector3 step = Heading.Forward(yaw) * foe.Speed * SimTime.Delta;

            for (int index = 60 + (int)(share * 60); index >= 0; index--)
            {
                view.Show(new EnemyState { Kind = kind, Action = EnemyAction.Roam }, place - (step * index), yaw, 0, SimTime.Delta);
            }
        }, gap);

        await ShowStrip(backdrop, $"{name}_struck", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
        {
            for (int tick = -12; tick <= (int)(share * 47); tick++)
            {
                view.Show(new EnemyState { Kind = kind, Action = tick < 0 ? EnemyAction.Roam : EnemyAction.Stagger, ActionEnd = 48 }, place, yaw, tick, SimTime.Delta);
            }
        }, gap);

        int fall = foe.FallTicks > 0 ? foe.FallTicks : 44;

        await ShowStrip(backdrop, $"{name}_falling", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
        {
            for (int tick = -12; tick <= (int)(share * (fall - 1)); tick++)
            {
                view.Show(new EnemyState { Kind = kind, Action = tick < 0 ? EnemyAction.Roam : EnemyAction.Dying, ActionEnd = fall }, place, yaw, tick, SimTime.Delta);
            }
        }, gap);

        if (foe.Parry > 0)
        {
            await ShowStrip(backdrop, $"{name}_parry", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
            {
                for (int tick = -12; tick <= (int)(share * 24); tick++)
                {
                    if (tick == 0)
                    {
                        view.Ward();
                    }

                    view.Show(new EnemyState { Kind = kind, Action = EnemyAction.Roam }, place, yaw, tick, SimTime.Delta);
                }
            });
        }

        for (int index = 0; index < foe.Attacks.Count; index++)
        {
            EnemyAttackDefinition attack = foe.Attacks[index];
            int place = index;

            await ShowStrip(backdrop, $"{name}_{attack.Name.ToLowerInvariant().Replace(' ', '_')}", () => main.Views.Enemy(kind), (view, spot, yaw, share) =>
            {
                for (int tick = 0; tick <= (int)(share * (attack.Duration - 1)); tick++)
                {
                    (EnemyAction action, int start, int end) = tick < attack.Windup ? (EnemyAction.Windup, 0, attack.Windup) : tick < attack.Windup + attack.Strike ? (EnemyAction.Strike, attack.Windup, attack.Windup + attack.Strike) : (EnemyAction.Recover, attack.Windup + attack.Strike, attack.Duration);
                    float height = attack.Style == EnemyAttackStyle.Leap && action == EnemyAction.Strike ? attack.Flight(tick - start).Height : 0;
                    view.Show(new EnemyState { Kind = kind, Action = action, Attack = place, ActionStart = start, ActionEnd = end }, spot + new Vector3(0, height, 0), yaw, tick, SimTime.Delta);
                }
            }, gap);
        }
    }

    // Those of the story who take up a weapon, standing side by side, from the front, the side and behind.
    private async Task ShowFighters(Node3D backdrop)
    {
        if (Skips("monsters_people"))
        {
            return;
        }

        Node3D row = new();
        backdrop.AddChild(row);
        EnemyKind[] kinds = [EnemyKind.Cas, EnemyKind.Vell, EnemyKind.Outsider, EnemyKind.Tipper];

        for (int index = 0; index < kinds.Length * 3; index++)
        {
            EnemyKind kind = kinds[index % kinds.Length];
            EnemyView view = main.Views.Enemy(kind);
            row.AddChild(view);
            Vector3 place = new((index % kinds.Length * 1.5f) + (index / kinds.Length * 6.4f) - 8.7f, 0, 0);
            float yaw = index / kinds.Length * MathF.PI * 0.5f;
            showing.Add(delta => view.Show(new EnemyState { Kind = kind, Action = EnemyAction.Roam }, place, yaw, 0, delta));
        }

        Camera3D camera = GetViewport().GetCamera3D();
        Camera3D.ProjectionType projection = camera.Projection;
        Transform3D stand = camera.GlobalTransform;
        float fov = camera.Fov;
        camera.Projection = Camera3D.ProjectionType.Perspective;
        camera.Fov = 24;
        camera.LookAtFromPosition(new Vector3(0, 1.5f, 25), new Vector3(0, 1.05f, 0), Vector3.Up);
        await Wait(0.8);
        await Shoot("monsters_people");
        camera.LookAtFromPosition(new Vector3(-6.4f, 1.6f, 9), new Vector3(-6.4f, 1, 0), Vector3.Up);
        await Wait(0.2);
        await Shoot("monsters_people_near");
        showing.Clear();
        camera.Projection = projection;
        camera.Fov = fov;
        camera.GlobalTransform = stand;
        backdrop.RemoveChild(row);
        row.QueueFree();
    }

    // The title screen and each of its pages, with a match hosted beside it so that the list of matches has something in it.
    private async Task ShowMenu()
    {
        using ServerRunner? other = main.Matchmaker.Serve("Mira's match", main.Settings.Port, 7, out string _);
        main.ShowMenu("");
        await Shoot("menu_loading");
        MenuScreen menu = await Title();

        // The camera comes down to the story's scene this once, when the game has just begun.
        for (double waited = 0; waited < 5 && !menu.Scene.IsSettled; waited += 0.5)
        {
            await Shoot($"menu_arriving_{waited:0.0}");
            await Wait(0.5);
        }

        foreach (ModeDefinition mode in new ModeBook().All)
        {
            string name = mode.Mode.ToString().ToLowerInvariant();
            menu.Turn(mode.Mode);
            await Shoot($"menu_{name}_first");
            await Wait(0.5);
            await Shoot($"menu_{name}");

            foreach ((_, MenuTab tab) in mode.Choices)
            {
                menu.Open(tab);
                await Wait(tab is MenuTab.Join or MenuTab.Company ? 1.6 : 0.4);
                await Shoot($"menu_{name}_{tab.ToString().ToLowerInvariant()}");
            }
        }

        menu.Open(MenuTab.Settings);

        // Every page of the settings, and again scrolled to its end where it is longer than the panel.
        foreach (SettingsPanel panel in Nodes(main).OfType<SettingsPanel>().ToArray())
        {
            foreach (SettingsTab tab in Enum.GetValues<SettingsTab>())
            {
                panel.Open(tab);
                await Wait(0.4);
                await Shoot($"settings_{tab.ToString().ToLowerInvariant()}");

                foreach (ScrollContainer scroll in Nodes(panel).OfType<ScrollContainer>().Where(scroll => scroll.GetVScrollBar().Visible))
                {
                    scroll.ScrollVertical = (int)scroll.GetVScrollBar().MaxValue;
                    await Wait(0.3);
                    await Shoot($"settings_{tab.ToString().ToLowerInvariant()}_end");
                }
            }
        }
    }

    // The pages of the hero in the middle of the story, at the part that is asked for or at one early and one late.
    private async Task ShowPages()
    {
        foreach (StoryBeat beat in options.Beat is { } only ? [only] : new[] { StoryBeat.Reeds, StoryBeat.End })
        {
            int port = (options.Port ?? 27987) + (int)beat;
            JourneyRecord journey = new Shortcut().To(beat, options.Tool ?? WeaponId.Pole);
            main.Tell(journey with { TrainColor = 2, TrainName = 3, Hero = journey.Hero with { Skill = SkillId.Riposte } }, null, options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, null);
            await Wait(1);
            StoryInput input = new(main.Content, WeaponId.Knife, SkillId.Roll);
            GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), "Ben", main.Wardrobe.Shuffle(new Random(31)), null, new Shortcut().To(beat, WeaponId.Mallet).Hero with { Dress = beat == StoryBeat.End ? LingeringSky.Dress.Oilskin : LingeringSky.Dress.Own }), input);
            input.Client = guest;
            guests.Add(guest);
            guest.Ask(RequestKind.See, 1);

            // Somebody may still walk up to the hero after the picture has cleared, so it has to be quiet for a while.
            double quiet = 0;

            for (double waited = 0; waited < 60 && quiet < 4; waited += 0.25)
            {
                await Wait(0.25);
                bool isQuiet = main.Game?.World is { Story: { Shot: ShotId.None }, Self.Action: PlayerAction.Idle } && Nodes(main).OfType<VeilPanel>().Any(veil => veil.Darkness < 0.01f);
                quiet = isQuiet ? quiet + 0.25 : 0;
            }

            await Press(main.Keys.Pack);

            foreach (HeroTab tab in Enum.GetValues<HeroTab>())
            {
                await Wait(tab == HeroTab.Hero ? 2.5 : 1);
                await Shoot($"pages_{beat}_{(int)tab}_{tab}");

                foreach (string key in tab switch { HeroTab.Hero => new[] { "ui_accept", "ui_down" }, HeroTab.Bag => ["ui_down", "ui_right"], HeroTab.Skills => ["ui_right", "ui_right"], HeroTab.Journey => ["ui_left"], HeroTab.Guide => ["ui_up"], _ => [] })
                {
                    await Press(key);
                    await Wait(0.3);
                }

                if (tab != HeroTab.Party)
                {
                    await Shoot($"pages_{beat}_{(int)tab}_{tab}_more");
                }

                await Press(main.Keys.PageOn);
            }

            guests.ForEach(friend => friend.Dispose());
            guests.Clear();
        }
    }

    // Goes to the title screen, which the game only shows once it has loaded.
    private async Task<MenuScreen> Title()
    {
        main.ShowMenu("");

        while (main.Menu is null)
        {
            await Wait(0.25);
        }

        return main.Menu;
    }

    // Dev mode: the switch among the settings, the menu of a story with it, and where skipping leads.
    private async Task ShowDevMode()
    {
        bool was = main.Settings.IsDevMode;
        main.Settings.IsDevMode = true;
        MenuScreen menu = await Title();
        menu.Open(MenuTab.Settings);
        await Wait(1.2);
        await Shoot("dev_settings");
        StoryBeat beat = options.Beat ?? StoryBeat.Reeds;
        main.Tell(new Shortcut().To(beat, options.Tool ?? WeaponId.Pole), null, options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, options.Port ?? 27987, null);
        await Settle();
        await Press(main.Keys.Pause);
        await Wait(0.5);
        await Shoot("dev_menu");

        foreach (OptionButton parts in Nodes(main).OfType<PauseMenu>().SelectMany(pause => Nodes(pause).OfType<OptionButton>()))
        {
            parts.ShowPopup();
            await Wait(0.5);
            await Shoot("dev_parts");
            parts.GetPopup().Hide();
        }

        foreach (Button next in Nodes(main).OfType<Button>().Where(button => button.Text == "Skip to next part").ToArray())
        {
            next.EmitSignal(BaseButton.SignalName.Pressed);
        }

        await Settle();
        await Shoot("dev_skipped");
        await Press(main.Keys.Pause);
        await Wait(0.5);
        await Shoot("dev_menu_skipped");

        foreach (Button opener in Nodes(main).OfType<PauseMenu>().SelectMany(pause => Nodes(pause).OfType<Button>()).Where(button => button.Text == "Settings").ToArray())
        {
            opener.EmitSignal(BaseButton.SignalName.Pressed);
        }

        await Wait(0.5);
        await Shoot("dev_menu_settings");
        main.Settings.IsDevMode = was;

        // Until the place is there to be seen, which takes long where the picture is painted slowly.
        async Task Settle()
        {
            double clear = 0;

            for (double waited = 0; waited < 90 && clear < 3; waited += 0.25)
            {
                await Wait(0.25);
                bool isClear = main.Game?.World is { Story: not null, Self: not null } && Nodes(main).OfType<VeilPanel>().Any(veil => veil.Darkness < 0.01f);
                clear = isClear ? clear + 0.25 : 0;
            }
        }
    }

    // A party that makes its heroes: every basic outfit on its body, two friends who come meanwhile, and the story that begins with all three. Then somebody comes along later, without a hero.
    private async Task ShowFitting()
    {
        int port = options.Port ?? 27986;
        main.Tell(new JourneyRecord(), null, options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, null, true);
        await Wait(3);
        await Shoot("fitting_alone");

        for (int body = 0; body < 2; body++)
        {
            for (int outfit = 0; outfit < 3; outfit++)
            {
                Line("Outfit").GrabFocus();
                Line("Hair and headwear").Step(outfit == 0 ? 0 : 3);
                await Wait(1.6);
                await Shoot($"fitting_body{body}_{Line("Outfit").Named}");
                Line("Outfit").Step(1);
            }

            Line("Body").Step(1);
        }

        Line("Face").GrabFocus();
        await Wait(1.4);
        await Shoot("fitting_head");
        Line("Outfit").GrabFocus();
        Befriend("Ben", 5);
        Befriend("Cyd", 8);
        await Wait(3);
        await Shoot("fitting_friends");
        Nodes(main).OfType<CheckButton>().Single().ButtonPressed = true;
        Line("Outfit").Pick(4);
        await Wait(1.6);
        await Shoot("fitting_mixed");
        Push("Lock in");
        guests[0].Ask(RequestKind.Ready, 1);
        await Wait(2);
        await Shoot("fitting_locked");
        guests[1].Ask(RequestKind.Ready, 1);
        await Wait(1.5);
        await Shoot("fitting_ready");

        for (int shot = 0; shot < 4; shot++)
        {
            await Wait(2.5);
            await Shoot($"fitting_story_{shot}");
        }

        guests.ForEach(guest => guest.Dispose());
        guests.Clear();

        // It takes a journey nobody has begun, which is as it was again in the end.
        if (Enumerable.Range(0, main.Journeys.Count).Where(slot => !main.Journeys.Read(slot).IsBegun).Select(slot => (int?)slot).LastOrDefault() is not { } free)
        {
            GD.Print("All journeys are begun, so nobody comes late.");
            return;
        }

        using ServerRunner? other = main.Matchmaker.Serve("Mira's story", port + 1, 7, out string _, new Shortcut().To(StoryBeat.Fair, WeaponId.Knife));
        Befriend("Mira", 3, port + 1);
        await Wait(2);
        await main.Accompany($"127.0.0.1:{port + 1}", free, "Ava", main.Wardrobe.Starter);

        for (double waited = 0; waited < 20 && !Nodes(main).OfType<FittingScreen>().Any(page => page.Visible); waited += 0.25)
        {
            await Wait(0.25);
        }

        await Wait(3);
        await Shoot("fitting_late");
        Push("Lock in");
        await Wait(0.3);
        await Shoot("fitting_late_locked");
        await Wait(12);
        await Shoot("fitting_late_story");
        await Title();
        main.Journeys.Write(free, new JourneyRecord());

        LookPicker Line(string label)
            => Nodes(main).OfType<LookPicker>().First(line => line.Label == label && !line.IsQueuedForDeletion());

        void Push(string text)
            => Nodes(main).OfType<Button>().Single(button => button.Text == text && button.IsVisibleInTree()).EmitSignal(BaseButton.SignalName.Pressed);

        void Befriend(string name, int seed, int? at = null)
        {
            StoryInput input = new(main.Content, WeaponId.Knife, SkillId.Roll);
            Outfitter outfitter = new(main.Wardrobe, main.Wardrobe.Starter, true);
            outfitter.Roll(new Random(seed));
            GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, at ?? port), name, outfitter.Look, null, null, true), input);
            input.Client = guest;
            guests.Add(guest);
            guest.Ask(RequestKind.See, 1);
        }
    }

    private IEnumerable<Node> Nodes(Node node)
        => node.GetChildren().SelectMany(Nodes).Prepend(node);

    // A whole battle of any kind played by bots: the one whose picture is shown hosts, the others join it over the loopback.
    private async Task PlayMatch()
    {
        BotInput bot = new(3);
        int port = options.Port ?? 27981;
        main.Host(options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, (uint)(options.Seed ?? 11), bot, null, options.Battle ?? BattleKind.Rounds);
        string[] names = ["Ben", "Cyd", "Dee", "Eli", "Fay", "Gus", "Hal", "Ida", "Jon", "Kit", "Lea", "Max", "Nia", "Oto", "Pia", "Quin", "Rae", "Sol", "Tam", "Una", "Vic", "Wen", "Xan", "Yve", "Zoe", "Abe", "Bea", "Cal", "Dot", "Eva", "Finn"];
        int bots = Math.Clamp(options.Bots ?? 1, 0, names.Length);

        // Whoever enters first leads the match, and that should be the one who hosts it.
        await Wait(0.7);
        main.Game?.Client.Ask(RequestKind.Open, 1);

        if (options.Sides is { } sides)
        {
            main.Game?.Client.Ask(options.Battle == BattleKind.Tournament ? RequestKind.Partners : RequestKind.Teams, sides);
        }

        for (int index = 0; index < bots; index++)
        {
            Invite(names[index], main.Wardrobe.Shuffle(new Random(index + 20)), port, index + 20);
        }

        for (double waited = 0; waited < 15 && main.Game is { } lobby && lobby.World.Scores.Count <= bots; waited += 0.25)
        {
            await Wait(0.25);
        }

        // Everyone fights with something else, so that all of it is seen. What is in hand is only changed by somebody who stands still.
        await Wait(1.5);

        for (int index = 0; index < guests.Count; index++)
        {
            guests[index].Ask(RequestKind.Hold, 1 + (index % 4));
        }

        await Wait(0.6);
        rivals.ForEach(rival => rival.IsIdle = false);
        await Wait(1.6 + (bots * 0.1));
        await Shoot("match_lobby");
        await Press(main.Keys.Pack);
        await Shoot("match_lobby_page");
        await Press(main.Keys.Pack);
        main.Game?.Client.Start();
        int seconds = options.Seconds ?? 40;
        double pause = Math.Max(4, seconds / 14.0);
        HashSet<int> seen = [];
        await Wait(1.6);
        await Shoot("match_intro");
        Rid screen = main.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(screen, true);

        double played = 0;

        for (int shot = 0; played < seconds && !IsOver; shot++)
        {
            // In steps, since the results may be up, or a stage of a tournament fought, for less time than a long match pauses between its pictures.
            for (double waited = 0; waited < pause && !IsOver && (waited == 0 || main.Game?.World.Match is not { Phase: MatchPhase.Fight } match || seen.Contains(match.Round)); waited++)
            {
                double step = Math.Min(1, pause - waited);
                await Wait(step);
                played += step;
            }

            if (main.Game is { } measured)
            {
                GD.Print($"{measured.World.Match.Phase}, {measured.World.Scores.Count} players, {Performance.GetMonitor(Performance.Monitor.TimeFps)} pictures a second, {RenderingServer.ViewportGetMeasuredRenderTimeGpu(screen):0.0} ms to draw, {RenderingServer.ViewportGetMeasuredRenderTimeCpu(screen):0.0} ms to order, {Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000:0.0} ms to think, {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame)} calls, {measured.Client.Stats.DownRate:0.0} kB/s down");
            }

            await Shoot($"match_{shot:00}");

            if (main.Game is not { } running)
            {
                break;
            }

            // Every round, and every stage of a tournament, is worth a picture of its own, whenever the regular ones fall.
            if (running.World.Match.Phase == MatchPhase.Fight && seen.Add(running.World.Match.Round))
            {
                await Wait(2.5);
                await Shoot($"match_round{running.World.Match.Round}");
                await Press(main.Keys.Pack);
                await Shoot($"match_board{running.World.Match.Round}");
                await Press(main.Keys.Pack);
            }
        }

        if (main.Game?.World.Match.Phase == MatchPhase.Results)
        {
            await Wait(1.5);
            await Shoot("match_winner");
            await Wait(4);
            await Shoot("match_results");
        }

        GD.Print(main.Game is { } game ? $"Match: phase {game.World.Match.Phase}, round {game.World.Match.Round}, ping {game.Client.Stats.Ping:0} ms, corrections {game.Client.Prediction?.Corrections} over {game.Client.Prediction?.Drift:0.0} m" : "The match closed early.");
    }

    // One monster, the Magpie unless another is named, against a hero who has nothing but a blade and a block, with a picture every second.
    private async Task PlayDuel()
    {
        EnemyDefinition foe = main.Content.Enemies[options.Foe ?? EnemyKind.Magpie];
        BotInput bot = new(3) { IsPlain = true, IsIdle = true };
        main.Host(options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, options.Port ?? 27983, (uint)(options.Seed ?? 11), bot);
        await Wait(1.5);

        main.Game?.Host?.Change(server =>
        {
            World world = server.World;
            world.Clear();

            // What is no foe ends no round, so it hangs in the lobby.
            if (foe.IsFoe)
            {
                world.Match.Round = 1;
                world.Match.Phase = MatchPhase.Fight;
            }

            Enemy enemy = world.SpawnEnemy(foe.Kind, world.Players[0].State.Position.LimitLength(8) + new Vector3(foe.IsRooted ? 3 : 0, 0, foe.IsRooted ? 0 : 7));

            // The blade of the plaza does about three times the harm of the tools the story begins with.
            enemy.State.MaxHealth *= foe.IsFoe ? 3 : 1;
            enemy.State.Health = enemy.State.MaxHealth;
        });
        await Wait(0.4);
        bot.IsIdle = false;

        int seconds = options.Seconds ?? 45;
        string name = foe.Kind.ToString().ToLowerInvariant();

        for (int shot = 0; shot < seconds && main.Game?.World.Match.Phase is MatchPhase.Lobby or MatchPhase.Fight; shot++)
        {
            await Wait(1);
            await Shoot($"duel_{name}_{shot:00}");
        }

        GD.Print(main.Game?.World.Self is { } self ? $"Duel: phase {main.Game.World.Match.Phase}, health {self.Health}, falls {self.Falls}" : "The duel closed early.");
    }

    // Every spell and both forms, shown at the training post of the lobby.
    private async Task ShowMagic()
    {
        BotInput bot = new(5) { IsIdle = true };
        main.Host("Ava", options.Look ?? main.Wardrobe.Starter, options.Port ?? 27982, 3, bot);
        await Wait(2.5);
        await ShowForm(bot, CommandCode.Ember, FormId.Ember);
        await Give(bot, CommandCode.Revert, FormId.Base);
        await Shoot("magic_revert");
        (CommandCode Code, double Wait)[] spells = [(CommandCode.Flare, 0.45), (CommandCode.Frost, 0.3), (CommandCode.Volt, 0.5), (CommandCode.Pull, 0.9), (CommandCode.Mirror, 0.3), (CommandCode.Mend, 0.5)];

        foreach ((CommandCode code, double wait) in spells)
        {
            bot.Wanted = code;
            await Wait(wait);
            await Shoot($"magic_{code.ToString().ToLowerInvariant()}");
            await Wait(1.6);
        }

        await ShowForm(bot, CommandCode.Tide, FormId.Tide);
        GD.Print(main.Game?.World.Self is { } self ? $"Magic: form {self.Form}, surge {self.Surge}, magic {self.Magic}" : "The match closed early.");
    }

    // Holds a guard while blow after blow falls on it, until it breaks, and then runs and sprints over the empty floor.
    private async Task ShowGuard()
    {
        BotInput bot = new(5) { IsIdle = true };
        main.Host("Ava", options.Look ?? main.Wardrobe.Starter, options.Port ?? 27983, 3, bot);
        await Wait(4.5);
        await Shoot("guard_near");
        bot.Pose = (InputButtons.Guard, Vector3.Zero);
        await Wait(0.8);
        await Shoot("guard_raised");
        HitDefinition blow = new() { Start = 0, End = 1, Power = 14, Push = 3, Stun = 16 };

        for (int count = 1; count <= 5; count++)
        {
            main.Game?.Host?.Change(server =>
            {
                Player player = server.World.Players[0];
                Vector3 from = player.State.Position + Heading.Forward(player.State.Yaw);
                server.World.Combat.StrikePlayer(player, blow, blow.Power, 0, from, player.State.Center + (Heading.Forward(player.State.Yaw) * 0.5f));
            });
            await Wait(0.12);
            await Shoot($"guard_blow{count}");
            await Wait(0.4);
        }

        await Shoot("guard_broken");
        bot.Pose = default;
        await Wait(5);
        main.Game?.Host?.Change(server =>
        {
            server.World.Clear();
            server.World.Players[0].State.Position = new Vector3(0, 0, -16);
            server.World.Players[0].State.FoughtTick = 0;
        });
        await Wait(1.5);
        await Shoot("guard_far");
        bot.Pose = (InputButtons.Sprint, Vector3.Back);
        await Wait(0.5);
        await Shoot("guard_sprint");
        bot.Pose = default;
        await Wait(0.5);
    }

    // Fights until the gauge can pay for a form, takes it and fights on in it.
    private async Task ShowForm(BotInput bot, CommandCode code, FormId form)
    {
        string name = code.ToString().ToLowerInvariant();
        bot.IsIdle = false;

        for (int wait = 0; wait < 140 && main.Game?.World.Self is { } self && self.Surge < main.Content.Forms[form].Cost; wait++)
        {
            await Wait(0.25);
        }

        bot.IsIdle = true;
        await Wait(1.2);
        await Give(bot, code, form);
        await Wait(0.6);
        await Shoot($"magic_{name}");
        bot.IsIdle = false;
        await Wait(2.5);
        await Shoot($"magic_{name}_combo");
        bot.IsIdle = true;
        await Wait(1.2);
    }

    // A command that comes while a move still runs is dropped after a moment, as it is for a player, so it is given again until it took.
    private async Task Give(BotInput bot, CommandCode code, FormId form)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            bot.Wanted = code;
            await Wait(0.25);

            if (main.Game?.World.Self is not { } self || self.Form == form || self.Action == PlayerAction.Transform)
            {
                break;
            }
        }
    }

    // Joins the match of another process, to check that two games find each other over the network.
    private async Task JoinMatch()
    {
        BotInput bot = new(9);
        await main.Join(options.Join ?? "127.0.0.1", options.Name ?? "Zed", options.Look ?? main.Wardrobe.Shuffle(new Random(9)), bot);
        await Wait(3);
        await Shoot("join_lobby");
        main.Game?.Client.Start();
        int seconds = options.Seconds ?? 16;

        for (int shot = 0; shot * 4 < seconds && main.Game is not null; shot++)
        {
            await Wait(4);
            await Shoot($"join_{shot:00}");
        }

        GD.Print(main.Game is { } game ? $"Joined: status {game.Client.Status}, phase {game.World.Match.Phase}, players {game.World.Scores.Count}, ping {game.Client.Stats.Ping:0} ms" : $"Could not join: the game is back at the menu.");
    }

    // The story from one of its parts on, with a picture every few seconds and one more of every conversation, every shot of the camera and every new part.
    private async Task PlayStory()
    {
        StoryInput player = new(main.Content, options.Tool ?? WeaponId.Knife, SkillId.Roll) { IsPatient = true };
        Shortcut shortcut = new();
        int port = options.Port ?? 27985;
        main.Tell(shortcut.To(options.Beat ?? StoryBeat.BreadRound, options.Tool ?? WeaponId.Knife), null, options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, player);
        (string Name, WeaponId Tool, SkillId Skill)[] friends = [("Ben", WeaponId.Pole, SkillId.Riposte), ("Cyd", WeaponId.Mallet, SkillId.SpringUp)];
        await Wait(1);

        for (int index = 0; index < Math.Clamp(options.Bots ?? 0, 0, 2); index++)
        {
            StoryInput input = new(main.Content, friends[index].Tool, friends[index].Skill) { IsPatient = true };
            GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), friends[index].Name, main.Wardrobe.Shuffle(new Random(index + 30)), null, shortcut.To(options.Beat ?? StoryBeat.BreadRound, friends[index].Tool).Hero), input);
            input.Client = guest;
            guests.Add(guest);
        }

        int seconds = options.Seconds ?? 60;
        double pause = Math.Max(2, seconds / 24.0);
        Rid screen = main.GetViewport().GetViewportRid();
        RenderingServer.ViewportSetMeasureRenderTime(screen, true);
        double sincePicture = 0;
        int shot = 0;
        string last = "";

        for (double time = 0; time < seconds && main.Game is { } game; time += 0.25)
        {
            await Wait(0.25);
            sincePicture += 0.25;

            if (game.World is not { Story: { } story, Self: { } self })
            {
                continue;
            }

            string moment = story.Shot != ShotId.None ? $"{story.Beat}_shot_{story.Shot}" : self.Action == PlayerAction.Talk ? $"{story.Beat}_talk_{(TalkId)self.Param}{(game.Take < 0 ? "" : $"_{game.Take}")}" : $"{story.Beat}_{story.Objective}";

            if (moment != last || sincePicture >= pause)
            {
                // A new conversation or shot is seen best a moment after it has begun.
                await Wait(moment != last ? 0.6 : 0);
                last = moment;
                sincePicture = 0;
                GD.Print($"{time:0} s: {moment}, {player.Aim}, at {self.Position:0.0}, {Performance.GetMonitor(Performance.Monitor.TimeFps)} pictures a second, {RenderingServer.ViewportGetMeasuredRenderTimeGpu(screen):0.0} ms to draw, {RenderingServer.ViewportGetMeasuredRenderTimeCpu(screen):0.0} ms to order, {Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000:0.0} ms to think, {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame)} calls");
                await Shoot($"story_{shot++:000}_{moment}");
            }
        }
    }

    // Every drama whose name begins with one of those that are asked for, by itself, with a picture of each line and of each take.
    private async Task ShowDramas()
    {
        int port = options.Port ?? 27983;
        Shortcut shortcut = new();
        StoryInput player = new(main.Content, WeaponId.Knife, SkillId.Roll) { Instead = _ => default(PlayerInput), IsPatient = true };
        main.Tell(shortcut.To(StoryBeat.Breach, WeaponId.Knife), null, "Ava", options.Look ?? main.Wardrobe.Starter, port, player);
        await Wait(1);

        for (int index = 0; index < Math.Clamp(options.Bots ?? 0, 0, 2); index++)
        {
            StoryInput input = new(main.Content, WeaponId.Pole, SkillId.Riposte) { Instead = _ => default(PlayerInput), IsPatient = true };
            GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), index == 0 ? "Ben" : "Cyd", main.Wardrobe.Shuffle(new Random(index + 30)), null, shortcut.To(StoryBeat.Breach, WeaponId.Pole).Hero), input);
            input.Client = guest;
            guests.Add(guest);
        }

        await Wait(2);

        foreach (TalkId talk in main.Content.Dramas.All.Keys.Where(talk => (options.Name ?? "").Split(',').Any(name => $"{talk}".StartsWith(name, StringComparison.Ordinal))))
        {
            main.Game?.Host?.Change(server => server.World.Story?.Rehearse(talk));
            await Wait(2);

            for (double waited = 0; waited < 20 && main.Game is { World.Drama: null }; waited += 0.1)
            {
                await Wait(0.1);
            }

            (int Line, int Take) shown = (-1, -1);

            while (main.Game is { World: { Drama: { } drama } world } game && drama.Talk == talk)
            {
                // A take is seen best a moment after it has cut in, by the clock of the drama itself.
                if (world.DramaLine >= 0 && (world.DramaLine, game.Take) != shown && world.DramaSeconds >= (drama.Takes[game.Take] is { } take && take.Line == world.DramaLine ? take.After : 0) + 1.4f)
                {
                    shown = (world.DramaLine, game.Take);
                    await Shoot($"drama_{talk}_{shown.Line}_{shown.Take}");
                }

                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            }

            await Wait(1);
            await Shoot($"drama_{talk}_z");
        }
    }

    // The choice of a tool after the sky has broken: the cards from where the hero stands first, from the side, from before each tool, with one in hand while a friend still chooses, and from far off.
    private async Task ShowChoice()
    {
        int port = options.Port ?? 27984;
        Vector3? goal = null;
        InputButtons buttons = InputButtons.None;
        StoryInput player = new(main.Content, WeaponId.Pole, SkillId.Roll) { Instead = Walk };
        main.Tell(new Shortcut().To(StoryBeat.Breach, WeaponId.Knife), null, options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, player);
        await Wait(1);
        StoryInput friend = new(main.Content, WeaponId.Mallet, SkillId.Riposte) { Instead = _ => default(PlayerInput) };
        GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), "Ben", main.Wardrobe.Shuffle(new Random(30)), null, new Shortcut().To(StoryBeat.Breach, WeaponId.Knife).Hero), friend);
        friend.Client = guest;
        guests.Add(guest);
        WorldView? world = null;

        for (double waited = 0; waited < 150 && world is not { Story: { Objective: ObjectiveId.TakeTool, Shot: ShotId.None }, Self.Action: not PlayerAction.Talk }; waited += 0.25)
        {
            await Wait(0.25);
            world = main.Game?.World;
        }

        if (world?.Self is not { } self)
        {
            GD.PrintErr("The choice never came.");
            return;
        }

        await Wait(1.2);
        await Shoot("choice_first");
        Vector3 start = self.Position;
        PropState[] tools = [.. world.Props.Values.Where(main.Content.Props.IsOffered)];

        foreach (PropState tool in tools)
        {
            await Go(tool.Position + ((start - tool.Position) with { Z = 0 }).Normalized());
            await Shoot($"choice_{tool.Kind}");
        }

        buttons = InputButtons.Reaction;
        await Wait(0.2);
        buttons = InputButtons.None;
        await Wait(1.5);
        await Shoot("choice_taken");
        await Go(tools[0].Position + new Vector3(1, 0, 0));
        await Shoot("choice_other");
        await Go(start + new Vector3(3.5f, 0, 1));
        await Shoot("choice_behind");
        friend.Instead = null;
        await Wait(3);
        await Shoot("choice_over");

        async Task Go(Vector3 place)
        {
            goal = place;
            await Wait(2.2);
        }

        PlayerInput? Walk(PlayerState hero)
            => PlayerInput.From(buttons, goal is { } to && Heading.FlatDistance(to, hero.Position) > 0.25f ? Heading.Flat(to - hero.Position).Normalized() * 0.6f : Vector3.Zero);
    }

    private void Invite(string name, Appearance look, int port, int seed)
    {
        BotInput bot = new(seed) { IsIdle = true };
        rivals.Add(bot);
        GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), name, look, null), bot);
        bot.World = new ClientSight(guest, main.Content);
        guests.Add(guest);
    }

    // A key as the player would press it.
    private async Task Press(StringName action)
    {
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = true });
        await Wait(0.1);
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
        await Wait(0.3);
    }

    private bool Skips(string name)
        => options.Only is { } only && !name.Contains(only, StringComparison.Ordinal);

    private async Task Wait(double seconds)
        => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private async Task Shoot(string name)
    {
        // Without a display there is nothing to see, but what the game costs besides can be measured.
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
        string path = $"{options.Out}/{name}.png";
        Error result = GetViewport().GetTexture().GetImage().SavePng(path);
        GD.Print(result == Error.Ok ? $"Wrote {path}" : $"Could not write {path}: {result}");
    }
}
