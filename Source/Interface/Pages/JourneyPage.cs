namespace Markwardt.LingeringSky;

/// <summary>How far the story has come: its stretches as lanterns on a line over the water, what happened in each, and what there is to do now.</summary>
internal sealed partial class JourneyPage : HeroPage
{
    /// <summary>Builds the page.</summary>
    /// <param name="art">What it is decorated with.</param>
    public JourneyPage(Flourish art)
        : base(art)
    {
        StoryBeat[] beats = Enum.GetValues<StoryBeat>();
        gap = 1440f / beats.Length;

        foreach ((int index, StoryBeat beat) in beats.Index())
        {
            Vector2 hook = Hook(index);
            LanternTile lantern = Put(new LanternTile(art, new Rect2(hook.X - (gap * 0.5f), hook.Y, gap, 104), words.Beat(beat), index * 1.7f));
            lantern.FocusEntered += () => pointed = beat;
            lanterns.Add((beat, lantern));
        }
    }

    private readonly StoryWords words = new();
    private readonly List<(StoryBeat Beat, LanternTile Lantern)> lanterns = [];
    private readonly Trainwright builder = new();
    private readonly float gap;
    private StoryBeat? pointed;

    /// <inheritdoc />
    public override void Begin()
        => lanterns.FirstOrDefault(entry => entry.Beat == Now?.Story.Beat).Lantern?.GrabFocus();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Now is not { } now)
        {
            return;
        }

        StoryState story = now.Story;
        (string place, string chapter) = words.Title(TitleId.Chapter);
        Ui.Write(this, Ui.Title, new Vector2(0, 172), place, 44, Ui.Paper, HorizontalAlignment.Center, Room.X, 8);
        Ui.Write(this, Ui.Bold, new Vector2(0, 200), chapter.ToUpperInvariant(), 17, Ui.Gold, HorizontalAlignment.Center, Room.X, 4);
        Vector2[] line = [.. Enumerable.Range(0, ((lanterns.Count - 1) * 6) + 1).Select(step => Hook(step / 6f))];
        DrawPolyline([new Vector2(-400, 240), .. line, new Vector2(2000, 240)], Ui.Dim with { A = 0.8f }, 2.5f, true);

        foreach ((int index, (StoryBeat from, string name)) in words.Days.Index())
        {
            int next = index + 1 < words.Days.Count ? (int)words.Days[index + 1].From : lanterns.Count;
            float left = Hook((int)from).X - (gap * 0.36f);
            float right = Hook(next - 1).X + (gap * 0.36f);
            bool isReached = story.Beat >= from;
            Color color = isReached ? Ui.Gold : Ui.Dim with { A = 0.5f };
            DrawPolyline([new Vector2(left, 440), new Vector2(left, 448), new Vector2(right, 448), new Vector2(right, 440)], color, 1.5f, true);
            Ui.Write(this, Ui.Bold, new Vector2(left - 40, 472), isReached ? name : "", 19, color, HorizontalAlignment.Center, right - left + 80, 4);
        }

        Water();
        Look(now, new Rect2(60, 508, 900, 302));
        Task(now, new Rect2(990, 508, 550, 302));
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
        foreach ((StoryBeat beat, LanternTile lantern) in lanterns)
        {
            lantern.IsChosen = beat == now.Story.Beat;
            lantern.IsFaint = !IsTold(beat, now.Story) && !lantern.IsChosen;
        }
    }

    // The three ways into the changed town can be gone in any order, and whichever is done shows in the town.
    private bool IsTold(StoryBeat beat, StoryState story)
        => beat switch
        {
            StoryBeat.FoldedPlanks when story.Beat < StoryBeat.Magpie => story.Signs.HasFlag(Signs.ToolsBack),
            StoryBeat.DryMere when story.Beat < StoryBeat.Magpie => story.Signs.HasFlag(Signs.GlassBack),
            StoryBeat.LongRise when story.Beat < StoryBeat.Magpie => story.Signs.HasFlag(Signs.KeyBack),
            _ => beat < story.Beat
        };

    private Vector2 Hook(float index)
        => new(80 + (gap * (index + 0.5f)), 268 + (24 * MathF.Sin(index * 1.05f)));

    // The light of the lanterns on the water below them.
    private void Water()
    {
        foreach ((int index, (_, LanternTile lantern)) in lanterns.Index())
        {
            if (!lantern.IsFaint)
            {
                Art.Shine(this, new Vector2(Hook(index).X + (3 * MathF.Sin((Clock * 1.7f) + index)), 418), new Vector2(gap * 1.5f, 26), new Color(1, 0.7f, 0.34f, lantern.IsChosen ? 0.6f : 0.26f));
            }
        }
    }

    private void Look(HeroStanding now, Rect2 box)
    {
        Art.Panel(this, box);
        StoryBeat beat = pointed ?? now.Story.Beat;
        bool isNow = beat == now.Story.Beat;
        bool isTold = isNow || IsTold(beat, now.Story);
        Ui.Write(this, Ui.Bold, box.Position + new Vector2(34, 48), (isNow ? "Now" : isTold ? words.Days.Last(day => day.From <= beat).Name : "To come").ToUpperInvariant(), 17, Ui.Gold, outline: 3);
        Ui.Write(this, Ui.Title, box.Position + new Vector2(33, 92), isTold ? words.Beat(beat) : "Not told yet", 34, Ui.Paper, outline: 6);
        Art.Fade(this, new Rect2(box.Position + new Vector2(34, 110), new Vector2(620, 2)), Ui.Gold with { A = 0.7f }, Ui.Gold with { A = 0 });

        // What happens in a stretch is only told once it is over.
        string text = !isTold ? "That lantern is not lit." : isNow && beat != StoryBeat.End ? "This is where you are. What comes of it is not written down yet." : words.Recap(beat);
        Art.Write(this, box.Position + new Vector2(34, 156), text, 28, box.Size.X - 90, isTold ? Ui.Paper : Ui.Dim);
    }

    private void Task(HeroStanding now, Rect2 box)
    {
        StoryState story = now.Story;
        Art.Panel(this, box);
        Vector2 at = box.Position + new Vector2(30, 0);
        float width = box.Size.X - 60;
        Art.Heading(this, at + new Vector2(0, 44), "To do", width);
        string task = words.Objective(story.Objective);
        float below = Art.Write(this, at + new Vector2(0, 84), task.Length > 0 ? task : "Nothing in particular. Look around.", 25, width, Ui.Paper);

        if (task.Length > 0 && story.Goal > 0)
        {
            int done = Math.Min(story.Count, story.Goal);
            Ui.Write(this, Ui.Bold, new Vector2(at.X, below + 2), $"{done} / {story.Goal}", 21, Ui.Gold, HorizontalAlignment.Right, width, 3);
            Art.Bar(this, new Rect2(at.X, below - 12, width - 80, 12), done / (float)story.Goal, Ui.Gold);
        }

        float line = box.End.Y - 104;
        Ui.Write(this, Ui.Bold, new Vector2(at.X, line), "WHERE AND WHEN", 15, Ui.Gold, outline: 3);
        Ui.Write(this, Ui.Text, new Vector2(at.X, line + 27), $"{words.Place(story.Scene)}, {words.Hour(story.Hour).ToLowerInvariant()}", 22, Ui.Paper, outline: 3);

        if (story.TrainName > 0 || story.TrainColor > 0)
        {
            float half = at.X + (width * 0.52f);
            Ui.Write(this, Ui.Bold, new Vector2(half, line), "THE TRAIN", 15, Ui.Gold, outline: 3);

            if (story.TrainColor > 0 && story.TrainColor < builder.Colors.Count)
            {
                DrawCircle(new Vector2(half + 9, line + 20), 9, builder.Colors[story.TrainColor], true, -1, true);
                DrawArc(new Vector2(half + 9, line + 20), 9, 0, MathF.Tau, 24, Ui.Paper, 1.5f, true);
                half += 28;
            }

            Ui.Write(this, Ui.Text, new Vector2(half, line + 27), words.Train(story.TrainName) is { Length: > 0 } name ? name : "No name yet", 22, Ui.Paper, outline: 3);
        }

        Ui.Write(this, Ui.Text, new Vector2(at.X, box.End.Y - 26), now.Self.IsTrial ? "Nothing is kept since a part was skipped." : "The journey is kept at every new part.", 18, Ui.Dim, outline: 3);
    }
}
