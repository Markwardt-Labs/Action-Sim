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
        label = new Label3D
        {
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            FontSize = 44,
            PixelSize = 0.0052f,
            OutlineSize = 12,
            OutlineModulate = new Color(0.05f, 0.04f, 0.12f),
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
    private readonly float blinkSeconds = 0.13f;
    private PuppetGear? gear;
    private BladeTrail? trail;
    private BladeTrail? offTrail;
    private (Appearance? Look, FormId Form) worn;
    private Appearance? ordered;
    private Vector3 last;
    private Vector3 velocity;
    private float clock;
    private float hurt;
    private float shield;
    private float blinkIn = 2;
    private int blinks;
    private bool wasAlive = true;
    private bool isPlaced;
    private bool hasShutEyes;

    /// <summary>Whether the hero is dressed on the spot, for pictures that must show it whole. Otherwise a look is built beside the game, and until it is ready the hero wears the last one, or is not seen at all when it is the first.</summary>
    public bool IsPrompt { get; init; }

    /// <summary>The color the hero's blade leaves in the air.</summary>
    public Color Edge => gear?.Edge ?? Colors.White;

    /// <summary>The color the hero's player is known by.</summary>
    public Color Tint { get; private set; } = Colors.White;

    /// <summary>The middle of the body.</summary>
    public Vector3 Chest => GlobalPosition + new Vector3(0, 0.95f, 0);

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

        if (worn != (appearance, state.Form) && (IsPrompt || IsReady(appearance)))
        {
            worn = (appearance, state.Form);
            Dress(appearance, state.Form);
        }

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
        animator.Update(state, tick, pace, velocity.Y, delta);
        puppet.Apply(animator.Pose);
        puppet.Swing(animator.Turn, animator.Lift);
        puppet.Sway(delta);

        if (gear is not null)
        {
            Trace(trail, gear.Blade, animator.IsSlashing, delta);
            Trace(offTrail, gear.OffBlade, animator.IsOffSlashing, delta);
            Blink(state, delta);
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
        label.Visible = name.Length > 0 && state.IsAlive && gear is not null;
        label.Text = name;
        label.Modulate = Tint.Lightened(0.45f);
    }

    /// <summary>Lights the hero up for a moment, for a blow that landed on it.</summary>
    public void Hurt()
        => hurt = 1;

    // One look is built after the other, so that a player who leafs through many of them only waits for the one they stop at.
    private bool IsReady(Appearance appearance)
    {
        if (ordered is null || look.Prepare(ordered))
        {
            ordered = appearance;
        }

        return ordered == appearance && look.Prepare(appearance);
    }

    // The eyes shut for a moment every few seconds, and stay shut while the hero is hurt or down.
    private void Blink(PlayerState state, float delta)
    {
        blinkIn -= delta;

        if (blinkIn < -blinkSeconds)
        {
            blinkIn = 1.8f + (3.4f * Mathf.PosMod(++blinks * 0.618034f, 1));
        }

        bool shuts = blinkIn < 0 || !state.IsAlive || state.Action is PlayerAction.Flinch or PlayerAction.Tumble or PlayerAction.Down;

        if (shuts != hasShutEyes && gear is { Face: { } open, Blink: { } shut })
        {
            hasShutEyes = shuts;
            puppet.Paint("paint", shuts ? shut : open);
        }
    }

    private void Dress(Appearance appearance, FormId form)
    {
        gear = look.Dress(puppet, appearance, form);
        Tint = wardrobe.Tint(appearance);
        hasShutEyes = false;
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
            streak.Feed(blade.GlobalTransform * new Vector3(0, 0.25f, 0), blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0), isCutting, delta);
        }
    }
}
