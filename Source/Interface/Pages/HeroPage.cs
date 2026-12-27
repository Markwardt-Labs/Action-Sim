namespace Markwardt.LingeringSky;

/// <summary>One of the pages of the hero. It changes nothing by itself: it asks, and shows what is so.</summary>
/// <param name="art">What it is decorated with.</param>
internal abstract partial class HeroPage(Flourish art) : Control
{
    /// <summary>The size of every page, which its parts are placed in.</summary>
    public static Vector2 Room { get; } = new(1600, 900);

    /// <summary>The player wants to change something. The number says what to.</summary>
    public event Action<RequestKind, int>? Asked;

    /// <summary>The player wants to eat something.</summary>
    public event Action<CommandCode>? Eaten;

    /// <summary>Something was chosen that cannot be had.</summary>
    public event Action? Denied;

    /// <summary>Something was chosen.</summary>
    public event Action? Confirmed;

    /// <summary>The cursor came to rest on something else.</summary>
    public event Action? Moved;

    /// <summary>Who is seen beside the page.</summary>
    public virtual StageShot Shot => StageShot.None;

    /// <summary>What choosing does at the moment, for the foot of the page, or nothing.</summary>
    public virtual string Choice => "";

    /// <summary>Where on the page the stage is.</summary>
    public virtual Rect2 Stage => default;

    /// <summary>What it is decorated with.</summary>
    protected Flourish Art => art;

    /// <summary>The fonts and colors.</summary>
    protected IUiKit Ui => art.Ui;

    /// <summary>How everything stands.</summary>
    protected HeroStanding? Now { get; private set; }

    /// <summary>The seconds the page has been shown for.</summary>
    protected float Clock { get; private set; }

    /// <summary>What the cursor rests on, or null.</summary>
    protected Tile? Focused => GetViewport()?.GuiGetFocusOwner() is Tile tile && IsAncestorOf(tile) ? tile : null;

    /// <summary>Keeps up with how everything stands. To be called each frame the page is open.</summary>
    /// <param name="now">How it stands.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Follow(HeroStanding now, float delta)
    {
        Now = now;
        Clock += delta;
        Update(now);
        QueueRedraw();
    }

    /// <summary>Is told that the page was opened, and puts the cursor somewhere.</summary>
    public virtual void Begin()
        => GetChildren().OfType<Tile>().FirstOrDefault(tile => tile.Visible)?.GrabFocus();

    /// <summary>Takes a step back within the page.</summary>
    /// <returns>Whether there was one to take. Otherwise the pages are closed.</returns>
    public virtual bool Back()
        => false;

    /// <summary>Brings the tiles up to date.</summary>
    /// <param name="now">How everything stands.</param>
    protected abstract void Update(HeroStanding now);

    /// <summary>Puts a tile on the page.</summary>
    /// <typeparam name="T">What kind of tile it is.</typeparam>
    /// <param name="tile">The tile.</param>
    /// <param name="chosen">What happens when it is chosen, or null.</param>
    /// <returns>The tile.</returns>
    protected T Put<T>(T tile, Action? chosen = null)
        where T : Tile
    {
        tile.FocusEntered += () => Moved?.Invoke();

        if (chosen is not null)
        {
            tile.Pressed += chosen;
        }

        AddChild(tile);
        return tile;
    }

    /// <summary>Has something put to use: a tool held, a charm or clothes worn, or food eaten.</summary>
    /// <param name="thing">The thing.</param>
    protected void Use(Thing thing)
    {
        if (Now is not { } now || !CanUse(thing, now))
        {
            Denied?.Invoke();
            return;
        }

        Confirmed?.Invoke();

        if (thing.Request is { } request)
        {
            Asked?.Invoke(request, thing.Number);
        }
        else
        {
            Eaten?.Invoke((CommandCode)thing.Number);
        }
    }

    /// <summary>Asks the host for something.</summary>
    /// <param name="kind">What.</param>
    /// <param name="value">A number whose meaning depends on that.</param>
    protected void Ask(RequestKind kind, int value)
        => Asked?.Invoke(kind, value);

    /// <summary>Tells whether something can be put to use.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="now">How everything stands.</param>
    /// <returns>Whether the host is likely to allow it.</returns>
    protected bool CanUse(Thing thing, HeroStanding now)
        => thing.IsOwned(now.Self) && thing.Kind switch
        {
            ThingKind.Food => thing.CountOf(now.Self) > 0 && now.Self.Health < now.Self.MaxHealth,
            ThingKind.Tool => now.CanChange && !thing.IsUsed(now.Self),
            ThingKind.Charm => now.CanChange,
            ThingKind.Clothes => !thing.IsUsed(now.Self),
            _ => false
        };

    /// <summary>Tells that something was chosen that cannot be had.</summary>
    protected void Deny()
        => Denied?.Invoke();

    /// <summary>Tells that something was chosen.</summary>
    protected void Confirm()
        => Confirmed?.Invoke();
}
