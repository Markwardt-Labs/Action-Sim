namespace Markwardt.LingeringSky;

/// <summary>Shuts the eyes of a body for a moment every few seconds, and for as long as it is told to.</summary>
/// <param name="number">A number that tells one body from another, so that not all of them blink at once.</param>
internal sealed class Eyelids(int number = 0)
{
    private readonly float blinkSeconds = 0.13f;
    private float blinkIn = 2 + (0.37f * (number % 7));
    private int blinks = number;
    private bool areShut;

    /// <summary>Forgets what the eyes were painted like, for a body that was just dressed with its eyes open.</summary>
    public void Open()
        => areShut = false;

    /// <summary>Lets time pass and paints the face anew when the eyes open or shut.</summary>
    /// <param name="puppet">The body.</param>
    /// <param name="gear">The pictures of its face.</param>
    /// <param name="stayShut">Whether the eyes are to be kept shut.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(Puppet puppet, PuppetGear gear, bool stayShut, float delta)
    {
        blinkIn -= delta;

        if (blinkIn < -blinkSeconds)
        {
            blinkIn = 1.8f + (3.4f * Mathf.PosMod(++blinks * 0.618034f, 1));
        }

        bool shuts = blinkIn < 0 || stayShut;

        if (shuts != areShut && gear is { Face: { } open, Blink: { } shut })
        {
            areShut = shuts;
            puppet.Paint("paint", shuts ? shut : open);
        }
    }
}
