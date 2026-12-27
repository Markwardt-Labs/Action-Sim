namespace Markwardt.LingeringSky;

/// <summary>What somebody who only looks on is told: whom they follow, how that one is, and when it is their own turn.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class WatchPanel(HudContext hud) : HudPanel(hud)
{
    private readonly BattleWords words = new();
    private readonly float width = 420;

    /// <inheritdoc />
    public override void _Draw()
    {
        MatchState match = Hud.World.Match;

        if (Hud.World.Self is not { IsWatching: true } || match.Phase is MatchPhase.Lobby or MatchPhase.Results)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        Vector2 corner = new((Size.X - width) * 0.5f, Size.Y - 128);
        ui.Write(this, ui.Bold, corner - new Vector2(200, 14), Prospect(match), 22, ui.Gold, HorizontalAlignment.Center, width + 400, 5);

        if (Hud.World.Scores.FirstOrDefault(line => line.Id == Hud.World.Watched) is not { } watched)
        {
            return;
        }

        Color tint = Hud.World.ColorOf(watched.State) ?? Hud.Wardrobe.Tint(watched.Look);
        Rect2 plate = new(corner, new Vector2(width, 62));
        ui.Slab(this, plate, ui.Ink with { A = 0.82f }, 0.16f);
        ui.Slab(this, new Rect2(plate.Position, new Vector2(12, plate.Size.Y)), tint, 0.16f);
        ui.Edge(this, plate, ui.Paper with { A = 0.4f }, 1.5f, 0.16f);
        ui.Write(this, ui.Text, corner + new Vector2(36, 28), "You watch", 18, ui.Dim, HorizontalAlignment.Left, -1, 3);
        ui.Write(this, ui.Bold, corner + new Vector2(118, 29), watched.Name, 25, tint.Lightened(0.35f), HorizontalAlignment.Left, -1, 4);
        Rect2 bar = new(corner + new Vector2(34, 40), new Vector2(width - 60, 10));
        ui.Slab(this, bar, ui.Ink);
        ui.Slab(this, new Rect2(bar.Position, new Vector2(bar.Size.X * Math.Clamp(watched.State.Health / (float)Math.Max(watched.State.MaxHealth, 1), 0, 1), bar.Size.Y)), new Color(0.36f, 0.92f, 0.42f));
        ui.Edge(this, bar, ui.Paper with { A = 0.7f }, 1.5f);
        ui.Write(this, ui.Text, new Vector2(0, corner.Y + 88), $"{Hud.Keys.Name("attack")}: the next one   {Hud.Keys.Name("guard")}: the one before   {Hud.Keys.Name("pack")}: {(match.Kind == BattleKind.Tournament ? "the bracket" : "all scores")}", 18, ui.Dim, HorizontalAlignment.Center, Size.X, 4);
    }

    // When whoever looks on fights again.
    private string Prospect(MatchState match)
    {
        if (match.Kind == BattleKind.Rounds)
        {
            return "You join in with the next round";
        }

        if (match.Kind != BattleKind.Tournament)
        {
            return "You join in with the next battle";
        }

        int self = Hud.World.SelfId;
        IReadOnlyList<BoutState> bouts = Hud.World.Bouts;
        return bouts.FirstOrDefault(bout => bout.Phase != BoutPhase.Done && bout.SideOf(self) != 0) is { } own ? $"Your next bout: {words.Stage(own.Stage, bouts[^1].Stage)}"
            : bouts.Any(bout => bout.SideOf(self) != 0) ? "You are out of the tournament"
            : bouts.Count > 0 ? "You join in with the next battle"
            : "";
    }
}
