namespace Markwardt.LingeringSky;

/// <summary>Where the heroes of a party stand while they are made: the own one in front, those of friends a step behind it, seen by a camera of its own.</summary>
internal sealed partial class FittingRoom : Node3D
{
    /// <summary>Builds the place.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="arena">The arena it is in.</param>
    public FittingRoom(IModelKit kit, IWorldViews views, ArenaDefinition arena)
    {
        this.views = views;
        Atmosphere air = views.Dusk();
        AddChild(air);
        AddChild(new ArenaView(kit, arena));

        // The sky of a story that is under way already is still there, and the camera would see that one.
        Lens = new Camera3D { Fov = 40, Environment = air.Environment };
        AddChild(Lens);
    }

    private readonly IWorldViews views;
    private readonly Dictionary<int, PlayerView> heroes = [];
    private readonly PlayerState standing = new() { Weapon = WeaponId.Bare };
    private readonly float angle = 0.5f;
    private float clock;
    private float distance = 4.6f;
    private float level = 0.95f;
    private float spin;
    private float swing = 1;

    /// <summary>The camera.</summary>
    public Camera3D Lens { get; }

    /// <summary>The heroes that are shown, by player.</summary>
    public IReadOnlyDictionary<int, PlayerView> Heroes => heroes;

    private float Swung => swing * MathF.Sin(clock * 0.7f) * 0.75f;

    /// <summary>Turns the own hero, which stops turning by itself.</summary>
    /// <param name="by">How far, in radians.</param>
    public void Turn(float by)
    {
        // It goes on from where it has turned to by itself.
        spin = Heading.Wrap(spin + Swung + by);
        swing = 0;
    }

    /// <summary>Brings the picture up to date. To be called each frame.</summary>
    /// <param name="party">The players who are there, with what their heroes look like.</param>
    /// <param name="own">The player's own entity.</param>
    /// <param name="look">What the own hero looks like, which the host may not know of yet.</param>
    /// <param name="shot">What the camera is on.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(IReadOnlyDictionary<int, RosterName> party, int own, Appearance look, FittingShot shot, float delta)
    {
        clock += delta;
        float ease = 1 - MathF.Exp(-6 * delta);
        distance = Mathf.Lerp(distance, shot switch { FittingShot.Head => 1.8f, FittingShot.Body => 4.2f, _ => 5.4f }, ease);
        level = Mathf.Lerp(level, shot == FittingShot.Head ? 1.36f : 0.96f, ease);
        Vector3 back = new(MathF.Sin(angle), 0, MathF.Cos(angle));
        Vector3 right = new(back.Z, 0, -back.X);
        Vector3 eye = (back * distance) + new Vector3(0, level + (0.12f * distance), 0);

        // What is chosen covers the left half of the picture, so the hero stands in the middle of the other.
        Lens.LookAtFromPosition(eye - (right * 0.06f * distance), new Vector3(0, level, 0) - (right * 0.29f * distance), Vector3.Up);
        float turned = angle + 0.2f + spin + Swung;
        Stand(own, look, "", Vector3.Zero, turned, delta);
        int side = 1;

        foreach ((int id, RosterName friend) in party.Where(player => player.Key != own).OrderBy(player => player.Key))
        {
            Stand(id, friend.Look, friend.Name, (right * side * 1.02f) - (back * 0.95f), angle - (side * 0.12f), delta);
            side = -side;
        }

        foreach (int gone in heroes.Keys.Where(id => id != own && !party.ContainsKey(id)).ToArray())
        {
            heroes[gone].QueueFree();
            heroes.Remove(gone);
        }
    }

    private void Stand(int id, Appearance look, string name, Vector3 place, float yaw, float delta)
    {
        if (!heroes.TryGetValue(id, out PlayerView? hero))
        {
            hero = views.Player();
            heroes.Add(id, hero);
            AddChild(hero);
        }

        hero.Show(standing, place, yaw, (clock + id) * SimTime.TicksPerSecond, look, name, delta);
    }
}
