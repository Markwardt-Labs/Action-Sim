namespace Markwardt.LingeringSky;

/// <summary>The row beneath the name of the game that says which way to play is chosen, with the keys that change it at its ends.</summary>
internal sealed partial class ModeSelector : Control
{
    /// <summary>Lays out the row.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="modes">The ways to play.</param>
    public ModeSelector(Flourish art, ModeBook modes)
    {
        this.art = art;
        MouseFilter = MouseFilterEnum.Ignore;
        float left = rim;

        foreach (ModeDefinition mode in modes.All)
        {
            TabTile tile = new(art, new Rect2(left, 0, wide, tall), mode.Name) { Emblem = mode.Icon };
            tile.Pressed += () => Picked?.Invoke(mode.Mode);
            AddChild(tile);
            tiles.Add(mode.Mode, tile);
            left += wide;
        }

        Size = new Vector2(left + rim, tall);
    }

    private readonly Flourish art;
    private readonly Dictionary<GameMode, TabTile> tiles = [];
    private readonly float rim = 44;
    private readonly float wide = 218;
    private readonly float tall = 58;

    /// <summary>The player has clicked one of them.</summary>
    public event Action<GameMode>? Picked;

    /// <summary>Which one is chosen.</summary>
    public GameMode Chosen
    {
        get;
        set
        {
            field = value;

            foreach ((GameMode mode, TabTile tile) in tiles)
            {
                tile.IsChosen = mode == value;
            }
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
        => QueueRedraw();

    /// <inheritdoc />
    public override void _Draw()
    {
        art.Key(this, new Vector2(0, tall * 0.5f), "before");
        art.Key(this, new Vector2(Size.X - rim + 2, tall * 0.5f), "next");
    }
}
