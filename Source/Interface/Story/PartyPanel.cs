namespace Markwardt.LingeringSky;

/// <summary>How the friends are, who needs helping up, and how far that is.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class PartyPanel(HudContext hud) : HudPanel(hud)
{
    private readonly Color fallen = new(1, 0.45f, 0.45f);
    private readonly Color life = new(0.36f, 0.92f, 0.42f);

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Hud.World.IsStaged || Hud.World.Story is not { } story || Hud.World.Self is not { } self)
        {
            return;
        }

        bool hasGauges = story.Signs.HasFlag(Signs.Gauges);
        float top = Size.Y - 268;

        foreach (ScoreLine friend in Hud.World.Scores.Where(line => line.Id != Hud.World.SelfId).Reverse())
        {
            Friend(friend, top, hasGauges);
            top -= 52;

            if (!friend.State.IsAlive)
            {
                Help(friend);
            }
        }

        if (!self.IsAlive && self.Action == PlayerAction.Fallen)
        {
            bool isAlone = Hud.World.Scores.All(line => line.Id == Hud.World.SelfId || !line.State.IsAlive);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(0, Size.Y * 0.46f), "You are down", 54, fallen, HorizontalAlignment.Center, Size.X, 10);
            Hud.Ui.Write(this, Hud.Ui.Text, new Vector2(0, (Size.Y * 0.46f) + 42), isAlone ? "Hold on" : "A friend can help you up", 27, Hud.Ui.Paper, HorizontalAlignment.Center, Size.X);

            if (self.Param > 0)
            {
                Progress(new Vector2(Size.X * 0.5f, (Size.Y * 0.46f) + 96), self.Param / (float)Tuning.RaiseTicks, 34);
            }
        }
    }

    private void Friend(ScoreLine friend, float top, bool hasGauges)
    {
        IUiKit ui = Hud.Ui;
        float width = 210;
        Rect2 box = new(Size.X - 44 - width, top, width, 14);
        bool isDown = !friend.State.IsAlive;
        ui.Write(this, ui.Bold, box.Position + new Vector2(0, -6), friend.Name, 20, isDown ? fallen : ui.Paper, HorizontalAlignment.Right, width, 5);

        if (hasGauges)
        {
            float share = Math.Clamp(friend.State.Health / (float)Math.Max(friend.State.MaxHealth, 1), 0, 1);
            ui.Slab(this, box, ui.Ink with { A = 0.8f });
            ui.Slab(this, new Rect2(box.Position, new Vector2(width * share, box.Size.Y)), life);
            ui.Edge(this, box, (isDown ? fallen : ui.Paper) with { A = 0.8f }, 1.5f);
        }
    }

    private void Help(ScoreLine friend)
    {
        if (Hud.World.CenterOf(friend.Id) is not { } center || Hud.Camera.Lens.IsPositionBehind(center))
        {
            return;
        }

        Vector2 at = Hud.Camera.Lens.UnprojectPosition(center + new Vector3(0, 0.9f, 0));
        Progress(at, friend.State.Param / (float)Tuning.RaiseTicks, 24);
        Hud.Ui.Write(this, Hud.Ui.Bold, at + new Vector2(-100, -36), "Help up", 21, fallen, HorizontalAlignment.Center, 200, 5);
    }

    private void Progress(Vector2 at, float share, float radius)
    {
        DrawArc(at, radius, 0, MathF.Tau, 40, Hud.Ui.Ink with { A = 0.7f }, 9, true);
        DrawArc(at, radius, -MathF.PI * 0.5f, (-MathF.PI * 0.5f) + (MathF.Tau * Math.Clamp(share, 0, 1)), 40, Hud.Ui.Gold, 5, true);
    }
}
