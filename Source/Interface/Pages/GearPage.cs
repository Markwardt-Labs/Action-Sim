namespace Markwardt.LingeringSky;

/// <summary>The hero with what they hold and wear, all there is to change it for, and what each choice would make of them.</summary>
internal sealed partial class GearPage : HeroPage
{
    /// <summary>Builds the page.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="content">The game content.</param>
    /// <param name="book">What there is to hold and wear.</param>
    public GearPage(Flourish art, IGameContent content, ThingBook book)
        : base(art)
    {
        this.content = content;
        this.book = book;
        string[] names = ["Tool", "First charm", "Second charm", "Clothes"];

        for (int index = 0; index < names.Length; index++)
        {
            int own = index;
            SlotTile slot = Put(new SlotTile(art, new Rect2(60, 176 + (index * 102), 456, 90), names[index]), Enter);
            slot.FocusEntered += () => chosen = own;
            slots.Add(slot);
        }

        foreach (Thing thing in book.All.Where(thing => thing.Kind is ThingKind.Tool or ThingKind.Charm or ThingKind.Clothes))
        {
            RowTile row = Put(new RowTile(art, new Rect2(1108, 0, 418, 50), thing.Name) { Emblem = thing.Icon, Visible = false }, () => Take(thing));
            rows.Add((thing, row));
        }
    }

    private readonly IGameContent content;
    private readonly ThingBook book;
    private readonly StoryWords words = new();
    private readonly List<SlotTile> slots = [];
    private readonly List<(Thing Thing, RowTile Row)> rows = [];
    private readonly CharmId[] carried = [CharmId.None, CharmId.None];
    private readonly Color life = new(0.36f, 0.86f, 0.46f);
    private readonly Rect2 list = new(1090, 132, 450, 678);
    private int chosen;

    /// <inheritdoc />
    public override StageShot Shot => StageShot.Own;

    /// <inheritdoc />
    public override Rect2 Stage => new(520, 0, 570, 836);

    /// <inheritdoc />
    public override string Choice => Focused switch
    {
        SlotTile => "Change",
        RowTile { IsChosen: true } when Kind == ThingKind.Charm => "Take off",
        RowTile { IsChosen: false } => Kind == ThingKind.Tool ? "Hold" : "Wear",
        _ => ""
    };

    private ThingKind Kind => chosen switch { 0 => ThingKind.Tool, 3 => ThingKind.Clothes, _ => ThingKind.Charm };

    private Thing? Pointed => rows.FirstOrDefault(entry => entry.Row == Focused).Thing;

    /// <inheritdoc />
    public override void Begin()
        => slots[chosen].GrabFocus();

    /// <inheritdoc />
    public override bool Back()
    {
        if (Focused is not RowTile)
        {
            return false;
        }

        slots[chosen].GrabFocus();
        return true;
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Now is not { } now)
        {
            return;
        }

        Art.Heading(this, new Vector2(64, 156), "Gear", 440);
        Vitals(now);
        Art.Panel(this, list);
        Art.Heading(this, list.Position + new Vector2(24, 40), Kind switch { ThingKind.Tool => "Tools", ThingKind.Charm => "Charms", _ => "Clothes" }, 400);
        float left = list.Position.X + 26;

        if (rows.All(entry => !entry.Row.Visible))
        {
            Art.Write(this, new Vector2(left, 206), "Nothing here yet.", 22, 396, Ui.Dim);
        }

        Thing? told = Pointed ?? (Kind switch { ThingKind.Tool => book.Find(now.Self.Weapon), ThingKind.Charm => book.Find(carried[chosen - 1]), _ => book.Find(now.Self.Dress) });

        if (told is not null)
        {
            float below = Art.Write(this, new Vector2(left, 556), told.Text, 21, 396, Ui.Paper);
            Art.Write(this, new Vector2(left, below), told.Use, 21, 396, Art.Better);
        }

        if (now.Obstacle.Length > 0 && Kind != ThingKind.Clothes)
        {
            Art.Write(this, new Vector2(left, 642), now.Obstacle, 19, 396, now.IsHunted ? Art.Worse : Ui.Dim);
        }

        if (now.IsSerious && !(now.IsHunted && Kind != ThingKind.Clothes))
        {
            Measures(now, new Vector2(left, 640));
        }
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
        PlayerState self = now.Self;
        Settle(self);
        Fill(0, book.Find(self.Weapon), "Bare hands", IconId.Hand);
        Fill(1, book.Find(carried[0]), "Nothing", IconId.None);
        Fill(2, book.Find(carried[1]), "Nothing", IconId.None);
        Fill(3, book.Find(self.Dress), "", IconId.Shirt);
        int count = rows.Count(entry => entry.Thing.Kind == Kind && entry.Thing.IsOwned(self));
        float pace = Math.Clamp(334f / Math.Max(count, 1), 55, 82);
        int place = 0;

        foreach ((Thing thing, RowTile row) in rows)
        {
            row.Visible = thing.Kind == Kind && thing.IsOwned(self);
            row.IsChosen = thing.IsUsed(self);
            row.Note = !row.IsChosen ? "" : thing.Kind == ThingKind.Tool ? "in hand" : "worn";
            row.IsFaint = !row.IsChosen && !CanUse(thing, now);

            if (row.Visible)
            {
                row.Position = new Vector2(1108, 190 + (place++ * pace));
                row.Size = new Vector2(418, pace - 7);
            }
        }

        void Fill(int index, Thing? thing, string empty, IconId icon)
        {
            slots[index].Holds = thing?.Name ?? empty;
            slots[index].Emblem = thing?.Icon ?? icon;
            slots[index].IsFaint = thing is null && index is 1 or 2 && carried[index - 1] == CharmId.None;
            slots[index].IsChosen = index == chosen;
        }
    }

    // The host keeps charms in the order they were put on. Here each stays where the player put it.
    private void Settle(PlayerState self)
    {
        for (int index = 0; index < carried.Length; index++)
        {
            carried[index] = self.Wears(carried[index]) ? carried[index] : CharmId.None;
        }

        foreach (CharmId charm in new[] { self.FirstCharm, self.SecondCharm }.Where(charm => charm != CharmId.None && !carried.Contains(charm)))
        {
            int wanted = Math.Clamp(chosen - 1, 0, 1);
            carried[carried[wanted] == CharmId.None ? wanted : 1 - wanted] = charm;
        }
    }

    private void Enter()
    {
        if (rows.FirstOrDefault(entry => entry.Row is { Visible: true, IsChosen: true }).Row is { } worn && Kind != ThingKind.Charm)
        {
            worn.GrabFocus();
        }
        else if (rows.FirstOrDefault(entry => entry.Row.Visible).Row is { } first)
        {
            first.GrabFocus();
        }
        else
        {
            Deny();
        }
    }

    private void Take(Thing thing)
    {
        // A charm goes into the place that was chosen, so what is there comes off first.
        if (thing.Kind == ThingKind.Charm && Now is { CanChange: true } now && !thing.IsUsed(now.Self) && carried[chosen - 1] != CharmId.None)
        {
            Ask(RequestKind.Wear, (int)carried[chosen - 1]);
        }

        Use(thing);
    }

    private void Vitals(HeroStanding now)
    {
        Rect2 box = new(60, 596, 436, 214);
        Art.Panel(this, box);
        ScoreLine? line = now.Party.FirstOrDefault(line => line.Id == now.Own);
        Vector2 at = box.Position + new Vector2(24, 0);
        Ui.Write(this, Ui.Title, at + new Vector2(0, 44), line?.Name ?? "", 28, Ui.Paper, HorizontalAlignment.Left, 390, 5);

        if (now.IsSerious)
        {
            Ui.Write(this, Ui.Bold, at + new Vector2(0, 84), "Health", 20, Ui.Dim, outline: 3);
            Ui.Write(this, Ui.Bold, at + new Vector2(0, 84), $"{now.Self.Health} / {now.Self.MaxHealth}", 22, Ui.Paper, HorizontalAlignment.Right, 388, 3);
            Art.Bar(this, new Rect2(at + new Vector2(0, 94), new Vector2(384, 14)), now.Self.Health / (float)Math.Max(now.Self.MaxHealth, 1), life);
        }
        else
        {
            Art.Write(this, at + new Vector2(0, 84), "In good health, like everybody here.", 21, 388, Ui.Dim);
        }

        if (now.Self.Energy > 0)
        {
            Ui.Icon(this, IconId.Energy, at + new Vector2(18, 142), 44);
            Ui.Write(this, Ui.Bold, at + new Vector2(46, 149), "Echo energy", 20, Ui.Dim, outline: 3);
            Ui.Write(this, Ui.Bold, at + new Vector2(0, 149), $"{now.Self.Energy}", 22, new Color(0.84f, 0.76f, 1), HorizontalAlignment.Right, 388, 3);
        }

        Ui.Icon(this, IconId.Journey, at + new Vector2(18, now.Self.Energy > 0 ? 186 : 146), 34);
        Ui.Write(this, Ui.Text, at + new Vector2(46, now.Self.Energy > 0 ? 193 : 153), words.Beat(now.Story.Beat), 20, Ui.Paper, HorizontalAlignment.Left, 340, 3);
    }

    // The measures as they are, and beside them what the choice under the cursor would make of them.
    private void Measures(HeroStanding now, Vector2 at)
    {
        HeroMeasures held = HeroMeasures.Of(content, now.Self.Weapon, carried[0], carried[1]);
        HeroMeasures then = held;

        if (Pointed is { Kind: ThingKind.Tool } tool)
        {
            then = HeroMeasures.Of(content, (WeaponId)tool.Number, carried[0], carried[1]);
        }
        else if (Pointed is { Kind: ThingKind.Charm } charm)
        {
            CharmId id = (CharmId)charm.Number;
            CharmId[] with = [.. carried.Select((worn, index) => worn == id ? CharmId.None : index == chosen - 1 && !carried.Contains(id) ? id : worn)];
            then = HeroMeasures.Of(content, now.Self.Weapon, with[0], with[1]);
        }

        for (int index = 0; index < held.Lines.Count; index++)
        {
            (string name, _, float share, bool isLessBetter) = held.Lines[index];
            (_, string value, float next, _) = then.Lines[index];
            Vector2 place = at + new Vector2(index % 2 * 206, index / 2 * 39);
            bool isSame = MathF.Abs(next - share) < 0.001f;
            Color color = isSame ? Ui.Paper : next > share != isLessBetter ? Art.Better : Art.Worse;
            Ui.Write(this, Ui.Text, place + new Vector2(0, 14), name, 17, Ui.Dim, outline: 0);
            Ui.Write(this, Ui.Bold, place + new Vector2(0, 14), value, 18, color, HorizontalAlignment.Right, 190, 0);
            Rect2 bar = new(place + new Vector2(0, 21), new Vector2(188, 7));
            Ui.Slab(this, bar, Ui.Ink with { A = 0.9f });
            Ui.Slab(this, bar with { Size = new Vector2(188 * Math.Clamp(MathF.Max(share, next), 0, 1), 7) }, isSame ? Ui.Gold : color);
            Ui.Slab(this, bar with { Size = new Vector2(188 * Math.Clamp(MathF.Min(share, next), 0, 1), 7) }, Ui.Gold);
        }
    }
}
