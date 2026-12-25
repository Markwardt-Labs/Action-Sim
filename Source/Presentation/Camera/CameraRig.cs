namespace Markwardt.ActionSim;

/// <summary>
/// The camera that follows the player from behind. The mouse or the right stick turns it; while a target is locked on to, it
/// swings round by itself to keep the target ahead.
/// </summary>
internal sealed partial class CameraRig : Node3D
{
    /// <summary>Builds the camera.</summary>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    public CameraRig(IInputBindings keys, ISettingsStore settings)
    {
        this.keys = keys;
        this.settings = settings;
        Lens = new Camera3D { Fov = restFov, Near = 0.1f, Far = 700, Current = true };
        AddChild(Lens);
    }

    private readonly IInputBindings keys;
    private readonly ISettingsStore settings;
    private readonly Random random = new(11);
    private readonly float restFov = 54;
    private readonly float distance = 6.3f;
    private readonly float lowest = -0.3f;
    private readonly float highest = 1.2f;
    private readonly float head = 1.35f;
    private Vector3 pivot;
    private float elevation = 0.3f;
    private float trauma;
    private float reach = 6.3f;
    private bool isPlaced;

    /// <summary>The camera itself.</summary>
    public Camera3D Lens { get; }

    /// <summary>The direction the camera looks along over the ground, as a yaw.</summary>
    public float Yaw { get; private set; }

    /// <summary>Whether moving the mouse turns the camera.</summary>
    public bool IsLooking { get; set; }

    /// <summary>Shakes the camera.</summary>
    /// <param name="amount">How hard, where one is the hardest.</param>
    public void Shake(float amount)
        => trauma = MathF.Min(1, trauma + amount);

    /// <summary>Puts the camera behind someone at once.</summary>
    /// <param name="feet">Where they stand.</param>
    /// <param name="yaw">Where they face.</param>
    public void Place(Vector3 feet, float yaw)
    {
        pivot = feet + new Vector3(0, head, 0);
        Yaw = yaw;
        elevation = 0.3f;
        isPlaced = true;
    }

    /// <summary>Moves the camera along with the player.</summary>
    /// <param name="feet">Where the player stands.</param>
    /// <param name="yaw">Where the player faces.</param>
    /// <param name="target">The middle of what is locked on to, or null.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Follow(Vector3 feet, float yaw, Vector3? target, float delta)
    {
        if (!isPlaced || feet.DistanceTo(pivot) > 14)
        {
            Place(feet, isPlaced ? Yaw : yaw);
        }

        Vector3 goal = feet + new Vector3(0, head, 0);
        float near = 1 - MathF.Exp(-16 * delta);
        float slow = 1 - MathF.Exp(-7 * delta);
        pivot = new Vector3(Mathf.Lerp(pivot.X, goal.X, near), Mathf.Lerp(pivot.Y, goal.Y, slow), Mathf.Lerp(pivot.Z, goal.Z, near));
        float turn = Input.GetActionStrength(keys.LookRight) - Input.GetActionStrength(keys.LookLeft);
        float tilt = Input.GetActionStrength(keys.LookDown) - Input.GetActionStrength(keys.LookUp);
        Yaw = Heading.Wrap(Yaw - (turn * 2.9f * settings.Sensitivity * delta));
        elevation += tilt * 1.9f * settings.Sensitivity * delta * (settings.InvertsLook ? -1 : 1);
        float wanted = distance;
        Vector3 focus = pivot + new Vector3(0, 0.2f, 0);

        if (target is { } locked)
        {
            Vector3 away = Heading.Flat(locked - pivot);
            float gap = away.Length();

            if (gap > 0.6f && MathF.Abs(turn) < 0.2f)
            {
                Yaw = Heading.Wrap(Yaw + (Heading.Wrap(Heading.Of(away) - Yaw) * (1 - MathF.Exp(-4.5f * delta))));
            }

            float level = Math.Clamp(0.3f - ((locked.Y - pivot.Y) * 0.07f), 0.08f, 0.6f);
            elevation += (level - elevation) * (1 - MathF.Exp(-2.5f * delta)) * (MathF.Abs(tilt) < 0.2f ? 1 : 0);
            wanted += Math.Clamp(gap * 0.14f, 0, 3.2f);
            focus += (locked - pivot) * 0.18f;
        }

        elevation = Math.Clamp(elevation, lowest, highest);
        reach += (wanted - reach) * (1 - MathF.Exp(-4 * delta));
        trauma = MathF.Max(0, trauma - (delta * 1.7f));
        float shake = trauma * trauma * 0.42f;
        Vector3 jolt = new Vector3(Noise(), Noise(), Noise()) * shake;
        Vector3 back = (-Heading.Forward(Yaw) * MathF.Cos(elevation)) + new Vector3(0, MathF.Sin(elevation), 0);
        Vector3 place = pivot + (back * reach) + jolt;
        place = place with { Y = MathF.Max(place.Y, 0.35f) };
        Lens.LookAtFromPosition(place, focus + (jolt * 0.5f), Vector3.Up);
        Lens.Fov = restFov + (shake * 9);
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsLooking && @event is InputEventMouseMotion motion)
        {
            // The movement on the screen is taken rather than the one in the picture, which the stretching of a larger or smaller window would speed up or slow down.
            Vector2 moved = motion.ScreenRelative;
            Yaw = Heading.Wrap(Yaw - (moved.X * 0.0027f * settings.Sensitivity));
            elevation = Math.Clamp(elevation + (moved.Y * 0.0022f * settings.Sensitivity * (settings.InvertsLook ? -1 : 1)), lowest, highest);
        }
    }

    private float Noise()
        => ((float)random.NextDouble() * 2) - 1;
}
