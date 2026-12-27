namespace Markwardt.LingeringSky;

/// <summary>Everything drawn over the story, in the order it lies over the picture.</summary>
internal sealed partial class StoryHud : Control
{
    /// <summary>Builds the panels.</summary>
    /// <param name="context">What they read from.</param>
    /// <param name="sounds">Where voices and small sounds go.</param>
    public StoryHud(HudContext context, SoundStage sounds)
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Finds = new FindPanel(context, sounds);
        Barks = new BarkPanel(context, sounds);
        Objective = new ObjectivePanel(context, sounds);
        Dialog = new DialogPanel(context, sounds);
        Veil = new VeilPanel(context);
        Title = new TitlePanel(context);
        AddChild(new MarkerPanel(context));
        AddChild(new ToolPanel(context));
        AddChild(new PromptPanel(context));
        AddChild(new DoorPanel(context));
        AddChild(new PartyPanel(context));
        AddChild(Objective);
        AddChild(new HintPanel(context));
        AddChild(Finds);
        AddChild(Veil);
        AddChild(Barks);
        AddChild(Dialog);
        AddChild(Title);
    }

    /// <summary>What the player came by.</summary>
    public FindPanel Finds { get; }

    /// <summary>What is said in passing.</summary>
    public BarkPanel Barks { get; }

    /// <summary>What the party is asked to do.</summary>
    public ObjectivePanel Objective { get; }

    /// <summary>What somebody says to the player.</summary>
    public DialogPanel Dialog { get; }

    /// <summary>What lies over the picture.</summary>
    public VeilPanel Veil { get; }

    /// <summary>The large words over the picture.</summary>
    public TitlePanel Title { get; }
}
