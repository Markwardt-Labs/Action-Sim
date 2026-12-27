namespace Markwardt.LingeringSky;

/// <summary>What somebody says to the player, written out letter by letter in a bubble that floats beside their head, and the answers there are, in smaller ones beside the hero.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the voices go.</param>
internal sealed partial class DialogPanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly float pointing = 42;
    private readonly float fadeTicks = 34;
    private readonly float dusk = 0.45f;
    private readonly BubblePainter painter = new(hud.Ui);
    private readonly BubbleSight sight = new(hud);
    private readonly BubbleSeat seat = new();
    private readonly BubbleSeat answers = new();
    private readonly int size = 27;
    private readonly int most = 3;
    private readonly float rowHeight = 33;
    private readonly float replyHeight = 46;
    private readonly float replyGap = 9;
    private readonly Vector2 margin = new(34, 24);
    private readonly TextFlow[] flows = [.. new[] { 330f, 430, 530, 640 }.Select(width => new TextFlow(hud.Ui.Text, 27, width))];
    private readonly Dictionary<TextPace, float> paces = new() { [TextPace.Slow] = 26, [TextPace.Normal] = 46, [TextPace.Fast] = 92 };
    private readonly int lettersPerSyllable = 4;
    private TalkId talk;
    private int line = -1;
    private float shown;
    private int spoken;
    private int choice;
    private float open;
    private string said = "";
    private Townsfolk? who;
    private IReadOnlyList<TalkChoice> choices = [];
    private bool isAnswered;
    private IReadOnlyList<string> rows = [];
    private BubbleShape shape;
    private BubbleAnchor? anchor;
    private Color accent;
    private float age;
    private Rect2 replies;

    /// <summary>Gets the line that is shown, or nothing.</summary>
    public string Line => talk == TalkId.None ? "" : said;

    /// <summary>Gets whose line is shown, or null when nobody says it.</summary>
    public Townsfolk? Who => talk == TalkId.None ? null : who;

    /// <summary>Whether the line is still being written out.</summary>
    public bool IsWriting => talk != TalkId.None && shown < said.Length;

    /// <summary>Gets the answer the cursor is on.</summary>
    public int Choice => choice;

    /// <summary>Whether the player is asked for an answer.</summary>
    public bool IsAsking => talk != TalkId.None && choices.Count > 0 && shown >= said.Length && !isAnswered;

    /// <summary>Gets the place of the bubble in the picture, which is empty while nothing is said.</summary>
    public Rect2 Box { get; private set; }

    /// <summary>Gets where the tail of the bubble ends, or null when it has none because nobody is there who says it.</summary>
    public Vector2? Tip { get; private set; }

    /// <summary>Gets the place all the answers take up together, which is empty while there are none.</summary>
    public Rect2 Replies => IsAsking ? replies : default;

    /// <inheritdoc />
    public override void _Ready()
    {
        base._Ready();
        Hud.Controls.Hurried += Hurry;
        Hud.Controls.Turned += Turn;
        Hud.Controls.Answered += Answer;
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        Hud.Controls.Hurried -= Hurry;
        Hud.Controls.Turned -= Turn;
        Hud.Controls.Answered -= Answer;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (open < 0.02f || said.Length == 0 || !Box.HasArea())
        {
            return;
        }

        IUiKit ui = Hud.Ui;

        // It springs up out of the mouth of whoever speaks, a little too large at first.
        float grown = Math.Clamp(age * 5.5f, 0, 1);
        float pop = grown >= 1 ? 1 : 0.55f + (0.45f * grown) + (0.16f * MathF.Sin(MathF.PI * grown));
        Vector2 root = Tip ?? Box.GetCenter();
        DrawSetTransform(root * (1 - pop), 0, Vector2.One * pop);
        painter.Paint(this, shape, Box, Tip, accent, open, Clock);

        if (who is { } speaker)
        {
            painter.Name(this, Box, Hud.Folk[speaker].Name, accent, open);
        }

        int left = (int)shown;
        float top = Box.Position.Y + margin.Y + 25;

        foreach (string row in rows)
        {
            string part = left >= row.Length ? row : row[..Math.Max(left, 0)];
            left -= row.Length + 1;

            if (part.Length > 0)
            {
                ui.Write(this, ui.Text, new Vector2(Box.Position.X + margin.X, top), part, size, painter.Letters(shape) with { A = open }, HorizontalAlignment.Left, -1, 0);
            }

            top += rowHeight;
        }

        if (!IsAsking && shown >= said.Length)
        {
            Vector2 mark = Box.End + new Vector2(-24, -17 + (MathF.Sin(Clock * 5) * 3));
            DrawPrimitive([mark + new Vector2(-8, -6), mark + new Vector2(8, -6), mark + new Vector2(0, 6)], [(who is null ? ui.Gold : accent) with { A = open }], []);
        }

        DrawSetTransform(Vector2.Zero, 0, Vector2.One);

        if (IsAsking)
        {
            Choices();
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        PlayerState? self = Hud.World.Self;
        TalkId now = self is { Action: PlayerAction.Talk } ? (TalkId)self.Param : TalkId.None;
        TalkDefinition? definition = now == TalkId.None ? null : Hud.Content.Talks.Find(now);

        if (definition?.At(self!.TalkLine) is { } told)
        {
            if (now != talk || self.TalkLine != line)
            {
                talk = now;
                line = self.TalkLine;
                said = told.Text;
                who = told.Who;
                shown = 0;
                spoken = -1;
                choice = 0;
                isAnswered = false;
                age = 0;
                shape = who is null ? BubbleShape.Thought : IsShouted(said) ? BubbleShape.Shout : BubbleShape.Speech;
                rows = Fit(said);
                accent = who is { } speaker ? painter.Accent(Hud.Wardrobe.Tint(Hud.Folk[speaker].Look)) : Hud.Ui.Dim;
                choices = definition.HasChoice && line == definition.Lines.Count - 1 ? definition.Choices : [];
            }

            // Nobody begins to speak before they can be seen.
            if (Hud.World.Story?.Darkness((float)Hud.World.Tick, fadeTicks) > dusk)
            {
                open = MathF.Max(0, open - (delta * 9));
            }
            else
            {
                open = MathF.Min(1, open + (delta * 9));
                age += delta;
                Speak(delta);
            }

            Settle(delta);
        }
        else
        {
            talk = TalkId.None;
            line = -1;
            choices = [];
            open = MathF.Max(0, open - (delta * 9));

            if (open <= 0)
            {
                Box = default;
                Tip = null;
                seat.Clear();
                answers.Clear();
            }
        }

        Hud.Controls.IsReading = IsWriting;
        Hud.Controls.IsAsked = IsAsking;
    }

    private void Speak(float delta)
    {
        if (shown >= said.Length)
        {
            return;
        }

        if (Hud.Settings.TextPace == TextPace.Instant)
        {
            shown = said.Length;
            return;
        }

        // It takes a breath at the end of a sentence.
        char last = shown >= 1 ? said[Math.Min((int)shown, said.Length) - 1] : ' ';
        shown = MathF.Min(said.Length, shown + (delta * paces[Hud.Settings.TextPace] * (last is '.' or '!' or '?' ? 0.16f : last is ',' ? 0.35f : 1)));
        int syllable = (int)shown / lettersPerSyllable;

        if (who is { } speaker && syllable != spoken && (int)shown < said.Length && char.IsLetter(said[(int)shown]))
        {
            spoken = syllable;
            FolkDefinition voice = Hud.Folk[speaker];
            sounds.Play(voice.Voice, -13, voice.Pitch * (0.94f + (0.12f * (said[(int)shown] % 7 / 6f))));
        }
    }

    // Finds the place of the bubble and of the answers in this picture.
    private void Settle(float delta)
    {
        anchor = who is { } speaker ? sight.Of(speaker, Size) : sight.OfSelf(Size) is { IsSeen: true } own ? own : null;
        float bars = Hud.World.IsStaged ? Size.Y * 0.09f : 0;
        Rect2 room = new(36, 46 + bars, Size.X - 72, Size.Y - 92 - (bars * 2));
        Vector2 body = new(rows.Max(flows[0].WidthOf) + (margin.X * 2), (rows.Count * rowHeight) + (margin.Y * 2) - 5);
        List<Rect2> taken = [.. sight.Faces(Size)];
        BubbleAnchor beside = anchor ?? new BubbleAnchor(new Vector2(Size.X * 0.5f, room.End.Y), 0, false);
        Box = seat.Find(body, beside, taken, room, delta) with { Size = body };

        // It floats, but no more than a boat in the harbor does.
        Box = Box with { Position = Box.Position + new Vector2(0, MathF.Sin(Clock * 1.5f) * 2.5f) };
        Tip = anchor switch
        {
            null => null,
            { IsSeen: true } head => head.Head + ((Box.GetCenter() - head.Head).Normalized() * head.Radius * 1.15f),
            { } gone => Point(gone.Head, room)
        };

        if (choices.Count > 0)
        {
            Vector2 stack = new(choices.Max(choice => flows[0].WidthOf(choice.Text)) + 64, choices.Count * (replyHeight + replyGap));
            BubbleAnchor hero = sight.OfSelf(Size) is { IsSeen: true } seen ? seen : new BubbleAnchor(new Vector2(Size.X * 0.7f, room.End.Y), 0, false);
            taken.Add(Box);
            taken.Add(Box);
            replies = answers.Find(stack, hero, taken, room, delta);
        }
    }

    // Whoever is not in the picture is only pointed at, and not beyond its edge.
    private Vector2 Point(Vector2 head, Rect2 room)
    {
        Vector2 edge = head.Clamp(Box.Position, Box.End);
        return (edge + ((head - edge).Normalized() * pointing)).Clamp(room.Position - (Vector2.One * 24), room.End + (Vector2.One * 24));
    }

    // As narrow as it can be without growing tall, so that short words get a small bubble.
    private IReadOnlyList<string> Fit(string text)
        => flows.Select(flow => flow.Break(text)).FirstOrDefault(rows => rows.Count <= most) ?? flows[^1].Break(text);

    // Only what is called out from beginning to end is drawn as a shout.
    private bool IsShouted(string text)
        => text.EndsWith('!') && !text.Contains('.') && !text.Contains('?');

    private void Choices()
    {
        IUiKit ui = Hud.Ui;
        BubbleAnchor? hero = sight.OfSelf(Size);

        for (int index = 0; index < choices.Count; index++)
        {
            bool isChosen = index == choice;
            float late = Math.Clamp(((age * 7) - index) * 0.5f, 0, 1);
            float wide = flows[0].WidthOf(choices[index].Text) + 56;
            Rect2 row = new(replies.Position + new Vector2(isChosen ? 8 : 0, index * (replyHeight + replyGap)), new Vector2(wide, replyHeight));

            // What the hero is about to say hangs on the hero, and the rest only waits.
            Vector2? tip = isChosen && hero is { IsSeen: true } own ? own.Head + ((row.GetCenter() - own.Head).Normalized() * own.Radius * 1.2f) : null;
            painter.Paint(this, BubbleShape.Reply, row, tip, isChosen ? ui.Gold.Darkened(0.12f) : painter.Accent(ui.Dim), late * (isChosen ? 1 : 0.82f), Clock + index);
            ui.Write(this, isChosen ? ui.Bold : ui.Text, row.Position + new Vector2(28, 32), choices[index].Text, 25, ui.Ink with { A = late * (isChosen ? 1 : 0.75f) }, HorizontalAlignment.Left, -1, 0);
        }
    }

    private void Hurry()
        => shown = said.Length;

    private void Turn(int step)
    {
        if (IsAsking)
        {
            choice = (((choice + step) % choices.Count) + choices.Count) % choices.Count;
            sounds.Play(SoundKind.MenuMove, -8);
        }
    }

    private void Answer()
    {
        if (IsAsking)
        {
            isAnswered = true;
            sounds.Play(SoundKind.MenuConfirm, -8);
            Hud.Client.Ask(RequestKind.Choose, choice);
        }
    }
}
