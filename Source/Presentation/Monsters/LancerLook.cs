namespace Markwardt.LingeringSky;

/// <summary>The look of a lancer: a lanky suit of dusk armor with a pointed helm, a buckler and a long lance.</summary>
internal sealed class LancerLook : IFoeLook
{
    private readonly Bladesmith smith = new();
    private readonly BodyMeasures measures = new MeasureBook().Lancer;
    private readonly Paint plate = new(new Color(0.36f, 0.34f, 0.64f), 0.35f);
    private readonly Paint mail = new(new Color(0.2f, 0.17f, 0.31f), 0.05f);
    private readonly Paint brass = new(new Color(0.87f, 0.63f, 0.25f), 0.4f);
    private readonly Paint cloth = new(new Color(0.7f, 0.16f, 0.4f));
    private readonly Paint light = new(new Color(1, 0.42f, 0.68f), 0, 1);
    private readonly Color edge = new(1, 0.4f, 0.66f);

    /// <inheritdoc />
    public void Prepare(BodyRig rig, IModelKit kit)
    {
        Suit(new Physique(rig, measures), kit).Prepare();
        Lance(kit).Prepare();
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet)
    {
        puppet.Strip();
        Physique body = new(puppet.Rig, measures);
        PaintedModel suit = Suit(body, puppet.Kit);
        puppet.Wear(suit.Part(), suit.Material, suit.Chains, body.Joints);
        Node3D mount = puppet.Mount(BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), puppet.Joint(BodyBone.RightHand) + new Vector3(-0.083f, -0.034f, 0.002f)));
        puppet.Hang(mount, Lance(puppet.Kit));
        return new PuppetGear(mount, null, smith.LanceLength, edge);
    }

    private PaintedModel Suit(Physique body, IModelKit kit)
        => kit.Painted("Lancer", sculpt => Build(new Fitting(body, sculpt, mail, cloth, [plate], [brass], new HashSet<int> { -1 })), 1024);

    private PaintedModel Lance(IModelKit kit)
        => kit.Painted("Lance", smith.Lance, 1024);

    private void Build(Fitting fit)
    {
        Tailor tailor = new(fit, new Anatomy(fit));
        BodyMeasures body = tailor.Measures;
        tailor.Top(mail, body.Belt - 0.02f, 0.002f, top: body.Waist + 0.004f).Quilt(0.024f, 0.5f);
        tailor.Top(mail, body.Collar - 0.035f, 0.002f, top: body.Collar + 0.02f).Quilt(0.024f, 0.5f);
        tailor.Trousers(mail, 0.6f, new Profile((-0.1f, 0.006f), (0.2f, 0.01f), (0.6f, 0.01f))).Quilt(0.03f, 0.5f);
        tailor.Sleeves(mail, 0.95f, 0.005f).Quilt(0.024f, 0.5f);

        float low = body.Waist - 0.03f;
        Sheet chest = tailor.Top(plate, low, 0.02f, 0.02f, 0.012f, body.Collar - 0.012f, true);
        chest.Seam(0, [new(0, body.Collar), new(0, low)], false, 0.9f).Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 0.9f);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            chest.Seam(anchor, [new(0, body.Bust - 0.1f), new(side * 0.08f, body.Bust - 0.085f), new(side * 0.17f, body.Bust - 0.01f), new(side * 0.2f, body.Bust + 0.07f)], true, 1);
            chest.Line(brass, anchor, 0.008f, [new(side * 0.03f, body.Collar - 0.02f), new(side * 0.05f, body.Bust + 0.02f), new(side * 0.13f, body.Bust - 0.02f), new(side * 0.22f, body.Bust + 0.04f)]);
            chest.Dab(0.3f, anchor, new Vector2(side * 0.075f, body.Bust + 0.05f), new Vector2(0.05f, 0.05f));
            chest.Stud(brass, anchor, new Vector2(side * 0.17f, body.Bust - 0.06f), 0.007f).Stud(brass, anchor, new Vector2(side * 0.155f, body.Bust - 0.12f), 0.006f);
        }

        chest.Trim(brass, 0.013f, Edges.Start | Edges.End);
        tailor.Gem(light, brass, body.Bust + 0.004f, 0.062f);
        Sheet faulds = tailor.Skirt(plate, mail.Lit(-0.4f), body.Belt + 0.03f, body.Belt - 0.1f, 0.05f, (0.06f, 0.1f), 0, 0.02f);
        faulds.Ring(0.36f, 1).Ring(0.7f, 1).Trim(brass, 0.011f, Edges.End | Edges.Sides);
        tailor.Belt(fit.Leather, brass, body.Belt + 0.038f, 0.036f);

        foreach ((float from, float to, float ease, float reach) in new[] { (0.14f, 0.36f, 0.02f, 0.27f), (-0.17f, 0.2f, 0.04f, 0.32f) })
        {
            tailor.Pauldrons(plate, from, to, ease, reach).Trim(brass, 0.012f, Edges.End | Edges.Sides).Seam(0, [new(0, from), new(0, to)], false, 0.7f);
        }

        Sheet guards = tailor.Gloves(plate, 0.54f, mail, mail, 0.012f, 0.03f, hand => hand.Band(plate, 0.1f, 0.82f).Ring(0.34f, 0.9f).Ring(0.58f, 0.9f));
        guards.Trim(brass, 0.013f, Edges.Start).Ring(0.7f, 0.9f).Ring(0.86f, 0.9f);
        Sheet shins = tailor.Hose(plate, 0.52f, 1, 0.014f, 0.016f);
        shins.Seam(0, [new(0, 0.53f), new(0, 1)], false, 1).Trim(brass, 0.013f, Edges.Start).Ring(0.87f, 0.9f);
        (Sheet upper, Sheet _) = tailor.Shoes(plate, mail, 0.15f, 1.04f, 0.026f);

        foreach (float along in new[] { 0.3f, 0.48f, 0.66f })
        {
            upper.Seam(0, [new(-0.06f, along + 0.1f), new(0, along - 0.05f), new(0.06f, along + 0.1f)], true, 1);
        }

        Sheet? knees = null;

        foreach (int side in new[] { 1, -1 })
        {
            knees = tailor.Patch(fit.Body.Leg(side), plate, (0.4f, 0.55f), 0, 0.18f, 0.03f, 0.012f, 0.3f, knees);
            Vector3 knee = fit.Body.Joint(BodyBone.LeftLowerLeg, side);
            Vector3 shoulder = fit.Body.Joint(BodyBone.LeftUpperArm, side);
            Vector3 toes = fit.Body.Joint(BodyBone.LeftToes, side);
            Horn(fit, Bind.To(fit.Body.Bone(BodyBone.LeftLowerLeg, side)), [knee + new Vector3(0, 0.03f, 0.07f), knee + new Vector3(side * 0.006f, 0.07f, 0.115f), knee + new Vector3(side * 0.012f, 0.14f, 0.125f)], 0.028f);
            Horn(fit, fit.Body.Arm(side).Bind(0.04f, 0), [shoulder + new Vector3(side * 0.03f, 0.035f, 0), shoulder + new Vector3(side * 0.06f, 0.1f, 0), shoulder + new Vector3(side * 0.105f, 0.155f, -0.01f), shoulder + new Vector3(side * 0.12f, 0.26f, -0.035f)], 0.034f);
            Horn(fit, Bind.To(fit.Body.Bone(BodyBone.LeftToes, side)), [toes + new Vector3(0, 0.02f, 0.03f), toes + new Vector3(0, 0.012f, 0.15f), toes + new Vector3(0, 0.075f, 0.225f)], 0.05f);
        }

        knees!.Trim(brass, 0.01f, Edges.Start | Edges.End | Edges.Sides);
        tailor.Collar(plate, mail, 0.07f, 0.03f, 0.05f, 0, 0.02f).Trim(brass, 0.01f, Edges.End);
        float behind = body.TrunkBack[body.Belt] - 0.045f;
        tailor.Ribbon(cloth, BodyBone.Hips, new Vector3(0, body.Belt + 0.02f, behind), new Vector3(0, body.Belt - 0.68f, behind - 0.12f), 0.32f, null, -0.12f).Trim(brass, 0.012f, Edges.Sides | Edges.End).Chevrons(brass, 0.5f, new Vector2(0, 0.62f), 0.12f, true);
        tailor.Finish(false);
        Helm(fit);
        Buckler(fit);
    }

    // The helm runs up and back to a point, with a keel in front, a slit that glows and a plume that swings from its tip.
    private void Helm(Fitting fit)
    {
        Bind head = Bind.To(BodyBone.Head);
        float chin = fit.Body.Chin;
        Profile girth = new((0, 0.074f), (0.07f, 0.1f), (0.2f, 0.12f), (0.36f, 0.127f), (0.52f, 0.115f), (0.68f, 0.084f), (0.84f, 0.044f), (0.95f, 0.017f), (1, 0.001f));
        Profile height = new((0, chin - 0.042f), (0.36f, chin + 0.12f), (0.68f, chin + 0.28f), (1, chin + 0.42f));
        Profile lean = new((0, -0.04f), (0.36f, -0.026f), (0.6f, -0.05f), (0.8f, -0.12f), (1, -0.25f));
        Limb shape = Limb.Path(along => new Vector3(0, height[along], lean[along]), along => girth[along], _ => head, Vector3.Back, 1.1f);
        Limb helm = new(
            (along, turn, ease) => shape.At(along, turn, ease + (0.034f * MathF.Pow(MathF.Max(MathF.Cos(turn * MathF.Tau), 0), 7) * MathF.Exp(-MathF.Pow((along - 0.3f) / 0.24f, 2)))),
            (_, _) => head);
        float Slit(float turn)
            => 0.385f + (0.32f * MathF.Abs(turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(helm, 0, 1, 34, 32, plate) { Thickness = 0.008f, Lining = mail.Lit(-0.6f) });
        sheet.Cover(mail.Lit(-0.5f), (_, along, turn) => MathF.Min(0.021f - (MathF.Abs(along - Slit(turn)) * sheet.Pace), (0.215f - MathF.Abs(turn)) * sheet.Girth(along)), 0, 0, null, (0.3f, 0.6f));
        sheet.Light((_, along, turn) =>
        {
            float edge = MathF.Min(0.021f - (MathF.Abs(along - Slit(turn)) * sheet.Pace), (0.215f - MathF.Abs(turn)) * sheet.Girth(along));
            return (0.6f * MathF.Exp(-MathF.Pow((edge + 0.006f) / 0.004f, 2))) - (0.5f * MathF.Exp(-MathF.Pow((edge + 0.001f) / 0.002f, 2)));
        }, 0, null, (0.26f, 0.62f));

        foreach (int side in new[] { 1, -1 })
        {
            for (int slot = 0; slot < 3; slot++)
            {
                float across = side * (0.03f + (slot * 0.02f));
                sheet.Line(mail.Lit(-0.6f), 0, 0.008f, [new(across, 0.24f - (slot * 0.008f)), new(across + (side * 0.006f), 0.13f + (slot * 0.012f))], false);
            }

            sheet.Seam(0, [new(side * 0.015f, 0.47f), new(side * 0.055f, 0.6f), new(side * 0.04f, 0.8f), new(side * 0.004f, 0.95f)], true, 0.9f);
            sheet.Stud(brass, 0, new Vector2(side * 0.19f, 0.46f), 0.012f);
        }

        sheet.Trim(brass, 0.014f, Edges.Start).Dab(0.35f, 0.14f, new Vector2(0, 0.6f), new Vector2(0.05f, 0.12f)).Dab(0.35f, -0.14f, new Vector2(0, 0.6f), new Vector2(0.05f, 0.12f)).Seam(0.5f, [new(0, 0), new(0, 0.95f)], false, 0.8f);
        Limb glow = new((along, turn, ease) => helm.At(Slit(turn) + ((along - 0.5f) * 0.024f), turn, ease + 0.0015f), (_, _) => head);
        fit.Sculpt.Wrap(new Shell(glow, 0, 1, 2, 24, light) { Span = _ => (-0.19f, 0.19f) });

        // A fin of brass runs from the brow over the crown.
        Vector3 At(float along, float ease)
            => helm.At(along, 0, ease);
        Horn(fit, head, [At(0.47f, -0.008f), At(0.58f, 0.022f), At(0.72f, 0.03f), At(0.86f, 0.022f), At(1, 0.03f)], 0.03f, 0.35f);
        Vector3 tip = helm.At(0.97f, 0.5f);
        new Hairdresser(fit).Tail(tip, tip + new Vector3(0, -0.36f, -0.24f), 0.13f, new Vector3(0, 0.05f, -0.07f), 9, 0.4f);
    }

    // A round shield on the forearm, whose front is on the back of the arm.
    private void Buckler(Fitting fit)
    {
        Vector3 middle = fit.Body.Arm(1).At(0.76f, 0, 0.01f);
        Sheet sheet = fit.Sculpt.Turned(plate, Bind.To(BodyBone.LeftLowerArm), middle, middle + new Vector3(0, 0.085f, 0), new Profile((0, 0.17f), (0.08f, 0.205f), (0.22f, 0.212f), (0.38f, 0.19f), (0.7f, 0.11f), (0.92f, 0.045f), (1, 0.004f)), null, 1, 20, 36);
        sheet.Band(brass, 0.06f, 0.33f).Ring(0.33f, 1).Ring(0.72f, 1).Light((_, along, _) => (0.4f * MathF.Exp(-MathF.Pow((along - 0.26f) / 0.05f, 2))) - (0.4f * Mathf.SmoothStep(0.14f, 0, along)));

        for (int stud = 0; stud < 8; stud++)
        {
            float turn = (stud + 0.5f) / 8;
            sheet.Stud(brass.Lit(0.3f), turn, new Vector2(0, 0.3f), 0.011f).Line(brass, turn, 0.012f, [new(0, 0.4f), new(0, 0.7f)], false, 0.5f);
        }

        fit.Sculpt.Ball(light, Bind.To(BodyBone.LeftLowerArm), middle + new Vector3(0, 0.08f, 0), new Vector3(0.052f, 0.026f, 0.052f));
    }

    private void Horn(Fitting fit, Bind bind, IReadOnlyList<Vector3> way, float girth, float flat = 1)
        => fit.Sculpt.Horn(brass, bind, way, new Profile((0, girth), (0.3f, girth * 0.86f), (0.7f, girth * 0.42f), (0.94f, girth * 0.1f), (1, 0.001f)), Vector3.Right, flat).Light((_, along, turn) => (0.35f * MathF.Exp(-MathF.Pow((MathF.Abs(turn) - 0.25f) / 0.08f, 2))) - (0.5f * Mathf.SmoothStep(0.3f, 0, along)) + (0.2f * along));
}
