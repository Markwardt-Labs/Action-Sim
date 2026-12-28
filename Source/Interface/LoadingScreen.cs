namespace Markwardt.LingeringSky;

/// <summary>
/// What is seen while the game starts. It has everything painted that was ordered, then the scenes of the title screen built, and
/// then shows each of those once behind itself, so that nothing is left that could hold up the title screen.
/// </summary>
internal sealed partial class LoadingScreen : Node
{
    /// <summary>Builds the screen.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="titles">The scenes of the title screen.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="sounds">Plays the sounds.</param>
    public LoadingScreen(IUiKit ui, TitleStage titles, IWorldViews views, SoundStage sounds)
    {
        this.ui = ui;
        this.titles = titles;
        this.views = views;
        this.sounds = sounds;
        CanvasLayer layer = new() { Layer = 10 };
        AddChild(layer);
        cover = new Control { Theme = ui.Theme };
        cover.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        cover.Draw += Paint;
        layer.AddChild(cover);
        Label name = new() { Text = "LINGERING SKY", Position = new Vector2(76, 42) };
        name.AddThemeFontOverride("font", ui.Title);
        name.AddThemeFontSizeOverride("font_size", 104);
        name.AddThemeColorOverride("font_color", ui.Gold);
        cover.AddChild(name);
        waited = Stopwatch.StartNew();
    }

    private readonly IUiKit ui;
    private readonly TitleStage titles;
    private readonly IWorldViews views;
    private readonly SoundStage sounds;
    private readonly ModeBook modes = new();
    private readonly Control cover;
    private readonly Stopwatch waited;
    private readonly float[] looks = [0, 0.5f, 1];
    private readonly int framesPerLook = 3;
    private readonly double patience = 60;
    private Step step;
    private int frames;
    private int before;
    private float progress;
    private float clock;

    /// <summary>Everything is there.</summary>
    public event Action? Loaded;

    /// <summary>How much is done, from zero to one.</summary>
    public float Progress => progress;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        clock += (float)delta;
        cover.QueueRedraw();

        // Something that cannot be built must not keep the player out for good: whatever is missing still comes later.
        bool isLate = waited.Elapsed.TotalSeconds > patience;

        switch (step)
        {
            // One frame goes by first, so that there is something to see while the longest of the work is handed out.
            case Step.Cover when ++frames > 1:
                Order();
                step = Step.Paint;
                break;

            case Step.Paint:
                Advance(0.75f * (Workshop.Crew.Finished - before) / Math.Max(Workshop.Crew.Given - before, 1));
                bool isHeard = modes.All.Aggregate(true, (all, mode) => sounds.Fetch(mode.Track) & sounds.Fetch(mode.Ambience) & all);

                // The scenes are only built once everything they are made of is painted, or building them would wait for it here.
                if ((isHeard && Workshop.Crew.IsIdle) || isLate)
                {
                    step = Step.Build;
                }

                break;

            case Step.Build:
                TitleScene[] scenes = [.. modes.All.Select(mode => titles.Find(mode.Mode))];
                Advance(0.75f + (0.15f * scenes.Count(scene => scene.IsBuilt) / scenes.Length));

                if ((scenes.All(scene => scene.IsBuilt) && Workshop.Crew.IsIdle) || isLate)
                {
                    step = Step.Warm;
                    frames = 0;
                }

                break;

            case Step.Warm:
                Warm();
                break;
        }
    }

    private void Order()
    {
        before = Workshop.Crew.Finished;
        ui.Prepare();
        views.Prepare();

        foreach (ModeDefinition mode in modes.All)
        {
            sounds.Prepare(mode.Track);
            sounds.Prepare(mode.Ambience);
        }
    }

    private void Advance(float to)
        => progress = Math.Clamp(to, progress, 1);

    // The graphics card gets ready for a thing when it first draws it, so every scene is looked at from where its camera will pass.
    private void Warm()
    {
        int total = modes.All.Count * looks.Length * framesPerLook;
        Advance(0.9f + (0.1f * frames / total));

        if (frames < total)
        {
            int look = frames / framesPerLook;
            titles.Show(modes.All[look / looks.Length].Mode).Aim(looks[look % looks.Length]);
            frames++;
            return;
        }

        titles.Rest();

        // What building has left behind is cleared away now rather than in the middle of the title screen.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        step = Step.Done;
        Loaded?.Invoke();
    }

    private void Paint()
    {
        Vector2 size = cover.Size;
        cover.DrawRect(new Rect2(Vector2.Zero, size), ui.Ink with { A = 1 });
        Rect2 track = new(84, 168, 800, 4);
        cover.DrawRect(track, ui.Dim with { A = 0.25f });
        cover.DrawRect(track with { Size = new Vector2(track.Size.X * progress, track.Size.Y) }, ui.Gold);

        // A glint that runs along shows that the game is at work while the bar stands still.
        float glint = Mathf.PosMod(clock * 0.6f, 1) * (track.Size.X - 60);
        cover.DrawRect(new Rect2(track.Position + new Vector2(glint, 0), new Vector2(60, track.Size.Y)), ui.Paper with { A = 0.35f });
    }

    private enum Step
    {
        Cover,
        Paint,
        Build,
        Warm,
        Done
    }
}
