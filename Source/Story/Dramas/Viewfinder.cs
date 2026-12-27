namespace Markwardt.LingeringSky;

/// <summary>Works out where the camera is for a take, from where the heads of those are whom it shows.</summary>
internal sealed class Viewfinder
{
    private readonly float ratio = 16f / 9;
    private readonly float below = 0.09f;
    private readonly float around = 1.3f;
    private readonly float widest = 58;

    /// <summary>Frames a take.</summary>
    /// <param name="drama">The drama it belongs to.</param>
    /// <param name="take">The take.</param>
    /// <param name="head">Finds the middle of somebody's head.</param>
    /// <param name="seconds">The seconds since it cut in.</param>
    /// <returns>Where the camera is, what it looks at and how wide it sees.</returns>
    public ShotKey Frame(Drama drama, Take take, Func<Actor, Vector3> head, float seconds)
    {
        int tick = SimTime.Ticks(seconds);

        if (take.Framing == Framing.Wide)
        {
            float gone = Math.Clamp(seconds / take.Span, 0, 1);
            gone = gone * gone * (3 - (2 * gone));
            return new ShotKey(tick, drama.Place(take.From.Eye.Lerp(take.To.Eye, gone)), drama.Place(take.From.Look.Lerp(take.To.Look, gone)), take.Angle);
        }

        // It never quite stops, so that no picture stands still, but it slows down all the while.
        float share = seconds / (seconds + take.Span);
        Vector3 subject = head(take.Subject);
        Vector3 other = head(take.Other);

        if (take.Framing == Framing.Over)
        {
            Vector3 way = Heading.Toward(other, subject, Vector3.Forward);
            Vector3 right = way.Cross(Vector3.Up);
            float side = take.Around < 0 ? -1 : 1;
            Vector3 behind = other - (way * take.Distance * (1 - (take.Push * share))) + (right * side * (0.4f + (0.1f * share))) + (Vector3.Up * (0.1f + take.Rise));
            float gap = Heading.FlatDistance(behind, subject);
            return new ShotKey(tick, behind, subject - (right * side * gap * 0.13f) - (Vector3.Up * gap * below * 0.7f), take.Angle);
        }

        Vector3 middle = take.Framing == Framing.Pair ? subject.Lerp(other, 0.5f) : subject;
        float distance = take.Distance * (1 - (take.Push * share));
        Vector3 off = Heading.Forward(drama.Facing(take.Around + (take.Swing * share)));
        Vector3 eye = middle + (off * distance) + (Vector3.Up * take.Rise);
        Vector3 across = (-off).Cross(Vector3.Up);
        float angle = take.Framing == Framing.Pair ? MathF.Max(take.Angle, AngleFor(MathF.Abs((other - subject).Dot(across)), distance)) : take.Angle;
        float width = 2 * distance * MathF.Tan(Mathf.DegToRad(angle) * 0.5f) * ratio;
        return new ShotKey(tick, eye, middle - (across * take.Aside * width) - (Vector3.Up * distance * below), angle);
    }

    // How wide it has to see for two who stand apart to be both in the picture, with some room around them.
    private float AngleFor(float apart, float distance)
        => MathF.Min(Mathf.RadToDeg(MathF.Atan((apart + around) * 0.5f / (distance * ratio))) * 2, widest);
}
