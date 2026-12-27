namespace Markwardt.LingeringSky;

/// <summary>Takes pictures of every set piece and every prop on a plain ground, in all their stages, with a hero beside the large ones for scale and with strips of film of whatever moves.</summary>
/// <param name="main">The game.</param>
/// <param name="options">The launch options, whose name picks the pictures whose names begin with it.</param>
/// <param name="wait">Waits for a number of seconds.</param>
[ExcludeFromCodeCoverage]
internal sealed class PieceShots(Main main, LaunchOptions options, Func<double, Task> wait)
{
    private readonly Node3D stage = new();
    private readonly MeshInstance3D ground = new() { Scale = new Vector3(400, 1, 400), Position = new Vector3(0, -0.02f, 0) };
    private readonly Camera3D camera = new() { Fov = 34, Current = true };
    private readonly SetPieceMaker pieces = new(main.Kit, new UiKit());
    private readonly PropMaker props = new(main.Kit, new UiKit());
    private readonly string wanted = options.Name ?? "";

    /// <summary>Takes the pictures.</summary>
    /// <returns>The task that ends with the last one.</returns>
    public async Task Run()
    {
        main.AddChild(stage);
        stage.AddChild(main.Views.Dusk());
        stage.AddChild(camera);
        ground.Mesh = main.Kit.Disc;
        ground.MaterialOverride = main.Kit.Coat(new Color(0.63f, 0.62f, 0.5f), 0, 0, 0.3f);
        stage.AddChild(ground);
        await Mill();
        await Train();
        await Boats();
        await Sky();
        await Departure();
        await Halt();
        await Small();
        await Lights();
        await Changes();
        await Dreams();
    }

    private async Task Mill()
    {
        Fixture mill = new(FixtureKind.Windmill, Vector3.Zero);
        Fixture gears = new(FixtureKind.Gears, new Vector3(0, 0.12f, 0));
        StoryState state = new() { Scene = SceneId.Town };
        await Look("mill", [mill, gears], state, new Vector3(4.2f, 0, 7.5f),
            ("front", new Vector3(6, 4.5f, 34), new Vector3(0, 8, 0), 38),
            ("side", new Vector3(30, 6, 14), new Vector3(0, 7.6f, 0), 38),
            ("back", new Vector3(-20, 9, -26), new Vector3(0, 7.4f, 0), 38),
            ("foot", new Vector3(6.5f, 2.2f, 13), new Vector3(0.6f, 2.6f, 2), 44),
            ("cap", new Vector3(7, 9, 19), new Vector3(0, 11.5f, 2), 34),
            ("door", new Vector3(0.6f, 1.7f, 8.2f), new Vector3(0, 1.8f, 0), 50),
            ("inside", new Vector3(1.6f, 1.7f, 2.9f), new Vector3(-0.6f, 2.1f, -1), 72),
            ("works", new Vector3(2.6f, 1.6f, 1.6f), new Vector3(0, 3.7f, 0), 62));
        await Look("gears", [gears], state, new Vector3(2, 0, 1.4f), ("near", new Vector3(3.4f, 2.4f, 5), new Vector3(0.4f, 2.4f, 0), 58));
        await Look("sail", [new Fixture(FixtureKind.Sail, new Vector3(0, 6, 0)) { IsDistant = true }], state, null, ("near", new Vector3(3, 5, 17), new Vector3(0, 6, 0), 34));
    }

    private async Task Train()
    {
        (string, Vector3, Vector3, float)[] sides =
        [
            ("front", new Vector3(7, 2.6f, 11), new Vector3(0, 1.9f, 0.6f), 40),
            ("side", new Vector3(13.5f, 2.4f, 0), new Vector3(0, 1.9f, 0), 42),
            ("back", new Vector3(-6.5f, 3.4f, -11), new Vector3(0, 1.9f, -0.6f), 40),
            ("nose", new Vector3(1.6f, 2.1f, 9.6f), new Vector3(0, 2.1f, 3), 42),
            ("above", new Vector3(-7, 9, 8), new Vector3(0, 1.6f, 0), 38),
            ("close", new Vector3(4.6f, 2.4f, 1.2f), new Vector3(0, 2, -0.6f), 56)
        ];
        StoryState old = new() { Scene = SceneId.Town };
        await Look("engine", [new Fixture(FixtureKind.Engine, Vector3.Zero)], old, new Vector3(2.4f, 0, 3.6f), [.. sides, ("cab", new Vector3(3.2f, 2.6f, -3.6f), new Vector3(0, 1.9f, -2.8f), 56), ("inside", new Vector3(0.7f, 2.7f, -4.2f), new Vector3(-0.1f, 2, -1.8f), 66)]);
        StoryState lit = new() { Scene = SceneId.Town, Signs = Signs.EngineLit, TrainColor = 2, TrainName = 3, Beat = StoryBeat.Departure };
        await Look("lit", [new Fixture(FixtureKind.Engine, Vector3.Zero)], lit, new Vector3(2.4f, 0, 3.6f), sides);
        await Look("coach", [new Fixture(FixtureKind.Car, Vector3.Zero)], old, new Vector3(2.4f, 0, 3.6f), sides);
        await Look("van", [new Fixture(FixtureKind.Car, Vector3.Zero, 0, 1, 1)], old, new Vector3(2.4f, 0, 3.6f), sides);

        for (int color = 0; color <= 6; color++)
        {
            StoryState state = new() { Scene = SceneId.Town, Signs = color == 0 ? Signs.None : Signs.EngineLit, TrainColor = color, TrainName = color, Beat = StoryBeat.Departure };
            await Look($"train{color}", [new Fixture(FixtureKind.Engine, new Vector3(0, 0, 10)), new Fixture(FixtureKind.Car, Vector3.Zero), new Fixture(FixtureKind.Car, new Vector3(0, 0, -10), 0, 1, 1)], state, new Vector3(3, 0, 12), ("whole", new Vector3(19, 5, 21), new Vector3(0, 1.4f, 2), 36), ("name", new Vector3(4.8f, 2.5f, 11.4f), new Vector3(1, 2.05f, 10.7f), 36));
        }
    }

    private async Task Boats()
    {
        StoryState day = new() { Scene = SceneId.Town };
        await Look("hulk", [new Fixture(FixtureKind.Hulk, Vector3.Zero)], day, new Vector3(1.4f, 1.5f, -2.6f),
            ("front", new Vector3(16, 6.5f, 17), new Vector3(0, 2.6f, 1), 40),
            ("side", new Vector3(24, 5, 0), new Vector3(0, 3, 0.6f), 42),
            ("back", new Vector3(-14, 7.5f, -18), new Vector3(0, 2.6f, 0), 40),
            ("deck", new Vector3(1.6f, 3.6f, 5.6f), new Vector3(0, 2.7f, -8), 52),
            ("den", new Vector3(0.6f, 2.9f, -4.7f), new Vector3(-0.1f, 2.5f, -9), 66),
            ("shelf", new Vector3(0.3f, 3.1f, -6.9f), new Vector3(0, 2.75f, -9), 60));
        await Look("raft", [new Fixture(FixtureKind.Raft, new Vector3(0, 0.55f, 0))], day, new Vector3(0.4f, 0.55f, 0.4f), ("near", new Vector3(4.4f, 3, 5.6f), new Vector3(0, 0.6f, 0), 42));
        await Look("boat", [new Fixture(FixtureKind.Boat, Vector3.Zero)], day, new Vector3(-1.4f, 0, 1.4f), ("near", new Vector3(4.4f, 2.4f, 4.4f), new Vector3(0, 0.7f, 0), 40));
        await Look("wreck", [new Fixture(FixtureKind.Wreck, Vector3.Zero)], day, new Vector3(-1.4f, 0, 1.4f), ("near", new Vector3(4.4f, 2.4f, 4.4f), new Vector3(0, 0.4f, 0), 40));
    }

    private async Task Sky()
    {
        StoryState evening = new() { Scene = SceneId.Town, Hour = 19, Mood = TownMood.Broken };
        await Use("airship", new PropState { Kind = PropKind.Airship, Position = new Vector3(0, 16, 0), Stage = 1 }, evening, 500, new Vector3(3, 0, 20),
            ("front", new Vector3(17, 9, 36), new Vector3(0, 18, 1), 46),
            ("side", new Vector3(44, 14, 4), new Vector3(0, 18, 0), 44),
            ("back", new Vector3(-24, 24, -30), new Vector3(0, 18, 0), 46),
            ("below", new Vector3(5, 1.7f, 23), new Vector3(0, 15, 2), 70),
            ("hull", new Vector3(13, 17, 14), new Vector3(0, 16, 3), 50),
            ("stern", new Vector3(12, 18, -13), new Vector3(0, 16, -5), 50));
        await Film("airship_arrives", new PropState { Kind = PropKind.Airship, Position = new Vector3(0, 27, 0), Yaw = 0.25f }, evening, [5, 40, 90, 150, 210, 290, 380, 480], new Vector3(8, 6, 46), new Vector3(-6, 30, -8), 62);
        await Film("airship_leaves", new PropState { Kind = PropKind.Airship, Position = new Vector3(0, 27, 0), Yaw = 0.25f, Stage = 2 }, evening, [0, 60, 120, 180, 260, 340, 420, 500], new Vector3(8, 6, 46), new Vector3(0, 34, -4), 62);
    }

    private async Task Departure()
    {
        StoryState story = new() { Scene = SceneId.Town, Hour = 19, TrainColor = 3, TrainName = 1, Beat = StoryBeat.Departure, Signs = Signs.EngineLit | Signs.TrainAway };
        TrainRun run = new LullmerePlan().Departure;
        Vector3 start = run.At(0).Origin;
        Vector3 end = run.At(run.RailTime).Origin;
        Vector3 way = run.At(run.RailTime).Basis.Z;
        Vector3 aside = run.At(run.RailTime).Basis.X;
        PropState engine = new() { Kind = PropKind.Engine, Position = start };
        PropState coach = new() { Kind = PropKind.Car, Position = start };
        PropState van = new() { Kind = PropKind.Car, Variant = 1, Position = start };
        int leaves = (int)(run.RailTime / SimTime.Delta);
        ground.Position = new Vector3(0, start.Y - 0.02f, 0);
        Transform3D platform = run.At(0);
        await Film("train_departs", engine, story, [0, 150, 220, 270, 310, 350, 390, 440], platform * new Vector3(-15, 4.4f, 21), platform * new Vector3(4, 2.2f, 8), 76, coach, van);
        await Film("train_sparks", engine, story, [leaves - 30, leaves + 30, leaves + 80, leaves + 100, leaves + 130, leaves + 170, leaves + 230, leaves + 300], end + (way * 40) + (aside * 26) + new Vector3(0, 3, 0), end + (way * 26) + new Vector3(0, 1, 0), 60, coach, van);
        ground.Position = new Vector3(0, -0.02f, 0);
    }

    private async Task Halt()
    {
        StoryState day = new() { Scene = SceneId.Town, Hour = 16.3f };
        await Look("tower", [new Fixture(FixtureKind.WaterTower, Vector3.Zero)], day, new Vector3(0.9f, 0, 1.2f),
            ("front", new Vector3(8, 3, 18), new Vector3(0, 4.4f, 0), 38),
            ("side", new Vector3(-16, 6, 10), new Vector3(0, 4.4f, 0), 38),
            ("shop", new Vector3(3.2f, 1.9f, 7), new Vector3(0, 2.3f, 0), 50),
            ("under", new Vector3(1.2f, 1.6f, 3.4f), new Vector3(-0.4f, 2.5f, -1.6f), 66));
        await Look("clock", [new Fixture(FixtureKind.Clock, Vector3.Zero)], day, new Vector3(-0.9f, 0, 0.4f), ("whole", new Vector3(1.6f, 1.8f, 5.6f), new Vector3(0, 1.75f, 0), 42), ("dial", new Vector3(0.5f, 2.5f, 1.9f), new Vector3(0, 2.8f, 0), 40));
        StoryState way = new() { Scene = SceneId.Train, TrainColor = 2 };
        await Look("cabin", [new Fixture(FixtureKind.Cabin, Vector3.Zero)], way, new Vector3(0.5f, 0, -2.2f),
            ("ahead", new Vector3(0, 1.9f, 5.8f), new Vector3(0, 1.35f, -3), 66),
            ("back", new Vector3(-0.2f, 1.9f, -5.8f), new Vector3(0, 1.3f, 3), 66),
            ("left", new Vector3(1.7f, 1.7f, 0.9f), new Vector3(-2, 1.1f, -0.4f), 74),
            ("right", new Vector3(-1.7f, 1.7f, -0.2f), new Vector3(2, 1.2f, -2), 74),
            ("hook", new Vector3(0.9f, 1.5f, 2.6f), new Vector3(0, 2.8f, 0.2f), 60));
    }

    private async Task Small()
    {
        StoryState day = new() { Scene = SceneId.Town };
        await Group("small_food", day, 300, new Vector3(0, 1.1f, 2.5f), new Vector3(0, 0.12f, 0), 38, (new() { Kind = PropKind.Basket, Position = new Vector3(-0.95f, 0, 0) }, 0.2f), (new() { Kind = PropKind.Loaf, Position = new Vector3(-0.3f, 0, 0.25f) }, 0.3f), (new() { Kind = PropKind.Tray, Position = new Vector3(0.25f, 0, -0.2f) }, 0.1f), (new() { Kind = PropKind.Food, Position = new Vector3(0.95f, 0, 0.1f) }, -0.3f));
        await Group("small_goods", day, 300, new Vector3(0, 1.1f, 2.5f), new Vector3(0, 0.14f, 0), 38, (new() { Kind = PropKind.Parcel, Position = new Vector3(-0.9f, 0, 0) }, 0.3f), (new() { Kind = PropKind.ToolBag, Position = new Vector3(0, 0, 0) }, 0.2f), (new() { Kind = PropKind.LampGlass, Position = new Vector3(0.9f, 0, 0) }, -0.2f));
        await Group("small_tools", day, 300, new Vector3(0, 1.7f, 2.6f), new Vector3(0, 0, 0), 44, (new() { Kind = PropKind.Knife, Position = new Vector3(-1.1f, 0.05f, 0) }, 0.6f), (new() { Kind = PropKind.Pole, Position = new Vector3(-0.2f, 0.05f, -0.2f) }, 0.6f), (new() { Kind = PropKind.Mallet, Position = new Vector3(0.7f, 0.05f, 0.1f) }, 0.6f), (new() { Kind = PropKind.Key, Position = new Vector3(1.35f, 0.4f, 0.3f) }, 1.9f), (new() { Kind = PropKind.Glint, Position = new Vector3(0.1f, 0, 0.75f) }, 0));
        await Group("small_barrels", day, 300, new Vector3(0, 2.2f, 4.2f), new Vector3(0, 1.05f, 0), 44, (new() { Kind = PropKind.Knife, Stage = 1, Position = new Vector3(-1.8f, 0, 0) }, 0), (new() { Kind = PropKind.Pole, Stage = 1, Position = new Vector3(-0.6f, 0, 0) }, 0), (new() { Kind = PropKind.Mallet, Stage = 1, Position = new Vector3(0.6f, 0, 0) }, 0), (new() { Kind = PropKind.Knife, Stage = 2, Position = new Vector3(1.8f, 0, 0) }, 0));
        await Group("small_shelf", day, 300, new Vector3(0, 0.6f, 2.1f), new Vector3(0, 0.22f, 0), 40, (new() { Kind = PropKind.Top, Position = new Vector3(-0.9f, 0, 0) }, 0), (new() { Kind = PropKind.OarBlade, Position = new Vector3(-0.55f, 0, 0) }, 0), (new() { Kind = PropKind.Doll, Position = new Vector3(-0.2f, 0, 0) }, 0), (new() { Kind = PropKind.Top, Stage = 1, Position = new Vector3(0.2f, 0, 0) }, 0), (new() { Kind = PropKind.OarBlade, Stage = 1, Position = new Vector3(0.55f, 0, 0) }, 0), (new() { Kind = PropKind.Doll, Stage = 1, Position = new Vector3(0.9f, 0, 0) }, 0));
        await Group("small_paint", day, 300, new Vector3(0.1f, 1.3f, 2.9f), new Vector3(0.1f, 0.3f, 0), 40, (new() { Kind = PropKind.Paint, Position = new Vector3(-0.85f, 0, 0.2f) }, 0.15f), (new() { Kind = PropKind.Paint, Variant = 1, Position = new Vector3(0.3f, 0, 0.3f) }, -0.1f), (new() { Kind = PropKind.Slate, Position = new Vector3(1.05f, 0.6f, 0) }, -0.2f), (new() { Kind = PropKind.Slate, Variant = 1, Position = new Vector3(1.6f, 0.6f, 0) }, -0.3f));
        PropState box = new() { Kind = PropKind.MusicBox, Position = new Vector3(0, 1.36f, 0), Verb = Verb.Wind };
        PropState playing = new() { Kind = PropKind.MusicBox, Position = new Vector3(0, 1.36f, 0), Stage = 1 };
        await Use("musicbox_shut", box, day, 330, null, ("front", new Vector3(0.32f, 1.72f, 1.25f), new Vector3(0, 1.45f, 0), 26));
        await Use("musicbox_open", playing, day, 700, null, ("front", new Vector3(0.36f, 1.78f, 1.3f), new Vector3(0, 1.58f, 0), 32), ("works", new Vector3(-0.2f, 1.86f, 0.62f), new Vector3(0, 1.48f, 0), 32), ("room", new Vector3(1, 1.8f, 3.4f), new Vector3(0, 1.6f, 0), 40));
        await Film("musicbox_opens", playing, day, [0, 14, 30, 50, 80, 140, 260, 420], new Vector3(0.36f, 1.78f, 1.3f), new Vector3(0, 1.6f, 0), 34);
    }

    private async Task Lights()
    {
        StoryState dusk = new() { Scene = SceneId.Town, Hour = 19 };
        await Group("lights", dusk, 340, new Vector3(0, 1.5f, 5), new Vector3(0, 1.1f, 0), 42, (new() { Kind = PropKind.Drop, Position = new Vector3(-1.7f, 0, 0), Verb = Verb.Look }, 0.1f), (new() { Kind = PropKind.Lantern, Position = new Vector3(-0.2f, 1.5f, 0), Verb = Verb.Catch }, 0), (new() { Kind = PropKind.Lamp, Position = new Vector3(0.9f, 0, 0) }, 0.2f), (new() { Kind = PropKind.Lamp, Stage = 1, Position = new Vector3(1.9f, 0, 0) }, 0.2f));
        await Group("drop", dusk, 340, new Vector3(0.9f, 1.6f, 1.7f), new Vector3(0.35f, 1.55f, 0), 36, (new() { Kind = PropKind.Drop, Verb = Verb.Look }, 0));
        StoryState halt = new() { Scene = SceneId.Town, Beat = StoryBeat.LongRise };
        Fixture engine = new(FixtureKind.Engine, Vector3.Zero);

        for (int stage = 0; stage <= 4; stage++)
        {
            PropState core = new() { Kind = PropKind.Core, Position = new Vector3(-2.6f, 0.66f, -2.26f), Stage = stage };
            await Use($"core{stage}", core, halt, 400, null, engine, ("near", new Vector3(-1.5f, 2.2f, -2.5f), new Vector3(0, 1.45f, -3), 40), ("far", new Vector3(-5.2f, 2.3f, -3.3f), new Vector3(0, 1.8f, -2.6f), 44));
        }

        await Use("shed", new PropState { Kind = PropKind.Shed }, dusk, 400, new Vector3(2.4f, 0, 0.6f), ("near", new Vector3(1.6f, 1.9f, 6), new Vector3(1, 1.1f, 0), 42));
    }

    private async Task Changes()
    {
        StoryState day = new() { Scene = SceneId.Town };
        await Group("reeds", day, 400, new Vector3(0, 1.7f, 7), new Vector3(0, 0.9f, 0), 44, (new() { Kind = PropKind.Reeds, Position = new Vector3(-2.7f, 0, 0) }, 0), (new() { Kind = PropKind.Reeds, Variant = 1, Position = new Vector3(-0.9f, 0, 0) }, 0), (new() { Kind = PropKind.Reeds, Variant = 2, Position = new Vector3(0.9f, 0, 0) }, 0), (new() { Kind = PropKind.Reeds, Stage = 1, Position = new Vector3(2.7f, 0, 0) }, 0));
        await Film("reeds_fall", new PropState { Kind = PropKind.Reeds, Stage = 1 }, day, [0, 12, 24, 36, 46, 56, 76, 110], new Vector3(1, 1.6f, 4.4f), new Vector3(0, 0.8f, 0), 44);
        await Group("pegs", day, 400, new Vector3(0, 1.1f, 2.9f), new Vector3(0, 0.15f, 0), 38, (new() { Kind = PropKind.Peg, Position = new Vector3(-1.05f, 0, 0) }, 0), (new() { Kind = PropKind.Peg, Stage = 1, Position = new Vector3(-0.35f, 0, 0) }, 0), (new() { Kind = PropKind.Peg, Stage = 2, Position = new Vector3(0.35f, 0, 0) }, 0), (new() { Kind = PropKind.Peg, Stage = 3, Position = new Vector3(1.05f, 0, 0) }, 0));
        await Group("floats", day, 400, new Vector3(0.5f, 1.6f, 5.4f), new Vector3(0, 1, 0), 40, (new() { Kind = PropKind.Float, Position = new Vector3(-1.1f, 0, 0) }, 0), (new() { Kind = PropKind.Float, Stage = 1, Position = new Vector3(0.9f, 0, 0) }, 0));
        await Film("float_falls", new PropState { Kind = PropKind.Float, Stage = 1 }, day, [0, 14, 26, 34, 42, 54, 70, 120], new Vector3(2.4f, 1.6f, 4.4f), new Vector3(0.1f, 1, 0.2f), 40);
        await Group("doors", day, 400, new Vector3(0.6f, 1.6f, 6), new Vector3(0, 1.1f, 0), 42, (new() { Kind = PropKind.Door, Position = new Vector3(-1.2f, 0, 0), Verb = Verb.Knock }, 0.2f), (new() { Kind = PropKind.Door, Stage = 1, Position = new Vector3(1.4f, 0, 0) }, 0.2f));
        await Use("punt", new PropState { Kind = PropKind.Punt, Verb = Verb.Board }, day, 300, new Vector3(0.1f, 0.3f, -0.4f), ("near", new Vector3(3.6f, 2.4f, 4.4f), new Vector3(0, 0.4f, 0), 42));
        await Use("line", new PropState { Kind = PropKind.Line }, day, 300, new Vector3(0.8f, 0, 0), ("near", new Vector3(2, 1.7f, 6), new Vector3(0, 2, 0), 46));
        await Carry();
    }

    private async Task Dreams()
    {
        StoryState day = new() { Scene = SceneId.Town };

        for (int variant = 0; variant < 3; variant++)
        {
            await Use($"passage{variant}", new PropState { Kind = PropKind.Passage, Variant = variant, Verb = Verb.Go }, day, 400, new Vector3(1.7f, 0, 1.2f), ("near", new Vector3(1.2f, 1.9f, 7), new Vector3(0, 1.5f, 0), 40), ("far", new Vector3(-7, 3, 16), new Vector3(0, 1.5f, 0), 40));
        }

        await Use("passage_done", new PropState { Kind = PropKind.Passage, Stage = 1 }, day, 400, new Vector3(1.7f, 0, 1.2f), ("near", new Vector3(1.2f, 1.9f, 7), new Vector3(0, 1.5f, 0), 40));
        StoryState leaving = new() { Scene = SceneId.Town, Hour = 19, TrainColor = 2, TrainName = 1, Beat = StoryBeat.Departure, Signs = Signs.EngineLit };
        await Use("passage_step", new PropState { Kind = PropKind.Passage, Variant = 3, Verb = Verb.Board, Position = new Vector3(1.95f, 0.75f, 3.35f), Yaw = MathF.PI * 0.5f }, leaving, 400, null, new Fixture(FixtureKind.Car, Vector3.Zero), ("near", new Vector3(7, 2.4f, 6), new Vector3(1.4f, 1.8f, 3), 44));
        await Group("memories", day, 400, new Vector3(0, 1.7f, 7.4f), new Vector3(0, 0.95f, 0), 40, (new() { Kind = PropKind.Memory, Position = new Vector3(-2.7f, 0, 0) }, 0.2f), (new() { Kind = PropKind.Memory, Variant = 1, Position = new Vector3(-0.9f, 0, 0) }, 0.1f), (new() { Kind = PropKind.Memory, Variant = 2, Position = new Vector3(0.95f, 0, 0) }, -0.3f), (new() { Kind = PropKind.Memory, Variant = 3, Position = new Vector3(2.7f, 0, 0) }, -0.3f));
    }

    // Shows what can be carried on a rail at the height of the forearms, beside a hero.
    private async Task Carry()
    {
        if (!Wants("carried"))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        PropKind[] kinds = [PropKind.Basket, PropKind.Parcel, PropKind.Tray, PropKind.ToolBag, PropKind.MusicBox, PropKind.LampGlass, PropKind.Loaf, PropKind.Lantern, PropKind.Key];

        for (int index = 0; index < kinds.Length; index++)
        {
            Node3D thing = props.MakeCarried(kinds[index]);
            row.AddChild(thing);
            thing.Position = new Vector3((index - 4) * 0.75f, 1.05f, 0.3f);
        }

        Stand(row, new Vector3(-3, 0, 0), 0);
        camera.Fov = 44;
        camera.LookAtFromPosition(new Vector3(0, 1.8f, 7), new Vector3(0, 1.1f, 0), Vector3.Up);
        await wait(0.2);
        await Shoot("carried");
        stage.RemoveChild(row);
        row.QueueFree();
    }

    // Shows a few props side by side in one picture.
    private async Task Group(string name, StoryState story, float tick, Vector3 from, Vector3 to, float fov, params (PropState State, float Yaw)[] things)
    {
        if (!Wants(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        List<(PropView View, PropState State)> shown = [];

        foreach ((PropState state, float yaw) in things)
        {
            state.Yaw = yaw;
            shown.Add((Put(row, state), state));
        }

        camera.Fov = fov;
        camera.LookAtFromPosition(from, to, Vector3.Up);

        for (float at = tick - 60; at <= tick; at += 2)
        {
            foreach ((PropView view, PropState state) in shown)
            {
                view.Show(state, story, at, 2 * SimTime.Delta);
            }
        }

        await wait(0.2);
        await Shoot(name);
        stage.RemoveChild(row);
        row.QueueFree();
    }

    private Task Use(string name, PropState prop, StoryState story, float tick, Vector3? hero, params (string Side, Vector3 From, Vector3 To, float Fov)[] views)
        => Use(name, prop, story, tick, hero, null, views);

    // Shows a prop from a number of sides.
    private async Task Use(string name, PropState prop, StoryState story, float tick, Vector3? hero, Fixture? beside, params (string Side, Vector3 From, Vector3 To, float Fov)[] views)
    {
        if (!Wants(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        PropView view = Put(row, prop);

        if (beside is not null && pieces.Make(beside) is { } piece)
        {
            row.AddChild(piece);
            (piece as IStagePiece)?.Show(story, tick);
        }

        if (view is ShedView shed && hero is { } chest)
        {
            shed.Near = [chest + new Vector3(0, 1.1f, 0)];
        }

        for (float at = tick - 60; at <= tick; at += 2)
        {
            view.Show(prop, story, at, 2 * SimTime.Delta);
        }

        if (hero is { } place)
        {
            Stand(row, place, MathF.Atan2(views[0].From.X - place.X, views[0].From.Z - place.Z));
        }

        foreach ((string side, Vector3 from, Vector3 to, float fov) in views)
        {
            camera.Fov = fov;
            camera.LookAtFromPosition(from, to, Vector3.Up);
            await wait(0.2);
            await Shoot($"{name}_{side}");
        }

        stage.RemoveChild(row);
        row.QueueFree();
    }

    // Shows eight moments of something that moves in one picture.
    private async Task Film(string name, PropState prop, StoryState story, IReadOnlyList<float> ticks, Vector3 from, Vector3 to, float fov, params PropState[] others)
    {
        if (!Wants(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);
        (PropView View, PropState State)[] shown = [.. others.Prepend(prop).Select(state => (Put(row, state), state))];
        camera.Fov = fov;
        camera.LookAtFromPosition(from, to, Vector3.Up);
        using Image strip = Image.CreateEmpty(1600, 1800, false, Image.Format.Rgb8);
        float before = ticks[0];

        for (int index = 0; index < ticks.Count; index++)
        {
            for (float at = before; at <= ticks[index]; at += 2)
            {
                foreach ((PropView view, PropState state) in shown)
                {
                    view.Show(state, story, at, 2 * SimTime.Delta);
                }
            }

            before = ticks[index];
            await wait(0.12);
            using Image picture = await Picture();
            picture.Convert(Image.Format.Rgb8);
            picture.Resize(800, 450, Image.Interpolation.Bilinear);
            strip.BlitRect(picture, new Rect2I(0, 0, 800, 450), new Vector2I(index % 2 * 800, index / 2 * 450));
        }

        Save(name, strip);
        stage.RemoveChild(row);
        row.QueueFree();
    }

    private PropView Put(Node3D row, PropState prop)
    {
        PropView view = props.Make(prop.Kind);
        row.AddChild(view);
        view.Position = prop.Position;
        view.Rotation = new Vector3(0, prop.Yaw, 0);
        return view;
    }

    // Shows some fixtures from a number of sides, with a hero beside them.
    private async Task Look(string name, IReadOnlyList<Fixture> fixtures, StoryState state, Vector3? hero, params (string Side, Vector3 From, Vector3 To, float Fov)[] views)
    {
        if (!Wants(name))
        {
            return;
        }

        Node3D row = new();
        stage.AddChild(row);

        foreach (Fixture fixture in fixtures)
        {
            if (pieces.Make(fixture) is { } piece)
            {
                row.AddChild(piece);
                piece.Position = fixture.Place;
                piece.Rotation = new Vector3(0, fixture.Yaw, 0);
                (piece as IStagePiece)?.Show(state, 90);
            }
        }

        if (hero is { } place)
        {
            Stand(row, place, MathF.Atan2(views[0].From.X - place.X, views[0].From.Z - place.Z));
        }

        foreach ((string side, Vector3 from, Vector3 to, float fov) in views)
        {
            camera.Fov = fov;
            camera.LookAtFromPosition(from, to, Vector3.Up);
            await wait(0.25);
            await Shoot($"{name}_{side}");
        }

        stage.RemoveChild(row);
        row.QueueFree();
    }

    private bool Wants(string name)
        => name.StartsWith(wanted, StringComparison.Ordinal);

    private void Stand(Node3D parent, Vector3 place, float yaw)
    {
        PlayerView view = main.Views.Player(true);
        parent.AddChild(view);

        for (int step = 0; step < 4; step++)
        {
            view.Show(new PlayerState { Grounded = true }, place, yaw, step, main.Wardrobe.Starter, "", 0.5f);
        }
    }

    private async Task Shoot(string name)
    {
        using Image picture = await Picture();
        Save(name, picture);
    }

    private async Task<Image> Picture()
    {
        await main.ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
        return main.GetViewport().GetTexture().GetImage();
    }

    private void Save(string name, Image picture)
    {
        string path = $"{options.Out}/{name}.png";
        Error result = picture.SavePng(path);
        GD.Print(result == Error.Ok ? $"Wrote {path}" : $"Could not write {path}: {result}");
    }
}
