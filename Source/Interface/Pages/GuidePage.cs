namespace Markwardt.LingeringSky;

/// <summary>Everything the hero was taught so far, to be read again, and the whole list of the controls.</summary>
internal sealed partial class GuidePage : HeroPage
{
    /// <summary>Builds the page.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="keys">The input actions.</param>
    public GuidePage(Flourish art, IInputBindings keys)
        : base(art)
    {
        controls = new ControlsList(art.Ui, keys) { Position = new Vector2(608, 208), Visible = false };
        AddChild(controls);

        foreach (HintId lesson in words.Lessons.Select(entry => entry.Lesson).Concat([HintId.Roll, HintId.Riposte, HintId.SpringUp]))
        {
            Line(lesson, words.Hint(lesson).Head, icons.GetValueOrDefault(lesson));
        }

        Line(HintId.None, "All controls", IconId.Guide);
    }

    private readonly StoryWords words = new();
    private readonly ControlsList controls;
    private readonly List<(HintId Lesson, RowTile Row)> rows = [];
    private readonly Rect2 plate = new(560, 132, 980, 678);
    private readonly Dictionary<HintId, IconId> icons = new()
    {
        [HintId.Move] = IconId.Boot,
        [HintId.Talk] = IconId.Talk,
        [HintId.Sprint] = IconId.Sprint,
        [HintId.Gear] = IconId.Bag,
        [HintId.Punt] = IconId.Oar,
        [HintId.Strike] = IconId.Combo,
        [HintId.Hold] = IconId.Charge,
        [HintId.Knife] = IconId.Knife,
        [HintId.Pole] = IconId.Pole,
        [HintId.Mallet] = IconId.Mallet,
        [HintId.Jump] = IconId.SpringUp,
        [HintId.Lock] = IconId.Sight,
        [HintId.Guard] = IconId.Block,
        [HintId.Step] = IconId.Step,
        [HintId.Eat] = IconId.Bread,
        [HintId.Raise] = IconId.Hand,
        [HintId.Roll] = IconId.Roll,
        [HintId.Riposte] = IconId.Riposte,
        [HintId.SpringUp] = IconId.SpringUp
    };

    private HintId pointed = HintId.Move;

    /// <inheritdoc />
    public override void Begin()
        => rows.First(entry => entry.Lesson == pointed).Row.GrabFocus();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (pointed != HintId.None)
        {
            (string head, string text) = words.Hint(pointed);
            Art.Panel(this, plate);
            Vector2 middle = new(plate.GetCenter().X, plate.Position.Y + 206);
            Art.Exhibit(this, icons.GetValueOrDefault(pointed), middle, 200, Clock, Ui.Gold);
            Ui.Write(this, Ui.Title, new Vector2(plate.Position.X, plate.Position.Y + 410), head, 40, Ui.Paper, HorizontalAlignment.Center, plate.Size.X, 7);
            Art.Fade(this, new Rect2(middle.X - 300, plate.Position.Y + 434, 300, 2), Ui.Gold with { A = 0 }, Ui.Gold with { A = 0.7f });
            Art.Fade(this, new Rect2(middle.X, plate.Position.Y + 434, 300, 2), Ui.Gold with { A = 0.7f }, Ui.Gold with { A = 0 });
            Art.Write(this, new Vector2(plate.Position.X + 130, plate.Position.Y + 490), text, 29, plate.Size.X - 260, Ui.Paper, true);
            return;
        }

        Art.Panel(this, plate);
        Art.Heading(this, plate.Position + new Vector2(48, 52), "All controls", 880, 24);
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
        controls.Visible = pointed == HintId.None;
        RowTile[] shown = [.. rows.Where(entry => IsTaught(entry.Lesson, now)).Select(entry => entry.Row)];
        float pace = MathF.Min(46, 678f / shown.Length);

        foreach ((HintId lesson, RowTile row) in rows)
        {
            int place = Array.IndexOf(shown, row);
            row.Visible = place >= 0;
            row.IsChosen = lesson == pointed;

            if (row.Visible)
            {
                row.Position = new Vector2(60, 132 + (place * pace));
                row.Size = new Vector2(470, pace - 5);
            }
        }
    }

    private bool IsTaught(HintId lesson, HeroStanding now)
        => lesson switch
        {
            HintId.None => true,
            HintId.Roll => now.Self.Skill == SkillId.Roll,
            HintId.Riposte => now.Self.Skill == SkillId.Riposte,
            HintId.SpringUp => now.Self.Skill == SkillId.SpringUp,
            _ => words.Lessons.First(entry => entry.Lesson == lesson).From <= now.Story.Beat
        };

    private void Line(HintId lesson, string name, IconId icon)
    {
        RowTile row = Put(new RowTile(Art, new Rect2(60, 132, 470, 34), name) { Emblem = icon, Letters = 20 });
        row.FocusEntered += () => pointed = lesson;
        rows.Add((lesson, row));
    }
}
