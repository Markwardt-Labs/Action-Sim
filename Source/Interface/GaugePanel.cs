namespace Markwardt.ActionSim;

/// <summary>The player's gauges in the lower right corner: health, magic, surge and what is left of the items.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class GaugePanel(HudContext hud) : HudPanel(hud)
{
    private readonly float healthWidth = 430;
    private readonly float magicWidth = 310;
    private float trail = 1;
    private float jolt;
    private int lastHealth = Tuning.MaxHealth;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Hud.World.Self is not { IsWatching: false } self)
        {
            return;
        }

        // In the story there is no gauge until something hurts, and none while the camera goes its own way.
        StoryState? story = Hud.World.Story;

        if (story is not null && (!story.Signs.HasFlag(Signs.Gauges) || story.Shot != ShotId.None || self.Action == PlayerAction.Talk))
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        int tick = Hud.Client.Prediction?.Tick ?? 0;
        Appearance look = Hud.Client.Roster.TryGetValue(Hud.World.SelfId, out RosterName roster) ? roster.Look : Appearance.Plain;
        Vector2 shake = new(MathF.Sin(Clock * 90) * jolt * 7, MathF.Cos(Clock * 70) * jolt * 4);
        float right = Size.X - 150 + shake.X;
        float bottom = Size.Y - 44 + shake.Y;
        float health = Math.Clamp(self.Health / (float)Math.Max(self.MaxHealth, 1), 0, 1);
        bool isLow = health < 0.26f && self.IsAlive;
        Color life = isLow ? new Color(1, 0.25f, 0.25f).Lerp(new Color(1, 0.7f, 0.3f), 0.5f + (0.5f * MathF.Sin(Clock * 12))) : new Color(0.36f, 0.92f, 0.42f);
        Rect2 healthBox = new(right - healthWidth, bottom - 62, healthWidth, 28);
        Bar(healthBox, health, life, trail, new Color(1, 0.95f, 0.8f));
        ui.Write(this, ui.Bold, healthBox.Position + new Vector2(-48, 23), "HP", 24, ui.Paper);
        ui.Write(this, ui.Text, healthBox.Position + new Vector2(0, 22), $"{Math.Max(self.Health, 0)}", 21, ui.Paper, HorizontalAlignment.Right, healthWidth - 12, 4);

        if (story is not null)
        {
            Echo(self, new Vector2(right - healthWidth, bottom - 10));
            Portrait(new Vector2(right + 62, bottom - 50), look, self);
            return;
        }

        Rect2 magicBox = new(right - magicWidth - 9, bottom - 28, magicWidth, 20);

        if (self.IsCharging)
        {
            float charged = 1 - Math.Clamp((self.MagicChargeEnd - tick) / (float)Tuning.MagicChargeTicks, 0, 1);
            Bar(magicBox, charged, new Color(1, 0.4f, 0.75f), 0, default);
            ui.Write(this, ui.Bold, magicBox.Position + new Vector2(-78, 18), "CHARGE", 19, new Color(1, 0.6f, 0.85f), HorizontalAlignment.Left, -1, 4);
        }
        else
        {
            Bar(magicBox, Math.Clamp(self.Magic / (float)Tuning.MaxMagic, 0, 1), new Color(0.3f, 0.58f, 1), 0, default);
            ui.Write(this, ui.Bold, magicBox.Position + new Vector2(-48, 18), "MP", 21, ui.Paper, HorizontalAlignment.Left, -1, 4);
        }

        Surge(self, tick, new Vector2(right - 318, bottom - 98));
        Portrait(new Vector2(right + 62, bottom - 50), look, self);
        ui.Write(this, ui.Text, new Vector2(right - magicWidth - 240, bottom - 10), $"Tonic x{self.Tonics}    Ether x{self.Ethers}", 20, ui.Dim, HorizontalAlignment.Left, -1, 4);
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        if (Hud.World.Self is not { } self)
        {
            return;
        }

        float health = Math.Clamp(self.Health / (float)Math.Max(self.MaxHealth, 1), 0, 1);

        if (self.Health < lastHealth)
        {
            jolt = 1;
        }

        lastHealth = self.Health;
        trail = health >= trail ? health : MathF.Max(health, trail - (delta * 0.35f));
        jolt = MathF.Max(0, jolt - (delta * 4));
    }

    // What a hero of the story has to eat, and the echo energy once there is any.
    private void Echo(PlayerState self, Vector2 at)
    {
        IUiKit ui = Hud.Ui;
        ui.Write(this, ui.Text, at, $"Bread x{self.Bread}    Jam x{self.Jam}", 21, ui.Paper, HorizontalAlignment.Left, -1, 4);

        if (self.Energy > 0)
        {
            Color glow = new Color(0.62f, 0.86f, 1).Lerp(Colors.White, 0.25f + (0.25f * MathF.Sin(Clock * 3)));
            ui.Write(this, ui.Bold, at, $"Echo energy {self.Energy}", 21, glow, HorizontalAlignment.Right, healthWidth - 12, 4);
        }
    }

    private void Bar(Rect2 box, float share, Color fill, float behind, Color behindColor)
    {
        IUiKit ui = Hud.Ui;
        ui.Slab(this, new Rect2(box.Position + new Vector2(3, 4), box.Size), ui.Ink with { A = 0.5f });
        ui.Slab(this, box, ui.Ink with { A = 0.86f });

        if (behind > share)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(box.Size.X * behind, box.Size.Y)), behindColor with { A = 0.8f });
        }

        if (share > 0.002f)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(box.Size.X * share, box.Size.Y)), fill);
            ui.Slab(this, new Rect2(box.Position + new Vector2(box.Size.Y * 0.16f, 2), new Vector2(MathF.Max(box.Size.X * share - 4, 0), box.Size.Y * 0.34f)), Colors.White with { A = 0.28f });
        }

        ui.Edge(this, box, ui.Paper with { A = 0.9f }, 2);
    }

    // Four pips of surge, or, while a form is taken, how much of it is left.
    private void Surge(PlayerState self, int tick, Vector2 at)
    {
        IUiKit ui = Hud.Ui;
        FormDefinition form = Hud.Content.Forms[self.Form];

        if (self.Form != FormId.Base)
        {
            Color tint = self.Form == FormId.Ember ? new Color(1, 0.5f, 0.15f) : new Color(0.3f, 0.85f, 1);
            Bar(new Rect2(at, new Vector2(300, 18)), Math.Clamp((self.FormEnd - tick) / (float)Math.Max(form.Duration, 1), 0, 1), tint, 0, default);
            ui.Write(this, ui.Title, at + new Vector2(-104, 17), form.Name.ToUpperInvariant(), 19, tint, HorizontalAlignment.Left, -1, 4);
            return;
        }

        int pips = Tuning.MaxSurge / Tuning.SurgeBar;

        for (int pip = 0; pip < pips; pip++)
        {
            float share = Math.Clamp((self.Surge - (pip * Tuning.SurgeBar)) / (float)Tuning.SurgeBar, 0, 1);
            Rect2 box = new(at + new Vector2(pip * 76, 0), new Vector2(68, 16));
            ui.Slab(this, box, ui.Ink with { A = 0.86f });

            if (share > 0.01f)
            {
                float glow = share >= 1 ? 0.75f + (0.25f * MathF.Sin((Clock * 5) + pip)) : 0.6f;
                ui.Slab(this, new Rect2(box.Position, new Vector2(box.Size.X * share, box.Size.Y)), new Color(glow, 0.82f * glow, 0.3f * glow));
            }

            ui.Edge(this, box, ui.Gold with { A = share >= 1 ? 1 : 0.5f }, 2);
        }

        ui.Write(this, ui.Title, at + new Vector2(-88, 15), "SURGE", 17, ui.Gold, HorizontalAlignment.Left, -1, 4);
    }

    private void Portrait(Vector2 middle, Appearance look, PlayerState self)
    {
        IUiKit ui = Hud.Ui;
        float size = 56;
        Vector2[] diamond = [middle + new Vector2(0, -size), middle + new Vector2(size, 0), middle + new Vector2(0, size), middle + new Vector2(-size, 0)];
        Color face = self.Form == FormId.Ember ? new Color(1, 0.45f, 0.15f) : self.Form == FormId.Tide ? new Color(0.25f, 0.8f, 1) : Hud.Wardrobe.Tint(look);
        DrawColoredPolygon([.. diamond.Select(corner => corner + new Vector2(4, 5))], ui.Ink with { A = 0.5f });
        DrawColoredPolygon(diamond, face.Darkened(self.IsAlive ? 0.1f : 0.6f));
        DrawPolyline([.. diamond, diamond[0]], ui.Gold, 3.5f, true);
        float turn = Clock * 0.6f;
        Color trim = Hud.Wardrobe.Color(look, LookPart.OutfitSecond);

        for (int point = 0; point < 4; point++)
        {
            float angle = turn + (MathF.PI * 0.5f * point);
            Vector2 tip = middle + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * size * 0.62f);
            Vector2 side = new Vector2(MathF.Cos(angle + (MathF.PI * 0.5f)), MathF.Sin(angle + (MathF.PI * 0.5f))) * size * 0.14f;
            DrawColoredPolygon([middle + side, tip, middle - side], trim);
        }

        DrawCircle(middle, size * 0.15f, Colors.White);
    }
}
