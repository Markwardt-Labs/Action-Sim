namespace Markwardt.LingeringSky;

/// <summary>Puts everything that belongs into a room where it stands.</summary>
internal sealed class RoomPlan
{
    /// <summary>Furnishes rooms.</summary>
    /// <param name="houses">The houses they are in.</param>
    /// <returns>What stands there.</returns>
    public IEnumerable<Fixture> Furnish(IEnumerable<Building> houses)
        => houses.SelectMany(house => house.Interior?.Things ?? [], Put);

    /// <summary>Puts down one of the things in a room.</summary>
    /// <param name="house">The house.</param>
    /// <param name="thing">The thing.</param>
    /// <returns>The thing in its place.</returns>
    public Fixture Put(Building house, Furnishing thing)
        => new(thing.Kind, house.Within(thing.Side, thing.X, thing.IsHung ? house.Ceiling : thing.Up, thing.Off), house.Inward(thing.Side) + thing.Turn, thing.Size, thing.Variant) { IsIndoors = true };
}
