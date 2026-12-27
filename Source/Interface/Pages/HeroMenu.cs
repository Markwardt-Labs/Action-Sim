namespace Markwardt.LingeringSky;

/// <summary>The pages of the hero, with a tab for each, over a world that has gone out of focus. The story goes on while they are open.</summary>
internal sealed partial class HeroMenu : Control
{
    /// <summary>Builds the pages.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="content">The game content.</param>
    /// <param name="kit">Knows the shaders.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="wardrobe">Knows what clothes look like.</param>
    public HeroMenu(IUiKit ui, IInputBindings keys, IGameContent content, IModelKit kit, IWorldViews views, IWardrobe wardrobe)
    {
        this.ui = ui;
        this.keys = keys;
        art = new Flourish(ui, keys);
        ui.Prepare();
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        Visible = false;
        dusk = new ShaderMaterial { Shader = kit.Shader("Dusk") };
        ColorRect shade = new() { Material = dusk, MouseFilter = MouseFilterEnum.Ignore };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);
        board = new Control { Size = HeroPage.Room, MouseFilter = MouseFilterEnum.Ignore };
        AddChild(board);
        frame = new Control { Size = HeroPage.Room, MouseFilter = MouseFilterEnum.Ignore };
        board.AddChild(frame);
        frame.Draw += Frame;
        stage = new HeroStage(art, views, wardrobe);
        board.AddChild(stage);
        ThingBook book = new(content);

        foreach ((HeroTab tab, IconId icon, HeroPage page) in new (HeroTab, IconId, HeroPage)[]
        {
            (HeroTab.Hero, IconId.Hero, new GearPage(art, content, book)),
            (HeroTab.Bag, IconId.Bag, new BagPage(art, book, news)),
            (HeroTab.Skills, IconId.Skills, new SkillPage(art, content)),
            (HeroTab.Journey, IconId.Journey, new JourneyPage(art)),
            (HeroTab.Party, IconId.Party, new PartyPage(art, content)),
            (HeroTab.Guide, IconId.Guide, new GuidePage(art, keys))
        })
        {
            page.Size = HeroPage.Room;
            page.MouseFilter = MouseFilterEnum.Ignore;
            page.Visible = false;
            page.Asked += (kind, value) => Asked?.Invoke(kind, value);
            page.Eaten += code => Eaten?.Invoke(code);
            page.Moved += () => Moved?.Invoke();
            page.Confirmed += () => Confirmed?.Invoke();
            page.Denied += () => Denied?.Invoke();
            board.AddChild(page);
            pages.Add(tab, page);
            TabTile tile = new(art, new Rect2(108 + ((int)tab * 178), 34, 178, 60), tab.ToString()) { Emblem = icon };
            tile.Pressed += () => Turn(tab);
            board.AddChild(tile);
            tabs.Add(tab, tile);
        }
    }

    private readonly IUiKit ui;
    private readonly IInputBindings keys;
    private readonly Flourish art;
    private readonly StoryWords words = new();
    private readonly HeroNews news = new();
    private readonly ShaderMaterial dusk;
    private readonly Control board;
    private readonly Control frame;
    private readonly HeroStage stage;
    private readonly Dictionary<HeroTab, HeroPage> pages = [];
    private readonly Dictionary<HeroTab, TabTile> tabs = [];
    private readonly float turning = 0.009f;
    private readonly float stickTurning = 3.2f;
    private HeroStanding? now;
    private float clock;
    private float open;
    private float slide;
    private float hurt;
    private int health;

    /// <summary>The player wants to change something. The number says what to.</summary>
    public event Action<RequestKind, int>? Asked;

    /// <summary>The player wants to eat something.</summary>
    public event Action<CommandCode>? Eaten;

    /// <summary>The player wants back into the story.</summary>
    public event Action? Closed;

    /// <summary>The cursor or the page moved.</summary>
    public event Action? Moved;

    /// <summary>Something was chosen.</summary>
    public event Action? Confirmed;

    /// <summary>Something was chosen that cannot be had.</summary>
    public event Action? Denied;

    /// <summary>The page that is open, or was last.</summary>
    public HeroTab Tab { get; private set; }

    /// <summary>The page itself.</summary>
    public HeroPage Page => pages[Tab];

    /// <summary>Where the heroes stand.</summary>
    public HeroStage Stage => stage;

    /// <summary>Takes note of what the hero owns, open or not, to know later what is new.</summary>
    /// <param name="kit">What they own.</param>
    public void Notice(Kit kit)
        => news.Follow(kit);

    /// <summary>Opens the page that was open last.</summary>
    /// <param name="standing">How everything stands.</param>
    public void Open(HeroStanding standing)
    {
        Visible = true;
        open = 0;
        hurt = 0;
        health = standing.Self.Health;
        now = standing;
        stage.Face();
        Turn(Tab);
        Follow(standing, 0);
    }

    /// <summary>Closes the pages.</summary>
    public void Close()
    {
        Visible = false;
        stage.Rest();
    }

    /// <summary>Turns to a page.</summary>
    /// <param name="tab">Which.</param>
    public void Turn(HeroTab tab)
    {
        slide = tab > Tab ? 1 : tab < Tab ? -1 : 0;
        Tab = tab;

        foreach ((HeroTab other, HeroPage page) in pages)
        {
            page.Visible = other == tab;
            tabs[other].IsChosen = other == tab;
        }

        if (now is not null)
        {
            Page.Follow(now, 0);
        }

        Page.Begin();
        Moved?.Invoke();
    }

    /// <summary>Keeps up with how everything stands. To be called each frame the pages are open.</summary>
    /// <param name="standing">How it stands.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Follow(HeroStanding standing, float delta)
    {
        if (!Visible)
        {
            return;
        }

        now = standing;
        clock += delta;
        open = MathF.Min(1, open + (delta * 5));
        slide = Mathf.Lerp(slide, 0, 1 - MathF.Exp(-14 * delta));
        hurt = standing.Self.Health < health ? 1 : MathF.Max(0, hurt - (delta * 1.6f));
        health = standing.Self.Health;
        float ease = 1 - MathF.Pow(1 - open, 3);
        dusk.SetShaderParameter("strength", ease);
        dusk.SetShaderParameter("extent", Size);

        // The window can be wider or taller than the pages, which then stay in its middle.
        board.Position = ((Size - HeroPage.Room) * 0.5f) + new Vector2(0, 26 * (1 - ease));
        board.Modulate = new Color(1, 1, 1, ease);
        Page.Position = new Vector2(slide * 60, 0);
        Page.Modulate = new Color(1, 1, 1, 1 - MathF.Abs(slide));
        Page.Follow(standing, delta);
        stage.Show(standing, Page.Shot, Page.Stage, delta);
        stage.Position += Page.Position;
        stage.Modulate = Page.Modulate;
        tabs[HeroTab.Bag].IsNew = news.IsAny;
        float stick = Input.GetJoyAxis(0, JoyAxis.RightX);

        if (MathF.Abs(stick) > 0.25f)
        {
            stage.Turn(stick * stickTurning * delta);
        }

        frame.QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        // Before the engine sees them, which moves the cursor on with Tab, and in this order, since a bumper that opens the pages turns them once they are open.
        if (@event.IsActionPressed(keys.PageBack) || @event.IsActionPressed(keys.PageOn))
        {
            int count = Enum.GetValues<HeroTab>().Length;
            Turn((HeroTab)Mathf.PosMod((int)Tab + (@event.IsActionPressed(keys.PageOn) ? 1 : -1), count));
        }
        else if (@event.IsActionPressed(keys.Pack))
        {
            Closed?.Invoke();
        }
        else if (@event.IsActionPressed("ui_cancel") || @event.IsActionPressed(keys.Pause))
        {
            if (Page.Back())
            {
                Moved?.Invoke();
            }
            else
            {
                Closed?.Invoke();
            }
        }
        else if (@event is not InputEventKey || !Walk(@event))
        {
            return;
        }

        GetViewport()?.SetInputAsHandled();
    }

    /// <inheritdoc />
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion && motion.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            stage.Turn(motion.ScreenRelative.X * turning);
        }
    }

    // The keys a hero is walked with move the cursor as the arrows do.
    private bool Walk(InputEvent input)
    {
        foreach ((StringName action, Godot.Side side) in new[] { (keys.MoveLeft, Godot.Side.Left), (keys.MoveRight, Godot.Side.Right), (keys.MoveForward, Godot.Side.Top), (keys.MoveBack, Godot.Side.Bottom) })
        {
            if (input.IsActionPressed(action, true))
            {
                GetViewport().GuiGetFocusOwner()?.FindValidFocusNeighbor(side)?.GrabFocus();
                return true;
            }
        }

        return false;
    }

    private void Frame()
    {
        if (now is not { } standing)
        {
            return;
        }

        float wide = Size.X;
        float left = -board.Position.X;
        Color none = ui.Gold with { A = 0 };
        art.Fade(frame, new Rect2(left, 0, wide, 112), ui.Ink with { A = 0.62f }, ui.Ink with { A = 0.42f });
        art.Fade(frame, new Rect2(left, 111, wide * 0.72f, 2), ui.Gold with { A = 0.8f }, none);
        art.Key(frame, new Vector2(60, 64), "before");
        art.Key(frame, new Vector2(1184, 64), "next");
        Status(standing);
        art.Fade(frame, new Rect2(left, 838, wide, 62 + (Size.Y - 900)), ui.Ink with { A = 0.62f }, ui.Ink with { A = 0.42f });
        art.Fade(frame, new Rect2(left + (wide * 0.28f), 837, wide * 0.72f, 2), none, ui.Gold with { A = 0.8f });

        if (standing.IsHunted)
        {
            Color alarm = art.Worse.Lerp(Colors.White, 0.3f + (0.3f * MathF.Sin(clock * 7)));
            art.Shine(frame, new Vector2(190, 868), new Vector2(420, 90), art.Worse with { A = 0.35f });
            ui.Write(frame, ui.Bold, new Vector2(64, 875), "Something is after you", 23, alarm, outline: 5);
        }
        else
        {
            ui.Write(frame, ui.Text, new Vector2(64, 875), $"{words.Place(standing.Story.Scene)}, {words.Hour(standing.Story.Hour).ToLowerInvariant()}", 21, ui.Dim, outline: 4);
        }

        Hints();

        if (hurt > 0)
        {
            foreach ((float edge, Color from, Color to) in new[] { (left, art.Worse with { A = 0.7f * hurt }, art.Worse with { A = 0 }), (left + wide - 220, art.Worse with { A = 0 }, art.Worse with { A = 0.7f * hurt }) })
            {
                art.Fade(frame, new Rect2(edge, -board.Position.Y, 220, Size.Y), from, to);
            }
        }
    }

    // How the hero is, on every page, since nothing out there waits for them.
    private void Status(HeroStanding standing)
    {
        PlayerState self = standing.Self;

        // The page of the hero tells all of it already.
        if (Tab == HeroTab.Hero)
        {
            (string place, string chapter) = words.Title(TitleId.Chapter);
            ui.Write(frame, ui.Title, new Vector2(1240, 58), place, 24, ui.Paper, HorizontalAlignment.Right, 300, 5);
            ui.Write(frame, ui.Bold, new Vector2(1240, 82), chapter.ToUpperInvariant(), 15, ui.Gold, HorizontalAlignment.Right, 300, 4);
            return;
        }

        string name = standing.Party.FirstOrDefault(line => line.Id == standing.Own)?.Name ?? "";
        ui.Write(frame, ui.Title, new Vector2(1240, standing.IsSerious ? 58 : 72), name, 22, ui.Paper, HorizontalAlignment.Right, 300, 5);

        if (standing.IsSerious)
        {
            float share = self.Health / (float)Math.Max(self.MaxHealth, 1);
            art.Bar(frame, new Rect2(1310, 70, 224, 13), share, share < 0.3f ? art.Worse : new Color(0.36f, 0.86f, 0.46f));
            ui.Write(frame, ui.Bold, new Vector2(1230, 83), $"{self.Health}", 20, ui.Paper, HorizontalAlignment.Right, 70, 4);
        }
    }

    private void Hints()
    {
        List<(string Token, string Text)> hints = [];

        if (Page.Choice.Length > 0)
        {
            hints.Add(("choose", Page.Choice));
        }

        if (Page.Shot == StageShot.Own)
        {
            hints.Add(("turn", "Turn"));
        }

        hints.Add(("close", "Back to the story"));
        float left = 1540;

        foreach ((string token, string text) in Enumerable.Reverse(hints))
        {
            left -= MathF.Max(ui.Bold.GetStringSize(keys.Cap(token), HorizontalAlignment.Left, -1, 17).X + 16, 30) + 10 + ui.Text.GetStringSize(text, HorizontalAlignment.Left, -1, 19).X;
            art.Key(frame, new Vector2(left, 868), token, text);
            left -= 34;
        }
    }
}
