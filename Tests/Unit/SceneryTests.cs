namespace Markwardt.LingeringSky;

/// <summary>Tests what one sees of the places of the story: that all of it is built, and that it lies where one stands.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SceneryTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly PlaceBook places = new();
    private readonly List<Node> built = [];
    private readonly FixtureKind[] others =
    [
        FixtureKind.Windmill, FixtureKind.Hulk, FixtureKind.Engine, FixtureKind.Car, FixtureKind.WaterTower, FixtureKind.Clock, FixtureKind.Boat, FixtureKind.Gears, FixtureKind.Wreck, FixtureKind.Sail,
        FixtureKind.Cabin, FixtureKind.Raft
    ];

    private SceneDriver driver = null!;
    private ErrorWatch watch = null!;

    /// <summary>Starts to listen for errors.</summary>
    [Setup]
    public void Setup()
    {
        driver = new SceneDriver(TestScene);
        watch = new ErrorWatch();
        OS.AddLogger(watch);
    }

    /// <summary>Takes away what was built.</summary>
    /// <returns>A task that completes when it is gone.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        built.ForEach(node => node.QueueFree());
        built.Clear();
        await driver.Frames(2);
        OS.RemoveLogger(watch);
    }

    /// <summary>The town is built without an error, and is no more than a small graphics card can draw. Every version of a plant counts here, and all the grass that is only there near the eye, of which a picture shows less than a third, and what makes the 53 homes differ.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task TownIsBuilt()
        => (await Built(SceneId.Town)).Triangles.ShouldBeInRange(1_500_000, 6_000_000);

    /// <summary>The places that have gone wrong and the train are built without an error.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task OtherPlacesAreBuilt()
    {
        foreach (SceneId scene in places.All.Where(scene => scene != SceneId.Town))
        {
            (await Built(scene)).Triangles.ShouldBeInRange(50_000, 1_400_000, scene.ToString());
        }
    }

    /// <summary>Everything that stands about is made by the street maker, and the set pieces are left to others.</summary>
    [Test]
    public void EveryFixtureIsMade()
    {
        StreetMaker maker = new(backstage.Kit);

        foreach (FixtureKind kind in Enum.GetValues<FixtureKind>())
        {
            for (int variant = 0; variant < 5; variant++)
            {
                Node3D? made = maker.Make(new Fixture(kind, Vector3.Zero, 0, 1, variant));
                (made is not null).ShouldBe(!others.Contains(kind), kind.ToString());

                if (made is MeshInstance3D { Mesh: { } mesh })
                {
                    mesh.GetSurfaceCount().ShouldBeGreaterThan(0, $"{kind} {variant}");
                    mesh.GetAabb().Size.Length().ShouldBeInRange(0.1f, 16, $"{kind} {variant}");
                }

                made?.Free();
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>In the town a surface is drawn wherever the ground says one stands: on the land, on the boards and on the roofs.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task TownIsDrawnWhereOneStands()
        => Holes(await Surfaces(SceneId.Town), SceneId.Town).ShouldBeEmpty();

    /// <summary>In the places that have gone wrong a surface is drawn wherever the ground says one stands.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task OtherPlacesAreDrawnWhereOneStands()
    {
        foreach (SceneId scene in new[] { SceneId.FoldedPlanks, SceneId.DryMere, SceneId.LongRise })
        {
            Holes(await Surfaces(scene), scene).ShouldBeEmpty();
        }
    }

    /// <summary>The signs and the fair change what is shown: the door that is gone and the lanterns between the lamps.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task SignsChangeTheTown()
    {
        SceneView view = await Built(SceneId.Town);
        Node3D door = view.GetNode<Node3D>("door");
        Node3D fair = view.GetNode<Node3D>("fair");

        void Show(StoryState state)
            => view.Show(state, 0, 1, new Vector3(-30, 6, -20));

        Show(new StoryState { Hour = 12 });
        (door.Visible, fair.Visible).ShouldBe((true, false));
        Show(new StoryState { Hour = 18, Mood = TownMood.Fair, Signs = Signs.NoDoor });
        (door.Visible, fair.Visible).ShouldBe((false, true));
        Show(new StoryState { Hour = 10, Mood = TownMood.Hollow, Signs = Signs.Folding });
        (door.Visible, fair.Visible).ShouldBe((true, false));
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A set piece is carried along with the land that rolls up, and comes down again with it.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task SetPiecesFoldWithTheLand()
    {
        FakePieces maker = new();
        SceneView view = await Built(SceneId.Town, maker);
        Node3D mill = maker.Made[FixtureKind.Windmill];
        Vector3 stand = mill.Position;
        StoryState state = new() { Scene = SceneId.Town, Hour = 18.9f, Mood = TownMood.Broken, Signs = Signs.Folding, SceneStart = 1 };
        view.Show(state, 0, 1, new Vector3(90, 5, -5));
        mill.Position.Y.ShouldBeGreaterThan(stand.Y + 10);
        (state.Signs, state.SceneStart) = (Signs.None, 2);
        view.Show(state, 0, 1, new Vector3(90, 5, -5));
        mill.Position.ShouldBe(stand);
        maker.Shown.ShouldBeGreaterThan(0);
    }

    /// <summary>Every hour, mood and sign gives the light that belongs to it.</summary>
    [Test]
    public void LightFollowsTheStory()
    {
        DayBook book = new();
        DayLight noon = book.Of(new StoryState { Hour = 12 });
        DayLight night = book.Of(new StoryState { Hour = 23 });
        night.Lamps.ShouldBe(1);
        noon.Lamps.ShouldBe(0);
        night.Stars.ShouldBeGreaterThan(noon.Stars);
        night.Energy.ShouldBeInRange(0.5f, noon.Energy);
        book.Of(new StoryState { Hour = 6.6f }).Reach.ShouldBeLessThan(noon.Reach);
        book.Of(new StoryState { Hour = 18, Mood = TownMood.Fair }).Lamps.ShouldBeGreaterThan(0.8f);
        book.Of(new StoryState { Mood = TownMood.Hollow }).Drain.ShouldBeGreaterThan(0.5f);
        book.Of(new StoryState { Mood = TownMood.Broken }).Pour.ShouldBe(1);
        book.Of(new StoryState { Mood = TownMood.Void }).Void.ShouldBe(1);
        DayLight wrong = book.Of(new StoryState { Hour = 18, Scene = SceneId.Town, Signs = Signs.Break | Signs.Folding | Signs.Rings | Signs.LateReflections | Signs.BoxPlays });
        (wrong.Break, wrong.Cracks, wrong.Folding, wrong.Rings, wrong.Lateness, wrong.Shimmer).ShouldBe((1, 1, 1, 1, 1, 1));
        book.Of(new StoryState { Scene = SceneId.DryMere }).Drowned.ShouldBe(1);
    }

    /// <summary>The light goes over from one hour to another by and by, but at once when a scene begins.</summary>
    [Test]
    public void LightBlendsButNotAcrossScenes()
    {
        DayTrack track = new(new DayBook());
        StoryState noon = new() { Hour = 12, SceneStart = 1 };
        StoryState night = new() { Hour = 23, SceneStart = 1 };
        track.Follow(noon, 0, 0.1f).Lamps.ShouldBe(0);
        track.Follow(night, 0, 0.1f).Lamps.ShouldBeInRange(0.001f, 0.5f);

        for (int step = 0; step < 300; step++)
        {
            track.Follow(night, 0, 0.1f);
        }

        track.Light.Lamps.ShouldBeGreaterThan(0.95f);
        track.Follow(new StoryState { Hour = 12, SceneStart = 2 }, 0, 0.1f).Lamps.ShouldBe(0);
    }

    /// <summary>The sky gives a little with every blow, bursts at the very tick the ship comes, and stays as open as it is when the shot is over.</summary>
    [Test]
    public void TheSkyBurstsAtOnce()
    {
        SkyBreak breaking = new();
        ShotCourse course = new ShotBook()[ShotId.SkyBreaks];
        StoryState state = new() { Scene = SceneId.Town, Hour = 18.8f, Mood = TownMood.Fair, Signs = Signs.Cracks, Shot = ShotId.SkyBreaks, ShotStart = 100, SceneStart = 1 };
        breaking.Age(new StoryState(), 100).ShouldBeNull();
        breaking.Age(state, 100 + course.Reveal).ShouldBe(0);
        course.Blows.ShouldBe(course.Blows.Order());
        course.Blows.ShouldAllBe(blow => blow > 0 && blow < course.Reveal);
        float[] jolts = [.. course.Blows.Select(blow => breaking.Quake((blow - course.Reveal) * SimTime.Delta))];
        jolts.ShouldBe(jolts.Order());
        jolts[0].ShouldBeGreaterThan(0.1f);
        breaking.Quake(0).ShouldBeGreaterThan(jolts[^1] * 1.5f);
        breaking.Quake(2).ShouldBeInRange(0.2f, 0.5f);
        breaking.Quake(6).ShouldBe(0);

        foreach (float share in new[] { 0.1f, 0.5f, 0.8f, 1 })
        {
            breaking.Open(breaking.Falls(share)).ShouldBe(share, 0.001f);
        }

        DayTrack track = new(new DayBook());
        float frame = SimTime.Delta;

        for (int tick = 0; tick < course.Reveal; tick++)
        {
            DayLight before = track.Follow(state, 100 + tick, frame);
            before.Break.ShouldBe(0);
            before.Flash.ShouldBe(0);
        }

        track.Light.Strain.ShouldBeGreaterThan(0.4f);
        (state.Mood, state.Signs) = (TownMood.Broken, Signs.Cracks | Signs.Break);
        track.Follow(state, 100 + course.Reveal, frame).Flash.ShouldBe(1);
        track.Follow(state, 100 + course.Reveal + 15, frame).Break.ShouldBeGreaterThan(0.7f);
        float open = track.Follow(state, 100 + course.Length - 1, frame).Break;
        open.ShouldBe(1);
        state.Shot = ShotId.None;
        DayLight after = track.Follow(state, 100 + course.Length, frame);
        after.Break.ShouldBe(open);
        (after.Strain, after.Tremor, after.Flash).ShouldBe((0, 0, 0));
    }

    /// <summary>The sky takes every state of the story without an error.</summary>
    /// <returns>A task that completes with the test.</returns>
    [Test]
    public async Task SkyShowsEveryMood()
    {
        StorySky sky = backstage.Views.Sky();
        TestScene.AddChild(sky);
        built.Add(sky);

        foreach (TownMood mood in Enum.GetValues<TownMood>())
        {
            sky.Show(new StoryState { Hour = 9, Mood = mood, Signs = Signs.Break, SceneStart = (int)mood + 1 }, 0, 0.1f, new Vector3(30, 5, 14));
            await driver.Frames();
            sky.Light.Void.ShouldBe(mood == TownMood.Void ? 1 : 0);
        }

        watch.Found.ShouldBeEmpty();
    }

    private async Task<SceneView> Built(SceneId scene, params IPieceMaker[] makers)
    {
        SceneView view = new(places.Plan(scene)!, backstage.Kit, [new StreetMaker(backstage.Kit), .. makers], backstage.Graphics);
        TestScene.AddChild(view);
        built.Add(view);
        (await driver.Until(() => view.IsReady, 90)).ShouldBeTrue(scene.ToString());
        view.Failure.ShouldBeNull();
        view.Show(new StoryState { Scene = scene, Hour = 12 }, 0, 0.1f, new Vector3(0, 4, 0));
        await driver.Frames();
        watch.Found.ShouldBeEmpty();
        return view;
    }

    // Every face of a place by the square meter it lies over.
    private async Task<Dictionary<Vector2I, List<(Vector3 A, Vector3 B, Vector3 C)>>> Surfaces(SceneId scene)
    {
        ScenePlan plan = places.Plan(scene)!;
        SceneBuilder builder = new(plan, backstage.Kit.Places, [.. plan.Fixtures.Where(fixture => !others.Contains(fixture.Kind))]);
        Dictionary<Vector2I, List<(Vector3 A, Vector3 B, Vector3 C)>> faces = [];
        builder.Start();

        while (!builder.IsDone)
        {
            if (builder.Take() is not { } part)
            {
                await driver.Frames();
                continue;
            }

            if (part.Crowd is not null || part.Paint is not (PaintKind.Scenery or PaintKind.Ground or PaintKind.Soil))
            {
                continue;
            }

            foreach ((Vector3 a, Vector3 b, Vector3 c) in part.Faces.Faces())
            {
                for (int x = (int)MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X))); x <= MathF.Max(a.X, MathF.Max(b.X, c.X)); x++)
                {
                    for (int z = (int)MathF.Floor(MathF.Min(a.Z, MathF.Min(b.Z, c.Z))); z <= MathF.Max(a.Z, MathF.Max(b.Z, c.Z)); z++)
                    {
                        if (!faces.TryGetValue(new Vector2I(x, z), out List<(Vector3 A, Vector3 B, Vector3 C)>? over))
                        {
                            over = [];
                            faces.Add(new Vector2I(x, z), over);
                        }

                        over.Add((a, b, c));
                    }
                }
            }
        }

        builder.Failure.ShouldBeNull();
        return faces;
    }

    // The places where one stands on something that is not drawn.
    private IReadOnlyList<string> Holes(Dictionary<Vector2I, List<(Vector3 A, Vector3 B, Vector3 C)>> faces, SceneId scene)
    {
        ScenePlan plan = places.Plan(scene)!;
        Ground ground = places.Ground(scene);
        List<string> holes = [];
        int count = 0;

        float Off(Vector3 place)
            => faces.GetValueOrDefault(new Vector2I((int)MathF.Floor(place.X), (int)MathF.Floor(place.Z)))?.Select(face => MathF.Abs(Height(face, place) - place.Y)).DefaultIfEmpty(99).Min() ?? 99;

        void Check(string what, Vector3 place, float slack)
        {
            // Something else may lie on top here.
            if (MathF.Abs(ground.Floor(place, 0.3f) - place.Y) > 0.01f)
            {
                return;
            }

            count++;
            // A foot does not sink into the joint between two boards, so it is enough that something is drawn under a part of it.
            float off = new[] { Vector3.Zero, new Vector3(0.04f, 0, 0), new Vector3(0, 0, 0.04f) }.Min(aside => Off(place + aside));

            if (off > slack)
            {
                holes.Add($"{scene}: {what} at {place} is off by {off:0.000}");
            }
        }

        for (int index = 0; index < plan.Decks.Count; index++)
        {
            Deck deck = plan.Decks[index];

            foreach (float share in deck.IsDistant ? [] : new[] { 0.06f, 0.27f, 0.51f, 0.73f, 0.94f })
            {
                foreach (float aside in new[] { -0.4f, -0.11f, 0.31f })
                {
                    Check($"{deck.Kind} deck {index}", deck.At(share, aside * deck.Width), 0.075f);
                }
            }
        }

        // Roofs of more slopes than two, those of wings and porches included. The lowest part of a slope is trimmed, and thatch is as thick as a hand.
        foreach (Building house in plan.Buildings.Where(house => house.Home is not null))
        {
            foreach (Solid roof in house.Solids().Where(solid => solid.Shape is SolidTop.Slopes or SolidTop.Gable))
            {
                foreach ((float x, float z) in new[] { (-0.8f, -0.7f), (-0.35f, 0.4f), (0.5f, -0.3f), (0.8f, 0.8f), (0.12f, 0.85f), (0, 0.05f), (-0.9f, 0.1f) })
                {
                    Vector2 at = roof.Middle + roof.Turned(new Vector2(x, z) * roof.Half);

                    if (roof.Covers(roof.Local(at.X, at.Y), -0.1f))
                    {
                        Check($"{roof.Shape} of {house.Home!.Name}", new Vector3(at.X, roof.TopAt(roof.Local(at.X, at.Y)), at.Y), 0.15f);
                    }
                }
            }
        }

        foreach (Building house in plan.Buildings.Where(house => !house.IsDistant && house.Home is null))
        {
            foreach (Solid roof in house.Solids().Where(solid => solid.Shape == SolidTop.Gable))
            {
                foreach ((float x, float z) in new[] { (-0.8f, -0.7f), (-0.3f, 0.4f), (0.5f, -0.3f), (0.86f, 0.8f), (0.1f, 0.9f) })
                {
                    Vector3 place = house.At(x * house.Half.X, 0, z * house.Half.Y);
                    Check($"roof of house {house.Seed}", place with { Y = roof.TopAt(roof.Local(place.X, place.Z)) }, 0.13f);
                }
            }
        }

        Random random = new(4);

        for (int index = 0; index < 1500 && plan.Terrain is not null; index++)
        {
            Vector2 at = plan.Bounds.Position + (plan.Bounds.Size * new Vector2(random.NextSingle(), random.NextSingle()));
            float height = plan.Terrain.Height(at.X, at.Y);

            if (height > (plan.Water ?? -99) - 0.4f)
            {
                Check("land", new Vector3(at.X, height, at.Y), 0.07f);
            }
        }

        count.ShouldBeGreaterThan(60, scene.ToString());
        return holes;
    }

    // How high a face is over a place, or far off where it does not lie over it.
    private float Height((Vector3 A, Vector3 B, Vector3 C) face, Vector3 place)
    {
        (Vector3 one, Vector3 two, Vector3 off) = (face.B - face.A, face.C - face.A, place - face.A);
        float whole = (one.X * two.Z) - (one.Z * two.X);

        if (MathF.Abs(whole) < 1e-7f)
        {
            return float.PositiveInfinity;
        }

        float u = ((off.X * two.Z) - (off.Z * two.X)) / whole;
        float v = ((one.X * off.Z) - (one.Z * off.X)) / whole;
        return u >= -0.001f && v >= -0.001f && u + v <= 1.001f ? face.A.Y + (one.Y * u) + (two.Y * v) : float.PositiveInfinity;
    }
}
