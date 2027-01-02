namespace Markwardt.LingeringSky;

/// <summary>Says what can be done with whatever the hero stands before.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class PromptPanel(HudContext hud) : HudPanel(hud)
{
    private readonly Dictionary<Verb, string> verbs = new()
    {
        [Verb.Talk] = "Talk",
        [Verb.Give] = "Hand over",
        [Verb.Take] = "Take",
        [Verb.Look] = "Look closer",
        [Verb.Wind] = "Wind",
        [Verb.Board] = "Step in",
        [Verb.Land] = "Step out",
        [Verb.Go] = "Go on",
        [Verb.Catch] = "Catch",
        [Verb.Knock] = "Knock",
        [Verb.Paint] = "Paint",
        [Verb.Hold] = "Hold",
        [Verb.Sit] = "Sit down",
        [Verb.Swap] = "Swap"
    };

    private Vector3 place;
    private string text = "";
    private float shown;

    /// <summary>Gets what can be done, or nothing.</summary>
    public string Offer => shown > 0 ? text : "";

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shown < 0.01f || Hud.Camera.Lens.IsPositionBehind(place))
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        string key = Hud.Keys.Name("reaction");
        float room = MathF.Max(ui.Bold.GetStringSize(key, HorizontalAlignment.Left, -1, 21).X + 16, 34);
        float wide = ui.Bold.GetStringSize(text, HorizontalAlignment.Left, -1, 23).X + room + 50;
        Vector2 at = Hud.Camera.Lens.UnprojectPosition(place).Clamp(new Vector2(wide, 120), Size - new Vector2(wide, 260));
        Rect2 box = new(at - new Vector2(wide * 0.5f, 20 + (6 * shown)), new Vector2(wide, 40));
        ui.Slab(this, new Rect2(box.Position + new Vector2(3, 4), box.Size), ui.Ink with { A = 0.4f * shown });
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.86f * shown));
        ui.Edge(this, box, ui.Gold with { A = 0.7f * shown }, 2);
        Rect2 cap = new(box.Position + new Vector2(14, 6), new Vector2(room, 28));
        ui.Slab(this, cap, ui.Gold with { A = shown }, 0.12f);
        ui.Write(this, ui.Bold, cap.Position + new Vector2(0, 21), key, 21, ui.Ink with { A = shown }, HorizontalAlignment.Center, cap.Size.X + 3, 0);
        ui.Write(this, ui.Bold, box.Position + new Vector2(room + 26, 28), text, 23, ui.Paper with { A = shown }, HorizontalAlignment.Left, -1, 4);
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        bool isOffered = false;

        if (Hud.World.Self is { Focus: > 0, Action: not PlayerAction.Talk } self && Hud.World.Story is { Shot: ShotId.None })
        {
            // A tool that is offered has a card of its own.
            (Verb verb, Vector3 at)? offer = Hud.World.Props.TryGetValue(self.Focus, out PropState? tool) && Hud.Content.Props.IsOffered(tool) ? null
                : Hud.World.Folk.TryGetValue(self.Focus, out FolkState? somebody) ? (somebody.Verb, somebody.Position + new Vector3(0, 2.05f, 0))
                : Hud.World.Props.TryGetValue(self.Focus, out PropState? prop) ? (self.Riding != 0 ? Verb.Land : prop.Verb, prop.Position + new Vector3(0, 1.1f, 0))
                : null;

            if (offer is { } found && verbs.TryGetValue(found.Item1, out string? words))
            {
                isOffered = true;
                text = words;
                place = found.Item2;
            }
        }

        shown = Math.Clamp(shown + (delta * (isOffered ? 9 : -9)), 0, 1);
    }
}
