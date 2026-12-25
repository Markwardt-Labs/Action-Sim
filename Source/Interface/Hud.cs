namespace Markwardt.ActionSim;

/// <summary>Everything drawn over a match.</summary>
internal sealed partial class Hud : Control
{
    /// <summary>Builds the display.</summary>
    /// <param name="context">What it reads from.</param>
    public Hud(HudContext context)
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Feed = new FeedPanel(context);
        Stats = new StatsPanel(context);
        AddChild(new ReticlePanel(context));
        AddChild(new ScorePanel(context));
        AddChild(Feed);
        AddChild(new TargetPanel(context));
        AddChild(new GaugePanel(context));
        AddChild(new CommandPanel(context));
        AddChild(new BannerPanel(context));
        AddChild(Stats);
    }

    /// <summary>The lines about what happened.</summary>
    public FeedPanel Feed { get; }

    /// <summary>The measurements of the connection.</summary>
    public StatsPanel Stats { get; }
}
