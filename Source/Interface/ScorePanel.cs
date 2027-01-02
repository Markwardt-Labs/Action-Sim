namespace Markwardt.LingeringSky;

/// <summary>
/// The scores in the upper left corner: the teams, if there are any, and below them the best players and always oneself, however far
/// down that is. In a tournament it is the bouts being fought instead.
/// </summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class ScorePanel(HudContext hud) : HudPanel(hud)
{
    private readonly TeamPalette teams = new();
    private readonly BattleWords words = new();
    private readonly float width = 300;
    private readonly float rowHeight = 50;
    private readonly float teamHeight = 34;
    private readonly float gap = 6;
    private readonly float room = 290;

    /// <summary>Tells which players there is room for: the first ones, and the own one in place of the last if it is not among them.</summary>
    /// <param name="lines">All players, best score first.</param>
    /// <param name="self">The own player.</param>
    /// <param name="most">How many there is room for.</param>
    /// <returns>Their places in the list.</returns>
    public IReadOnlyList<int> Pick(IReadOnlyList<ScoreLine> lines, int self, int most)
    {
        int own = Enumerable.Range(0, lines.Count).FirstOrDefault(index => lines[index].Id == self, -1);
        return own < most ? [.. Enumerable.Range(0, Math.Min(lines.Count, most))] : [.. Enumerable.Range(0, most - 1), own];
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        MatchState match = Hud.World.Match;

        if (match.Phase == MatchPhase.Results)
        {
            return;
        }

        if (match.Kind == BattleKind.Tournament && Hud.World.Bouts.Count > 0)
        {
            DrawBouts();
            return;
        }

        float top = 30;

        if (match.Kind == BattleKind.Teams && match.Phase != MatchPhase.Lobby)
        {
            foreach (int team in Enumerable.Range(1, match.Teams).OrderByDescending(team => match.TeamScores[team - 1]))
            {
                DrawTeam(team, match.TeamScores[team - 1], top);
                top += teamHeight + gap;
            }
        }

        IReadOnlyList<ScoreLine> lines = Hud.World.Scores;

        foreach (int index in Pick(lines, Hud.World.SelfId, Math.Max(1, (int)((room - top + gap) / (rowHeight + gap)))))
        {
            DrawPlayer(lines[index], index + 1, top, lines.Count > 1 && match.Phase != MatchPhase.Lobby);
            top += rowHeight + gap;
        }

        if (match.Phase == MatchPhase.Lobby && lines.Count * (rowHeight + gap) > room)
        {
            Hud.Ui.Plate(this, Hud.Ui.Bold, new Vector2(46, top + 18), $"{lines.Count} players", 20, Hud.Ui.Paper);
        }
    }

    private void DrawTeam(int team, int score, float top)
    {
        IUiKit ui = Hud.Ui;
        Color tint = teams.Colors[team - 1];
        bool isOwn = Side.Of(Hud.World.Self?.Side ?? 0).Team == team;
        Rect2 box = new(30, top, width, teamHeight);
        ui.Slab(this, box, tint.Darkened(0.55f) with { A = 0.88f }, 0.16f);
        ui.Slab(this, new Rect2(box.Position, new Vector2(12, teamHeight)), tint, 0.16f);
        ui.Edge(this, box, isOwn ? tint : tint with { A = 0.35f }, isOwn ? 2.5f : 1, 0.16f);
        ui.Write(this, ui.Title, box.Position + new Vector2(28, 24), teams.Name(team).ToUpperInvariant(), 20, tint.Lightened(0.6f), HorizontalAlignment.Left, -1, 4);
        ui.Write(this, ui.Bold, box.Position + new Vector2(0, 25), score.ToString(CultureInfo.InvariantCulture), 24, ui.Paper, HorizontalAlignment.Right, width - 12, 4);
    }

    private void DrawPlayer(ScoreLine line, int place, float top, bool isRanked)
    {
        IUiKit ui = Hud.Ui;
        Color tint = Hud.World.ColorOf(line.State) ?? Hud.Wardrobe.Tint(line.Look);
        bool isSelf = line.Id == Hud.World.SelfId;
        Rect2 box = new(30, top, width, rowHeight);
        ui.Slab(this, box, ui.Ink with { A = isSelf ? 0.86f : 0.66f }, 0.16f);
        ui.Slab(this, new Rect2(box.Position, new Vector2(12, rowHeight)), line.State.IsAlive ? tint : tint.Darkened(0.6f), 0.16f);

        if (isSelf)
        {
            ui.Edge(this, box, ui.Gold, 2, 0.16f);
        }

        if (isRanked)
        {
            ui.Write(this, ui.Title, box.Position + new Vector2(18, 30), $"{place}", place > 9 ? 17 : 21, ui.Dim, HorizontalAlignment.Center, 28, 4);
        }

        if (line.Id == Hud.World.Match.Leader)
        {
            Vector2 middle = box.Position + new Vector2(isRanked ? 32 : 36, isRanked ? 42 : 17);
            DrawColoredPolygon([middle + new Vector2(-6, 0), middle + new Vector2(0, -6), middle + new Vector2(6, 0), middle + new Vector2(0, 6)], ui.Gold);
        }

        Color ink = line.State.IsAlive ? ui.Paper : ui.Dim;
        ui.Write(this, ui.Bold, box.Position + new Vector2(50, 24), line.Name, 22, ink, HorizontalAlignment.Left, -1, 4);
        ui.Write(this, ui.Bold, box.Position + new Vector2(0, 26), line.State.Score.ToString(CultureInfo.InvariantCulture), 25, ui.Gold, HorizontalAlignment.Right, width - 12, 4);
        ui.Write(this, ui.Text, box.Position + new Vector2(50, 43), line.State.IsWatching ? $"looks on   {line.State.Ping} ms" : $"{(Hud.Content.Battles[Hud.World.Match.Kind].IsVersus ? $"KO {line.State.Knockouts}" : $"Foes {line.State.Defeats}")}   Falls {line.State.Falls}   {line.State.Ping} ms", 15, ui.Dim, HorizontalAlignment.Left, -1, 3);
    }

    private void DrawBouts()
    {
        IUiKit ui = Hud.Ui;
        IReadOnlyList<BoutState> bouts = Hud.World.Bouts;
        int last = bouts[^1].Stage;
        float top = 30;

        foreach (BoutState bout in bouts.Where(bout => bout.IsOn).OrderByDescending(bout => bout.SideOf(Hud.World.Viewed) != 0).Take((int)((room - top + gap) / (rowHeight + gap))))
        {
            Rect2 box = new(30, top, width, rowHeight);
            ui.Slab(this, box, ui.Ink with { A = 0.78f }, 0.16f);
            ui.Slab(this, new Rect2(box.Position, new Vector2(12, rowHeight)), teams.Colors[0], 0.16f);
            ui.Slab(this, new Rect2(box.Position + new Vector2(width - 12, 0), new Vector2(12, rowHeight)), teams.Colors[1], 0.16f);

            if (bout.SideOf(Hud.World.Viewed) != 0)
            {
                ui.Edge(this, box, ui.Gold, 2, 0.16f);
            }

            ui.Write(this, ui.Text, box.Position + new Vector2(22, 17), words.Stage(bout.Stage, last), 15, ui.Dim, HorizontalAlignment.Left, -1, 3);
            ui.Write(this, ui.Text, box.Position + new Vector2(0, 17), bout.Phase == BoutPhase.Fight ? words.Clock(bout.PhaseEnd - Hud.World.Tick) : "", 15, ui.Dim, HorizontalAlignment.Right, width - 18, 3);
            float half = (width - 72) * 0.5f;
            ui.Write(this, ui.Bold, box.Position + new Vector2(20, 39), Short(bout.First), 19, bout.Winner == 2 ? ui.Dim : ui.Paper, HorizontalAlignment.Left, half, 4);
            ui.Write(this, ui.Bold, box.Position + new Vector2(20 + half, 39), $"{bout.FirstWins} : {bout.SecondWins}", 20, ui.Gold, HorizontalAlignment.Center, 32, 4);
            ui.Write(this, ui.Bold, box.Position + new Vector2(52 + half, 39), Short(bout.Second), 19, bout.Winner == 1 ? ui.Dim : ui.Paper, HorizontalAlignment.Right, half, 4);
            top += rowHeight + gap;
        }
    }

    private string Short(int player)
    {
        string name = Hud.World.NameOf(player);
        return name.Length > 11 ? $"{name[..10]}." : name;
    }
}
