namespace Markwardt.ActionSim;

/// <summary>What the hero carries: tools, charms and clothes to change, and the skill and the keepsakes to look at. The story goes on while it is open.</summary>
internal sealed partial class PackScreen : Control
{
    /// <summary>Builds the screen.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="content">The game content.</param>
    public PackScreen(IUiKit ui, IGameContent content)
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
        PanelContainer panel = new() { CustomMinimumSize = new Vector2(1120, 0) };
        middle.AddChild(panel);
        page = new VBoxContainer();
        page.AddThemeConstantOverride("separation", 16);
        panel.AddChild(page);
    }

    private readonly IUiKit ui;
    private readonly IGameContent content;
    private readonly GearWords words = new();
    private readonly VBoxContainer page;
    private readonly List<Button> buttons = [];
    private Label? about;
    private string laid = "";
    private int focused;

    /// <summary>The player wants to change something. The number says what to.</summary>
    public event Action<RequestKind, int>? Asked;

    /// <summary>The player wants back into the story.</summary>
    public event Action? Closed;

    /// <summary>Opens the pack.</summary>
    /// <param name="self">The hero.</param>
    /// <param name="canChange">Whether tools and charms can be changed right now.</param>
    public void Open(PlayerState self, bool canChange)
    {
        focused = 0;
        laid = "";
        Visible = true;
        Follow(self, canChange);
    }

    /// <summary>Keeps up with what the hero carries.</summary>
    /// <param name="self">The hero.</param>
    /// <param name="canChange">Whether tools and charms can be changed right now.</param>
    public void Follow(PlayerState self, bool canChange)
    {
        string now = $"{self.Kit}/{self.Weapon}/{self.Charms}/{self.Dress}/{self.Skill}/{self.Energy}/{self.Bread}/{self.Jam}/{canChange}";

        if (!Visible || now == laid)
        {
            return;
        }

        laid = now;
        Lay(self, canChange);
    }

    private void Lay(PlayerState self, bool canChange)
    {
        foreach (Node old in page.GetChildren())
        {
            page.RemoveChild(old);
            old.QueueFree();
        }

        buttons.Clear();
        page.AddChild(Words("Your pack", ui.Title, 40, ui.Gold));
        HBoxContainer columns = new();
        columns.AddThemeConstantOverride("separation", 34);
        page.AddChild(columns);
        VBoxContainer tools = Column(columns, "Tools");

        foreach (WeaponDefinition weapon in content.Weapons.All.Where(weapon => weapon.Id > WeaponId.Bare && self.Kit.Holds(weapon.Id)))
        {
            Choice(tools, weapon.Name, weapon.Text, self.Weapon == weapon.Id, canChange, RequestKind.Hold, (int)weapon.Id);
        }

        VBoxContainer charms = Column(columns, "Charms, two at most");

        foreach (CharmId charm in Enum.GetValues<CharmId>().Where(charm => charm != CharmId.None && self.Kit.Holds(charm)))
        {
            (string name, string text) = words.Charm(charm);
            Choice(charms, name, text, self.FirstCharm == charm || self.SecondCharm == charm, canChange, RequestKind.Wear, (int)charm);
        }

        VBoxContainer clothes = Column(columns, "Clothes");

        foreach (Dress dress in Enum.GetValues<Dress>().Where(dress => self.Kit.Holds(dress)))
        {
            (string name, string text) = words.Clothes(dress);
            Choice(clothes, name, text, self.Dress == dress, true, RequestKind.Dress, (int)dress);
        }

        about = Words(" ", ui.Text, 23, ui.Paper);
        page.AddChild(about);
        Kit[] kept = [.. new[] { Kit.Top, Kit.OarBlade, Kit.Doll }.Where(thing => self.Kit.HasFlag(thing))];
        List<string> lines = [$"In the bag: bread x{self.Bread}, jam x{self.Jam}" + (kept.Length > 0 ? $", {string.Join(", ", kept.Select(thing => words.Find(thing).ToLowerInvariant()))}" : "")];

        if (self.Skill != SkillId.None)
        {
            (string name, string text) = words.Skill(self.Skill);
            lines.Add($"{name}, trained with all {self.Energy} of your echo energy. {text}");
        }
        else if (self.Energy > 0)
        {
            lines.Add($"Echo energy: {self.Energy}. Nothing is trained with it yet.");
        }

        if (!canChange)
        {
            lines.Add("Tools and charms stay where they are while something is after you.");
        }

        foreach (string line in lines)
        {
            page.AddChild(Words(line, ui.Text, 21, ui.Dim));
        }

        Button back = new() { Text = "Back to the story", CustomMinimumSize = new Vector2(340, 52), SizeFlagsHorizontal = SizeFlags.ShrinkBegin };
        back.Pressed += () => Closed?.Invoke();
        page.AddChild(back);
        buttons.Add(back);
        int place = Math.Clamp(focused, 0, buttons.Count - 1);

        for (int index = 0; index < buttons.Count; index++)
        {
            int own = index;
            buttons[index].FocusEntered += () => focused = own;
        }

        buttons[place].GrabFocus();
    }

    private VBoxContainer Column(Container columns, string title)
    {
        VBoxContainer column = new() { CustomMinimumSize = new Vector2(330, 0) };
        column.AddThemeConstantOverride("separation", 9);
        column.AddChild(Words(title, ui.Bold, 22, ui.Gold));
        columns.AddChild(column);
        return column;
    }

    private void Choice(Container column, string name, string text, bool isChosen, bool isEnabled, RequestKind kind, int value)
    {
        Button button = new() { Text = name, ToggleMode = true, ButtonPressed = isChosen, CustomMinimumSize = new Vector2(330, 48), Alignment = HorizontalAlignment.Left };

        if (isChosen)
        {
            button.AddThemeColorOverride("font_color", ui.Gold);
            button.AddThemeColorOverride("font_pressed_color", ui.Gold);
        }

        button.FocusEntered += () => about!.Text = text;
        button.MouseEntered += () => about!.Text = text;
        button.Pressed += () =>
        {
            // The host decides, so the button shows what is so and not what was asked for.
            button.SetPressedNoSignal(isChosen);

            if (isEnabled)
            {
                Asked?.Invoke(kind, value);
            }
        };
        column.AddChild(button);
        buttons.Add(button);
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
