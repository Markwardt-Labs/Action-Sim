namespace Markwardt.LingeringSky;

/// <summary>Turns the windmill, whose sails go round slowly without any wind until something is wrong with the town. The sails and the works inside each have one of their own, and since both are driven by nothing but the story and the clock they keep together.</summary>
internal sealed class MillDrive
{
    private readonly float pace = 0.3f;
    private readonly float longest = 0.1f;

    // After as many turns even the small wheel in the mill is where it began.
    private readonly float round = MathF.Tau * 11;
    private float speed;
    private float? last;

    /// <summary>How far the sails have turned, in radians.</summary>
    public float Angle { get; private set; }

    /// <summary>Turns the mill on.</summary>
    /// <param name="signs">What is off about the town.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    public void Turn(Signs signs, float tick)
    {
        float time = tick * SimTime.Delta;
        float wanted = signs.HasFlag(Signs.MillStopped) ? 0 : signs.HasFlag(Signs.MillFalters) ? Falter(time) : pace;

        if (last is not { } before || time < before)
        {
            speed = wanted;
            Angle = signs.HasFlag(Signs.MillStopped) ? 0.35f : time * pace % round;
        }
        else
        {
            float step = MathF.Min(time - before, longest);
            speed = Mathf.Lerp(speed, wanted, 1 - MathF.Exp(-step * 1.6f));
            Angle = (Angle + (speed * step)) % round;
        }

        last = time;
    }

    // It goes, hesitates, stands, slips back a little and goes on as if nothing had been.
    private float Falter(float time)
        => (time % 11) switch
        {
            < 4.4f => pace,
            < 7.6f => 0,
            < 8.3f => pace * -0.7f,
            < 9.4f => 0,
            _ => pace * 1.8f
        };
}
