namespace Markwardt.LingeringSky;

/// <summary>Takes pictures of the places of the story at many hours, moods and signs, and measures what they cost.</summary>
/// <param name="main">Makes the scenes and the bodies.</param>
/// <param name="options">Where the pictures go, and with <c>name</c> which of them are taken: those whose names begin with it.</param>
[ExcludeFromCodeCoverage]
internal sealed partial class PlaceShots(Main main, LaunchOptions options) : Node
{
    private readonly PlaceBook places = new();
    private readonly string breakName = "break_";
    private readonly string railsName = "rails_";
    private readonly PlaceView[] views =
    [
        new("town_crook", SceneId.Town, 9, new Vector3(-37, 6.6f, -14), new Vector3(-36, 6, -34)) { Hero = new Vector3(-36.6f, 4.7f, -19) },
        new("town_crook_noon", SceneId.Town, 12.5f, new Vector3(-24, 7, -24), new Vector3(-48, 7.4f, -33)) { Hero = new Vector3(-29, 4.7f, -26) },
        new("town_lane", SceneId.Town, 15.5f, new Vector3(-15.4f, 5.7f, -8.4f), new Vector3(6, 1.6f, 2.4f)) { Hero = new Vector3(-11.4f, 3.3f, -6.4f) },
        new("town_landing", SceneId.Town, 10, new Vector3(12, 3.6f, 14), new Vector3(34, 2.6f, 9)) { Hero = new Vector3(17, 1.3f, 12.4f) },
        new("town_planks", SceneId.Town, 8, new Vector3(-12.4f, 5.4f, 57.4f), new Vector3(-38, 4, 50)) { Hero = new Vector3(-18.5f, 2.98f, 54.7f) },
        new("town_mill", SceneId.Town, 15.5f, new Vector3(-60, 25, -78), new Vector3(-77, 23, -99)),
        new("town_above", SceneId.Town, 12, new Vector3(28, 44, 78), new Vector3(-30, 3, -14)),
        new("town_mere", SceneId.Town, 9.5f, new Vector3(66, 5, -1.4f), new Vector3(24, 3.4f, 16)) { Hero = new Vector3(60.6f, 1.95f, 3.6f) },
        new("town_dusk", SceneId.Town, 18.8f, new Vector3(16, 21, 60), new Vector3(-34, 6, -20)) { Fov = 48 },
        new("town_night", SceneId.Town, 22, new Vector3(-33.4f, 6.7f, -19.6f), new Vector3(-41, 9, -40)) { Hero = new Vector3(-35, 4.7f, -24) },
        new("town_reeds", SceneId.Town, 8, new Vector3(-142, 3.2f, 26), new Vector3(-147, 1.6f, 50)) { Hero = new Vector3(-145.8f, 0.7f, 30) },
        new("town_halt", SceneId.Town, 15.5f, new Vector3(88, 5, -14), new Vector3(112, 4.4f, -4)) { Hero = new Vector3(94.4f, 2.95f, -10) },
        new("town_threadside", SceneId.Town, 10, new Vector3(6, 9, -62), new Vector3(0, 6, -84)) { Hero = new Vector3(5.6f, 6.6f, -68) },
        new("town_fair", SceneId.Town, 18.6f, new Vector3(-22, 6.6f, -17), new Vector3(-40, 7, -32)) { Mood = TownMood.Fair, Signs = Signs.NoDoor | Signs.LateReflections | Signs.Rings | Signs.Cracks, Hero = new Vector3(-26, 4.7f, -20.6f) },
        new("town_break", SceneId.Town, 18.9f, new Vector3(32, 5, 13), new Vector3(83, 54, -80)) { Mood = TownMood.Broken, Signs = Signs.Cracks | Signs.Break, Fov = 50 },
        new("town_broken", SceneId.Town, 18.9f, new Vector3(62, 6, 16), new Vector3(100, 30, -46)) { Hero = new Vector3(65, 1.95f, 5), Mood = TownMood.Broken, Signs = Signs.Cracks | Signs.Break, Fov = 60 },
        new("town_folding", SceneId.Town, 18.9f, new Vector3(86, 7.4f, -2), new Vector3(-10, 12, -14)) { Mood = TownMood.Broken, Signs = Signs.Cracks | Signs.Break | Signs.Folding, Fov = 44 },
        new("town_hollow", SceneId.Town, 9, new Vector3(-15.4f, 5.7f, -8.4f), new Vector3(6, 1.6f, 2.4f)) { Mood = TownMood.Hollow, Signs = Signs.NoDoor | Signs.Break | Signs.Folding },
        new("town_woods", SceneId.Town, 12, new Vector3(11, 8.6f, -160), new Vector3(6, 6, -138)),
        new("town_edge", SceneId.Town, 10, new Vector3(-104, 9, -138), new Vector3(-103, 7, -154)) { Hero = new Vector3(-103.6f, 5, -144) },
        new("town_thicket", SceneId.Town, 12, new Vector3(141, 4.6f, -45.4f), new Vector3(140, 2.8f, -51)) { Hero = new Vector3(140, 1.66f, -50.6f) },
        new("town_wood_lane", SceneId.Town, 9.5f, new Vector3(4.2f, 9, -132), new Vector3(8, 8, -150)) { Hero = new Vector3(4.6f, 5.4f, -139) },
        new("town_far_shore", SceneId.Town, 9.5f, new Vector3(50, 5, -70), new Vector3(110, 6, -70)),
        new("town_meadow", SceneId.Town, 9.5f, new Vector3(-118, 6, -20), new Vector3(-150, 4, -40)) { Hero = new Vector3(-121.5f, 4, -22.4f) },
        new("town_willow", SceneId.Town, 9.5f, new Vector3(32.4f, 3.4f, -25), new Vector3(38, 3.4f, -28.25f)) { Hero = new Vector3(35.6f, 1.25f, -25) },
        new("town_willow_under", SceneId.Town, 12, new Vector3(37, 3, -26.6f), new Vector3(38.4f, 5.6f, -29)) { Fov = 75 },
        new("town_hedge", SceneId.Town, 10, new Vector3(-59.6f, 3.4f, 11.4f), new Vector3(-66, 2.2f, 8)),
        new("town_hedge_end", SceneId.Town, 15.5f, new Vector3(-76.4f, 3.7f, 12), new Vector3(-73, 2.4f, 8.4f)),
        new("detail_bakery", SceneId.Town, 10, new Vector3(-26.4f, 5.8f, -13), new Vector3(-30.6f, 5.1f, -14.4f)) { Fov = 66 },
        new("detail_waiting", SceneId.Town, 18.9f, new Vector3(109, 4.7f, -0.6f), new Vector3(101.5f, 4.1f, 1.6f)) { Mood = TownMood.Fair, Fov = 66 },
        new("detail_chandlery", SceneId.Town, 12, new Vector3(-46, 5.4f, 76.6f), new Vector3(-45.4f, 4.6f, 80.4f)) { Fov = 70 },
        new("detail_post", SceneId.Town, 12, new Vector3(-31.9f, 6.5f, -33), new Vector3(-31, 5.6f, -38)) { Fov = 70 },
        new("detail_wash", SceneId.Town, 15.5f, new Vector3(-7.4f, 5.8f, -35.4f), new Vector3(-3.4f, 4.4f, -27)) { Hero = new Vector3(-5.6f, 3.5f, -32) },
        new("detail_bridge", SceneId.Town, 9, new Vector3(18, 4.2f, 15.6f), new Vector3(7, 1.2f, 6)) { Hero = new Vector3(13.4f, 1.31f, 10.6f) },
        new("detail_trestle", SceneId.Town, 17.4f, new Vector3(146, 5.4f, -9), new Vector3(170, 1.6f, 17)) { Fov = 50 },
        new("detail_longwalk", SceneId.Town, 8, new Vector3(88, 4.2f, -9), new Vector3(66, 1.8f, 2)) { Hero = new Vector3(83, 1.92f, -4.8f) },
        new("detail_stalls", SceneId.Town, 12, new Vector3(-33, 6.5f, -26.4f), new Vector3(-40, 5.4f, -33)) { Fov = 52 },
        new("detail_stair", SceneId.Town, 15.5f, new Vector3(-39.4f, 3.8f, 14), new Vector3(-43, 3, 0)) { Hero = new Vector3(-40.2f, 1.75f, 11.8f) },
        new("detail_nodoor", SceneId.Town, 18.2f, new Vector3(-40.4f, 4.1f, 6), new Vector3(-34.6f, 3.4f, 4.6f)) { Signs = Signs.NoDoor, Mood = TownMood.Fair },
        new("detail_door", SceneId.Town, 18.2f, new Vector3(-40.4f, 4.1f, 6), new Vector3(-34.6f, 3.4f, 4.6f)) { Mood = TownMood.Fair },
        new("detail_stream", SceneId.Town, 12, new Vector3(6.6f, 5, -37), new Vector3(-1, 1.8f, -26)) { },
        new("detail_washing", SceneId.Town, 10, new Vector3(-52, 5.4f, -7.6f), new Vector3(-60, 3.6f, -1)) { },
        new("planks_start", SceneId.FoldedPlanks, 9, new Vector3(1.4f, 3.6f, 11), new Vector3(0, 4, -14)) { Mood = TownMood.Hollow, Hero = new Vector3(0, 1.42f, 6) },
        new("planks_middle", SceneId.FoldedPlanks, 9, new Vector3(-1, 12.4f, -46), new Vector3(1, 11, -84)) { Mood = TownMood.Hollow },
        new("planks_above", SceneId.FoldedPlanks, 9, new Vector3(17, 20, 20), new Vector3(-6, 7, -50)) { Mood = TownMood.Hollow },
        new("dry_start", SceneId.DryMere, 10, new Vector3(3, 3.4f, 17), new Vector3(-2, 4, -14)) { Mood = TownMood.Hollow, Hero = new Vector3(1, 0.4f, 11) },
        new("dry_hulk", SceneId.DryMere, 10, new Vector3(2, 5, -44), new Vector3(-14, 4, -66)) { Mood = TownMood.Hollow },
        new("dry_above", SceneId.DryMere, 10, new Vector3(-20, 26, 16), new Vector3(4, 4, -60)) { Mood = TownMood.Hollow },
        new("rise_start", SceneId.LongRise, 11, new Vector3(1.8f, 2.4f, 12), new Vector3(1, 6, -18)) { Mood = TownMood.Hollow, Hero = new Vector3(0.4f, 0.1f, 7) },
        new("rise_mill", SceneId.LongRise, 11, new Vector3(-7.6f, 16.8f, -103.6f), new Vector3(1, 20, -129)) { Mood = TownMood.Hollow, Hero = new Vector3(-5, 14, -108) },
        new("rise_above", SceneId.LongRise, 11, new Vector3(-30, 24, 16), new Vector3(4, 7, -60)) { Mood = TownMood.Hollow },
        new("train_window", SceneId.Train, 0, new Vector3(0, 1.7f, 2), new Vector3(8, 1.6f, -4)) { Mood = TownMood.Void },
        new("train_behind", SceneId.Train, 0, new Vector3(-7, 3.4f, 9), new Vector3(10, -2, -40)) { Mood = TownMood.Void }
    ];

    /// <summary>Takes the pictures.</summary>
    /// <returns>A task that completes with the last one.</returns>
    public async Task Run()
    {
        RenderingServer.ViewportSetMeasureRenderTime(GetViewport().GetViewportRid(), true);
        StorySky sky = main.Views.Sky();
        AddChild(sky);
        Camera3D camera = new() { Current = true, Far = 1400 };
        AddChild(camera);

        PlaceView opening = new(breakName, SceneId.Town, 18.8f, new Vector3(30, 5, 14), new Vector3(82, 46, -76)) { Mood = TownMood.Fair, Signs = Signs.Cracks, Fov = 54 };

        foreach (IGrouping<SceneId, PlaceView> group in views.Append(opening).Append(opening with { Name = railsName }).Concat(Courses()).Concat(Homes()).Concat(Rooms()).Where(view => view.Name.StartsWith(options.Name ?? "", StringComparison.Ordinal)).GroupBy(view => view.Scene))
        {
            ScenePlan plan = places.Plan(group.Key)!;
            long start = Stopwatch.GetTimestamp();
            SceneView scene = main.Views.Scene(plan);
            AddChild(scene);
            double begun = Stopwatch.GetElapsedTime(start).TotalSeconds;

            while (!scene.IsReady)
            {
                await Frame();
            }

            GD.Print($"{group.Key}: ready after {Stopwatch.GetElapsedTime(start).TotalSeconds:0.00} s, of which the first {begun:0.000} s held the game up; {scene.Triangles} triangles");

            if (scene.Failure is { } failure)
            {
                GD.PrintErr(failure.ToString());
            }

            int visit = 0;

            foreach (PlaceView view in group)
            {
                visit++;
                await Take(view, visit, scene, sky, camera);
            }

            if (group.Key == SceneId.Town && (options.Name ?? breakName).StartsWith(breakName, StringComparison.Ordinal))
            {
                await Break(scene, sky);
                camera.MakeCurrent();
            }

            if (group.Key == SceneId.Town && (options.Name ?? railsName).StartsWith(railsName, StringComparison.Ordinal))
            {
                await Leave(scene, sky);
                camera.MakeCurrent();
            }

            scene.QueueFree();
            await Frame();
        }

        // What the last scene leaves behind is let go of before the engine is, which would report it as leaked.
        sky.QueueFree();
        await Frame();
        await Frame();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        await Frame();
    }

    // The airship breaking through the sky, tick by tick as in the story, with a picture every few of them around the moment it does.
    private async Task Break(SceneView scene, StorySky sky)
    {
        ShotCourse course = new ShotBook()[ShotId.SkyBreaks];
        SkyBreak breaking = new();
        CameraRig rig = new(main.Keys, main.Settings);
        AddChild(rig);
        PropView ship = main.Views.Prop(PropKind.Airship);
        AddChild(ship);
        PropState prop = new() { Kind = PropKind.Airship, Position = new Vector3(107, 27, -30), Yaw = 0.25f, Since = course.Reveal };
        (ship.Position, ship.Rotation) = (prop.Position, new Vector3(0, prop.Yaw, 0));
        StoryState state = new() { Scene = SceneId.Town, SceneStart = 1000, Hour = 18.8f, Mood = TownMood.Fair, Signs = Signs.Cracks | Signs.Rings | Signs.LateReflections, Shot = ShotId.SkyBreaks };
        float step = SimTime.Delta;

        for (int tick = 0; tick < course.Length; tick++)
        {
            if (tick == course.Reveal)
            {
                (state.Hour, state.Mood, state.Signs) = (18.9f, TownMood.Broken, Signs.Cracks | Signs.Break);
            }

            rig.Quake = breaking.Quake(breaking.Age(state, tick) ?? 0);
            rig.Take(course.At(tick), step);
            rig.Lens.MakeCurrent();
            scene.Show(state, tick, step, rig.Lens.GlobalPosition);
            sky.Show(state, tick, step, rig.Lens.GlobalPosition);
            ship.Show(prop, state, tick, step);
            await Frame();
            int off = tick - course.Reveal;

            if (off is >= -4 and < 72 ? off % 4 == 0 : tick % 40 == 8)
            {
                await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng($"{options.Out}/{breakName}{tick:000}.png");
                GD.Print($"{breakName}{tick:000}: {RenderingServer.ViewportGetMeasuredRenderTimeGpu(GetViewport().GetViewportRid()):0.0} ms on the graphics card");
            }
        }

        ship.QueueFree();
        rig.QueueFree();
    }

    // The train running off the end of the rails and out of the world, tick by tick as in the story.
    private async Task Leave(SceneView scene, StorySky sky)
    {
        ShotBook shots = new();
        TrainRun run = places.Departure;
        CameraRig rig = new(main.Keys, main.Settings);
        AddChild(rig);
        (PropState State, PropView View)[] train = [.. new[] { (PropKind.Engine, 0), (PropKind.Car, 0), (PropKind.Car, 1) }.Select(part => (new PropState { Kind = part.Item1, Variant = part.Item2 }, main.Views.Prop(part.Item1)))];
        Array.ForEach(train, part => AddChild(part.View));
        StoryState state = new() { Scene = SceneId.Town, SceneStart = 2000, Hour = 13, Mood = TownMood.Hollow, Signs = Signs.NoDoor | Signs.Break | Signs.MillStopped | Signs.Gauges | Signs.Folding | Signs.EngineLit | Signs.TrainAway };
        int tick = 0;

        foreach (ShotId id in new[] { ShotId.Leaving })
        {
            ShotCourse course = shots[id];
            (state.Shot, state.ShotStart) = (id, tick);

            for (int gone = 0; gone < course.Length; gone++, tick++)
            {
                (state.Hour, state.Mood) = id == ShotId.Away || (id == ShotId.ThinAir && gone >= course.Reveal) ? (0, TownMood.Void) : (state.Hour, state.Mood);
                ShotKey key = course.At(gone);
                Transform3D from = run.At(tick * SimTime.Delta);
                rig.Take(gone >= course.FollowsFrom ? key with { Eye = from * key.Eye, Look = from * key.Look } : key, SimTime.Delta);
                rig.Lens.MakeCurrent();
                scene.Show(state, tick, SimTime.Delta, rig.Lens.GlobalPosition);
                sky.Show(state, tick, SimTime.Delta, rig.Lens.GlobalPosition);
                Array.ForEach(train, part => part.View.Show(part.State, state, tick, SimTime.Delta));
                await Frame();

                if (gone % 30 == 0 && (id != ShotId.Leaving || gone >= 510))
                {
                    await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
                    GetViewport().GetTexture().GetImage().SavePng($"{options.Out}/{railsName}{tick:0000}_{id}{gone:000}.png");
                    GD.Print($"{railsName}{tick:0000}: {RenderingServer.ViewportGetMeasuredRenderTimeGpu(GetViewport().GetViewportRid()):0.0} ms on the graphics card");
                }
            }
        }

        Array.ForEach(train, part => part.View.QueueFree());
        rig.QueueFree();
    }

    // What the camera sees on the courses it takes by itself, at the beginning, at every turn and at the end. Those that follow a thing are left to a story that is played.
    private IEnumerable<PlaceView> Courses()
    {
        foreach ((ShotId id, ShotCourse course) in new ShotBook().All.Where(shot => shot.Value.Follows == PropKind.None))
        {
            (SceneId scene, float hour, TownMood mood, Signs signs) = id switch
            {
                ShotId.Arrival => (SceneId.Town, 6.6f, TownMood.Ordinary, Signs.NoDoor),
                ShotId.BoxPlays => (SceneId.Town, 18.8f, TownMood.Ordinary, Signs.NoDoor),
                ShotId.Mill => (SceneId.Town, 10, TownMood.Ordinary, Signs.NoDoor),
                ShotId.Raft => (SceneId.Town, 12.5f, TownMood.Ordinary, Signs.NoDoor),
                ShotId.SkyCracks => (SceneId.Town, 18.6f, TownMood.Fair, Signs.NoDoor | Signs.Cracks),
                ShotId.EndOfPlanks => (SceneId.FoldedPlanks, 9, TownMood.Hollow, Signs.None),
                ShotId.Boathouse => (SceneId.DryMere, 9, TownMood.Hollow, Signs.None),
                ShotId.MillTop => (SceneId.LongRise, 9, TownMood.Hollow, Signs.None),
                ShotId.Waking or ShotId.Engine or ShotId.MagpieComes or ShotId.MagpieFlees or ShotId.Whistle => (SceneId.Town, 7, TownMood.Hollow, Signs.NoDoor | Signs.Break | Signs.Folding),
                _ => (SceneId.Town, 18.9f, TownMood.Broken, Signs.NoDoor | Signs.Cracks | Signs.Break)
            };

            for (int index = 0; index < course.Keys.Count; index++)
            {
                ShotKey key = course.Keys[index];
                yield return new PlaceView($"shot_{id}_{index}", scene, hour, key.Eye, key.Look) { Mood = mood, Signs = signs, Fov = key.Angle };
            }
        }
    }

    // Every home as somebody sees it who comes along the lane, from nearby, from above and from behind.
    private IEnumerable<PlaceView> Homes()
    {
        foreach (Building house in places.Plan(SceneId.Town)!.Buildings.Where(house => house.Home is not null))
        {
            Ground ground = places.Ground(SceneId.Town);
            float far = 5.6f + (house.Half.X * 0.6f) + (house.Eaves * 0.35f);
            Vector3 target = house.Set(0, (house.Eaves + (house.Pitch * 0.4f)) * 0.5f, house.Half.Y);

            // Whoever looks stands where nothing is in the way, near or far.
            Vector3 eye = new[] { 1, 0.86f, 0.72f, 0.6f, 0.5f, 0.4f }
                .SelectMany(_ => new[] { 0.42f, -0.42f, 0.15f, -0.15f, 0.7f, -0.7f }, (share, aside) => house.Set(far * share * aside, 0, house.Half.Y + (far * share)))
                .Select(place => place with { Y = MathF.Max(MathF.Max(ground.Floor(place with { Y = house.Place.Y + 1 }, 0.5f), house.Place.Y - 1), 0.4f) + 1.75f })
                .OrderByDescending(place => new[] { -0.8f, 0, 0.8f }.Sum(aside => ground.Sight(place, house.Set(aside * house.Half.X, 1.4f, house.Half.Y + 0.7f), 0.12f)) - (ground.Ceiling(place, 0) < place.Y + 3 ? 1 : 0) - (ground.Holds(place, 1.1f) ? 1.5f : 0))
                .First();
            yield return new PlaceView($"home_{house.Number:00}", SceneId.Town, 11, eye, target) { Fov = 66 };
            yield return new PlaceView($"homenear_{house.Number:00}", SceneId.Town, 12, house.Set(0.6f, 1.9f, house.Half.Y + 4.6f), house.Set(0, 1.5f, 0)) { Fov = 74 };

            foreach (int side in new[] { -1, 1 })
            {
                Vector3 beside = house.Set(side * (house.Half.X + 5.4f), 2.3f, 2.4f);
                yield return new PlaceView($"home{(side < 0 ? "left" : "right")}_{house.Number:00}", SceneId.Town, 12, beside with { Y = MathF.Max(beside.Y, ground.Floor(beside, 2) + 1.7f) }, house.Set(side * house.Half.X * 0.6f, 1.6f, 0.4f)) { Fov = 70 };
            }

            yield return new PlaceView($"homeover_{house.Number:00}", SceneId.Town, 11, house.Set(-9, house.Eaves + house.Pitch + 3.5f, 9), house.Set(0, house.Eaves * 0.6f, 0)) { Fov = 58 };
            yield return new PlaceView($"homeback_{house.Number:00}", SceneId.Town, 15, house.Set(8, house.Eaves + house.Pitch + 2, -10), house.Set(0, house.Eaves * 0.6f, 0)) { Fov = 58 };
        }
    }

    // Every room one can go into, from its four corners by day and from two of them at dusk, close enough to see whether things stand and hang where they should.
    private IEnumerable<PlaceView> Rooms()
    {
        foreach (SceneId scene in new[] { SceneId.Town, SceneId.FoldedPlanks, SceneId.DryMere })
        {
            foreach (Building house in places.Plan(scene)!.Buildings.Where(house => house.IsHollow))
            {
                Vector2 half = house.Half - new Vector2(0.45f, 0.45f);
                float high = MathF.Min(house.Room, house.Eaves) - 0.7f;

                foreach ((string name, int x, int z) in new[] { ("a", -1, 1), ("b", 1, 1), ("c", -1, -1), ("d", 1, -1) })
                {
                    PlaceView view = new($"room_{(scene == SceneId.FoldedPlanks ? "Folded" : "")}{house.Use}_{name}", scene, 11, house.Set(x * half.X, high, z * half.Y), house.Set(-x * half.X * 0.3f, 0.9f, -z * half.Y * 0.6f)) { Fov = 72 };
                    yield return view;

                    if (z > 0)
                    {
                        yield return view with { Name = $"{view.Name}_dusk", Hour = 18.8f };
                    }
                }
            }
        }

        Fixture hulk = places.Plan(SceneId.Town)!.Fixtures.First(fixture => fixture.Kind == FixtureKind.Hulk);
        yield return new PlaceView("room_Hulk_a", SceneId.Town, 11, hulk.At(2.2f, 3.4f, -5.4f), hulk.At(-0.8f, 2.4f, -8.8f)) { Fov = 72 };
        yield return new PlaceView("room_Hulk_b", SceneId.Town, 18.8f, hulk.At(-2.2f, 3.4f, -5.4f), hulk.At(0.8f, 2.4f, -8.8f)) { Fov = 72 };
        Fixture mill = places.Plan(SceneId.Town)!.Fixtures.First(fixture => fixture.Kind == FixtureKind.Windmill);
        yield return new PlaceView("room_Mill_a", SceneId.Town, 11, mill.At(0, 2, 3.4f), mill.At(0, 1.8f, 0)) { Fov = 80 };
        yield return new PlaceView("room_Mill_b", SceneId.Town, 11, mill.At(-2.8f, 2.6f, -1.6f), mill.At(1, 1.2f, 1.2f)) { Fov = 80 };
        yield return new PlaceView("room_Train_a", SceneId.Train, 0, new Vector3(0, 2.1f, 6), new Vector3(0, 1.2f, -4)) { Mood = TownMood.Void, Fov = 72 };
        yield return new PlaceView("room_Train_b", SceneId.Train, 0, new Vector3(0, 2.1f, -6), new Vector3(0, 1.2f, 4)) { Mood = TownMood.Void, Fov = 72 };
    }

    private async Task Take(PlaceView view, int visit, SceneView scene, StorySky sky, Camera3D camera)
    {
        StoryState state = new() { Hour = view.Hour, Mood = view.Mood, Signs = view.Signs, Scene = view.Scene, SceneStart = visit };
        camera.Fov = view.Fov;
        camera.LookAtFromPosition(view.Eye, view.Target, Vector3.Up);
        PlayerView? hero = null;

        if (view.Hero is { } place)
        {
            hero = main.Views.Player(true);
            AddChild(hero);
            hero.Show(new PlayerState { Grounded = true }, place, Heading.Of(view.Target - place), 0, main.Wardrobe.Starter, "", 0);
        }

        float tick = 600;
        int frames = 0;
        long start = Stopwatch.GetTimestamp();

        for (int frame = 0; frame < 40; frame++)
        {
            float step = (float)GetProcessDeltaTime();
            tick += step * SimTime.TicksPerSecond;
            scene.Show(state, tick, step, view.Eye);
            sky.Show(state, tick, step, view.Eye);
            hero?.Show(new PlayerState { Grounded = true }, view.Hero ?? Vector3.Zero, Heading.Of(view.Target - (view.Hero ?? Vector3.Zero)), tick, main.Wardrobe.Starter, "", step);
            await Frame();
            frames += frame >= 10 ? 1 : 0;
            start = frame == 9 ? Stopwatch.GetTimestamp() : start;
        }

        double seconds = Stopwatch.GetElapsedTime(start).TotalSeconds;
        await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{options.Out}/{view.Name}.png");
        GD.Print($"{view.Name}: {RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame)} draw calls, {RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame)} triangles, {frames / seconds:0} fps, {RenderingServer.ViewportGetMeasuredRenderTimeGpu(GetViewport().GetViewportRid()):0.0} ms on the graphics card, {RenderingServer.ViewportGetMeasuredRenderTimeCpu(GetViewport().GetViewportRid()):0.0} ms on the processor");
        hero?.QueueFree();
    }

    private async Task Frame()
        => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
}
