namespace Markwardt.LingeringSky;

/// <summary>What is said in passing, in small bubbles over whoever says it that nobody has to press a button for.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the voices go.</param>
internal sealed partial class BarkPanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly StoryWords words = new();
    private readonly BubblePainter painter = new(hud.Ui);
    private readonly BubbleSight sight = new(hud);
    private readonly TextFlow flow = new(hud.Ui.Text, 22, 330);
    private readonly List<(Townsfolk Who, string Text, float Age)> said = [];
    private readonly Dictionary<Townsfolk, (BubbleSeat Seat, Rect2 Box, BubbleAnchor? Anchor)> places = [];
    private readonly float life = 3.4f;
    private readonly int most = 2;
    private readonly int size = 22;
    private readonly float rowHeight = 27;
    private readonly Vector2 margin = new(24, 16);

    /// <summary>Gets who has just begun to say something, or null.</summary>
    public Townsfolk? Voice => said.Count > 0 && said[^1].Age < 1.6f ? said[^1].Who : null;

    /// <summary>Gets what is being said.</summary>
    public IEnumerable<string> Lines => said.Select(line => line.Text);

    /// <summary>Gets the places of the bubbles in the picture.</summary>
    public IEnumerable<Rect2> Boxes => said.Where(line => places.ContainsKey(line.Who)).Select(line => places[line.Who].Box);

    /// <summary>Says something.</summary>
    /// <param name="who">Who says it.</param>
    /// <param name="bark">What.</param>
    /// <param name="place">Where they are.</param>
    public void Say(Townsfolk who, BarkId bark, Vector3 place)
    {
        string text = words.Bark(bark);

        if (text.Length == 0)
        {
            return;
        }

        said.RemoveAll(line => line.Who == who);
        places.Remove(who);
        said.Add((who, text, 0));

        if (said.Count > most)
        {
            places.Remove(said[0].Who);
            said.RemoveAt(0);
        }

        FolkDefinition voice = Hud.Folk[who];
        sounds.Play(voice.Voice, place, -4, voice.Pitch);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;

        foreach ((Townsfolk who, string text, float age) in said)
        {
            if (!places.TryGetValue(who, out (BubbleSeat Seat, Rect2 Box, BubbleAnchor? Anchor) place))
            {
                continue;
            }

            float fade = Math.Clamp(age * 8, 0, 1) * Math.Clamp((life - age) * 3, 0, 1);
            Color accent = painter.Accent(Hud.Wardrobe.Tint(Hud.Folk[who].Look));
            Vector2? tip = place.Anchor is { } head ? head.Head + ((place.Box.GetCenter() - head.Head).Normalized() * (head.IsSeen ? head.Radius * 1.2f : 0)) : null;
            float pop = 0.7f + (0.3f * MathF.Min(age * 7, 1));
            Vector2 root = tip ?? place.Box.GetCenter();
            DrawSetTransform(root * (1 - pop), 0, Vector2.One * pop);
            painter.Paint(this, text.EndsWith('!') ? BubbleShape.Shout : BubbleShape.Speech, place.Box, tip, accent, fade, Clock);

            // Whoever can be seen saying it needs no name.
            if (place.Anchor is not { IsSeen: true })
            {
                painter.Name(this, place.Box, Hud.Folk[who].Name, accent, fade, 16);
            }

            float top = place.Box.Position.Y + margin.Y + 19;

            foreach (string row in flow.Break(text))
            {
                ui.Write(this, ui.Text, new Vector2(place.Box.Position.X, top), row, size, ui.Ink with { A = fade }, HorizontalAlignment.Center, place.Box.Size.X, 0);
                top += rowHeight;
            }
        }

        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        bool isTalking = Hud.World.Self is { Action: PlayerAction.Talk, Param: not 0 };

        for (int index = said.Count - 1; index >= 0; index--)
        {
            (Townsfolk who, string text, float age) = said[index];
            said[index] = (who, text, isTalking ? MathF.Max(age, life - 0.4f) + delta : age + delta);

            if (said[index].Age > life)
            {
                said.RemoveAt(index);
                places.Remove(who);
            }
        }

        Settle(delta);
    }

    // Nobody waits for these words, so they keep out of the middle of the picture when whoever says them is not in it.
    private void Settle(float delta)
    {
        if (said.Count == 0)
        {
            return;
        }

        float bars = Hud.World.IsStaged ? Size.Y * 0.09f : 0;
        Rect2 room = new(30, 40 + bars, Size.X - 60, Size.Y - 170 - bars);
        List<Rect2> taken = [.. sight.Faces(Size)];

        foreach ((Townsfolk who, string text, float _) in said)
        {
            BubbleSeat seat = places.TryGetValue(who, out (BubbleSeat Seat, Rect2 Box, BubbleAnchor? Anchor) place) ? place.Seat : new BubbleSeat();
            BubbleAnchor? anchor = sight.Of(who, Size);
            IReadOnlyList<string> rows = flow.Break(text);
            Vector2 body = new(rows.Max(flow.WidthOf) + (margin.X * 2), (rows.Count * rowHeight) + (margin.Y * 2) - 4);
            Rect2 box = seat.Find(body, anchor ?? new BubbleAnchor(new Vector2(Size.X * 0.5f, room.End.Y), 0, false), taken, room, delta);
            places[who] = (seat, box, anchor);
            taken.Add(box);
        }
    }
}
