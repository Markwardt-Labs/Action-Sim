namespace Markwardt.LingeringSky;

/// <summary>The two sides of the bout the picture is about, at the top: their names, their health, the fights they have won, and the clock between them.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class DuelPanel(HudContext hud) : HudPanel(hud)
{
    private readonly TeamPalette teams = new();
    private readonly BattleWords words = new();
    private readonly float[] trails = [1, 1];
    private readonly float width = 330;
    private readonly float apart = 74;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Hud.World.Bout is not { } bout)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float middle = Size.X * 0.5f;
        double left = bout.PhaseEnd - Hud.World.Tick;
        string clock = bout.Phase switch
        {
            BoutPhase.Fight => words.Clock(left),
            BoutPhase.Ready => words.Clock(Hud.World.Match.Time * SimTime.TicksPerSecond),
            _ => "0:00"
        };
        Rect2 plate = new(middle - 58, 22, 116, 42);
        ui.Slab(this, plate, ui.Ink with { A = 0.86f });
        ui.Edge(this, plate, ui.Gold with { A = 0.8f }, 2);
        ui.Write(this, ui.Title, new Vector2(middle - 58, 53), clock, 26, ui.Gold, HorizontalAlignment.Center, 126, 4);
        ui.Write(this, ui.Text, new Vector2(middle - 100, 84), words.Stage(bout.Stage, Hud.World.Bouts[^1].Stage), 18, ui.Dim, HorizontalAlignment.Center, 200, 4);
        Lay(bout.First, bout.FirstPartner, bout.FirstWins, 0, middle);
        Lay(bout.Second, bout.SecondPartner, bout.SecondWins, 1, middle);
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        if (Hud.World.Bout is not { } bout)
        {
            return;
        }

        float[] shares = [Share(bout.First, bout.FirstPartner), Share(bout.Second, bout.SecondPartner)];

        for (int side = 0; side < shares.Length; side++)
        {
            trails[side] = shares[side] > trails[side] ? shares[side] : MathF.Max(shares[side], trails[side] - (delta * 0.4f));
        }
    }

    // The bars shrink toward the clock, and the pips below them are the fights it takes to win.
    private void Lay(int player, int partner, int wins, int side, float middle)
    {
        IUiKit ui = Hud.Ui;
        Color tint = teams.Colors[side];
        float share = Share(player, partner);
        float left = side == 0 ? middle - apart - width : middle + apart;
        HorizontalAlignment align = side == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        Rect2 box = new(left, 52, width, 16);
        ui.Write(this, ui.Bold, new Vector2(left, 44), Hud.World.NamesOf(player, partner), 23, tint.Lightened(0.35f), align, width, 5);
        ui.Slab(this, box, ui.Ink with { A = 0.86f });
        ui.Slab(this, Part(box, trails[side], side), Colors.White with { A = 0.8f });
        ui.Slab(this, Part(box, share, side), tint);
        ui.Edge(this, box, ui.Paper with { A = 0.9f }, 2);

        for (int pip = 0; pip < Hud.World.Match.Goal && Hud.World.Match.Goal > 1; pip++)
        {
            Vector2 at = new(side == 0 ? box.End.X - 12 - (pip * 24) : box.Position.X + 12 + (pip * 24), 84);
            Vector2[] mark = [at + new Vector2(-8, 0), at + new Vector2(0, -8), at + new Vector2(8, 0), at + new Vector2(0, 8)];
            DrawColoredPolygon(mark, pip < wins ? ui.Gold : ui.Ink with { A = 0.7f });
            DrawPolyline([.. mark, mark[0]], ui.Gold with { A = 0.8f }, 1.5f, true);
        }
    }

    private Rect2 Part(Rect2 box, float share, int side)
        => new(side == 0 ? box.End.X - (box.Size.X * share) : box.Position.X, box.Position.Y, box.Size.X * share, box.Size.Y);

    private float Share(int player, int partner)
    {
        PlayerState[] members = [.. Hud.World.Scores.Where(line => line.Id != 0 && (line.Id == player || line.Id == partner)).Select(line => line.State)];
        return Math.Clamp(members.Where(member => member.IsAlive).Sum(member => member.Health) / (float)Math.Max(members.Sum(member => member.MaxHealth), 1), 0, 1);
    }
}
