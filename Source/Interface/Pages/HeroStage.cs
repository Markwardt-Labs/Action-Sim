namespace Markwardt.LingeringSky;

/// <summary>Where heroes stand on a page, as they are dressed at the moment: a small world of its own, seen through a window without a frame.</summary>
internal sealed partial class HeroStage : Control
{
    /// <summary>Builds the stage.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="wardrobe">Knows what clothes look like.</param>
    public HeroStage(Flourish art, IWorldViews views, IWardrobe wardrobe)
    {
        this.art = art;
        this.views = views;
        this.wardrobe = wardrobe;
        MouseFilter = MouseFilterEnum.Ignore;
        window = new SubViewport { OwnWorld3D = true, TransparentBg = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled, HandleInputLocally = false, GuiDisableInput = true };
        AddChild(window);
        lens = new Camera3D
        {
            Fov = angle,
            Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.ClearColor, AmbientLightSource = Godot.Environment.AmbientSource.Disabled, TonemapMode = Godot.Environment.ToneMapper.Linear }
        };
        window.AddChild(lens);
        DirectionalLight3D sun = new() { LightColor = new Color(1, 0.98f, 0.95f), LightEnergy = 1.14f, ShadowEnabled = true, ShadowBlur = 0.6f, DirectionalShadowMaxDistance = 20 };
        window.AddChild(sun);
        sun.LookAtFromPosition(new Vector3(-7, 11, 12), Vector3.Zero, Vector3.Up);
        picture = new TextureRect { Texture = window.GetTexture(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore };
        AddChild(picture);
    }

    private readonly Flourish art;
    private readonly IWorldViews views;
    private readonly IWardrobe wardrobe;
    private readonly SubViewport window;
    private readonly Camera3D lens;
    private readonly TextureRect picture;
    private readonly Dictionary<int, PlayerView> heroes = [];
    private readonly Dictionary<(Appearance Look, Dress Dress), Appearance> dressed = [];
    private readonly float angle = 20;
    private readonly float start = 0.32f;
    private StageShot shot;
    private float clock;
    private float turned;

    /// <summary>The heroes on the stage, by player.</summary>
    public IReadOnlyDictionary<int, PlayerView> Heroes => heroes;

    /// <summary>How far apart heroes stand on the page, by the width of the window.</summary>
    public float Gap => Size.X / Tuning.PartySize;

    /// <summary>Turns the own hero.</summary>
    /// <param name="by">How far, in radians.</param>
    public void Turn(float by)
        => turned = Heading.Wrap(turned + by);

    /// <summary>Faces the hero to the front again, as it is when a page is opened.</summary>
    public void Face()
        => turned = 0;

    /// <summary>Brings the stage up to date. To be called each frame it can be seen.</summary>
    /// <param name="now">How everything stands.</param>
    /// <param name="wanted">Who is to be seen.</param>
    /// <param name="box">Where on the page.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(HeroStanding now, StageShot wanted, Rect2 box, float delta)
    {
        shot = wanted;
        clock += delta;
        Visible = shot != StageShot.None;
        window.RenderTargetUpdateMode = Visible ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;

        if (!Visible)
        {
            return;
        }

        Position = box.Position;
        Size = box.Size;
        picture.Size = box.Size;

        // The picture is as sharp as the window of the game, however far that is stretched.
        Vector2 scale = GetViewport().GetFinalTransform().Scale;
        window.Size = new Vector2I(Math.Max((int)(box.Size.X * scale.X), 16), Math.Max((int)(box.Size.Y * scale.Y), 16));
        float tall = shot == StageShot.Own ? 2.7f : 2.66f;
        float far = tall * 0.5f / MathF.Tan(Mathf.DegToRad(angle * 0.5f));
        float level = (tall * 0.5f) - (shot == StageShot.Own ? 0.3f : 0.12f);
        lens.LookAtFromPosition(new Vector3(0, level + 0.12f, far), new Vector3(0, level, 0), Vector3.Up);
        float gap = tall / box.Size.Y * Gap;
        int place = 0;

        foreach (ScoreLine line in now.Party.Where(line => shot == StageShot.Party || line.Id == now.Own).OrderBy(line => line.Id))
        {
            bool isOwn = line.Id == now.Own;
            float across = shot == StageShot.Own ? 0 : (place++ - ((Tuning.PartySize - 1) * 0.5f)) * gap;
            Stand(line, isOwn ? now.Self : line.State, new Vector3(across, 0, 0), shot == StageShot.Own ? start + turned : -across * 0.09f, now.Tick, delta);
        }

        foreach (int gone in heroes.Keys.Where(id => now.Party.All(line => line.Id != id)).ToArray())
        {
            heroes[gone].QueueFree();
            heroes.Remove(gone);
        }

        foreach ((int id, PlayerView hero) in heroes)
        {
            hero.Visible = shot == StageShot.Party || id == now.Own;
        }

        QueueRedraw();
    }

    /// <summary>Stops drawing the stage, for as long as nobody sees it.</summary>
    public void Rest()
        => window.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shot == StageShot.Own)
        {
            Moon(new Vector2(Size.X * 0.5f, Size.Y * 0.49f), Size.Y * 0.31f);
            Pool(new Vector2(Size.X * 0.5f, Size.Y * 0.892f), 190);
            return;
        }

        for (int place = 0; place < Tuning.PartySize; place++)
        {
            Pool(new Vector2(Gap * (place + 0.5f), Size.Y * 0.952f), 150);
        }
    }

    // A pale disc behind the hero with rings around it, as rain leaves them on water.
    private void Moon(Vector2 middle, float radius)
    {
        art.Shine(this, middle, Vector2.One * radius * 3.4f, new Color(0.55f, 0.55f, 1, 0.42f));
        DrawCircle(middle, radius, new Color(0.62f, 0.62f, 1, 0.1f), true, -1, true);

        for (int ring = 0; ring < 3; ring++)
        {
            float share = Mathf.PosMod((clock * 0.07f) + (ring / 3f), 1);
            DrawArc(middle, radius * (0.72f + (0.62f * share)), 0, MathF.Tau, 96, art.Ui.Gold with { A = 0.42f * MathF.Sin(share * MathF.PI) }, 1.5f, true);
        }

        for (int mark = 0; mark < 24; mark++)
        {
            Vector2 way = Vector2.Up.Rotated((mark * MathF.Tau / 24) + (clock * 0.02f));
            DrawLine(middle + (way * radius), middle + (way * (radius + (mark % 6 == 0 ? 16 : 7))), art.Ui.Gold with { A = 0.55f }, mark % 6 == 0 ? 2.5f : 1.5f, true);
        }

        DrawArc(middle, radius, 0, MathF.Tau, 96, art.Ui.Gold with { A = 0.5f }, 1.5f, true);
    }

    // What the hero stands on.
    private void Pool(Vector2 middle, float radius)
    {
        art.Shine(this, middle, new Vector2(radius * 2.8f, radius * 0.9f), new Color(0.5f, 0.55f, 1, 0.55f));
        DrawSetTransform(middle, 0, new Vector2(1, 0.2f));

        for (int ring = 0; ring < 3; ring++)
        {
            float share = Mathf.PosMod((clock * 0.12f) + (ring / 3f), 1);
            DrawArc(Vector2.Zero, radius * (0.35f + (0.65f * share)), 0, MathF.Tau, 72, new Color(0.86f, 0.88f, 1, 0.5f * MathF.Sin(share * MathF.PI)), 3, true);
        }

        DrawSetTransform(Vector2.Zero);
    }

    private void Stand(ScoreLine line, PlayerState state, Vector3 place, float yaw, double tick, float delta)
    {
        if (!heroes.TryGetValue(line.Id, out PlayerView? hero))
        {
            hero = views.Player();
            hero.IsAtEase = true;
            heroes.Add(line.Id, hero);
            window.AddChild(hero);
        }

        if (!dressed.TryGetValue((line.Look, state.Dress), out Appearance? look))
        {
            look = wardrobe.Wear(line.Look, state.Dress);
            dressed.Add((line.Look, state.Dress), look);
        }

        // Whoever eats is seen eating. Whatever else a hero does out there, here they stand.
        bool isEating = state.Action == PlayerAction.Item;
        PlayerState shown = isEating ? state : new PlayerState { Weapon = state.Weapon, MaxHealth = state.MaxHealth, Health = state.MaxHealth };
        hero.Show(shown, place, yaw, isEating ? tick : (clock + line.Id) * SimTime.TicksPerSecond, look, "", delta);
    }
}
