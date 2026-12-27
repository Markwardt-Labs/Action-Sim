namespace Markwardt.ActionSim;

/// <summary>What somebody says to the player, written out letter by letter, and the answers there are.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the voices go.</param>
internal sealed partial class DialogPanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly TextFlow flow = new(hud.Ui.Text, 29, 860);
    private readonly float width = 980;
    private readonly float height = 172;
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
        if (open < 0.02f || said.Length == 0)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float ease = 1 - ((1 - open) * (1 - open));
        Rect2 box = new((Size.X - width) * 0.5f, Size.Y - height - 40 + ((1 - ease) * 60), width, height);
        ui.Slab(this, new Rect2(box.Position + new Vector2(6, 8), box.Size), ui.Ink with { A = 0.35f * ease }, 0.08f);
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.9f * ease), 0.08f);
        ui.Edge(this, box, ui.Gold with { A = 0.55f * ease }, 2, 0.08f);

        if (who is { } speaker)
        {
            string name = Hud.Folk[speaker].Name;
            float wide = MathF.Max(150, ui.Title.GetStringSize(name, HorizontalAlignment.Left, -1, 25).X + 64);
            Rect2 tag = new(box.Position + new Vector2(34, -26), new Vector2(wide, 44));
            ui.Slab(this, tag, new Color(0.34f, 0.22f, 0.46f, 0.98f * ease));
            ui.Edge(this, tag, ui.Gold with { A = ease }, 2);
            ui.Write(this, ui.Title, tag.Position + new Vector2(32, 31), name, 25, ui.Paper with { A = ease }, HorizontalAlignment.Left, -1, 4);
        }

        int left = (int)shown;
        float top = box.Position.Y + 60;

        foreach (string row in flow.Break(said))
        {
            string part = left >= row.Length ? row : row[..Math.Max(left, 0)];
            left -= row.Length + 1;

            if (part.Length > 0)
            {
                ui.Write(this, ui.Text, new Vector2(box.Position.X + 62, top), part, 29, (who is null ? ui.Dim : ui.Paper) with { A = ease }, HorizontalAlignment.Left, -1, 0);
            }

            top += 38;
        }

        if (IsAsking)
        {
            Choices(box, ease);
        }
        else if (shown >= said.Length)
        {
            Vector2 mark = box.End + new Vector2(-46, -26 + (MathF.Sin(Clock * 5) * 3));
            DrawColoredPolygon([mark + new Vector2(-10, -7), mark + new Vector2(10, -7), mark + new Vector2(0, 7)], ui.Gold with { A = ease });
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
                choices = definition.HasChoice && line == definition.Lines.Count - 1 ? definition.Choices : [];
            }

            open = MathF.Min(1, open + (delta * 6));
            Speak(delta);
        }
        else
        {
            talk = TalkId.None;
            line = -1;
            choices = [];
            open = MathF.Max(0, open - (delta * 7));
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

    private void Choices(Rect2 box, float ease)
    {
        IUiKit ui = Hud.Ui;
        float tall = 46;
        float wide = 380;
        float top = box.Position.Y - 42 - (choices.Count * (tall + 6));

        for (int index = 0; index < choices.Count; index++)
        {
            bool isChosen = index == choice;
            Rect2 row = new(box.End.X - wide - 30 + (isChosen ? -14 : 0), top + (index * (tall + 6)), wide, tall);
            ui.Slab(this, new Rect2(row.Position + new Vector2(4, 5), row.Size), ui.Ink with { A = 0.4f * ease });
            ui.Slab(this, row, (isChosen ? new Color(0.44f, 0.3f, 0.62f) : new Color(0.14f, 0.12f, 0.28f)) with { A = 0.95f * ease });
            ui.Edge(this, row, (isChosen ? ui.Gold : ui.Dim) with { A = (isChosen ? 1 : 0.4f) * ease }, isChosen ? 3 : 1.5f);
            ui.Write(this, isChosen ? ui.Bold : ui.Text, row.Position + new Vector2(36, 32), choices[index].Text, 26, (isChosen ? Colors.White : ui.Paper) with { A = ease }, HorizontalAlignment.Left, -1, 4);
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
