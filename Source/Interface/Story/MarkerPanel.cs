namespace Markwardt.LingeringSky;

/// <summary>Shows where to go: a mark over the place, or at the edge of the picture on the side it lies.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class MarkerPanel(HudContext hud) : HudPanel(hud)
{
    private readonly float margin = 70;
    private Vector3 place;
    private float shown;
    private bool hasCards;

    /// <summary>Where the mark is in the picture, or null while there is none.</summary>
    public Vector2? Spot { get; private set; }

    /// <inheritdoc />
    public override void _Draw()
    {
        Spot = null;

        if (shown < 0.01f)
        {
            return;
        }

        Camera3D lens = Hud.Camera.Lens;
        Vector3 aim = place + new Vector3(0, 2.1f, 0);
        bool isBehind = lens.IsPositionBehind(aim);
        Vector2 at = isBehind ? Size * 0.5f : lens.UnprojectPosition(aim);
        Rect2 field = new Rect2(Vector2.Zero, Size).Grow(-margin);
        float bob = MathF.Sin(Clock * 3.4f) * 5;

        if (!isBehind && field.HasPoint(at))
        {
            float far = Hud.World.SelfPosition.DistanceTo(place);
            float fade = shown * Math.Clamp((far - 2.2f) * 0.6f, 0, 1);
            float size = Mathf.Lerp(15, 9, Math.Clamp(far / 90, 0, 1));
            Spot = at;

            // The tools to choose from have cards over them, which say it better.
            if (!hasCards)
            {
                Diamond(at + new Vector2(0, bob), size, fade);
            }

            return;
        }

        // Seen from above, the way is to the left or to the right, or straight behind.
        Vector3 local = lens.GlobalTransform.AffineInverse() * aim;
        Vector2 way = new(local.X, isBehind ? MathF.Abs(local.Z) * 0.35f : -local.Y);
        way = way.LengthSquared() < 0.001f ? Vector2.Down : way.Normalized();
        Vector2 middle = Size * 0.5f;
        float reach = MathF.Min(MathF.Abs(way.X) < 0.001f ? 9999 : field.Size.X * 0.5f / MathF.Abs(way.X), MathF.Abs(way.Y) < 0.001f ? 9999 : field.Size.Y * 0.5f / MathF.Abs(way.Y));
        Vector2 edge = middle + (way * reach);
        Spot = edge;
        Diamond(edge, 11, shown);
        Vector2 aside = way.Orthogonal();
        Vector2 tip = edge + (way * (26 + (bob * 0.6f)));
        DrawColoredPolygon([tip, tip - (way * 12) + (aside * 9), tip - (way * 12) - (aside * 9)], Hud.Ui.Gold with { A = shown });
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        StoryState? story = Hud.World.Story;
        bool isShown = story is { HasMarker: true, Shot: ShotId.None } && Hud.World.Self is { Action: not PlayerAction.Talk };

        if (story is { HasMarker: true })
        {
            place = story.Marker;
            hasCards = story.Objective == ObjectiveId.TakeTool;
        }

        shown = Math.Clamp(shown + (delta * (isShown ? 4 : -6)), 0, 1);
    }

    private void Diamond(Vector2 at, float size, float fade)
    {
        Vector2[] corners = [at + new Vector2(-size, 0), at + new Vector2(0, -size * 1.35f), at + new Vector2(size, 0), at + new Vector2(0, size * 1.35f)];
        DrawColoredPolygon([.. corners.Select(corner => corner + new Vector2(2, 3))], Hud.Ui.Ink with { A = 0.45f * fade });
        DrawColoredPolygon(corners, Hud.Ui.Gold with { A = 0.92f * fade });
        DrawPolyline([.. corners, corners[0]], Hud.Ui.Paper with { A = fade }, 2, true);
    }
}
