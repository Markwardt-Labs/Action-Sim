namespace Markwardt.LingeringSky;

/// <summary>
/// One line of a page of choices: what is chosen and the choice made, either one of a list of names or one of a row of colors. While the line has the focus, left and right change the choice, and so does a click on a color or beside the name.
/// </summary>
internal sealed partial class LookPicker : Control
{
    /// <summary>Builds the line.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="label">What is chosen here.</param>
    /// <param name="names">What each choice is called.</param>
    /// <param name="colors">The color of each choice, or null for choices that are told apart by their names.</param>
    /// <param name="chosen">The number of the choice made so far, which wraps around.</param>
    public LookPicker(IUiKit ui, string label, IReadOnlyList<string> names, IReadOnlyList<Color>? colors, int chosen)
    {
        this.ui = ui;
        this.names = names;
        this.colors = colors;
        Label = label;
        Chosen = Mathf.PosMod(chosen, names.Count);
        CustomMinimumSize = new Vector2(660, 30);
        FocusMode = FocusModeEnum.All;
        FocusEntered += QueueRedraw;
        FocusExited += QueueRedraw;
    }

    private readonly IUiKit ui;
    private readonly IReadOnlyList<string> names;
    private readonly IReadOnlyList<Color>? colors;
    private readonly float labelWidth = 200;

    /// <summary>The player made another choice.</summary>
    public event Action<int>? Picked;

    /// <summary>What is chosen here.</summary>
    public string Label { get; }

    /// <summary>The number of the choice made.</summary>
    public int Chosen { get; private set; }

    /// <summary>Whether the choice can only be read, not changed.</summary>
    public bool IsLocked
    {
        get => FocusMode == FocusModeEnum.None;
        set => FocusMode = value ? FocusModeEnum.None : FocusModeEnum.All;
    }

    /// <summary>What the choice made is called.</summary>
    public string Named => names[Chosen];

    /// <summary>Goes on to a choice further along, around the end and the start.</summary>
    /// <param name="by">How many choices further.</param>
    public void Step(int by)
        => Pick(Chosen + by);

    /// <summary>Makes a choice.</summary>
    /// <param name="choice">The number of the choice, which wraps around.</param>
    public void Pick(int choice)
    {
        int wrapped = Mathf.PosMod(choice, names.Count);

        if (wrapped != Chosen)
        {
            Chosen = wrapped;
            QueueRedraw();
            Picked?.Invoke(wrapped);
        }
    }

    /// <summary>Shows a choice that was made elsewhere, without telling anybody.</summary>
    /// <param name="choice">The number of the choice, which wraps around.</param>
    public void Show(int choice)
    {
        int wrapped = Mathf.PosMod(choice, names.Count);

        if (wrapped != Chosen)
        {
            Chosen = wrapped;
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _GuiInput(InputEvent @event)
    {
        if (IsLocked)
        {
            return;
        }

        if (@event.IsActionPressed("ui_left", true))
        {
            Step(-1);
            AcceptEvent();
        }
        else if (@event.IsActionPressed("ui_right", true))
        {
            Step(1);
            AcceptEvent();
        }
        else if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
        {
            GrabFocus();
            float along = (click.Position.X - labelWidth) / (Size.X - labelWidth);

            if (along >= 0 && colors is null)
            {
                Step(along < 0.5f ? -1 : 1);
            }
            else if (along >= 0)
            {
                Pick(Math.Min((int)(along * names.Count), names.Count - 1));
            }

            AcceptEvent();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        bool isFocused = HasFocus();
        float room = Size.X - labelWidth;

        if (isFocused)
        {
            ui.Slab(this, new Rect2(-8, 1, Size.X + 10, Size.Y - 2), ui.Gold with { A = 0.16f }, 0.12f);
        }

        ui.Write(this, isFocused ? ui.Bold : ui.Text, new Vector2(4, 22), Label, 20, isFocused ? ui.Gold : ui.Paper, outline: 4);

        if (IsLocked)
        {
            ui.Write(this, ui.Bold, new Vector2(labelWidth + 24, 22), Named, 20, ui.Paper, HorizontalAlignment.Center, room - 150, 4);
            return;
        }

        if (colors is null)
        {
            ui.Write(this, ui.Bold, new Vector2(labelWidth + 4, 22), "<", 20, ui.Gold, outline: 4);
            ui.Write(this, ui.Bold, new Vector2(labelWidth + 24, 22), Named, 20, ui.Paper, HorizontalAlignment.Center, room - 150, 4);
            ui.Write(this, ui.Bold, new Vector2(Size.X - 122, 22), ">", 20, ui.Gold, outline: 4);
            ui.Write(this, ui.Text, new Vector2(Size.X - 92, 21), $"{Chosen + 1} / {names.Count}", 16, ui.Dim, HorizontalAlignment.Right, 86, 3);
            return;
        }

        float step = room / colors.Count;

        for (int index = 0; index < colors.Count; index++)
        {
            bool isChosen = index == Chosen;
            Rect2 box = new(labelWidth + (index * step) + 2, isChosen ? 2 : 7, step - 5, Size.Y - (isChosen ? 4 : 14));
            ui.Slab(this, box, colors[index], 0.2f);

            if (isChosen)
            {
                ui.Edge(this, box, ui.Paper, 2.5f, 0.2f);
            }
        }

        ui.Write(this, ui.Text, new Vector2(labelWidth - 104, 21), Named, 15, ui.Dim, HorizontalAlignment.Right, 94, 3);
    }
}
