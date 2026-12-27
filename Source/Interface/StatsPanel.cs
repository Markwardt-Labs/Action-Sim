namespace Markwardt.LingeringSky;

/// <summary>The measurements of the connection, for whoever asks for them.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class StatsPanel(HudContext hud) : HudPanel(hud)
{
    /// <summary>Whether the measurements are shown.</summary>
    public bool IsShown => Hud.Settings.IsStatsShown;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!IsShown)
        {
            return;
        }

        NetStats stats = Hud.Client.Stats;
        string[] lines =
        [
            $"ping {stats.Ping:0} ms",
            $"down {stats.DownRate:0.0} kB/s   up {stats.UpRate:0.0} kB/s",
            $"lost {stats.Loss * 100:0} %   corrections {Hud.Client.Prediction?.Corrections ?? 0}",
            $"shown {Hud.Client.Timeline.Delay:0.0} ticks behind   {Engine.GetFramesPerSecond():0} fps"
        ];

        for (int index = 0; index < lines.Length; index++)
        {
            Hud.Ui.Write(this, Hud.Ui.Text, new Vector2(Size.X - 444, 150 + (index * 22)), lines[index], 17, Hud.Ui.Paper, HorizontalAlignment.Right, 400, 4);
        }
    }
}
