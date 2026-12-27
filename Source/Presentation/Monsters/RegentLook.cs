namespace Markwardt.LingeringSky;

/// <summary>
/// The look of the boss: a tall king in bone-white armor whose chest is an empty ring around a burning core, with a blank mask,
/// a crown that floats above its head and a greatsword.
/// </summary>
internal sealed class RegentLook : IFoeLook
{
    private readonly Bladesmith smith = new();
    private readonly BodyMeasures measures = new MeasureBook().Regent;
    private readonly Paint bone = new(new Color(0.88f, 0.84f, 0.77f), 0.25f);
    private readonly Paint dusk = new(new Color(0.23f, 0.17f, 0.34f), 0.05f);
    private readonly Paint wine = new(new Color(0.6f, 0.12f, 0.27f));
    private readonly Paint gold = new(new Color(0.9f, 0.65f, 0.25f), 0.4f);
    private readonly Paint hollow = new(new Color(0.09f, 0.05f, 0.15f));
    private readonly Paint core = new(new Color(1, 0.34f, 0.64f), 0, 1);
    private readonly Color edge = new(1, 0.25f, 0.62f);
    private readonly int[] sides = [1, -1];

    /// <inheritdoc />
    public void Prepare(BodyRig rig, IModelKit kit)
    {
        Armor(new Physique(rig, measures), kit).Prepare();
        Crown(kit).Prepare();
        Greatsword(kit).Prepare();
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet)
    {
        puppet.Strip();
        Physique body = new(puppet.Rig, measures);
        PaintedModel armor = Armor(body, puppet.Kit);
        puppet.Wear(armor.Part(), armor.Material, armor.Chains, body.Joints);
        Node3D halo = puppet.Mount(BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, body.Chin + 0.41f, -0.07f)));
        puppet.Hang(halo, Crown(puppet.Kit));
        Node3D sword = puppet.Mount(BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), puppet.Joint(BodyBone.RightHand) + new Vector3(-0.092f, -0.038f, 0.002f)));
        puppet.Hang(sword, Greatsword(puppet.Kit));
        return new PuppetGear(sword, null, smith.GreatswordLength, edge, halo);
    }

    private PaintedModel Armor(Physique body, IModelKit kit)
        => kit.Painted("Regent", sculpt => Build(new Fitting(body, sculpt, dusk, wine, [bone], [gold], new HashSet<int> { -1 })), 1024);

    private PaintedModel Crown(IModelKit kit)
        => kit.Painted("Crown", Crown, 256);

    private PaintedModel Greatsword(IModelKit kit)
        => kit.Painted("Greatsword", smith.Greatsword, 1024);

    private void Build(Fitting fit)
    {
        Tailor tailor = new(fit, new Anatomy(fit));
        BodyMeasures body = tailor.Measures;
        tailor.Top(dusk, body.Belt - 0.02f, 0.002f, top: body.Waist + 0.012f).Quilt(0.026f, 0.45f);
        tailor.Top(dusk, body.Collar - 0.035f, 0.002f, top: fit.Body.Chin - 0.012f).Quilt(0.026f, 0.45f);
        tailor.Trousers(dusk, 0.6f, new Profile((-0.1f, 0.006f), (0.2f, 0.012f), (0.6f, 0.012f))).Quilt(0.032f, 0.45f);
        tailor.Sleeves(dusk, 0.95f, 0.005f).Quilt(0.026f, 0.45f);
        Chest(tailor);

        Sheet skirt = tailor.Skirt(wine, wine.Lit(-0.5f), body.Belt + 0.03f, 0.4f, 0.1f, (0.09f, 0.15f), 0, 0.012f);
        skirt.Trim(gold, 0.017f, Edges.End | Edges.Sides).Line(gold, 0.5f, 0.006f, [new(-0.6f, 0.86f), new(0.6f, 0.86f)], false);

        foreach (float turn in new[] { 0.2f, 0.5f, 0.8f })
        {
            skirt.Chevrons(gold, turn, new Vector2(0, 0.7f), 0.09f, true);
        }

        Sheet tassets = tailor.Skirt(bone, dusk.Lit(-0.4f), body.Belt + 0.036f, body.Belt - 0.14f, 0.055f, (0.1f, 0.15f), 0, 0.02f);
        tassets.Ring(0.34f, 1).Ring(0.67f, 1).Trim(gold, 0.013f, Edges.End | Edges.Sides);
        tailor.Belt(fit.Leather, gold, body.Belt + 0.042f, 0.044f);

        foreach ((float from, float to, float ease, float reach) in new[] { (0.1f, 0.4f, 0.024f, 0.28f), (-0.2f, 0.25f, 0.052f, 0.34f) })
        {
            tailor.Pauldrons(bone, from, to, ease, reach).Seam(0, [new(0, from), new(0, to)], false, 0.8f).Ring(Mathf.Lerp(from, to, 0.66f), 0.8f).Trim(gold, 0.015f, Edges.End | Edges.Sides);
        }

        Sheet guards = tailor.Gloves(bone, 0.5f, dusk, dusk, 0.016f, 0.046f, hand => hand.Band(bone, 0.1f, 0.82f).Ring(0.34f, 0.9f).Ring(0.58f, 0.9f));
        guards.Trim(gold, 0.016f, Edges.Start).Ring(0.72f, 0.9f).Ring(0.88f, 0.9f).Chevrons(gold, 0, new Vector2(0, 0.62f), 0.045f, true);
        tailor.Hose(bone, 0.52f, 1, 0.018f, 0.022f).Seam(0, [new(0, 0.53f), new(0, 1)], false, 1).Trim(gold, 0.015f, Edges.Start).Ring(0.86f, 0.9f).Line(gold, 0, 0.007f, [new(-0.045f, 0.6f), new(0, 0.7f), new(0.045f, 0.6f)], false);
        (Sheet upper, Sheet _) = tailor.Shoes(bone, dusk, 0.16f, 1.02f, 0.03f);

        foreach (float along in new[] { 0.3f, 0.48f, 0.66f })
        {
            upper.Seam(0, [new(-0.07f, along + 0.1f), new(0, along - 0.05f), new(0.07f, along + 0.1f)], true, 1);
        }

        upper.Trim(gold, 0.01f, Edges.End);
        Spikes(tailor);
        tailor.Collar(dusk, wine, 0.17f, 0.095f, 0.17f, 0.012f, 0.03f).Trim(gold, 0.012f, Edges.End | Edges.Sides).Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.5f);
        Sheet cape = tailor.Cape(dusk, wine, 1.02f, 0.38f, 0.3f);
        cape.Trim(gold, 0.018f, Edges.End | Edges.Sides).Chevrons(gold, 0.5f, new Vector2(0, 0.62f), 0.2f, true).Line(gold, 0.5f, 0.007f, [new(-0.4f, 0.93f), new(0.4f, 0.93f)], false);
        tailor.Finish(false);
        Head(fit);
    }

    // The breastplate has a dark hollow in its middle, in which the core burns behind a ring of gold with claws.
    private void Chest(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        BodyMeasures body = tailor.Measures;
        float low = body.Waist - 0.02f;
        float heart = body.Bust + 0.006f;
        Sheet chest = tailor.Top(bone, low, 0.026f, 0.018f, 0.014f, body.Collar - 0.01f, true);
        chest.Seam(0, [new(0, body.Collar), new(0, low)], false, 1).Seam(0.5f, [new(0, body.Collar), new(0, low)], false, 1);

        foreach ((int side, float anchor) in tailor.Fronts)
        {
            foreach (float height in new[] { 0.078f, 0.112f, 0.146f })
            {
                chest.Seam(anchor, [new(side * 0.012f, body.Bust - height - 0.014f), new(side * 0.09f, body.Bust - height), new(side * 0.18f, body.Bust - height + 0.03f)], true, 1);
            }

            chest.Line(gold, anchor, 0.01f, [new(side * 0.07f, heart + 0.06f), new(side * 0.13f, heart + 0.075f), new(side * 0.22f, heart + 0.066f)]);
            chest.Line(gold, anchor, 0.007f, [new(side * 0.05f, heart + 0.08f), new(side * 0.09f, heart + 0.1f), new(side * 0.15f, heart + 0.104f)]);
            chest.Dab(0.25f, anchor, new Vector2(side * 0.13f, body.Bust + 0.02f), new Vector2(0.05f, 0.05f));
            chest.Stud(gold, anchor, new Vector2(side * 0.19f, body.Bust + 0.03f), 0.008f);
        }

        Limb trunk = tailor.Cuirass;
        float off = tailor.Worn(heart, 0);
        float Away(float along, float turn)
            => new Vector2(trunk.At(along, turn, off).X, along - heart).Length();
        chest.Cover(hollow, (_, along, turn) => 0.088f - Away(along, turn), 0.002f, 0, (-0.16f, 0.16f), (heart - 0.12f, heart + 0.12f));
        chest.Cover(core with { Glow = 0 }, (_, along, turn) => (0.054f - Away(along, turn)) * 0.4f, 0.034f, 0, (-0.16f, 0.16f), (heart - 0.12f, heart + 0.12f));
        chest.Light((_, along, turn) => -0.7f * MathF.Exp(-MathF.Pow((Away(along, turn) - 0.1f) / 0.012f, 2)), 0, (-0.2f, 0.2f), (heart - 0.15f, heart + 0.15f));
        chest.Trim(gold, 0.015f, Edges.Start | Edges.End);

        // The ring lies on the breastplate, which is rounder in front than a ring is.
        (float Height, float Turn) Around(float along, float radius)
        {
            float height = heart + (MathF.Cos(along * MathF.Tau) * radius);
            float aside = MathF.Sin(along * MathF.Tau) * radius;
            (float near, float far) = (0, 0.25f);

            for (int step = 0; step < 16; step++)
            {
                float middle = (near + far) * 0.5f;
                (near, far) = trunk.At(height, middle, off).X < MathF.Abs(aside) ? (middle, far) : (near, middle);
            }

            return (height, near * MathF.Sign(aside));
        }

        Vector3 On(float along, float radius, float lift)
        {
            (float height, float turn) = Around(along, radius);
            return trunk.At(height, turn, off + lift);
        }

        Bind Follows(float along)
        {
            (float height, float turn) = Around(along, 0.088f);
            return trunk.Bind(height, turn);
        }

        fit.Sculpt.Wrap(new Shell(Limb.Path(along => On(along, 0.088f, 0.004f), _ => 0.0125f, Follows, Vector3.Back), 0, 1, 40, 10, gold))
            .Light((_, along, turn) => (0.5f * MathF.Exp(-MathF.Pow((turn - 0.06f) / 0.08f, 2))) - (0.5f * Mathf.SmoothStep(0.16f, 0.3f, MathF.Abs(turn))) + (0.2f * MathF.Sin((along * MathF.Tau * 3) + 0.7f)));
        fit.Sculpt.Ball(core, trunk.Bind(heart, 0), trunk.At(heart, 0, off + 0.004f), new Vector3(0.04f, 0.045f, 0.03f));

        for (int claw = 0; claw < 4; claw++)
        {
            float along = (claw + 0.5f) / 4;
            Horn(fit, Follows(along), [On(along, 0.09f, 0.006f), On(along, 0.066f, 0.03f), On(along, 0.034f, 0.034f)], 0.012f);
        }
    }

    private void Spikes(Tailor tailor)
    {
        Fitting fit = tailor.Fit;
        Sheet? knees = null;

        foreach (int side in sides)
        {
            knees = tailor.Patch(fit.Body.Leg(side), bone, (0.4f, 0.56f), 0, 0.2f, 0.036f, 0.013f, 0.3f, knees);
            Vector3 knee = fit.Body.Joint(BodyBone.LeftLowerLeg, side);
            Vector3 shoulder = fit.Body.Joint(BodyBone.LeftUpperArm, side);
            Vector3 elbow = fit.Body.Joint(BodyBone.LeftLowerArm, side);
            Horn(fit, Bind.To(fit.Body.Bone(BodyBone.LeftLowerLeg, side)), [knee + new Vector3(0, 0.02f, 0.08f), knee + new Vector3(side * 0.006f, 0.07f, 0.13f), knee + new Vector3(side * 0.012f, 0.16f, 0.14f)], 0.034f);
            Horn(fit, fit.Body.Arm(side).Bind(0.06f, 0), [shoulder + new Vector3(side * 0.05f, 0.05f, 0), shoulder + new Vector3(side * 0.095f, 0.145f, -0.005f), shoulder + new Vector3(side * 0.17f, 0.235f, -0.025f), shoulder + new Vector3(side * 0.19f, 0.39f, -0.07f)], 0.047f);
            Horn(fit, Bind.To(fit.Body.Bone(BodyBone.LeftLowerArm, side)), [elbow + new Vector3(side * 0.03f, 0.03f, -0.05f), elbow + new Vector3(side * -0.01f, 0.05f, -0.12f), elbow + new Vector3(side * -0.07f, 0.06f, -0.16f)], 0.032f);
        }

        knees!.Trim(gold, 0.012f, Edges.Start | Edges.End | Edges.Sides);
    }

    // A hood of cloth around a mask without a mouth: a ridge down its middle, two slanted slits that glow and a line of gold below each.
    private void Head(Fitting fit)
    {
        Bind head = Bind.To(BodyBone.Head);
        Physique body = fit.Body;
        Profile back = new((0, 0.004f), (0.3f, 0.02f), (0.6f, 0.03f), (0.85f, 0.024f), (1, 0.014f));
        Limb hood = new((along, turn, ease) => body.Skull(turn, along, 0.012f + ease) + (Vector3.Forward * back[along] * MathF.Max(-MathF.Cos(turn * MathF.Tau), 0)), (_, _) => head);
        Sheet cloth = fit.Sculpt.Wrap(new Shell(hood, 0.004f, 0.996f, 22, 32, dusk) { IsClosedAtStart = true, IsClosedAtEnd = true });
        cloth.Seam(0.5f, [new(0, 0), new(0, 1)], false, 0.7f);

        foreach (int side in sides)
        {
            foreach (float height in new[] { 0.3f, 0.5f, 0.7f })
            {
                cloth.Crease(side * 0.3f, new Vector2(side * -0.05f, height + 0.1f), new Vector2(side * 0.09f, height - 0.06f), 0.014f, side * 0.4f, 0.006f);
            }
        }

        Profile wide = new((0, 0.13f), (0.08f, 0.17f), (0.3f, 0.205f), (0.55f, 0.21f), (0.75f, 0.18f), (0.88f, 0.1f), (0.94f, 0.02f));
        float Keel(float turn)
            => MathF.Exp(-MathF.Pow(turn / 0.035f, 2));
        Limb face = new((along, turn, ease) => body.Skull(turn, along, 0.026f + (0.012f * Keel(turn)) + ease), (_, _) => head);
        Sheet mask = fit.Sculpt.Wrap(new Shell(face, 0.012f, 0.94f, 26, 30, bone) { Span = along => (-wide[along], wide[along]), Thickness = 0.014f, Lining = dusk.Lit(-0.5f), Fineness = 1.6f });
        mask.Light((_, _, turn) => (0.45f * MathF.Exp(-MathF.Pow((turn + 0.014f) / 0.012f, 2))) - (0.4f * MathF.Exp(-MathF.Pow((turn - 0.02f) / 0.018f, 2))) - (0.35f * Mathf.SmoothStep(0.1f, 0.2f, MathF.Abs(turn))));

        // Each eye is a slit that rises toward the temple.
        float Middle(float turn)
            => 0.425f + (1.05f * (MathF.Abs(turn) - 0.03f));
        float Half(float turn)
            => 0.036f * MathF.Pow(MathF.Max(MathF.Sin(MathF.PI * Math.Clamp((MathF.Abs(turn) - 0.03f) / 0.12f, 0, 1)), 0), 0.8f);
        float Socket(float along, float turn)
            => MathF.Min((Half(turn) + 0.024f - MathF.Abs(along - Middle(turn))) * mask.Pace, (0.076f - MathF.Abs(MathF.Abs(turn) - 0.092f)) * mask.Girth(along));
        mask.Cover(hollow, (_, along, turn) => Socket(along, turn), 0.0015f);
        mask.Light((_, along, turn) => (0.35f * MathF.Exp(-MathF.Pow((Socket(along, turn) + 0.006f) / 0.0035f, 2))) - (0.4f * MathF.Exp(-MathF.Pow((Socket(along, turn) + 0.0005f) / 0.002f, 2))));

        foreach (int side in sides)
        {
            Limb slit = new((along, turn, ease) => face.At(Middle(side * turn) + ((along - 0.5f) * 2 * Half(side * turn)), side * turn, ease + 0.0016f), (_, _) => head);
            fit.Sculpt.Wrap(new Shell(slit, 0, 1, 4, 16, core) { Span = _ => (0.031f, 0.149f) });
            mask.Line(gold, 0, 0.008f, [new(side * 0.05f, 0.33f), new(side * 0.056f, 0.2f), new(side * 0.04f, 0.04f)], true, 0.5f);
            Vector3 temple = body.Skull(side * 0.215f, 0.72f, 0.014f);
            Horn(fit, head, [temple, temple + new Vector3(side * 0.075f, 0.03f, -0.03f), temple + new Vector3(side * 0.12f, 0.1f, -0.1f), temple + new Vector3(side * 0.1f, 0.2f, -0.2f)], 0.036f);
        }

        mask.Line(gold, 0, 0.016f, [new(0, 0.94f), new(0, 0.52f)], false, 0.8f).Trim(gold, 0.007f, Edges.Sides | Edges.End);
    }

    // A band with six points, every other one taller and with a spark above it.
    private void Crown(Sculpt sculpt)
    {
        float Point(float turn)
            => MathF.Abs((Mathf.PosMod(turn * 6, 1) * 2) - 1);
        bool IsTall(float turn)
            => Mathf.PosMod(MathF.Round(turn * 6), 2) == 0;
        float Top(float turn)
            => 0.03f + ((IsTall(turn) ? 0.14f : 0.085f) * MathF.Pow(Point(turn), 1.7f));
        Limb band = new(
            (along, turn, ease) =>
            {
                float height = Mathf.Lerp(-0.024f, Top(turn), along);
                float radius = 0.145f + (0.22f * MathF.Max(height, 0)) + (0.006f * MathF.Cos(MathF.Min(height, 0.03f) * 90)) + ease;
                return new Vector3(MathF.Sin(turn * MathF.Tau) * radius, height, MathF.Cos(turn * MathF.Tau) * radius);
            },
            (_, _) => default);
        Sheet sheet = sculpt.Wrap(new Shell(band, 0, 1, 10, 96, gold) { Thickness = 0.012f, Lining = gold.Lit(-0.35f) });
        sheet.Light((_, along, turn) =>
        {
            float height = Mathf.Lerp(-0.024f, Top(turn), along);
            float ridge = 1 - Point(turn);
            return (0.5f * MathF.Exp(-MathF.Pow((height + 0.004f) / 0.007f, 2))) - (0.6f * MathF.Exp(-MathF.Pow((height - 0.02f) / 0.006f, 2))) + (height > 0.024f ? (0.55f * MathF.Exp(-MathF.Pow(ridge / 0.1f, 2))) - (0.3f * Mathf.SmoothStep(0.12f, 0.6f, ridge)) : 0);
        });

        for (int point = 0; point < 6; point++)
        {
            float turn = point / 6f;
            Vector3 foot = band.At(0.35f, turn) with { Y = -0.002f };
            sculpt.Ball(IsTall(turn) ? core : wine with { Gloss = 0.5f }, default, foot, new Vector3(0.013f, 0.013f, 0.013f));

            if (IsTall(turn))
            {
                sculpt.Ball(core, default, band.At(1, turn) + new Vector3(0, 0.034f, 0), new Vector3(0.016f, 0.021f, 0.016f));
            }
        }
    }

    private void Horn(Fitting fit, Bind bind, IReadOnlyList<Vector3> way, float girth)
        => fit.Sculpt.Horn(gold, bind, way, new Profile((0, girth), (0.3f, girth * 0.86f), (0.7f, girth * 0.42f), (0.94f, girth * 0.1f), (1, 0.001f)), Vector3.Right).Light((_, along, turn) => (0.35f * MathF.Exp(-MathF.Pow((MathF.Abs(turn) - 0.25f) / 0.08f, 2))) - (0.5f * Mathf.SmoothStep(0.3f, 0, along)) + (0.2f * along));
}
