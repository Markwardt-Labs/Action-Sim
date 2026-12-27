namespace Markwardt.ActionSim;

/// <summary>
/// What a match is seen with, all of which is built in code rather than loaded: every shape, body and effect can be made, and shown
/// in every state the simulation can put it in, without the engine complaining.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ViewTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ModelKit kit = new();
    private readonly ClipLibrary clips = new();
    private readonly FoeArtBook foes = new();
    private readonly Wardrobe wardrobe = new();
    private readonly Appearance look = Appearance.Plain;
    private readonly MeshProbe probe = new();
    private readonly PaintProbe paints = new();
    private readonly ErrorWatch watch = new();
    private readonly float frame = SimTime.Delta;
    private CharacterForge? forge;
    private WorldViews? views;
    private Node3D? stage;

    private CharacterForge Forge => forge ??= new CharacterForge(clips, wardrobe);

    private WorldViews Views => views ??= new WorldViews(content, kit, clips, new MoveArtBook(), foes, new HeroLook(Forge, kit), wardrobe, new FolkBook(wardrobe), new PropMaker(kit, new UiKit()), new SetPieceMaker(kit, new UiKit()), new Graphics(new FakeSettings()));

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

    /// <summary>The shapes made by hand are the size they were asked for, wound the way the engine's own are and closed toward the outside, so that none of them can be looked into.</summary>
    [Test]
    public void ShapesFaceOutward()
    {
        float usual = probe.Winding(new BoxMesh());
        MathF.Abs(usual - 0.5f).ShouldBe(0.5f, 0.001f);
        probe.Outward(new BoxMesh()).ShouldBe(1, 0.001f);
        (string Name, Mesh Mesh)[] shapes =
        [
            ("lathe", kit.Lathe(new Vector2(0.3f, 0), new Vector2(0.5f, 0.4f), new Vector2(0, 1))),
            ("lathe with open ends", kit.Lathe(new Vector2(0.3f, 0), new Vector2(0.5f, 0.4f), new Vector2(0.2f, 1))),
            ("boulder", kit.Boulder(0.1f, new Vector2(0.3f, 0), new Vector2(0.5f, 0.4f), new Vector2(0.2f, 1))),
            ("blade", kit.Blade(1, 0.2f, 0.05f)),
            ("tube", kit.Tube(1, 2))
        ];
        probe.Gaps(new BoxMesh()).ShouldBe(0);
        probe.Gaps(new PlaneMesh()).ShouldBe(4);

        foreach ((string name, Mesh mesh) in shapes)
        {
            mesh.GetSurfaceCount().ShouldBe(1, name);
            probe.Winding(mesh).ShouldBe(usual, 0.001f, name);
            probe.Outward(mesh).ShouldBe(1, 0.001f, name);
            (probe.Gaps(mesh) > 0).ShouldBe(name == "tube", name);
            (Vector3 side, float share) = probe.Holes(mesh);
            share.ShouldBeInRange(name == "tube" ? 0.1f : 0, name == "tube" ? 1 : 0.0005f, $"{name} from {side}");
        }

        // A ring does not face away from its middle all over, but it is closed.
        Mesh ring = kit.Ring(new Vector2(0.8f, 0), new Vector2(1, 0.1f), new Vector2(0.8f, 0.3f));
        probe.Winding(ring).ShouldBe(usual, 0.001f);
        probe.Gaps(ring).ShouldBe(0);

        Aabb blade = kit.Blade(1, 0.2f, 0.05f).GetAabb();
        blade.Position.DistanceTo(new Vector3(-0.1f, 0, -0.025f)).ShouldBeLessThan(0.001f);
        blade.End.DistanceTo(new Vector3(0.1f, 1, 0.025f)).ShouldBeLessThan(0.001f);
        Aabb tube = kit.Tube(1, 2).GetAabb();
        tube.Position.Y.ShouldBe(0, 0.001f);
        tube.End.Y.ShouldBe(2, 0.001f);
        tube.Size.X.ShouldBe(2, 0.001f);
        kit.Ball.GetAabb().Size.DistanceTo(Vector3.One * 2).ShouldBeLessThan(0.05f);

        kit.Blade(1, 0.2f, 0.05f).ShouldBeSameAs(shapes[3].Mesh);
        kit.Blade(1, 0.2f, 0.06f).ShouldNotBeSameAs(shapes[3].Mesh);
        kit.Boulder(0, new Vector2(0.3f, 0), new Vector2(0.5f, 0.4f), new Vector2(0, 1)).ShouldBeSameAs(shapes[0].Mesh);

        // A boulder strays from the outline it is turned from, a lathe does not.
        Bulge(shapes[1].Mesh).ShouldBe(0, 0.001f);
        Bulge(shapes[2].Mesh).ShouldBeInRange(0.02f, 0.2f);
        kit.Ball.ShouldBeSameAs(kit.Ball);
        kit.Disc.ShouldNotBeSameAs(kit.Card);
        watch.Found.ShouldBeEmpty();

        // How unevenly far from the axis the corners at the widest height of a shape are, as a share of the radius there.
        float Bulge(Mesh mesh)
        {
            Vector3[] corners = mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            float height = corners.MaxBy(corner => new Vector2(corner.X, corner.Z).Length()).Y;
            float[] reaches = [.. corners.Where(corner => MathF.Abs(corner.Y - height) < 0.0001f).Select(corner => new Vector2(corner.X, corner.Z).Length()).Where(reach => reach > 0.01f)];
            return (reaches.Max() - reaches.Min()) / reaches.Average();
        }
    }

    /// <summary>Materials are shared by everything of the same color, and every shader of the game is there to be used.</summary>
    [Test]
    public void MaterialsAreShared()
    {
        ShaderMaterial red = kit.Coat(Colors.Red).ShouldBeOfType<ShaderMaterial>();
        kit.Coat(Colors.Red).ShouldBeSameAs(red);
        kit.Coat(Colors.Red, 0.5f).ShouldNotBeSameAs(red);
        kit.Coat(Colors.Red, 0, 1).ShouldNotBeSameAs(red);
        kit.Coat(Colors.Red, 0, 0, 0.1f).ShouldNotBeSameAs(red);
        kit.Coat(Colors.Red, 0, 0, 0.5f, new Vector2(8, 0.5f)).ShouldNotBeSameAs(red);
        kit.Coat(Colors.Blue).ShouldNotBeSameAs(red);
        red.Shader.ShouldBeSameAs(kit.Shader("Coat"));
        red.GetShaderParameter("albedo").AsColor().ShouldBe(Colors.Red);
        red.GetShaderParameter("noise").AsGodotObject().ShouldBeSameAs(kit.Noise);
        red.NextPass.ShouldBeNull();

        string[] shaders = [.. DirAccess.GetFilesAt("res://Shaders").Where(file => file.EndsWith(".gdshader", StringComparison.Ordinal)).Select(file => file[..^9])];
        shaders.Length.ShouldBeGreaterThanOrEqualTo(9);

        foreach (string shader in shaders)
        {
            kit.Shader(shader).ShouldNotBeNull(shader);
            kit.Shader(shader).Code.Length.ShouldBeGreaterThan(100, shader);
            kit.Shader(shader).ShouldBeSameAs(kit.Shader(shader));
        }

        kit.Effect("Aura").ShouldBeSameAs(kit.Effect("Aura"));
        kit.Effect("Aura").ShouldNotBeSameAs(kit.Effect("Ring"));
        kit.Effect("Aura").GetShaderParameter("noise").AsGodotObject().ShouldBeSameAs(kit.Noise);
        kit.Effect("Beam").GetShaderParameter("noise").AsGodotObject().ShouldBeSameAs(kit.Noise);
        kit.Effect("Ring").GetShaderParameter("noise").VariantType.ShouldBe(Variant.Type.Nil);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A sculpted model is built once for everyone who asks for its name, and shows its own picture. A material that shows a picture has a face and the color of a form on it only when it is given them.</summary>
    [Test]
    public void ModelsAreShared()
    {
        PaintedModel pebble = kit.Painted("Pebble", sculpt => sculpt.Ball(new Paint(Colors.Gray), Bind.To(0), Vector3.Zero, Vector3.One * 0.2f), 64);
        kit.Painted("Pebble", _ => throw new InvalidOperationException("It was built twice.")).ShouldBeSameAs(pebble);
        kit.Painted("Stone", sculpt => sculpt.Ball(new Paint(Colors.Gray), Bind.To(0), Vector3.Zero, Vector3.One)).ShouldNotBeSameAs(pebble);
        pebble.Part().GetAabb().Size.DistanceTo(Vector3.One * 0.4f).ShouldBeLessThan(0.03f);
        pebble.Picture.GetWidth().ShouldBe(64);
        ShaderMaterial own = pebble.Material.ShouldBeOfType<ShaderMaterial>();
        own.Shader.ShouldBeSameAs(kit.Shader("Character"));
        own.GetShaderParameter("picture").AsGodotObject().ShouldBeSameAs(pebble.Picture);
        own.GetShaderParameter("flare").AsColor().ShouldBe(Colors.Transparent);
        own.GetShaderParameter("paint").VariantType.ShouldBe(Variant.Type.Nil);

        ShaderMaterial dressed = kit.Skin(pebble.Picture, Colors.Red, kit.Noise);
        dressed.ShouldNotBeSameAs(own);
        dressed.GetShaderParameter("flare").AsColor().ShouldBe(Colors.Red);
        dressed.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(kit.Noise);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The monsters and the weapons are all built beside the game when they are asked for ahead of time, and wherever the surface of one looks at its picture, something is painted.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task EverythingIsPainted()
    {
        ModelKit own = new();
        HeroLook hero = new(Forge, own);
        WorldViews all = new(content, own, clips, new MoveArtBook(), foes, hero, wardrobe, new FolkBook(wardrobe), new PropMaker(own, new UiKit()), new SetPieceMaker(own, new UiKit()), new Graphics(new FakeSettings()));
        all.Prepare();
        hero.Prepare(look);
        PaintedModel[] models = [.. new[] { "Mote", "Wisp", "Bulwark", "Darter", "Brood", "Longjaw", "Toller", "Magpie", "Sack", "Dummy", "Lancer", "Lance", "Regent", "Crown", "Greatsword", "Sword" }.Select(name => own.Painted(name, _ => throw new InvalidOperationException($"Nobody asked for {name} ahead of time.")))];

        for (int wait = 0; wait < 9000 && !(models.All(model => model.IsReady) && hero.Prepare(look)); wait++)
        {
            await Task.Delay(10);
        }

        models.ShouldAllBe(model => model.IsReady);
        hero.Prepare(look).ShouldBeTrue();
        Puppet puppet = new(clips.Rig, own);
        Stage.AddChild(puppet);
        hero.Dress(puppet, look, FormId.Ember);
        List<(string Name, Node Body)> bodies = [("hero", puppet)];

        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = all.Enemy(enemy.Kind);
            Stage.AddChild(view);
            bodies.Add((enemy.Name, view));
        }

        HashSet<GodotObject> shown = [];

        foreach ((string name, Node body) in bodies)
        {
            foreach (MeshInstance3D part in Parts(body).Where(part => part.Mesh.GetSurfaceCount() > 0))
            {
                ShaderMaterial material = part.MaterialOverride.ShouldBeOfType<ShaderMaterial>(name);
                Texture2D picture = material.GetShaderParameter("picture").AsGodotObject().ShouldBeAssignableTo<Texture2D>(name).ShouldNotBeNull(name);
                Color[] seen = paints.Seen(part.Mesh, picture);
                seen.Count(color => color == Colors.Transparent).ShouldBeLessThanOrEqualTo(seen.Length / 200, $"{name}: a part of {part.Mesh.GetAabb().Size}");
                shown.Add(picture);
            }
        }

        models.ShouldAllBe(model => shown.Contains(model.Picture));
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every outfit in every form is a whole body in the colors of its player, and only the form that fights without a blade puts it away.</summary>
    [Test]
    public void EveryOutfitAndFormIsWorn()
    {
        for (int outfit = 0; outfit < wardrobe.Outfits.Count; outfit++)
        {
            List<Color> edges = [];
            Appearance worn = wardrobe.Pick(wardrobe.Starter, LookPart.Outfit, outfit);

            foreach (FormDefinition form in content.Forms.All)
            {
                string name = $"{wardrobe.Outfits[outfit].Name} as {form.Name}";
                PlayerView view = Views.Player(true);
                Stage.AddChild(view);
                Vector3 place = new(outfit * 3, 0, (int)form.Id * 3);
                view.Show(new PlayerState { Form = form.Id }, place, 0.4f, 0, worn, "Ada", frame);
                view.Position.ShouldBe(place, name);
                view.Rotation.Y.ShouldBe(0.4f, 0.0001f, name);
                view.Chest.DistanceTo(place + new Vector3(0, 0.95f, 0)).ShouldBeLessThan(0.0001f, name);
                view.Tint.ShouldBe(wardrobe.Tint(worn), name);
                edges.Add(view.Edge);
                MeshInstance3D[] parts = Parts(view);
                parts.ShouldAllBe(part => part.Mesh != null && part.MaterialOverride != null, name);
                parts.Length.ShouldBe(form.Id == FormId.Ember ? 3 : 2, name);
                parts.Select(part => ((ShaderMaterial)part.MaterialOverride).GetShaderParameter("flare").AsColor()).ShouldAllBe(flare => flare == (form.Id == FormId.Base ? Colors.Transparent : view.Edge), name);
                (view.BladeTip.DistanceTo(Bone(view, BodyBone.RightHand).GlobalPosition) > 0.5f).ShouldBe(form.Id != FormId.Tide, name);
                view.CastHand.DistanceTo(Bone(view, BodyBone.LeftHand).GlobalPosition).ShouldBeLessThan(0.0001f, name);
                Bone(view, BodyBone.Head).GlobalPosition.Y.ShouldBeInRange(Tuning.PlayerHeight * 0.65f, Tuning.PlayerHeight * 1.05f, name);
                ShouldBeSound(Joints(view), name);
            }

            edges.Distinct().Count().ShouldBe(content.Forms.All.Count, wardrobe.Outfits[outfit].Name);
        }

        // A form that ends takes its look with it and leaves nothing of it on the body.
        PlayerView changing = Views.Player(true);
        Stage.AddChild(changing);
        changing.Show(new PlayerState(), Vector3.Zero, 0, 0, look, "", frame);
        int plain = Parts(changing).Length;
        Color edge = changing.Edge;
        changing.Show(new PlayerState { Form = FormId.Ember }, Vector3.Zero, 0, 1, look, "", frame);
        changing.Edge.ShouldNotBe(edge);
        changing.Show(new PlayerState(), Vector3.Zero, 0, 2, look, "", frame);
        Parts(changing).Length.ShouldBe(plain);
        changing.Edge.ShouldBe(edge);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A hero is one surface that bends with the bones of a skeleton of its own, with the picture of its face on it. Its joints are
    /// where its body has them rather than where the skeleton does, a woman stands a little smaller than a man, and a puppet that
    /// is stripped has nothing left of the body.
    /// </summary>
    [Test]
    public void AHeroIsOneSurfaceOnItsBones()
    {
        Appearance woman = wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Body, 1), LookPart.Hair, 4);
        CharacterModel model = Forge.Forge(woman);
        model.Chains.ShouldNotBeEmpty();
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, woman, "", frame);
        Puppet puppet = Below(view).OfType<Puppet>().Single();
        Skeleton3D bones = Below(view).OfType<Skeleton3D>().Single();
        bones.GetBoneCount().ShouldBe(BodyRig.Count + model.Chains.Sum(chain => chain.Joints.Count - 1));
        MeshInstance3D surface = bones.GetChildren().OfType<MeshInstance3D>().Single();
        surface.Mesh.ShouldBeSameAs(model.Mesh());
        surface.Skin.GetBindCount().ShouldBe(bones.GetBoneCount());
        ShaderMaterial material = surface.MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        material.Shader.ShouldBeSameAs(kit.Shader("Character"));
        material.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(model.Face);
        material.NextPass.ShouldBeNull();

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            string name = ((BodyBone)bone).ToString();
            puppet.Joint((BodyBone)bone).ShouldBe(model.Joints[bone], name);
            bones.GetBoneName(bone).ShouldBe(name);
            bones.GetBoneParent(bone).ShouldBe(clips.Rig.Parents[bone], name);
            bones.GetBoneGlobalRest(bone).Origin.DistanceTo(model.Joints[bone]).ShouldBeLessThan(0.0001f, name);
            bones.GetBoneGlobalRest(bone).Basis.IsEqualApprox(clips.Rig.GlobalRests[bone].Basis).ShouldBeTrue(name);
        }

        puppet.Joint(BodyBone.LeftUpperArm).X.ShouldBeLessThan(clips.Rig.Joint(BodyBone.LeftUpperArm).X);
        puppet.Joint(BodyBone.LeftUpperArm).Y.ShouldBeLessThan(clips.Rig.Joint(BodyBone.LeftUpperArm).Y);

        // It stands on thick soles, which raise its hips above those of the skeleton.
        (puppet.Joint(BodyBone.Hips).Y - clips.Rig.Joint(BodyBone.Hips).Y).ShouldBeInRange(0.02f, 0.06f);

        // Every tail hangs on the bone it was built for, each of its bones on the one before.
        int tail = BodyRig.Count;

        foreach (SpringChain chain in model.Chains)
        {
            for (int joint = 0; joint + 1 < chain.Joints.Count; joint++)
            {
                bones.GetBoneParent(tail).ShouldBe(joint == 0 ? (int)chain.Root : tail - 1);
                bones.GetBoneGlobalRest(tail).Origin.DistanceTo(chain.Joints[joint]).ShouldBeLessThan(0.0001f);
                tail++;
            }
        }

        PlayerView other = Views.Player(true);
        Stage.AddChild(other);
        other.Show(new PlayerState(), new Vector3(3, 0, 0), 0, 0, wardrobe.Starter, "", frame);
        Puppet man = Below(other).OfType<Puppet>().Single();
        puppet.Scale.X.ShouldBeLessThan(man.Scale.X);
        man.Scale.X.ShouldBeInRange(0.8f, 0.95f);
        man.Joint(BodyBone.LeftUpperArm).X.ShouldBeGreaterThan(puppet.Joint(BodyBone.LeftUpperArm).X);

        puppet.Strip();
        Below(view).OfType<Skeleton3D>().ShouldBeEmpty();
        Below(puppet).OfType<MeshInstance3D>().ShouldBeEmpty();
        puppet.Joint(BodyBone.LeftUpperArm).ShouldBe(clips.Rig.Joint(BodyBone.LeftUpperArm));
        puppet.Bone(BodyBone.LeftUpperArm).Position.DistanceTo(clips.Rig.Rests[(int)BodyBone.LeftUpperArm].Origin).ShouldBeLessThan(0.0001f);

        // A surface that brings no joints of its own is worn on those of the skeleton, and a picture is only painted onto a surface.
        Puppet bare = new(clips.Rig, kit);
        Stage.AddChild(bare);
        Below(puppet).Count().ShouldBe(Below(bare).Count(), "something of the look was left behind");
        bare.Paint("paint", model.Blink);
        bare.Wear(model.Mesh(), new ShaderMaterial { Shader = kit.Shader("Character") }, []);
        bare.Joint(BodyBone.LeftUpperArm).ShouldBe(clips.Rig.Joint(BodyBone.LeftUpperArm));
        Skeleton3D plain = Below(bare).OfType<Skeleton3D>().Single();
        plain.GetBoneCount().ShouldBe(BodyRig.Count);
        ShaderMaterial worn = plain.GetChildren().OfType<MeshInstance3D>().Single().MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        worn.GetShaderParameter("paint").VariantType.ShouldBe(Variant.Type.Nil);
        bare.Paint("paint", model.Blink);
        worn.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(model.Blink);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Hair and cloth hang still on a body that stands, trail behind one that moves and come to rest again. They never fly off,
    /// however long a frame takes or far the body is moved, and a body that was put somewhere else has them hang still at once.
    /// </summary>
    [Test]
    public void TailsSwingBehindTheHero()
    {
        Appearance worn = wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Body, 1), LookPart.Hair, 4);
        CharacterModel model = Forge.Forge(worn);
        Puppet puppet = new(clips.Rig, kit);

        // Nothing swings on a body that wears nothing or is not shown.
        puppet.Sway(frame);
        puppet.Wear(model.Mesh(), kit.Coat(Colors.White), model.Chains, model.Joints);
        Skeleton3D bones = Below(puppet).OfType<Skeleton3D>().Single();
        int[] tails = [.. Enumerable.Range(BodyRig.Count, bones.GetBoneCount() - BodyRig.Count)];
        tails.ShouldNotBeEmpty();
        Quaternion[] built = Hang(bones, tails);
        puppet.Position = new Vector3(4, 0, 0);
        puppet.Sway(frame);
        Hang(bones, tails).ShouldBe(built);
        Stage.AddChild(puppet);

        for (int step = 0; step < 240; step++)
        {
            puppet.Sway(frame);
        }

        Quaternion[] still = Hang(bones, tails);
        puppet.Sway(frame);
        Apart(still, Hang(bones, tails)).ShouldBeLessThan(0.01f);
        float widest = 0;

        for (int step = 0; step < 30; step++)
        {
            puppet.Position += new Vector3(0.15f, 0, 0);
            puppet.Sway(frame);
            widest = MathF.Max(widest, Apart(still, Hang(bones, tails)));
            Hang(bones, tails).ShouldAllBe(turn => turn.IsFinite() && turn.IsNormalized());
        }

        widest.ShouldBeGreaterThan(0.15f);

        for (int step = 0; step < 300; step++)
        {
            puppet.Sway(frame);
        }

        Apart(still, Hang(bones, tails)).ShouldBeLessThan(0.03f);

        for (int step = 0; step < 20; step++)
        {
            puppet.Position += new Vector3(-30, 12, 7);
            puppet.Sway(1.5f);
            Hang(bones, tails).ShouldAllBe(turn => turn.IsFinite() && turn.IsNormalized());
        }

        puppet.Position = new Vector3(500, 0, 0);
        puppet.Settle();
        puppet.Sway(frame);
        Apart(still, Hang(bones, tails)).ShouldBeLessThan(0.3f);

        // A body that is posed and leans takes its tails along.
        puppet.Apply(new BodyPose());
        puppet.Swing(new Quaternion(Vector3.Right, 0.6f));

        for (int step = 0; step < 300; step++)
        {
            puppet.Sway(frame);
        }

        Hang(bones, tails).ShouldAllBe(turn => turn.IsFinite() && turn.IsNormalized());
        Apart(still, Hang(bones, tails)).ShouldBeLessThan(0.35f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero blinks every few seconds for a moment, and keeps its eyes shut while it is struck down or has fallen.</summary>
    [Test]
    public void TheHeroBlinks()
    {
        CharacterModel model = Forge.Forge(look);
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, look, "", frame);
        ShaderMaterial material = Below(view).OfType<Skeleton3D>().Single().GetChildren().OfType<MeshInstance3D>().Single().MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        material.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(model.Face);
        List<int> blinks = [];
        int shut = 0;
        int tick = 1;

        for (; tick < 15 * SimTime.TicksPerSecond; tick++)
        {
            bool wasShut = shut > 0 && blinks[^1] == tick - 1;
            view.Show(new PlayerState(), Vector3.Zero, 0, tick, look, "", frame);
            GodotObject shown = material.GetShaderParameter("paint").AsGodotObject();
            (ReferenceEquals(shown, model.Face) || ReferenceEquals(shown, model.Blink)).ShouldBeTrue();

            if (ReferenceEquals(shown, model.Blink))
            {
                shut++;

                if (wasShut)
                {
                    blinks[^1] = tick;
                }
                else
                {
                    blinks.Add(tick);
                }
            }
        }

        blinks.Count.ShouldBeInRange(3, 6);
        shut.ShouldBeInRange(blinks.Count * 5, blinks.Count * 11);
        blinks[0].ShouldBeGreaterThan(SimTime.TicksPerSecond);

        // Right after a blink the next one is more than a second away, so the eyes are not shut by chance while the rest is looked at.
        tick = Until(view, material, model.Blink, tick);
        tick = Until(view, material, model.Face, tick);

        foreach (PlayerAction action in new[] { PlayerAction.Flinch, PlayerAction.Tumble, PlayerAction.Down, PlayerAction.Fallen })
        {
            view.Show(new PlayerState { Action = action, ActionStart = tick, ActionEnd = tick + 30 }, Vector3.Zero, 0, tick++, look, "", frame);
            material.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(model.Blink, action.ToString());
            view.Show(new PlayerState(), Vector3.Zero, 0, tick++, look, "", frame);
            material.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(model.Face, action.ToString());
        }

        // Another look is another face, with its eyes open.
        view.Show(new PlayerState { Action = PlayerAction.Down, ActionStart = tick, ActionEnd = tick + 30 }, Vector3.Zero, 0, tick++, look, "", frame);
        Appearance other = wardrobe.Pick(look, LookPart.Eyes, 4);
        view.Show(new PlayerState(), Vector3.Zero, 0, tick, other, "", frame);
        ShaderMaterial changed = Below(view).OfType<Skeleton3D>().Single().GetChildren().OfType<MeshInstance3D>().Single().MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        changed.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(Forge.Forge(other).Face);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A hero is dressed as soon as its look was built beside the game. It is not seen before it has its first, and wears the last one
    /// until the next is ready. Of the looks a player leafs through, only the one it began to build and the one the player stopped at are built.
    /// </summary>
    [Test]
    public void AHeroIsDressedOnceItsLookIsReady()
    {
        FakeHeroLook looks = new();
        PlayerView view = new(kit, clips, new MoveArtBook(), content, looks, wardrobe);
        Stage.AddChild(view);
        Label3D label = Below(view).OfType<Label3D>().Single();
        Appearance[] choices = [.. Enumerable.Range(0, 5).Select(dye => wardrobe.Pick(look, LookPart.OutfitFirst, dye))];
        choices.Select(wardrobe.Tint).Distinct().Count().ShouldBe(choices.Length);
        int tick = 0;

        Show(0);
        looks.Ordered.ShouldBe([choices[0]]);
        looks.Worn.ShouldBeEmpty();
        Parts(view).ShouldBeEmpty();
        label.Visible.ShouldBeFalse();

        looks.Ready.Add(choices[0]);
        Show(0);
        looks.Worn.ShouldBe([(choices[0], FormId.Base)]);
        Parts(view).Length.ShouldBe(1);
        label.Visible.ShouldBeTrue();
        view.Tint.ShouldBe(wardrobe.Tint(choices[0]));

        Show(1);
        Show(2);
        Show(3);
        looks.Ready.Add(choices[1]);
        Show(4);
        looks.Ordered.ShouldBe([choices[0], choices[1], choices[4]]);
        looks.Worn.Count.ShouldBe(1);
        Parts(view).Length.ShouldBe(1);
        label.Visible.ShouldBeTrue();
        view.Tint.ShouldBe(wardrobe.Tint(choices[0]));
        looks.Ready.Add(choices[4]);
        Show(4);
        Show(4);
        looks.Worn.Skip(1).ShouldBe([(choices[4], FormId.Base)]);
        view.Tint.ShouldBe(wardrobe.Tint(choices[4]));

        // What is ready is put on at once, and so is a form.
        Show(4, FormId.Ember);
        Show(0, FormId.Ember);
        Show(0);
        looks.Worn.Skip(2).ShouldBe([(choices[4], FormId.Ember), (choices[0], FormId.Ember), (choices[0], FormId.Base)]);
        looks.Ordered.Count.ShouldBe(3);

        // One that must be shown whole does not wait.
        PlayerView prompt = new(kit, clips, new MoveArtBook(), content, looks, wardrobe) { IsPrompt = true };
        Stage.AddChild(prompt);
        prompt.Show(new PlayerState(), Vector3.Zero, 0, 0, choices[2], "Ada", frame);
        looks.Worn[^1].ShouldBe((choices[2], FormId.Base));
        looks.Ordered.ShouldNotContain(choices[2]);
        watch.Found.ShouldBeEmpty();

        void Show(int choice, FormId form = FormId.Base)
            => view.Show(new PlayerState { Form = form }, Vector3.Zero, 0, tick++, choices[choice], "Ada", frame);
    }

    /// <summary>Every move is performed from its first tick to its last with the body in one piece and near where the simulation has it, and a blade that strikes leaves a streak.</summary>
    [Test]
    public void EveryMoveIsPerformed()
    {
        foreach (FormDefinition form in content.Forms.All)
        {
            PlayerView view = Views.Player(true);
            Stage.AddChild(view);
            view.Show(new PlayerState { Form = form.Id }, Vector3.Zero, 0, 0, look, "", frame);
            Node3D[] joints = Joints(view);
            Node3D hips = Bone(view, BodyBone.Hips);
            BladeTrail[] trails = [.. Below(view).OfType<BladeTrail>()];
            trails.Length.ShouldBe(form.Id switch { FormId.Tide => 0, FormId.Ember => 2, _ => 1 }, form.Name);
            int tick = 1;

            foreach (MoveDefinition move in content.Moves.All)
            {
                PlayerState state = new() { Form = form.Id, Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = tick, ActionEnd = tick + move.Duration };
                bool hasCut = false;

                for (int time = 0; time <= move.Duration; time++)
                {
                    string name = $"{form.Name}: {move.Name} at {time}";
                    view.Show(state, new Vector3(0, 0, -time * 0.05f), 0, tick + time, look, "", frame);
                    ShouldBeSound(joints, name);
                    hips.Position.Y.ShouldBeInRange(0.2f, 1.3f, name);
                    new Vector2(hips.Position.X, hips.Position.Z).Length().ShouldBeLessThan(0.5f, name);
                    hasCut |= trails.Any(trail => trail.Mesh.GetSurfaceCount() > 0);
                }

                hasCut.ShouldBe(trails.Length > 0 && move.Hits.Count > 0, $"{form.Name}: {move.Name}");
                tick += move.Duration + 1;
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The hero is shown standing, running, in the air and in everything else it can do, a move or spell nobody knows included.</summary>
    [Test]
    public void TheHeroIsShownInEveryState()
    {
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, look, "", frame);
        Node3D[] joints = Joints(view);
        Node3D hips = Bone(view, BodyBone.Hips);
        int tick = 1;

        foreach (float pace in new[] { 0, 2.5f, 5, 7.2f, 12 })
        {
            Play(view, joints, hips, new PlayerState(), tick, 50, time => new Vector3(0, 0, -pace * time * frame), $"running at {pace}");
            tick += 50;
        }

        PlayerState[] flights =
        [
            new() { Grounded = false, JumpTick = tick },
            new() { Grounded = false, JumpTick = tick + 40, DoubleJumped = true },
            new() { Grounded = false, JumpTick = tick + 40, DoubleJumped = true, Gliding = true },
            new()
        ];

        foreach (PlayerState flight in flights)
        {
            float from = flight.Grounded ? 0 : 2;
            Play(view, joints, hips, flight, tick, 40, time => new Vector3(0, from + (flight.Grounded ? 0 : MathF.Sin(time * 0.08f) * 2), -time * 0.1f), $"in the air {Array.IndexOf(flights, flight)}");
            tick += 40;
        }

        foreach (PlayerAction action in Enum.GetValues<PlayerAction>())
        {
            int[] choices = action switch
            {
                PlayerAction.Cast => [.. content.Spells.All.Select(spell => (int)spell.Id), 0, 99],
                PlayerAction.Move => [0, 9999],
                PlayerAction.Item => [(int)CommandCode.Tonic, (int)CommandCode.Ether],
                PlayerAction.Transform => [(int)FormId.Ember, (int)FormId.Tide],
                _ => [0]
            };

            foreach (int choice in choices)
            {
                // A flinch takes one of two animations by the tick it began on.
                for (int turn = 0; turn < (action == PlayerAction.Flinch ? 2 : 1); turn++)
                {
                    PlayerState state = new() { Action = action, Param = choice, ActionStart = tick, ActionEnd = tick + 45, Grounded = action != PlayerAction.Slide };
                    Play(view, joints, hips, state, tick, 70, _ => Vector3.Zero, $"{action} {choice}");
                    tick += 71;
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero that falls fades, one that returns flickers while nothing can strike it, one that is struck lights up, and its name is shown to others while it stands.</summary>
    [Test]
    public void TheHeroShowsHowItFares()
    {
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        view.Show(new PlayerState(), Vector3.Zero, 0, 0, look, "Ada", frame);
        MeshInstance3D part = Parts(view)[0];
        Label3D label = Below(view).OfType<Label3D>().Single();
        label.Visible.ShouldBeTrue();
        label.Text.ShouldBe("Ada");
        view.Show(new PlayerState(), Vector3.Zero, 0, 1, look, "", frame);
        label.Visible.ShouldBeFalse();

        view.Hurt();
        view.Show(new PlayerState(), Vector3.Zero, 0, 2, look, "Ada", frame);
        Color struck = part.GetInstanceShaderParameter("flash").AsColor();
        struck.R.ShouldBe(1);
        struck.A.ShouldBeInRange(0.5f, 0.65f);

        for (int tick = 3; tick < 20; tick++)
        {
            view.Show(new PlayerState(), Vector3.Zero, 0, tick, look, "Ada", frame);
        }

        part.GetInstanceShaderParameter("flash").AsColor().A.ShouldBe(0);

        PlayerState fallen = new() { Action = PlayerAction.Fallen, ActionStart = 20, Health = 0 };

        for (int tick = 20; tick <= 70; tick++)
        {
            view.Show(fallen, Vector3.Zero, 0, tick, look, "Ada", frame);
        }

        part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0.4f, 0.001f);
        label.Visible.ShouldBeFalse();

        List<float> flicker = [];

        for (int tick = 71; tick < 71 + Tuning.RespawnSafeTicks - 2; tick++)
        {
            view.Show(new PlayerState(), new Vector3(8, 0, 0), 0, tick, look, "Ada", frame);
            flicker.Add(part.GetInstanceShaderParameter("fade").AsSingle());
        }

        flicker.ShouldAllBe(fade => fade >= 0.19f && fade <= 0.91f);
        (flicker.Max() - flicker.Min()).ShouldBeGreaterThan(0.5f);
        label.Visible.ShouldBeTrue();

        for (int tick = 0; tick < 10; tick++)
        {
            view.Show(new PlayerState(), new Vector3(8, 0, 0), 0, 300 + tick, look, "Ada", frame);
        }

        part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(1, 0.001f);

        // A form glows in its color for as long as it lasts.
        view.Show(new PlayerState { Form = FormId.Ember }, new Vector3(8, 0, 0), 0, 320, look, "Ada", frame);
        Color glow = Parts(view)[0].GetInstanceShaderParameter("flash").AsColor();
        glow.A.ShouldBeInRange(0.05f, 0.3f);
        glow.R.ShouldBeGreaterThan(glow.B);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero that is somewhere else all of a sudden, as after a fall, draws no streak across the gap.</summary>
    [Test]
    public void AStreakDoesNotCrossAJump()
    {
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        MoveDefinition move = content.Moves[MoveId.Slash1];
        HitDefinition hit = move.Hits[0];
        PlayerState state = new() { Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = 10, ActionEnd = 10 + move.Duration };

        for (int time = 0; time < hit.Start + 2; time++)
        {
            view.Show(state, Vector3.Zero, 0, 10 + time, look, "", frame);
        }

        BladeTrail trail = Below(view).OfType<BladeTrail>().Single();
        trail.Mesh.GetSurfaceCount().ShouldBe(1);
        view.Show(state, new Vector3(12, 0, 0), 0, 10 + hit.Start + 2, look, "", frame);
        trail.Mesh.GetSurfaceCount().ShouldBe(0);
        view.Show(state, new Vector3(12, 0, 0.05f), 0, 10 + hit.Start + 3, look, "", frame);
        trail.Mesh.GetSurfaceCount().ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A monster that is somewhere else all of a sudden draws no streak across the gap either, and what hangs on it hangs as still there as it did before.</summary>
    [Test]
    public void AMovedMonsterDragsNothingAlong()
    {
        foreach (EnemyKind kind in new[] { EnemyKind.Lancer, EnemyKind.Regent })
        {
            EnemyDefinition enemy = content.Enemies[kind];
            EnemyView view = Views.Enemy(kind);
            Stage.AddChild(view);
            Skeleton3D bones = Below(view).OfType<Skeleton3D>().Single();
            int[] tails = [.. Enumerable.Range(BodyRig.Count, bones.GetBoneCount() - BodyRig.Count)];
            tails.ShouldNotBeEmpty(enemy.Name);
            EnemyState guard = Doing(enemy, EnemyAction.Roam, 0, 400);

            for (int tick = 0; tick < 300; tick++)
            {
                view.Show(guard, Vector3.Zero, 0, tick, frame);
            }

            Quaternion[] still = Hang(bones, tails);
            view.Show(guard, new Vector3(0, 0, 5), 0, 300, frame);
            Apart(still, Hang(bones, tails)).ShouldBeGreaterThan(0.5f, enemy.Name);
            view.Show(guard, new Vector3(0, 0, 25), 0, 301, frame);
            Apart(still, Hang(bones, tails)).ShouldBeLessThan(0.3f, enemy.Name);

            HitDefinition hit = enemy.Attacks[0].Hits[0];
            EnemyState strike = Doing(enemy, EnemyAction.Strike, 400, enemy.Attacks[0].Strike);
            BladeTrail trail = Below(view).OfType<BladeTrail>().Single();

            for (int time = 0; time < hit.Start + 2; time++)
            {
                view.Show(strike, new Vector3(0, 0, 25), 0, 400 + time, frame);
            }

            trail.Mesh.GetSurfaceCount().ShouldBe(1, enemy.Name);
            view.Show(strike, new Vector3(0, 0, 45), 0, 402 + hit.Start, frame);
            trail.Mesh.GetSurfaceCount().ShouldBe(0, enemy.Name);
            view.Show(strike, new Vector3(0, 0, 45.05f), 0, 403 + hit.Start, frame);
            trail.Mesh.GetSurfaceCount().ShouldBe(1, enemy.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every cut leaves a streak of its own, even when the same blade cuts again before the streak of the cut before has faded.</summary>
    [Test]
    public void EveryCutLeavesAStreakOfItsOwn()
    {
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        MoveDefinition move = content.Moves[MoveId.AirFinish];
        PlayerState state = new() { Action = PlayerAction.Move, Param = (int)move.Id, ActionStart = 10, ActionEnd = 10 + move.Duration, Grounded = false };
        view.Show(new PlayerState { Grounded = false }, new Vector3(0, 2, 0), 0, 9, look, "", frame);
        BladeTrail trail = Below(view).OfType<BladeTrail>().Single();
        int[] streaks = new int[move.Duration];

        for (int time = 0; time < move.Duration; time++)
        {
            view.Show(state, new Vector3(0, 2, 0), 0, 10 + time, look, "", frame);
            streaks[time] = trail.Mesh.GetSurfaceCount();
        }

        streaks[move.Hits[0].Start - 2].ShouldBe(0);
        streaks[move.Hits[0].End].ShouldBe(1);
        streaks[move.Hits[1].Start + 1].ShouldBe(2);
        streaks[move.Hits[2].End].ShouldBe(1);
        streaks[^1].ShouldBe(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>No part of a monster and none of the hero's blade can be looked into, from whichever side it is seen, and no two of them share a face, which would flicker as if it had holes.</summary>
    [Test]
    public void BodiesAreSolid()
    {
        Puppet puppet = new(clips.Rig, kit);
        Stage.AddChild(puppet);
        PuppetGear gear = new HeroLook(Forge, kit).Dress(puppet, look, FormId.Ember);
        List<(string Name, Node Body)> bodies = [("blade", gear.Blade.ShouldNotBeNull()), ("other blade", gear.OffBlade.ShouldNotBeNull())];

        foreach (EnemyKind kind in Enum.GetValues<EnemyKind>())
        {
            EnemyView monster = Views.Enemy(kind);
            Stage.AddChild(monster);
            bodies.Add((kind.ToString(), monster));
        }

        foreach ((string name, Node body) in bodies)
        {
            MeshInstance3D[] parts = [.. Parts(body).Where(part => part.Mesh is { } mesh && mesh.GetSurfaceCount() > 0)];
            parts.ShouldNotBeEmpty(name);
            (Vector3 side, float share) = probe.Holes(parts);
            share.ShouldBeLessThan(0.002f, $"{name} from {side}");

            for (int index = 0; index < parts.Length; index++)
            {
                string part = $"{name}: a part of {parts[index].Mesh.GetAabb().Size}";

                foreach (MeshInstance3D other in parts[(index + 1)..])
                {
                    probe.Shared(parts[index], other).ShouldBeLessThan(1, $"{part} and one of {other.Mesh.GetAabb().Size}");
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every kind of monster has a body of its own that stands on the ground and is about as tall as the simulation takes it to be.</summary>
    [Test]
    public void EveryMonsterHasABody()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            view.Definition.ShouldBeSameAs(enemy);
            (view is DummyView).ShouldBe(enemy.Kind == EnemyKind.Dummy, enemy.Name);
            (view is PuppetEnemyView).ShouldBe(foes.Find(enemy.Kind) is not null, enemy.Name);
            Vector3 place = new((int)enemy.Kind * 5, 0, -2);
            view.Show(Doing(enemy, EnemyAction.Roam, 0, 40), place, 0.7f, 0, frame);
            view.Position.ShouldBe(place, enemy.Name);
            view.Rotation.Y.ShouldBe(0.7f, 0.0001f, enemy.Name);
            view.Center.DistanceTo(place + new Vector3(0, enemy.Height * 0.5f, 0)).ShouldBeLessThan(0.0001f, enemy.Name);
            Parts(view).ShouldNotBeEmpty(enemy.Name);
            Parts(view).ShouldAllBe(part => part.Mesh != null && part.MaterialOverride != null, enemy.Name);
            Aabb box = Extent(view);
            box.End.Y.ShouldBeInRange(enemy.Height * 0.9f, enemy.Height * 1.4f, enemy.Name);
            box.Position.Y.ShouldBeInRange(-0.4f, 0.3f, enemy.Name);
            (box.GetCenter() - place).Length().ShouldBeLessThan(enemy.Height, enemy.Name);
            ShouldBeSound(Joints(view), enemy.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every monster can be shown doing everything it does, with every attack it has and with one it does not have.</summary>
    [Test]
    public void EveryMonsterActs()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            int tick = 0;

            foreach (EnemyAction action in Enum.GetValues<EnemyAction>())
            {
                bool isAttack = action is EnemyAction.Windup or EnemyAction.Strike or EnemyAction.Recover;
                int[] attacks = isAttack ? [.. Enumerable.Range(0, enemy.Attacks.Count), -1, 99] : [0];

                foreach (int attack in attacks)
                {
                    EnemyAttackDefinition? known = attack >= 0 && attack < enemy.Attacks.Count ? enemy.Attacks[attack] : null;
                    int span = action switch
                    {
                        EnemyAction.Windup => known?.Windup ?? 20,
                        EnemyAction.Strike => known?.Strike ?? 20,
                        EnemyAction.Recover => known?.Recover ?? 20,
                        EnemyAction.Spawn => enemy.SpawnTicks,
                        _ => 40
                    };
                    EnemyState state = Doing(enemy, action, tick, span, attack);

                    for (int time = 0; time <= span + 5; time++)
                    {
                        float height = action == EnemyAction.Launched ? MathF.Sin(MathF.PI * time / (span + 5)) * 3 : 0;
                        view.Show(state, new Vector3(time * 0.06f, height, 0), 0.3f, tick + time, frame);
                        ShouldBeSound(joints, $"{enemy.Name}: {action} {attack} at {time}");
                    }

                    tick += span + 6;
                }
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A monster fades in as it enters and out as it falls, warns before it strikes and lights up when it is struck.</summary>
    [Test]
    public void AMonsterShowsHowItFares()
    {
        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            EnemyView view = Views.Enemy(enemy.Kind);
            Stage.AddChild(view);
            MeshInstance3D part = Parts(view)[0];
            view.Show(Doing(enemy, EnemyAction.Spawn, 0, 40), Vector3.Zero, 0, 10, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0.25f, 0.001f, enemy.Name);
            view.Show(Doing(enemy, EnemyAction.Roam, 40, 80), Vector3.Zero, 0, 41, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(1, 0.001f, enemy.Name);

            view.Show(Doing(enemy, EnemyAction.Windup, 41, 30), Vector3.Zero, 0, 45, frame);
            Color warning = part.GetInstanceShaderParameter("flash").AsColor();
            warning.R.ShouldBe(1, enemy.Name);
            warning.G.ShouldBeLessThan(0.5f, enemy.Name);
            warning.A.ShouldBeInRange(0, 0.36f, enemy.Name);

            view.Hurt();
            view.Show(Doing(enemy, EnemyAction.Stagger, 46, 20), Vector3.Zero, 0, 47, frame);
            Color struck = part.GetInstanceShaderParameter("flash").AsColor();
            struck.G.ShouldBe(1, enemy.Name);
            struck.A.ShouldBeInRange(0.5f, 0.7f, enemy.Name);

            for (int tick = 48; tick < 66; tick++)
            {
                view.Show(Doing(enemy, EnemyAction.Stagger, 46, 20), Vector3.Zero, 0, tick, frame);
            }

            part.GetInstanceShaderParameter("flash").AsColor().A.ShouldBe(0, enemy.Name);
            view.Show(Doing(enemy, EnemyAction.Dying, 66, 40), Vector3.Zero, 0, 96, frame);

            // The Magpie does not go out where it is beaten but flies off, and is only gone at the end of it.
            bool isLeaving = enemy.Kind == EnemyKind.Magpie;
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(isLeaving ? 1 : 0.25f, 0.001f, enemy.Name);
            view.Show(Doing(enemy, EnemyAction.Dying, 66, 40), Vector3.Zero, 0, 106, frame);
            part.GetInstanceShaderParameter("fade").AsSingle().ShouldBe(0, 0.001f, enemy.Name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A monster is heard once with each of its sounds, however often it is shown, and somebody who comes late does not hear what is long over.</summary>
    [Test]
    public void AMonsterIsHeard()
    {
        EnemyDefinition toller = content.Enemies[EnemyKind.Toller];
        EnemyAttackDefinition peal = toller.Attacks.Single(attack => attack.Name == "Peal");
        int place = toller.Attacks.TakeWhile(attack => attack != peal).Count();
        FoeCue[] expected = [.. foes.Cues(EnemyKind.Toller).Where(cue => cue.Attack == peal.Name)];
        EnemyView view = Views.Enemy(EnemyKind.Toller);
        EnemyView late = Views.Enemy(EnemyKind.Toller);
        List<FoeCue> heard = [];
        List<FoeCue> missed = [];
        view.Heard += heard.Add;
        late.Heard += missed.Add;
        Stage.AddChild(view);
        Stage.AddChild(late);

        for (int tick = 0; tick < peal.Duration; tick++)
        {
            EnemyState state = tick < peal.Windup ? Doing(toller, EnemyAction.Windup, 0, peal.Windup, place) : tick < peal.Windup + peal.Strike ? Doing(toller, EnemyAction.Strike, peal.Windup, peal.Strike, place) : Doing(toller, EnemyAction.Recover, peal.Windup + peal.Strike, peal.Recover, place);

            for (int look = 0; look < 3; look++)
            {
                view.Show(state, Vector3.Zero, 0, tick, frame);
            }

            if (tick > peal.Windup + 70)
            {
                late.Show(state, Vector3.Zero, 0, tick, frame);
            }
        }

        heard.ShouldBe(expected);
        missed.ShouldBe(expected[^1..]);
        view.Show(Doing(toller, EnemyAction.Windup, 400, peal.Windup, place), Vector3.Zero, 0, 401, frame);
        heard.Count.ShouldBe(expected.Length + 1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The Magpie leaves by air: it is far above the ground and behind where it stood when it is gone, and the sack swings for a while after a blow while its hook stays in the ceiling.</summary>
    [Test]
    public void ABeatenMagpieFliesOffAndAStruckSackSwings()
    {
        EnemyDefinition magpie = content.Enemies[EnemyKind.Magpie];
        EnemyView bird = Views.Enemy(EnemyKind.Magpie);
        Stage.AddChild(bird);
        Node3D trunk = Joints(bird).First(joint => joint.Position.Y > 1);
        float start = trunk.GlobalPosition.Y;

        for (int tick = 0; tick < magpie.FallTicks; tick++)
        {
            bird.Show(Doing(magpie, EnemyAction.Dying, 0, magpie.FallTicks), Vector3.Zero, 0, tick, frame);
        }

        trunk.GlobalPosition.Y.ShouldBeGreaterThan(start + 10);
        trunk.GlobalPosition.Z.ShouldBeLessThan(-4);
        EnemyDefinition sack = content.Enemies[EnemyKind.Sack];
        EnemyView hanging = Views.Enemy(EnemyKind.Sack);
        Stage.AddChild(hanging);
        Node3D[] joints = [.. Joints(hanging).Where(joint => joint is not (EnemyView or BentFigure))];
        Node3D hook = joints.First(joint => joint.Position.Y > 2.9f);
        Node3D belly = joints.First(joint => joint.Position.Y < -0.8f);
        float Swing(int ticks)
        {
            float farthest = 0;

            for (int tick = 0; tick < ticks; tick++)
            {
                hanging.Show(Doing(sack, EnemyAction.Roam, 0, 0), Vector3.Zero, 0, tick, frame);
                farthest = MathF.Max(farthest, Heading.Flat(belly.GlobalPosition).Length());
            }

            return farthest;
        }

        float calm = Swing(200);
        calm.ShouldBeInRange(0.001f, 0.3f);
        hanging.Hurt();
        Swing(60).ShouldBeGreaterThan(calm + 0.2f);
        Heading.Flat(hook.GlobalPosition).Length().ShouldBeLessThan(0.0001f);
        Swing(900);
        Swing(200).ShouldBeLessThan(0.35f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Sparks, rings, shells, pillars and lights appear, fade and make room, and when a pool is used up the one with the least left to show gives way.</summary>
    [Test]
    public void EffectsComeAndGo()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        MultiMesh sparks = Sparks(effects);
        MeshInstance3D[] shapes = Shapes(effects);
        OmniLight3D[] lights = [.. effects.GetChildren().OfType<OmniLight3D>()];
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(0);
        shapes.ShouldAllBe(shape => !shape.Visible);
        lights.ShouldAllBe(light => !light.Visible);

        effects.Emit(Vector3.Up, Vector3.Right * 2, Colors.Red, 0.5f, 0.1f, SparkShape.Star, 4, 1, 0.2f, 1);
        effects.Burst(Vector3.Zero, Colors.Blue, 20, 3, 0.4f, 0.1f, SparkShape.Glow, 9, 1);
        effects.Flash(Vector3.Zero, Colors.White, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(22);
        effects._Process(0.15f);
        sparks.VisibleInstanceCount.ShouldBe(21);
        effects._Process(0.5f);
        sparks.VisibleInstanceCount.ShouldBe(0);

        // Blows that land on one spot share a flash, and one that lands elsewhere has its own.
        effects.Burst(Vector3.Zero, Colors.Blue, 5, 3, 1, 0.1f);
        effects.Flash(Vector3.Zero, Colors.White, 1, 0.1f);
        effects.Flash(Vector3.Right * 0.4f, Colors.White, 1, 0.1f);
        effects.Flash(Vector3.Left * 0.4f, Colors.White, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(6);
        effects.Flash(Vector3.Right * 3, Colors.White, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(7);
        effects._Process(2);

        // More sparks than there is room for are dropped rather than written past the end.
        effects.Burst(Vector3.Zero, Colors.Blue, sparks.InstanceCount + 300, 3, 1, 0.1f);
        effects._Process(frame);
        sparks.VisibleInstanceCount.ShouldBe(sparks.InstanceCount);
        effects._Process(2);
        sparks.VisibleInstanceCount.ShouldBe(0);

        effects.Ring(new Vector3(1, 0, 1), Colors.Red, 0.5f, 4, 1);
        MeshInstance3D ring = shapes.Single(shape => shape.Visible);
        ring.Position.ShouldBe(new Vector3(1, 0, 1));
        ring.Scale.X.ShouldBe(0.5f, 0.001f);
        ring.GetInstanceShaderParameter("tint").AsColor().ShouldBe(Colors.Red);
        effects._Process(0.5f);
        ring.Scale.X.ShouldBeInRange(2.25f, 4);
        ring.GetInstanceShaderParameter("strength").AsSingle().ShouldBeInRange(0.1f, 1);
        effects._Process(0.6f);
        ring.Visible.ShouldBeFalse();

        effects.Ring(Vector3.Zero, Colors.Red, 1.5f, 2, 1, 0.5f, Vector3.Back);
        ring = shapes.Single(shape => shape.Visible);
        (ring.Basis.Y.Normalized() - Vector3.Back).Length().ShouldBeLessThan(0.001f);
        ring.Scale.X.ShouldBe(1.5f, 0.001f);
        effects.Ring(Vector3.Zero, Colors.Red, 1, 2, 1, 0.5f, Vector3.Up);
        effects.Ring(Vector3.Zero, Colors.Red, 1, 2, 1, 0.5f, Vector3.Zero);
        shapes.Where(shape => shape.Visible).ShouldAllBe(shape => shape.Transform.IsFinite());
        effects._Process(2);

        effects.Shell(Vector3.Up, Colors.Green, 1, 3, 0.5f, 0.4f);
        MeshInstance3D shell = shapes.Single(shape => shape.Visible);
        shell.ShouldNotBeSameAs(ring);
        shell.GetInstanceShaderParameter("fill").AsSingle().ShouldBe(0.4f, 0.001f);
        effects.Pillar(Vector3.Zero, Colors.Yellow, 1.5f, 8, 0.5f, 0.7f);
        MeshInstance3D pillar = shapes.Single(shape => shape.Visible && shape != shell);
        pillar.Scale.DistanceTo(new Vector3(1.5f, 8, 1.5f)).ShouldBeLessThan(0.001f);
        effects._Process(0.25f);
        pillar.Scale.Y.ShouldBe(8, 0.001f);
        pillar.Scale.X.ShouldBeInRange(0.75f, 1.4f);
        effects._Process(1);
        shapes.ShouldAllBe(shape => !shape.Visible);

        // The rings are used up one by one; the next ring takes the place of the one that is nearly over.
        int count = 0;

        while (shapes.Count(shape => shape.Visible) == count)
        {
            effects.Ring(new Vector3(count, 0, 0), Colors.Red, 1, 2, 5 - (count * 0.1f));
            count++;
        }

        count--;
        count.ShouldBeGreaterThan(10);
        shapes.Count(shape => shape.Visible).ShouldBe(count);
        shapes.Count(shape => shape.Visible && shape.Position.X == count - 1).ShouldBe(0);
        shapes.Count(shape => shape.Visible && shape.Position.X == count).ShouldBe(1);
        shapes.Count(shape => shape.Visible && shape.Position.X == 0).ShouldBe(1);
        effects._Process(6);

        effects.Light(Vector3.Up, Colors.Orange, 4, 10, 1);
        OmniLight3D light = lights.Single(lamp => lamp.Visible);
        light.LightEnergy.ShouldBe(4, 0.001f);
        light.OmniRange.ShouldBe(10, 0.001f);
        effects._Process(0.5f);
        light.LightEnergy.ShouldBe(2, 0.01f);
        effects._Process(0.6f);
        light.Visible.ShouldBeFalse();

        for (int index = 0; index < lights.Length + 2; index++)
        {
            effects.Light(Vector3.Up * index * 5, Colors.Orange, 4, 10, 1);
        }

        lights.Count(lamp => lamp.Visible).ShouldBe(lights.Length);
        effects._Process(2);

        // Lights at one place would add up to white, so the later one takes over.
        effects.Light(Vector3.Zero, Colors.Orange, 4, 10, 1);
        effects.Light(Vector3.Right, Colors.Aqua, 3, 8, 1);
        light = lights.Single(lamp => lamp.Visible);
        light.Position.ShouldBe(Vector3.Right);
        light.LightEnergy.ShouldBe(3, 0.001f);

        for (int index = 0; index < 200; index++)
        {
            effects.Between(-2, 3).ShouldBeInRange(-2, 3);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every zone is shown from its first tick to its last, where it is, by shapes of its own or by what it sends to the effects.</summary>
    [Test]
    public void EveryZoneIsShown()
    {
        foreach (ZoneDefinition zone in content.Zones.All)
        {
            string name = zone.Kind.ToString();
            EffectLayer effects = new(kit);
            Stage.AddChild(effects);
            MultiMesh sparks = Sparks(effects);
            MeshInstance3D[] shapes = Shapes(effects);
            ZoneView view = Views.Zone(zone.Kind, effects);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            Vector3 place = new(2, 0, -3);
            ZoneState state = new() { Kind = zone.Kind, Position = place, StartTick = 50, EndTick = 50 + zone.Duration };
            bool isSeen = Parts(view).Length > 0;

            for (int time = 0; time <= zone.Duration + 3; time++)
            {
                view.Show(state, place, 50 + time, frame);
                effects._Process(frame);
                ShouldBeSound(joints, $"{name} at {time}");
                isSeen |= sparks.VisibleInstanceCount > 0 || shapes.Any(shape => shape.Visible);
            }

            view.Position.ShouldBe(place, name);
            isSeen.ShouldBeTrue(name);
            view.Tint.A.ShouldBe(1, name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Everything that flies is shown where it is, leaves sparks, changes color when it is sent back and bursts where it ends.</summary>
    [Test]
    public void EveryProjectileIsShown()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        MultiMesh sparks = Sparks(effects);
        MeshInstance3D[] shapes = Shapes(effects);

        foreach (ProjectileDefinition projectile in content.Projectiles.All)
        {
            string name = projectile.Kind.ToString();
            ProjectileView view = Views.Projectile(projectile.Kind, effects);
            Stage.AddChild(view);
            Node3D[] joints = Joints(view);
            ProjectileState state = new() { Kind = projectile.Kind, Velocity = new Vector3(0, 0, -projectile.Speed) };
            effects._Process(3);

            for (int time = 0; time < 20; time++)
            {
                Vector3 place = new(0, 1, -projectile.Speed * time * frame);
                view.Show(state, place, frame);
                view.Position.ShouldBe(place, name);
                ShouldBeSound(joints, name);
            }

            effects._Process(frame);
            sparks.VisibleInstanceCount.ShouldBeGreaterThan(0, name);
            Color own = view.Tint;
            state.IsReflected = true;

            foreach (Vector3 way in new[] { Vector3.Back, Vector3.Up, Vector3.Down, Vector3.Zero })
            {
                state.Velocity = way * projectile.Speed;
                view.Show(state, view.Position, frame);
                ShouldBeSound(joints, name);
            }

            view.Tint.ShouldNotBe(own, name);
            int before = shapes.Count(shape => shape.Visible);
            view.Burst();
            shapes.Count(shape => shape.Visible).ShouldBe(before + 1, name);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>An orb leaps from where its monster fell, settles above the ground and flies to whoever gathers it.</summary>
    [Test]
    public void OrbsSettleAndFlyToWhoeverGathersThem()
    {
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        List<Color> tints = [];

        foreach (OrbKind kind in Enum.GetValues<OrbKind>())
        {
            string name = kind.ToString();
            OrbView view = Views.Orb(kind, effects);
            Stage.AddChild(view);
            tints.Add(view.Tint);
            OrbState state = new() { Kind = kind, Origin = new Vector3(1, 1, 1), Position = new Vector3(3, 0, 2), StartTick = 10 };
            view.Show(state, 10, null, frame);
            view.Position.DistanceTo(state.Origin).ShouldBeLessThan(0.001f, name);
            view.Show(state, 10 + (OrbSystem.SettleTicks * 0.5), null, frame);
            view.Position.Y.ShouldBeGreaterThan(1.5f, name);
            view.Show(state, 10 + OrbSystem.SettleTicks + 40, null, frame);
            new Vector2(view.Position.X - 3, view.Position.Z - 2).Length().ShouldBeLessThan(0.001f, name);
            view.Position.Y.ShouldBeInRange(0.3f, 0.5f, name);

            Vector3 chest = new(5, 0.95f, 5);
            state.Collector = 7;
            state.CollectTick = 100;
            view.Show(state, 100 + (OrbSystem.FlightTicks * 0.5), chest, frame);
            float halfway = view.Position.DistanceTo(chest);
            halfway.ShouldBeInRange(0.5f, 4, name);
            view.Show(state, 100 + OrbSystem.FlightTicks, chest, frame);
            view.Position.DistanceTo(chest).ShouldBeLessThan(0.001f, name);

            // Whoever gathers it may be gone from the picture already; the orb then waits where it lies.
            view.Show(state, 100 + OrbSystem.FlightTicks, null, frame);
            view.Position.Y.ShouldBeInRange(0.3f, 0.5f, name);
        }

        tints.Distinct().Count().ShouldBe(tints.Count);
        effects._Process(frame);
        Sparks(effects).VisibleInstanceCount.ShouldBeGreaterThan(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every arena is as large as its floor in the simulation, and nothing that stands on it is where anybody can walk.</summary>
    [Test]
    public void TheArenasAreOutOfTheWay()
    {
        foreach (ArenaDefinition definition in new ArenaBook().All)
        {
            Survey(definition);
        }

        Atmosphere sky = new(kit, new Graphics(new FakeSettings()));
        Stage.AddChild(sky);
        Godot.Environment air = Below(sky).OfType<WorldEnvironment>().Single().Environment;
        air.Sky.SkyMaterial.ShouldBeOfType<ShaderMaterial>().Shader.ShouldBeSameAs(kit.Shader("Sky"));
        Below(sky).OfType<DirectionalLight3D>().Count(sun => sun.ShadowEnabled).ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Poses are blended bone by bone, and a pose for the upper body leaves the legs and the hips alone.</summary>
    [Test]
    public void PosesBlend()
    {
        Quaternion turn = new(Vector3.Up, 1);
        BodyPose bent = new() { Hips = new Vector3(0, 0.5f, 0.2f) };
        Array.Fill(bent.Rotations, turn);
        BodyPose pose = new();
        pose.Hips.ShouldBe(new Vector3(0, 0.9f, 0));
        pose.Rotations.Length.ShouldBe(BodyRig.Count);
        pose.Blend(bent, 0);
        pose.Rotations.ShouldAllBe(rotation => rotation == Quaternion.Identity);
        pose.Blend(bent, 0.5f);
        pose.Rotations.ShouldAllBe(rotation => rotation.IsNormalized() && MathF.Abs(rotation.GetAngle() - 0.5f) < 0.001f);
        pose.Hips.DistanceTo(new Vector3(0, 0.7f, 0.1f)).ShouldBeLessThan(0.0001f);
        pose.Blend(bent, 1);
        pose.Rotations.ShouldAllBe(rotation => rotation == turn);
        pose.Hips.ShouldBe(bent.Hips);

        BodyPose upper = new();
        upper.Overlay(bent, BodyPose.Upper, 0);
        upper.Rotations.ShouldAllBe(rotation => rotation == Quaternion.Identity);
        upper.Overlay(bent, BodyPose.Upper, 2);
        upper.Hips.ShouldBe(new Vector3(0, 0.9f, 0));

        foreach (BodyBone bone in Enum.GetValues<BodyBone>())
        {
            bool isUpper = bone is not (BodyBone.Hips or >= BodyBone.LeftUpperLeg);
            BodyPose.Upper[(int)bone].ShouldBe(isUpper, bone.ToString());
            upper.Rotations[(int)bone].IsEqualApprox(isUpper ? turn : Quaternion.Identity).ShouldBeTrue(bone.ToString());
        }

        upper.Copy(pose);
        upper.Rotations.ShouldBe(pose.Rotations);
        upper.Hips.ShouldBe(pose.Hips);
    }

    /// <summary>Cloth hangs where it rests, trails behind a wearer who runs and does not fly off when a frame takes long.</summary>
    [Test]
    public void ClothTrailsBehind()
    {
        Node3D hinge = new();
        Stage.AddChild(hinge);
        Streamer cloth = new(hinge, 0.2f, 0.1f, 2);

        for (int step = 0; step < 180; step++)
        {
            cloth.Update(0, 0, step * frame, frame);
        }

        hinge.Basis.GetEuler().X.ShouldBe(0.2f, 0.07f);

        for (int step = 0; step < 180; step++)
        {
            cloth.Update(8, 0, step * frame, frame);
        }

        hinge.Basis.GetEuler().X.ShouldBe(1, 0.07f);

        for (int step = 0; step < 40; step++)
        {
            cloth.Update(-30, 20, step, 1.5f);
            hinge.Basis.IsFinite().ShouldBeTrue();
            hinge.Basis.GetEuler().X.ShouldBeInRange(-1, 2.5f);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Cloth in front of the legs lies on a bone of its own for each of them. It is lifted by the leg that is further ahead, hangs from the hips when both go back, and does not swing.</summary>
    [Test]
    public void ALapIsLiftedByTheLegs()
    {
        BodyRig rig = clips.Rig;
        Sculpt sculpt = new(new Canvas(64));
        Bind left = sculpt.Lap(BodyBone.LeftUpperLeg, rig.Joint(BodyBone.LeftUpperLeg), rig.Joint(BodyBone.LeftLowerLeg));
        Bind right = sculpt.Lap(BodyBone.RightUpperLeg, rig.Joint(BodyBone.RightUpperLeg), rig.Joint(BodyBone.RightLowerLeg));
        left.ShouldBe(Bind.To(BodyRig.Count));
        right.ShouldBe(Bind.To(BodyRig.Count + 1));
        sculpt.Chains.Select(chain => chain.Over).ShouldBe([BodyBone.LeftUpperLeg, BodyBone.RightUpperLeg]);
        sculpt.Chains.ShouldAllBe(chain => chain.Root == BodyBone.Hips);

        Puppet puppet = new(rig, kit);
        Stage.AddChild(puppet);
        puppet.Wear(new BoxMesh(), new StandardMaterial3D(), sculpt.Chains);
        Skeleton3D bones = Below(puppet).OfType<Skeleton3D>().Single();
        PoseBender bender = new(rig);
        BodyPose pose = new();
        clips.Clip("UAL1/Idle").Sample(0, pose);
        (float near, float far) = Lift(new LegPose(80, 80), new LegPose(0, 5));
        near.ShouldBe(80, 4);
        far.ShouldBeInRange(20, near);
        (float back, float ahead) = Lift(new LegPose(-30, 20), new LegPose(40, 40));
        ahead.ShouldBe(40, 4);
        back.ShouldBeInRange(5, ahead);
        (float one, float other) = Lift(new LegPose(-30, 20), new LegPose(-40, 20));
        one.ShouldBe(0, 0.5f);
        other.ShouldBe(0, 0.5f);
        watch.Found.ShouldBeEmpty();

        // How far the cloth over each leg is raised toward the front, in degrees.
        (float Left, float Right) Lift(LegPose first, LegPose second)
        {
            pose.Rotations[(int)BodyBone.Hips] = rig.GlobalRests[(int)BodyBone.Hips].Basis.GetRotationQuaternion();
            bender.Leg(pose, 1, first, 1);
            bender.Leg(pose, -1, second, 1);
            puppet.Apply(pose);
            puppet.Sway(SimTime.Delta);
            return (Raised(BodyRig.Count), Raised(BodyRig.Count + 1));
        }

        float Raised(int bone)
        {
            Vector3 way = rig.GlobalRests[(int)BodyBone.Hips].Basis.GetRotationQuaternion() * (bones.GetBonePoseRotation(bone) * Vector3.Down);
            return Mathf.RadToDeg(MathF.Atan2(way.Z, -way.Y));
        }
    }

    /// <summary>
    /// A whole match is shown as one of its players sees it: both heroes, the monsters, what is cast and shot and the orbs appear, the
    /// player's own hero where it is predicted to be and everyone else close to where the host has them.
    /// </summary>
    [Test]
    public void AMatchIsShown()
    {
        TestGame game = new();
        BotInput ada = new(1) { FightsPlayers = false };
        BotInput bo = new(2) { FightsPlayers = false };
        GameClient own = game.Join("Ada", ada);
        GameClient other = game.Join("Bo", bo);
        bo.World = new ClientSight(other, content);
        EffectLayer effects = new(kit);
        Stage.AddChild(effects);
        WorldView world = new(Views, content, wardrobe, effects);
        Stage.AddChild(world);
        ada.World = world;
        int gathered = 0;
        world.Gathered += _ => gathered++;
        world.Update(own, frame);
        world.Self.ShouldBeNull();
        world.Targets.ShouldBeEmpty();
        game.RunUntil(() => own.Status == ClientStatus.Playing && other.Status == ClientStatus.Playing && own.Prediction is not null).ShouldBeTrue();
        own.Start();
        other.Start();
        HashSet<Type> seen = [];
        CommandCode[] spells = [CommandCode.Flare, CommandCode.Frost, CommandCode.Volt, CommandCode.Pull, CommandCode.Mirror];
        float farthest = 0;
        float ahead = 0;
        int ticks = 0;

        while (ticks < 9000 && !(gathered > 0 && seen.Contains(typeof(ZoneView)) && seen.Contains(typeof(ProjectileView)) && seen.Contains(typeof(OrbView)) && ticks > 900))
        {
            if (ticks % 120 == 60)
            {
                ada.Wanted = spells[ticks / 120 % spells.Length];
            }

            game.Run(1);
            world.Update(own, frame);
            effects._Process(frame);
            ticks++;

            foreach (Node child in world.GetChildren())
            {
                seen.Add(child.GetType());
            }

            if (world.Player(other.PlayerId) is { } rival && game.Server.World.FindPlayer(other.PlayerId) is { State.IsAlive: true } there)
            {
                farthest = MathF.Max(farthest, rival.Position.DistanceTo(there.State.Position));
            }

            if (game.Server.World.FindPlayer(own.PlayerId) is { State.IsAlive: true } self)
            {
                ahead = MathF.Max(ahead, world.SelfPosition.DistanceTo(self.State.Position));
            }
        }

        gathered.ShouldBeGreaterThan(0);
        seen.ShouldContain(typeof(PlayerView));
        seen.ShouldContain(typeof(ZoneView));
        seen.ShouldContain(typeof(ProjectileView));
        seen.ShouldContain(typeof(OrbView));
        seen.Count(type => type.IsSubclassOf(typeof(EnemyView))).ShouldBeGreaterThan(1);
        world.Self.ShouldNotBeNull();
        world.SelfId.ShouldBe(own.PlayerId);
        world.Match.Round.ShouldBeGreaterThan(0);
        world.Tick.ShouldBeInRange(game.Server.World.Tick - 20, game.Server.World.Tick);
        world.Scores.Select(line => line.Name).ShouldBe(["Ada", "Bo"], ignoreOrder: true);
        world.Scores[0].State.Score.ShouldBeGreaterThanOrEqualTo(world.Scores[1].State.Score);
        world.Player(own.PlayerId).ShouldNotBeNull();
        world.Player(other.PlayerId).ShouldNotBeNull();
        world.Player(9999).ShouldBeNull();
        world.Enemy(9999).ShouldBeNull();
        world.CenterOf(9999).ShouldBeNull();
        world.CenterOf(own.PlayerId).ShouldNotBeNull();
        world.EdgeOf(own.PlayerId).ShouldNotBe(Colors.White);
        world.EdgeOf(9999).ShouldBe(Colors.White);
        world.NameOf(other.PlayerId).ShouldBe("Bo");
        world.Targets.ShouldAllBe(target => !target.IsPlayer, "nobody fights a friend");

        foreach (Enemy enemy in game.Server.World.Enemies.Where(enemy => game.Server.World.Tick - enemy.State.ActionStart > 30 && enemy.State.IsTargetable))
        {
            world.Enemy(enemy.Id).ShouldNotBeNull(enemy.Definition.Name).Position.DistanceTo(enemy.State.Position).ShouldBeLessThan(6, enemy.Definition.Name);
        }

        // Others are shown a few ticks in the past and the own hero a few ticks ahead, so neither is exactly where the host has it right now.
        farthest.ShouldBeLessThan(6);
        ahead.ShouldBeLessThan(4);
        ShouldBeSound(Joints(world), "the world");
        watch.Found.ShouldBeEmpty();
    }

    private void Play(PlayerView view, Node3D[] joints, Node3D hips, PlayerState state, int from, int ticks, Func<int, Vector3> place, string name)
    {
        for (int time = 0; time < ticks; time++)
        {
            string moment = $"{name} at {time}";
            view.Show(state, place(time), 0, from + time, look, "", frame);
            ShouldBeSound(joints, moment);
            hips.Position.Y.ShouldBeInRange(-0.1f, 1.6f, moment);
            new Vector2(hips.Position.X, hips.Position.Z).Length().ShouldBeLessThan(0.8f, moment);
        }
    }

    private EnemyState Doing(EnemyDefinition enemy, EnemyAction action, int start, int span, int attack = 0)
        => new() { Kind = enemy.Kind, Action = action, Attack = attack, ActionStart = start, ActionEnd = start + span, Health = 5, MaxHealth = 10 };

    private void Survey(ArenaDefinition definition)
    {
        ArenaView arena = new(kit, definition);
        Stage.AddChild(arena);
        MeshInstance3D floor = arena.GetChildren().OfType<MeshInstance3D>().First(part => part.Mesh is CylinderMesh);
        CylinderMesh slab = (CylinderMesh)floor.Mesh;
        slab.TopRadius.ShouldBeInRange(definition.Radius, definition.Radius + 2);
        (floor.Position.Y + (slab.Height * 0.5f)).ShouldBe(0, 0.001f);
        int standing = 0;

        foreach (MeshInstance3D part in Below(arena).OfType<MeshInstance3D>().Where(part => part.GetParent() is not CourtFence))
        {
            for (int surface = 0; surface < part.Mesh.GetSurfaceCount(); surface++)
            {
                foreach (Vector3 corner in part.Mesh.SurfaceGetArrays(surface)[(int)Mesh.ArrayType.Vertex].AsVector3Array())
                {
                    Vector3 place = part.GlobalTransform * corner;

                    if (place.Y is > 0.05f and < 4)
                    {
                        standing++;

                        if (new Vector2(place.X, place.Z).Length() < definition.Radius)
                        {
                            throw new ShouldAssertException($"A part of {definition.Name} stands in the way at {place}.");
                        }
                    }
                }
            }
        }

        standing.ShouldBeGreaterThan(100);
        arena.Follow(MatchPhase.Fight, []);
        arena._Process(0.25f);
        ShaderMaterial stone = floor.MaterialOverride.ShouldBeOfType<ShaderMaterial>();
        stone.GetShaderParameter("pulse").AsSingle().ShouldBe(0.6f, 0.001f);
        arena._Process(2);
        stone.GetShaderParameter("pulse").AsSingle().ShouldBe(0);
        ShouldBeSound(Joints(arena), definition.Name);
        CourtFence[] fences = [.. arena.GetChildren().OfType<CourtFence>()];
        fences.Length.ShouldBe(definition.Courts.Count);
        fences.ShouldAllBe(fence => !Below(fence).OfType<MeshInstance3D>().Any(part => part.Visible));
        arena.Follow(MatchPhase.Fight, [new BoutState { Phase = BoutPhase.Fight, Court = 2 }]);
        fences[1]._Process(1);
        fences.Count(fence => fence.IsLit).ShouldBe(1);
        Below(fences[1]).OfType<MeshInstance3D>().ShouldAllBe(part => part.Visible);
        arena.QueueFree();
    }

    private IEnumerable<Node> Below(Node node)
    {
        yield return node;

        foreach (Node child in node.GetChildren())
        {
            foreach (Node deeper in Below(child))
            {
                yield return deeper;
            }
        }
    }

    private Node3D[] Joints(Node body)
        => [.. Below(body).OfType<Node3D>()];

    // How the bones of the tails are turned right now.
    private Quaternion[] Hang(Skeleton3D bones, int[] tails)
        => [.. tails.Select(tail => bones.GetBonePoseRotation(tail))];

    // The widest angle between what two hangs turn the same bone to.
    private float Apart(Quaternion[] one, Quaternion[] other)
        => one.Zip(other, (first, second) => 2 * MathF.Acos(Math.Clamp(MathF.Abs(first.Dot(second)), 0, 1))).Max();

    // Shows a hero standing until its face is a picture, and gives the tick that comes next.
    private int Until(PlayerView view, ShaderMaterial material, Texture2D picture, int tick)
    {
        int last = tick + (10 * SimTime.TicksPerSecond);

        while (tick < last && !ReferenceEquals(material.GetShaderParameter("paint").AsGodotObject(), picture))
        {
            view.Show(new PlayerState(), Vector3.Zero, 0, tick++, look, "", frame);
        }

        material.GetShaderParameter("paint").AsGodotObject().ShouldBeSameAs(picture);
        return tick;
    }

    // What a body is made of, without the streaks its blades leave.
    // What a body is made of, without the light it leaves behind, wears or lays on the ground.
    private MeshInstance3D[] Parts(Node body)
        => [.. Below(body).OfType<MeshInstance3D>().Where(part => part is not (BladeTrail or Lamp or GroundRing))];

    private Node3D Bone(PlayerView view, BodyBone bone)
        => Below(view).OfType<Node3D>().First(node => node.Name == bone.ToString());

    private MultiMesh Sparks(EffectLayer effects)
        => effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;

    private MeshInstance3D[] Shapes(EffectLayer effects)
        => [.. effects.GetChildren().OfType<MeshInstance3D>()];

    private void ShouldBeSound(Node3D[] joints, string name)
    {
        foreach (Node3D joint in joints)
        {
            if (!joint.Transform.IsFinite())
            {
                throw new ShouldAssertException($"{name}: {joint.Name} is nowhere.");
            }
        }
    }

    // The box around everything a body is made of, in the space of the stage.
    private Aabb Extent(Node3D body)
    {
        Aabb? whole = null;

        foreach (MeshInstance3D part in Parts(body))
        {
            Aabb box = part.GlobalTransform * part.Mesh.GetAabb();
            whole = whole?.Merge(box) ?? box;
        }

        return whole ?? default;
    }
}
