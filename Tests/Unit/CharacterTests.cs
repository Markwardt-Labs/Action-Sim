namespace Markwardt.LingeringSky;

/// <summary>
/// The bodies of heroes, which are built in code from the choices of their players: the measures they are built by, the garments and
/// the hair that are laid over them, and what comes of every body, outfit and way to wear the hair in the wardrobe.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CharacterTests(Node testScene) : TestClass(testScene)
{
    private readonly ClipLibrary clips = new();
    private readonly Wardrobe wardrobe = new();
    private readonly MeasureBook measures = new();
    private readonly MeshProbe probe = new();
    private readonly PaintProbe paints = new();
    private readonly ErrorWatch watch = new();
    private readonly Paint red = new(new Color(0.8f, 0.2f, 0.1f));
    private readonly Paint green = new(new Color(0.2f, 0.7f, 0.2f));
    private readonly Paint blue = new(new Color(0.1f, 0.2f, 0.8f));
    private CharacterForge? forge;

    private CharacterForge Forge => forge ??= new CharacterForge(clips, wardrobe);

    private Physique Man => new(clips.Rig, measures.Man);

    private Physique Woman => new(clips.Rig, measures.Woman, true);

    /// <summary>Listens for what the engine complains about.</summary>
    [Setup]
    public void Open()
    {
        watch.Found.Clear();
        OS.AddLogger(watch);
    }

    /// <summary>Stops listening.</summary>
    [Cleanup]
    public void Close()
        => OS.RemoveLogger(watch);

    /// <summary>
    /// Every body has the bones of the skeleton, the same on both sides, and legs as long as those of the skeleton, or its feet would not
    /// stay on the ground. Its limbs tell where their surface is and which bones it follows, and its skull where a place on the head is.
    /// </summary>
    [Test]
    public void ABodyHasItsMeasures()
    {
        BodyRig rig = clips.Rig;

        foreach ((string name, BodyMeasures taken) in new[] { ("man", measures.Man), ("woman", measures.Woman), ("lancer", measures.Lancer), ("regent", measures.Regent) })
        {
            Physique body = new(rig, taken);
            body.Measures.ShouldBeSameAs(taken);
            body.Joints.Count.ShouldBe(BodyRig.Count, name);

            foreach (BodyBone bone in Enum.GetValues<BodyBone>())
            {
                Vector3 joint = body.Joints[(int)bone];
                body.Joints[rig.Opposites[(int)bone]].DistanceTo(joint with { X = -joint.X }).ShouldBeLessThan(0.0001f, $"{name}: {bone}");
            }

            foreach ((BodyBone from, BodyBone to) in new[] { (BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg), (BodyBone.LeftLowerLeg, BodyBone.LeftFoot) })
            {
                body.Joint(from, 1).DistanceTo(body.Joint(to, 1)).ShouldBe(rig.Joint(from).DistanceTo(rig.Joint(to)), 0.004f, $"{name}: from {from} to {to}");
            }

            // Heroes and monsters alike have large heads: six and a half to seven and a half of them make a body.
            ((body.Chin + body.HeadHeight) / body.HeadHeight).ShouldBeInRange(6.5f, 7.5f, name);
            body.Joint(BodyBone.LeftHand, 1).ShouldBe(body.Joints[(int)BodyBone.LeftHand]);
            body.Joint(BodyBone.LeftHand, -1).ShouldBe(body.Joints[(int)BodyBone.RightHand]);
            body.Bone(BodyBone.LeftFoot, 1).ShouldBe((int)BodyBone.LeftFoot);
            body.Bone(BodyBone.LeftFoot, -1).ShouldBe((int)BodyBone.RightFoot);
            body.Bone(BodyBone.Head, -1).ShouldBe((int)BodyBone.Head);
            body.Elbow.ShouldBeInRange(0.4f, 0.6f, name);
            body.Knee.ShouldBeInRange(0.4f, 0.6f, name);
            body.Chin.ShouldBe(body.Face.Chin);
            body.LegAt(body.Joint(BodyBone.LeftUpperLeg, 1).Y).ShouldBe(0, 0.0001f, name);
            body.LegAt(body.Joint(BodyBone.LeftFoot, 1).Y).ShouldBe(1, 0.0001f, name);
            body.LegAt(taken.Belt).ShouldBeLessThan(0, name);

            Vector3 middle = new(0, body.Chin + (body.HeadHeight * 0.5f), taken.SkullAxis);
            body.Skull(0, 0).Y.ShouldBe(body.Chin, 0.0001f, name);
            body.Skull(0.3f, 1).Y.ShouldBe(body.Chin + body.HeadHeight, 0.0001f, name);
            body.Skull(0.3f, 1, 0.05f).DistanceTo(body.Skull(0.3f, 1) + (Vector3.Up * 0.05f)).ShouldBeLessThan(0.0001f, name);
            body.Skull(0, 0.5f).Z.ShouldBeGreaterThan(body.Skull(0.5f, 0.5f).Z + 0.18f, name);
            body.Skull(0.25f, 0.5f).X.ShouldBeInRange(0.08f, 0.1f, name);
            body.Skull(0.75f, 0.5f).X.ShouldBeInRange(-0.1f, -0.08f, name);
            body.Skull(-0.25f, 0.5f).DistanceTo(body.Skull(0.75f, 0.5f)).ShouldBeLessThan(0.0001f, name);
            body.SkullFacing(0, 0.5f).Z.ShouldBeGreaterThan(0.95f, name);
            body.SkullFacing(0.25f, 0.55f).X.ShouldBeGreaterThan(0.95f, name);
            body.SkullFacing(0.2f, 1).ShouldBe(Vector3.Up, name);

            for (int step = 0; step < 40; step++)
            {
                (float turn, float height) = (step * 0.025f, 0.08f + (step % 9 * 0.1f));
                Vector3 plain = body.Skull(turn, height);
                Vector3 lifted = body.Skull(turn, height, 0.02f);
                lifted.DistanceTo(plain).ShouldBe(0.02f, 0.0001f, $"{name} at {turn}, {height}");
                lifted.DistanceTo(middle).ShouldBeGreaterThan(plain.DistanceTo(middle), $"{name} at {turn}, {height}");
            }

            // The trunk: in front first, then on to the left, further out with ease, and each height on the bones beside it.
            body.Trunk.At(1.2f, 0).Z.ShouldBeGreaterThan(body.Trunk.At(1.2f, 0.5f).Z + 0.12f, name);
            body.Trunk.At(1.2f, 0.25f).X.ShouldBeGreaterThan(0.09f, name);
            (body.Trunk.At(1.2f, 0.25f, 0.03f).X - body.Trunk.At(1.2f, 0.25f).X).ShouldBe(0.03f, 0.0001f, name);
            body.Trunk.At(1.2f, 0.4f).Y.ShouldBe(1.2f, name);
            body.Trunk.Bind(0.9f, 0).ShouldBe(Bind.To(BodyBone.Hips), name);
            body.Trunk.Bind(1.23f, 0).First.ShouldBe((int)BodyBone.Chest, name);
            body.Trunk.Bind(taken.Collar - 0.06f, 0.25f).First.ShouldBe((int)BodyBone.LeftShoulder, name);
            body.Trunk.Bind(taken.Collar - 0.06f, 0.75f).First.ShouldBe((int)BodyBone.RightShoulder, name);
            body.Trunk.Bind(taken.Collar - 0.06f, 0).First.ShouldBe((int)BodyBone.UpperChest, name);
            body.Neck.Bind(taken.Collar - 0.035f, 0).ShouldBe(Bind.To(BodyBone.UpperChest), name);
            body.Neck.Bind(body.Chin + 0.06f, 0).ShouldBe(Bind.To(BodyBone.Head), name);
            body.Neck.At(taken.Top, 0.25f).X.ShouldBe(taken.Neck.X, 0.001f, name);

            // The trunk runs on as the neck without a step between them.
            for (float height = taken.Collar - 0.05f; height < body.Chin + 0.06f; height += 0.004f)
            {
                body.Trunk.At(height, 0.25f).DistanceTo(body.Trunk.At(height + 0.004f, 0.25f)).ShouldBeLessThan(0.02f, $"{name} at {height}");
            }

            foreach (int side in new[] { 1, -1 })
            {
                Limb arm = body.Arm(side);
                Vector3 shoulder = body.Joint(BodyBone.LeftUpperArm, side);
                Vector3 wrist = body.Joint(BodyBone.LeftHand, side);
                arm.At(0, 0).DistanceTo(shoulder).ShouldBeInRange(0.02f, 0.07f, name);
                arm.At(1, 0).DistanceTo(wrist).ShouldBeInRange(0.015f, 0.045f, name);
                arm.At(0.5f, 0, 0.02f).DistanceTo(arm.At(0.5f, 0)).ShouldBe(0.02f, 0.0001f, name);
                (arm.At(-0.2f, 0).X * side).ShouldBeLessThan(shoulder.X * side, name);
                arm.Bind(0.2f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftUpperArm, side)), name);
                arm.Bind(0.8f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftLowerArm, side)), name);
                arm.Bind(1.05f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftHand, side)), name);
                arm.Bind(body.Elbow, 0).FirstShare.ShouldBe(0.5f, 0.01f, name);
                arm.Bind(-0.2f, 0).First.ShouldBe(body.Bone(BodyBone.LeftShoulder, side), name);

                Limb leg = body.Leg(side);
                Vector3 ankle = body.Joint(BodyBone.LeftFoot, side);
                leg.At(1, 0).DistanceTo(ankle).ShouldBeInRange(0.02f, 0.06f, name);
                leg.Bind(0.35f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftUpperLeg, side)), name);
                leg.Bind(0.75f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftLowerLeg, side)), name);
                leg.Bind(1.05f, 0).ShouldBe(Bind.To(body.Bone(BodyBone.LeftFoot, side)), name);

                // Above the crotch each leg is its half of the hips: outside where the trunk is, inside at the middle, where the other half meets it.
                float belt = body.LegAt(taken.Belt);
                leg.At(belt, 0.25f).DistanceTo(body.Trunk.At(taken.Belt, side * 0.25f)).ShouldBeLessThan(0.0001f, name);
                leg.At(belt, 0.75f).X.ShouldBe(0, 0.005f, name);
                leg.Bind(belt, 0.25f).First.ShouldBe((int)BodyBone.Hips, name);
            }
        }
    }

    /// <summary>A woman's body is drawn in at the waist between hips and a chest that stand out, and slighter than a man's in every other measure; his runs straight down from broad shoulders. Both have faces that narrow to the chin with eyes that take up most of their width.</summary>
    [Test]
    public void ManAndWomanAreBuiltDifferently()
    {
        Physique man = Man;
        Physique woman = Woman;
        man.IsFemale.ShouldBeFalse();
        woman.IsFemale.ShouldBeTrue();

        foreach (BodyBone joint in new[] { BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand })
        {
            woman.Joint(joint, 1).X.ShouldBeLessThan(man.Joint(joint, 1).X - 0.03f, joint.ToString());
            woman.Joint(joint, 1).Y.ShouldBeLessThan(man.Joint(joint, 1).Y, joint.ToString());
        }

        float Wide(Physique body, float height)
            => body.Trunk.At(height, 0.25f).X;
        float Out(Physique body, float turn)
            => body.Trunk.At(body.Measures.Bust, turn).Z - body.Trunk.At(body.Measures.Waist, turn).Z;
        (Wide(woman, woman.Measures.Waist) / Wide(woman, woman.Measures.Crotch + 0.06f)).ShouldBeLessThan(0.65f);
        (Wide(man, man.Measures.Waist) / Wide(man, man.Measures.Crotch + 0.06f)).ShouldBeGreaterThan(0.7f);
        Wide(woman, woman.Measures.Waist).ShouldBeLessThan(Wide(man, man.Measures.Waist) - 0.015f);
        Wide(man, 1.395f).ShouldBeGreaterThan(Wide(man, man.Measures.Waist) * 1.45f);
        Wide(man, 1.395f).ShouldBeGreaterThan(Wide(woman, 1.37f) * 1.3f);
        Out(woman, 0.07f).ShouldBeGreaterThan(0.045f);
        Out(man, 0.07f).ShouldBeLessThan(0.035f);
        woman.Measures.Neck.X.ShouldBeLessThan(man.Measures.Neck.X * 0.85f);
        woman.Measures.Hands.ShouldBeLessThan(man.Measures.Hands);

        for (float along = 0; along <= 1; along += 0.1f)
        {
            woman.Measures.Arm[along].ShouldBeLessThan(man.Measures.Arm[along], $"arm at {along}");
        }

        foreach (Physique body in new[] { man, woman })
        {
            string name = body.IsFemale ? "woman" : "man";
            FaceMap map = body.Face;
            float eyes = map.Eye.Y / body.HeadHeight;
            float mouth = map.Mouth / body.HeadHeight;
            (body.Skull(0.25f, 0.6f).X * 2).ShouldBeLessThan(body.HeadHeight * 0.75f, name);
            body.Skull(0.25f, mouth).X.ShouldBeLessThan(body.Skull(0.25f, eyes).X * 0.86f, name);
            body.Skull(0.25f, 0.02f).X.ShouldBeLessThan(body.Skull(0.25f, eyes).X * 0.35f, name);
            eyes.ShouldBeInRange(0.42f, 0.48f, name);
            wardrobe.Faces.ShouldAllBe(face => face.EyeWide * 2 > body.Skull(0.25f, eyes).X * 0.8f, name);
            (map.Eye.X + (wardrobe.Faces.Max(face => face.EyeWide) * 0.5f)).ShouldBeLessThan(body.Skull(0.25f, eyes).X, name);

            // The picture of the face lies straight on the front of the head, and the back of the head is sent beyond it.
            map.Coord(new Vector3(0, map.Chin + map.Top, 0.1f), true).DistanceTo(new Vector2(0.5f, 0)).ShouldBeLessThan(0.0001f, name);
            map.Coord(new Vector3(map.Span * 0.5f, map.Chin + map.Top - map.Span, 0.1f), true).DistanceTo(Vector2.One).ShouldBeLessThan(0.0001f, name);
            map.Coord(new Vector3(0, map.Chin + map.Top, -0.1f), false).DistanceTo(new Vector2(0.5f, 2)).ShouldBeLessThan(0.0001f, name);
            new[] { 0, map.Mouth, map.Nose, map.Bridge, map.Top }.ShouldBeInOrder();
        }
    }

    /// <summary>What a body is built with hands out its paints by number, around the ends of their lists, and keeps track of what stands around the neck.</summary>
    [Test]
    public void AFittingHandsOutPaints()
    {
        Paint skin = new(Colors.Wheat);
        Paint hair = new(Colors.Brown, 0.3f);
        Fitting fit = new(Man, new Sculpt(new Canvas(256)), skin, hair, [red, blue], [blue], new HashSet<int> { 1 });
        fit.Skin.ShouldBe(skin);
        fit.Hair.ShouldBe(hair);
        fit.Part(0).ShouldBe(red);
        fit.Part(1).ShouldBe(blue);
        fit.Part(2).ShouldBe(red);
        fit.Part(-1).ShouldBe(blue);
        fit.Trim(0).ShouldBe(blue);
        fit.Trim(5).ShouldBe(blue);
        fit.Grips(1).ShouldBeTrue();
        fit.Grips(-1).ShouldBeFalse();
        new[] { fit.Leather, fit.Hide, fit.Brass, fit.Steel, fit.Rubber, fit.Dark, fit.Piping }.Distinct().Count().ShouldBe(7);

        // What stands around the neck later lies outside of what stood there before, and the taller of them counts.
        fit.Ruff.ShouldBeNull();
        fit.Surround(1.5f, turn => new Vector3(MathF.Sin(turn * MathF.Tau) * 0.1f, 1.5f, (MathF.Cos(turn * MathF.Tau) * 0.1f) + fit.NeckAxis));
        fit.Surround(1.45f, turn => new Vector3(MathF.Sin(turn * MathF.Tau) * 0.15f, 1.45f, (MathF.Cos(turn * MathF.Tau) * 0.05f) + fit.NeckAxis));
        (float top, Func<float, float> reach) = fit.Ruff.ShouldNotBeNull();
        top.ShouldBe(1.5f);
        reach(0).ShouldBe(0.1f, 0.0001f);
        reach(0.25f).ShouldBe(0.15f, 0.0001f);

        // A bow is as wide as it was asked for, the same on both sides of its knot.
        fit.Bow(red, Bind.To(BodyBone.Head), new Vector3(0, 1, 0), 0.4f, Vector3.Back).ShouldBeOfType<Sheet>().Ground.ShouldBe(red);
        ArrayMesh bow = fit.Sculpt.Commit().Value;
        bow.GetAabb().Size.X.ShouldBeInRange(0.36f, 0.5f);
        (bow.GetAabb().Position.X + bow.GetAabb().End.X).ShouldBe(0, 0.001f);
        probe.Holes(bow).Share.ShouldBeLessThan(0.001f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Whatever is put on lies over what was put on before it, and no skin is built where a garment covers it: only the hands, the head
    /// and the stretches of arm and leg that are bare.
    /// </summary>
    [Test]
    public void GarmentsLieOnEachOther()
    {
        foreach (Physique body in new[] { Man, Woman })
        {
            string name = body.IsFemale ? "woman" : "man";
            BodyMeasures taken = body.Measures;
            Tailor tailor = Dresser(body);
            Fitting fit = tailor.Fit;
            tailor.Fit.Body.ShouldBeSameAs(body);
            tailor.Measures.ShouldBeSameAs(taken);
            tailor.Worn(taken.Bust).ShouldBe(0);
            tailor.Top(red, taken.Belt - 0.1f, 0.01f);
            float shirt = tailor.Worn(taken.Bust);
            shirt.ShouldBe(0.01f, 0.003f, name);
            tailor.Jacket(green, blue, taken.Belt, 0.1f, 0.1f, 0.004f);
            tailor.Worn(taken.Bust, 0.5f).ShouldBeGreaterThan(shirt + 0.005f, name);
            tailor.Worn(taken.Bust, 0).ShouldBe(shirt, 0.0001f, name);
            tailor.Worn(taken.Belt - 0.05f, 0.5f).ShouldBeLessThan(tailor.Worn(taken.Bust, 0.5f), name);
            tailor.Belt(blue, fit.Brass, taken.Belt + 0.03f);
            tailor.Worn(taken.Belt + 0.03f).ShouldBeGreaterThan(tailor.Worn(taken.Belt + 0.1f), name);
            tailor.Girth(taken.Bust, 0.01f).ShouldBe(tailor.Girth(taken.Bust) + (MathF.PI * 1.04f * 0.02f), 0.0001f, name);

            // Cloth hangs clear of the hips below the belt, and follows a leg the more the further down it hangs. Armor bends only below the ribs.
            float side = body.Trunk.At(taken.Crotch + 0.07f, 0.25f).X;
            tailor.Trunk.At(taken.Crotch + 0.01f, 0.25f).X.ShouldBeGreaterThan(side + 0.02f, name);
            tailor.Trunk.At(0.4f, 0.25f).X.ShouldBeGreaterThan(side + 0.02f, name);
            tailor.Trunk.Bind(0.75f, 0.25f).First.ShouldBe((int)BodyBone.LeftUpperLeg, name);
            tailor.Trunk.Bind(0.75f, 0.75f).First.ShouldBe((int)BodyBone.RightUpperLeg, name);
            tailor.Trunk.Bind(0.3f, 0.25f).First.ShouldBe((int)BodyBone.LeftLowerLeg, name);
            Bind between = tailor.Trunk.Bind(0.65f, 0);
            new[] { between.First, between.Second }.ShouldBe([(int)BodyBone.LeftUpperLeg, (int)BodyBone.RightUpperLeg], ignoreOrder: true, name);
            between.FirstShare.ShouldBe(between.SecondShare, 0.01f, name);
            tailor.Trunk.Bind(taken.Bust - 0.08f, 0).First.ShouldBe((int)BodyBone.Chest, name);
            tailor.Cuirass.Bind(taken.Bust - 0.08f, 0).ShouldBe(tailor.Cuirass.Bind(taken.Bust, 0), name);
            tailor.Cuirass.Bind(taken.Bust - 0.08f, 0).First.ShouldBe((int)BodyBone.UpperChest, name);
            tailor.Cuirass.At(taken.Bust, 0.1f).ShouldBe(tailor.Trunk.At(taken.Bust, 0.1f), name);

            // Short sleeves, short trousers and low shoes leave a stretch of each arm and each leg bare.
            tailor.Sleeves(red, 0.4f);
            tailor.Trousers(blue, 0.5f, new Profile((-0.1f, 0.006f), (0.5f, 0.03f)));
            tailor.Shoes(green, blue);
            int before = fit.Sculpt.Triangles;
            tailor.Finish();
            fit.Head.ShouldNotBeNull(name);
            Vector3[] skin = Bare(fit);
            fit.Sculpt.Triangles.ShouldBeGreaterThan(before + 5000, name);
            Limb arm = body.Arm(1);
            Limb leg = body.Leg(-1);
            skin.ShouldContain(corner => corner.DistanceTo(arm.At(0.7f, 0)) < 0.03f, name);
            skin.ShouldContain(corner => corner.DistanceTo(leg.At(0.75f, 0)) < 0.03f, name);
            skin.ShouldNotContain(corner => corner.DistanceTo(arm.At(0.15f, 0)) < 0.03f, name);
            skin.ShouldNotContain(corner => corner.DistanceTo(leg.At(0.2f, 0)) < 0.03f, name);
            skin.ShouldNotContain(corner => corner.DistanceTo(body.Trunk.At(taken.Waist, 0.5f)) < 0.03f, name);
        }

        // Long gloves and stockings leave none. A hem alone would, since skin goes on inside of it for whoever looks into it.
        Tailor covered = Dresser(Man);
        covered.Top(red, covered.Measures.Belt - 0.1f);
        covered.Sleeves(red, 1);
        covered.Gloves(green, 0.8f, green, green);
        covered.Trousers(blue, 0.8f, new Profile((0, 0.01f), (1, 0.02f)));
        covered.Hose(green, 0.6f);
        covered.Shoes(green, blue);
        covered.Finish();
        Bare(covered.Fit).Min(corner => corner.Y).ShouldBeGreaterThan(covered.Measures.Collar - 0.04f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Hair hangs outside of whatever stands around the neck, or lies inside of it when it is too short to fall over its edge, but does not go through it.</summary>
    [Test]
    public void HairKeepsClearOfTheCollar()
    {
        foreach (Physique body in new[] { Man, Woman })
        {
            foreach ((string worn, Action<Tailor> stand) in new (string, Action<Tailor>)[]
            {
                ("collar", tailor => tailor.Collar(red, blue, 0.09f, 0.04f, 0.13f, 0.03f)),
                ("hood", tailor => tailor.Hood(red, blue))
            })
            {
                foreach (HairStyle style in wardrobe.Hairs)
                {
                    // Built alone first, so that the faces of what stands around the neck are known from those of the hair.
                    Vector3[][] faces = [];
                    int cloth = 0;
                    Fitting? fit = null;

                    foreach (bool hasHair in new[] { false, true })
                    {
                        Tailor tailor = Dresser(body);
                        stand(tailor);
                        fit = tailor.Fit;

                        if (hasHair)
                        {
                            style.Cut(new Hairdresser(fit));
                        }

                        faces = [.. probe.Triangles(fit.Sculpt.Commit().Value).Select(triangle => triangle.Corners)];
                        cloth = hasHair ? cloth : faces.Length;
                    }

                    float top = fit!.Ruff.ShouldNotBeNull().Top;
                    Vector3[] through = [.. probe.Crossings([.. faces[cloth..].Where(face => face.Any(corner => corner.Y < top))], faces[..cloth]).Where(place => place.Y < top - 0.012f)];

                    through.Length.ShouldBeLessThanOrEqualTo(6, $"{style.Name} over a {worn} on {(body.IsFemale ? "a woman" : "a man")}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Smooth hair follows the head from the brow up instead of standing around it like a helmet, and the strap of the goggles lies on the hair all the way around.</summary>
    [Test]
    public void HairLiesCloseToTheHead()
    {
        Profile strap = new((0, 0.775f), (0.12f, 0.75f), (0.25f, 0.675f), (0.38f, 0.6f), (0.5f, 0.57f));

        foreach (Physique body in new[] { Man, Woman })
        {
            foreach (string name in new[] { "Parted", "Bob", "Long", "Curls", "Circlet" })
            {
                (Fitting fit, ArrayMesh mesh) = Cut(name);
                Vector3[] corners = mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();

                foreach (float height in new[] { 0.6f, 0.7f, 0.8f, 0.9f, 0.97f })
                {
                    (Vector3 From, Vector3 Way)[] rays = [.. Enumerable.Range(0, 96).Select(step => (step + 0.37f) / 96).Select(turn => (body.Skull(turn, height, 0.6f), -body.SkullFacing(turn, height)))];
                    int[] hits = probe.Hits(mesh, rays);
                    float[] off = [.. Enumerable.Range(0, rays.Length).Where(ray => hits[ray] >= 0).Select(ray => 0.6f - (corners[hits[ray]] - rays[ray].From).Dot(rays[ray].Way))];
                    string where = $"{name} on {(body.IsFemale ? "a woman" : "a man")} at {height}";
                    off.Max().ShouldBeLessThan(name == "Curls" ? 0.05f : 0.038f, where);
                }
            }

            (Fitting goggles, ArrayMesh strapped) = Cut("Goggles");
            Color[] seen = paints.Seen(strapped, goggles.Sculpt.Canvas.Develop().Texture);

            // A single lock may fall over it.
            (Vector3 From, Vector3 Way)[] around = [.. Enumerable.Range(0, 60).Select(step => Mathf.Lerp(0.2f, 0.8f, (step + 0.37f) / 60)).Select(turn => (turn, height: strap[MathF.Min(turn, 1 - turn)])).Select(at => (body.Skull(at.turn, at.height, 0.6f), -body.SkullFacing(at.turn, at.height)))];
            probe.Hits(strapped, around).Count(hit => hit >= 0 && MathF.Abs(seen[hit].H - goggles.Hair.Color.H) < 0.05f && seen[hit].S > 0.3f).ShouldBeLessThan(3, body.IsFemale ? "a woman" : "a man");

            (Fitting Fit, ArrayMesh Mesh) Cut(string name)
            {
                Fitting fit = new(body, new Sculpt(new Canvas()), red, new Paint(new Color(0.9f, 0.85f, 0.1f)), [blue], [blue], new HashSet<int>());
                wardrobe.Hairs.Single(style => style.Name == name).Cut(new Hairdresser(fit));
                return (fit, fit.Sculpt.Commit().Value);
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hat, a helmet or a bandana lies over the hair beneath it, which shows below its edge but nowhere through it.</summary>
    [Test]
    public void HatsLieOverTheHair()
    {
        foreach (string name in new[] { "Peaked cap", "Beret", "Pointed hat", "Bandana", "Sun hat", "Knight helm", "Horned helm", "Winged helm", "Oilskin hat", "Stationmaster's cap", "Headscarf", "Flat cap", "Straw hat" })
        {
            foreach (Physique body in new[] { Man, Woman })
            {
                // All of the hat has one color, since two of them blend into others where they meet.
                Fitting fit = new(body, new Sculpt(new Canvas()), red, new Paint(new Color(0.9f, 0.85f, 0.1f)), [blue], [blue], new HashSet<int>());
                wardrobe.Hairs.Single(style => style.Name == name).Cut(new Hairdresser(fit));
                ArrayMesh mesh = fit.Sculpt.Commit().Value;
                Color[] seen = paints.Seen(mesh, fit.Sculpt.Canvas.Develop().Texture);

                // Seen from all around, a little off the places where the faces of a hat meet.
                int Hair(float height)
                    => probe.Hits(mesh, [.. Enumerable.Range(0, 97).Select(step => (step + 0.37f) / 97).Select(turn => (body.Skull(turn, height, 0.6f), -body.SkullFacing(turn, height)))]).Count(hit => hit >= 0 && MathF.Abs(seen[hit].H - fit.Hair.Color.H) < 0.05f && seen[hit].S > 0.3f);

                // A headscarf is tied below the ears, so what shows of the hair lies in front.
                if (name != "Headscarf")
                {
                    Hair(0.25f).ShouldBeGreaterThan(30, name);
                }

                // A beret is worn to one side, so it leaves more of the hair free on the other.
                foreach (float height in name == "Beret" ? new[] { 0.9f, 0.95f, 0.99f } : [0.8f, 0.85f, 0.9f, 0.95f, 0.99f])
                {
                    Hair(height).ShouldBe(0, $"{name} on {(body.IsFemale ? "a woman" : "a man")} at {height}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Every outfit and every way to wear the hair makes a whole body for a man and for a woman: one surface of many triangles that
    /// stands on the ground with its arms out, is closed from wherever it is seen, follows bones that exist with shares that add up,
    /// and is painted all over.
    /// </summary>
    [Test]
    public void EveryChoiceMakesAWholeBody()
    {
        int most = Math.Max(wardrobe.Hairs.Count, wardrobe.Outfits.Count);
        HashSet<(int Body, string Hair)> hairs = [];
        HashSet<(int Body, string Outfit)> outfits = [];
        int swinging = 0;

        foreach (int body in new[] { 0, 1 })
        {
            Appearance[] looks = [.. Enumerable.Range(0, most).Select(number => wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Body, body), LookPart.Hair, number), LookPart.Outfit, number + (body * 3)))];

            foreach ((Appearance look, CharacterModel model) in looks.Zip(Made(looks)))
            {
                hairs.Add((body, wardrobe.Hair(look).Name));
                outfits.Add((body, wardrobe.Outfit(look).Name));
                swinging += model.Chains.Count;
                Whole(model, $"{(body == 0 ? "a man" : "a woman")} with {wardrobe.Hair(look).Name} in {wardrobe.Outfit(look).Name}");
            }
        }

        hairs.Count.ShouldBe(wardrobe.Hairs.Count * 2);
        outfits.Count.ShouldBe(wardrobe.Outfits.Count * 2);
        swinging.ShouldBeGreaterThan(20);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Every choice shows: another body, way to wear the hair or outfit changes the surface, another skin, hair or dye what it is
    /// painted with, and another face or color of the eyes the picture of the face. A dye for a part that is not there changes nothing.
    /// </summary>
    [Test]
    public void EveryChoiceShows()
    {
        Appearance starter = wardrobe.Pick(wardrobe.Starter, LookPart.Hair, 12);
        CharacterModel usual = Forge.Forge(starter);

        foreach ((LookPart part, int least) in new[] { (LookPart.Body, 9000), (LookPart.Hair, 9000), (LookPart.Outfit, 9000), (LookPart.Skin, 2000), (LookPart.HairColor, 2000), (LookPart.OutfitFirst, 1000), (LookPart.HeadFirst, 300) })
        {
            Changed(usual, Forge.Forge(wardrobe.Pick(starter, part, starter[part] + 1))).ShouldBeGreaterThan(least, part.ToString());
        }

        foreach (LookPart part in new[] { LookPart.Face, LookPart.Eyes, LookPart.Skin, LookPart.HairColor, LookPart.Body })
        {
            CharacterModel other = Forge.Forge(wardrobe.Pick(starter, part, starter[part] + 1));
            paints.Differ(usual.Face, other.Face).ShouldBeGreaterThan(300, part.ToString());
            paints.Differ(usual.Blink, other.Blink).ShouldBeGreaterThan(part == LookPart.Eyes ? -1 : 100, part.ToString());
        }

        foreach (LookPart part in new[] { LookPart.Face, LookPart.Eyes })
        {
            Changed(usual, Forge.Forge(wardrobe.Pick(starter, part, starter[part] + 1))).ShouldBe(0, part.ToString());
        }

        Appearance bareheaded = wardrobe.Pick(starter, LookPart.Hair, 0);
        Changed(Forge.Forge(bareheaded), Forge.Forge(wardrobe.Pick(bareheaded, LookPart.HeadThird, bareheaded[LookPart.HeadThird] + 1))).ShouldBe(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A color for any part of any outfit, hat or helmet is seen somewhere on it, on a body that is gray all over otherwise.</summary>
    [Test]
    public void EveryPartCanBeDyed()
    {
        Physique body = Man;
        Paint gray = new(new Color(0.5f, 0.5f, 0.5f));
        (string Name, int Parts, Action<Fitting> Cut)[] styles =
        [
            .. wardrobe.Outfits.Select(outfit => (outfit.Name, outfit.Parts.Count, (Action<Fitting>)(fit =>
            {
                Tailor tailor = new(fit, new Anatomy(fit));
                outfit.Cut(tailor);
                tailor.Finish(false);
            }))),
            .. wardrobe.Hairs.Where(hair => hair.Parts.Count > 0).Select(hair => (hair.Name, hair.Parts.Count, (Action<Fitting>)(fit => hair.Cut(new Hairdresser(fit)))))
        ];
        (string Name, int Dyed, Action<Fitting> Cut)[] looks = [.. styles.SelectMany(style => Enumerable.Range(-1, style.Parts + 1).Select(part => (style.Name, part, style.Cut)))];
        (Lazy<ArrayMesh> Mesh, Picture Picture)[] made = new (Lazy<ArrayMesh>, Picture)[looks.Length];

        // The first of each style has no part dyed.
        Parallel.For(0, looks.Length, index =>
        {
            Paint[] parts = [.. Enumerable.Range(0, 5).Select(part => part == looks[index].Dyed ? red : gray)];
            Fitting fit = new(body, new Sculpt(new Canvas(512)), gray, gray, parts, parts, new HashSet<int>());
            looks[index].Cut(fit);
            made[index] = (fit.Sculpt.Commit(), fit.Sculpt.Canvas.Develop());
        });
        int plain = 0;

        for (int index = 0; index < looks.Length; index++)
        {
            plain = looks[index].Dyed < 0 ? index : plain;
            Changed((made[plain].Mesh.Value, made[plain].Picture.Texture), (made[index].Mesh.Value, made[index].Picture.Texture)).ShouldBeGreaterThan(index == plain ? -1 : 80, $"{looks[index].Name}: part {looks[index].Dyed}");
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A body is built once for everyone who looks the same, not before it is needed or prepared, and beside the game when it is
    /// prepared. Only so many are kept: one that was not asked for in a long while is built anew, and comes out the same, but none that somebody still waits for is let go.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheSameBodyIsBuiltOnce()
    {
        CharacterForge own = new(clips, wardrobe);
        Appearance look = wardrobe.Starter;
        CharacterModel first = own.Forge(look);
        own.Forge(look).ShouldBeSameAs(first);
        own.Forge(Appearance.Parse(look.Code)).ShouldBeSameAs(first);
        first.IsReady.ShouldBeFalse();
        first.Prepare();
        first.Prepare();

        for (int wait = 0; wait < 1000 && !first.IsReady; wait++)
        {
            await Task.Delay(10);
        }

        first.IsReady.ShouldBeTrue();
        first.Mesh().ShouldBeSameAs(first.Mesh(Grip.Right));
        first.Mesh(Grip.Both).ShouldBeSameAs(first.Mesh(Grip.Both));
        first.Mesh(Grip.Both).ShouldNotBeSameAs(first.Mesh());
        first.Picture.ShouldBeSameAs(first.Picture);
        first.Blink.ShouldNotBeSameAs(first.Face);

        // The same number further around the list of faces is the same face, but a look of its own.
        CharacterModel[] others = [.. Enumerable.Range(1, 72).Select(number => own.Forge(look.With(LookPart.Face, number * wardrobe.Faces.Count)))];
        others.ShouldNotContain(first);
        others.ShouldAllBe(other => !other.IsReady);
        own.Forge(look.With(LookPart.Face, wardrobe.Faces.Count)).ShouldBeSameAs(others[0]);
        CharacterModel again = own.Forge(look);
        again.ShouldNotBeSameAs(first);
        again.Triangles.ShouldBe(first.Triangles);
        Changed(again, first).ShouldBe(0);
        paints.Differ(again.Picture, first.Picture).ShouldBe(0);
        paints.Differ(again.Face, first.Face).ShouldBe(0);
        own.Forge(look).ShouldBeSameAs(again);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The accent of an outfit takes on all of the color of a form and the rest of it a little, while skin, hair and what is worn on the head stay as they are.</summary>
    [Test]
    public void AFormColorsTheOutfit()
    {
        Appearance[] looks = [.. Enumerable.Range(0, wardrobe.Outfits.Count).Select(outfit => wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Outfit, outfit), LookPart.Hair, 12 + outfit))];

        foreach ((Appearance look, CharacterModel model) in looks.Zip(Made(looks)))
        {
            string name = wardrobe.Outfit(look).Name;
            Color[] seen = paints.Seen(model.Mesh(), model.Picture);
            Vector3[] corners = model.Mesh().SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            seen.Count(color => color.A > 0.95f).ShouldBeGreaterThan(40, name);
            seen.Count(color => color.A is > 0.2f and < 0.4f).ShouldBeGreaterThan(1000, name);

            // Shirts run on up the neck beneath its skin, so only what lies above them counts.
            Enumerable.Range(0, seen.Length).Where(corner => corners[corner].Y > Man.Chin + 0.08f && seen[corner].A > 0.01f).ShouldBeEmpty(name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hand that holds something is closed, and an open one reaches further out. Whatever the hands do, one picture serves the body.</summary>
    [Test]
    public void HandsCloseAroundWhatTheyHold()
    {
        CharacterModel model = Forge.Forge(wardrobe.Starter);
        Aabb right = model.Mesh().GetAabb();
        Aabb none = model.Mesh(Grip.None).GetAabb();
        Aabb both = model.Mesh(Grip.Both).GetAabb();
        right.End.X.ShouldBeGreaterThan(-right.Position.X + 0.02f);
        none.End.X.ShouldBe(-none.Position.X, 0.002f);
        both.End.X.ShouldBe(-both.Position.X, 0.002f);
        none.End.X.ShouldBe(right.End.X, 0.0001f);
        both.Position.X.ShouldBe(right.Position.X, 0.0001f);
        none.Size.X.ShouldBeGreaterThan(both.Size.X + 0.04f);

        Godot.Collections.Array open = model.Mesh(Grip.None).SurfaceGetArrays(0);
        Godot.Collections.Array closed = model.Mesh(Grip.Both).SurfaceGetArrays(0);
        closed[(int)Mesh.ArrayType.TexUV].AsVector2Array().ShouldBe(open[(int)Mesh.ArrayType.TexUV].AsVector2Array());
        closed[(int)Mesh.ArrayType.Bones].AsInt32Array().ShouldBe(open[(int)Mesh.ArrayType.Bones].AsInt32Array());
        Vector3[] here = open[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        Vector3[] there = closed[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        int[] bones = open[(int)Mesh.ArrayType.Bones].AsInt32Array();
        int[] moved = [.. Enumerable.Range(0, here.Length).Where(corner => here[corner] != there[corner]).Select(corner => bones[corner * 4]).Distinct()];
        moved.ShouldBe([(int)BodyBone.LeftHand, (int)BodyBone.RightHand], ignoreOrder: true);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// The picture of a face shows nothing but its features: eyes in the color asked for with a light in them, lashes, brows and a
    /// mouth, rosy cheeks for a face that has them, and lids instead of eyes when they are shut. Every face of the wardrobe is one
    /// of its own, on a man and on a woman.
    /// </summary>
    [Test]
    public void FacesArePainted()
    {
        FacePainter painter = new();
        FaceMap map = measures.Woman.Face;
        Color sky = wardrobe.EyeColors[0].Color;
        Color raven = wardrobe.HairColors[0].Color;
        Color fair = wardrobe.Skins[1].Color;
        FaceStyle bright = wardrobe.Faces[0];
        Texture2D Face(FaceStyle style, Color? eye = null, Color? hair = null, Color? skin = null, bool isFemale = true, bool isBlinking = false)
            => painter.Paint(style, isFemale ? map : measures.Man.Face, eye ?? sky, hair ?? raven, skin ?? fair, isFemale, isBlinking).Texture;
        Texture2D open = Face(bright);
        Texture2D shut = Face(bright, isBlinking: true);
        open.GetWidth().ShouldBe(512);
        open.GetHeight().ShouldBe(512);
        Image picture = open.GetImage();
        picture.HasMipmaps().ShouldBeTrue();
        picture.GetPixel(2, 2).A.ShouldBe(0);
        picture.GetPixel(256, 20).A.ShouldBe(0);
        picture.GetPixel(256, 508).A.ShouldBe(0);
        paints.Near(picture.GetPixel(2, 2), fair).ShouldBeTrue();

        // Blue in the eyes, a light in them, the white beside them and dark lashes above them.
        bool IsBlue(Color color) => color.A > 0.9f && color.B > color.R + 0.2f && color.B > 0.35f;
        bool IsRed(Color color) => color.A > 0.9f && color.R > color.B + 0.25f && color.R > color.G + 0.3f && color.R > 0.4f && color.G < 0.4f;
        bool IsLight(Color color) => color.A > 0.9f && color.R > 0.84f && color.G > 0.86f && color.B > 0.9f;
        bool IsDark(Color color) => color.A > 0.9f && color.R < 0.2f && color.G < 0.2f && color.B < 0.25f;
        paints.Count(open, IsBlue).ShouldBeGreaterThan(400);
        paints.Count(shut, IsBlue).ShouldBe(0);
        paints.Count(open, IsLight).ShouldBeGreaterThan(20);
        paints.Count(shut, IsLight).ShouldBe(0);
        paints.Count(open, IsDark).ShouldBeGreaterThan(400);
        paints.Count(shut, IsDark).ShouldBeGreaterThan(300);

        // A shut eye is drawn as heavily as the lashes of an open one, or a hero seen from afar would have no face while it is hurt.
        foreach (FaceStyle face in wardrobe.Faces)
        {
            foreach (bool isFemale in new[] { false, true })
            {
                FaceMap spots = isFemale ? map : measures.Man.Face;
                int column = (int)((0.5f + (spots.Eye.X / spots.Span)) * 512);
                int row = (int)((spots.Top - spots.Eye.Y) / spots.Span * 512);
                Image lids = Face(face, isFemale: isFemale, isBlinking: true).GetImage();
                string name = $"{face.Name} {(isFemale ? "woman" : "man")}";

                foreach (int side in new[] { column, 511 - column })
                {
                    Enumerable.Range(row - 20, 90).Count(at => lids.GetPixel(side, at) is { A: > 0.9f } color && color.Luminance < 0.35f).ShouldBeGreaterThanOrEqualTo(8, name);
                }
            }
        }

        // Both eyes, mirrored: as much is painted on the left half as on the right.
        int left = 0;
        int right = 0;

        for (int row = 0; row < 512; row += 2)
        {
            for (int column = 0; column < 256; column += 2)
            {
                left += picture.GetPixel(column, row).A > 0.5f ? 1 : 0;
                right += picture.GetPixel(511 - column, row).A > 0.5f ? 1 : 0;
            }
        }

        left.ShouldBeGreaterThan(500);
        right.ShouldBeInRange(left - 60, left + 60);

        // Eyes take the color they are given, and the brows that of the hair.
        Texture2D ruby = Face(bright, wardrobe.EyeColors[8].Color);
        paints.Count(ruby, IsBlue).ShouldBe(0);
        paints.Count(ruby, IsRed).ShouldBeGreaterThan(paints.Count(open, IsRed) + 400);
        paints.Differ(open, Face(bright, hair: wardrobe.HairColors[7].Color)).ShouldBeGreaterThan(200);
        paints.Differ(open, Face(bright, skin: wardrobe.Skins[6].Color)).ShouldBeGreaterThan(200);
        paints.Differ(open, Face(bright, isFemale: false)).ShouldBeGreaterThan(200);
        paints.Differ(open, Face(bright)).ShouldBe(0);

        // Cheeks are the rosier the more a face blushes, and a mouth is open only on one that opens it.
        (int cheekColumn, int cheekRow) = ((int)((0.5f + (map.Eye.X * 1.3f / map.Span)) * 512), (int)((map.Top - (map.Eye.Y - 0.032f)) / map.Span * 512));
        FaceStyle stern = wardrobe.Faces.MinBy(face => face.Blush)!;
        bright.Blush.ShouldBeGreaterThan(stern.Blush + 0.2f);
        float rosy = picture.GetPixel(cheekColumn, cheekRow).A;
        rosy.ShouldBeGreaterThan(0.15f);
        picture.GetPixel(511 - cheekColumn, cheekRow).A.ShouldBe(rosy, 0.02f);
        Face(stern).GetImage().GetPixel(cheekColumn, cheekRow).A.ShouldBeLessThan(rosy - 0.05f);
        FaceStyle cheery = wardrobe.Faces.First(face => face.Open > 0);
        bool IsTooth(Color color) => color.A > 0.9f && MathF.Abs(color.R - 0.94f) < 0.05f && MathF.Abs(color.G - 0.92f) < 0.05f && MathF.Abs(color.B - 0.89f) < 0.04f;
        paints.Count(Face(cheery), IsTooth).ShouldBeGreaterThan(paints.Count(open, IsTooth) + 60);

        HashSet<int> pictures = [];

        foreach (FaceStyle face in wardrobe.Faces)
        {
            foreach (bool isFemale in new[] { false, true })
            {
                HashCode hash = new();
                hash.AddBytes(Face(face, isFemale: isFemale).GetImage().GetData());
                pictures.Add(hash.ToHashCode());
            }
        }

        pictures.Count.ShouldBe(wardrobe.Faces.Count * 2);
        watch.Found.ShouldBeEmpty();
    }

    // Has several bodies built at once, which takes hardly longer than one of them.
    private CharacterModel[] Made(IReadOnlyList<Appearance> looks)
    {
        CharacterModel[] models = [.. looks.Select(Forge.Forge)];

        foreach (CharacterModel model in models)
        {
            model.Prepare();
        }

        return models;
    }

    private Tailor Dresser(Physique body)
    {
        // Skin and hair of colors that nothing else has can be told from leather and cloth.
        Fitting fit = new(body, new Sculpt(new Canvas()), new Paint(new Color(0.9f, 0.2f, 0.9f)), new Paint(new Color(0.9f, 0.85f, 0.1f)), [red, green, blue], [green, blue, red], new HashSet<int>());
        return new Tailor(fit, new Anatomy(fit));
    }

    // The corners of what was built that are painted as skin, lit or not.
    private Vector3[] Bare(Fitting fit)
    {
        ArrayMesh mesh = fit.Sculpt.Commit().Value;
        Color[] seen = paints.Seen(mesh, fit.Sculpt.Canvas.Develop().Texture);
        Vector3[] corners = mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        return [.. corners.Where((_, index) => MathF.Abs(seen[index].H - fit.Skin.Color.H) < 0.04f && seen[index].S > 0.3f && seen[index].V > 0.35f)];
    }

    // A body is whole when its surface is one piece of data the engine can show and bend: enough triangles, corners that are somewhere, bones that exist, and no way to look into it.
    private void Whole(CharacterModel model, string name)
    {
        ArrayMesh mesh = model.Mesh();
        mesh.GetSurfaceCount().ShouldBe(1, name);
        Godot.Collections.Array arrays = mesh.SurfaceGetArrays(0);
        Vector3[] corners = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        int[] order = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
        int[] bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
        float[] weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
        int tails = model.Chains.Sum(chain => chain.Joints.Count - 1);
        model.Triangles.ShouldBeInRange(30000, 65000, name);
        (order.Length / 3).ShouldBe(model.Triangles, name);
        normals.Length.ShouldBe(corners.Length, name);
        bones.Length.ShouldBe(corners.Length * 4, name);
        weights.Length.ShouldBe(corners.Length * 4, name);
        order.ShouldAllBe(index => index >= 0 && index < corners.Length, name);
        HashSet<int> followed = [];

        for (int corner = 0; corner < corners.Length; corner++)
        {
            float sum = 0;

            for (int slot = 0; slot < 4; slot++)
            {
                float weight = weights[(corner * 4) + slot];
                sum += weight;

                if (weight > 0)
                {
                    followed.Add(bones[(corner * 4) + slot]);
                }
            }

            if (!corners[corner].IsFinite() || !normals[corner].IsFinite() || MathF.Abs(normals[corner].Length() - 1) > 0.02f || MathF.Abs(sum - 1) > 0.002f || weights[corner * 4] < 0.249f)
            {
                throw new ShouldAssertException($"{name}: corner {corner} at {corners[corner]} faces {normals[corner]} and follows bones by {sum}.");
            }
        }

        followed.Min().ShouldBeGreaterThanOrEqualTo(0, name);
        followed.Max().ShouldBeLessThan(BodyRig.Count + tails, name);

        foreach (BodyBone bone in new[] { BodyBone.Hips, BodyBone.Chest, BodyBone.Head, BodyBone.LeftHand, BodyBone.RightHand, BodyBone.LeftLowerArm, BodyBone.RightLowerLeg, BodyBone.LeftFoot, BodyBone.RightFoot })
        {
            followed.ShouldContain((int)bone, name);
        }

        for (int tail = 0; tail < tails; tail++)
        {
            followed.ShouldContain(BodyRig.Count + tail, $"{name}: tail bone {tail}");
        }

        // It stands on the ground with its arms out to both sides, as the skeleton does at rest.
        Aabb box = mesh.GetAabb();
        box.Position.Y.ShouldBeInRange(-0.01f, 0.01f, name);
        box.End.Y.ShouldBeInRange(1.75f, 2.25f, name);
        box.End.X.ShouldBeInRange(0.7f, 0.95f, name);
        box.Position.X.ShouldBeInRange(-0.95f, -0.65f, name);
        box.Position.Z.ShouldBeInRange(-0.65f, -0.1f, name);
        box.End.Z.ShouldBeInRange(0.1f, 0.5f, name);

        // Nobody can look into it, and every corner lies on the part of the picture that was painted for it: what nobody painted is black and clear.
        (Vector3 side, float share) = probe.Holes(mesh);
        share.ShouldBeLessThan(0.002f, $"{name} from {side}");
        paints.Seen(mesh, model.Picture).Count(color => color == Colors.Transparent).ShouldBeLessThan(corners.Length / 200, name);

        model.Joints.Count.ShouldBe(BodyRig.Count, name);
        model.Joints.ShouldAllBe(joint => joint.IsFinite(), name);

        foreach (SpringChain chain in model.Chains)
        {
            Enum.IsDefined(chain.Root).ShouldBeTrue(name);
            chain.Joints.Count.ShouldBeInRange(2, 8, name);
            chain.Joints.ShouldAllBe(joint => joint.IsFinite() && box.Grow(0.05f).HasPoint(joint), name);
            Enumerable.Range(1, chain.Joints.Count - 1).ShouldAllBe(joint => chain.Joints[joint].DistanceTo(chain.Joints[joint - 1]) > 0.01f, name);
            chain.Stiffness.ShouldBeInRange(0.05f, 3, name);
            chain.Drag.ShouldBeInRange(0.01f, 0.95f, name);
            chain.Weight.ShouldBeInRange(0, 3, name);
        }

        model.Picture.GetWidth().ShouldBe(1024, name);
        model.Face.GetWidth().ShouldBe(512, name);
        model.Blink.GetWidth().ShouldBe(512, name);
        model.Blink.ShouldNotBeSameAs(model.Face, name);
    }

    private int Changed(CharacterModel one, CharacterModel other)
        => Changed((one.Mesh(), one.Picture), (other.Mesh(), other.Picture));

    // How many corners of two bodies differ in where they are or in what they see of their picture, or all of them when the bodies are not made alike.
    private int Changed((ArrayMesh Mesh, Texture2D Picture) one, (ArrayMesh Mesh, Texture2D Picture) other)
    {
        Vector3[] places = one.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        Vector3[] others = other.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();

        if (places.Length != others.Length)
        {
            return Math.Max(places.Length, others.Length);
        }

        Color[] colors = paints.Seen(one.Mesh, one.Picture);
        Color[] otherColors = paints.Seen(other.Mesh, other.Picture);
        return Enumerable.Range(0, places.Length).Count(corner => places[corner] != others[corner] || colors[corner] != otherColors[corner]);
    }
}
