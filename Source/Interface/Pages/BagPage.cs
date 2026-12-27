namespace Markwardt.LingeringSky;

/// <summary>Everything the hero owns, sorted by kind, with an empty compartment for whatever is still to be found.</summary>
internal sealed partial class BagPage : HeroPage
{
    /// <summary>Builds the page.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="book">What there is to find.</param>
    /// <param name="news">Knows what the player has not looked at yet.</param>
    public BagPage(Flourish art, ThingBook book, HeroNews news)
        : base(art)
    {
        this.news = news;

        foreach ((ThingKind kind, _, Vector2 place) in sections)
        {
            foreach ((int index, Thing thing) in book.All.Where(thing => thing.Kind == kind).Index())
            {
                CellTile cell = Put(new CellTile(art, new Rect2(place + new Vector2(index * 124, 20), new Vector2(112, 112)), thing.Name) { Emblem = thing.Icon }, () => Use(thing));
                cell.FocusEntered += () =>
                {
                    pointed = thing;
                    news.See(thing.Bit);
                };
                cells.Add((thing, cell));
            }
        }

        pointed = cells[0].Thing;
    }

    private readonly HeroNews news;
    private readonly List<(Thing Thing, CellTile Cell)> cells = [];
    private readonly IReadOnlyList<(ThingKind Kind, string Name, Vector2 Place)> sections =
    [
        (ThingKind.Food, "Food", new(60, 158)),
        (ThingKind.Tool, "Tools", new(600, 158)),
        (ThingKind.Charm, "Charms, two at a time", new(60, 342)),
        (ThingKind.Clothes, "Clothes", new(60, 526)),
        (ThingKind.Keepsake, "Keepsakes", new(600, 526))
    ];

    private readonly Rect2 plate = new(1010, 132, 530, 678);
    private Thing pointed;

    /// <inheritdoc />
    public override string Choice => Now is { } now && Focused is not null && CanUse(pointed, now) ? pointed.Kind switch
    {
        ThingKind.Food => "Eat",
        ThingKind.Tool => "Hold",
        _ => pointed.IsUsed(now.Self) ? "Take off" : "Wear"
    } : "";

    /// <inheritdoc />
    public override void Begin()
        => cells.First(entry => entry.Thing == pointed).Cell.GrabFocus();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Now is not { } now)
        {
            return;
        }

        foreach ((ThingKind kind, string name, Vector2 place) in sections)
        {
            Art.Heading(this, place, name, kind == ThingKind.Charm ? 900 : kind is ThingKind.Food or ThingKind.Clothes ? 500 : 360);
        }

        int found = cells.Count(entry => entry.Thing.IsOwned(now.Self));
        Rect2 bar = new(66, 760, 890, 12);
        Ui.Write(this, Ui.Bold, new Vector2(60, 744), "Found so far", 20, Ui.Dim, outline: 3);
        Ui.Write(this, Ui.Bold, new Vector2(60, 744), $"{found} of {cells.Count}", 21, Ui.Gold, HorizontalAlignment.Right, 900, 3);
        Art.Bar(this, bar, found / (float)cells.Count, Ui.Gold);

        if (!pointed.IsOwned(now.Self))
        {
            Art.Tell(this, plate, IconId.None, "Not found yet", sections.First(section => section.Kind == pointed.Kind).Name.Split(',')[0], "An empty place in the bag. Neighbors pay for chores, and corners are worth a look.", "", Clock);
            return;
        }

        Art.Tell(this, plate, pointed.Icon, pointed.Name, pointed.Kind.ToString(), pointed.Text, pointed.Use, Clock);
        string state = pointed.Kind switch
        {
            ThingKind.Food when pointed.CountOf(now.Self) == 0 => "None left",
            ThingKind.Food when now.Self.Health >= now.Self.MaxHealth => "You are not hungry",
            ThingKind.Tool when pointed.IsUsed(now.Self) => "In your hand",
            ThingKind.Charm or ThingKind.Clothes when pointed.IsUsed(now.Self) => "You wear it",
            ThingKind.Tool or ThingKind.Charm when !now.CanChange => now.IsHunted ? "It stays where it is while something is after you" : "There is no need for it today",
            _ => ""
        };
        Ui.Write(this, Ui.Bold, new Vector2(plate.Position.X, plate.End.Y - 28), state, 21, pointed.IsUsed(now.Self) ? Ui.Gold : Ui.Dim, HorizontalAlignment.Center, plate.Size.X, 4);
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
        foreach ((Thing thing, CellTile cell) in cells)
        {
            bool isOwned = thing.IsOwned(now.Self);
            cell.Text = isOwned ? thing.Name : "";
            cell.IsFaint = !isOwned;
            cell.IsChosen = thing.IsUsed(now.Self);
            cell.Count = thing.CountOf(now.Self);
            cell.IsNew = isOwned && news.Has(thing.Bit);
        }
    }
}
