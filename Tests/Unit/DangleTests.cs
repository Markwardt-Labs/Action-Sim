namespace Markwardt.LingeringSky;

/// <summary>How hair and cloth swing on a body: a skirt lies on the legs beneath it, what is sewn together stays together, and all of it hangs still again after whatever the body went through.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class DangleTests(Node testScene) : TestClass(testScene)
{
    private readonly ClipLibrary clips = new();
    private readonly Wardrobe wardrobe = new();
    private readonly ModelKit kit = new();
    private readonly float frame = SimTime.Delta;
    private float stands;

    private CharacterForge Forge => new(clips, wardrobe);

    /// <summary>Wherever the legs go at a run, the cloth of every long skirt stays outside of them, between its seams as well.</summary>
    [Test]
    public void ASkirtLiesOnTheLegs()
    {
        foreach (string outfit in new[] { "Pinafore", "Breeze", "Dancer", "Rambler", "Apron", "Vanguard" })
        {
            (CharacterModel model, Transform3D[] rests) = Dressed(outfit, "Long");
            Dangle dangle = new(model.Chains, rests);
            Puppet puppet = new(clips.Rig, kit);
            TestScene.AddChild(puppet);
            puppet.Wear(model.Mesh(), new StandardMaterial3D(), [], model.Joints);
            HeroAnimator animator = new(clips, new MoveArtBook(), TestWorld.Content);
            animator.Measure(puppet);
            BodyPose pose = new();
            float deepest = 0;

            for (int step = 0; step < 240; step++)
            {
                puppet.Position = new Vector3(0, 0, step * frame * Tuning.RunSpeed);
                animator.Update(new PlayerState(), step, Tuning.RunSpeed, 0, frame);
                puppet.Apply(animator.Pose);
                puppet.Swing(animator.Turn, animator.Lift);
                Transform3D[] bones = [.. Enumerable.Range(0, BodyRig.Count).Select(bone => puppet.Bone((BodyBone)bone).GlobalTransform)];
                dangle.Swing(bones, Vector3.Zero, 0, frame);
                deepest = MathF.Max(deepest, step < 60 ? 0 : Deepest(dangle, rests, bones));
            }

            puppet.QueueFree();
            deepest.ShouldBeLessThan(0.03f, outfit);
        }
    }

    /// <summary>However the body is thrown about, a skirt is never turned up, its strips stay side by side, no bone of it is stretched, and once the body stands still it hangs as it did.</summary>
    [Test]
    public void ASkirtSettlesAfterEveryJump()
    {
        (CharacterModel model, Transform3D[] rests) = Dressed("Dancer", "Long");
        Dangle dangle = new(model.Chains, rests);
        BodyPose pose = Standing();
        Swing(0);
        Vector3[] still = [.. dangle.Places];

        for (int step = 0; step < 90; step++)
        {
            Swing(MathF.Abs(MathF.Sin(step * 0.11f)) * 2.5f);
            int number = 0;

            foreach (SpringChain chain in model.Chains)
            {
                Vector3 before = Vector3.Zero;

                for (int joint = 1; joint < chain.Joints.Count; joint++, number++)
                {
                    Vector3 place = dangle.Places[number];
                    place.IsFinite().ShouldBeTrue();
                    dangle.Turns[number].IsNormalized().ShouldBeTrue();

                    if (joint > 1)
                    {
                        place.DistanceTo(before).ShouldBe(chain.Joints[joint].DistanceTo(chain.Joints[joint - 1]), 0.001f);
                    }

                    before = place;
                }

                if (chain.Root == BodyBone.Hips && chain.Lifts.Count > 0)
                {
                    float hangs = (chain.Joints[^1] - chain.Joints[0]).Normalized().AngleTo((before - (Root(chain) + new Vector3(0, stands, 0))).Normalized());
                    hangs.ShouldBeLessThan(1.1f, $"step {step}");
                }
            }
        }

        for (int step = 0; step < 240; step++)
        {
            Swing(0);
        }

        for (int joint = 0; joint < still.Length; joint++)
        {
            dangle.Places[joint].DistanceTo(still[joint]).ShouldBeLessThan(0.01f);
        }

        Vector3 Root(SpringChain chain)
            => chain.Joints[0];

        void Swing(float height)
        {
            stands = height;
            dangle.Swing(Posed(pose, rests, new Vector3(0, height, 0)), Vector3.Zero, 0, frame);
        }
    }

    /// <summary>Hair and cloth swing alike however many pictures are drawn in a second, about as far when seen from far away, where it is done in a single step, and the same way every time.</summary>
    [Test]
    public void EveryFrameRateSwingsAlike()
    {
        (CharacterModel model, Transform3D[] rests) = Dressed("Pinafore", "Long");
        Vector3[] usual = Run(1);
        Run(1).ShouldBe(usual);
        Vector3[] slow = Run(0.5f);
        Vector3[] fast = Run(2);

        for (int joint = 0; joint < usual.Length; joint++)
        {
            usual[joint].DistanceTo(slow[joint]).ShouldBeLessThan(0.08f);
            usual[joint].DistanceTo(fast[joint]).ShouldBeLessThan(0.08f);
        }

        Vector3[] far = Run(0.25f, 1);

        for (int joint = 0; joint < usual.Length; joint++)
        {
            usual[joint].DistanceTo(far[joint]).ShouldBeLessThan(0.2f);
        }

        // A second at a run, with so many pictures to a tick.
        Vector3[] Run(float pictures, int most = 4)
        {
            Dangle dangle = new(model.Chains, rests);
            BodyPose pose = Standing();

            for (int step = 0; step <= 60 * pictures; step++)
            {
                dangle.Swing(Posed(pose, rests, new Vector3(0, 0, step * Tuning.RunSpeed * frame / pictures)), Vector3.Zero, 0, frame / pictures, most);
            }

            return dangle.Places.ToArray();
        }
    }

    /// <summary>Every way to wear the hair has something that moves: long hair swings far out behind a runner and never gets into the back, while the points of short hair only give a little.</summary>
    [Test]
    public void EveryHairMoves()
    {
        foreach (HairStyle style in wardrobe.Hairs.Where(style => style.Name != "Mask"))
        {
            (CharacterModel model, Transform3D[] rests) = Dressed("Neighbor", style.Name);
            Dangle dangle = new(model.Chains, rests);
            BodyPose pose = Standing();
            dangle.Swing(Posed(pose, rests, Vector3.Zero), Vector3.Zero, 0, frame);
            Vector3[] still = [.. dangle.Places];
            float widest = 0;

            for (int step = 1; step <= 20; step++)
            {
                Vector3 way = new(0, 0, step * Tuning.RunSpeed * frame);
                dangle.Swing(Posed(pose, rests, way), Vector3.Zero, 0, frame);
                int number = 0;

                foreach (SpringChain chain in model.Chains)
                {
                    for (int joint = 1; joint < chain.Joints.Count; joint++, number++)
                    {
                        widest = chain.Root == BodyBone.Head ? MathF.Max(widest, dangle.Places[number].DistanceTo(still[number] + way)) : widest;
                    }
                }
            }

            widest.ShouldBeGreaterThan(style.Name is "Long" or "Ponytail" or "Pigtails" or "Braid" or "Circlet" or "Bow" ? 0.12f : 0.004f, style.Name);
        }
    }

    // How far a leg comes out of the cloth around it at most: seen from every place of the cloth, halfway between its joints as well, on the side the cloth is on.
    private float Deepest(Dangle dangle, Transform3D[] rests, Transform3D[] bones)
    {
        float deepest = 0;
        int first = 0;
        List<(SpringChain Chain, int First)> strands = [];

        foreach (SpringChain chain in dangle.Chains)
        {
            strands.Add((chain, first));
            first += chain.Joints.Count - 1;
        }

        foreach ((SpringChain chain, int at) in strands.Where(strand => strand.Chain.Root == BodyBone.Hips && strand.Chain.Beside >= 0))
        {
            (SpringChain beside, int other) = strands[chain.Beside];

            for (int joint = 1; joint + 1 < Math.Min(chain.Joints.Count, beside.Joints.Count); joint++)
            {
                foreach ((float across, float along) in new[] { (0, 0), (0.5f, 0), (0, 0.5f), (0.5f, 0.5f) })
                {
                    Vector3 place = Between(dangle.Places[at + joint - 1], dangle.Places[other + joint - 1], dangle.Places[at + joint], dangle.Places[other + joint], across, along);
                    Vector3 rest = Between(chain.Joints[joint], beside.Joints[joint], chain.Joints[joint + 1], beside.Joints[joint + 1], across, along);
                    Vector3 outward = chain.Outward.Lerp(beside.Outward, across).Normalized();

                    foreach (Bulk bulk in chain.Minds.Where(bulk => bulk.Bone is BodyBone.LeftUpperLeg or BodyBone.RightUpperLeg))
                    {
                        float now = Off(place, bones[(int)bulk.Bone] * (rests[(int)bulk.Bone].AffineInverse() * bulk.From), bones[(int)bulk.Bone] * (rests[(int)bulk.Bone].AffineInverse() * bulk.To), (bones[(int)bulk.Bone].Basis * rests[(int)bulk.Bone].Basis.Inverse()) * outward, bulk);
                        float before = Off(rest, bulk.From, bulk.To, outward, bulk);
                        deepest = MathF.Max(deepest, now - MathF.Max(before, 0));
                    }
                }
            }
        }

        return deepest;

        Vector3 Between(Vector3 one, Vector3 two, Vector3 three, Vector3 four, float across, float along)
            => one.Lerp(two, across).Lerp(three.Lerp(four, across), along);

        // How far inside of a limb a place is that belongs on one side of it.
        float Off(Vector3 place, Vector3 from, Vector3 to, Vector3 outward, Bulk bulk)
        {
            Vector3 axis = to - from;
            float share = (place - from).Dot(axis) / axis.LengthSquared();

            if (share is < 0 or > 1)
            {
                return 0;
            }

            Vector3 off = place - from - (axis * share);
            Vector3 way = axis.Normalized();
            Vector3 side = (outward - (way * outward.Dot(way))).Normalized();
            float height = off.Dot(side);
            float beside = (off - (side * height)).Length();
            float thick = Mathf.Lerp(bulk.Start, bulk.End, share);
            return beside >= thick ? 0 : MathF.Sqrt((thick * thick) - (beside * beside)) - height;
        }
    }

    private (CharacterModel Model, Transform3D[] Rests) Dressed(string outfit, string hair)
    {
        Appearance look = wardrobe.Pick(wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Body, 1), LookPart.Outfit, wardrobe.Outfits.ToList().FindIndex(style => style.Name == outfit)), LookPart.Hair, wardrobe.Hairs.ToList().FindIndex(style => style.Name == hair));
        CharacterModel model = Forge.Forge(look);
        return (model, [.. model.Joints.Select((joint, bone) => new Transform3D(clips.Rig.GlobalRests[bone].Basis, joint))]);
    }

    private BodyPose Standing()
    {
        BodyPose pose = new() { Hips = clips.Rig.Rests[0].Origin };

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            pose.Rotations[bone] = clips.Rig.Rests[bone].Basis.GetRotationQuaternion();
        }

        return pose;
    }

    // Where the bones are in a pose.
    private Transform3D[] Posed(BodyPose pose, Transform3D[] rests, Vector3 stands)
    {
        Transform3D[] bones = new Transform3D[BodyRig.Count];

        for (int bone = 0; bone < bones.Length; bone++)
        {
            int parent = clips.Rig.Parents[bone];
            bones[bone] = parent < 0 ? new Transform3D(new Basis(pose.Rotations[bone]), stands + pose.Hips + rests[0].Origin - clips.Rig.GlobalRests[0].Origin) : bones[parent] * new Transform3D(new Basis(pose.Rotations[bone]), rests[parent].AffineInverse() * rests[bone].Origin);
        }

        return bones;
    }
}
