namespace Markwardt.LingeringSky;

/// <summary>The lantern that got loose: it lets nobody near it, and drifts on from roof to roof until there are no more roofs.</summary>
/// <param name="stage">What scenes are set with.</param>
/// <param name="lantern">The lantern.</param>
/// <param name="stops">Where it rests, the last being where it lets itself be caught.</param>
internal sealed class LanternChase(Stage stage, Prop lantern, IReadOnlyList<Vector3> stops)
{
    private readonly float shyness = 3.6f;
    private readonly float speed = 5.4f;
    private readonly float lift = 1.5f;
    private readonly int patience = SimTime.Ticks(100);
    private readonly int began = stage.Tick;
    private int stop;
    private float along = 1;
    private Vector3 from = lantern.State.Position;

    /// <summary>Which of its rests it is at or drifting to.</summary>
    public int Stop => stop;

    /// <summary>Whether it can be caught.</summary>
    public bool IsTired => stop == stops.Count - 1 && along >= 1;

    /// <summary>Advances it by one tick.</summary>
    public void Step()
    {
        // Whoever cannot get up there is not left without it: after a while it comes down by itself, as if it were sorry.
        if (stage.Tick - began > patience && !IsTired && along >= 1)
        {
            Drift(stops.Count - 1);
        }

        if (along < 1)
        {
            Vector3 to = stops[stop];
            along = MathF.Min(along + (speed * SimTime.Delta / MathF.Max(from.DistanceTo(to), 1)), 1);
            float ease = along * along * (3 - (2 * along));
            lantern.State.Position = from.Lerp(to, ease) + new Vector3(0, MathF.Sin(ease * MathF.PI) * lift, 0);
        }
        else if (stop < stops.Count - 1 && stage.Party.Any(player => player.State.Center.DistanceTo(lantern.State.Position) < shyness && MathF.Abs(player.State.Position.Y - lantern.State.Position.Y) < 2.2f))
        {
            Drift(stop + 1);
            stage.Sound(SoundKind.Rustle, lantern.State.Position);
        }

        lantern.State.Verb = IsTired ? Verb.Catch : Verb.None;
    }

    private void Drift(int next)
    {
        from = lantern.State.Position;
        stop = next;
        along = 0;
    }
}
