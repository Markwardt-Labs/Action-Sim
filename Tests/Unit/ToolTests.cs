namespace Markwardt.LingeringSky;

/// <summary>How a hero of the story is shown: with the tool it holds in its hands, or with none while they are busy with something else.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ToolTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly ModelKit kit = new();
    private readonly ClipLibrary clips = new();
    private readonly Wardrobe wardrobe = new();
    private readonly Toolsmith smith = new();
    private readonly ErrorWatch watch = new();
    private readonly float frame = SimTime.Delta;
    private WorldViews? views;
    private Node3D? stage;

    private WorldViews Views => views ??= new WorldViews(content, kit, clips, new MoveArtBook(), new FoeArtBook(), new HeroLook(new CharacterForge(clips, wardrobe), kit), wardrobe, new FolkBook(wardrobe), new PropMaker(kit, new UiKit()), new SetPieceMaker(kit, new UiKit()), new Graphics(new FakeSettings()));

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

    /// <summary>Every tool is held in the closed right hand, as long as it is, and put away when another one is taken up. Bare hands hold nothing.</summary>
    [Test]
    public void EveryToolIsHeld()
    {
        PlayerView view = Hero();
        List<int> parts = [];

        foreach ((WeaponId weapon, float length) in new[] { (WeaponId.Bare, 0), (WeaponId.Knife, smith.KnifeLength), (WeaponId.Pole, smith.PoleLength), (WeaponId.Mallet, smith.MalletLength), (WeaponId.Bare, 0f) })
        {
            Show(view, new PlayerState { Weapon = weapon }, 30);
            parts.Add(Below(view).OfType<MeshInstance3D>().Count(part => part is not BladeTrail));
            Vector3 hand = Bone(view, BodyBone.RightHand).GlobalPosition;
            Below(view).OfType<BladeTrail>().Count().ShouldBe(weapon == WeaponId.Bare ? 0 : 1, weapon.ToString());
            view.BladeTip.DistanceTo(hand).ShouldBeInRange(length * 0.85f, (length * 1.02f) + 0.12f, weapon.ToString());
            view.Blade.Origin.DistanceTo(hand).ShouldBeLessThan(0.12f, weapon.ToString());
        }

        parts.ShouldBe([1, 2, 2, 2, 1]);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A dodge with a tool is a side step that stays on its feet, unless the hero has learned to roll. With the blade it is a roll as ever.</summary>
    [Test]
    public void ADodgeWithAToolIsAStep()
    {
        foreach ((WeaponId weapon, int param, bool isRoll) in new[] { (WeaponId.Knife, 0, false), (WeaponId.Pole, 0, false), (WeaponId.Mallet, 0, false), (WeaponId.Bare, 0, false), (WeaponId.Knife, 1, true), (WeaponId.Mallet, 1, true), (WeaponId.Blade, 0, true), (WeaponId.Blade, 1, true) })
        {
            foreach (float aim in Enumerable.Range(0, 8).Select(part => Heading.Wrap(part * MathF.PI / 4)))
            {
                PlayerView view = Hero();
                Show(view, new PlayerState { Weapon = weapon }, 20);
                float lowest = 9;
                float lifted = 0;
                Vector3 way = Heading.Forward(aim) * 0.12f;

                for (int time = 0; time < content.Weapons[weapon].StepTicks; time++)
                {
                    view.Show(new PlayerState { Weapon = weapon, Action = PlayerAction.Dodge, Param = isRoll ? param : new PlayerState().StepParam(aim), ActionStart = 20 }, way * time, 0, 20 + time, wardrobe.Starter, "", frame);
                    lowest = MathF.Min(lowest, Bone(view, BodyBone.Head).GlobalPosition.Y);
                    lifted = MathF.Max(lifted, MathF.Min(Bone(view, BodyBone.LeftFoot).GlobalPosition.Y, Bone(view, BodyBone.RightFoot).GlobalPosition.Y));
                }

                (lowest < 0.7f).ShouldBe(isRoll, $"{weapon}, {param} toward {aim}: {lowest}");
                (lifted < 0.3f).ShouldBe(!isRoll, $"{weapon}, {param} toward {aim}: {lifted}");
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A blow of the mallet that comes down on the ground lands there once, as its blow falls, with the head on the floor, and never in the air. No other tool lands.</summary>
    [Test]
    public void TheMalletLands()
    {
        foreach ((WeaponId weapon, MoveId id, bool isGrounded, bool isLanding) in new[] { (WeaponId.Mallet, MoveId.Mallet1, true, true), (WeaponId.Mallet, MoveId.MalletHalf, true, true), (WeaponId.Mallet, MoveId.MalletSmash, true, true), (WeaponId.Mallet, MoveId.MalletSmash, false, false), (WeaponId.Mallet, MoveId.MalletAir, false, false), (WeaponId.Knife, MoveId.Knife3, true, false), (WeaponId.Pole, MoveId.PoleFan, true, false) })
        {
            PlayerView view = Hero();
            MoveDefinition move = content.Moves[id];
            List<int> landed = [];

            for (int time = 0; time < move.Duration; time++)
            {
                view.Show(new PlayerState { Weapon = weapon, Action = PlayerAction.Move, Param = (int)id, Grounded = isGrounded }, Vector3.Zero, 0, time, wardrobe.Starter, "", frame);

                if (view.HasLanded)
                {
                    landed.Add(time);
                    view.BladeTip.Y.ShouldBeLessThan(0.4f, $"{id} at {time}");
                }
            }

            landed.Count.ShouldBe(isLanding ? 10 : 0, id.ToString());

            if (isLanding)
            {
                (landed[^1] - landed[0]).ShouldBe(9, id.ToString());
                landed[0].ShouldBeInRange(move.Hits[0].Start, move.Hits[0].End, id.ToString());
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A swing that is held back builds up until it is full, glows brighter all the while and goes out once it breaks loose.</summary>
    [Test]
    public void ASwingBuildsUp()
    {
        PlayerView view = Hero();
        int full = content.Weapons[WeaponId.Mallet].ChargeTicks;
        PlayerState state = new() { Weapon = WeaponId.Mallet, Action = PlayerAction.Charge };
        float before = -1;

        for (int time = 0; time <= full; time++)
        {
            view.Show(state, Vector3.Zero, 0, time, wardrobe.Starter, "", frame);
            view.Charge.ShouldBeGreaterThan(before);
            before = view.Charge;
        }

        view.Charge.ShouldBe(1);
        Glow(view).ShouldBeGreaterThan(0.3f);
        view.Show(state, Vector3.Zero, 0, full * 3, wardrobe.Starter, "", frame);
        view.Charge.ShouldBe(1);
        view.Show(new PlayerState { Weapon = WeaponId.Mallet, Action = PlayerAction.Move, Param = (int)MoveId.MalletSmash, ActionStart = full * 3 }, Vector3.Zero, 0, (full * 3) + 1, wardrobe.Starter, "", frame);
        view.Charge.ShouldBe(0);
        Glow(view).ShouldBe(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whatever is in the right hand, bread is eaten: the left hand brings the bread to the mouth and takes it away again.</summary>
    [Test]
    public void BreadIsEaten()
    {
        foreach (WeaponId weapon in new[] { WeaponId.Bare, WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            PlayerView view = Hero();
            Show(view, new PlayerState { Weapon = weapon }, 200);
            int parts = Below(view).OfType<MeshInstance3D>().Count();
            float nearest = 9;
            float last = 0;

            for (int time = 0; time <= Tuning.ItemTicks; time++)
            {
                view.Show(new PlayerState { Weapon = weapon, Action = PlayerAction.Item, Param = (int)CommandCode.Bread, ActionStart = 200 }, Vector3.Zero, 0, 200 + time, wardrobe.Starter, "", frame);
                last = Bone(view, BodyBone.LeftHand).GlobalPosition.DistanceTo(Bone(view, BodyBone.Head).GlobalPosition);
                nearest = MathF.Min(nearest, last);
            }

            Below(view).OfType<MeshInstance3D>().Count().ShouldBe(parts + 1, weapon.ToString());
            nearest.ShouldBeLessThan(0.27f, weapon.ToString());
            last.ShouldBeGreaterThan(0.4f, weapon.ToString());
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whoever carries something has it between both hands and no tool in them, and whoever poles a boat has the pole there, whatever else they own. Both take up their tool again afterward.</summary>
    [Test]
    public void BusyHandsHoldNoTool()
    {
        PlayerView view = Hero();
        Show(view, new PlayerState { Weapon = WeaponId.Mallet }, 20);
        view.BladeTip.DistanceTo(Bone(view, BodyBone.RightHand).GlobalPosition).ShouldBe(smith.MalletLength, 0.12f);
        Show(view, new PlayerState { Weapon = WeaponId.Mallet, Carry = PropKind.Basket }, 60);
        Below(view).OfType<BladeTrail>().Count(trail => !trail.IsQueuedForDeletion()).ShouldBe(0);
        Vector3 hands = view.Hands.GlobalPosition;
        hands.Y.ShouldBeInRange(0.75f, 1.25f);
        hands.Z.ShouldBeInRange(0.15f, 0.6f);
        hands.DistanceTo((Bone(view, BodyBone.LeftHand).GlobalPosition + Bone(view, BodyBone.RightHand).GlobalPosition) * 0.5f).ShouldBeLessThan(0.12f);

        // The pole goes down beside the boat with every stroke and comes up again.
        List<float> lowest = [];
        PlayerState riding = new() { Weapon = WeaponId.Mallet, Riding = 5 };

        for (int tick = 0; tick < 300; tick++)
        {
            view.Show(riding, new Vector3(0, 0, tick * 0.03f), 0, 100 + tick, wardrobe.Starter, "", frame);
            Transform3D pole = view.Blade;
            Vector3 top = pole.Origin + (pole.Basis.Y.Normalized() * smith.PoleLength);
            Vector3 foot = pole.Origin - (pole.Basis.Y.Normalized() * smith.PoleFoot);
            lowest.Add(MathF.Min(top.Y, foot.Y));
        }

        lowest.TakeLast(200).Min().ShouldBeLessThan(-0.2f);
        (lowest.TakeLast(200).Max() - lowest.TakeLast(200).Min()).ShouldBeGreaterThan(0.15f);
        Show(view, new PlayerState { Weapon = WeaponId.Knife }, 20);
        view.BladeTip.DistanceTo(Bone(view, BodyBone.RightHand).GlobalPosition).ShouldBe(smith.KnifeLength, 0.12f);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A hero who talks to somebody stands at ease, tool and all, instead of ready for a fight.</summary>
    [Test]
    public void AHeroTalksAtEase()
    {
        foreach (WeaponId weapon in new[] { WeaponId.Bare, WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            PlayerView ready = Hero();
            Show(ready, new PlayerState { Weapon = weapon }, 40);
            PlayerView talking = Hero();
            Show(talking, new PlayerState { Weapon = weapon, Action = PlayerAction.Talk }, 40);
            (Bone(talking, BodyBone.Head).GlobalPosition.Y - Bone(ready, BodyBone.Head).GlobalPosition.Y).ShouldBeGreaterThan(weapon == WeaponId.Bare ? -0.01f : 0.02f, weapon.ToString());
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A weapon that is met by a guard comes up for a moment and goes back to where it was, on a foe with a tool in both hands as on one with a blade in each.</summary>
    [Test]
    public void AParryIsShown()
    {
        foreach (EnemyKind kind in new[] { EnemyKind.Cas, EnemyKind.Vell, EnemyKind.Outsider, EnemyKind.Tipper })
        {
            EnemyView view = Views.Enemy(kind);
            Stage.AddChild(view);
            EnemyState state = new() { Kind = kind, Action = EnemyAction.Roam, ActionEnd = 9999, Health = 5, MaxHealth = 10 };
            Node3D hand = Below(view).OfType<Node3D>().First(node => node.Name == nameof(BodyBone.RightHand));
            int tick = 0;
            Vector3 rest = After(60);
            view.Ward();
            float farthest = 0;

            for (int step = 0; step < 20; step++)
            {
                farthest = MathF.Max(farthest, After(1).DistanceTo(rest));
            }

            farthest.ShouldBeGreaterThan(0.12f, kind.ToString());
            After(80).DistanceTo(rest).ShouldBeLessThan(0.05f, kind.ToString());

            Vector3 After(int ticks)
            {
                for (int step = 0; step < ticks; step++)
                {
                    view.Show(state, Vector3.Zero, 0, tick++, frame);
                }

                return hand.GlobalPosition;
            }
        }

        watch.Found.ShouldBeEmpty();
    }

    private PlayerView Hero()
    {
        PlayerView view = Views.Player(true);
        Stage.AddChild(view);
        return view;
    }

    private void Show(PlayerView view, PlayerState state, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            view.Show(state, Vector3.Zero, 0, tick, wardrobe.Starter, "", frame);
        }
    }

    // How strongly what a hero holds is lit.
    private float Glow(PlayerView view)
        => Below(view).OfType<MeshInstance3D>().Where(part => part is not BladeTrail).Max(part => part.GetInstanceShaderParameter("flash").AsColor().A);

    private IEnumerable<Node> Below(Node node)
        => node.GetChildren().Where(child => !child.IsQueuedForDeletion()).SelectMany(Below).Prepend(node);

    private Node3D Bone(PlayerView view, BodyBone bone)
        => Below(view).OfType<Node3D>().First(node => node.Name == bone.ToString());
}
