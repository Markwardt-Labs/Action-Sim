namespace Markwardt.ActionSim;

/// <summary>The players and their scores in the upper left corner.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class ScorePanel(HudContext hud) : HudPanel(hud)
{
    private readonly float width = 300;
    private readonly float rowHeight = 50;

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;
        IReadOnlyList<ScoreLine> lines = Hud.World.Scores;

        for (int index = 0; index < lines.Count; index++)
        {
            ScoreLine line = lines[index];
            HeroStyle style = Hud.Styles[line.Style];
            bool isSelf = line.Id == Hud.World.SelfId;
            Rect2 box = new(30, 30 + (index * (rowHeight + 6)), width, rowHeight);
            ui.Slab(this, box, ui.Ink with { A = isSelf ? 0.86f : 0.66f }, 0.16f);
            ui.Slab(this, new Rect2(box.Position, new Vector2(12, rowHeight)), line.State.IsAlive ? style.Coat : style.Coat.Darkened(0.6f), 0.16f);

            if (isSelf)
            {
                ui.Edge(this, box, ui.Gold, 2, 0.16f);
            }

            if (line.Id == Hud.World.Match.Leader)
            {
                Vector2 middle = box.Position + new Vector2(36, 17);
                DrawColoredPolygon([middle + new Vector2(-6, 0), middle + new Vector2(0, -6), middle + new Vector2(6, 0), middle + new Vector2(0, 6)], ui.Gold);
            }

            Color ink = line.State.IsAlive ? ui.Paper : ui.Dim;
            ui.Write(this, ui.Bold, box.Position + new Vector2(50, 24), line.Name, 22, ink, HorizontalAlignment.Left, -1, 4);
            ui.Write(this, ui.Bold, box.Position + new Vector2(0, 26), line.State.Score.ToString(CultureInfo.InvariantCulture), 25, ui.Gold, HorizontalAlignment.Right, width - 12, 4);
            ui.Write(this, ui.Text, box.Position + new Vector2(50, 43), $"KO {line.State.Knockouts}   Falls {line.State.Falls}   {line.State.Ping} ms", 15, ui.Dim, HorizontalAlignment.Left, -1, 3);
        }
    }
}
