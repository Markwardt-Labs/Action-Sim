#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>What the camera of the story does by itself: it stays inside a room, sits where two who talk are seen, and glides along its courses.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CameraTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly float frame = 1 / 60f;
    private readonly FakeSettings settings = new();
    private CameraRig? rig;

    private CameraRig Rig => rig ?? throw new InvalidOperationException("The camera was not built.");

    /// <summary>Builds a camera.</summary>
    [Setup]
    public void Open()
    {
        InputBindings keys = new();
        keys.Install();
        new FactorySettings().Restore(settings, SettingsTab.Gameplay);
        new FactorySettings().Restore(settings, SettingsTab.Video);
        rig = new CameraRig(keys, settings);
        TestScene.AddChild(rig);
    }

    /// <summary>Takes it down.</summary>
    [Cleanup]
    public void Close()
    {
        Rig.Free();
        rig = null;
    }

    /// <summary>The camera sees as wide as the player wants, shakes as much, swings to a locked target only if wanted, and softens what lies behind a talk.</summary>
    [Test]
    public void ItDoesAsThePlayerHasSet()
    {
        settings.FieldOfView = 70;
        settings.CameraShake = 0;
        settings.IsTargetFollowed = false;
        Vector3 feet = new(0, 0, 0);
        Rig.Place(feet, 0);

        for (int time = 0; time < 120; time++)
        {
            Rig.Follow(feet, 0, null, false, 0, frame);
        }

        Rig.Lens.Fov.ShouldBe(70, 0.01f);
        float yaw = Rig.Yaw;
        Vector3 still = Rig.Lens.GlobalPosition;
        Rig.Shake(1);
        Rig.Follow(feet, 0, null, false, 0, frame);
        Rig.Lens.GlobalPosition.DistanceTo(still).ShouldBeLessThan(0.001f);

        for (int time = 0; time < 30; time++)
        {
            Rig.Follow(feet, 0, new Vector3(6, 1, 0), false, 0, frame);
        }

        Rig.Yaw.ShouldBe(yaw, 0.001f);
        settings.IsTargetFollowed = true;
        Rig.Follow(feet, 0, new Vector3(6, 1, 0), false, 0, frame);
        Rig.Yaw.ShouldNotBe(yaw);

        Rig.Lens.Attributes.ShouldBeNull();

        for (int time = 0; time < 30; time++)
        {
            Rig.Attend(feet, new Vector3(0, 1.4f, -2), null, frame);
            Rig.Follow(feet, 0, null, false, 0, frame);
        }

        Rig.Lens.Attributes.ShouldBeOfType<CameraAttributesPractical>().DofBlurFarEnabled.ShouldBeTrue();
        settings.Graphics = settings.Graphics with { HasSoftFocus = false };
        Rig.Follow(feet, 0, null, false, 0, frame);
        Rig.Lens.Attributes.ShouldBeNull();
    }

    /// <summary>In the railway car the camera stays between the walls, wherever the hero goes and looks, and keeps far enough away to show them.</summary>
    [Test]
    public void TheEyeStaysInsideTheCar()
    {
        Rig.Ground = content.Places.Ground(SceneId.Train);
        Aabb room = content.Places.Plan(SceneId.Train).ShouldNotBeNull().Room.ShouldNotBeNull();
        Rig.Room = room;
        Aabb walls = room.Grow(0.01f);
        Vector3 feet = new(0, 0, 0);
        Random random = new(5);

        for (int walk = 0; walk < 40; walk++)
        {
            Vector3 goal = new((random.NextSingle() * 2) - 1, 0, (random.NextSingle() * 10) - 5);
            Rig.Place(feet, random.NextSingle() * MathF.Tau);

            for (int time = 0; time < 40; time++)
            {
                feet = feet.MoveToward(goal, 5.4f * frame);
                Rig.Follow(feet, 0, null, false, 0, frame);
                walls.HasPoint(Rig.Lens.GlobalPosition).ShouldBeTrue($"{Rig.Lens.GlobalPosition} behind a hero at {feet}");
            }

            Heading.FlatDistance(Rig.Lens.GlobalPosition, feet).ShouldBeGreaterThan(1.2f, $"{Rig.Lens.GlobalPosition} behind a hero at {feet}");
        }
    }

    /// <summary>Outside of a fight the camera looks past the right shoulder of the hero from close by, and in one it stands back behind it. It takes about a second from one to the other, without a jerk.</summary>
    [Test]
    public void TheEyeStandsBackInAFight()
    {
        Vector3 feet = new(2, 0, 3);
        Rig.Place(feet, 0);
        Run(false, 120);
        (float near, float left) = Framing();
        near.ShouldBeInRange(4.3f, 5);
        left.ShouldBeInRange(0.03f, 0.12f);
        float before = near;
        int ticks = 0;

        while (Framing().Far < 6.2f && ticks < 200)
        {
            Run(true, 1);
            MathF.Abs(Framing().Far - before).ShouldBeLessThan(0.08f);
            before = Framing().Far;
            ticks++;
        }

        ticks.ShouldBeInRange(40, 110);
        Run(true, 60);
        Framing().Left.ShouldBe(0, 0.005f);
        Framing().Far.ShouldBe(6.4f, 0.2f);
        Run(false, 160);
        Framing().Far.ShouldBe(near, 0.05f);
        Framing().Left.ShouldBe(left, 0.005f);

        // What is locked on to is seen from as far back, whether anything else tells of a fight or not.
        for (int time = 0; time < 120; time++)
        {
            Rig.Follow(feet, 0, new Vector3(2, 1, 6), false, 0, frame);
        }

        Framing().Far.ShouldBeGreaterThan(6.2f);
        float rest = Rig.Lens.Fov;

        for (int time = 0; time < 120; time++)
        {
            Rig.Follow(feet, 0, null, false, Tuning.RunSpeed * Tuning.SprintPace, frame);
        }

        Rig.Lens.Fov.ShouldBeInRange(rest + 3, rest + 8);

        void Run(bool isWide, int times)
        {
            for (int time = 0; time < times; time++)
            {
                Rig.Follow(feet, 0, null, isWide, 0, frame);
            }
        }

        // How far the eye is from the hero's head, and how far left of the middle of the picture the hero stands, as a share of its width.
        (float Far, float Left) Framing()
        {
            Vector3 head = feet + new Vector3(0, 1.3f, 0);
            return (Rig.Lens.GlobalPosition.DistanceTo(head), 0.5f - (Rig.Lens.UnprojectPosition(head).X / Rig.GetViewport().GetVisibleRect().Size.X));
        }
    }

    /// <summary>A wall on the right pushes the camera back behind the hero instead of letting it look through, however near it is, and the hero is always in the picture, whichever way the camera turns.</summary>
    [Test]
    public void TheEyeKeepsOutOfTheWalls()
    {
        Ground ground = new(null, [new Solid { Middle = Vector2.Zero, Half = new Vector2(29, 29), Bottom = -1, Top = 0, Surface = Surface.Stone }, new Solid { Middle = new Vector2(-2, 0), Half = new Vector2(1, 20), Bottom = 0, Top = 6, Surface = Surface.Stone }, new Solid { Middle = new Vector2(6, 4), Half = new Vector2(1, 1), Bottom = 0, Top = 6, Surface = Surface.Stone }], new Rect2(-30, -30, 60, 60), null, false, []);
        Rig.Ground = ground;

        foreach (float gap in new[] { Tuning.PlayerRadius, 0.6f, 0.8f, 1.2f, 2 })
        {
            Vector3 feet = new(-1 + gap, 0, -9);
            Rig.Place(feet, 0);
            float widest = 0;

            for (int time = 0; time < 400; time++)
            {
                feet += new Vector3(0, 0, 4 * frame);

                // Turning all the way around brings the wall from the right to behind the camera and to the left.
                if (time > 150)
                {
                    using InputEventMouseMotion motion = new() { ScreenRelative = new Vector2(9, 0) };
                    Rig.IsLooking = true;
                    Rig._UnhandledInput(motion);
                }

                Rig.Follow(feet, 0, null, false, 4, frame);
                Vector3 eye = Rig.Lens.GlobalPosition;
                (time < 150 && ground.Holds(eye, 0.1f)).ShouldBeFalse($"{eye} at {time}, {gap} from the wall");
                Rig.Lens.IsPositionInFrustum(feet + new Vector3(0, 1.3f, 0)).ShouldBeTrue($"{eye} at {time}, {gap} from the wall");
                widest = time < 150 ? MathF.Max(widest, feet.X - eye.X) : widest;
            }

            (widest > 0.45f).ShouldBe(gap > 1.1f, $"{widest} at {gap} from the wall");
        }
    }

    /// <summary>Whoever the hero talks to is seen, on the open boards as well as with a wall close behind the hero.</summary>
    [Test]
    public void WhoeverSpeaksIsSeen()
    {
        ScenePlan plan = content.Places.Plan(SceneId.Town).ShouldNotBeNull();
        Ground ground = content.Places.Ground(SceneId.Town);
        TownGuide town = new(plan, ground);
        Rig.Ground = ground;

        foreach ((string name, Vector3 place) in new[] { ("bakery", town.Bakery), ("post", town.Post), ("slip", town.Slip), ("mill", town.Mill), ("platform", town.Platform), ("landing", town.Landing), ("home", town.Home) })
        {
            Vector3 other = ground.Settle(place + new Vector3(0, 1, 0));

            foreach (float turn in new[] { 0, MathF.PI * 0.5f, MathF.PI, MathF.PI * 1.5f })
            {
                Vector3 self = ground.Settle(other + (Heading.Forward(turn) * 1.3f) + new Vector3(0, 1, 0));

                if (MathF.Abs(self.Y - other.Y) > 0.6f || ground.Holds(self + new Vector3(0, 0.8f, 0), 0.3f))
                {
                    continue;
                }

                Rig.Place(self, Heading.Of(other - self));

                // The camera first lets go of the last two before it looks for a seat beside these.
                for (int time = 0; time < 130; time++)
                {
                    Rig.Follow(self, Heading.Of(other - self), null, false, 0, frame);

                    if (time > 40)
                    {
                        Rig.Attend(self, other + new Vector3(0, 1.4f, 0), null, frame);
                    }
                }

                Vector3 eye = Rig.Lens.GlobalPosition;
                ground.Holds(eye).ShouldBeFalse($"{name} from {turn}: {eye}");
                ground.Sight(eye, other + new Vector3(0, 1.4f, 0)).ShouldBe(1, $"{name} from {turn}: {eye}");
                Rig.Lens.IsPositionInFrustum(other + new Vector3(0, 1.4f, 0)).ShouldBeTrue($"{name} from {turn}: {eye}");
            }
        }
    }

    /// <summary>A course goes through its keys without a halt or a jerk, cuts where two keys share a tick, and is still at both ends.</summary>
    [Test]
    public void ACourseGlidesThroughItsKeys()
    {
        ShotCourse course = new(240, [new(0, new(0, 0, 0), Vector3.Forward, 40), new(60, new(6, 0, 0), Vector3.Forward, 50), new(120, new(12, 0, 6), Vector3.Forward, 60), new(120, new(50, 0, 0), Vector3.Back, 30), new(240, new(56, 0, 0), Vector3.Back, 30)]);

        foreach (ShotKey key in course.Keys.Where((_, index) => index != 2))
        {
            course.At(key.Tick).Eye.DistanceTo(key.Eye).ShouldBeLessThan(0.001f);
            course.At(key.Tick).Angle.ShouldBe(key.Angle, 0.001f);
        }

        float Pace(float tick)
            => (course.At(tick + 0.5f).Eye - course.At(tick - 0.5f).Eye).Length();

        Pace(0.5f).ShouldBeLessThan(0.01f);
        Pace(60).ShouldBeGreaterThan(0.08f);
        course.At(119.99f).Eye.DistanceTo(new Vector3(12, 0, 6)).ShouldBeLessThan(0.01f);
        Pace(121).ShouldBeLessThan(0.01f);
        course.At(999).Eye.ShouldBe(new Vector3(56, 0, 0));
    }

    /// <summary>A quake shakes the picture on a course of the camera and off it, as much as the player wants, and leaves nothing behind.</summary>
    [Test]
    public void AQuakeShakesThePicture()
    {
        ShotKey key = new(0, new Vector3(3, 4, 5), new Vector3(60, 40, -80), 50);
        Rig.Take(key, frame);
        Vector3 still = -Rig.Lens.GlobalBasis.Z;
        Swing(1).ShouldBeInRange(0.01f, 0.06f);
        Swing(0.2f).ShouldBeInRange(0.001f, 0.012f);
        settings.CameraShake = 0;
        Swing(1).ShouldBe(0, 0.0001f);
        settings.CameraShake = 1;
        Swing(0).ShouldBe(0, 0.0001f);

        float Swing(float quake)
        {
            float most = 0;
            Rig.Quake = quake;

            for (int time = 0; time < 60; time++)
            {
                Rig.Take(key, frame);
                most = MathF.Max(most, still.AngleTo(-Rig.Lens.GlobalBasis.Z));
            }

            return most;
        }
    }

    /// <summary>No shot of the story jerks: between its cuts the camera never changes its pace from one tick to the next by more than a little.</summary>
    [Test]
    public void NoShotJerks()
    {
        foreach ((ShotId id, ShotCourse shot) in content.Shots.All)
        {
            HashSet<int> cuts = [.. shot.Keys.GroupBy(key => key.Tick).Where(keys => keys.Count() > 1).Select(keys => keys.Key)];

            for (int tick = 1; tick < shot.Length; tick++)
            {
                if (cuts.Contains(tick) || cuts.Contains(tick + 1))
                {
                    continue;
                }

                Vector3 before = shot.At(tick).Eye - shot.At(tick - 1).Eye;
                Vector3 after = shot.At(tick + 1).Eye - shot.At(tick).Eye;
                (after - before).Length().ShouldBeLessThan(0.03f, $"{id} at {tick}");
            }
        }
    }
}
#endif
