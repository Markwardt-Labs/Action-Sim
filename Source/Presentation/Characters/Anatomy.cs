namespace Markwardt.LingeringSky;

/// <summary>Builds what a body shows of itself: the head, the ears, the hands and the stretches of arm and leg that nothing covers.</summary>
/// <param name="fit">What the body is built with.</param>
internal sealed class Anatomy(Fitting fit)
{
    private readonly float[] fingerLengths = [0.082f, 0.09f, 0.085f, 0.068f];
    private readonly float[] fingerRadii = [0.0102f, 0.0106f, 0.0101f, 0.0089f];
    private readonly float[] fingerShares = [0.44f, 0.31f, 0.25f];
    private readonly float[] open = [0.16f, 0.26f, 0.22f];
    private readonly float[] closed = [1.25f, 1.5f, 1.1f];
    private readonly Profile rows = new((0, 0), (0.03f, 0.005f), (0.07f, 0.024f), (0.14f, 0.09f), (0.77f, 0.56f), (1, 1));

    // The features of a face are measured in parts, of which the head is about twenty-three tall.
    private float Part => fit.Body.HeadHeight / 23.4f;

    /// <summary>Builds the head with its nose, its lips and the hollows of its eyes, and lays the picture of the face onto its front.</summary>
    public void Head()
    {
        Physique body = fit.Body;
        FaceMap face = body.Face;
        Limb head = new((along, turn, ease) => Featured(body.Skull(turn, along, ease), turn), (_, _) => Bind.To(BodyBone.Head));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(head, 0.0005f, 0.997f, 50, 52, fit.Skin with { Shelter = 1 })
        {
            IsClosedAtStart = true,
            IsClosedAtEnd = true,
            Rows = share => rows[share],
            Columns = share => 0.5f + (0.5f * MathF.Sign(share - 0.5f) * MathF.Pow(MathF.Abs(share - 0.5f) * 2, 1.35f)),
            Feature = (along, turn) => face.Coord(head.At(along, turn), MathF.Abs(turn) <= 0.2501f),
            Facing = (along, turn) => Turned(head, along, turn).Lerp(body.SkullFacing(turn, along), 0.72f).Normalized()
        });
        fit.Head = sheet;
        float eye = face.Eye.Y / body.HeadHeight;
        float aside = face.Eye.X;
        sheet.Light((_, along, turn) => -0.3f * Mathf.SmoothStep(0.11f, 0.26f, MathF.Abs(turn)) * Mathf.SmoothStep(0.02f, 0.2f, along));
        sheet.Light((_, along, turn) => -0.36f * Mathf.SmoothStep(0.09f, 0, along) * Mathf.SmoothStep(0.02f, 0.16f, MathF.Abs(turn)));
        sheet.Light((_, along, _) => -0.24f * Mathf.SmoothStep(0.6f, 0.8f, along));
        sheet.Dab(0.08f, 0, new Vector2(0, 0.62f), new Vector2(0.06f, 0.16f));

        foreach (int side in new[] { 1, -1 })
        {
            sheet.Dab(-0.16f, 0, new Vector2(side * aside * 0.92f, eye + 0.045f), new Vector2(0.034f, 0.085f));
            sheet.Dab(0.07f, 0, new Vector2(side * aside * 1.05f, eye - 0.14f), new Vector2(0.03f, 0.1f));
            sheet.Dab(-0.12f, 0, new Vector2(side * 0.034f, 0.13f), new Vector2(0.03f, 0.12f));
        }

        Ears();
    }

    /// <summary>Paints the neck, which lies in the shadow of the chin, where the surface of the trunk is bare.</summary>
    /// <param name="sheet">The sheet of the trunk.</param>
    /// <param name="inside">Gets how deep inside the bare part a place is, from its height and where around the trunk it is.</param>
    public void Neck(Sheet sheet, Func<float, float, float> inside)
    {
        float low = fit.Body.Measures.Collar - 0.02f;
        float chin = fit.Body.Chin;
        sheet.Light((_, height, turn) => inside(height, turn) > 0 ? -0.4f * Mathf.SmoothStep(low + 0.025f, chin + 0.02f, height) : 0, along: (low, float.PositiveInfinity));

        foreach (int side in new[] { 1, -1 })
        {
            sheet.Crease(0, new Vector2(side * 0.012f, low + 0.01f), new Vector2(side * 0.062f, chin + 0.03f), 0.01f, side * (fit.Body.IsFemale ? 0.14f : 0.26f));
        }
    }

    /// <summary>Builds a bare stretch of both arms.</summary>
    /// <param name="from">Where along the arm it starts.</param>
    /// <param name="to">Where along the arm it ends.</param>
    public void Arms(float from, float to)
    {
        Sheet? sheet = null;
        float elbow = fit.Body.Elbow;
        float muscle = fit.Body.IsFemale ? 0.5f : 1;

        foreach (int side in new[] { 1, -1 })
        {
            sheet = fit.Sculpt.Wrap(new Shell(fit.Body.Arm(side), from, to, Math.Max((int)MathF.Round((to - from) * 26), 2), 18, fit.Skin) { Sheet = sheet });
        }

        // The hollow behind the shoulder, the muscles of the upper arm and the crook of the elbow.
        sheet?.Dab(-0.14f * muscle, 0.12f, new Vector2(0, 0.25f), new Vector2(0.05f, 0.07f))
            .Dab(0.12f * muscle, 0.1f, new Vector2(0, 0.11f), new Vector2(0.06f, 0.12f))
            .Dab(0.1f * muscle, 0.2f, new Vector2(0, 0.35f), new Vector2(0.05f, 0.09f))
            .Dab(-0.26f, 0.25f, new Vector2(0, elbow), new Vector2(0.045f, 0.05f))
            .Dab(-0.2f, -0.25f, new Vector2(0, elbow), new Vector2(0.04f, 0.045f))
            .Dab(0.12f, 0.12f, new Vector2(0, elbow + 0.15f), new Vector2(0.05f, 0.12f))
            .Shadow(from + 0.1f, from - 0.02f, 0);
    }

    /// <summary>Builds a bare stretch of both legs.</summary>
    /// <param name="from">Where along the leg it starts.</param>
    /// <param name="to">Where along the leg it ends.</param>
    public void Legs(float from, float to)
    {
        Sheet? sheet = null;
        float knee = fit.Body.Knee;

        foreach (int side in new[] { 1, -1 })
        {
            sheet = fit.Sculpt.Wrap(new Shell(fit.Body.Leg(side), from, to, Math.Max((int)MathF.Round((to - from) * 26), 2), 20, fit.Skin) { Sheet = sheet });
        }

        sheet?.Dab(0.14f, 0, new Vector2(0, knee - 0.015f), new Vector2(0.032f, 0.04f))
            .Dab(-0.2f, 0, new Vector2(0.026f, knee + 0.02f), new Vector2(0.02f, 0.04f))
            .Dab(-0.2f, 0, new Vector2(-0.026f, knee + 0.02f), new Vector2(0.02f, 0.04f))
            .Dab(-0.14f, 0, new Vector2(0, knee + 0.045f), new Vector2(0.03f, 0.03f))
            .Dab(0.16f, 0.03f, new Vector2(0, knee + 0.2f), new Vector2(0.02f, 0.17f))
            .Dab(0.12f, 0.02f, new Vector2(0, knee - 0.22f), new Vector2(0.03f, 0.17f))
            .Dab(-0.28f, 0.5f, new Vector2(0, knee), new Vector2(0.05f, 0.04f));
    }

    /// <summary>Builds both hands with their fingers, open or closed around what they hold.</summary>
    /// <param name="palm">The paint of the palm and the back of the hand.</param>
    /// <param name="fingers">The paint of the fingers.</param>
    /// <returns>The sheets of the hand and of a finger.</returns>
    public (Sheet Palm, Sheet Finger) Hands(Paint palm, Paint fingers)
    {
        float size = fit.Body.Measures.Hands;
        Limb straight = Limb.Path(share => Vector3.Right * 0.086f * share * size, _ => 0.0102f * size, _ => Bind.To(BodyBone.LeftHand), Vector3.Back);
        Sheet finger = fit.Sculpt.Lay(new Shell(straight, 0, 1, 7, 8, fingers) { Fineness = 1.2f });
        Sheet? back = null;

        foreach (int side in new[] { 1, -1 })
        {
            back = Hand(side, palm, back, finger, size);
        }

        // The back of a finger is on the far side of its seam, a quarter of a turn behind the side that faces forward.
        finger.Dab(0.16f, -0.25f, new Vector2(0, 0.25f), new Vector2(0.012f, 0.22f)).Dab(-0.3f, -0.25f, new Vector2(0, 0.46f), new Vector2(0.014f, 0.05f)).Dab(-0.24f, -0.25f, new Vector2(0, 0.74f), new Vector2(0.012f, 0.04f)).Dab(-0.35f, 0.25f, new Vector2(0, 0.45f), new Vector2(0.012f, 0.09f)).Dab(-0.35f, 0.25f, new Vector2(0, 0.74f), new Vector2(0.012f, 0.07f));
        finger.Light((_, along, _) => -0.35f * Mathf.SmoothStep(0.12f, 0, along));

        if (back is null)
        {
            throw new InvalidOperationException("A body has two hands.");
        }

        for (int knuckle = 0; knuckle < 4; knuckle++)
        {
            back.Dab(-0.22f, 0, new Vector2((0.022f - (knuckle * 0.0148f)) * size, 0.8f), new Vector2(0.004f, 0.3f)).Dab(0.14f, 0, new Vector2((0.029f - (knuckle * 0.0148f)) * size, 0.9f), new Vector2(0.008f, 0.12f));
        }

        back.Dab(-0.25f, 0.5f, new Vector2(0, 0.55f), new Vector2(0.03f, 0.3f));
        return (back, finger);
    }

    // The faces of an ear lie in the picture with its rim outside and its hollow facing the front.
    private void Ears()
    {
        Physique body = fit.Body;
        FaceMap face = body.Face;
        float part = Part;
        float root = body.Skull(0.27f, face.Eye.Y / body.HeadHeight).X;
        Profile wide = new((0, 0.5f), (0.08f, 0.85f), (0.25f, 1.12f), (0.5f, 1.62f), (0.72f, 1.86f), (0.87f, 1.6f), (0.96f, 1.05f), (1, 0.5f));
        Sheet? sheet = null;

        foreach (int side in new[] { 1, -1 })
        {
            Vector3 foot = new(side * (root - (0.35f * part)), face.Chin + face.Eye.Y - (3.7f * part), body.Measures.SkullAxis - (1.9f * part));
            Vector3 top = new(side * (root + (0.1f * part)), face.Chin + face.Eye.Y + (2.2f * part), body.Measures.SkullAxis - (3.2f * part));
            Vector3 away = new(side * 0.45f, 0, -0.89f);
            Vector3 front = new(side * 0.89f, 0, 0.45f);
            Limb ear = new(
                (along, turn, ease) =>
                {
                    float across = MathF.Sin(turn * MathF.Tau);
                    float reach = ((across + 0.72f) * wide[along] * part) + (across * ease);
                    float curl = part * ((0.42f * MathF.Pow(MathF.Max(across, 0), 3)) + (0.3f * Mathf.SmoothStep(0.72f, 1, along)));
                    return foot.Lerp(top, along) + (away * reach) + (front * ((MathF.Cos(turn * MathF.Tau) * ((0.34f * part) + ease)) + curl));
                },
                (_, _) => Bind.To(BodyBone.Head));
            sheet = fit.Sculpt.Wrap(new Shell(ear, 0, 1, 11, 14, fit.Skin with { Shelter = 1 }) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true, Fineness = 1.4f });
        }

        // The hollow in the middle and the groove inside the rim.
        sheet?.Light((_, along, turn) =>
        {
            float across = MathF.Sin(turn * MathF.Tau);
            float hollow = Bell((across - 0.02f) / 0.4f) * Bell((along - 0.42f) / 0.19f);
            float groove = Bell((across - Mathf.Lerp(0.1f, 0.62f, Mathf.SmoothStep(0.95f, 0.7f, along))) / 0.17f) * Mathf.SmoothStep(0.38f, 0.6f, along) * Mathf.SmoothStep(0.97f, 0.86f, along);
            return -0.1f - (MathF.Abs(turn) < 0.25f ? (0.62f * hollow) + (0.42f * groove) : 0.25f);
        });
    }

    private Sheet Hand(int side, Paint palm, Sheet? sheet, Sheet finger, float size)
    {
        Vector3 wrist = fit.Body.Joint(BodyBone.LeftHand, side);
        Vector3 away = new(side, 0, 0);
        Bind bind = Bind.To(fit.Body.Bone(BodyBone.LeftHand, side));
        float[] bends = fit.Grips(side) ? closed : open;
        Profile wide = new((0, 0.0265f), (0.2f, 0.03f), (0.45f, 0.037f), (0.75f, 0.0385f), (0.93f, 0.036f), (1, 0.03f));
        Profile thick = new((0, 0.0215f), (0.25f, 0.0175f), (0.6f, 0.0155f), (0.9f, 0.013f), (1, 0.009f));
        Limb slab = new(
            (along, turn, ease) =>
            {
                float around = turn * MathF.Tau;
                float across = MathF.Sin(around);
                float up = MathF.Cos(around);
                Vector3 center = wrist + (((away * Mathf.Lerp(-0.012f, 0.1f, along)) + (Vector3.Back * 0.0025f * along)) * size);
                return center + (Vector3.Up * MathF.Sign(up) * MathF.Pow(MathF.Abs(up), 0.8f) * ((thick[along] * size) + ease)) + (Vector3.Back * across * ((wide[along] * size) + ease));
            },
            (_, _) => bind);
        sheet = fit.Sculpt.Wrap(new Shell(slab, 0, 1, 7, 16, palm) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true });

        for (int number = 0; number < 4; number++)
        {
            float fan = (1.5f - number) * 0.045f;
            float radius = fingerRadii[number] * size;
            Vector3[] joints = new Vector3[4];
            joints[0] = wrist + (((away * (0.094f - (0.003f * MathF.Abs(number - 1)))) + (Vector3.Back * (0.0295f - (number * 0.0186f))) + (Vector3.Down * 0.001f)) * size);
            float angle = 0;

            for (int part = 0; part < 3; part++)
            {
                angle += bends[part] * (1 + (fit.Grips(side) ? 0 : 0.18f * number));
                Vector3 heading = (away * MathF.Cos(angle)) + (Vector3.Down * MathF.Sin(angle)) + (Vector3.Back * fan * MathF.Cos(angle));
                joints[part + 1] = joints[part] + (heading * fingerLengths[number] * fingerShares[part] * size);
            }

            Digit(side, share => Along(joints, share), share => radius * (share > 0.88f ? Mathf.Lerp(1, 0.6f, (share - 0.88f) / 0.12f) : 1 - (0.14f * share)), bind, finger, Vector3.Back);
        }

        Vector3 root = wrist + (((away * 0.022f) + (Vector3.Back * 0.026f) + (Vector3.Down * 0.006f)) * size);
        Vector3 reach = (fit.Grips(side) ? (away * 0.75f) + (Vector3.Back * 0.12f) + (Vector3.Down * 0.65f) : (away * 0.8f) + (Vector3.Back * 0.42f) + (Vector3.Down * 0.4f)).Normalized() * 0.07f * size;
        Vector3 curl = fit.Grips(side) ? (Vector3.Forward * 0.02f) + (Vector3.Down * 0.008f) : (away * 0.014f) + (Vector3.Forward * 0.006f);
        Digit(side, share => root + (reach * share) + (curl * share * share), share => size * (share < 0.35f ? Mathf.Lerp(0.0155f, 0.0122f, share / 0.35f) : share > 0.85f ? Mathf.Lerp(0.0118f, 0.0072f, (share - 0.85f) / 0.15f) : 0.0122f), bind, finger, Vector3.Up);
        return sheet;
    }

    // The way around a finger is mirrored from hand to hand, so that both show the same side of their sheet.
    private void Digit(int side, Func<float, Vector3> center, Func<float, float> radius, Bind bind, Sheet sheet, Vector3 ridge)
    {
        Limb digit = Limb.Path(center, radius, _ => bind, ridge);
        fit.Sculpt.Wrap(new Shell(new Limb((along, turn, ease) => digit.At(along, side * turn, ease), digit.Bind), 0, 1, 8, 8, sheet.Ground) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true });
    }

    private Vector3 Turned(Limb limb, float along, float turn)
    {
        float step = 0.008f;
        Vector3 around = limb.At(along, turn + step) - limb.At(along, turn - step);
        Vector3 upward = limb.At(MathF.Min(along + step, 1), turn) - limb.At(MathF.Max(along - step, 0), turn);
        Vector3 normal = around.Cross(upward);
        return normal.LengthSquared() < 1e-12f ? (along < 0.5f ? Vector3.Down : Vector3.Up) : normal.Normalized();
    }

    private Vector3 Featured(Vector3 at, float turn)
    {
        float ahead = MathF.Cos(turn * MathF.Tau);

        if (ahead <= 0)
        {
            return at;
        }

        FaceMap face = fit.Body.Face;
        float part = Part;
        float x = MathF.Abs(at.X);
        float y = at.Y - face.Chin;
        float under = face.Nose - (1.25f * part);
        float rise = y >= face.Nose ? MathF.Pow(Math.Clamp((face.Bridge - y) / (face.Bridge - face.Nose), 0, 1), 1.2f) : 1 - MathF.Pow(Math.Clamp((face.Nose - y) / (face.Nose - under), 0, 1), 1.7f);
        float wide = Mathf.Lerp(0.8f * part, face.NoseWide * 0.78f, rise);
        float nose = face.NoseReach * rise * Bell(x / wide);
        float wings = 0.4f * part * Bell((x - (face.NoseWide * 0.72f)) / (0.5f * part)) * Bell((y - face.Nose + (0.55f * part)) / (0.6f * part));
        float socket = -0.8f * part * Bell((x - face.Eye.X) / (2.5f * part)) * Bell((y - face.Eye.Y) / (1.6f * part));
        float brow = 0.25f * part * Bell((x - (0.8f * face.Eye.X)) / (3 * part)) * Bell((y - face.Eye.Y - (2.6f * part)) / (1.2f * part));
        float upperLip = 0.42f * part * Bell(x / (2 * part)) * Bell((y - face.Mouth - (0.42f * part)) / (0.42f * part));
        float lowerLip = 0.5f * part * Bell(x / (1.7f * part)) * Bell((y - face.Mouth + (0.55f * part)) / (0.5f * part));
        float crease = -0.22f * part * Bell(x / (2.2f * part)) * Bell((y - face.Mouth) / (0.2f * part));
        float chin = 0.42f * part * Bell(x / (1.9f * part)) * Bell((y - (1.5f * part)) / (1.2f * part));
        float cheek = 0.3f * part * Bell((x - (4.3f * part)) / (2 * part)) * Bell((y - (7.3f * part)) / (1.9f * part));
        return at + (Vector3.Back * (nose + wings + socket + brow + upperLip + lowerLip + crease + chin + cheek) * MathF.Sqrt(ahead));
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);

    private Vector3 Along(Vector3[] joints, float share)
    {
        float place = Math.Clamp(share, 0, 1) * (joints.Length - 1);
        int from = Math.Min((int)place, joints.Length - 2);
        return joints[from].Lerp(joints[from + 1], place - from) + ((share < 0 ? joints[0] - joints[1] : share > 1 ? joints[^1] - joints[^2] : Vector3.Zero) * MathF.Abs(share - Math.Clamp(share, 0, 1)));
    }
}
