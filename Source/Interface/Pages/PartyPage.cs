namespace Markwardt.LingeringSky;

/// <summary>Who comes along, as they stand there, and how they are.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="content">The game content.</param>
internal sealed partial class PartyPage(Flourish art, IGameContent content) : HeroPage(art)
{
    private readonly ThingBook things = new(content);
    private readonly Color life = new(0.36f, 0.86f, 0.46f);

    /// <inheritdoc />
    public override StageShot Shot => StageShot.Party;

    /// <inheritdoc />
    public override Rect2 Stage => new(60, 0, 1480, 604);

    /// <inheritdoc />
    public override void Begin()
        => GetViewport().GuiReleaseFocus();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Now is not { } now)
        {
            return;
        }

        ScoreLine[] party = [.. now.Party.OrderBy(line => line.Id)];
        float gap = Stage.Size.X / Tuning.PartySize;

        for (int place = 0; place < Tuning.PartySize; place++)
        {
            Rect2 box = new(Stage.Position.X + (gap * place) + 12, 612, gap - 24, 198);

            if (place < party.Length)
            {
                Friend(now, party[place], box);
            }
            else
            {
                Free(now, box, place == party.Length);
            }
        }
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
    }

    private void Friend(HeroStanding now, ScoreLine line, Rect2 box)
    {
        bool isOwn = line.Id == now.Own;
        PlayerState state = isOwn ? now.Self : line.State;
        Art.Panel(this, box);
        Vector2 at = box.Position + new Vector2(26, 0);
        float width = box.Size.X - 52;
        Ui.Write(this, Ui.Title, at + new Vector2(0, 42), line.Name, 27, isOwn ? Ui.Gold : Ui.Paper, HorizontalAlignment.Left, width - 130, 5);
        float far = state.Position.DistanceTo(now.Self.Position);
        (string word, Color color) = !state.IsAlive ? ("Down", Art.Worse) : isOwn ? ("You", Ui.Gold) : far < 12 ? ("Beside you", Art.Better) : ($"{far:0} m away", Ui.Dim);
        Ui.Write(this, Ui.Bold, at + new Vector2(0, 40), word, 19, color, HorizontalAlignment.Right, width, 4);

        if (now.IsSerious)
        {
            Art.Bar(this, new Rect2(at + new Vector2(0, 60), new Vector2(width - 90, 13)), state.Health / (float)Math.Max(state.MaxHealth, 1), life);
            Ui.Write(this, Ui.Bold, at + new Vector2(0, 74), $"{state.Health} / {state.MaxHealth}", 19, Ui.Paper, HorizontalAlignment.Right, width, 3);
        }

        Thing? tool = things.Find(state.Weapon);
        Thing? clothes = things.Find(state.Dress);
        Carry(at + new Vector2(0, 90), tool?.Icon ?? IconId.Hand, "Tool", tool?.Name ?? "Bare hands");
        Carry(at + new Vector2(width * 0.5f, 90), clothes?.Icon ?? IconId.Shirt, "Clothes", state.Dress == Dress.Own ? "Their own" : clothes?.Name ?? "");

        void Carry(Vector2 corner, IconId icon, string kind, string name)
        {
            Vector2 middle = corner + new Vector2(32, 46);
            DrawCircle(middle, 31, Ui.Ink with { A = 0.7f }, true, -1, true);
            DrawArc(middle, 31, 0, MathF.Tau, 48, Ui.Gold with { A = 0.45f }, 1.5f, true);
            Ui.Icon(this, icon, middle, 52);
            Ui.Write(this, Ui.Bold, corner + new Vector2(74, 38), kind.ToUpperInvariant(), 14, Ui.Gold, outline: 3);
            Art.Write(this, corner + new Vector2(74, 62), isOwn && name == "Their own" ? "Your own" : name, 20, (width * 0.5f) - 78, Ui.Paper);
        }
    }

    private void Free(HeroStanding now, Rect2 box, bool isFirst)
    {
        Ui.Slab(this, box, Ui.Ink with { A = 0.42f }, 0);
        Ui.Edge(this, box, Ui.Dim with { A = 0.3f }, 1.5f, 0);
        Vector2 middle = new(box.GetCenter().X, 372);
        Ui.Icon(this, IconId.Hero, middle, 190, new Color(0.5f, 0.5f, 0.85f, 0.2f + (0.05f * MathF.Sin(Clock * 1.5f))));
        Ui.Write(this, Ui.Title, box.Position + new Vector2(0, 50), "A free place", 24, Ui.Dim, HorizontalAlignment.Center, box.Size.X, 5);

        if (isFirst)
        {
            Art.Write(this, box.Position + new Vector2(30, 90), $"Friends can come along at any time: Story Mode, Join a friend's story{(now.Port is { } port ? $", or your address and the port {port}" : "")}.", 20, box.Size.X - 60, Ui.Dim);
        }
    }
}
