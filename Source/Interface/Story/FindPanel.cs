namespace Markwardt.LingeringSky;

/// <summary>Shows what the player has just come by, and what it is good for.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the sounds go.</param>
internal sealed partial class FindPanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly GearWords words = new();
    private readonly ThingBook things = new(hud.Content);
    private readonly Queue<(string Name, string Text, bool IsGreat, IconId Icon)> waiting = [];
    private readonly float life = 4.6f;
    private (string Name, string Text, bool IsGreat, IconId Icon) shown;
    private float age = 99;

    /// <summary>Gets the name of what is shown, or nothing.</summary>
    public string Find => age < life ? shown.Name : "";

    /// <summary>Tells of something the player came by.</summary>
    /// <param name="find">What, as the bits of a kit, or nothing for food.</param>
    /// <param name="isJam">Whether the food is jam.</param>
    public void Tell(Kit find, bool isJam)
    {
        if (find == Kit.None)
        {
            Add(isJam ? "Jam" : "Bread", "", false, isJam ? IconId.Jam : IconId.Bread);
            return;
        }

        foreach (Kit one in Enum.GetValues<Kit>().Where(one => one is not Kit.None and not Kit.All && find.HasFlag(one)))
        {
            CharmId charm = Enum.GetValues<CharmId>().FirstOrDefault(charm => charm != CharmId.None && one.Holds(charm));
            Dress dress = Enum.GetValues<Dress>().FirstOrDefault(dress => dress != Dress.Own && one.Holds(dress));
            Add(words.Find(one), charm != CharmId.None ? words.Charm(charm).Text : dress != Dress.Own ? words.Clothes(dress).Text : "", charm != CharmId.None, things.Find(one)?.Icon ?? IconId.None);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (age >= life)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float enter = Math.Clamp(age * 5, 0, 1);
        float fade = enter * Math.Clamp((life - age) * 3, 0, 1);
        bool hasText = shown.Text.Length > 0;
        float wide = MathF.Max(ui.Title.GetStringSize(shown.Name, HorizontalAlignment.Left, -1, 27).X, ui.Text.GetStringSize(shown.Text, HorizontalAlignment.Left, -1, 21).X) + 114;
        Rect2 box = new(34 - ((1 - enter) * 60), 104, wide, hasText ? 78 : 48);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 5), box.Size), ui.Ink with { A = 0.35f * fade }, 0.14f);
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.84f * fade), 0.14f);
        ui.Edge(this, box, (shown.IsGreat ? ui.Gold : ui.Dim) with { A = 0.7f * fade }, 2, 0.14f);
        Vector2 mark = box.Position + new Vector2(40, box.Size.Y * 0.5f);
        float turn = Clock * 1.4f;

        for (int ray = 0; ray < 4; ray++)
        {
            Vector2 way = Vector2.Right.Rotated(turn + (ray * MathF.PI * 0.5f));
            DrawColoredPolygon([mark + (way.Orthogonal() * 3), mark + (way * 34), mark - (way.Orthogonal() * 3)], ui.Gold with { A = 0.45f * fade });
        }

        ui.Icon(this, shown.Icon, mark, hasText ? 62 : 44, new Color(1, 1, 1, fade));
        ui.Write(this, ui.Title, box.Position + new Vector2(88, 34), shown.Name, 27, ui.Paper with { A = fade }, HorizontalAlignment.Left, -1, 4);

        if (hasText)
        {
            ui.Write(this, ui.Text, box.Position + new Vector2(86, 63), shown.Text, 21, ui.Dim with { A = fade }, HorizontalAlignment.Left, -1, 4);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        bool isTalking = Hud.World.Self is { Action: PlayerAction.Talk };

        if (age < life)
        {
            age += delta;
        }
        else if (!isTalking && waiting.TryDequeue(out (string Name, string Text, bool IsGreat, IconId Icon) next))
        {
            shown = next;
            age = 0;
            sounds.Play(next.IsGreat ? SoundKind.Charm : SoundKind.PickUp, -7);
        }
    }

    private void Add(string name, string text, bool isGreat, IconId icon)
    {
        if (name.Length > 0 && !waiting.Any(find => find.Name == name))
        {
            waiting.Enqueue((name, text, isGreat, icon));
        }
    }
}
