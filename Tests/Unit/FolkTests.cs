namespace Markwardt.LingeringSky;

/// <summary>The people of the story: everybody is in the book, looks like nobody else and can be shown at whatever they are busy with.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class FolkTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ModelKit kit = new();
    private readonly ClipLibrary clips = new();
    private readonly Wardrobe wardrobe = new();
    private readonly ErrorWatch watch = new();
    private readonly float frame = SimTime.Delta;
    private WorldViews? views;
    private Node3D? stage;

    private WorldViews Views => views ??= Make();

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

    /// <summary>Everybody is in the book in the order of their numbers, with a name, a voice and clothes the wardrobe has, and no two of them look the same. The outsiders share a name and hide their faces.</summary>
    [Test]
    public void EverybodyIsInTheBook()
    {
        FolkBook book = new(wardrobe);
        book.All.Select(person => person.Who).ShouldBe(Enum.GetValues<Townsfolk>());
        book.All.Select(person => person.Name).ShouldBe(["Posy", "Orrin", "Maud", "Dot", "The Chandler", "Nell", "Wystan", "Ida", "Jory", "Merrin", "Osk", "Tace", "Hale", "Masked Figure", "Masked Figure", "Masked Figure", "Bess", "Odo", "Tilda", "Gil", "Hob", "Winnie", "Avice", "Rafe", "Linnet", "Pim", "Sorrel", "Cuthbert", "Greta", "Barnaby", "Perrin", "Alwin", "Marnie", "Fenner", "Tobit", "Corwin", "Hester", "Osgood", "Isolde", "Basil", "Edda", "Bettany", "Aldous", "Yara", "Ferris", "Orla", "Silas", "Ronan", "Elsbeth", "Ingram", "Merle", "Sunniva", "Thane", "Mabel", "Leopold", "Philippa", "Coralie", "Agnes", "Barrow", "Tuck", "Lucan", "Mr. Pell", "Isaura", "Dunstan"]);
        book.All.Select(person => person.Look).Distinct().Count().ShouldBe(book.All.Count);
        book.All.Select(person => (person.Look[LookPart.Outfit], person.Look[LookPart.Hair], person.Look[LookPart.HairColor])).Distinct().Count().ShouldBeGreaterThanOrEqualTo(book.All.Count - 2);

        foreach (FolkDefinition person in book.All)
        {
            book[person.Who].ShouldBeSameAs(person);
            bool isOutsider = person.Who is Townsfolk.Cas or Townsfolk.Vell or Townsfolk.Outsider;
            person.Voice.ShouldBeOneOf(isOutsider ? [SoundKind.VoiceMask] : [SoundKind.VoiceLow, SoundKind.VoiceMiddle, SoundKind.VoiceHigh], person.Name);
            person.Pitch.ShouldBeInRange(0.7f, 1.4f, person.Name);
            person.Scale.ShouldBeInRange(IsChild(person.Who) ? 0.65f : 0.9f, IsChild(person.Who) ? 0.8f : 1.15f, person.Name);
            person.Breadth.ShouldBeInRange(0.9f, 1.2f, person.Name);
            person.Stoop.ShouldBeInRange(0, 0.3f, person.Name);
            clips.Has(person.Walk).ShouldBeTrue(person.Name);
            wardrobe.Outfit(person.Look).IsOffered.ShouldBe(!isOutsider, person.Name);
            (wardrobe.Hair(person.Look).Name == "Mask").ShouldBe(isOutsider, person.Name);

            foreach (LookPart part in Enum.GetValues<LookPart>())
            {
                person.Look[part].ShouldBeInRange(0, Math.Max(wardrobe.Count(part) - 1, 0), $"{person.Name}: {part}");
            }
        }

        book[(Townsfolk)200].ShouldBeSameAs(book.All[0]);
        book[(Townsfolk)(-1)].ShouldBeSameAs(book.All[0]);
    }

    /// <summary>Everybody has a body that stands on the ground, about as tall as a grown person or, for the children, up to the chest of one, with their face on it.</summary>
    [Test]
    public void EverybodyHasABody()
    {
        foreach (Townsfolk who in Enum.GetValues<Townsfolk>())
        {
            FolkView view = Views.Folk(new FolkState { Who = who }, true);
            Stage.AddChild(view);
            Vector3 place = new((int)who * 2, 0, 3);
            view.Show(new FolkState { Who = who }, place, 0.6f, null, frame);
            view.Person.Who.ShouldBe(who);
            view.Position.ShouldBe(place, who.ToString());
            view.Rotation.Y.ShouldBe(0.6f, 0.0001f, who.ToString());
            float size = IsChild(who) ? 0.75f : 1;
            view.Crown.Y.ShouldBeInRange(1.45f * size, 2.1f * size, who.ToString());
            view.Chest.Y.ShouldBeInRange(0.85f * size, 1.4f * size, who.ToString());
            Bone(view, BodyBone.LeftFoot).GlobalPosition.Y.ShouldBeInRange(0.02f, 0.16f, who.ToString());
            Parts(view).ShouldAllBe(part => part.Mesh != null && part.MaterialOverride != null, who.ToString());
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every gesture is shown in one piece, from the moment it begins, with what the hands need for it and nothing else.</summary>
    [Test]
    public void EveryGestureIsShown()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Osk }, true);
        Stage.AddChild(view);

        foreach (FolkGesture gesture in Enum.GetValues<FolkGesture>())
        {
            Play(view, new FolkState { Who = Townsfolk.Osk, Gesture = gesture }, 150);
            view.Thing.ShouldBe(gesture switch
            {
                FolkGesture.Sweep => FolkThing.Broom,
                FolkGesture.Oil => FolkThing.OilCan,
                FolkGesture.Tar => FolkThing.TarBrush,
                FolkGesture.Carry => view.Person.Load,
                FolkGesture.Mend => FolkThing.Spanner,
                FolkGesture.Garden => FolkThing.Trowel,
                FolkGesture.Lantern => FolkThing.Lantern,
                FolkGesture.Fiddle => FolkThing.Fiddle,
                FolkGesture.Pole => FolkThing.Pole,
                FolkGesture.Hold => FolkThing.Letter,
                FolkGesture.Whistle => FolkThing.Whistle,
                _ => FolkThing.None
            }, gesture.ToString());
            float head = Bone(view, BodyBone.Head).GlobalPosition.Y;

            if (gesture == FolkGesture.Lie)
            {
                head.ShouldBeLessThan(0.5f, gesture.ToString());
            }
            else
            {
                head.ShouldBeGreaterThan(0.75f, gesture.ToString());
            }
        }

        // A number nobody knows, as it may come off the network, is no reason to fall over.
        Play(view, new FolkState { Who = Townsfolk.Osk, Gesture = (FolkGesture)99 }, 30);
        Bone(view, BodyBone.Head).GlobalPosition.Y.ShouldBeGreaterThan(1.2f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whoever sits has the thighs on the bench, the feet on the ground ahead of it and the back upright.</summary>
    [Test]
    public void ABenchIsSatOn()
    {
        foreach (Townsfolk who in new[] { Townsfolk.Wystan, Townsfolk.Ida, Townsfolk.Orrin })
        {
            FolkView view = Views.Folk(new FolkState { Who = who }, true);
            Stage.AddChild(view);

            foreach (FolkGesture gesture in new[] { FolkGesture.Sit, FolkGesture.SitTalk })
            {
                string name = $"{who}: {gesture}";
                Play(view, new FolkState { Who = who, Gesture = gesture }, 90);
                Vector3 hip = Bone(view, BodyBone.LeftUpperLeg).GlobalPosition;
                Vector3 knee = Bone(view, BodyBone.LeftLowerLeg).GlobalPosition;
                Vector3 foot = Bone(view, BodyBone.LeftFoot).GlobalPosition;
                hip.Y.ShouldBeInRange(0.47f, 0.62f, name);
                hip.Z.ShouldBeLessThan(0, name);
                knee.Y.ShouldBeInRange(0.42f, 0.62f, name);
                knee.Z.ShouldBeGreaterThan(-0.05f, name);
                foot.Y.ShouldBeInRange(0.02f, 0.17f, name);
                foot.Z.ShouldBeGreaterThan(-0.05f, name);
                Bone(view, BodyBone.Head).GlobalPosition.Y.ShouldBeGreaterThan(0.95f, name);
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whoever moves walks or runs, whatever they were busy with, and carries on with it once they stand again.</summary>
    [Test]
    public void WhoeverMovesWalks()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Nell }, true);
        Stage.AddChild(view);
        FolkState state = new() { Who = Townsfolk.Nell, Gesture = FolkGesture.Fold };
        Play(view, state, 60);
        Node3D foot = Bone(view, BodyBone.LeftFoot);
        float still = Swing(0);
        still.ShouldBeLessThan(0.03f);
        float walk = Swing(1.3f);
        float run = Swing(4.5f);
        walk.ShouldBeGreaterThan(0.25f);
        run.ShouldBeGreaterThan(walk);
        Swing(0);
        Swing(0).ShouldBeLessThan(0.03f);
        watch.Found.ShouldBeEmpty();

        // How far a foot moves ahead and back against the body.
        float Swing(float pace)
        {
            List<float> places = [];
            Vector3 from = view.Position;

            for (int tick = 0; tick < 150; tick++)
            {
                view.Show(state, from + new Vector3(0, 0, pace * tick * frame), 0, null, frame);
                places.Add(foot.GlobalPosition.Z - view.Position.Z);
            }

            return places.TakeLast(90).Max() - places.TakeLast(90).Min();
        }
    }

    /// <summary>Whoever is given something to look at turns the head toward it, as far as a neck allows, and loses interest in what is behind them.</summary>
    [Test]
    public void AHeadTurnsToWhatItLooksAt()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Hale }, true);
        Stage.AddChild(view);
        FolkState state = new() { Who = Townsfolk.Hale };
        Node3D head = Bone(view, BodyBone.Head);
        Quaternion ahead = Turned(null);
        Vector3 Gaze(Vector3? focus)
            => Turned(focus) * ahead.Inverse() * Vector3.Back;
        Gaze(new Vector3(3, 1.5f, 3)).X.ShouldBeGreaterThan(0.35f);
        Gaze(new Vector3(-3, 1.5f, 3)).X.ShouldBeLessThan(-0.35f);
        Gaze(new Vector3(0, 4, 3)).Y.ShouldBeGreaterThan(0.2f);
        Gaze(new Vector3(0, 0, 2)).Y.ShouldBeLessThan(-0.15f);
        MathF.Abs(Gaze(new Vector3(0.3f, 1.5f, -4)).X).ShouldBeLessThan(0.2f);
        watch.Found.ShouldBeEmpty();

        Quaternion Turned(Vector3? focus)
        {
            for (int tick = 0; tick < 120; tick++)
            {
                view.Show(state, Vector3.Zero, 0, focus, frame);
            }

            return head.GlobalBasis.GetRotationQuaternion();
        }
    }

    /// <summary>Whoever says something moves the head with the words, and holds it still when done.</summary>
    [Test]
    public void AHeadMovesWithTheWords()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Dot }, true);
        Stage.AddChild(view);
        FolkState state = new() { Who = Townsfolk.Dot };
        float quiet = Stir(false);
        float talking = Stir(true);
        talking.ShouldBeGreaterThan(quiet * 2);
        Stir(false);
        Stir(false).ShouldBeLessThan(talking * 0.5f);
        watch.Found.ShouldBeEmpty();

        float Stir(bool isTalking)
        {
            view.IsTalking = isTalking;
            float way = 0;
            Quaternion? before = null;

            for (int tick = 0; tick < 150; tick++)
            {
                view.Show(state, Vector3.Zero, 0, null, frame);
                Quaternion now = Bone(view, BodyBone.Head).GlobalBasis.GetRotationQuaternion();
                way += before is { } last ? 2 * MathF.Acos(Math.Clamp(MathF.Abs(now.Dot(last)), 0, 1)) : 0;
                before = now;
            }

            return way;
        }
    }

    /// <summary>What is carried in both arms is between the hands, in front of the body, for as long as somebody carries it, on the way too.</summary>
    [Test]
    public void WhatIsCarriedIsBetweenTheHands()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Merrin }, true);
        Stage.AddChild(view);

        foreach (float pace in new[] { 0, 1.2f })
        {
            FolkState state = new() { Who = Townsfolk.Merrin, Holds = PropKind.Basket };

            for (int tick = 0; tick < 90; tick++)
            {
                view.Show(state, new Vector3(0, 0, pace * tick * frame), 0, null, frame);
            }

            Vector3 hands = view.Hands.GlobalPosition - view.Position;
            hands.Y.ShouldBeInRange(0.8f, 1.25f);
            hands.Z.ShouldBeInRange(0.2f, 0.6f);
            MathF.Abs(hands.X).ShouldBeLessThan(0.12f);
            Bone(view, BodyBone.LeftHand).GlobalPosition.X.ShouldBeGreaterThan(0.08f);
            Bone(view, BodyBone.RightHand).GlobalPosition.X.ShouldBeLessThan(-0.08f);
            view.Thing.ShouldBe(FolkThing.None);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Somebody who grows faint is painted with a material one can see through, keeps the picture on it, and is all there again when it passes. At a hundred nothing is left of them.</summary>
    [Test]
    public void SomebodyGrowsFaint()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Dot }, true);
        Stage.AddChild(view);
        view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Carry }, Vector3.Zero, 0, null, frame);
        MeshInstance3D[] parts = Parts(view);
        Material[] solid = [.. parts.Select(part => part.MaterialOverride)];
        view.Visible.ShouldBeTrue();

        foreach (int faint in new[] { 1, 50, 99 })
        {
            view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Carry, Faint = faint }, Vector3.Zero, 0, null, frame);
            view.Visible.ShouldBeTrue();

            foreach ((MeshInstance3D part, Material before) in parts.Zip(solid))
            {
                part.GetInstanceShaderParameter("faint").AsSingle().ShouldBe(faint / 100f, 0.001f);
                part.MaterialOverride.ShouldNotBeSameAs(before);
                ShaderMaterial skin = part.MaterialOverride.NextPass.ShouldBeOfType<ShaderMaterial>();
                skin.GetShaderParameter("picture").AsGodotObject().ShouldBeSameAs(((ShaderMaterial)before).GetShaderParameter("picture").AsGodotObject());
            }
        }

        view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Carry, Faint = 100 }, Vector3.Zero, 0, null, frame);
        view.Visible.ShouldBeFalse();
        view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Carry }, Vector3.Zero, 0, null, frame);
        view.Visible.ShouldBeTrue();
        parts.Select(part => part.MaterialOverride).ShouldBe(solid);

        // What somebody faint takes up is as faint as they are.
        view.Show(new FolkState { Who = Townsfolk.Dot, Gesture = FolkGesture.Sweep, Faint = 60 }, Vector3.Zero, 0, null, frame);
        Parts(view).ShouldAllBe(part => MathF.Abs(part.GetInstanceShaderParameter("faint").AsSingle() - 0.6f) < 0.001f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A client is shown the people of the place its own player is in, with what they carry in their arms, and nobody from anywhere else. They leave with the frame that no longer has them.</summary>
    [Test]
    public void FolkAreShownWhereThePlayerIs()
    {
        TestGame game = new();
        GameClient own = game.Join("Ada");
        GameClient other = game.Join("Bo");
        game.RunUntil(() => own.Status == ClientStatus.Playing && other.Status == ClientStatus.Playing && own.Prediction is not null).ShouldBeTrue();
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        WorldView world = new(Views, content, wardrobe, effects);
        Stage.AddChild(world);
        world.Update(own, frame);
        SceneId here = world.Self.ShouldNotBeNull().Scene;
        SceneId elsewhere = here == SceneId.Town ? SceneId.Train : SceneId.Town;
        FolkState dot = new() { Who = Townsfolk.Dot, Scene = here, Position = new Vector3(2, 0, 1), Yaw = 0.5f, Holds = PropKind.Tray, Look = other.PlayerId };
        FolkState orrin = new() { Who = Townsfolk.Orrin, Scene = elsewhere, Position = new Vector3(-2, 0, 1) };
        PlayerState rival = StateCodec<PlayerState>.Read(own.Frames.Latest.Entities[other.PlayerId].Values);
        rival.Carry = PropKind.Basket;

        Arrive((9001, EntityType.Folk, StateCodec<FolkState>.Write(dot)), (9002, EntityType.Folk, StateCodec<FolkState>.Write(orrin)), (other.PlayerId, EntityType.Player, StateCodec<PlayerState>.Write(rival)));
        FolkView view = world.Person(Townsfolk.Dot).ShouldNotBeNull();
        view.Person.Name.ShouldBe("Dot");
        view.Position.DistanceTo(dot.Position).ShouldBeLessThan(0.02f);
        view.Rotation.Y.ShouldBe(0.5f, 0.01f);
        view.Hands.GetChild(0).Name.ToString().ShouldBe(nameof(PropKind.Tray));
        world.Person(Townsfolk.Orrin).ShouldBeNull();
        world.CenterOf(9001).ShouldNotBeNull();
        world.Targets.ShouldNotContain(target => target.Id == 9001);
        world.Player(other.PlayerId).ShouldNotBeNull().Hands.GetChildCount().ShouldBe(1);

        dot.Holds = PropKind.Loaf;
        orrin.Scene = here;
        rival.Carry = PropKind.None;
        Arrive((9001, EntityType.Folk, StateCodec<FolkState>.Write(dot)), (9002, EntityType.Folk, StateCodec<FolkState>.Write(orrin)), (other.PlayerId, EntityType.Player, StateCodec<PlayerState>.Write(rival)));
        world.Person(Townsfolk.Dot).ShouldBeSameAs(view);
        view.Hands.GetChildCount().ShouldBe(1);
        view.Hands.GetChild(0).Name.ToString().ShouldBe(nameof(PropKind.Loaf));
        world.Person(Townsfolk.Orrin).ShouldNotBeNull().Person.Name.ShouldBe("Orrin");
        world.Player(other.PlayerId).ShouldNotBeNull().Hands.GetChildCount().ShouldBe(0);

        dot.Scene = elsewhere;
        dot.Holds = PropKind.None;
        Arrive((9001, EntityType.Folk, StateCodec<FolkState>.Write(dot)));
        world.Person(Townsfolk.Dot).ShouldBeNull();
        world.Person(Townsfolk.Orrin).ShouldBeNull();
        watch.Found.ShouldBeEmpty();

        // Hands the client a newer frame that has these besides what is there, and shows it.
        void Arrive(params (int Id, EntityType Type, int[] Values)[] records)
        {
            WorldFrame latest = own.Frames.Latest;
            Dictionary<int, EntityRecord> entities = latest.Entities.Where(entity => entity.Value.Type != EntityType.Folk).ToDictionary();
            entities[World.StoryId] = new EntityRecord(EntityType.Story, StateCodec<StoryState>.Write(new StoryState { Scene = here }));

            foreach ((int id, EntityType type, int[] values) in records)
            {
                entities[id] = new EntityRecord(type, values);
            }

            own.Frames.Add(new WorldFrame(latest.Tick + 1, entities));

            for (int tick = 0; tick < 40; tick++)
            {
                own.Update(frame);
                world.Update(own, frame);
            }
        }
    }

    /// <summary>The people who only live in the town are dressed two at a time, the nearest first and none before the people of the story, nobody waits for them, and they fade in once they are ready.</summary>
    [Test]
    public void TheTownIsDressedOneAfterTheOther()
    {
        TestGame game = new();
        GameClient own = game.Join("Ada");
        game.RunUntil(() => own.Status == ClientStatus.Playing && own.Prediction is not null).ShouldBeTrue();
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        WorldView world = new(Make(), content, wardrobe, effects);
        Stage.AddChild(world);
        world.Update(own, frame);
        SceneId here = world.Self.ShouldNotBeNull().Scene;
        Townsfolk[] crowd = [Townsfolk.Dot, Townsfolk.Perrin, Townsfolk.Alwin, Townsfolk.Marnie, Townsfolk.Fenner];
        WorldFrame latest = own.Frames.Latest;
        Dictionary<int, EntityRecord> entities = new(latest.Entities) { [World.StoryId] = new EntityRecord(EntityType.Story, StateCodec<StoryState>.Write(new StoryState { Scene = here })) };

        for (int index = 0; index < crowd.Length; index++)
        {
            entities[9001 + index] = new EntityRecord(EntityType.Folk, StateCodec<FolkState>.Write(new FolkState { Who = crowd[index], Scene = here, Position = world.SelfPosition + new Vector3(2 + (index * 3), 0, 0) }));
        }

        own.Frames.Add(new WorldFrame(latest.Tick + 1, entities));
        List<Townsfolk> order = [];
        Stopwatch waited = Stopwatch.StartNew();
        bool isFading = false;

        while (order.Count < crowd.Length && waited.Elapsed.TotalSeconds < 60)
        {
            own.Update(frame);
            world.Update(own, frame);
            FolkView[] people = [.. crowd.Select(world.Person).OfType<FolkView>()];
            people.Count(view => view.IsAwaited && view.Person.Who.IsResident).ShouldBeLessThanOrEqualTo(2);
            order.AddRange(people.Where(view => view.IsDressed && !order.Contains(view.Person.Who)).Select(view => view.Person.Who));
            isFading |= people.Any(view => view.IsDressed && view.Person.Who.IsResident && Parts(view).Any(part => part.GetInstanceShaderParameter("faint").AsSingle() is > 0.1f and < 0.9f));

            if (people.FirstOrDefault(view => view.Person.Who == Townsfolk.Dot) is { IsDressed: true } && world.Player(own.PlayerId) is { IsDressed: true })
            {
                world.IsSettled.ShouldBeTrue();
            }

            Thread.Sleep(2);
        }

        order.Count.ShouldBe(crowd.Length);
        order[0].ShouldBe(Townsfolk.Dot);
        order[1..3].ShouldBe([Townsfolk.Perrin, Townsfolk.Alwin], true);
        isFading.ShouldBeTrue();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A lantern is held up on the way as well, before the body and above the knees.</summary>
    [Test]
    public void ALanternIsHeldUpOnTheWay()
    {
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Avice }, true);
        Stage.AddChild(view);
        FolkState state = new() { Who = Townsfolk.Avice, Gesture = FolkGesture.Lantern };
        List<Vector3> hands = [];

        for (int tick = 0; tick < 150; tick++)
        {
            view.Show(state, new Vector3(0, 0, 1.2f * tick * frame), 0, null, frame);
            hands.Add(Bone(view, BodyBone.RightHand).GlobalPosition - view.Position);
        }

        view.Thing.ShouldBe(FolkThing.Lantern);
        hands.TakeLast(90).ShouldAllBe(hand => hand.Y > 0.85f && hand.Z > 0.1f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whoever is far from the camera moves in fewer pictures and is always where they are, and at the end of the town nobody is drawn.</summary>
    [Test]
    public void WhoeverIsFarOffCostsLess()
    {
        Camera3D camera = new() { Current = true };
        Stage.AddChild(camera);
        FolkView view = Views.Folk(new FolkState { Who = Townsfolk.Nell }, true);
        Stage.AddChild(view);
        Poses(10).ShouldBe(60);
        Poses(60).ShouldBe(20);
        view.Visible.ShouldBeTrue();
        Poses(120).ShouldBe(0);
        view.Visible.ShouldBeFalse();
        Poses(10).ShouldBe(60);
        view.Visible.ShouldBeTrue();
        watch.Found.ShouldBeEmpty();

        // In how many of sixty pictures the body moves its legs.
        int Poses(float away)
        {
            Node3D leg = Bone(view, BodyBone.LeftUpperLeg);
            int moved = 0;

            for (int tick = 0; tick < 120; tick++)
            {
                Vector3 place = new(0, 0, away + (1.3f * tick * frame));
                Quaternion before = leg.Quaternion;
                view.Show(new FolkState { Who = Townsfolk.Nell }, place, 0, null, frame);
                view.Position.ShouldBe(place);
                moved += tick >= 60 && !leg.Quaternion.IsEqualApprox(before) ? 1 : 0;
            }

            return moved;
        }
    }

    /// <summary>What the network carries of somebody comes out as it went in, and all of it is shown to everybody.</summary>
    [Test]
    public void FolkAreSentWhole()
    {
        FolkState state = new() { Who = Townsfolk.Vell, Scene = SceneId.LongRise, Position = new Vector3(12.5f, -3.25f, 40), Yaw = -1.2f, Gesture = FolkGesture.Climb, GestureStart = 1234, Look = 77, Holds = PropKind.MusicBox, Faint = 63 };
        FolkState back = StateCodec<FolkState>.Read(StateCodec<FolkState>.Write(state));
        (back.Who, back.Scene, back.Gesture, back.GestureStart, back.Look, back.Holds, back.Faint).ShouldBe((state.Who, state.Scene, state.Gesture, state.GestureStart, state.Look, state.Holds, state.Faint));
        back.Position.DistanceTo(state.Position).ShouldBeLessThan(0.01f);
        back.Yaw.ShouldBe(state.Yaw, 0.01f);
        SnapshotCodec.FieldCount(EntityType.Folk).ShouldBe(StateCodec<FolkState>.FieldCount);
        StateCodec<FolkState>.PublicCount.ShouldBe(StateCodec<FolkState>.FieldCount);
    }

    private WorldViews Make()
        => new(content, kit, clips, new MoveArtBook(), new FoeArtBook(), new HeroLook(new CharacterForge(clips, wardrobe), kit), wardrobe, new FolkBook(wardrobe), new PropMaker(kit, new UiKit()), new SetPieceMaker(kit, new UiKit()), new Graphics(new FakeSettings()));

    private bool IsChild(Townsfolk who)
        => who is Townsfolk.Linnet or Townsfolk.Pim;

    private void Play(FolkView view, FolkState state, int ticks)
    {
        Node3D[] joints = [.. Below(view).OfType<Node3D>()];

        for (int tick = 0; tick < ticks; tick++)
        {
            view.Show(state, Vector3.Zero, 0, null, frame);

            foreach (Node3D joint in joints.Where(IsInstanceValid))
            {
                if (!joint.Transform.IsFinite())
                {
                    throw new ShouldAssertException($"{state.Gesture} at {tick}: {joint.Name} is nowhere.");
                }
            }
        }
    }

    private bool IsInstanceValid(Node3D node)
        => GodotObject.IsInstanceValid(node) && node.IsInsideTree();

    private IEnumerable<Node> Below(Node node)
        => node.GetChildren().SelectMany(Below).Prepend(node);

    private Node3D Bone(FolkView view, BodyBone bone)
        => Below(view).OfType<Node3D>().First(node => node.Name == bone.ToString());

    private MeshInstance3D[] Parts(Node body)
        => [.. Below(body).OfType<MeshInstance3D>()];
}
