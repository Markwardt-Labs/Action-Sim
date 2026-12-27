namespace Markwardt.LingeringSky;

/// <summary>Finds the heads in the picture that bubbles belong to and that no bubble may cover.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed class BubbleSight(HudContext hud)
{
    private readonly float headSize = 0.17f;
    private readonly float headDrop = 0.17f;
    private readonly float smallest = 7;
    private readonly float farthest = 26;
    private readonly float inset = 6;

    /// <summary>Finds somebody of the story.</summary>
    /// <param name="who">Who.</param>
    /// <param name="picture">How large the picture is.</param>
    /// <returns>Where they are in it, or null when they are nowhere near.</returns>
    public BubbleAnchor? Of(Townsfolk who, Vector2 picture)
        => hud.World.Person(who) is { } person ? Of(person.Crown - new Vector3(0, headDrop, 0), picture) : null;

    /// <summary>Finds the player's own hero.</summary>
    /// <param name="picture">How large the picture is.</param>
    /// <returns>Where the hero is in it, or null when the hero is not shown.</returns>
    public BubbleAnchor? OfSelf(Vector2 picture)
        => hud.World.Player(hud.World.SelfId) is { Visible: true } hero ? Of(hero.Crown - new Vector3(0, headDrop, 0), picture) : null;

    /// <summary>Finds a head.</summary>
    /// <param name="head">The middle of it in the world.</param>
    /// <param name="picture">How large the picture is.</param>
    /// <returns>Where it is in the picture, or at which edge of it.</returns>
    public BubbleAnchor Of(Vector3 head, Vector2 picture)
    {
        Camera3D lens = hud.Camera.Lens;
        Vector3 seen = lens.GlobalTransform.AffineInverse() * head;
        float reach = picture.Y * 0.5f / MathF.Tan(Mathf.DegToRad(lens.Fov) * 0.5f);
        Vector2 middle = picture * 0.5f;

        if (seen.Z < -0.05f)
        {
            Vector2 place = middle + (new Vector2(seen.X, -seen.Y) * (reach / -seen.Z));

            if (new Rect2(Vector2.Zero, picture).HasPoint(place))
            {
                return new BubbleAnchor(place, MathF.Max(headSize * reach / -seen.Z, smallest), true);
            }
        }

        // Whoever is behind the camera is beyond the side they would come in from.
        Vector2 way = new Vector2(seen.X, -seen.Y * (seen.Z < 0 ? 1 : 0.2f));
        way = way.LengthSquared() < 0.0001f ? Vector2.Down : way.Normalized();
        Vector2 room = middle - (Vector2.One * inset);
        float far = MathF.Min(room.X / MathF.Max(MathF.Abs(way.X), 0.0001f), room.Y / MathF.Max(MathF.Abs(way.Y), 0.0001f));
        return new BubbleAnchor(middle + (way * far), smallest, false);
    }

    /// <summary>Finds every face in the picture that is near enough to matter.</summary>
    /// <param name="picture">How large the picture is.</param>
    /// <returns>The place each of them takes up.</returns>
    public IEnumerable<Rect2> Faces(Vector2 picture)
    {
        Vector3 eye = hud.Camera.Lens.GlobalPosition;
        IEnumerable<Vector3> folk = hud.World.Folk.Values.Select(state => hud.World.Person(state.Who)).Where(person => person is { Visible: true }).Select(person => person!.Crown);
        IEnumerable<Vector3> heroes = hud.World.Scores.Select(line => hud.World.Player(line.Id)).Where(hero => hero is { Visible: true }).Select(hero => hero!.Crown);
        return folk.Concat(heroes).Where(crown => crown.DistanceTo(eye) < farthest).Select(crown => Of(crown - new Vector3(0, headDrop, 0), picture)).Where(anchor => anchor.IsSeen).Select(anchor => anchor.Face);
    }
}
