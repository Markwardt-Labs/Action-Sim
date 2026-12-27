namespace Markwardt.ActionSim;

/// <summary>A hero in the world: the puppet, its blades and their streaks, and the name above its head.</summary>
internal sealed partial class PlayerView : Node3D
{
    /// <summary>Builds the hero.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="clips">The animations.</param>
    /// <param name="arts">How moves are shown.</param>
    /// <param name="content">The game content.</param>
    /// <param name="look">The look of the hero.</param>
    /// <param name="wardrobe">What players pick their looks from.</param>
    public PlayerView(IModelKit kit, IClipLibrary clips, IMoveArtBook arts, IGameContent content, IHeroLook look, IWardrobe wardrobe)
    {
        this.kit = kit;
        this.look = look;
        this.wardrobe = wardrobe;
        animator = new HeroAnimator(clips, arts, content);
        puppet = new Puppet(clips.Rig, kit);
        AddChild(puppet);
        AddChild(Hands);
        label = new Label3D
        {
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            FontSize = 44,
            PixelSize = 0.0052f,
            OutlineSize = 12,
            OutlineModulate = outline,
            Position = new Vector3(0, 2.05f, 0),
            NoDepthTest = true,
            FixedSize = false,
            Visible = false
        };
        AddChild(label);
    }

    private readonly IModelKit kit;
    private readonly IHeroLook look;
    private readonly IWardrobe wardrobe;
    private readonly HeroAnimator animator;
    private readonly Puppet puppet;
    private readonly Label3D label;
    private readonly Eyelids lids = new();
    private readonly Color outline = new(0.05f, 0.04f, 0.12f);
    private readonly float floating = 0.03f;
    private readonly float ringSize = 0.72f;
    private readonly float steepness = 0.05f;
    private readonly float steepest = 0.2f;
    private PuppetGear? gear;
    private BladeTrail? trail;
    private BladeTrail? offTrail;
    private GroundRing? ring;
    private (Appearance? Look, FormId Form, WeaponId Weapon, bool IsEating) worn;
    private Appearance? ordered;
    private Vector3 last;
    private Vector3 velocity;
    private float clock;
    private float hurt;
    private float shield;
    private float bank;
    private float facing;
    private bool wasAlive = true;
    private bool isPlaced;
    private bool isKindled;

    /// <summary>Where what the hero carries in both arms is, for whoever hangs it there: between the hands, facing where the hero does.</summary>
    public Node3D Hands { get; } = new() { Name = "Hands" };

    /// <summary>Whether the look is ready and worn.</summary>
    public bool IsDressed => gear is not null;

    /// <summary>How far a swing that is held back has built up, from zero to one.</summary>
    public float Charge => animator.Charge;

    /// <summary>Whether the hero is dressed on the spot, for pictures that must show it whole. Otherwise a look is built beside the game, and until it is ready the hero wears the last one, or is not seen at all when it is the first.</summary>
    public bool IsPrompt { get; init; }

    /// <summary>Whether the hero stands at ease from the start, as on a page of a menu, instead of being on guard for a moment first.</summary>
    public bool IsAtEase
    {
        get => animator.IsAtEase;
        set => animator.IsAtEase = value;
    }

    /// <summary>What the hero does while somebody speaks.</summary>
    public HeroPart Part { get; set; }

    /// <summary>The color the hero's blade leaves in the air.</summary>
    public Color Edge => gear?.Edge ?? Colors.White;

    /// <summary>The color the hero's player is known by.</summary>
    public Color Tint { get; private set; } = Colors.White;

    /// <summary>The color of the team the hero fights for, which its name and a ring at its feet are shown in, or null for none.</summary>
    public Color? Badge { get; set; }

    /// <summary>How well the name can be read, from not at all at zero to one, since the names of a crowd would hide it.</summary>
    public float Closeness { get; set; } = 1;

    /// <summary>The middle of the body.</summary>
    public Vector3 Chest => GlobalPosition + new Vector3(0, 0.95f, 0);

    /// <summary>The top of the head, for what is said or thought above it.</summary>
    public Vector3 Crown => puppet.Bone(BodyBone.Head).GlobalPosition + new Vector3(0, 0.34f, 0);

    /// <summary>Where the point of the blade is, or the hand when there is none.</summary>
    public Vector3 BladeTip => gear?.Blade is { } blade ? blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0) : puppet.Bone(BodyBone.RightHand).GlobalPosition;

    /// <summary>Where the blade in the right hand is, which runs along its own Y axis from the hand, or where the hand is when it is empty.</summary>
    public Transform3D Blade => (gear?.Blade ?? puppet.Bone(BodyBone.RightHand)).GlobalTransform;

    /// <summary>Where the hand that casts is.</summary>
    public Vector3 CastHand => puppet.Bone(BodyBone.LeftHand).GlobalPosition;

    /// <summary>Shows the hero as it is at this moment.</summary>
    /// <param name="state">What the hero does.</param>
    /// <param name="position">Where its feet are.</param>
    /// <param name="yaw">Where it faces.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="appearance">What the player chose to look like.</param>
    /// <param name="name">The name of the player, or nothing to show none.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(PlayerState state, Vector3 position, float yaw, double tick, Appearance appearance, string name, float delta)
    {
        clock += delta;
        animator.Part = Part with { Look = Part.Look is { } seen ? ((new Transform3D(new Basis(Vector3.Up, yaw), position).AffineInverse() * seen) / puppet.Scale) - puppet.Rise : null };
        (Appearance Look, FormId Form, WeaponId Weapon, bool IsEating) wanted = (appearance, state.Form, animator.Held(state), animator.IsEating(state));

        if (worn != wanted && (IsPrompt || IsReady(appearance)))
        {
            worn = wanted;
            Dress(wanted.Look, wanted.Form, wanted.Weapon, wanted.IsEating);
        }

        Vector3 step = isPlaced && delta > 0 ? Heading.Flat(position - last) : Vector3.Zero;

        if (!isPlaced || position.DistanceTo(last) > 5)
        {
            isPlaced = true;
            velocity = Vector3.Zero;
            trail?.Clear();
            offTrail?.Clear();
            puppet.Settle();
        }
        else if (delta > 0)
        {
            velocity = velocity.Lerp((position - last) / delta, 0.3f);
        }

        last = position;
        Position = position;
        Rotation = new Vector3(0, yaw, 0);
        float pace = Heading.Flat(velocity).Length();
        bank = delta > 0 ? Mathf.Lerp(bank, Math.Clamp(Heading.Wrap(yaw - facing) / delta * -steepness, -steepest, steepest), 1 - MathF.Exp(-9 * delta)) : bank;
        facing = yaw;
        animator.Bank = bank;
        animator.Jolt = MathF.Max(0, animator.Jolt - (delta * 4.5f));
        animator.Update(state, tick, pace, velocity.Y, delta, step.Length() > 0.01f ? Heading.Wrap(Heading.Of(step) - yaw) : 0);
        gear?.Slide(animator.Slide, state.Riding != 0);
        puppet.Apply(animator.Pose, 1 - animator.Both);
        puppet.Swing(animator.Turn, animator.Lift);
        puppet.Sway(delta);
        Hands.Transform = puppet.Transform * puppet.Between();

        if (gear is not null)
        {
            Trace(trail, gear.Blade, animator.IsSlashing, delta);
            Trace(offTrail, gear.OffBlade, animator.IsOffSlashing, delta);
            lids.Update(puppet, gear, !state.IsAlive || state.Action is PlayerAction.Flinch or PlayerAction.Tumble or PlayerAction.Down, delta);
        }

        if (state.IsAlive && !wasAlive)
        {
            shield = Tuning.RespawnSafeTicks * SimTime.Delta;
        }

        wasAlive = state.IsAlive;
        hurt = MathF.Max(0, hurt - (delta * 5));
        shield = MathF.Max(0, shield - delta);
        float fallen = state.IsAlive ? 1 : Mathf.Lerp(1, 0.4f, Math.Clamp((float)(tick - state.ActionStart) / 40, 0, 1));
        puppet.Fade(shield > 0 ? 0.55f + (0.35f * MathF.Sin(clock * 22)) : fallen);
        puppet.Flash(hurt > 0 ? new Color(1, 0.5f, 0.4f, hurt * 0.65f) : state.Form == FormId.Ember ? new Color(1, 0.4f, 0.1f, 0.2f) : state.Form == FormId.Tide ? new Color(0.2f, 0.7f, 1, 0.2f) : default);
        Kindle(animator.Charge);
        label.Visible = name.Length > 0 && state.IsAlive && gear is not null && Closeness > 0.02f;
        label.Text = name;
        label.Modulate = (Badge?.Lightened(0.25f) ?? Tint.Lightened(0.45f)) with { A = Closeness };
        label.OutlineModulate = outline with { A = Closeness };
        Mark(state.IsAlive ? Badge : null);
    }

    /// <summary>Lights the hero up for a moment, for a blow that landed on it.</summary>
    public void Hurt()
        => hurt = 1;

    /// <summary>Drives the hero's guard back for a moment, for a blow that it took.</summary>
    public void Jolt()
        => animator.Jolt = 1;

    // The ring at the feet in the color of the team, which only a hero who is in one ever needs.
    private void Mark(Color? badge)
    {
        if (ring is null && badge is not null)
        {
            ring = new GroundRing(kit);
            AddChild(ring);
        }

        if (ring is not null)
        {
            ring.Position = new Vector3(0, floating - Position.Y, 0);
            ring.Shine(badge ?? Colors.White, ringSize, 0.66f, badge is null ? 0 : 0.75f);
        }
    }

    // One look is built after the other, so that a player who leafs through many of them only waits for the one they stop at.
    private bool IsReady(Appearance appearance)
    {
        if (ordered is null || look.Prepare(ordered))
        {
            ordered = appearance;
        }

        return ordered == appearance && look.Prepare(appearance);
    }

    // What builds up in a swing that is held back glows in the tool, brighter and quicker the closer it is to breaking loose.
    private void Kindle(float charge)
    {
        if ((charge > 0 || isKindled) && gear?.Blade is { } blade)
        {
            isKindled = charge > 0;
            float beat = 0.5f + (0.5f * MathF.Sin(clock * (10 + (24 * charge))));
            Color glow = new Color(1, 0.62f, 0.22f).Lerp(new Color(1, 0.86f, 0.5f), charge) with { A = charge <= 0 ? 0 : charge * (charge >= 1 ? 0.36f + (0.24f * beat) : 0.24f + (0.16f * beat)) };

            foreach (GeometryInstance3D part in blade.GetChildren().OfType<GeometryInstance3D>())
            {
                part.SetInstanceShaderParameter("flash", glow);
            }
        }
    }

    private void Dress(Appearance appearance, FormId form, WeaponId weapon, bool isEating)
    {
        gear = look.Dress(puppet, appearance, form, weapon, isEating);
        animator.Measure(puppet);
        isKindled = false;
        Tint = wardrobe.Tint(appearance);
        lids.Open();
        trail?.QueueFree();
        offTrail?.QueueFree();
        trail = gear.Blade is null ? null : new BladeTrail(kit, gear.Edge);
        offTrail = gear.OffBlade is null ? null : new BladeTrail(kit, gear.Edge);

        if (trail is not null)
        {
            AddChild(trail);
        }

        if (offTrail is not null)
        {
            AddChild(offTrail);
        }
    }

    private void Trace(BladeTrail? streak, Node3D? blade, bool isCutting, float delta)
    {
        if (streak is not null && blade is not null && gear is not null)
        {
            streak.Feed(blade.GlobalTransform * new Vector3(0, gear.BladeFoot, 0), blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0), isCutting, delta);
        }
    }
}
