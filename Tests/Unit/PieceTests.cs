namespace Markwardt.LingeringSky;

/// <summary>
/// The large things a place is known by and the things in the story that are used, carried, struck or watched: every one of them is
/// made, changes with the story, is drawn where it stands in the way, and is built beside the game.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class PieceTests(Node testScene) : TestClass(testScene)
{
    private readonly FixtureKind[] pieces = [FixtureKind.Windmill, FixtureKind.Hulk, FixtureKind.Engine, FixtureKind.Car, FixtureKind.WaterTower, FixtureKind.Clock, FixtureKind.Boat, FixtureKind.Gears, FixtureKind.Wreck, FixtureKind.Sail, FixtureKind.Raft, FixtureKind.Cabin];
    private readonly PropKind[] carried = [PropKind.Basket, PropKind.Loaf, PropKind.Parcel, PropKind.MusicBox, PropKind.Lantern, PropKind.Tray, PropKind.Knife, PropKind.Pole, PropKind.Mallet, PropKind.Top, PropKind.OarBlade, PropKind.Doll, PropKind.ToolBag, PropKind.LampGlass, PropKind.Key, PropKind.Food, PropKind.Paint];
    private readonly StringName[] settings = ["lamps", "fade", "sway", "strength", "open", "tint"];
    private readonly ModelKit kit = new();
    private readonly MeshProbe probe = new();
    private readonly PaintProbe paints = new();
    private readonly ErrorWatch watch = new();
    private readonly float frame = SimTime.Delta;
    private SetPieceMaker? places;
    private PropMaker? props;
    private Node3D? stage;

    private SetPieceMaker Places => places ??= new SetPieceMaker(kit, new UiKit());

    private PropMaker Props => props ??= new PropMaker(kit, new UiKit());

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

    /// <summary>Everything is built beside the game when it is asked for ahead of time, so that nothing makes a frame wait when it is first seen.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task EverythingIsBuiltAhead()
    {
        Places.Prepare();
        Props.Prepare();
        Storeroom room = new(kit);
        PaintedModel[] models =
        [
            .. typeof(Storeroom).GetProperties().Where(property => property.PropertyType == typeof(PaintedModel)).Select(property => (PaintedModel)property.GetValue(room)!),
            .. Enumerable.Range(0, 2).SelectMany(variant => new[] { room.Slate(variant), room.Paints(variant) }),
            .. Enumerable.Range(0, 3).SelectMany(variant => new[] { room.Reeds(variant), room.Vista(variant) }),
            .. Enumerable.Range(0, 4).Select(room.Figure)
        ];
        models.Length.ShouldBeGreaterThan(50);

        for (int wait = 0; wait < 9000 && !models.All(model => model.IsReady); wait++)
        {
            await Task.Delay(10);
        }

        models.ShouldAllBe(model => model.IsReady);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every large thing is made, shows itself however far the story is, and what is no set piece is left to others.</summary>
    [Test]
    public void EverySetPieceStandsInItsPlace()
    {
        StoryState[] stories =
        [
            new() { Hour = 9 },
            new() { Hour = 19.5f, Signs = Signs.MillFalters | Signs.EngineLit, TrainColor = 1, TrainName = 1 },
            new() { Hour = 23, Mood = TownMood.Broken, Signs = Signs.MillStopped | Signs.TrainAway, TrainColor = 99, TrainName = -1 }
        ];

        foreach (FixtureKind kind in Enum.GetValues<FixtureKind>())
        {
            for (int variant = 0; variant < 2; variant++)
            {
                Node3D? piece = Places.Make(new Fixture(kind, Vector3.Zero, 0, 1, variant));
                (piece is not null).ShouldBe(pieces.Contains(kind), kind.ToString());

                if (piece is null)
                {
                    continue;
                }

                Stage.AddChild(piece);
                Triangles(piece).Count().ShouldBeGreaterThan(300, kind.ToString());

                foreach (StoryState story in stories)
                {
                    for (int tick = 0; tick < 6; tick++)
                    {
                        (piece as IStagePiece)?.Show(story, (tick * 37) + 0.5f);
                    }
                }

                Painted(piece, kind.ToString());
                Clear(piece);
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every thing in the story is made and shown in all its stages, is seen as long as it is there, and never grows from being shown.</summary>
    [Test]
    public void EveryThingIsShown()
    {
        StoryState story = new() { Hour = 19, Signs = Signs.EngineLit, TrainColor = 2, TrainName = 1 };

        foreach (PropKind kind in Enum.GetValues<PropKind>())
        {
            for (int stageOf = 0; stageOf < 5; stageOf++)
            {
                PropView view = Props.Make(kind);
                Stage.AddChild(view);
                PropState state = new() { Kind = kind, Stage = stageOf, Variant = stageOf, Verb = stageOf % 2 == 0 ? Verb.Look : Verb.None };

                for (int tick = 0; tick < 4; tick++)
                {
                    view.Show(state, story, tick, frame);
                }

                int before = Nodes(view).Count();

                foreach (float tick in new[] { 30, 90.5f, 200, 700, 1300, 1900, 2400 })
                {
                    view.Show(state, story, tick, frame);
                }

                Nodes(view).Count().ShouldBe(before, $"{kind} at stage {stageOf}");

                // A line that is drawn up, a memory that was heard, light that was given away and a ship that has flown off are gone in the end.
                bool isGone = kind switch { PropKind.Line or PropKind.Memory or PropKind.Shed => stageOf > 0, PropKind.Airship => stageOf > 1, _ => false };
                (view.Visible ? "shown" : "hidden").ShouldBe(isGone ? "hidden" : "shown", $"{kind} at stage {stageOf}");
                state.Shown = false;
                view.Show(state, story, 2500, frame);
                view.Visible.ShouldBeFalse(kind.ToString());

                if (kind is not (PropKind.None or PropKind.Shed or PropKind.Passage or PropKind.Memory))
                {
                    Painted(view, kind.ToString());
                }

                Clear(view);
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whatever has stages looks different in each of them.</summary>
    [Test]
    public void StagesCanBeSeen()
    {
        foreach ((PropKind kind, int stages) in new[] { (PropKind.Reeds, 2), (PropKind.Peg, 4), (PropKind.MusicBox, 2), (PropKind.Float, 2), (PropKind.Passage, 2), (PropKind.Core, 5), (PropKind.Lamp, 2), (PropKind.Door, 2), (PropKind.Line, 2), (PropKind.Top, 2), (PropKind.OarBlade, 2), (PropKind.Doll, 2), (PropKind.Airship, 3) })
        {
            Differs(kind, stages);
        }

        foreach ((PropKind kind, int variants) in new[] { (PropKind.Reeds, 3), (PropKind.Slate, 2), (PropKind.Paint, 2), (PropKind.Passage, 4), (PropKind.Memory, 4), (PropKind.Car, 2) })
        {
            Enumerable.Range(0, variants).Select(variant => Look(new PropState { Kind = kind, Variant = variant }, 900)).Distinct().Count().ShouldBe(variants, kind.ToString());
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The airship is not there before the sky bursts, comes out of the hole with glass flying ahead of it, and ends where it hovers without a jump.</summary>
    [Test]
    public void TheAirshipBurstsThroughTheSky()
    {
        AirshipView ship = Props.Make(PropKind.Airship).ShouldBeOfType<AirshipView>();
        Stage.AddChild(ship);
        PropState state = new() { Kind = PropKind.Airship, Position = new Vector3(107, 27, -30), Yaw = 0.25f, Since = 200 };
        (ship.Position, ship.Rotation) = (state.Position, new Vector3(0, state.Yaw, 0));
        ShardFall glass = Nodes(ship).OfType<ShardFall>().ShouldHaveSingleItem();
        StoryState story = new();
        ship.Show(state, story, 199, frame);
        ship.Visible.ShouldBeFalse();
        glass.Visible.ShouldBeFalse();
        ship.Show(state, story, 200, frame);
        ship.Visible.ShouldBeTrue();
        glass.Visible.ShouldBeTrue();
        ship.Place.DistanceTo(state.Position).ShouldBeGreaterThan(50);
        Vector3 last = ship.Place;

        for (int tick = 201; tick < 620; tick++)
        {
            ship.Show(state, story, tick, frame);
            ship.Place.DistanceTo(last).ShouldBeLessThan(2.5f, tick.ToString());
            last = ship.Place;
        }

        glass.Visible.ShouldBeFalse();
        state.Stage = 1;
        ship.Show(state, story, 620, frame);
        ship.Place.DistanceTo(last).ShouldBeLessThan(0.1f);
        ship.Place.DistanceTo(state.Position).ShouldBeLessThan(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>As it bursts through the sky the airship comes at whoever watches: it never seems to slip back, neither on its way nor by the camera seeing wider.</summary>
    [Test]
    public void TheAirshipOnlyComesNearer()
    {
        AirshipView ship = Props.Make(PropKind.Airship).ShouldBeOfType<AirshipView>();
        Stage.AddChild(ship);
        ShotCourse course = new ShotBook()[ShotId.SkyBreaks];
        PropState state = new() { Kind = PropKind.Airship, Position = new Vector3(107, 27, -30), Yaw = 0.25f, Since = course.Reveal };
        (ship.Position, ship.Rotation) = (state.Position, new Vector3(0, state.Yaw, 0));
        StoryState story = new();
        float size = 0;
        float away = float.MaxValue;

        for (int tick = course.Reveal; tick < course.Reveal + SimTime.Ticks(1); tick++)
        {
            ship.Show(state, story, tick, frame);
            ShotKey key = course.At(tick);
            float far = (ship.Place - key.Eye).Dot((key.Look - key.Eye).Normalized());
            float seen = ship.GetChild<Node3D>(0).Scale.X / (far * MathF.Tan(Mathf.DegToRad(key.Angle) * 0.5f));
            far.ShouldBeLessThan(away, tick.ToString());
            seen.ShouldBeGreaterThan(size, tick.ToString());
            (size, away) = (seen, far);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>What somebody could use shimmers now and then, and what nobody can does not.</summary>
    [Test]
    public void WhatCanBeUsedShimmers()
    {
        foreach (PropKind kind in new[] { PropKind.Basket, PropKind.Loaf, PropKind.Key, PropKind.MusicBox, PropKind.Punt, PropKind.Door, PropKind.Drop, PropKind.Paint, PropKind.Slate })
        {
            int moments = Enumerable.Range(0, 40).Count(moment => Look(new PropState { Kind = kind, Verb = Verb.Take }, 600 + (moment * 9)) != Look(new PropState { Kind = kind }, 600 + (moment * 9)));
            moments.ShouldBeInRange(4, 40, kind.ToString());
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Where one can stand on a large thing, it is drawn within a few centimeters of what holds one up.</summary>
    [Test]
    public void TopsAreWhereTheyAreDrawn()
    {
        foreach ((Fixture fixture, int solid, Vector2 middle, Vector2 half) in Tops())
        {
            Node3D piece = Places.Make(fixture)!;
            Stage.AddChild(piece);
            Vector3[][] faces = [.. Triangles(piece)];
            float top = fixture.Solids().ElementAt(solid).Top;
            List<float> off = [];

            for (int x = 0; x < 9; x++)
            {
                for (int z = 0; z < 9; z++)
                {
                    Vector2 place = middle + new Vector2(Mathf.Lerp(-half.X, half.X, (x + 0.37f) / 9), Mathf.Lerp(-half.Y, half.Y, (z + 0.41f) / 9));
                    off.Add(Heights(faces, place).Select(height => height - top).Append(-9).MinBy(MathF.Abs));
                }
            }

            string name = $"{fixture.Kind} {fixture.Variant}, solid {solid}";
            off.Order().ElementAt(off.Count / 2).ShouldBe(0, 0.01f, name);
            off.Count(value => MathF.Abs(value) < 0.09f).ShouldBeGreaterThanOrEqualTo(off.Count * 9 / 10, name);
            Clear(piece);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>What is carried lies on the arms, and what nobody could carry is not there.</summary>
    [Test]
    public void ThingsAreCarriedOnTheArms()
    {
        foreach (PropKind kind in Enum.GetValues<PropKind>())
        {
            Node3D load = Props.MakeCarried(kind);
            Stage.AddChild(load);
            Vector3[] corners = [.. Triangles(load).SelectMany(corners => corners)];
            (corners.Length > 0).ShouldBe(carried.Contains(kind), kind.ToString());

            if (corners.Length > 0)
            {
                // The tassel of the lantern hangs down over the arms.
                corners.Min(corner => corner.Y).ShouldBeInRange(kind is PropKind.Lantern ? -0.25f : -0.06f, 0.06f, kind.ToString());
                corners.Max(corner => corner.Y).ShouldBeLessThan(0.75f, kind.ToString());
            }

            Clear(load);
        }

        MusicBoxBody box = Props.MakeCarried(PropKind.MusicBox).ShouldBeOfType<MusicBoxBody>();
        Stage.AddChild(box);
        box.Play(0, 3);
        string shut = Print(box);
        box.Play(1, 3);
        Print(box).ShouldNotBe(shut);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The train sets off from where it stands, keeps together, and goes on level and straight where the rails end, without a jolt. Its wheels throw sparks only once they have run on nothing for a moment.</summary>
    [Test]
    public void TheTrainLeavesSmoothly()
    {
        LullmerePlan plan = new();
        TrainRun run = plan.Departure;
        Vector3 engine = plan.Draw().Fixtures.First(fixture => fixture.Kind == FixtureKind.Engine).Place;
        StoryState story = new() { Signs = Signs.TrainAway | Signs.EngineLit };
        (PropKind Kind, int Variant)[] parts = [(PropKind.Engine, 0), (PropKind.Car, 0), (PropKind.Car, 1)];
        TrainView[] train = [.. parts.Select(part => Props.Make(part.Kind).ShouldBeOfType<TrainView>())];
        Vector3[] before = new Vector3[train.Length];
        Vector3[] pace = new Vector3[train.Length];

        foreach (TrainView view in train)
        {
            Stage.AddChild(view);
        }

        int last = (int)((run.RailTime + 14) / frame);

        for (int tick = 0; tick < last; tick++)
        {
            for (int index = 0; index < train.Length; index++)
            {
                train[index].Show(new PropState { Kind = parts[index].Kind, Variant = parts[index].Variant }, story, tick, frame);
                Vector3 place = train[index].Place;

                if (tick > 0)
                {
                    Vector3 now = (place - before[index]) / frame;
                    now.Length().ShouldBeLessThan(15.5f);

                    if (tick > 1)
                    {
                        (now - pace[index]).Length().ShouldBeLessThan(0.5f, $"part {index} at tick {tick}");
                    }

                    pace[index] = now;
                }

                before[index] = place;
            }

            before[0].DistanceTo(before[1]).ShouldBeInRange(9.8f, 10.05f, $"tick {tick}");
            before[1].DistanceTo(before[2]).ShouldBeInRange(9.8f, 10.05f, $"tick {tick}");

            if (tick == 0)
            {
                before[0].DistanceTo(engine).ShouldBeLessThan(0.3f);
            }
        }

        Vector2 end = plan.Draw().Rails[^1];
        Heading.FlatDistance(run.At(run.RailTime).Origin, new Vector3(end.X, 0, end.Y)).ShouldBeLessThan(0.3f);
        Vector3 off = run.At(run.RailTime + 0.5f).Basis.Z;

        for (float seconds = 0; seconds < run.RailTime + 14; seconds += 0.5f)
        {
            Transform3D at = run.At(seconds);
            at.Origin.Y.ShouldBe(engine.Y, 0.01f);
            at.Basis.Z.Y.ShouldBe(0, 0.001f);

            if (seconds > run.RailTime + 0.5f)
            {
                at.Basis.Z.Dot(off).ShouldBeGreaterThan(0.9999f);
            }
        }

        WheelSparks sparks = new(kit, run, [new Vector2(1, 0)], 0);
        Stage.AddChild(sparks);
        run.SparkTime.ShouldBeGreaterThan(run.RailTime + 1);
        sparks.Force(run.RailTime + 0.9f).ShouldBe(0);
        sparks.Force(run.SparkTime + 1).ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The train can be painted and named, and its standing cars are gone once it is away.</summary>
    [Test]
    public void TheTrainWearsWhatWasChosen()
    {
        foreach (Fixture fixture in new[] { new Fixture(FixtureKind.Engine, Vector3.Zero), new Fixture(FixtureKind.Car, Vector3.Zero), new Fixture(FixtureKind.Car, Vector3.Zero, 0, 1, 1) })
        {
            Node3D piece = Places.Make(fixture)!;
            Stage.AddChild(piece);
            IStagePiece shown = piece.ShouldBeAssignableTo<IStagePiece>()!;
            HashSet<string> looks = [];

            foreach (StoryState story in new StoryState[] { new(), new() { TrainColor = 1 }, new() { TrainColor = 2 }, new() { TrainColor = 2, TrainName = 1 }, new() { TrainColor = 2, TrainName = 2 }, new() { TrainColor = 2, TrainName = 2, Signs = Signs.EngineLit } })
            {
                shown.Show(story, 100);
                looks.Add(Print(piece)).ShouldBeTrue($"{fixture.Kind} {looks.Count}");
            }

            piece.IsVisibleInTree().ShouldBeTrue();
            shown.Show(new StoryState { Signs = Signs.TrainAway }, 100);
            Nodes(piece).OfType<MeshInstance3D>().ShouldNotContain(part => part.IsVisibleInTree());
            shown.Show(new StoryState(), 100);
            Nodes(piece).OfType<MeshInstance3D>().ShouldContain(part => part.IsVisibleInTree());
            Clear(piece);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The sails turn, stop and start again while the mill falters, and stand once it has stopped. The hands of the clock show the hour, more or less.</summary>
    [Test]
    public void TheMillAndTheClockKeepTheirOwnTime()
    {
        Node3D mill = Places.Make(new Fixture(FixtureKind.Windmill, Vector3.Zero))!;
        Stage.AddChild(mill);
        Steps(mill, Signs.None).ShouldAllBe(step => step > 0.0005f);
        float[] falters = [.. Steps(mill, Signs.MillFalters)];
        falters.ShouldContain(step => step < 0.0001f);
        falters.ShouldContain(step => step > 0.0005f);
        Steps(mill, Signs.MillStopped).TakeLast(60).ShouldAllBe(step => step < 0.0001f);

        ClockPiece clock = Places.Make(new Fixture(FixtureKind.Clock, Vector3.Zero)).ShouldBeOfType<ClockPiece>();
        Stage.AddChild(clock);

        foreach (float hour in new[] { 0, 3, 9, 15.5f, 21 })
        {
            StoryState story = new() { Hour = hour };
            clock.Show(story, 500);
            float shown = clock.Hours(story, 500 * frame) / MathF.Tau * 12;
            MathF.Abs(Mathf.PosMod(shown - hour + 6, 12) - 6).ShouldBeLessThan(0.5f, $"{hour} is shown as {shown}");
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Nothing is made of more triangles than it is worth.</summary>
    [Test]
    public void NothingIsHeavierThanItLooks()
    {
        foreach (FixtureKind kind in pieces)
        {
            Node3D piece = Places.Make(new Fixture(kind, Vector3.Zero))!;
            Stage.AddChild(piece);
            Triangles(piece).Count().ShouldBeLessThan(kind is FixtureKind.Cabin ? 34000 : 26000, kind.ToString());
            Clear(piece);
        }

        foreach (PropKind kind in Enum.GetValues<PropKind>())
        {
            PropView view = Props.Make(kind);
            Stage.AddChild(view);
            view.Show(new PropState { Kind = kind, Stage = kind is PropKind.Core ? 4 : 0 }, new StoryState(), 300, frame);
            int most = kind switch { PropKind.Airship => 30000, PropKind.Engine or PropKind.Car => 26000, PropKind.MusicBox or PropKind.Core => 8000, PropKind.Reeds => 4000, _ => 2400 };
            Triangles(view).Count().ShouldBeLessThan(most, kind.ToString());
            Clear(view);
        }

        watch.Found.ShouldBeEmpty();
    }

    // What a thing has gone through can be seen, and the same moment always looks the same.
    private void Differs(PropKind kind, int stages)
    {
        HashSet<string> looks = [];

        for (int stageOf = 0; stageOf < stages; stageOf++)
        {
            PropState state = new() { Kind = kind, Stage = stageOf, Position = new Vector3(3, 1, -2) };
            looks.Add(Look(state, 900)).ShouldBeTrue($"{kind} looks the same at stage {stageOf} as at one before");
            string[] once = Look(state, 900).Split('\n');
            string[] again = Look(state, 900).Split('\n');
            again.Length.ShouldBe(once.Length);
            again.Zip(once).Where(pair => pair.First != pair.Second).ShouldBeEmpty($"{kind} at stage {stageOf}");
        }
    }

    // The solids one can stand on, by their place in the list, and the part of each that is measured.
    private IEnumerable<(Fixture Fixture, int Solid, Vector2 Middle, Vector2 Half)> Tops()
        =>
        [
            (new Fixture(FixtureKind.Windmill, Vector3.Zero), 12, new Vector2(1.6f, 1), new Vector2(0.9f, 1.4f)),
            (new Fixture(FixtureKind.Hulk, Vector3.Zero), 0, new Vector2(0, 0.8f), new Vector2(2.8f, 6)),
            (new Fixture(FixtureKind.Hulk, Vector3.Zero), 1, new Vector2(0, 8), new Vector2(1.4f, 1)),
            (new Fixture(FixtureKind.Hulk, Vector3.Zero), 5, new Vector2(0, -7.4f), new Vector2(2.8f, 1.6f)),
            (new Fixture(FixtureKind.Hulk, Vector3.Zero), 9, new Vector2(0, -7.2f), new Vector2(3, 1.9f)),
            (new Fixture(FixtureKind.Engine, Vector3.Zero), 0, new Vector2(1.15f, 1.4f), new Vector2(0.14f, 2.8f)),
            (new Fixture(FixtureKind.Engine, Vector3.Zero), 0, new Vector2(0, -3), new Vector2(1.1f, 1.2f)),
            (new Fixture(FixtureKind.Engine, Vector3.Zero), 3, new Vector2(0, -3.1f), new Vector2(1.3f, 1.5f)),
            (new Fixture(FixtureKind.Car, Vector3.Zero), 0, Vector2.Zero, new Vector2(1.2f, 4.5f)),
            (new Fixture(FixtureKind.Car, Vector3.Zero, 0, 1, 1), 0, Vector2.Zero, new Vector2(1.2f, 4.5f)),
            (new Fixture(FixtureKind.Raft, Vector3.Zero), 0, Vector2.Zero, new Vector2(1.6f, 2.5f)),
            .. Enumerable.Range(0, 8).Select(seat => (new Fixture(FixtureKind.Cabin, Vector3.Zero), seat, new Vector2(seat < 4 ? -1.75f : 1.75f, new[] { -5.2f, -3.4f, 3.4f, 5.2f }[seat % 4]), new Vector2(0.45f, 0.2f)))
        ];

    private IEnumerable<float> Steps(Node3D mill, Signs signs)
    {
        IStagePiece shown = (IStagePiece)mill;
        Transform3D[] before = [];

        for (int tick = 0; tick < 1500; tick++)
        {
            shown.Show(new StoryState { Signs = signs }, 4000 + tick);
            Transform3D[] now = [.. Nodes(mill).OfType<Node3D>().Select(node => node.GlobalTransform)];

            if (tick > 0)
            {
                yield return now.Zip(before).Max(pair => pair.First.Basis.X.DistanceTo(pair.Second.Basis.X));
            }

            before = now;
        }
    }

    // How high the faces lie that are above or below a place.
    private IEnumerable<float> Heights(IEnumerable<Vector3[]> faces, Vector2 place)
    {
        foreach (Vector3[] face in faces)
        {
            Vector2 a = new(face[0].X, face[0].Z);
            Vector2 b = new(face[1].X, face[1].Z);
            Vector2 c = new(face[2].X, face[2].Z);
            float area = (b - a).Cross(c - a);

            if (MathF.Abs(area) < 0.0000001f)
            {
                continue;
            }

            float second = (place - a).Cross(c - a) / area;
            float third = (b - a).Cross(place - a) / area;

            if (second >= 0 && third >= 0 && second + third <= 1)
            {
                yield return face[0].Y + (second * (face[1].Y - face[0].Y)) + (third * (face[2].Y - face[0].Y));
            }
        }
    }

    // Wherever the surface of a painted part looks at its picture, something is painted.
    private void Painted(Node body, string name)
    {
        foreach (MeshInstance3D part in Nodes(body).OfType<MeshInstance3D>())
        {
            if (part.MaterialOverride is ShaderMaterial material && part.Mesh is ArrayMesh && material.GetShaderParameter("picture").AsGodotObject() is Texture2D picture)
            {
                Color[] seen = paints.Seen(part.Mesh, picture);
                seen.Count(color => color == Colors.Transparent).ShouldBeLessThanOrEqualTo(seen.Length / 100, $"{name}: a part of {part.Mesh.GetAabb().Size}");
            }
        }
    }

    private string Look(PropState state, float tick)
    {
        PropView view = Props.Make(state.Kind);
        Stage.AddChild(view);
        view.Position = state.Position;
        StoryState story = new() { Signs = Signs.EngineLit };

        for (int step = 8; step >= 0; step--)
        {
            view.Show(state, story, tick - step, frame);
        }

        string look = Print(view);
        Clear(view);
        return look;
    }

    // Everything about what is seen of a body that the engine would draw from.
    private string Print(Node3D body)
        => string.Join('\n', Nodes(body).OfType<Node3D>().Where(node => node.IsVisibleInTree()).Select(node =>
        {
            string line = $"{node.GetType().Name} {node.GlobalTransform.Origin.Snapped(Vector3.One * 0.001f)} {node.GlobalTransform.Basis.X.Snapped(Vector3.One * 0.001f)} {node.GlobalTransform.Basis.Y.Snapped(Vector3.One * 0.001f)}";

            if (node is GeometryInstance3D shown)
            {
                line += $" {Paint(shown.MaterialOverride)} {string.Join(' ', settings.Select(setting => shown.GetInstanceShaderParameter(setting)))} {shown.GetInstanceShaderParameter("gleam")}";
            }

            return line + node switch
            {
                MeshInstance3D { Mesh: ArrayMesh mesh } => $" {mesh.GetRid()}",
                MeshInstance3D { Mesh: TextMesh letters } => $" {letters.Text}",
                MultiMeshInstance3D cloud => $" {string.Join(' ', Enumerable.Range(0, Math.Max(cloud.Multimesh.VisibleInstanceCount, 0)).Select(light => $"{cloud.Multimesh.GetInstanceTransform(light).Origin.Snapped(Vector3.One * 0.001f)}{cloud.Multimesh.GetInstanceColor(light)}"))}",
                OmniLight3D lamp => $" {lamp.LightEnergy:0.000}",
                _ => ""
            };
        }));

    // Two materials are the same when they show the same picture in the same coat.
    private string Paint(Material? material)
        => material is ShaderMaterial shown ? $"{shown.Shader.GetRid()} {shown.GetShaderParameter("picture").AsGodotObject()?.GetInstanceId()} {shown.GetShaderParameter("coat")}" : $"{material?.GetRid()}";

    private IEnumerable<Node> Nodes(Node body)
        => body.GetChildren().SelectMany(Nodes).Prepend(body);

    private IEnumerable<Vector3[]> Triangles(Node body)
        => Nodes(body).OfType<MeshInstance3D>().Where(part => part.Mesh is ArrayMesh && part.IsVisibleInTree()).SelectMany(part => probe.Triangles(part.Mesh).Select(face => new[] { part.GlobalTransform * face.Corners[0], part.GlobalTransform * face.Corners[1], part.GlobalTransform * face.Corners[2] }));

    private void Clear(Node body)
    {
        Stage.RemoveChild(body);
        body.Free();
    }
}
