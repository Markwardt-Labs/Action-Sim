namespace Markwardt.LingeringSky;

/// <summary>How the arms of a body follow what it holds: a tool goes its own way, and the hands are where it is.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class GraspTests(Node testScene) : TestClass(testScene)
{
    private readonly ClipLibrary clips = new();

    /// <summary>A tool passes through every hold it was given, at its tick, and stays with the first one before and the last one after.</summary>
    [Test]
    public void AToolPassesThroughEveryHold()
    {
        Grasp low = new(new Vector3(0, -0.2f, 0.3f), Vector3.Forward, Vector3.Down);
        Grasp high = new(new Vector3(-0.2f, 0.3f, 0.2f), new Vector3(0, 2, 0), Vector3.Back, -0.2f, 0, 0.3f, 1, 1);
        Grasp far = new(new Vector3(0, 0, 0.5f), Vector3.Back, Vector3.Down, 0.1f);
        Wield wield = new(new GraspBeat(0, low), new GraspBeat(10, high), new GraspBeat(16, far));
        wield.At(-5).ShouldBe(low);
        wield.At(0).ShouldBe(low);
        wield.At(16).ShouldBe(far);
        wield.At(40).ShouldBe(far);
        Grasp there = wield.At(10);
        there.Grip.DistanceTo(high.Grip).ShouldBeLessThan(0.001f);
        there.Way.DistanceTo(Vector3.Up).ShouldBeLessThan(0.001f);
        (there.Apart, there.Both, there.Slide, there.Follow, there.Around).ShouldBe((-0.2f, 0, 0.3f, 1, 1));
        Grasp between = wield.At(5);
        between.Both.ShouldBe(0.5f, 0.001f);
        between.Slide.ShouldBe(0.15f, 0.001f);
        between.Grip.Y.ShouldBeInRange(-0.1f, 0.25f);
        low.Toward(high, 0.5f).Way.DistanceTo((Vector3.Forward + Vector3.Up) * 0.5f).ShouldBeLessThan(0.001f);
    }

    /// <summary>The right hand holds a tool where and how it is told to and the left one takes hold of the same shaft, whichever way it points and on whichever body.</summary>
    [Test]
    public void BothHandsAreOnTheShaft()
    {
        PoseBender bender = new(clips.Rig);
        BodyPose pose = new();

        foreach (Vector3 way in new Vector3[] { new(0.3f, 0.1f, 0.95f), new(-0.5f, 0.8f, 0.1f), new(1, 0.2f, 0.1f), new(0, -0.6f, 0.8f), new(0.2f, 1, 0) })
        {
            clips.Clip("UAL1/Idle").Sample(0, pose);
            Vector3 grip = new(-0.14f, -0.12f, 0.28f);
            bender.Wield(pose, new Grasp(grip, way, way.Cross(Vector3.Left) + new Vector3(0, 0, 0.01f), 0.24f, 1, 0, 0), 1, -9, 1);
            Transform3D right = bender.Held(pose, -1);
            Transform3D left = bender.Held(pose, 1);
            right.Origin.DistanceTo(bender.At(pose, BodyBone.UpperChest).Origin + grip).ShouldBeLessThan(0.03f, way.ToString());
            right.Basis.Y.Normalized().AngleTo(way.Normalized()).ShouldBeLessThan(0.02f, way.ToString());
            Vector3 along = left.Origin - right.Origin;
            along.Cross(way.Normalized()).Length().ShouldBeLessThan(0.02f, way.ToString());
            along.Dot(way.Normalized()).ShouldBeGreaterThan(0.05f, way.ToString());
        }

        // A tool that would reach into the ground is held level enough not to.
        clips.Clip("UAL1/Idle").Sample(0, pose);
        bender.Wield(pose, new Grasp(new Vector3(-0.1f, -0.3f, 0.3f), new Vector3(0, -1, 0.4f), Vector3.Back, 0.2f, 0, 0, 0), 2, 0.05f, 1);
        Transform3D held = bender.Held(pose, -1);
        (held.Origin + (held.Basis.Y.Normalized() * 2)).Y.ShouldBe(0.05f, 0.05f);
    }

    /// <summary>What a body that spins holds goes around with it and does not leap to its other side when the chest shows its back.</summary>
    [Test]
    public void AToolGoesAroundWithABodyThatSpins()
    {
        PoseBender bender = new(clips.Rig);
        BodyPose pose = new();
        Transform3D? before = null;

        for (int degrees = 0; degrees <= 360; degrees += 3)
        {
            clips.Clip("UAL1/Idle").Sample(0, pose);
            bender.Twist(pose, BodyBone.Hips, new Quaternion(Vector3.Up, Mathf.DegToRad(degrees)));
            bender.Wield(pose, new Grasp(new Vector3(-0.2f, 0.1f, 0.2f), new Vector3(-0.3f, 0.6f, -0.7f), new Vector3(0.2f, 0.8f, 0.5f), -0.26f, Around: 1), 1, -9, 1);
            Transform3D now = bender.Held(pose, -1);

            if (before is { } last)
            {
                now.Origin.DistanceTo(last.Origin).ShouldBeLessThan(0.09f, $"at {degrees}");
                now.Basis.Y.AngleTo(last.Basis.Y).ShouldBeLessThan(0.3f, $"at {degrees}");
            }

            before = now;
        }
    }

    /// <summary>A bone is turned in the space the body stands in, whatever it hangs on, and carries what goes along with it.</summary>
    [Test]
    public void ABoneIsTurnedInTheSpaceOfTheBody()
    {
        PoseBender bender = new(clips.Rig);
        BodyPose pose = new();
        clips.Clip("UAL1/Sword_Idle").Sample(0, pose);
        Transform3D before = bender.At(pose, BodyBone.Head);
        Transform3D nose = bender.Along(pose, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 0.05f, 0.12f)));
        Quaternion turn = new(Vector3.Up, 0.8f);
        bender.Twist(pose, BodyBone.Head, turn);
        Transform3D after = bender.At(pose, BodyBone.Head);
        after.Origin.DistanceTo(before.Origin).ShouldBeLessThan(0.0001f);
        after.Basis.GetRotationQuaternion().AngleTo((turn * before.Basis.GetRotationQuaternion()).Normalized()).ShouldBeLessThan(0.005f);
        Transform3D turned = bender.Along(pose, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 0.05f, 0.12f)));
        turned.Origin.DistanceTo(before.Origin + (turn * (nose.Origin - before.Origin))).ShouldBeLessThan(0.001f);
    }

    /// <summary>Hands that carry something are as far apart as it is wide, as far as the arms allow.</summary>
    [Test]
    public void HandsAreAtTheSidesOfWhatTheyCarry()
    {
        PoseBender bender = new(clips.Rig);
        BodyPose pose = new();
        float narrow = Apart(0.12f, 1);
        float wide = Apart(0.24f, 1);
        narrow.ShouldBe(0.24f, 0.06f);
        wide.ShouldBe(0.48f, 0.06f);
        Apart(0.24f, 0).ShouldBe(Apart(0.12f, 0));

        float Apart(float half, float weight)
        {
            clips.Clip("UAL2/Walk_Carry").Sample(0, pose);
            bender.Embrace(pose, half, weight);
            return bender.At(pose, BodyBone.LeftHand).Origin.DistanceTo(bender.At(pose, BodyBone.RightHand).Origin);
        }
    }
}
