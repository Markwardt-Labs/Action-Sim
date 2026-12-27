namespace Markwardt.LingeringSky;

/// <summary>One of the townsfolk in the world: a body dressed from the wardrobe, what it has in its hands, and how faint it has grown.</summary>
internal sealed partial class FolkView : Node3D
{
    /// <summary>Builds the person.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="clips">The animations.</param>
    /// <param name="look">Dresses the body.</param>
    /// <param name="person">Who it is.</param>
    public FolkView(IModelKit kit, IClipLibrary clips, IHeroLook look, FolkDefinition person)
    {
        this.kit = kit;
        this.look = look;
        Person = person;
        animator = new FolkAnimator(clips, person);
        trinkets = new Trinkets(kit);
        lids = new Eyelids((int)person.Who + 1);
        puppet = new Puppet(clips.Rig, kit) { Stillness = 0.8f };
        AddChild(puppet);
        AddChild(Hands);
        AddChild(load);
        AddChild(hanging);
        AddChild(pot);
    }

    private readonly IModelKit kit;
    private readonly IHeroLook look;
    private readonly FolkAnimator animator;
    private readonly Eyelids lids;
    private readonly Puppet puppet;
    private readonly Tinker things = new();
    private readonly Toolsmith tools = new();
    private readonly Trinkets trinkets;
    private readonly float farthest = 90;
    private readonly float distant = 45;
    private readonly int restedPictures = 3;
    private readonly float rise = 0.7f;
    private readonly Node3D load = new() { Name = "Load" };
    private readonly Node3D hanging = new() { Name = "Hanging" };
    private readonly Node3D pot = new() { Name = "Pot", Position = new Vector3(-0.42f, 0, 0.16f) };
    private PuppetGear? gear;
    private Node3D? fiddle;
    private (FolkThing Thing, Grip Grip)? worn;
    private Vector3 last;
    private Vector3 velocity;
    private Vector2 swing;
    private Vector2 swinging;
    private float owed;
    private int rested;
    private bool isPlaced;
    private bool isOrdered;
    private bool isMade;
    private float shown;

    /// <summary>Who it is.</summary>
    public FolkDefinition Person { get; }

    /// <summary>Where what the person carries in both arms is, for whoever hangs it there: between the hands, facing where the person does.</summary>
    public Node3D Hands { get; } = new() { Name = "Hands" };

    /// <summary>Whether the person is saying something at this moment, which moves the head and the hands with the words.</summary>
    public bool IsTalking { get; set; }

    /// <summary>Whether something carries the person along, so that no step of their own goes with the way they come.</summary>
    public bool IsRiding { get; set; }

    /// <summary>Whether the person is dressed on the spot, for pictures that must show it whole. Otherwise it is not seen until its look was built beside the game.</summary>
    public bool IsPrompt { get; init; }

    /// <summary>Whether the look may be ordered. The people who only live in the town wait until it is their turn, since there are too many of them to build at once.</summary>
    public bool IsDue { get; set; } = true;

    /// <summary>Whether the look has been ordered and is still being built.</summary>
    public bool IsAwaited => IsDue && !isMade && !IsDressed;

    /// <summary>Whether the person stays turned the way they are while they speak, because they sit, lie or are at work.</summary>
    public bool IsSettled { get; private set; }

    /// <summary>Whether the look is ready and worn.</summary>
    public bool IsDressed => gear is not null;

    /// <summary>The middle of the body.</summary>
    public Vector3 Chest => puppet.Bone(BodyBone.Chest).GlobalPosition;

    /// <summary>The top of the head, for what is written above it.</summary>
    public Vector3 Crown => puppet.Bone(BodyBone.Head).GlobalPosition + new Vector3(0, 0.34f * Person.Scale, 0);

    /// <summary>What the person has in the hands for what they are busy with.</summary>
    public FolkThing Thing => worn?.Thing ?? FolkThing.None;

    /// <summary>Shows the person as they are at this moment.</summary>
    /// <param name="state">What they are busy with.</param>
    /// <param name="position">Where their feet are, or the front edge of the seat on the ground.</param>
    /// <param name="yaw">Where they face.</param>
    /// <param name="focus">The place they look at, or null for none.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(FolkState state, Vector3 position, float yaw, Vector3? focus, float delta)
    {
        float faint = Math.Clamp(state.Faint / 100f, 0, 1);
        float away = GetViewport()?.GetCamera3D() is { } eye ? eye.GlobalPosition.DistanceTo(position) : 0;
        Visible = faint < 1 && away < farthest;
        FolkThing thing = animator.ThingOf(state);
        (FolkThing Thing, Grip Grip) wanted = (thing, GripOf(thing, state.Gesture));

        // Who cannot be seen yet is only ordered, once, so that nobody in sight waits longer for it.
        if (IsDue && worn != wanted && (Visible || !isOrdered || (Person.Who.IsResident && !isMade)))
        {
            isOrdered = true;
            isMade = IsPrompt || IsReady(thing);

            if (isMade && Visible)
            {
                worn = wanted;
                Dress(thing, wanted.Grip);
            }
        }

        if (!isPlaced || position.DistanceTo(last) > 5)
        {
            isPlaced = true;
            velocity = Vector3.Zero;
            puppet.Settle();
        }
        else if (delta > 0)
        {
            velocity = IsRiding ? Vector3.Zero : velocity.Lerp((position - last) / delta, 0.3f);
        }

        IsSettled = state.Gesture.IsSettled;
        last = position;
        Position = position;
        Rotation = new Vector3(0, yaw, 0);
        owed += delta;
        rested = away < distant ? 0 : (rested + 1) % restedPictures;

        // Whoever is far off moves in fewer pictures, and nobody holds a pose that is not seen.
        if (!Visible || rested != 0)
        {
            return;
        }

        delta = owed;
        owed = 0;
        Vector3? seen = focus is { } place ? ((new Transform3D(new Basis(Vector3.Up, yaw), position).AffineInverse() * place) / puppet.Scale) - puppet.Rise : null;
        animator.Update(state, Heading.Flat(velocity).Length(), seen, IsTalking, delta);
        gear?.Slide(animator.Slide);
        puppet.Apply(animator.Pose, 1 - animator.Both);
        puppet.Sway(delta);
        Hands.Transform = load.Transform = puppet.Transform * puppet.Between();
        fiddle?.Transform = new Transform3D(animator.Fiddle.Basis.Scaled(Vector3.One * puppet.Scale.Y), puppet.Transform * (animator.Fiddle.Origin + puppet.Rise));
        Hang(delta);

        if (gear is { } face)
        {
            lids.Update(puppet, face, state.Gesture == FolkGesture.Lie, delta);
        }

        // Whoever is dressed only now, in the sight of a player, is not there from one picture to the next.
        shown = IsPrompt || !Person.Who.IsResident ? 1 : gear is null ? 0 : MathF.Min(shown + (delta / rise), 1);
        puppet.Pale(MathF.Max(faint, 1 - shown));
    }

    private bool IsReady(FolkThing thing)
    {
        bool isReady = look.Prepare(Person.Look);

        foreach (PaintedModel model in Models(thing).Concat(trinkets.Of(Person).Select(trinket => trinket.Model)))
        {
            model.Prepare();
            isReady &= model.IsReady;
        }

        return isReady;
    }

    private Grip GripOf(FolkThing thing, FolkGesture gesture)
        => thing switch
        {
            FolkThing.None when gesture == FolkGesture.Climb => Grip.Both,
            FolkThing.None or FolkThing.Basket or FolkThing.Tray or FolkThing.Letter => Grip.None,
            FolkThing.Broom or FolkThing.Fiddle => Grip.Both,
            _ => Grip.Right
        };

    private void Dress(FolkThing thing, Grip grip)
    {
        PuppetGear face = look.Wear(puppet, Person.Look, grip);
        puppet.Scale *= new Vector3(Person.Breadth, 1, Person.Breadth) * Person.Scale;
        animator.Measure(puppet);
        lids.Open();
        fiddle = null;
        Node3D? held = null;
        PaintedModel[] models = [.. Models(thing)];

        switch (thing)
        {
            case FolkThing.None:
                break;

            case FolkThing.Basket or FolkThing.Tray or FolkThing.Letter:
                puppet.Hang(load, models[0]);
                break;

            case FolkThing.Lantern:
                puppet.Hang(hanging, models[0]);
                break;

            case FolkThing.Fiddle:
                fiddle = new Node3D { Name = "Fiddle" };
                AddChild(fiddle);
                puppet.Track(fiddle);
                puppet.Hang(fiddle, models[0]);
                held = look.Hand(puppet, -1);
                puppet.Hang(held, models[1]);
                break;

            default:
                held = look.Hand(puppet, -1);
                puppet.Hang(held, models[0]);
                break;
        }

        if (thing == FolkThing.TarBrush)
        {
            puppet.Hang(pot, models[1]);
        }

        trinkets.Hang(puppet, Person);
        gear = new PuppetGear(held, null, 0, Colors.White, null, face.Face, face.Blink);
    }

    private IEnumerable<PaintedModel> Models(FolkThing thing)
        => thing switch
        {
            FolkThing.Broom => [kit.Painted("Broom", things.Broom)],
            FolkThing.OilCan => [kit.Painted("OilCan", things.OilCan)],
            FolkThing.TarBrush => [kit.Painted("TarBrush", things.TarBrush), kit.Painted("TarPot", things.TarPot)],
            FolkThing.Basket => [kit.Painted("Basket", things.Basket)],
            FolkThing.Tray => [kit.Painted("Tray", things.Tray)],
            FolkThing.Lantern => [kit.Painted("Lantern", things.Lantern)],
            FolkThing.Fiddle => [kit.Painted("Fiddle", things.Fiddle), kit.Painted("Bow", things.Bow)],
            FolkThing.Pole => [kit.Painted("PuntPole", tools.Pole, 1024)],
            FolkThing.Whistle => [kit.Painted("Whistle", things.Whistle)],
            FolkThing.Spanner => [kit.Painted("Spanner", things.Spanner)],
            FolkThing.Trowel => [kit.Painted("Trowel", things.Trowel)],
            FolkThing.Letter => [kit.Painted("Letter", things.Letter)],
            _ => []
        };

    // A lantern hangs down from the hand and swings behind it.
    private void Hang(float delta)
    {
        Vector3 hand = puppet.Transform * puppet.Grip(-1);
        Vector2 pull = new(-velocity.X, -velocity.Z);
        pull = pull.Rotated(Rotation.Y) * 0.09f;
        float step = MathF.Min(delta, 0.05f);
        swinging += ((pull - swing) * 42 * step) - (swinging * MathF.Min(2.6f * step, 1));
        swing += swinging * step;
        hanging.Transform = new Transform3D(new Basis(new Quaternion(Vector3.Back, Math.Clamp(-swing.X, -0.5f, 0.5f)) * new Quaternion(Vector3.Right, Math.Clamp(swing.Y, -0.5f, 0.5f))).Scaled(Vector3.One * Person.Scale), hand);
    }
}
