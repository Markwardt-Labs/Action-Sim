namespace Markwardt.ActionSim;

/// <summary>What the party is asked to do, and how much of it is done.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the sounds go.</param>
internal sealed partial class ObjectivePanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly StoryWords words = new();
    private ObjectiveId shown;
    private int start;
    private string text = "";
    private int count;
    private int goal;
    private float enter;
    private float pulse;
    private float done;

    /// <summary>Gets the task that is shown.</summary>
    public string Task => text;

    /// <summary>Marks the task that is shown as done.</summary>
    public void Finish()
    {
        done = 1.8f;
        sounds.Play(SoundKind.TaskDone, -6);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (enter < 0.01f || text.Length == 0)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float ease = 1 - ((1 - enter) * (1 - enter));
        bool isDone = done > 0;
        string tally = goal > 0 && !isDone ? $"{Math.Min(count, goal)} / {goal}" : "";
        float wide = ui.Bold.GetStringSize(text, HorizontalAlignment.Left, -1, 25).X + 92 + (tally.Length > 0 ? 74 : 0);
        Rect2 box = new(34 - ((1 - ease) * 80), 34, wide, 46);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 5), box.Size), ui.Ink with { A = 0.35f * ease });
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.82f * ease).Lerp(new Color(0.5f, 0.36f, 0.16f, 0.9f * ease), pulse * 0.6f));
        ui.Edge(this, box, ui.Gold with { A = (0.45f + (0.55f * pulse)) * ease }, 2);
        Vector2 mark = box.Position + new Vector2(34, 23);

        if (isDone)
        {
            DrawPolyline([mark + new Vector2(-10, 0), mark + new Vector2(-3, 8), mark + new Vector2(12, -9)], ui.Gold with { A = ease }, 4, true);
        }
        else
        {
            DrawColoredPolygon([mark + new Vector2(-8, 0), mark + new Vector2(0, -8), mark + new Vector2(8, 0), mark + new Vector2(0, 8)], ui.Gold with { A = ease });
        }

        ui.Write(this, ui.Bold, box.Position + new Vector2(58, 32), text, 25, (isDone ? ui.Gold : ui.Paper) with { A = ease }, HorizontalAlignment.Left, -1, 4);

        if (tally.Length > 0)
        {
            ui.Write(this, ui.Bold, box.Position + new Vector2(0, 32), tally, 25, ui.Gold with { A = ease }, HorizontalAlignment.Right, wide - 18, 4);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        StoryState? story = Hud.World.Story;
        ObjectiveId now = story?.Objective ?? ObjectiveId.None;
        done = MathF.Max(0, done - delta);
        pulse = MathF.Max(0, pulse - (delta * 1.4f));

        if (now != ObjectiveId.None && (now != shown || story!.ObjectiveStart != start))
        {
            shown = now;
            start = story!.ObjectiveStart;
            text = words.Objective(now);
            count = story.Count;
            enter = 0;
            done = 0;
            pulse = 1;
            sounds.Play(SoundKind.TaskNew, -9);
        }

        if (now != ObjectiveId.None)
        {
            pulse = story!.Count > count ? 1 : pulse;
            count = story.Count;
            goal = story.Goal;
        }

        bool isQuiet = story is null || story.Shot != ShotId.None;
        enter = Math.Clamp(enter + (delta * ((now != ObjectiveId.None || done > 0) && !isQuiet ? 5 : -5)), 0, 1);

        if (now == ObjectiveId.None && enter <= 0)
        {
            shown = ObjectiveId.None;
        }
    }
}
