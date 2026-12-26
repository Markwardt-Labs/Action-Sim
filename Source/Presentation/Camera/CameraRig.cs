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
    private readonly float body = 0.24f;
    private readonly float talkFov = 40;
    private readonly float nearest = 0.3f;
    private readonly float lift = 0.7f;
    private readonly float indoors = 2.6f;
    private readonly float arm = 1.9f;

    // Where to sit at a talk, the best place first: how far behind the player, how far aside and how far above the heads. The last ones are before the face of somebody who looks away from the player, counted from there.
    private readonly (float Behind, float Aside, float Above)[] seats = [(1.7f, 1.1f, 0.3f), (1.15f, 1, 0.3f), (1.5f, 0.8f, 0.95f), (0.5f, 1.5f, 0.25f), (-0.35f, 0.4f, 0.12f), (-2.1f, 1.2f, 0.1f), (-1.5f, 0.8f, 0.3f)];
    private readonly int fronts = 2;
    private Vector3 pivot;
    private float elevation = 0.3f;
    private float trauma;
    private float reach = 6.3f;
    private float room = 1;
    private float talk;
    private int seat;
    private Vector3 talkEye;
    private Vector3 talkLook;
    private bool isPlaced;
    private float heading;
    private int end = 1;
    private Vector3? inner;

    /// <summary>The camera itself.</summary>
    public Camera3D Lens { get; }

    /// <summary>The direction the camera looks along over the ground, as a yaw.</summary>
    public float Yaw { get; private set; }

    /// <summary>What the camera is on, with how wide that is as the fourth number, or a width of zero while it goes its own way.</summary>
    public Vector4 Focus { get; private set; }

    /// <summary>What the camera must not look through, or null in the open.</summary>
    public Ground? Ground { get; set; }

    /// <summary>The room the camera has to stay inside of, or null for none.</summary>
    public Aabb? Room { get; set; }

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
        Yaw = heading = yaw;
        inner = null;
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
            Place(feet, isPlaced ? heading : yaw);
        }

        Vector3 goal = feet + new Vector3(0, head, 0);
        float near = 1 - MathF.Exp(-16 * delta);
        float slow = 1 - MathF.Exp(-7 * delta);
        pivot = new Vector3(Mathf.Lerp(pivot.X, goal.X, near), Mathf.Lerp(pivot.Y, goal.Y, slow), Mathf.Lerp(pivot.Z, goal.Z, near));
        float turn = Input.GetActionStrength(keys.LookRight) - Input.GetActionStrength(keys.LookLeft);
        float tilt = Input.GetActionStrength(keys.LookDown) - Input.GetActionStrength(keys.LookUp);
        heading = Heading.Wrap(heading - (turn * 2.9f * settings.Sensitivity * delta));
        elevation += tilt * 1.9f * settings.Sensitivity * delta * (settings.InvertsLook ? -1 : 1);
        float wanted = Room is null ? distance : indoors;
        Vector3 focus = pivot + new Vector3(0, 0.2f, 0);

        if (target is { } locked)
        {
            Vector3 away = Heading.Flat(locked - pivot);
            float gap = away.Length();

            if (gap > 0.6f && MathF.Abs(turn) < 0.2f)
            {
                heading = Heading.Wrap(heading + (Heading.Wrap(Heading.Of(away) - heading) * (1 - MathF.Exp(-4.5f * delta))));
            }

            float level = Math.Clamp(0.3f - ((locked.Y - pivot.Y) * 0.07f), 0.08f, 0.6f);
            elevation += (level - elevation) * (1 - MathF.Exp(-2.5f * delta)) * (MathF.Abs(tilt) < 0.2f ? 1 : 0);
            wanted += Room is null ? Math.Clamp(gap * 0.14f, 0, 3.2f) : 0;
            focus += (locked - pivot) * 0.18f;
        }

        elevation = Math.Clamp(elevation, lowest, highest);
        reach += (wanted - reach) * (1 - MathF.Exp(-4 * delta));
        trauma = MathF.Max(0, trauma - (delta * 1.7f));
        float shake = trauma * trauma * 0.42f;
        Vector3 jolt = new Vector3(Noise(), Noise(), Noise()) * shake;
        Vector3 back = (-Heading.Forward(heading) * MathF.Cos(elevation)) + new Vector3(0, MathF.Sin(elevation), 0);
        Vector3 place = pivot + (back * reach);
        Yaw = heading;

        if (Room is { } walls)
        {
            place = Within(walls, place, delta);
            Yaw = Heading.Of(focus - place);
        }
        else if (Ground is null)
        {
            place = place with { Y = MathF.Max(place.Y, 0.35f) };
        }
        else
        {
            // It comes in at once when something is in the way, and goes back out without haste.
            float free = Ground.Sight(pivot, place, body);
            room = free < room ? free : MathF.Min(free, room + (1.6f * delta));

            // It never comes so near that the player hides everything else: from there on it looks through what is in the way, and down from a little higher.
            place = pivot.Lerp(place, MathF.Max(room, nearest)) + new Vector3(0, (1 - room) * lift, 0);
        }

        talk = MathF.Max(0, talk - (delta * 2.6f));
        float share = talk * talk * (3 - (2 * talk));
        Vector3 eye = place.Lerp(talkEye, share) + jolt;
        Lens.LookAtFromPosition(eye, focus.Lerp(talkLook, share) + (jolt * 0.5f), Vector3.Up);
        Lens.Fov = Mathf.Lerp(restFov + (shake * 9), talkFov, share);
        Vector3 seen = pivot.Lerp(talkLook, share);
        Focus = new Vector4(seen.X, seen.Y, seen.Z, Mathf.Lerp(0.8f, 1.2f, share));
    }

    /// <summary>Looks at two who speak with each other, from beside them. Called after <see cref="Follow"/>, for as long as they do.</summary>
    /// <param name="self">The feet of the player.</param>
    /// <param name="other">The head of the other.</param>
    /// <param name="facing">Where the other faces, as a yaw, or null for one who turns to the player.</param>
    /// <param name="delta">The seconds since the last frame.</param>
    public void Attend(Vector3 self, Vector3 other, float? facing, float delta)
    {
        Vector3 own = self + new Vector3(0, head + 0.05f, 0);
        Vector3 way = Heading.Flat(other - own);

        if (way.LengthSquared() < 0.01f)
        {
            return;
        }

        float gap = way.Length();
        way /= gap;
        Vector3 aside = way.Cross(Vector3.Up);
        Vector3 look = own.Lerp(other, 0.68f) - new Vector3(0, 0.12f, 0);

        if (talk <= 0)
        {
            // It stays on the side it is on already, unless there is no room.
            int side = aside.Dot(Lens.GlobalPosition - own) < 0 ? 1 : 0;
            int first = facing is { } turned && Heading.Forward(turned).Dot(way) > 0.35f ? (seats.Length - fronts) * 2 : 0;
            seat = Enumerable.Range(first, (seats.Length * 2) - first).Concat(Enumerable.Range(0, (seats.Length - fronts) * 2)).Select(number => number ^ side).First(number => number / 2 == seats.Length - fronts - 1 || IsFree(own, other, Seat(own, way, aside, gap, number)));
        }

        Vector3 eye = Seat(own, way, aside, gap, seat);
        eye = Room is { } walls ? eye.Clamp(walls.Position, walls.End) : eye;

        // Where no seat is free, it comes as near as it has to.
        eye = Ground is null || Room is not null ? eye : own.Lerp(eye, MathF.Max(Ground.Sight(own, eye, body), 0.3f));
        float ease = talk <= 0 ? 1 : 1 - MathF.Exp(-5 * delta);
        talkEye = talkEye.Lerp(eye, ease);
        talkLook = talkLook.Lerp(look, ease);
        talk = MathF.Min(1, talk + (delta * 4.6f));
    }

    /// <summary>Takes a place on a course of its own, whatever the player does.</summary>
    /// <param name="key">Where to be and what to look at.</param>
    public void Take(ShotKey key)
    {
        talk = 0;
        Lens.LookAtFromPosition(key.Eye, key.Look, Vector3.Up);
        Lens.Fov = key.Angle;
        Focus = Vector4.Zero;
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsLooking && @event is InputEventMouseMotion motion)
        {
            // The movement on the screen is taken rather than the one in the picture, which the stretching of a larger or smaller window would speed up or slow down.
            Vector2 moved = motion.ScreenRelative;
            heading = Heading.Wrap(heading - (moved.X * 0.0027f * settings.Sensitivity));
            elevation = Math.Clamp(elevation + (moved.Y * 0.0022f * settings.Sensitivity * (settings.InvertsLook ? -1 : 1)), lowest, highest);
        }
    }

    // Between walls it comes nearer, and where that would be too near it moves off along the longer way of the room, to the end it is nearer to already. What the player steers by is then where it truly looks.
    private Vector3 Within(Aabb walls, Vector3 place, float delta)
    {
        Vector3 along = walls.Size.X > walls.Size.Z ? Vector3.Right : Vector3.Back;
        Vector3 eye = place.Clamp(walls.Position, walls.End);
        float lean = (eye - pivot).Dot(along);
        float aside = MathF.Abs((eye - pivot).Dot(along.Cross(Vector3.Up)));
        end = MathF.Abs(lean) > 0.35f ? MathF.Sign(lean) : end;

        if ((lean * lean) + (aside * aside) < arm * arm)
        {
            float far = MathF.Sqrt((arm * arm) - (aside * aside));
            float here = pivot.Dot(along);
            end = here + (end * far) > walls.End.Dot(along) ? -1 : here + (end * far) < walls.Position.Dot(along) ? 1 : end;
            eye += along * ((end * far) - lean);
        }

        // It is kept as what it is off the player, so that it glides around them and still comes along at once.
        inner = inner is { } last ? last.Lerp(eye - pivot, 1 - MathF.Exp(-9 * delta)) : eye - pivot;
        return (pivot + inner.Value).Clamp(walls.Position, walls.End);
    }

    // Every seat is there twice, once on each side.
    private Vector3 Seat(Vector3 own, Vector3 way, Vector3 aside, float gap, int number)
        => own + (way * (number / 2 < seats.Length - fronts ? -seats[number / 2].Behind : gap - seats[number / 2].Behind)) + (aside * (number % 2 == 0 ? 1 : -1) * (seats[number / 2].Aside + MathF.Min(gap * 0.2f, 1.2f))) + new Vector3(0, seats[number / 2].Above, 0);

    private bool IsFree(Vector3 own, Vector3 other, Vector3 eye)
        => (Room is not { } walls || walls.HasPoint(eye)) && (Ground is null || (Ground.Sight(own, eye, body) >= 1 && Ground.Sight(other, eye, body * 0.5f) >= 1));

    private float Noise()
        => ((float)random.NextDouble() * 2) - 1;
}
