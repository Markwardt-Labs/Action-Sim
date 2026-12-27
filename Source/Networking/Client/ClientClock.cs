namespace Markwardt.LingeringSky;

/// <summary>Keeps a client's ticks a little ahead of the host's, so that every input arrives just before the host needs it.</summary>
internal sealed class ClientClock
{
    private readonly double farOff = 20;
    private double position;
    private double lead;
    private double wobble;
    private double rate = 1;
    private int strays;
    private bool isMeasured;

    /// <summary>The newest tick that is due.</summary>
    public int Tick => (int)position;

    /// <summary>How far the clock is into the next tick, from zero to one.</summary>
    public float Fraction => (float)(position - Math.Floor(position));

    /// <summary>How many ticks early inputs should arrive. An unsteady connection asks for more.</summary>
    public double WantedLead => Math.Clamp(2.5 + (wobble * 2.5), 3, 12);

    /// <summary>How many of the newest ticks the host still waits for.</summary>
    public int Stock => Math.Clamp((int)Math.Floor(lead) - 1, 1, NetConfig.MaxInputs);

    /// <summary>Sets the clock.</summary>
    /// <param name="tick">The tick it is now.</param>
    public void Reset(int tick)
    {
        position = tick;
        isMeasured = false;
        wobble = 0;
        rate = 1;
        strays = 0;
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="delta">The seconds that passed.</param>
    public void Advance(double delta)
        => position += delta * SimTime.TicksPerSecond * rate;

    /// <summary>Speeds the clock up or slows it down by what the host reports.</summary>
    /// <param name="reported">How many ticks early the newest input arrived at the host.</param>
    public void Steer(int reported)
    {
        if (!isMeasured)
        {
            isMeasured = true;
            lead = reported;
        }

        wobble += (Math.Abs(reported - lead) - wobble) * 0.05;
        lead += (reported - lead) * 0.15;

        // Too great a lead makes everything the player does count late, so it is given up faster than a small one is made up.
        rate = 1 - Math.Clamp((lead - WantedLead) * 0.02, -0.12, 0.25);
    }

    /// <summary>Sets the clock anew when it is far from where the host's time says it should be, as after the game was suspended.</summary>
    /// <param name="due">The tick the host is at now, as well as it can be told.</param>
    /// <returns>Whether the clock was set anew.</returns>
    public bool Anchor(double due)
    {
        strays = Math.Abs(position - due - WantedLead) > farOff ? strays + 1 : 0;

        // One snapshot may have waited to be read, so only several in a row are believed.
        if (strays < 3)
        {
            return false;
        }

        // What the reports said meanwhile was the clock being wrong, not the connection being unsteady.
        wobble = 0;
        position = due + WantedLead;
        lead = WantedLead;
        rate = 1;
        strays = 0;
        isMeasured = false;
        return true;
    }
}
