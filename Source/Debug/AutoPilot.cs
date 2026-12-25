namespace Markwardt.ActionSim;

/// <summary>Plays scripted scenarios and writes pictures of them, to check the game without hands or a display.</summary>
/// <param name="main">The game.</param>
/// <param name="options">The launch options.</param>
[ExcludeFromCodeCoverage]
internal sealed partial class AutoPilot(Main main, LaunchOptions options) : Node
{
    private readonly List<Action<float>> showing = [];
    private readonly List<GameClient> guests = [];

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

                case "moves":
                    await ShowMoves();
                    break;

                case "monsters":
                    await ShowMonsters();
                    break;

                case "menu":
                    await ShowMenu();
                    break;

                case "match":
                    await PlayMatch();
                    break;

                case "magic":
                    await ShowMagic();
                    break;

                case "join":
                    await JoinMatch();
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

    // Heroes of many looks in the middle of a few actions and in every form, and then the wardrobe itself: every outfit, every way to wear the hair and every face, seen from close by.
    private async Task ShowGallery()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(new Atmosphere(main.Kit));
        stage.AddChild(new ArenaView(main.Kit));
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
            await ShowRow(stage, camera, $"gallery_outfits{first / 6}", [.. Enumerable.Range(first, Math.Min(6, wardrobe.Outfits.Count - first)).Select(outfit => wardrobe.Pick(wardrobe.Pick(plain, LookPart.Outfit, outfit), LookPart.Body, outfit))], false);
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

    // A row of heroes standing at ease, seen from the front and from behind, or from close by for their heads.
    private async Task ShowRow(Node3D stage, Camera3D camera, string name, Appearance[] looks, bool isClose)
    {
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

        foreach ((string name, FormId form, float pace, bool isWoman) in new[] { ("run", FormId.Base, 7.2f, false), ("run_woman", FormId.Base, 7.2f, true), ("jog", FormId.Base, 3.4f, false), ("run_ember", FormId.Ember, 8.6f, false) })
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
            ("guard", PlayerAction.Guard, FormId.Base, 0, Tuning.GuardTicks, true),
            ("guard_ember", PlayerAction.Guard, FormId.Ember, 0, Tuning.GuardTicks, true),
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

    // An empty stage seen without perspective, on which film strips are shown.
    private (Node3D Stage, Camera3D Camera) Backdrop()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(new Atmosphere(main.Kit));
        Camera3D camera = new() { Projection = Camera3D.ProjectionType.Orthogonal, Size = 6.2f, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 2.75f, 20), new Vector3(0, 2.75f, 0), Vector3.Up);
        return (stage, camera);
    }

    // Seven moments of a movement, each played up to its share of the whole by whoever knows how.
    private async Task ShowStrip<TView>(Node3D stage, string name, Func<TView> make, Action<TView, Vector3, float, float> act)
        where TView : Node3D
    {
        Node3D strip = new();
        stage.AddChild(strip);
        int count = 7;

        for (int index = 0; index < count * 2; index++)
        {
            bool isSide = index < count;
            Vector3 place = new((index % count * 1.5f) - 4.65f, isSide ? 3 : 0, 0);
            TView view = make();
            strip.AddChild(view);
            act(view, place, isSide ? MathF.PI * 0.5f : 0.35f, index % count / (count - 1f));
            strip.AddChild(new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(1.4f, 0.012f, 0.012f) }, MaterialOverride = main.Kit.Coat(new Color(0.2f, 0.2f, 0.3f)), Position = place + new Vector3(0, -0.01f, 0) });
        }

        await Wait(0.15);
        await Shoot(name);
        stage.RemoveChild(strip);
        strip.QueueFree();
    }

    // Every kind of monster, at rest and in the middle of an attack, and then the humanoid ones walking, struck and in each of their attacks from beginning to end.
    private async Task ShowMonsters()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(new Atmosphere(main.Kit));
        stage.AddChild(new ArenaView(main.Kit));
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
        (Node3D backdrop, Camera3D _) = Backdrop();

        foreach (EnemyKind kind in new[] { EnemyKind.Lancer, EnemyKind.Regent })
        {
            EnemyDefinition foe = main.Content.Enemies[kind];
            string name = $"monsters_{kind.ToString().ToLowerInvariant()}";

            await ShowStrip(backdrop, $"{name}_walk", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
            {
                Vector3 step = Heading.Forward(yaw) * foe.Speed * SimTime.Delta;

                for (int index = 60 + (int)(share * 60); index >= 0; index--)
                {
                    view.Show(new EnemyState { Kind = kind, Action = EnemyAction.Roam }, place - (step * index), yaw, 0, SimTime.Delta);
                }
            });

            await ShowStrip(backdrop, $"{name}_struck", () => main.Views.Enemy(kind), (view, place, yaw, share) =>
            {
                for (int tick = -12; tick <= (int)(share * 47); tick++)
                {
                    view.Show(new EnemyState { Kind = kind, Action = tick < 0 ? EnemyAction.Roam : EnemyAction.Stagger, ActionEnd = 48 }, place, yaw, tick, SimTime.Delta);
                }
            });

            for (int index = 0; index < foe.Attacks.Count; index++)
            {
                EnemyAttackDefinition attack = foe.Attacks[index];
                int place = index;

                await ShowStrip(backdrop, $"{name}_{attack.Name.ToLowerInvariant()}", () => main.Views.Enemy(kind), (view, spot, yaw, share) =>
                {
                    for (int tick = 0; tick <= (int)(share * (attack.Duration - 1)); tick++)
                    {
                        (EnemyAction action, int start, int end) = tick < attack.Windup ? (EnemyAction.Windup, 0, attack.Windup) : tick < attack.Windup + attack.Strike ? (EnemyAction.Strike, attack.Windup, attack.Windup + attack.Strike) : (EnemyAction.Recover, attack.Windup + attack.Strike, attack.Duration);
                        view.Show(new EnemyState { Kind = kind, Action = action, Attack = place, ActionStart = start, ActionEnd = end }, spot, yaw, tick, SimTime.Delta);
                    }
                });
            }
        }
    }

    // The title screen and each of its pages, with a match hosted beside it so that the list of matches has something in it.
    private async Task ShowMenu()
    {
        using ServerRunner? other = main.Matchmaker.Serve("Mira's match", main.Settings.Port, 7, out string _);
        main.ShowMenu("");
        await Wait(1.2);
        await Shoot("menu_title");

        foreach (MenuTab tab in Enum.GetValues<MenuTab>())
        {
            main.Menu?.Open(tab);
            await Wait(tab is MenuTab.Join or MenuTab.Hero ? 1.6 : 0.4);
            await Shoot($"menu_{tab.ToString().ToLowerInvariant()}");

            if (tab == MenuTab.Hero && main.Menu is { } menu)
            {
                await Dress(menu);
            }
        }
    }

    // A few choices made on the page of the hero the way a player makes them. The scenario runs on the player's own settings, so their hero is put back afterwards.
    private async Task Dress(MenuScreen menu)
    {
        Appearance before = main.Settings.Look;
        LookPicker Line(string label)
            => Lines(menu).First(line => line.Label.Trim() == label);
        Line("Body").Step(1);
        Line("Hair and headwear").Pick(14);
        Line("Outfit").Pick(2);
        Line("Robe").Pick((int)Dye.Teal);
        Line("Outfit").GrabFocus();
        await Wait(1.6);
        await Shoot("menu_hero_outfit");
        Line("Hair and headwear").Pick(4);
        Line("Hair color").Pick(10);
        Line("Eyes").Pick(7);
        Line("Face").Pick(4);
        Line("Face").GrabFocus();
        await Wait(1.6);
        await Shoot("menu_hero_face");
        main.Settings.Look = before;
        menu.Open(MenuTab.Hero);
    }

    private IEnumerable<LookPicker> Lines(Node node)
        => node.GetChildren().SelectMany(child => child is LookPicker line ? [line] : Lines(child));

    // A whole match played by bots: the one whose picture is shown hosts, the others join it over the loopback.
    private async Task PlayMatch()
    {
        BotInput bot = new(3);
        int port = options.Port ?? 27981;
        main.Host(options.Name ?? "Ava", options.Look ?? main.Wardrobe.Starter, port, (uint)(options.Seed ?? 11), bot);
        string[] names = ["Ben", "Cyd", "Dee"];

        // Whoever enters first leads the match, and that should be the one who hosts it.
        await Wait(0.7);

        for (int index = 0; index < Math.Clamp(options.Bots ?? 1, 0, 3); index++)
        {
            Invite(names[index], main.Wardrobe.Shuffle(new Random(index + 20)), port, index + 20);
        }

        await Wait(2);
        await Shoot("match_lobby");
        main.Game?.Client.Start();
        int seconds = options.Seconds ?? 40;
        double pause = Math.Max(4, seconds / 14.0);
        HashSet<int> seen = [];

        for (int shot = 0; shot * pause < seconds && !IsOver; shot++)
        {
            // In steps, since the results may be up for less time than a long match pauses between its pictures.
            for (double waited = 0; waited < pause && !IsOver; waited++)
            {
                await Wait(Math.Min(1, pause - waited));
            }

            await Shoot($"match_{shot:00}");

            // Every round is worth a picture of its own, whenever the regular ones fall.
            if (main.Game is { } running && running.World.Match.Phase == MatchPhase.Fight && seen.Add(running.World.Match.Round))
            {
                await Wait(2.5);
                await Shoot($"match_round{running.World.Match.Round}");
            }
        }

        if (main.Game?.World.Match.Phase == MatchPhase.Results)
        {
            await Wait(2);
            await Shoot("match_results");
        }

        GD.Print(main.Game is { } game ? $"Match: phase {game.World.Match.Phase}, round {game.World.Match.Round}, ping {game.Client.Stats.Ping:0} ms, corrections {game.Client.Prediction?.Corrections} over {game.Client.Prediction?.Drift:0.0} m" : "The match closed early.");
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
        main.Join(options.Join ?? "127.0.0.1", options.Name ?? "Zed", options.Look ?? main.Wardrobe.Shuffle(new Random(9)), bot);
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

    private void Invite(string name, Appearance look, int port, int seed)
    {
        BotInput bot = new(seed);
        GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), name, look, null), bot);
        bot.World = new ClientSight(guest, main.Content);
        guests.Add(guest);
    }

    private async Task Wait(double seconds)
        => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private async Task Shoot(string name)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
        string path = $"{options.Out}/{name}.png";
        Error result = GetViewport().GetTexture().GetImage().SavePng(path);
        GD.Print(result == Error.Ok ? $"Wrote {path}" : $"Could not write {path}: {result}");
    }
}
