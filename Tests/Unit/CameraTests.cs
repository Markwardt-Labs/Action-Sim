#if DEBUG
namespace Markwardt.ActionSim;

/// <summary>What the camera of the story does by itself: it stays inside a room, sits where two who talk are seen, and glides along its courses.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CameraTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly float frame = 1 / 60f;
    private CameraRig? rig;

    private CameraRig Rig => rig ?? throw new InvalidOperationException("The camera was not built.");

    /// <summary>Builds a camera.</summary>
    [Setup]
    public void Open()
    {
        rig = new CameraRig(new InputBindings(), new FakeSettings());
        TestScene.AddChild(rig);
    }

    /// <summary>Takes it down.</summary>
    [Cleanup]
    public void Close()
    {
        Rig.Free();
        rig = null;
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
                Rig.Follow(feet, 0, null, frame);
                walls.HasPoint(Rig.Lens.GlobalPosition).ShouldBeTrue($"{Rig.Lens.GlobalPosition} behind a hero at {feet}");
            }

            Heading.FlatDistance(Rig.Lens.GlobalPosition, feet).ShouldBeGreaterThan(1.2f, $"{Rig.Lens.GlobalPosition} behind a hero at {feet}");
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
                    Rig.Follow(self, Heading.Of(other - self), null, frame);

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
