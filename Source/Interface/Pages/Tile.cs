namespace Markwardt.LingeringSky;

/// <summary>Something on a page that the cursor rests on and that can be chosen. The mouse takes the cursor along.</summary>
internal abstract partial class Tile : Button
{
    /// <summary>Builds the tile.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="box">Where on the page it is.</param>
    /// <param name="name">What is written on it.</param>
    protected Tile(Flourish art, Rect2 box, string name)
    {
        Art = art;
        Position = box.Position;
        Size = box.Size;
        Text = name;
        ClipText = true;

        // It is drawn by hand. The name is still that of a button, for whoever looks for one.
        foreach (string style in new[] { "normal", "hover", "pressed", "focus", "disabled", "hover_pressed" })
        {
            AddThemeStyleboxOverride(style, new StyleBoxEmpty());
        }

        foreach (string color in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_disabled_color", "font_hover_pressed_color" })
        {
            AddThemeColorOverride(color, Colors.Transparent);
        }

        MouseEntered += () =>
        {
            if (FocusMode != FocusModeEnum.None)
            {
                GrabFocus();
            }
        };
    }

    private float glow;

    /// <summary>The icon on it.</summary>
    public IconId Emblem { get; set; }

    /// <summary>Whether it stands for what is in use.</summary>
    public bool IsChosen { get; set; }

    /// <summary>Whether there is nothing in it.</summary>
    public bool IsFaint { get; set; }

    /// <summary>Whether the player has not looked at it yet.</summary>
    public bool IsNew { get; set; }

    /// <summary>What it is decorated with.</summary>
    protected Flourish Art { get; }

    /// <summary>The fonts and colors.</summary>
    protected IUiKit Ui => Art.Ui;

    /// <summary>The seconds it has been shown for.</summary>
    protected float Clock { get; private set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (IsVisibleInTree())
        {
            Clock += (float)delta;
            glow = Mathf.MoveToward(glow, HasFocus() ? 1 : 0, (float)delta * 8);
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
        => Render(glow * glow * (3 - (2 * glow)));

    /// <summary>Draws the tile.</summary>
    /// <param name="glow">How far the cursor has come to rest on it, from zero to one.</param>
    protected abstract void Render(float glow);

    /// <summary>Marks the tile as new, if it is.</summary>
    /// <param name="at">Where the mark goes.</param>
    protected void Herald(Vector2 at)
    {
        if (IsNew)
        {
            float beat = 0.5f + (0.5f * MathF.Sin(Clock * 5));
            Art.Shine(this, at, Vector2.One * 34, Ui.Gold with { A = 0.3f + (0.4f * beat) });
            Art.Diamond(this, at, 7, Ui.Gold);
            Art.Diamond(this, at, 3.5f, Colors.White);
        }
    }
}
