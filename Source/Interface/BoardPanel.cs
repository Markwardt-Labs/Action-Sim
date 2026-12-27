namespace Markwardt.LingeringSky;

/// <summary>
/// How everybody is doing, over the whole picture: the scores of all players, or the bracket of a tournament. It comes up by itself
/// once the battle is over, and before that whenever the player asks for it.
/// </summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class BoardPanel(HudContext hud) : HudPanel(hud)
{
    private readonly TeamPalette teams = new();
    private readonly BattleWords words = new();
    private readonly int single = 10;
    private readonly float narrow = 860;
    private readonly float wide = 1440;
    private readonly float draftSeconds = 3.6f;
    private readonly float bowSeconds = 4;
    private float since;
    private MatchPhase phase;

    /// <summary>Whether the player asked for the board.</summary>
    public bool IsShown { get; set; }

    private bool IsOver => Hud.World.Match.Phase == MatchPhase.Results;

    // Whoever has won a battle between players is seen first.
    private bool IsDue => IsOver && (since > bowSeconds || Hud.World.Match.Kind == BattleKind.Rounds);

    // The draw of a tournament is shown to everybody before the first bouts are called.
    private bool IsDraft => Hud.World.Match is { Phase: MatchPhase.Intro, Kind: BattleKind.Tournament } && since < draftSeconds;

    /// <inheritdoc />
    public override void _Draw()
    {
        MatchState match = Hud.World.Match;

        if (Hud.World.Self is null || Hud.World.Story is not null || match.Phase == MatchPhase.Lobby || !(IsShown || IsDue || IsDraft))
        {
            return;
        }

        float fade = IsShown ? 1 : Math.Clamp((IsDraft || Hud.World.Match.Kind == BattleKind.Rounds ? since : since - bowSeconds) * 2, 0, 1);

        if (match.Kind == BattleKind.Tournament && Hud.World.Bouts.Count > 0)
        {
            Bracket(match, fade);
        }
        else
        {
            Table(match, fade);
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
            IsShown &= phase is not (MatchPhase.Lobby or MatchPhase.Results);
        }
    }

    // Who has won, or what the board is when that is still open.
    private (string Title, Color Tint) Head(MatchState match)
        => !IsOver ? (match.Kind == BattleKind.Tournament ? "TOURNAMENT" : "SCORES", Hud.Ui.Gold)
            : words.Outcome(Hud.World) is { } outcome ? (outcome.Text.ToUpperInvariant(), outcome.Tint ?? Hud.Ui.Gold)
            : ("RESULTS", Hud.Ui.Gold);

    private Vector2 Page(float width, float height, float fade)
    {
        IUiKit ui = Hud.Ui;
        Vector2 corner = new((Size.X - width) * 0.5f, (Size.Y - height) * 0.45f);
        DrawRect(new Rect2(corner, new Vector2(width, height)), ui.Ink with { A = 0.9f * fade });
        DrawRect(new Rect2(corner, new Vector2(width, height)), ui.Gold with { A = fade }, false, 3);
        (string title, Color tint) = Head(Hud.World.Match);
        ui.Write(this, ui.Title, corner + new Vector2(0, 58), title, title.Length > 26 ? 34 : 46, tint with { A = fade }, HorizontalAlignment.Center, width, 8);
        ui.Write(this, ui.Text, corner + new Vector2(0, height - 16), Foot(), 20, ui.Dim with { A = fade }, HorizontalAlignment.Center, width, 0);
        return corner;
    }

    private string Foot()
    {
        MatchState match = Hud.World.Match;

        if (!IsOver)
        {
            return IsShown ? $"Press {Hud.Keys.Name("pack")} to close this" : "";
        }

        float left = MathF.Max(0, (float)(match.PhaseEnd - Hud.World.Tick) * SimTime.Delta);
        return match.Leader == Hud.World.SelfId ? $"Press {Hud.Keys.Name("start")} to return to the lobby ({left:0} s)" : $"Back to the lobby in {left:0} s";
    }

    // Everybody in one column, or in two narrower ones when there are many. With teams their totals stand above.
    private void Table(MatchState match, float fade)
    {
        IReadOnlyList<ScoreLine> lines = Hud.World.Scores;
        bool isWide = lines.Count > single;
        int perColumn = isWide ? (lines.Count + 1) / 2 : lines.Count;
        float row = isWide ? 34 : 48;
        float head = 78 + (match.Kind == BattleKind.Teams ? 52 : 0);
        float width = isWide ? wide : narrow;
        Vector2 corner = Page(width, head + 40 + (perColumn * row) + 48, fade);

        if (match.Kind == BattleKind.Teams)
        {
            Totals(match, corner + new Vector2(0, 78), width, fade);
        }

        float column = isWide ? (width - 20) / 2 : width;

        for (int part = 0; part < (isWide ? 2 : 1); part++)
        {
            Rows([.. lines.Skip(part * perColumn).Take(perColumn)], part * perColumn, corner + new Vector2(part * column, head), column, row, isWide ? 20 : 26, fade);
        }
    }

    private void Totals(MatchState match, Vector2 corner, float width, float fade)
    {
        IUiKit ui = Hud.Ui;
        float room = (width - 40) / match.Teams;

        for (int team = 1; team <= match.Teams; team++)
        {
            Rect2 box = new(corner + new Vector2(24 + ((team - 1) * room), 0), new Vector2(room - 10, 38));
            Color tint = teams.Colors[team - 1];
            ui.Slab(this, box, tint.Darkened(0.55f) with { A = 0.9f * fade }, 0.16f);
            ui.Edge(this, box, tint with { A = fade * (team == match.Winner && IsOver ? 1 : 0.4f) }, team == match.Winner && IsOver ? 3 : 1.5f, 0.16f);
            ui.Write(this, ui.Title, box.Position + new Vector2(18, 27), teams.Name(team), 21, tint.Lightened(0.4f) with { A = fade }, HorizontalAlignment.Left, -1, 0);
            ui.Write(this, ui.Bold, box.Position + new Vector2(0, 28), match.TeamScores[team - 1].ToString(CultureInfo.InvariantCulture), 25, ui.Paper with { A = fade }, HorizontalAlignment.Right, box.Size.X - 14, 0);
        }
    }

    private void Rows(IReadOnlyList<ScoreLine> lines, int first, Vector2 corner, float width, float row, int size, float fade)
    {
        IUiKit ui = Hud.Ui;
        bool hasFoes = Hud.World.Match.Kind == BattleKind.Rounds || Hud.World.Match.HasMonsters;
        bool isVersus = Hud.Content.Battles[Hud.World.Match.Kind].IsVersus;
        (string Head, Func<PlayerState, int> Value)[] columns =
        [
            ("Score", state => state.Score),
            .. hasFoes ? new (string, Func<PlayerState, int>)[] { ("Foes", state => state.Defeats) } : [],
            .. isVersus ? new (string, Func<PlayerState, int>)[] { ("KOs", state => state.Knockouts) } : [],
            ("Falls", state => state.Falls),
            ("Damage", state => state.Damage)
        ];
        float step = 88;
        float right = width - 34;

        for (int column = 0; column < columns.Length; column++)
        {
            ui.Write(this, ui.Text, corner + new Vector2(right - ((columns.Length - column) * step), 24), columns[column].Head, 18, ui.Dim with { A = fade }, HorizontalAlignment.Right, step, 0);
        }

        for (int index = 0; index < lines.Count; index++)
        {
            ScoreLine line = lines[index];
            float y = corner.Y + 40 + (index * row) + (row * 0.66f);
            Color ink = (first + index == 0 ? ui.Gold : ui.Paper) with { A = fade };

            if (line.Id == Hud.World.SelfId)
            {
                DrawRect(new Rect2(corner.X + 20, corner.Y + 40 + (index * row) + 1, width - 40, row - 2), Colors.White with { A = 0.09f * fade });
            }

            DrawRect(new Rect2(corner.X + 30, corner.Y + 40 + (index * row) + 5, 9, row - 10), (Hud.World.ColorOf(line.State) ?? Hud.Wardrobe.Tint(line.Look)) with { A = fade });
            ui.Write(this, ui.Title, new Vector2(corner.X + 48, y), $"{first + index + 1}", size, ink, HorizontalAlignment.Left, -1, 0);
            ui.Write(this, ui.Bold, new Vector2(corner.X + 48 + (size * 2), y), line.Name, size, ink, HorizontalAlignment.Left, -1, 0);

            for (int column = 0; column < columns.Length; column++)
            {
                ui.Write(this, column == 0 ? ui.Bold : ui.Text, new Vector2(corner.X + right - ((columns.Length - column) * step), y), columns[column].Value(line.State).ToString(CultureInfo.InvariantCulture), column == 0 ? size : size - 3, ink, HorizontalAlignment.Right, step, 0);
            }
        }
    }

    // The bouts of every stage in a column, each between the two whose winners meet in it.
    private void Bracket(MatchState match, float fade)
    {
        IUiKit ui = Hud.Ui;
        IReadOnlyList<BoutState> bouts = Hud.World.Bouts;
        int last = bouts[^1].Stage;
        int most = bouts.Count(bout => bout.Stage == 1);
        float row = Math.Clamp(620f / most, 41, 76);
        float width = Math.Clamp(last * 330, 620, Size.X - 60);
        float height = (most * row) + 150;
        Vector2 corner = Page(width, height, fade);
        float step = (width - 40) / last;
        float box = MathF.Min(step - 26, 300);

        foreach (BoutState bout in bouts)
        {
            Vector2 at = Place(bout);
            bool isOwn = bout.SideOf(Hud.World.SelfId) != 0;
            ui.Slab(this, new Rect2(at, new Vector2(box, 36)), (bout.IsOn ? new Color(0.2f, 0.18f, 0.44f) : ui.Ink.Lightened(0.06f)) with { A = 0.95f * fade }, 0);
            ui.Edge(this, new Rect2(at, new Vector2(box, 36)), (isOwn ? ui.Gold : bout.IsOn ? ui.Paper : ui.Dim with { A = 0.45f }) with { A = (isOwn || bout.IsOn ? 1 : 0.4f) * fade }, isOwn || bout.IsOn ? 2 : 1, 0);
            Entry(bout, 1, at, box, fade);
            Entry(bout, 2, at + new Vector2(0, 17), box, fade);

            if (bout.Stage < last)
            {
                Vector2 next = Place(bouts.First(other => other.Stage == bout.Stage + 1 && other.Number == bout.Number / 2));
                Vector2 from = at + new Vector2(box, 18);
                Vector2 to = next + new Vector2(0, bout.Number % 2 == 0 ? 9 : 27);
                float bend = (from.X + to.X) * 0.5f;
                DrawPolyline([from, new Vector2(bend, from.Y), new Vector2(bend, to.Y), to], (bout.Winner != 0 ? ui.Gold : ui.Dim) with { A = 0.6f * fade }, 1.5f, true);
            }
        }

        for (int stage = 1; stage <= last; stage++)
        {
            ui.Write(this, ui.Bold, corner + new Vector2(20 + ((stage - 1) * step), 92), words.Stage(stage, last), 18, ui.Gold with { A = fade }, HorizontalAlignment.Center, box, 0);
        }

        Vector2 Place(BoutState bout)
        {
            float share = (bout.Number + 0.5f) / (most >> (bout.Stage - 1));
            return corner + new Vector2(20 + ((bout.Stage - 1) * step), 102 + (share * most * row) - 18);
        }
    }

    private void Entry(BoutState bout, int side, Vector2 at, float width, float fade)
    {
        IUiKit ui = Hud.Ui;
        (int player, int partner, int wins) = side == 1 ? (bout.First, bout.FirstPartner, bout.FirstWins) : (bout.Second, bout.SecondPartner, bout.SecondWins);
        string name = Hud.World.NamesOf(player, partner);
        bool isKnown = name.Length > 0;
        string shown = isKnown ? name : bout.Stage == 1 && (bout.IsFree || bout.Phase == BoutPhase.Waiting) ? "no opponent" : bout.Phase == BoutPhase.Waiting ? "" : "has left";
        Color ink = !isKnown || (bout.Winner != 0 && bout.Winner != side) ? ui.Dim with { A = 0.7f * fade } : bout.Winner == side ? ui.Gold with { A = fade } : ui.Paper with { A = fade };
        bool isSelf = Hud.World.SelfId == player || Hud.World.SelfId == partner;
        ui.Write(this, isSelf ? ui.Bold : ui.Text, at + new Vector2(8, 15), shown, 15, ink, HorizontalAlignment.Left, width - 34, 0);

        if (bout.Phase != BoutPhase.Waiting && !bout.IsFree)
        {
            ui.Write(this, ui.Bold, at + new Vector2(0, 15), $"{wins}", 15, ink, HorizontalAlignment.Right, width - 8, 0);
        }
    }
}
