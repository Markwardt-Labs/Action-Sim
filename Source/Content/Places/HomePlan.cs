namespace Markwardt.LingeringSky;

/// <summary>Puts everything that belongs to the homes of the town where it stands: on the land, on the boards or on a roof.</summary>
/// <param name="terrain">The land.</param>
internal sealed class HomePlan(Terrain terrain)
{
    private readonly FixtureKind[] lying = [FixtureKind.SteppingStones, FixtureKind.FlowerBed, FixtureKind.Hopscotch, FixtureKind.WhiteStones, FixtureKind.Kite];

    /// <summary>Puts down the belongings of every home.</summary>
    /// <param name="houses">The houses.</param>
    /// <returns>What stands there.</returns>
    public IEnumerable<Fixture> Furnish(IEnumerable<Building> houses)
        => houses.Where(house => house.Home is not null).SelectMany(house => house.Home!.Belongings, Put);

    /// <summary>Puts down one of them.</summary>
    /// <param name="house">The house it belongs to.</param>
    /// <param name="thing">The thing.</param>
    /// <returns>The thing in its place.</returns>
    public Fixture Put(Building house, Belonging thing)
    {
        Vector3 place = house.Set(thing.X, 0, thing.Z);
        float height = thing switch
        {
            { Kind: FixtureKind.DuckHouse } => 0.1f,
            { IsOnRoof: true } => house.Place.Y + house.RoofAt(thing.X, thing.Z) + 0.03f,
            { Up: { } up } => house.Place.Y + up,
            _ when house.IsOnStilts && terrain.Height(place.X, place.Z) < house.Place.Y - 0.3f => house.Place.Y - 0.02f,
            _ => Ground(house, thing)
        };
        Fixture put = new(thing.Kind, place with { Y = height }, house.Yaw + (house.Front < 0 ? MathF.PI : 0) + thing.Turn, thing.Size, thing.Variant);
        return lying.Contains(thing.Kind) ? put with { Place = thing.IsOnRoof ? put.Place : place with { Y = terrain.Height(place.X, place.Z) + 0.01f }, Lean = Slope(house, thing, put) } : put;
    }

    // What lies flat follows whatever it lies on.
    private Vector2 Slope(Building house, Belonging thing, Fixture put)
    {
        float reach = 0.6f;

        float High(float x, float z)
        {
            if (thing.IsOnRoof)
            {
                Vector3 off = new(x, 0, z);
                off = off.Rotated(Vector3.Up, thing.Turn);
                return house.RoofAt(thing.X + off.X, thing.Z + off.Z);
            }

            Vector3 place = put.At(x, 0, z);
            return terrain.Height(place.X, place.Z);
        }

        return new Vector2(-MathF.Atan2(High(0, reach) - High(0, -reach), reach * 2), MathF.Atan2(High(reach, 0) - High(-reach, 0), reach * 2));
    }

    // On a slope the lower side of a thing counts for more, since it is better sunk in a little than hung in the air.
    private float Ground(Building house, Belonging thing)
    {
        foreach (Wing wing in house.Wings.Where(wing => wing.Kind == WingKind.Porch))
        {
            if (MathF.Abs(thing.X - wing.Middle.X) < wing.Half.X && MathF.Abs(thing.Z - wing.Middle.Y) < wing.Half.Y)
            {
                return house.Place.Y;
            }
        }

        Fixture tried = new(thing.Kind, house.Set(thing.X, 0, thing.Z), house.Yaw + (house.Front < 0 ? MathF.PI : 0) + thing.Turn, thing.Size, thing.Variant);
        float reach = tried.Solids().Select(solid => solid.Extent).DefaultIfEmpty(0.2f).Max() * 0.7f;
        float middle = terrain.Height(tried.Place.X, tried.Place.Z);
        float least = new[] { new Vector3(reach, 0, 0), new(-reach, 0, 0), new(0, 0, reach), new(0, 0, -reach) }.Min(aside => terrain.Height(tried.Place.X + aside.X, tried.Place.Z + aside.Z));
        return Mathf.Lerp(middle, MathF.Min(middle, least), 0.6f);
    }
}
