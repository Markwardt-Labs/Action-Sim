namespace Markwardt.LingeringSky;

/// <summary>Hangs up the lanterns of the fair, from lamp to lamp along the lane and across the Crook.</summary>
/// <param name="plan">The town.</param>
internal sealed class Decorator(ScenePlan plan)
{
    private readonly Color[] papers = [new(0.94f, 0.56f, 0.32f), new(0.95f, 0.78f, 0.44f), new(0.86f, 0.42f, 0.38f), new(0.72f, 0.76f, 0.56f), new(0.93f, 0.66f, 0.56f)];
    private readonly (int From, int To)[] roofs = [(8, 5), (7, 5), (9, 8), (7, 9)];

    /// <summary>The ropes that lanterns hang on, each from one end to the other.</summary>
    /// <returns>The ropes.</returns>
    public IEnumerable<(Vector3 From, Vector3 To, float Sag)> Ropes()
    {
        Fixture[] lamps = [.. plan.Fixtures.Where(fixture => fixture is { Kind: FixtureKind.Lamp, Variant: > 0 }).OrderBy(lamp => lamp.Variant)];

        for (int index = 0; index + 1 < lamps.Length; index++)
        {
            if (lamps[index].Place.DistanceTo(lamps[index + 1].Place) < 17)
            {
                yield return (lamps[index].Place + new Vector3(0, 3.28f, 0), lamps[index + 1].Place + new Vector3(0, 3.28f, 0), 0.42f);
            }
        }

        foreach ((int from, int to) in roofs)
        {
            yield return (Eave(plan.Buildings[from], plan.Buildings[to].Place), Eave(plan.Buildings[to], plan.Buildings[from].Place), 1.1f);
        }
    }

    /// <summary>Hangs up all of them.</summary>
    /// <param name="site">Where they are built, in the frame of the scene.</param>
    public void Hang(Site site)
    {
        StreetBook book = new(plan);
        int number = 0;

        foreach ((Vector3 from, Vector3 to, float sag) in Ropes())
        {
            float length = from.DistanceTo(to);

            Vector3 At(float share)
                => from.Lerp(to, share) - new Vector3(0, sag * 4 * share * (1 - share), 0);

            site.Main.Rod(new Brush(Coating.Plain, new Color(0.5f, 0.42f, 0.34f)), [.. Enumerable.Range(0, 11).Select(index => At(index / 10f))], _ => 0.012f, 4, false);
            int count = Math.Max((int)(length / 1.75f), 2);

            for (int index = 0; index < count; index++)
            {
                number++;
                float size = 0.17f + (number * 7 % 5 * 0.022f);
                book.Lantern(site.Main.In(At((index + 0.5f) / count), number * 1.3f), papers[number * 3 % papers.Length], size, number);
            }
        }
    }

    private Vector3 Eave(Building house, Vector3 toward)
    {
        Vector3 way = Heading.Flat(toward - house.Place).Normalized();
        Vector3 local = new((way.X * MathF.Cos(house.Yaw)) - (way.Z * MathF.Sin(house.Yaw)), 0, (way.X * MathF.Sin(house.Yaw)) + (way.Z * MathF.Cos(house.Yaw)));
        float reach = MathF.Min((house.Half.X + 0.1f) / MathF.Max(MathF.Abs(local.X), 0.01f), (house.Half.Y + 0.1f) / MathF.Max(MathF.Abs(local.Z), 0.01f));
        return house.Place + (way * reach) + new Vector3(0, house.Eaves - 0.35f, 0);
    }
}
