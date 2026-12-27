namespace Markwardt.LingeringSky;

/// <summary>Knows how the talks of the whole party are played. Whatever is not in it is seen from beside the player's own hero.</summary>
/// <param name="places">The places they are played in, which are only drawn once somebody asks for a drama.</param>
internal sealed class DramaBook(PlaceBook places)
{
    private readonly Lazy<Dictionary<TalkId, Drama>> dramas = new(() => new DramaScript[] { new FirstDayDramas(places), new SecondDayDramas(places), new BreachDramas(places), new HollowDramas(places), new LeavingDramas(places) }.SelectMany(script => script.All).ToDictionary(drama => drama.Talk));

    /// <summary>Every drama.</summary>
    public IReadOnlyDictionary<TalkId, Drama> All => dramas.Value;

    /// <summary>Finds how a talk is played.</summary>
    /// <param name="talk">The talk.</param>
    /// <returns>The drama, or null when it is only told.</returns>
    public Drama? Find(TalkId talk)
        => dramas.Value.GetValueOrDefault(talk);
}
