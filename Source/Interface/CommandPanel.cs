namespace Markwardt.LingeringSky;

/// <summary>The command menu in the lower left corner, with the reaction command above it while one is on offer.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class CommandPanel(HudContext hud) : HudPanel(hud)
{
    private readonly float rowHeight = 44;
    private readonly float rowWidth = 290;
    private readonly float gap = 5;
    private float slide;
    private MenuPage shown;

    /// <inheritdoc />
    public override void _Draw()
    {
        // Whoever looks on has nothing to choose.
        if (Hud.World.Self is { IsWatching: true })
        {
            return;
        }

        // Where there is nothing to strike with and nothing to eat there is nothing to choose either.
        if (Hud.World.Story is { } story && (story.Shot != ShotId.None || Hud.World.Self is not { } hero || hero.Action == PlayerAction.Talk || (hero.Weapon == WeaponId.Bare && !(hero.Bread + hero.Jam > 0 && hero.Health < hero.MaxHealth))))
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        CommandMenu menu = Hud.Menu;
        (string title, Color tint) = menu.Page switch
        {
            MenuPage.Magic => ("MAGIC", new Color(0.4f, 0.26f, 0.82f)),
            MenuPage.Items => ("ITEMS", new Color(0.14f, 0.5f, 0.38f)),
            MenuPage.Surge => ("SURGE", new Color(0.74f, 0.44f, 0.1f)),
            _ => ("ACTIONS", new Color(0.07f, 0.42f, 0.5f))
        };
        float left = 34 - (slide * 40);
        float bottom = Size.Y - 34;
        float top = bottom - (menu.Rows.Count * (rowHeight + gap));
        float fade = 1 - slide;
        ui.Slab(this, new Rect2(left, top - 30, 190, 26), ui.Ink with { A = 0.9f * fade });
        ui.Write(this, ui.Title, new Vector2(left + 22, top - 10), title, 17, ui.Gold with { A = fade }, HorizontalAlignment.Left, -1, 0);

        for (int index = 0; index < menu.Rows.Count; index++)
        {
            CommandRow row = menu.Rows[index];
            bool isChosen = index == menu.Cursor;
            float x = left + (isChosen ? 20 : 0);
            Rect2 box = new(x, top + (index * (rowHeight + gap)), rowWidth, rowHeight);
            Color face = row.IsEnabled ? (isChosen ? tint.Lightened(0.22f) : tint.Darkened(0.25f)) : new Color(0.2f, 0.2f, 0.3f);
            ui.Slab(this, new Rect2(box.Position + new Vector2(4, 5), box.Size), ui.Ink with { A = 0.55f * fade });
            ui.Slab(this, box, face with { A = (isChosen ? 0.96f : 0.82f) * fade });
            ui.Edge(this, box, (isChosen ? ui.Gold : ui.Paper with { A = 0.35f }) with { A = (isChosen ? 1 : 0.35f) * fade }, isChosen ? 3 : 1.5f);
            Color ink = row.IsEnabled ? (isChosen ? Colors.White : ui.Paper) : ui.Dim with { A = 0.7f };
            ui.Write(this, ui.Bold, box.Position + new Vector2(40, 31), row.Label, 27, ink with { A = ink.A * fade }, HorizontalAlignment.Left, -1, 5);

            if (row.Detail.Length > 0)
            {
                ui.Write(this, ui.Text, box.Position + new Vector2(0, 30), row.Detail, 22, (row.IsEnabled ? ui.Gold : ui.Dim) with { A = fade }, HorizontalAlignment.Right, rowWidth - 16, 4);
            }

            if (isChosen)
            {
                Vector2 mark = box.Position + new Vector2(20 + (MathF.Sin(Clock * 6) * 2.5f), rowHeight * 0.5f);
                DrawColoredPolygon([mark + new Vector2(-8, 0), mark + new Vector2(0, -8), mark + new Vector2(8, 0), mark + new Vector2(0, 8)], ui.Gold with { A = fade });
            }
        }

        if (Hud.World.Self is { Reaction: not ReactionKind.None } self)
        {
            float beat = 0.5f + (0.5f * MathF.Sin(Clock * 14));
            Rect2 box = new(34, top - 98, 330, 52);
            ui.Slab(this, new Rect2(box.Position + new Vector2(4, 5), box.Size), ui.Ink with { A = 0.6f });
            ui.Slab(this, box, new Color(0.1f, 0.62f, 0.4f).Lerp(new Color(0.3f, 0.95f, 0.6f), beat));
            ui.Edge(this, box, Colors.White, 3);
            ui.Write(this, ui.Bold, box.Position + new Vector2(30, 36), Hud.Content.Reactions[self.Reaction].Name, 32, Colors.White);
            ui.Write(this, ui.Text, box.Position + new Vector2(0, 35), Hud.Keys.Name("reaction"), 22, ui.Ink, HorizontalAlignment.Right, box.Size.X - 18, 0);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        if (shown != Hud.Menu.Page)
        {
            shown = Hud.Menu.Page;
            slide = 1;
        }

        slide = MathF.Max(0, slide - (delta * 7));
    }
}
