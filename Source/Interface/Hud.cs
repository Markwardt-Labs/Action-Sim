namespace Markwardt.LingeringSky;

/// <summary>Everything drawn over a match or over the story.</summary>
internal sealed partial class Hud : Control
{
    /// <summary>Builds the display.</summary>
    /// <param name="context">What it reads from.</param>
    /// <param name="sounds">Where voices and small sounds go.</param>
    /// <param name="isStory">Whether the story is expected rather than a match.</param>
    public Hud(HudContext context, SoundStage sounds, bool isStory)
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Feed = new FeedPanel(context);
        Stats = new StatsPanel(context);
        Story = new StoryHud(context, sounds);
        score = new ScorePanel(context);
        banner = new BannerPanel(context);
        Board = new BoardPanel(context);
        AddChild(new ReticlePanel(context));
        AddChild(score);
        AddChild(new TargetPanel(context));
        AddChild(new GaugePanel(context));
        AddChild(new CommandPanel(context));
        AddChild(new DuelPanel(context));
        AddChild(new WatchPanel(context));
        AddChild(Story);
        AddChild(Feed);
        AddChild(banner);
        AddChild(Board);
        AddChild(Stats);
        IsStory = isStory;
    }

    private readonly ScorePanel score;
    private readonly BannerPanel banner;

    /// <summary>The lines about what happened.</summary>
    public FeedPanel Feed { get; }

    /// <summary>How everybody is doing in a battle.</summary>
    public BoardPanel Board { get; }

    /// <summary>The measurements of the connection.</summary>
    public StatsPanel Stats { get; }

    /// <summary>What is drawn over the story.</summary>
    public StoryHud Story { get; }

    /// <summary>Whether the story is shown rather than a match.</summary>
    public bool IsStory
    {
        get => Story.Visible;
        set
        {
            Story.Visible = value;
            score.Visible = !value;
            banner.IsStory = value;
        }
    }
}
