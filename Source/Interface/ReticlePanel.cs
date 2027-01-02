namespace Markwardt.LingeringSky;

/// <summary>What is drawn over the world: the mark on the target, the names of the others and the health of rivals above their heads.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class ReticlePanel(HudContext hud) : HudPanel(hud)
{
    private readonly float margin = 160;
    private readonly float readable = 24;
    private readonly float smallest = 17;
    private readonly float largest = 25;

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;
        Camera3D lens = Hud.Camera.Lens;
        int locked = Hud.Controls.Target;
        int aimed = Hud.World.Self?.Target ?? 0;
        Rect2 inSight = new Rect2(Vector2.Zero, Size).Grow(margin);

        // Whoever is further off stands behind, and so does their name.
        foreach (NameTag tag in Hud.World.Tags.OrderByDescending(tag => lens.GlobalPosition.DistanceSquaredTo(tag.Above)))
        {
            Vector2 over = lens.UnprojectPosition(tag.Above);

            if (!lens.IsPositionBehind(tag.Above) && inSight.HasPoint(over))
            {
                int size = (int)Math.Clamp(190 / MathF.Max(lens.GlobalPosition.DistanceTo(tag.Above), 1), smallest, largest);
                ui.Write(this, ui.Bold, over - new Vector2(200, 8), tag.Name, size, tag.Tint with { A = tag.Closeness }, HorizontalAlignment.Center, 400, 6);
            }
        }

        foreach (TargetInfo target in Hud.World.Targets)
        {
            if (lens.IsPositionBehind(target.Center))
            {
                continue;
            }

            Vector2 at = lens.UnprojectPosition(target.Center);

            // A body beside the camera is projected to a place far outside the picture, where nothing of its mark could be seen.
            if (!inSight.HasPoint(at))
            {
                continue;
            }

            float far = MathF.Max(lens.GlobalPosition.DistanceTo(target.Center), 1);
            float size = Math.Clamp(target.Height * 330 / far, 16, 120);

            if (target.Id == locked)
            {
                for (int arc = 0; arc < 3; arc++)
                {
                    float start = (Clock * 2.2f) + (MathF.Tau * arc / 3);
                    DrawArc(at, size, start, start + 1.4f, 14, ui.Ink with { A = 0.7f }, 7, true);
                    DrawArc(at, size, start, start + 1.4f, 14, ui.Gold, 3.5f, true);
                }

                for (int point = 0; point < 4; point++)
                {
                    float angle = (-Clock * 1.4f) + (MathF.PI * 0.5f * point);
                    Vector2 way = new(MathF.Cos(angle), MathF.Sin(angle));
                    Vector2 side = new(-way.Y, way.X);
                    Vector2 tip = at + (way * (size * 0.62f));
                    DrawColoredPolygon([tip, tip + (way * 13) + (side * 6), tip + (way * 13) - (side * 6)], ui.Gold);
                }
            }
            else if (target.Id == aimed)
            {
                for (int arc = 0; arc < 2; arc++)
                {
                    float start = (Clock * 3) + (MathF.PI * arc);
                    DrawArc(at, size * 0.8f, start, start + 1.2f, 12, Colors.White with { A = 0.75f }, 2.5f, true);
                }
            }

            if (target.IsPlayer && far < readable)
            {
                Vector3 above = target.Center + new Vector3(0, target.Height * 0.67f, 0);

                Vector2 top = lens.UnprojectPosition(above);

                if (!lens.IsPositionBehind(above) && inSight.HasPoint(top))
                {
                    float width = Math.Clamp(620 / far, 36, 96);
                    Rect2 box = new(top.X - (width * 0.5f), top.Y, width, 7);
                    ui.Slab(this, box, ui.Ink with { A = 0.8f }, 0);
                    ui.Slab(this, new Rect2(box.Position, new Vector2(width * Math.Clamp(target.Health / (float)Math.Max(target.MaxHealth, 1), 0, 1), 7)), new Color(1, 0.4f, 0.4f), 0);
                    ui.Edge(this, box, ui.Paper with { A = 0.8f }, 1.5f, 0);

                    // Below it stands what is left of a guard that has taken something.
                    if (target.Guard < 1)
                    {
                        Rect2 guard = new(box.Position + new Vector2(0, 9), new Vector2(width, 3));
                        ui.Slab(this, guard, ui.Ink with { A = 0.8f }, 0);
                        ui.Slab(this, new Rect2(guard.Position, new Vector2(width * MathF.Max(target.Guard, 0), 3)), new Color(0.6f, 0.86f, 1), 0);
                    }
                }
            }
        }
    }
}
