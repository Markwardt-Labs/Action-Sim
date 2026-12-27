namespace Markwardt.LingeringSky;

/// <summary>The page a player makes the hero of a journey on, with whoever else has come and whether they are ready. The story begins once everybody has locked in.</summary>
internal sealed partial class FittingScreen : Control
{
    /// <summary>Builds the page.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="wardrobe">What players pick their looks from.</param>
    public FittingScreen(IUiKit ui, IWardrobe wardrobe)
    {
        this.ui = ui;
        this.wardrobe = wardrobe;
        outfitter = new Outfitter(wardrobe, wardrobe.Starter, true);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        Visible = false;
        panel = new PanelContainer { Position = new Vector2(44, 40), CustomMinimumSize = new Vector2(712, 0) };
        AddChild(panel);
        PanelContainer company = new() { Position = new Vector2(790, 40), CustomMinimumSize = new Vector2(766, 0) };
        AddChild(company);
        party = new VBoxContainer();
        party.AddThemeConstantOverride("separation", 4);
        company.AddChild(party);
        told = Words("", ui.Bold, 26, ui.Gold);
        told.HorizontalAlignment = HorizontalAlignment.Center;
        told.MouseFilter = MouseFilterEnum.Ignore;
        told.AddThemeColorOverride("font_outline_color", ui.Ink);
        told.AddThemeConstantOverride("outline_size", 8);
        AddChild(told);
        told.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
        told.OffsetLeft = 770;
        told.OffsetTop = -96;
        told.OffsetBottom = -40;
    }

    private readonly IUiKit ui;
    private readonly IWardrobe wardrobe;
    private readonly PanelContainer panel;
    private readonly VBoxContainer party;
    private readonly Label told;
    private readonly List<LookPicker> pickers = [];
    private readonly float patience = 0.2f;
    private readonly float turning = 0.009f;
    private readonly float stickTurning = 3.2f;
    private Outfitter outfitter;
    private Appearance? sent;
    private Button? finish;
    private string focused = "";
    private string listed = "";
    private float clock;
    private float sentAt;
    private bool isGathering;
    private bool isOfHead;

    /// <summary>The hero looks different now.</summary>
    public event Action<Appearance>? Dressed;

    /// <summary>The player is ready, or wants to go on after all.</summary>
    public event Action<bool>? Locked;

    /// <summary>The player turns the hero, by so many radians.</summary>
    public event Action<float>? Turned;

    /// <summary>A choice was changed.</summary>
    public event Action? Moved;

    /// <summary>Something was confirmed.</summary>
    public event Action? Confirmed;

    /// <summary>What the hero looks like.</summary>
    public Appearance Look => outfitter.Look;

    /// <summary>Whether the player has locked in.</summary>
    public bool IsLocked { get; private set; }

    /// <summary>What the player wants to see.</summary>
    public FittingShot Shot => IsLocked ? FittingShot.Party : isOfHead ? FittingShot.Head : FittingShot.Body;

    /// <summary>Opens the page.</summary>
    /// <param name="look">The look to begin with, which the host knows of.</param>
    /// <param name="isNew">Whether the hero has not been on any journey yet.</param>
    public void Open(Appearance look, bool isNew)
    {
        outfitter = new Outfitter(wardrobe, look, isNew);
        sent = look;
        focused = "";
        listed = "";
        IsLocked = false;
        Visible = true;
        Lay();
    }

    /// <summary>Takes the focus back, after something else lay over the page.</summary>
    public void Resume()
        => (pickers.Find(picker => !picker.IsLocked && picker.Label == focused) ?? (Control?)finish)?.GrabFocus();

    /// <summary>Keeps up with what the host tells. To be called each frame.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="players">Who is there.</param>
    /// <param name="own">The player's own entity.</param>
    /// <param name="port">The port friends join on, when the story is told in this game.</param>
    public void Follow(StoryState story, IReadOnlyDictionary<int, RosterName> players, int own, int? port)
    {
        if (isGathering != story.IsGathering)
        {
            isGathering = story.IsGathering;
            Lay();
        }

        string[] waiting = [.. players.Where(player => player.Key != own && story.IsDesigning(player.Key)).OrderBy(player => player.Key).Select(player => player.Value.Name)];
        told.Text = !IsLocked ? "" : !isGathering ? "On your way..." : waiting.Length > 0 ? $"Waiting for {string.Join(" and ", waiting)}" : "The story begins";
        string now = string.Join('|', players.Select(player => $"{player.Key}/{player.Value.Name}/{IsReady(player.Key)}")) + $"/{own}/{port}/{isGathering}";

        if (now != listed)
        {
            listed = now;
            List(players, own, IsReady, port);
        }

        bool IsReady(int id)
            => id == own ? IsLocked : !story.IsDesigning(id);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        clock += (float)delta;

        if (sent != Look && clock - sentAt >= patience)
        {
            Tell();
        }

        float stick = Input.GetJoyAxis(0, JoyAxis.RightX);

        if (MathF.Abs(stick) > 0.25f)
        {
            Turned?.Invoke(stick * stickTurning * (float)delta);
        }
    }

    /// <inheritdoc />
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion && motion.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            Turned?.Invoke(motion.ScreenRelative.X * turning);
        }
    }

    // Leafing through a list sends only where it comes to rest for a moment, not every step.
    private void Tell()
    {
        if (sent != Look)
        {
            sent = Look;
            sentAt = clock;
            Dressed?.Invoke(Look);
        }
    }

    private void Lock(bool isLocked)
    {
        Tell();
        IsLocked = isLocked;
        Confirmed?.Invoke();
        Locked?.Invoke(isLocked);
        Lay();
    }

    // One line for every choice, and under the hair and the outfit one for the color of each of their parts.
    private void Lay()
    {
        foreach (Node old in panel.GetChildren())
        {
            panel.RemoveChild(old);
            old.QueueFree();
        }

        pickers.Clear();
        VBoxContainer page = new();
        page.AddThemeConstantOverride("separation", 10);
        panel.AddChild(page);
        page.AddChild(Words("YOUR HERO", ui.Title, 38, ui.Gold));
        VBoxContainer lines = new();
        lines.AddThemeConstantOverride("separation", 2);
        page.AddChild(lines);
        HairStyle hair = wardrobe.Hair(Look);
        OutfitStyle outfit = wardrobe.Outfit(Look);
        Line(lines, "Body", LookPart.Body, ["Masculine", "Feminine"], null, false);
        Line(lines, "Face", LookPart.Face, [.. wardrobe.Faces.Select(face => face.Name)], null, true);
        Line(lines, "Eyes", LookPart.Eyes, wardrobe.EyeColors, true);
        Line(lines, "Skin", LookPart.Skin, wardrobe.Skins, true);
        Line(lines, "Hair and headwear", LookPart.Hair, [.. wardrobe.Hairs.Select(style => style.Name)], null, true);
        Line(lines, "Hair color", LookPart.HairColor, wardrobe.HairColors, true);

        for (int index = 0; index < hair.Parts.Count; index++)
        {
            Line(lines, $"    {hair.Parts[index].Name}", LookPart.HeadFirst + index, wardrobe.Dyes, true);
        }

        Line(lines, "Outfit", LookPart.Outfit, [.. wardrobe.Outfits.Select(style => style.Name)], null, false);

        for (int index = 0; index < outfit.Parts.Count; index++)
        {
            Line(lines, $"    {outfit.Parts[index].Name}", LookPart.OutfitFirst + index, wardrobe.Dyes, false);
        }

        CheckButton mix = new() { Text = $"Any hair and outfit on either body: {(outfitter.IsMixed ? "on" : "off")}", ButtonPressed = outfitter.IsMixed, Disabled = IsLocked };
        mix.AddThemeFontSizeOverride("font_size", 20);
        mix.FocusEntered += () => focused = "";
        mix.Toggled += isMixed =>
        {
            outfitter.Mix(isMixed);
            Moved?.Invoke();
            Lay();
        };
        page.AddChild(mix);
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 14);
        page.AddChild(row);
        Act(row, "Surprise me", () => Change(() => outfitter.Roll(Random.Shared))).Disabled = IsLocked;
        Act(row, "Start over", () => Change(outfitter.Restart)).Disabled = IsLocked;
        finish = Act(row, IsLocked && isGathering ? "Change something" : "Lock in", () => Lock(!IsLocked));
        finish.Disabled = IsLocked && !isGathering;
        Label hint = Words("Drag beside this page, or push the right stick, to turn your hero.", ui.Text, 17, ui.Dim);
        page.AddChild(hint);
        panel.Size = Vector2.Zero;
        (pickers.Find(picker => !picker.IsLocked && picker.Label == focused) ?? (IsLocked ? finish : (Control)pickers[0])).GrabFocus();
    }

    private void Line(Container lines, string label, LookPart part, IReadOnlyList<Swatch> colors, bool isOfHead)
        => Line(lines, label, part, [.. colors.Select(color => color.Name)], [.. colors.Select(color => color.Color)], isOfHead);

    private void Line(Container lines, string label, LookPart part, IReadOnlyList<string> names, IReadOnlyList<Color>? colors, bool isHead)
    {
        int[] choices = [.. outfitter.Choices(part)];
        LookPicker picker = new(ui, label, [.. choices.Select(choice => names[choice])], colors, Math.Max(Array.IndexOf(choices, Look[part] % names.Count), 0)) { IsLocked = IsLocked };
        picker.FocusEntered += () =>
        {
            focused = label;
            isOfHead = isHead;
        };
        picker.Picked += choice =>
        {
            outfitter.Pick(part, choices[choice]);
            Moved?.Invoke();

            // Another outfit, or another way to wear the hair, has other parts to give colors to, and another body wears others.
            if (part is LookPart.Body or LookPart.Hair or LookPart.Outfit)
            {
                Lay();
            }
        };
        pickers.Add(picker);
        lines.AddChild(picker);
    }

    private void Change(Action change)
    {
        change();
        Confirmed?.Invoke();
        Lay();
    }

    private void List(IReadOnlyDictionary<int, RosterName> players, int own, Func<int, bool> isReady, int? port)
    {
        foreach (Node old in party.GetChildren())
        {
            party.RemoveChild(old);
            old.QueueFree();
        }

        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        party.AddChild(row);
        row.AddChild(Words("THE PARTY", ui.Title, 24, ui.Gold));

        foreach ((int id, RosterName player) in players.OrderBy(player => player.Key))
        {
            row.AddChild(new Control { CustomMinimumSize = new Vector2(8, 0) });
            row.AddChild(Words(player.Name, ui.Bold, 20, id == own ? ui.Gold : ui.Paper));
            row.AddChild(Words(isReady(id) ? "ready" : "choosing", ui.Text, 18, isReady(id) ? new Color(0.62f, 0.94f, 0.66f) : ui.Dim));
        }

        if (isGathering && players.Count < Tuning.PartySize)
        {
            party.AddChild(Words($"Friends can still come: Story Mode, Join a friend's story{(port is { } open ? $", or your address and the port {open}" : "")}.", ui.Text, 17, ui.Dim));
        }

        if (party.GetParent() is Control company)
        {
            company.Size = Vector2.Zero;
        }
    }

    private Button Act(Container row, string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(200, 52) };
        button.Pressed += pressed;
        button.FocusEntered += () => isOfHead = false;
        row.AddChild(button);
        return button;
    }

    private Label Words(string text, Font font, int size, Color color)
    {
        Label label = new() { Text = text };
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        return label;
    }
}
