namespace Markwardt.ActionSim;

/// <summary>What is said in passing, as a line at the foot of the picture that nobody has to press a button for.</summary>
/// <param name="hud">What the panels share.</param>
/// <param name="sounds">Where the voices go.</param>
internal sealed partial class BarkPanel(HudContext hud, SoundStage sounds) : HudPanel(hud)
{
    private readonly StoryWords words = new();
    private readonly List<(Townsfolk Who, string Text, float Age)> said = [];
    private readonly float life = 3.4f;
    private readonly int most = 2;

    /// <summary>Gets who has just begun to say something, or null.</summary>
    public Townsfolk? Voice => said.Count > 0 && said[^1].Age < 1.6f ? said[^1].Who : null;

    /// <summary>Gets what is being said.</summary>
    public IEnumerable<string> Lines => said.Select(line => line.Text);

    /// <summary>Says something.</summary>
    /// <param name="who">Who says it.</param>
    /// <param name="bark">What.</param>
    /// <param name="place">Where they are.</param>
    public void Say(Townsfolk who, BarkId bark, Vector3 place)
    {
        string text = words.Bark(bark);

        if (text.Length == 0)
        {
            return;
        }

        said.RemoveAll(line => line.Who == who);
        said.Add((who, text, 0));

        if (said.Count > most)
        {
            said.RemoveAt(0);
        }

        FolkDefinition voice = Hud.Folk[who];
        sounds.Play(voice.Voice, place, -4, voice.Pitch);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        IUiKit ui = Hud.Ui;
        float bottom = Size.Y - 128;

        for (int index = said.Count - 1; index >= 0; index--)
        {
            (Townsfolk who, string text, float age) = said[index];
            float fade = Math.Clamp(age * 7, 0, 1) * Math.Clamp((life - age) * 2.5f, 0, 1);
            string name = Hud.Folk[who].Name;
            float first = ui.Bold.GetStringSize(name, HorizontalAlignment.Left, -1, 23).X;
            float wide = first + 18 + ui.Text.GetStringSize(text, HorizontalAlignment.Left, -1, 25).X;
            float left = (Size.X - wide) * 0.5f;
            ui.Slab(this, new Rect2(left - 26, bottom - 28, wide + 44, 40), ui.Ink with { A = 0.52f * fade });
            ui.Write(this, ui.Bold, new Vector2(left, bottom), name, 23, ui.Gold with { A = fade }, HorizontalAlignment.Left, -1, 5);
            ui.Write(this, ui.Text, new Vector2(left + first + 18, bottom), text, 25, ui.Paper with { A = fade }, HorizontalAlignment.Left, -1, 5);
            bottom -= 46;
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        bool isTalking = Hud.World.Self is { Action: PlayerAction.Talk, Param: not 0 };

        for (int index = said.Count - 1; index >= 0; index--)
        {
            (Townsfolk who, string text, float age) = said[index];
            said[index] = (who, text, isTalking ? MathF.Max(age, life - 0.4f) + delta : age + delta);

            if (said[index].Age > life)
            {
                said.RemoveAt(index);
            }
        }
    }
}
