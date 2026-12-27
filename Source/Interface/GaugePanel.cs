namespace Markwardt.LingeringSky;

/// <summary>The player's gauges in the lower right corner: health, magic, surge and what is left of the items.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class GaugePanel(HudContext hud) : HudPanel(hud)
{
    private readonly float healthWidth = 430;
    private readonly float magicWidth = 310;
    private float trail = 1;
    private float jolt;
    private int lastHealth = Tuning.MaxHealth;
    private readonly float guardLinger = 0.7f;
    private readonly float guardLow = 0.35f;
    private readonly int shards = 9;
    private float guardShown;
    private float guardTrail = 1;
    private float guardJolt;
    private float guardBreak;
    private int lastWear;
    private bool wasBroken;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Hud.World.Self is not { IsWatching: false } self)
        {
            return;
        }

        // In the story there is no gauge until something hurts, and none while the camera goes its own way.
        StoryState? story = Hud.World.Story;

        if (story is not null && (story.Shot != ShotId.None || self.Action == PlayerAction.Talk))
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        int tick = Hud.Client.Prediction?.Tick ?? 0;
        Guard(self, tick, new Rect2(Size.X - 150 - healthWidth, Size.Y - 44 - 78, healthWidth, 11));

        if (story is not null && !story.Signs.HasFlag(Signs.Gauges))
        {
            return;
        }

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
        int tick = Hud.Client.Prediction?.Tick ?? 0;
        int strength = StrengthOf(self);
        int wear = Math.Min(self.WearAt(tick), strength);
        bool isBroken = self.IsAlive && self.IsGuardBroken(strength, tick);
        float whole = 1 - (wear / (float)strength);
        guardShown = self.IsAlive && (self.IsGuarding || wear > 0) ? MathF.Min(guardShown + (delta * 6), guardLinger) : MathF.Max(guardShown - delta, 0);
        guardJolt = wear > lastWear + 4 ? 1 : MathF.Max(0, guardJolt - (delta * 5));
        guardBreak = isBroken && !wasBroken ? 1 : MathF.Max(0, guardBreak - (delta * 1.4f));
        guardTrail = whole >= guardTrail ? whole : MathF.Max(whole, guardTrail - (delta * 0.6f));
        lastWear = wear;
        wasBroken = isBroken;
    }

    private int StrengthOf(PlayerState self)
        => Math.Max(Hud.Content.Weapons[self.Wielded].GuardOf(self), 1);

    // What is left of the guard, right above the health it stands before. It is only there while there is something to tell: it cracks as it wears down, falls apart when it breaks, and shows from where on a broken one can be raised again.
    private void Guard(PlayerState self, int tick, Rect2 box)
    {
        float alpha = Math.Clamp(guardShown / 0.3f, 0, 1);

        if (alpha <= 0)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        int strength = StrengthOf(self);
        float whole = 1 - (Math.Min(self.WearAt(tick), strength) / (float)strength);
        bool isBroken = self.IsGuardBroken(strength, tick);
        float beat = 0.5f + (0.5f * MathF.Sin(Clock * 14));
        Color steel = new(0.6f, 0.86f, 1);
        Color fill = isBroken ? new Color(0.62f, 0.4f, 0.42f) : whole < guardLow ? steel.Lerp(new Color(1, 0.62f, 0.3f), beat) : steel;
        Color frame = isBroken ? new Color(1, 0.45f, 0.35f).Lerp(ui.Paper, beat) : ui.Paper;
        box.Position += new Vector2(MathF.Sin(Clock * 95) * guardJolt * 5, MathF.Cos(Clock * 80) * guardJolt * 2);
        ui.Slab(this, new Rect2(box.Position + new Vector2(3, 3), box.Size), ui.Ink with { A = 0.5f * alpha });
        ui.Slab(this, box, ui.Ink with { A = 0.86f * alpha });

        if (guardTrail > whole && !isBroken)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(box.Size.X * guardTrail, box.Size.Y)), Colors.White with { A = 0.8f * alpha });
        }

        if (whole > 0.002f)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(box.Size.X * whole, box.Size.Y)), fill with { A = alpha });
        }

        // One crack for every fifth that is gone.
        for (int crack = 1; crack < 5 && !isBroken; crack++)
        {
            if (1 - whole > crack * 0.2f)
            {
                Vector2 at = box.Position + new Vector2(box.Size.X * (((crack * 0.37f) % 1) * whole), 0);
                DrawPolyline([at + new Vector2(2, 0), at + new Vector2(-3, 4), at + new Vector2(3, 6), at + new Vector2(-2, box.Size.Y)], ui.Ink with { A = 0.9f * alpha }, 2);
            }
        }

        if (isBroken)
        {
            float ready = box.Position.X + (box.Size.X * Tuning.GuardReadyShare / 100);
            DrawLine(new Vector2(ready + 2, box.Position.Y - 3), new Vector2(ready - 2, box.End.Y + 3), ui.Gold with { A = alpha }, 3);
        }

        ui.Edge(this, box, frame with { A = 0.9f * alpha }, 2);
        ui.Write(this, ui.Bold, box.Position + new Vector2(isBroken ? -94 : -72, 12), isBroken ? "BROKEN" : "GUARD", 18, isBroken ? frame with { A = alpha } : ui.Paper with { A = alpha }, HorizontalAlignment.Left, -1, 4);

        // The pieces fly apart and drop.
        for (int shard = 0; shard < shards && guardBreak > 0; shard++)
        {
            float gone = 1 - guardBreak;
            float side = ((shard + 0.5f) / shards) - 0.5f;
            Vector2 at = box.Position + new Vector2((box.Size.X * (side + 0.5f)) + (side * 150 * gone), (-46 * gone * (1 + (shard % 3 * 0.5f))) + (150 * gone * gone));
            Vector2 way = new Vector2(16, 0).Rotated(gone * 7 * (shard % 2 == 0 ? 1 : -1));
            Vector2 rise = new Vector2(way.Y, -way.X) * 0.42f;
            DrawPrimitive([at - way - rise, at + way - (rise * 0.4f), at + rise], [.. Enumerable.Repeat(steel.Lerp(Colors.White, guardBreak) with { A = MathF.Min(guardBreak * 2, 1) }, 3)], []);
        }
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
