namespace Markwardt.LingeringSky;

/// <summary>Has a body make the gestures that go along with words, over whatever its legs do: a nod, a shrug, a hand held out.</summary>
/// <param name="clips">The animations.</param>
/// <param name="bender">Bends the body.</param>
internal sealed class Mime(IClipLibrary clips, PoseBender bender)
{
    private readonly BodyPose scratch = new();
    private readonly ArmPose waving = new(new(-0.8f, 0.34f, 0.24f), new(-0.2f, 0.96f, 0.16f), new(1, 0.1f, 0), 0.4f);
    private readonly ArmPose pointing = new(new(-0.3f, 0, 0.95f), new(-0.12f, 0.12f, 0.98f), new(0.6f, 0.8f, 0), 0.3f);
    private readonly ArmPose shrugging = new(new(-0.42f, -0.88f, 0.14f), new(-0.74f, 0.12f, 0.66f), new(-0.2f, 0.5f, 0.84f), 0.6f);
    private readonly ArmPose giving = new(new(-0.2f, -0.74f, 0.64f), new(0.02f, 0.06f, 1), new(-0.8f, 0.5f, 0.3f), 0.5f);
    private readonly ArmPose resting = new(new(-0.78f, -0.58f, -0.22f), new(0.72f, -0.6f, 0.36f), new(0.5f, -0.6f, 0.6f), 0.8f);
    private readonly ArmPose folded = new(new(-0.24f, -0.94f, 0.24f), new(0.86f, 0.06f, 0.5f), new(0.1f, 0.9f, 0.4f), 0.8f);
    private readonly ArmPose cheering = new(new(-0.62f, 0.76f, 0.16f), new(-0.16f, 0.97f, 0.16f), new(0.6f, 0.3f, 0.7f), 0.5f);
    private readonly ArmPose shielding = new(new(-0.52f, -0.5f, 0.62f), new(-0.1f, 0.82f, 0.56f), new(0.9f, 0.3f, 0.2f), 0.6f);
    private readonly ArmPose beckoning = new(new(-0.34f, -0.6f, 0.72f), new(-0.16f, 0.42f, 0.88f), new(0.9f, 0.2f, 0.1f), 0.5f);

    /// <summary>Makes a gesture.</summary>
    /// <param name="pose">The pose of the body, which is changed.</param>
    /// <param name="gesture">The gesture. Any that is not made with the hands or the head alone changes nothing.</param>
    /// <param name="since">The seconds since it began.</param>
    /// <param name="clock">The seconds that have passed at all.</param>
    /// <param name="weight">How far to go.</param>
    public void Act(BodyPose pose, FolkGesture gesture, float since, float clock, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        switch (gesture)
        {
            case FolkGesture.Nod:
                Tip(pose, new Quaternion(Vector3.Right, 0.24f * weight * MathF.Max(MathF.Sin(since * 9.5f), -0.3f) * Window(since, 0.1f, 1.2f)));
                break;

            case FolkGesture.Shake:
                Tip(pose, new Quaternion(Vector3.Up, 0.36f * weight * MathF.Sin(since * 8.4f) * Window(since, 0.15f, 1.5f)));
                break;

            case FolkGesture.Shrug:
                float lift = weight * Window(since, 0.28f, 1.7f);
                Both(pose, shrugging, lift);
                Tip(pose, new Quaternion(Vector3.Back, 0.16f * lift) * new Quaternion(Vector3.Right, -0.06f * lift));
                break;

            case FolkGesture.Give:
                bender.Arm(pose, -1, giving, weight * Ease(since / 0.35f));
                bender.Twist(pose, BodyBone.Spine, new Quaternion(Vector3.Right, 0.08f * weight * Ease(since / 0.4f)));
                break;

            case FolkGesture.Hips:
                Both(pose, resting, weight);
                break;

            case FolkGesture.Think:
                bender.Arm(pose, 1, folded, weight);
                Transform3D chin = bender.Along(pose, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(-0.02f, -0.045f, 0.1f)));
                bender.Reach(pose, -1, chin.Origin, chin.Basis * new Vector3(0.5f, 0.8f, 0.3f), chin.Basis * new Vector3(-0.3f, 0.2f, 0.9f), false, weight);
                Tip(pose, new Quaternion(Vector3.Back, -0.09f * weight) * new Quaternion(Vector3.Right, 0.07f * weight));
                break;

            case FolkGesture.Cheer:
                float bounce = MathF.Abs(MathF.Sin(since * 7.5f));
                Both(pose, cheering with { Lower = cheering.Lower + new Vector3(0.16f * MathF.Sin(since * 15), 0, 0) }, weight);
                pose.Hips += Vector3.Up * (0.055f * bounce * weight);
                Tip(pose, new Quaternion(Vector3.Right, -0.14f * weight));
                break;

            case FolkGesture.Crouch:
                clips.Clip("UAL1/Crouch_Idle").Sample(clock, scratch, true);
                pose.Blend(scratch, weight);
                break;

            case FolkGesture.Startle:
                float shock = weight * Window(since, 0.09f, 1.1f);
                Both(pose, shielding, shock);
                bender.Twist(pose, BodyBone.Spine, new Quaternion(Vector3.Right, -0.2f * shock));
                Tip(pose, new Quaternion(Vector3.Right, -0.1f * shock));
                break;

            case FolkGesture.Heart:
                Transform3D heart = bender.Along(pose, BodyBone.UpperChest, new Transform3D(Basis.Identity, new Vector3(0.035f, 0.03f, 0.135f)));
                bender.Reach(pose, -1, heart.Origin, heart.Basis * new Vector3(0.5f, 0.86f, 0), heart.Basis * new Vector3(0.1f, 0, 1), false, weight);
                Tip(pose, new Quaternion(Vector3.Right, 0.1f * weight));
                break;

            case FolkGesture.Beckon:
                float call = 0.5f + (0.5f * MathF.Sin(clock * 7));
                bender.Arm(pose, -1, beckoning with { Lower = beckoning.Lower + new Vector3(0, 0.7f * call, -0.45f * call) }, weight);
                break;
        }
    }

    /// <summary>Makes one of the gestures the people of the story have clips or ways of their own for, on a body that only stands.</summary>
    /// <param name="pose">The pose of the body, which is changed.</param>
    /// <param name="gesture">The gesture.</param>
    /// <param name="since">The seconds since it began.</param>
    /// <param name="clock">The seconds that have passed at all.</param>
    /// <param name="weight">How far to go.</param>
    public void Copy(BodyPose pose, FolkGesture gesture, float since, float clock, float weight)
    {
        switch (gesture)
        {
            case FolkGesture.Wave:
                bender.Arm(pose, -1, waving with { Lower = waving.Lower + new Vector3(0.42f * MathF.Sin(clock * 8.5f), 0, 0) }, weight);
                break;

            case FolkGesture.Point:
                bender.Arm(pose, -1, pointing, weight);
                break;

            case FolkGesture.LookUp:
                Tip(pose, new Quaternion(Vector3.Up, 0.12f * MathF.Sin(clock * 0.5f) * weight) * new Quaternion(Vector3.Right, -0.62f * weight));
                break;

            case FolkGesture.Fold when weight > 0:
                clips.Clip("UAL2/Idle_FoldArms").Sample(clock, scratch, true);
                pose.Overlay(scratch, BodyPose.Upper, weight);
                break;

            case FolkGesture.Talk when weight > 0:
                clips.Clip("UAL1/Idle_Talking").Sample(clock, scratch, true);
                pose.Overlay(scratch, BodyPose.Upper, weight);
                break;

            default:
                Act(pose, gesture, since, clock, weight);
                break;
        }
    }

    // Turns the head, with the neck going along.
    private void Tip(BodyPose pose, Quaternion by)
    {
        Quaternion half = Quaternion.Identity.Slerp(by, 0.4f);
        bender.Twist(pose, BodyBone.Neck, half);
        bender.Twist(pose, BodyBone.Head, by * half.Inverse());
    }

    private void Both(BodyPose pose, ArmPose arm, float weight)
    {
        bender.Arm(pose, -1, arm, weight);
        bender.Arm(pose, 1, arm, weight);
    }

    // Comes up, stays for a while and goes again by itself.
    private float Window(float since, float rise, float end)
        => Ease(since / rise) * (1 - Ease((since - end + 0.35f) / 0.35f));

    private float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }
}
