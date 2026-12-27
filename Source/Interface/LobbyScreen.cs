namespace Markwardt.LingeringSky;

/// <summary>
/// The page over the lobby: on one side the battle, which the leader sets up and everyone else can read, on the other what the own
/// hero brings to it, and below who is there. The host decides everything, so each line goes back to what is so when it was not obeyed.
/// </summary>
internal sealed partial class LobbyScreen : Control
{
    /// <summary>Builds the page.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="content">The game content.</param>
    public LobbyScreen(IUiKit ui, IGameContent content)
    {
        this.ui = ui;
        this.content = content;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        Visible = false;
        ColorRect shade = new() { Color = new Color(0.03f, 0.02f, 0.1f, 0.62f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);
        CenterContainer middle = new();
        middle.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(middle);
        PanelContainer panel = new() { CustomMinimumSize = new Vector2(1240, 0) };
        middle.AddChild(panel);
        page = new VBoxContainer();
        page.AddThemeConstantOverride("separation", 14);
        panel.AddChild(page);
    }

    private readonly IUiKit ui;
    private readonly IGameContent content;
    private readonly GearWords gear = new();
    private readonly BattleWords words = new();
    private readonly TeamPalette teams = new();
    private readonly VBoxContainer page;
    private readonly List<(LookPicker Picker, Func<int> Reads, Func<string> About)> lines = [];
    private readonly Dictionary<LookPicker, float> asked = [];
    private readonly float patience = 0.8f;
    private readonly float lineWidth = 566;
    private MatchState match = new();
    private PlayerState self = new();
    private IReadOnlyList<ScoreLine> players = [];
    private Label? about;
    private Label? problem;
    private Label? count;
    private GridContainer? crowd;
    private Button? start;
    private Button? back;
    private string laid = "";
    private string listed = "";
    private string focused = "";
    private float clock;

    /// <summary>The player wants something changed. The number says what to.</summary>
    public event Action<RequestKind, int>? Asked;

    /// <summary>The leader wants the battle to begin.</summary>
    public event Action? Started;

    /// <summary>The player wants back to the lobby itself.</summary>
    public event Action? Closed;

    /// <summary>A line was changed.</summary>
    public event Action? Moved;

    private BattleDefinition Battle => content.Battles[match.Kind];

    /// <summary>Opens the page.</summary>
    /// <param name="match">The rules as they are.</param>
    /// <param name="self">The own hero.</param>
    /// <param name="players">Everyone who is there.</param>
    /// <param name="isLeader">Whether the player sets up the battle.</param>
    public void Open(MatchState match, PlayerState self, IReadOnlyList<ScoreLine> players, bool isLeader)
    {
        laid = "";
        focused = "";
        Visible = true;
        Follow(match, self, players, isLeader);
    }

    /// <summary>Keeps up with what the host tells.</summary>
    /// <param name="match">The rules as they are.</param>
    /// <param name="self">The own hero.</param>
    /// <param name="players">Everyone who is there.</param>
    /// <param name="isLeader">Whether the player sets up the battle.</param>
    public void Follow(MatchState match, PlayerState self, IReadOnlyList<ScoreLine> players, bool isLeader)
    {
        if (!Visible)
        {
            return;
        }

        this.match = match;
        this.self = self;
        this.players = players;

        // The lines stay the same while only their choices change, or the one that is being turned would lose the focus.
        string now = $"{match.Kind}/{match.Teams}/{match.IsOpen}/{isLeader}/{self.Kit}";

        if (now != laid)
        {
            laid = now;
            Lay(isLeader);
        }

        foreach ((LookPicker picker, Func<int> reads, Func<string> _) in lines)
        {
            if (clock >= asked.GetValueOrDefault(picker))
            {
                picker.Show(reads());
            }
        }

        string? obstacle = words.Obstacle(Battle, match, [.. players.Select(line => line.State)]);
        problem!.Text = obstacle ?? (isLeader ? "Everything is ready." : "The leader begins the battle.");
        problem.AddThemeColorOverride("font_color", obstacle is null ? ui.Dim : new Color(1, 0.62f, 0.62f));
        start?.Disabled = obstacle is not null;
        List();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
        => clock += (float)delta;

    private void Lay(bool isLeader)
    {
        foreach (Node old in page.GetChildren())
        {
            page.RemoveChild(old);
            old.QueueFree();
        }

        lines.Clear();
        asked.Clear();
        listed = "";
        HBoxContainer columns = new();
        columns.AddThemeConstantOverride("separation", 40);
        page.AddChild(columns);
        about = Words(" ", ui.Text, 21, ui.Paper);
        LayBattle(Column(columns, "THE BATTLE"), isLeader);
        LayHero(Column(columns, "YOUR HERO"));
        page.AddChild(about);
        count = Words("", ui.Bold, 20, ui.Gold);
        page.AddChild(count);
        crowd = new GridContainer { Columns = 6 };
        crowd.AddThemeConstantOverride("h_separation", 12);
        crowd.AddThemeConstantOverride("v_separation", 2);
        page.AddChild(crowd);
        problem = Words("", ui.Bold, 20, ui.Dim);
        page.AddChild(problem);
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 16);
        page.AddChild(row);
        start = isLeader ? Act(row, "Start the battle", () => Started?.Invoke()) : null;
        back = Act(row, "Back to the lobby", () => Closed?.Invoke());
        LookPicker? wanted = lines.Select(line => line.Picker).FirstOrDefault(picker => !picker.IsLocked && (focused.Length == 0 || picker.Label == focused));
        ((Control?)wanted ?? back).GrabFocus();
    }

    private void LayBattle(VBoxContainer column, bool isLeader)
    {
        BattleDefinition battle = Battle;
        bool isLocked = !isLeader;
        int[] times = [.. battle.Times.Order()];
        int[] goals = [.. battle.Goals.Order()];
        Line(column, "Battle", [.. content.Battles.All.Select(kind => kind.Name)], null, isLocked, () => (int)match.Kind, RequestKind.Battle, value => value, () => Battle.Text);

        if (times.Length > 0)
        {
            Line(column, battle.TimeName, [.. times.Select(words.Span)], null, isLocked, () => Array.IndexOf(times, match.Time), RequestKind.Time, value => times[value], () => battle.Kind == BattleKind.Tournament ? "When it is over, whoever has more health left wins the fight." : "When it is over and the best are level, the next to pull ahead wins.");
        }

        if (goals.Length > 0)
        {
            Line(column, battle.GoalName, [.. goals.Select(goal => words.Goal(battle, goal))], null, isLocked, () => Array.IndexOf(goals, match.Goal), RequestKind.Goal, value => goals[value], () => battle.Kind == BattleKind.Tournament ? "How many fights it takes to go on." : "Whoever gets there first wins at once.");
        }

        if (battle.Kind == BattleKind.Teams)
        {
            Line(column, "Teams", ["Two", "Three", "Four"], null, isLocked, () => match.Teams - 2, RequestKind.Teams, value => value + 2, () => "Everyone picks their own team, on the other side of this page.");
        }

        if (battle.Kind == BattleKind.Tournament)
        {
            Line(column, "Each side", ["One fighter", "Two fighters"], null, isLocked, () => match.Partners - 1, RequestKind.Partners, value => value + 1, () => "Partners are drawn by lot. Whoever is left without one has the health of two.");
        }

        if (battle.OffersMonsters)
        {
            Line(column, "Monsters", ["Stay away", "Roam"], null, isLocked, () => match.HasMonsters ? 1 : 0, RequestKind.Monsters, value => value, () => "They go for everyone, and whoever defeats them scores.");
        }

        Line(column, "Weapons and skills", ["Each hero's own", "All for everyone"], null, isLocked, () => match.IsOpen ? 1 : 0, RequestKind.Open, value => value, () => "What a hero has found in the story, or all there is, whoever has found it. All weapons are equally strong.");
        Line(column, "Arena", [.. content.Arenas.All.Select(arena => arena.Name)], null, isLocked, () => match.Arena, RequestKind.Arena, value => value, () => "A larger one is taken by itself when there are too many players.");
    }

    private void LayHero(VBoxContainer column)
    {
        WeaponDefinition[] weapons = [.. content.Weapons.All.Where(weapon => weapon.Id == WeaponId.Blade || (weapon.Id != WeaponId.Bare && (match.IsOpen || self.Kit.Holds(weapon.Id))))];
        SkillId[] skills = [.. Enum.GetValues<SkillId>().Where(skill => skill == SkillId.None || match.IsOpen || self.Kit.Teaches(skill))];
        Dress[] clothes = [.. Enum.GetValues<Dress>().Where(dress => self.Kit.Holds(dress))];
        Line(column, "Weapon", [.. weapons.Select(weapon => weapon.Name)], null, weapons.Length < 2, () => Array.FindIndex(weapons, weapon => weapon.Id == self.Weapon), RequestKind.Hold, value => (int)weapons[value].Id, () => content.Weapons[self.Weapon].Text);
        Line(column, "Skill", [.. skills.Select(skill => skill == SkillId.None ? "None" : gear.Skill(skill).Name)], null, skills.Length < 2, () => Array.IndexOf(skills, self.Skill), RequestKind.Learn, value => (int)skills[value], () => self.Skill != SkillId.None ? gear.Skill(self.Skill).Text : skills.Length < 2 ? "Skills are found in the story." : "");

        if (clothes.Length > 1)
        {
            Line(column, "Clothes", [.. clothes.Select(dress => gear.Clothes(dress).Name)], null, false, () => Array.IndexOf(clothes, self.Dress), RequestKind.Dress, value => (int)clothes[value], () => gear.Clothes(self.Dress).Text);
        }

        if (match.Kind == BattleKind.Teams)
        {
            Line(column, "Team", [.. teams.Names.Take(match.Teams)], [.. teams.Colors.Take(match.Teams)], false, () => Math.Max(Side.Of(self.Side).Team - 1, 0), RequestKind.Team, value => value + 1, () => $"You fight for {teams.Name(Side.Of(self.Side).Team)}.");
        }

        column.AddChild(Words(match.IsOpen ? "For this battle everyone can use everything." : "A hero brings the weapons, clothes and skills found in the story. Everyone has the Blade, and nobody is tougher or strikes harder than others.", ui.Text, 18, ui.Dim));
    }

    private void Line(VBoxContainer column, string label, IReadOnlyList<string> names, IReadOnlyList<Color>? colors, bool isLocked, Func<int> reads, RequestKind kind, Func<int, int> value, Func<string> tells)
    {
        LookPicker picker = new(ui, label, names, colors, Math.Max(reads(), 0)) { CustomMinimumSize = new Vector2(lineWidth, 34), IsLocked = isLocked };
        picker.Picked += choice =>
        {
            // The host is given a moment to answer before the line shows what is so again.
            asked[picker] = clock + patience;
            Asked?.Invoke(kind, value(choice));
            Moved?.Invoke();
        };
        picker.FocusEntered += () =>
        {
            focused = label;
            about!.Text = tells();
        };
        picker.MouseEntered += () => about!.Text = tells();
        column.AddChild(picker);
        lines.Add((picker, () => Math.Max(reads(), 0), tells));
    }

    // Who is there, in the colors of their teams.
    private void List()
    {
        string now = string.Join('|', players.Select(line => $"{line.Id}/{line.Name}/{line.State.Side}")) + $"/{match.Leader}/{match.Kind}";

        if (listed != now)
        {
            listed = now;
            count!.Text = $"{players.Count} of {Tuning.MaxPlayers} players";

            foreach (Node old in crowd!.GetChildren())
            {
                crowd.RemoveChild(old);
                old.QueueFree();
            }

            foreach (ScoreLine line in players.OrderBy(line => Side.Of(line.State.Side).Team).ThenBy(line => line.Id))
            {
                Color? tint = match.Kind == BattleKind.Teams ? teams.Color(Side.Of(line.State.Side).Team) : null;
                Label name = Words(line.Id == match.Leader ? $"{line.Name} (leader)" : line.Name, ui.Bold, 18, tint?.Lightened(0.2f) ?? ui.Paper);
                name.CustomMinimumSize = new Vector2(184, 0);
                name.AutowrapMode = TextServer.AutowrapMode.Off;
                name.ClipText = true;
                crowd.AddChild(name);
            }
        }

        if (lines.Find(line => line.Picker.HasFocus()) is { Picker: not null } current)
        {
            about!.Text = current.About();
        }
    }

    private VBoxContainer Column(Container columns, string title)
    {
        VBoxContainer column = new() { CustomMinimumSize = new Vector2(lineWidth, 0) };
        column.AddThemeConstantOverride("separation", 5);
        column.AddChild(Words(title, ui.Title, 30, ui.Gold));
        columns.AddChild(column);
        return column;
    }

    private Button Act(Container row, string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(300, 52) };
        button.Pressed += pressed;
        row.AddChild(button);
        return button;
    }

    private Label Words(string text, Font font, int size, Color color)
    {
        Label label = new() { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        return label;
    }
}
