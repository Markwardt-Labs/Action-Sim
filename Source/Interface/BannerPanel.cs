namespace Markwardt.ActionSim;

/// <summary>What the match itself has to say: the round at the top, and in the middle the announcements, the wait after a fall and the results.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class BannerPanel(HudContext hud) : HudPanel(hud)
{
    private MatchPhase phase = MatchPhase.Lobby;
    private float since = 99;

    /// <summary>Whether the story is shown, which has no rounds to announce.</summary>
    public bool IsStory { get; set; }

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;
        float middle = Size.X * 0.5f;

        if (Hud.World.Self is not { } self)
        {
            ui.Write(this, ui.Title, new Vector2(0, Size.Y * 0.46f), "Reaching the host" + new string('.', 1 + ((int)(Clock * 3) % 3)), 40, ui.Paper, HorizontalAlignment.Center, Size.X);
            return;
        }

        if (IsStory)
        {
            return;
        }

        MatchState match = Hud.World.Match;
        int rounds = Hud.Content.Rounds.All.Count;
        bool isLeader = match.Leader == Hud.World.SelfId;
        string leader = Hud.Client.Roster.GetValueOrDefault(match.Leader, new RosterName("the host", Appearance.Plain)).Name;
        string roundName = match.Round >= 1 && match.Round <= rounds ? Hud.Content.Rounds.All[match.Round - 1].Name : "";
        (string head, string line) = match.Phase switch
        {
            MatchPhase.Lobby => ("LOBBY", isLeader ? "Press Enter to start the match" : $"Waiting for {leader} to start the match"),
            MatchPhase.Results => ("MATCH OVER", ""),
            MatchPhase.Cleared => ($"ROUND {match.Round} / {rounds}", "Cleared"),
            _ => ($"ROUND {match.Round} / {rounds}", match.Phase == MatchPhase.Fight ? $"{roundName}   Foes left: {match.Remaining}" : roundName)
        };
        Rect2 strip = new(middle - 250, 22, 500, 38);
        ui.Slab(this, strip, ui.Ink with { A = 0.78f });
        ui.Edge(this, strip, ui.Gold with { A = 0.7f }, 2);
        ui.Write(this, ui.Title, new Vector2(strip.Position.X, 50), head, 24, ui.Gold, HorizontalAlignment.Center, 500 + 10, 4);

        if (line.Length > 0)
        {
            ui.Write(this, ui.Bold, new Vector2(middle - 400, 88), line, 22, ui.Paper, HorizontalAlignment.Center, 800, 5);
        }

        if (match.Phase == MatchPhase.Lobby)
        {
            ui.Write(this, ui.Text, new Vector2(middle - 400, 114), "Everyone can strike everyone. Try your moves on the Training Post.", 18, ui.Dim, HorizontalAlignment.Center, 800, 4);
        }

        float enter = Math.Clamp(since * 3, 0, 1);
        float leave = Math.Clamp((2.8f - since) * 2, 0, 1);

        if (match.Phase == MatchPhase.Intro && leave > 0)
        {
            float glide = (1 - (enter * enter)) * 160;
            string title = match.Round == rounds ? "FINAL ROUND" : $"ROUND {match.Round}";
            ui.Write(this, ui.Title, new Vector2(-glide, Size.Y * 0.32f), title, 92, ui.Paper with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 12);
            ui.Write(this, ui.Title, new Vector2(glide, (Size.Y * 0.32f) + 58), roundName, 42, ui.Gold with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 8);
        }
        else if (match.Phase == MatchPhase.Cleared && leave > 0)
        {
            ui.Write(this, ui.Title, new Vector2(0, Size.Y * 0.32f), "ROUND CLEARED", 84 + (int)((1 - enter) * 30), ui.Gold with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 12);
        }
        else if (match.Phase == MatchPhase.Results)
        {
            Results(match, isLeader);
        }

        if (!self.IsAlive && match.Phase != MatchPhase.Results)
        {
            float wait = MathF.Max(0, (self.RespawnAt - (Hud.Client.Prediction?.Tick ?? 0)) * SimTime.Delta);
            ui.Write(this, ui.Title, new Vector2(0, Size.Y * 0.5f), "YOU FELL", 70, new Color(1, 0.4f, 0.4f), HorizontalAlignment.Center, Size.X, 10);
            ui.Write(this, ui.Bold, new Vector2(0, (Size.Y * 0.5f) + 44), self.RespawnAt > 0 ? $"Back on your feet in {wait:0.0} s" : "Waiting for the round to end", 26, ui.Paper, HorizontalAlignment.Center, Size.X);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        since += delta;

        if (Hud.World.Match.Phase != phase)
        {
            phase = Hud.World.Match.Phase;
            since = 0;
        }
    }

    private void Results(MatchState match, bool isLeader)
    {
        IUiKit ui = Hud.Ui;
        IReadOnlyList<ScoreLine> lines = Hud.World.Scores;
        float width = 860;
        float height = 170 + (lines.Count * 52);
        Vector2 corner = new((Size.X - width) * 0.5f, (Size.Y - height) * 0.42f);
        float fade = Math.Clamp(since * 2, 0, 1);
        DrawRect(new Rect2(corner, new Vector2(width, height)), ui.Ink with { A = 0.88f * fade });
        DrawRect(new Rect2(corner, new Vector2(width, height)), ui.Gold with { A = fade }, false, 3);
        ui.Write(this, ui.Title, corner + new Vector2(0, 62), "RESULTS", 50, ui.Gold with { A = fade }, HorizontalAlignment.Center, width, 8);
        (string Head, float At)[] columns = [("Score", 400), ("Foes", 510), ("KOs", 600), ("Falls", 690), ("Damage", 780)];

        foreach ((string columnHead, float at) in columns)
        {
            ui.Write(this, ui.Text, corner + new Vector2(at - 90, 104), columnHead, 19, ui.Dim with { A = fade }, HorizontalAlignment.Right, 110, 0);
        }

        for (int index = 0; index < lines.Count; index++)
        {
            ScoreLine line = lines[index];
            float y = corner.Y + 146 + (index * 52);
            Color ink = (index == 0 ? ui.Gold : ui.Paper) with { A = fade };

            if (line.Id == Hud.World.SelfId)
            {
                DrawRect(new Rect2(corner.X + 20, y - 32, width - 40, 44), Colors.White with { A = 0.08f * fade });
            }

            DrawRect(new Rect2(corner.X + 34, y - 26, 10, 32), Hud.Wardrobe.Tint(line.Look) with { A = fade });
            ui.Write(this, ui.Title, new Vector2(corner.X + 60, y), $"{index + 1}", 30, ink, HorizontalAlignment.Left, -1, 0);
            ui.Write(this, ui.Bold, new Vector2(corner.X + 104, y), line.Name, 28, ink, HorizontalAlignment.Left, -1, 0);
            int[] values = [line.State.Score, line.State.Defeats, line.State.Knockouts, line.State.Falls, line.State.Damage];

            for (int column = 0; column < columns.Length; column++)
            {
                ui.Write(this, column == 0 ? ui.Bold : ui.Text, new Vector2(corner.X + columns[column].At - 90, y), values[column].ToString(CultureInfo.InvariantCulture), column == 0 ? 28 : 24, ink, HorizontalAlignment.Right, 110, 0);
            }
        }

        float left = MathF.Max(0, (float)(match.PhaseEnd - Hud.World.Tick) * SimTime.Delta);
        string foot = isLeader ? $"Press Enter to return to the lobby ({left:0} s)" : $"Back to the lobby in {left:0} s";
        ui.Write(this, ui.Text, new Vector2(corner.X, corner.Y + height - 22), foot, 20, ui.Dim with { A = fade }, HorizontalAlignment.Center, width, 0);
    }
}
