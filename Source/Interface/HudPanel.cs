namespace Markwardt.LingeringSky;

/// <summary>A part of the display that covers the whole screen, draws itself anew for every picture and lets the mouse through.</summary>
/// <param name="hud">What the display reads from.</param>
internal abstract partial class HudPanel(HudContext hud) : Control
{
    /// <summary>What the display reads from.</summary>
    protected HudContext Hud => hud;

    /// <summary>The seconds the part has been shown for.</summary>
    protected float Clock { get; private set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        Clock += (float)delta;
        Advance((float)delta);
        QueueRedraw();
    }

    /// <summary>Lets the part keep up with what it shows.</summary>
    /// <param name="delta">The seconds since the last call.</param>
    protected virtual void Advance(float delta)
    {
    }
}
