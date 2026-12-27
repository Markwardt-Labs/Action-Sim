namespace Markwardt.LingeringSky;

/// <summary>Journeys kept in memory only, so that a test neither reads nor changes those of whoever runs it.</summary>
internal sealed class FakeJourneys : IJourneyStore
{
    private readonly JourneyRecord[] journeys = [new(), new(), new()];

    /// <inheritdoc />
    public int Count => journeys.Length;

    /// <inheritdoc />
    public int Last { get; set; }

    /// <summary>How often a journey was written.</summary>
    public int Writes { get; private set; }

    /// <inheritdoc />
    public JourneyRecord Read(int slot)
        => journeys[slot];

    /// <inheritdoc />
    public void Write(int slot, JourneyRecord journey)
    {
        journeys[slot] = journey;
        Writes++;
    }
}
