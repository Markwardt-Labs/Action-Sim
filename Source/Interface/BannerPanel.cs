namespace Markwardt.LingeringSky;

/// <summary>What the match itself has to say: the round or the clock at the top, and in the middle the announcements and the wait after a fall.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class BannerPanel(HudContext hud) : HudPanel(hud)
{
    private readonly BattleWords words = new();
    private readonly TeamPalette teams = new();
    private readonly Color alarm = new(1, 0.4f, 0.4f);
    private readonly float hurry = 10;
    private readonly float shownFor = 2.8f;
    private (MatchPhase Phase, bool IsOvertime, int Bout, BoutPhase Stage) moment;
    private float since = 99;

    /// <summary>Whether the story is shown, which has no rounds to announce.</summary>
    public bool IsStory { get; set; }

    private BattleDefinition Battle => Hud.Content.Battles[Hud.World.Match.Kind];

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;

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
        BoutState? bout = Hud.World.Bout;

        if (bout is null)
        {
            Strip(match);
        }

        if (match.Phase == MatchPhase.Lobby)
        {
            Invite(match);
        }

        if (bout is not null)
        {
            Announce(bout);
        }
        else
        {
            Announce(match);
        }

        if (self.RespawnAt > 0 && !self.IsAlive && !self.IsWatching && match.Phase is not (MatchPhase.Results or MatchPhase.Cleared))
        {
            float wait = MathF.Max(0, (self.RespawnAt - (Hud.Client.Prediction?.Tick ?? 0)) * SimTime.Delta);
            ui.Band(this, Size.X * 0.5f, Size.X * 0.42f, (Size.Y * 0.5f) - 74, (Size.Y * 0.5f) + 68, 0.72f);
            ui.Write(this, ui.Title, new Vector2(0, Size.Y * 0.5f), "YOU FELL", 70, alarm, HorizontalAlignment.Center, Size.X, 10);
            ui.Write(this, ui.Bold, new Vector2(0, (Size.Y * 0.5f) + 44), $"Back on your feet in {wait:0.0} s", 26, ui.Paper, HorizontalAlignment.Center, Size.X);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        since += delta;
        BoutState? bout = Hud.World.Bout;
        MatchState match = Hud.World.Match;
        (MatchPhase Phase, bool IsOvertime, int Bout, BoutPhase Stage) now = (match.Phase, match.IsOvertime(Hud.World.Tick), bout is null ? -1 : (bout.Stage * 1000) + (bout.Number * 10) + bout.FirstWins + bout.SecondWins, bout?.Phase ?? BoutPhase.Waiting);

        if (now != moment)
        {
            moment = now;
            since = 0;
        }
    }

    // The bar at the top: which round it is or how much time is left, and below it what it is about.
    private void Strip(MatchState match)
    {
        IUiKit ui = Hud.Ui;
        float middle = Size.X * 0.5f;
        int rounds = Hud.Content.Rounds.All.Count;
        bool isTimed = match.Kind is BattleKind.FreeForAll or BattleKind.Teams;
        bool isOvertime = match.IsOvertime(Hud.World.Tick);
        double left = match.PhaseEnd - Hud.World.Tick;
        string goal = match.Goal > 0 ? $"First to {match.Goal}" : Battle.Name;
        (string head, string line) = match.Phase switch
        {
            MatchPhase.Lobby => ("LOBBY", ""),
            MatchPhase.Results => ("MATCH OVER", ""),
            _ when match.Kind == BattleKind.Tournament => ("TOURNAMENT", match.Remaining == 1 ? "Only the final is left" : $"{match.Remaining} bouts to go"),
            MatchPhase.Intro when isTimed => (words.Clock(match.Time * SimTime.TicksPerSecond), goal),
            MatchPhase.Fight when isOvertime => ("OVERTIME", "The next to pull ahead wins"),
            MatchPhase.Fight when isTimed => (words.Clock(left), goal),
            MatchPhase.Cleared when isTimed => ("0:00", goal),
            MatchPhase.Cleared => ($"ROUND {match.Round} / {rounds}", "Cleared"),
            MatchPhase.Fight => ($"ROUND {match.Round} / {rounds}", $"{RoundName(match)}   Foes left: {match.Remaining}"),
            _ => ($"ROUND {match.Round} / {rounds}", RoundName(match))
        };
        bool isUrgent = match.Phase == MatchPhase.Fight && isTimed && left * SimTime.Delta < hurry;
        Color tint = isUrgent ? alarm.Lerp(ui.Gold, 0.5f + (0.5f * MathF.Sin(Clock * 10))) : ui.Gold;
        float width = isTimed && match.Phase is MatchPhase.Intro or MatchPhase.Fight && !isOvertime ? 220 : 500;
        Rect2 strip = new(middle - (width * 0.5f), 22, width, 38);
        ui.Slab(this, strip, ui.Ink with { A = 0.78f });
        ui.Edge(this, strip, tint with { A = 0.7f }, 2);
        ui.Write(this, ui.Title, new Vector2(strip.Position.X, 50), head, 24, tint, HorizontalAlignment.Center, width + 10, 4);

        if (line.Length > 0)
        {
            ui.Plate(this, ui.Bold, new Vector2(middle - 400, 87), line, 21, ui.Paper, HorizontalAlignment.Center, 800);
        }
    }

    // What is said in the lobby: which battle comes, who can begin it, and what it still takes.
    private void Invite(MatchState match)
    {
        IUiKit ui = Hud.Ui;
        float left = (Size.X * 0.5f) - 500;
        bool isLeader = match.Leader == Hud.World.SelfId;
        string leader = Hud.World.NameOf(match.Leader) is { Length: > 0 } known ? known : "the host";
        string rules = words.Rules(Battle, match);
        string? obstacle = words.Obstacle(Battle, match, [.. Hud.World.Scores.Select(line => line.State)]);
        ui.Band(this, Size.X * 0.5f, 560, 62, 184, 0.8f);
        ui.Write(this, ui.Title, new Vector2(left, 92), Battle.Name, 30, ui.Paper, HorizontalAlignment.Center, 1000, 6);
        ui.Write(this, ui.Bold, new Vector2(left, 118), rules.Length > 0 ? char.ToUpperInvariant(rules[0]) + rules[1..] : Battle.Text, 20, ui.Gold, HorizontalAlignment.Center, 1000, 4);
        ui.Write(this, ui.Bold, new Vector2(left, 148), obstacle ?? (isLeader ? $"Press {Hud.Keys.Name("start")} to start the battle" : $"Waiting for {leader} to start the battle"), 21, obstacle is null ? ui.Paper : alarm.Lightened(0.3f), HorizontalAlignment.Center, 1000, 5);
        ui.Write(this, ui.Text, new Vector2(left, 172), $"Press {Hud.Keys.Name("pack")} for {(isLeader ? "the rules and your hero" : "your hero")}", 18, ui.Paper, HorizontalAlignment.Center, 1000, 4);
    }

    private void Announce(MatchState match)
    {
        int rounds = Hud.Content.Rounds.All.Count;
        bool isTimed = match.Kind is BattleKind.FreeForAll or BattleKind.Teams;
        IUiKit ui = Hud.Ui;

        switch (match.Phase)
        {
            case MatchPhase.Intro when match.Kind == BattleKind.Rounds:
                Shout(match.Round == rounds ? "FINAL ROUND" : $"ROUND {match.Round}", RoundName(match), ui.Gold);
                break;

            case MatchPhase.Intro when match.Kind == BattleKind.Tournament:
                break;

            case MatchPhase.Intro:
                int team = Side.Of(Hud.World.Self?.Side ?? 0).Team;
                bool isTeam = match.Kind == BattleKind.Teams && team > 0;
                string rules = words.Rules(Battle, match);
                CountDown(match.PhaseEnd, Battle.Name.ToUpperInvariant(), isTeam ? $"You fight for {teams.Name(team)}" : char.ToUpperInvariant(rules[0]) + rules[1..], isTeam ? teams.Color(team) ?? ui.Gold : ui.Gold);
                break;

            case MatchPhase.Fight when match.IsOvertime(Hud.World.Tick):
                Shout("OVERTIME", "The best are level", ui.Gold);
                break;

            case MatchPhase.Fight when isTimed && since < 1.1f:
                Stamp("FIGHT");
                break;

            case MatchPhase.Fight when isTimed && match.PhaseEnd - Hud.World.Tick < hurry * SimTime.TicksPerSecond:
                Count(match.PhaseEnd, 0.24f, 60, alarm);
                break;

            case MatchPhase.Results when words.Outcome(Hud.World) is { } outcome:
                Shout(outcome.Text.ToUpperInvariant(), match.Kind == BattleKind.Tournament ? "of the tournament" : Battle.Name, outcome.Tint ?? ui.Gold, 4 - since);
                break;

            case MatchPhase.Cleared:
                Stamp(isTimed ? "BATTLE OVER" : "ROUND CLEARED");
                break;
        }
    }

    private void Announce(BoutState bout)
    {
        IUiKit ui = Hud.Ui;
        int last = Hud.World.Bouts[^1].Stage;
        string first = Hud.World.NamesOf(bout.First, bout.FirstPartner);
        string second = Hud.World.NamesOf(bout.Second, bout.SecondPartner);

        switch (bout.Phase)
        {
            case BoutPhase.Ready:
                CountDown(bout.PhaseEnd, bout.FirstWins + bout.SecondWins == 0 ? words.Stage(bout.Stage, last).ToUpperInvariant() : $"FIGHT {bout.FirstWins + bout.SecondWins + 1}", $"{first} against {second}", ui.Gold);
                break;

            case BoutPhase.Fight when since < 1.1f:
                Stamp("FIGHT");
                break;

            case BoutPhase.Fight when bout.PhaseEnd - Hud.World.Tick < hurry * SimTime.TicksPerSecond:
                Count(bout.PhaseEnd, 0.24f, 60, alarm);
                break;

            case BoutPhase.Over when bout.Winner != 0:
                string winner = bout.Winner == 1 ? first : second;
                bool isPair = bout.Winner == 1 ? bout.FirstPartner != 0 : bout.SecondPartner != 0;
                Shout(bout.Stage == last ? isPair ? "CHAMPIONS" : "CHAMPION" : "DECIDED", bout.Stage == last ? winner : $"{winner} {(isPair ? "go" : "goes")} on", ui.Gold);
                break;

            case BoutPhase.Over:
                Shout("FIGHT OVER", $"{first} {bout.FirstWins} : {bout.SecondWins} {second}", ui.Gold);
                break;
        }
    }

    // A title that is followed by the last seconds before something begins.
    private void CountDown(int end, string title, string below, Color tint)
    {
        float left = (float)(end - Hud.World.Tick) * SimTime.Delta;

        if (left > 0 && left <= 3 && since > 0.2f)
        {
            Hud.Ui.Band(this, Size.X * 0.5f, Size.X * 0.42f, (Size.Y * 0.36f) + 14, (Size.Y * 0.36f) + 76, 0.62f);
            Count(end, 0.36f, 150, Hud.Ui.Paper);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(0, (Size.Y * 0.36f) + 56), below, 36, tint, HorizontalAlignment.Center, Size.X, 8);
        }
        else if (left > 3)
        {
            Shout(title, below, tint, MathF.Max(left - 3, 0));
        }
    }

    private void Count(int end, float height, int size, Color tint)
    {
        float left = (float)(end - Hud.World.Tick) * SimTime.Delta;

        if (left > 0)
        {
            float beat = left - MathF.Floor(left);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(0, Size.Y * height), $"{MathF.Ceiling(left):0}", size + (int)(beat * size * 0.3f), tint with { A = 0.35f + (0.65f * beat) }, HorizontalAlignment.Center, Size.X, 12);
        }
    }

    // Two lines that glide in from both sides and fade.
    private void Shout(string title, string below, Color tint, float? left = null)
    {
        float enter = Math.Clamp(since * 3, 0, 1);
        float leave = Math.Clamp((left ?? (shownFor - since)) * 2, 0, 1);

        if (leave > 0)
        {
            float glide = (1 - (enter * enter)) * 160;
            Hud.Ui.Band(this, Size.X * 0.5f, Size.X * 0.42f, (Size.Y * 0.32f) - 92, (Size.Y * 0.32f) + 82, 0.62f * enter * leave);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(-glide, Size.Y * 0.32f), title, 92, Hud.Ui.Paper with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 12);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(glide, (Size.Y * 0.32f) + 58), below, 42, tint with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 8);
        }
    }

    // One word that comes down large.
    private void Stamp(string word)
    {
        float enter = Math.Clamp(since * 3, 0, 1);
        float leave = Math.Clamp(((word == "FIGHT" ? 1.1f : shownFor) - since) * 2, 0, 1);

        if (leave > 0)
        {
            Hud.Ui.Band(this, Size.X * 0.5f, Size.X * 0.42f, (Size.Y * 0.32f) - 92, (Size.Y * 0.32f) + 26, 0.62f * enter * leave);
            Hud.Ui.Write(this, Hud.Ui.Title, new Vector2(0, Size.Y * 0.32f), word, 84 + (int)((1 - enter) * 30), Hud.Ui.Gold with { A = enter * leave }, HorizontalAlignment.Center, Size.X, 12);
        }
    }

    private string RoundName(MatchState match)
        => match.Round >= 1 && match.Round <= Hud.Content.Rounds.All.Count ? Hud.Content.Rounds.All[match.Round - 1].Name : "";
}
