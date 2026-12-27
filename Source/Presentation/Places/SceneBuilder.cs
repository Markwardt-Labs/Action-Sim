namespace Markwardt.LingeringSky;

/// <summary>Builds everything one sees of a place beside the game, in squares, and hands it over part by part.</summary>
/// <param name="plan">The place.</param>
/// <param name="kit">Knows how many meters each picture covers, and raises the plants.</param>
/// <param name="stands">The fixtures it has to build itself.</param>
internal sealed class SceneBuilder(ScenePlan plan, PlaceKit kit, IReadOnlyList<Fixture> stands)
{
    private readonly IReadOnlyList<Vector2> extents = kit.Extents;
    private readonly ConcurrentQueue<ScenePart> parts = new();
    private readonly Dictionary<Vector2I, List<Action<Site>>> squares = [];
    private readonly int square = 40;
    private readonly int fullest = 50000;
    private readonly int copse = 64;
    private readonly Landscaper? land = plan.Terrain is { } terrain ? new Landscaper(plan, terrain) : null;
    private readonly Gardener gardener = new(plan);
    private readonly Housewright housewright = new(plan);
    private readonly Joiner joiner = new(plan, place => plan.Terrain?.Height(place.X, place.Y) ?? float.NegativeInfinity);
    private readonly Waller waller = new(new Gardener(plan), plan.Stream);
    private readonly StreetBook street = new(plan);
    private readonly Horizon horizon = new(plan);
    private readonly Building? doorless = plan.Id == SceneId.Town && plan.Buildings.Count > 19 ? plan.Buildings[19] : null;
    private readonly ConcurrentBag<Vector3> chimneys = [];
    private int waiting;

    /// <summary>The maps the land is painted by, or null as long as they are not drawn or where there is no land.</summary>
    public LandMaps? Maps { get; private set; }

    /// <summary>What went wrong, or null when nothing did.</summary>
    public Exception? Failure { get; private set; }

    /// <summary>Whether everything was built and taken.</summary>
    public bool IsDone => Volatile.Read(ref waiting) == 0 && parts.IsEmpty;

    /// <summary>How many triangles it has built, those of a crowd counted once for each time it stands.</summary>
    public long Triangles { get; private set; }

    /// <summary>Starts to build.</summary>
    public void Start()
    {
        Interlocked.Increment(ref waiting);
        Begin(() =>
        {
            Divide();

            // The smoke has to wait until every chimney is built.
            int unfinished = squares.Count;

            foreach (List<Action<Site>> works in squares.Values)
            {
                Begin(() =>
                {
                    Build(works);

                    if (Interlocked.Decrement(ref unfinished) == 0)
                    {
                        Kindle();
                    }
                });
            }

            Begin(Plant);
            Begin(Forest);
            Begin(() => Deliver(new ScenePart(PaintKind.Mist, Card()) { Crowd = horizon.Mist(), HasShadow = false }));

            foreach ((string name, Action<Site> work) in horizon.Passing(joiner, housewright, gardener, street))
            {
                Begin(() =>
                {
                    Site site = Fresh();
                    work(site);
                    Finish(site, name);
                });
            }

            for (int index = 0; index < 20 && plan.Id == SceneId.Train; index++)
            {
                int number = index;
                Begin(() => Deliver(new ScenePart(PaintKind.Mist, Card()) { Crowd = horizon.Wisp(number), HasShadow = false, Group = $"passing{number}" }));
            }

            if (plan.Id == SceneId.Town)
            {
                Begin(() =>
                {
                    Site site = Fresh();
                    new Decorator(plan).Hang(site);
                    Finish(site, "fair");
                });
            }

            if (plan.Water is not null)
            {
                Begin(Flood);
            }

            if (land is not null && plan.Terrain is { } terrain)
            {
                Begin(() =>
                {
                    land.Survey();
                    Begin(Sow);
                    Begin(Strew);
                    Begin(Comb);
                    Begin(() => Maps = new LandMaps(land.Columns, land.Rows, land.Cover(), land.Growth(), (int)land.Size.X, (int)land.Size.Y, land.Shapes()));
                });

                for (int row = 0; row < terrain.Rows - 1; row += square)
                {
                    for (int column = 0; column < terrain.Columns - 1; column += square)
                    {
                        Vector2I corner = new(column, row);
                        Begin(() =>
                        {
                            if (land.Build(corner, square) is { } faces)
                            {
                                Deliver(new ScenePart(PaintKind.Ground, faces) { HasShadow = false });
                            }
                        });
                    }
                }
            }
        });
        Interlocked.Decrement(ref waiting);
    }

    /// <summary>Takes a part that is done.</summary>
    /// <returns>The part, or null when none is waiting.</returns>
    public ScenePart? Take()
        => parts.TryDequeue(out ScenePart? part) ? part : null;

    private void Begin(Action work)
    {
        Interlocked.Increment(ref waiting);
        Task.Factory.StartNew(() =>
        {
            try
            {
                work();
            }
            catch (Exception exception)
            {
                Failure ??= exception;
            }
            finally
            {
                Interlocked.Decrement(ref waiting);
            }
        }, CancellationToken.None, TaskCreationOptions.None, Workshop.Scheduler);
    }

    private void Deliver(ScenePart part)
    {
        if (part.Faces.Triangles == 0 || part.Crowd is { Count: 0 })
        {
            return;
        }

        lock (parts)
        {
            Triangles += part.Faces.Triangles * (long)(part.Crowd?.Count ?? 1);
        }

        part.Faces.Seal();
        parts.Enqueue(part);
    }

    private Vector2I KeyOf(Vector3 place)
        => new((int)MathF.Floor(place.X / square), (int)MathF.Floor(place.Z / square));

    private void Put(Vector3 place, Action<Site> work)
    {
        Vector2I key = KeyOf(place);

        if (!squares.TryGetValue(key, out List<Action<Site>>? works))
        {
            works = [];
            squares.Add(key, works);
        }

        works.Add(work);
    }

    private void Divide()
    {
        foreach (PlantPlan plant in plan.Forest?.Plants.Where(plant => plant.Kind > PlantKind.Fern) ?? [])
        {
            Put(plant.Place, site => gardener.Obstacle(site, plant));
        }

        foreach (Building house in plan.Buildings.Concat(horizon.Buildings))
        {
            if (house == doorless)
            {
                Site door = Fresh();
                Put(house.Place, site => Smoke(housewright.Build(site, house, Height, door)));
                Put(house.Place, _ => Finish(door, "door"));
                continue;
            }

            Put(house.Place, site =>
            {
                Vector3? mouth = housewright.Build(site, house, Height);
                Smoke(house.IsDistant ? null : mouth);
            });
        }

        for (int index = 0; index < plan.Decks.Count; index++)
        {
            int number = index;
            Put(plan.Decks[number].At(0.5f), site => joiner.Build(site, plan.Decks[number], number));
        }

        foreach (Deck deck in horizon.Decks)
        {
            Put(deck.At(0.5f), site => joiner.Build(site, deck, 1000 + (int)deck.From.X));
        }

        foreach (Fixture fixture in stands.Concat(horizon.Fixtures).Where(fixture => fixture.Kind is not (FixtureKind.Reeds or FixtureKind.Globe)))
        {
            Put(fixture.Place, site =>
            {
                // What stands in a room is not seen from far away, and throws no shadow there.
                Site own = fixture.IsIndoors ? new Site(site.Fine, site.Fine, site.Soil) : site;
                street.Build(own.In(street.Stand(fixture)), fixture);
            });
        }

        foreach (Run run in plan.Runs)
        {
            for (int index = 0; index + 1 < run.Points.Count; index++)
            {
                int corner = index;
                Put(run.Points[corner], site => waller.Build(site, run, corner));
            }
        }

        if (plan.Rails.Count > 4)
        {
            IReadOnlyList<Vector2> track = [.. plan.Rails.Take(4)];
            Put(new Vector3(track[1].X, 0, track[1].Y), site => joiner.Track(site, track, plan.Decks.First(deck => deck.Kind == DeckKind.Trestle).From.Y));
        }
    }

    private float Height(Vector2 place)
        => plan.Terrain?.Height(place.X, place.Y) ?? float.NegativeInfinity;

    private void Smoke(Vector3? mouth)
    {
        if (mouth is { } place)
        {
            chimneys.Add(place);
        }
    }

    private void Build(List<Action<Site>> works)
    {
        Site site = Fresh();

        foreach (Action<Site> work in works)
        {
            work(site);

            if (site.Main.Solid.Corners > fullest || site.Main.Leaf.Corners > fullest || site.Fine.Solid.Corners > fullest)
            {
                Finish(site);
                site = Fresh();
            }
        }

        Finish(site);
    }

    private Site Fresh()
        => new(new Carver(Transform3D.Identity, extents), new Carver(Transform3D.Identity, extents), new Facets());

    private void Finish(Site site, string? group = null)
    {
        Deliver(new ScenePart(PaintKind.Scenery, site.Main.Solid) { Group = group });
        Deliver(new ScenePart(PaintKind.Foliage, site.Main.Leaf) { Group = group });
        Deliver(new ScenePart(PaintKind.Soil, site.Soil) { Group = group });
        Deliver(new ScenePart(PaintKind.Scenery, site.Fine.Solid) { Reach = 70, HasShadow = false, Group = group });
        Deliver(new ScenePart(PaintKind.Foliage, site.Fine.Leaf) { Reach = 70, HasShadow = false, Group = group });
    }

    private Facets Card()
    {
        Facets faces = new();
        int first = faces.Add(new Vector3(-1, 1, 0), Vector3.Back, Colors.White, 0, new Vector2(0, 0), Vector2.Zero);
        faces.Add(new Vector3(1, 1, 0), Vector3.Back, Colors.White, 0, new Vector2(1, 0), Vector2.Zero);
        faces.Add(new Vector3(1, -1, 0), Vector3.Back, Colors.White, 0, new Vector2(1, 1), Vector2.Zero);
        faces.Add(new Vector3(-1, -1, 0), Vector3.Back, Colors.White, 0, new Vector2(0, 1), Vector2.Zero);
        faces.Quad(first, first + 1, first + 2, first + 3);
        return faces;
    }

    // Smoke rises from two chimneys out of three.
    private void Kindle()
    {
        Crowd crowd = new();

        foreach (Vector3 mouth in chimneys.Where(mouth => (int)MathF.Abs(mouth.X * 13) % 3 != 0))
        {
            for (int puff = 0; puff < 6; puff++)
            {
                float size = 0.34f + (puff % 3 * 0.09f);
                crowd.Add(new Transform3D(Basis.FromScale(new Vector3(size, size, 1)), mouth), Colors.White, new Vector4((puff / 6f) + (mouth.X * 0.13f), 0.7f, 0.082f, 0.52f));
            }
        }

        Deliver(new ScenePart(PaintKind.Smoke, Card()) { Crowd = crowd, HasShadow = false });
    }

    // Trees and shrubs, those that stand alone as well as those of the woods.
    private void Forest()
    {
        Grove grove = new(kit.Nursery, copse);

        foreach (TreePlan tree in plan.Trees.Concat(horizon.Trees))
        {
            PlantKind kind = gardener.KindOf(tree);
            grove.Plant(kind, Likeness(tree.Place), gardener.Stand(tree), gardener.TintOf(kind, tree.Tint, tree.Seed));
        }

        foreach (PlantPlan plant in plan.Forest?.Plants.Where(plant => plant.Kind <= PlantKind.Fern) ?? [])
        {
            // Neighbors have turned the same color, more or less.
            int tint = (int)(((MathF.Sin(plant.Place.X * 0.07f) + MathF.Sin(plant.Place.Z * 0.09f) + 2) * 1.24f) + (plant.Seed % 3 * 0.5f));
            float high = 0.92f + (plant.Seed % 17 * 0.012f);
            Basis turn = new Basis(Vector3.Up, plant.Seed * 0.61f) * Basis.FromScale(new Vector3(plant.Size, plant.Size * high, plant.Size));
            grove.Plant(plant.Kind, Likeness(plant.Place), new Transform3D(turn, plant.Place), gardener.TintOf(plant.Kind, tint, plant.Seed), MathF.Max(plant.Depth, 0));
        }

        foreach (ScenePart part in grove.Parts())
        {
            Deliver(part);
        }
    }

    // All of a kind that stand in a square look alike but for their turn, size and color, so that it takes no more than a few crowds of them.
    private int Likeness(Vector3 place)
    {
        (int across, int along) = ((int)MathF.Floor(place.X / copse), (int)MathF.Floor(place.Z / copse));
        return Math.Abs((across * 7) + (along * 3));
    }

    // Reeds are the same three shapes over and over.
    private void Plant()
    {
        foreach (IGrouping<(Vector2I Copse, int Variant), Fixture> stand in stands.Where(fixture => fixture.Kind == FixtureKind.Reeds).GroupBy(fixture => ((Vector2I)(new Vector2(fixture.Place.X, fixture.Place.Z) / copse).Floor(), fixture.Variant % 3)))
        {
            Carver carver = new(Transform3D.Identity, extents);
            gardener.Reeds(carver, stand.Key.Variant);
            Crowd crowd = new();

            foreach (Fixture reeds in stand)
            {
                Random random = new((int)(reeds.Place.X * 31) + (int)(reeds.Place.Z * 17));
                float tall = 0.86f + (random.NextSingle() * 0.3f);
                crowd.Add(new Transform3D(new Basis(Vector3.Up, reeds.Yaw).Scaled(new Vector3(reeds.Size, tall, reeds.Size)), reeds.Place), gardener.ReedTint(random));
            }

            Deliver(new ScenePart(PaintKind.Foliage, carver.Leaf) { Crowd = crowd });
        }
    }

    // Grass and flowers, which are only shown near the eye.
    private void Sow()
    {
        if (land is null || plan.Terrain is not { } terrain || plan.Id != SceneId.Town)
        {
            return;
        }

        Sower sower = new(plan, terrain, land, extents);
        sower.Prepare();

        for (int row = 0; row < terrain.Rows - 1; row += sower.Square)
        {
            for (int column = 0; column < terrain.Columns - 1; column += sower.Square)
            {
                Vector2 corner = terrain.Corner + new Vector2(column, row);
                Begin(() =>
                {
                    foreach (ScenePart part in sower.Sow(corner))
                    {
                        Deliver(part);
                    }
                });
            }
        }
    }

    private void Comb()
    {
        if (land is null || plan.Terrain is not { } terrain || plan.Water is null)
        {
            return;
        }

        Beachcomber comber = new(plan, terrain, land, extents);

        for (int row = 0; row < terrain.Rows - 1; row += square)
        {
            for (int column = 0; column < terrain.Columns - 1; column += square)
            {
                Vector2 corner = terrain.Corner + new Vector2(column, row);
                Begin(() =>
                {
                    foreach (ScenePart part in comber.Strew(corner, square))
                    {
                        Deliver(part);
                    }
                });
            }
        }
    }

    // On the bed of the mere lie stones, and weed stands in it as if there still were water to hold it up.
    private void Strew()
    {
        if (plan.Terrain is not { } terrain || plan.Id != SceneId.DryMere)
        {
            return;
        }

        Random random = new(211);
        Weave weave = new(17);
        Carver weed = new(Transform3D.Identity, extents);
        Carver stone = new(Transform3D.Identity, extents);

        for (int card = 0; card < 3; card++)
        {
            float yaw = card * MathF.PI / 3;
            weed.Card(Spray.Waterweed, Colors.White, new Vector3(0, 0.96f, 0), new Vector3(MathF.Cos(yaw), 0, MathF.Sin(yaw)) * 0.62f, new Vector3(0, 1, 0), Vector3.Up, 0.08f, 0, 0.34f, 0.6f);
        }

        stone.Lump(new Brush(Coating.Rock, Colors.White, 0, 0.04f), new Vector3(0, 0.1f, 0), new Vector3(0.62f, 0.4f, 0.5f), 0.24f, 5, 9);
        Crowd weeds = new();
        Crowd stones = new();

        for (int index = 0; index < 5200; index++)
        {
            Vector2 place = plan.Bounds.Position + (plan.Bounds.Size * new Vector2(random.NextSingle(), random.NextSingle()));
            float patch = weave.Deep(place.X * 0.07f, place.Y * 0.07f, 64, 64);

            if (plan.Buildings.Any(building => building.IsInside(place)))
            {
                continue;
            }

            Vector3 foot = new(place.X, terrain.Height(place.X, place.Y) - 0.03f, place.Y);
            Basis turn = new(Vector3.Up, random.NextSingle() * MathF.Tau);
            float size = MathF.Pow(random.NextSingle(), 3);

            bool isWet = terrain.SurfaceAt(place.X, place.Y) == Surface.Wet;

            if ((isWet || index % 3 == 0) && patch < -0.1f - (random.NextSingle() * 0.5f))
            {
                stones.Add(new Transform3D(turn.Scaled(Vector3.One * (0.14f + (size * 0.8f))), foot), new Color(0.56f, 0.54f, 0.5f).Lerp(new Color(0.42f, 0.5f, 0.42f), random.NextSingle()));
            }
            else if (!isWet && patch > 0.12f + (random.NextSingle() * 0.4f))
            {
                float tall = 0.45f + (random.NextSingle() * 0.8f);
                weeds.Add(new Transform3D(turn.Scaled(new Vector3(tall, tall * (0.8f + (random.NextSingle() * 0.7f)), tall)), foot), new Color(0.36f, 0.5f, 0.36f).Lerp(new Color(0.6f, 0.44f, 0.36f), random.NextSingle() * random.NextSingle()));
            }
        }

        Deliver(new ScenePart(PaintKind.Foliage, weed.Leaf) { Crowd = weeds });
        Deliver(new ScenePart(PaintKind.Scenery, stone.Solid) { Crowd = stones });
    }

    // The mere reaches far past the edge of the world, where the mist has long hidden it. Near the shore its faces are small enough to be folded.
    private void Flood()
    {
        float level = plan.Water ?? 0;
        Rect2 bounds = plan.Bounds.Grow(40);
        Facets faces = new();
        int step = 8;
        (int columns, int rows) = ((int)(bounds.Size.X / step) + 1, (int)(bounds.Size.Y / step) + 1);

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector2 corner = bounds.Position + (new Vector2(column, row) * step);

                if (plan.Terrain is { } terrain && IsDry(terrain, corner, step, level))
                {
                    continue;
                }

                Sheet(corner, corner + new Vector2(step, step));
            }
        }

        Vector2 most = bounds.Position + (new Vector2(columns, rows) * step);

        for (int column = -1; column <= columns; column++)
        {
            float left = column < 0 ? bounds.Position.X - 900 : bounds.Position.X + (column * step);
            float right = column < 0 ? bounds.Position.X : column == columns ? left + 900 : left + step;
            Sheet(new Vector2(left, bounds.Position.Y - 900), new Vector2(right, bounds.Position.Y));
            Sheet(new Vector2(left, most.Y), new Vector2(right, most.Y + 900));
        }

        Sheet(new Vector2(bounds.Position.X - 900, bounds.Position.Y), new Vector2(bounds.Position.X, most.Y));
        Sheet(new Vector2(most.X, bounds.Position.Y), new Vector2(most.X + 900, most.Y));
        Deliver(new ScenePart(PaintKind.Mere, faces) { HasShadow = false });

        if (plan.Stream.Count > 1 && plan.Terrain is { } bed)
        {
            Deliver(new ScenePart(PaintKind.Stream, Thread(bed, level)) { HasShadow = false });
        }

        void Sheet(Vector2 least, Vector2 far)
        {
            int first = faces.Add(new Vector3(least.X, level, least.Y), Vector3.Up, Colors.White, 0, Vector2.Zero, Vector2.Zero);
            faces.Add(new Vector3(far.X, level, least.Y), Vector3.Up, Colors.White, 0, Vector2.Right, Vector2.Zero);
            faces.Add(new Vector3(far.X, level, far.Y), Vector3.Up, Colors.White, 0, Vector2.One, Vector2.Zero);
            faces.Add(new Vector3(least.X, level, far.Y), Vector3.Up, Colors.White, 0, Vector2.Down, Vector2.Zero);
            faces.Quad(first, first + 1, first + 2, first + 3);
        }
    }

    private bool IsDry(Terrain terrain, Vector2 corner, int step, float level)
    {
        for (int row = 0; row <= step; row += 2)
        {
            for (int column = 0; column <= step; column += 2)
            {
                if (terrain.Height(corner.X + column, corner.Y + row) < level + 0.1f)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // The stream lies in its bed as a ribbon that only ever runs down, and ends where it goes underground or reaches the mere.
    private Facets Thread(Terrain terrain, float level)
    {
        Facets faces = new();
        Outline course = new(plan.Stream, false);
        float least = float.PositiveInfinity;
        int before = -1;

        for (float along = 0; along <= course.Length; along += 1)
        {
            (Vector2 place, Vector2 way) = course.At(along);
            Vector2 side = new(-way.Y, way.X);
            least = MathF.Min(least, terrain.Height(place.X, place.Y) + 0.36f);
            float height = MathF.Max(least, level + 0.015f);
            int first = faces.Corners;

            if (terrain.Height(place.X, place.Y) > least + 0.3f)
            {
                break;
            }

            for (int lane = -1; lane <= 1; lane++)
            {
                Vector2 at = place + (side * lane * 2.3f);
                faces.Add(new Vector3(at.X, height, at.Y), Vector3.Up, Colors.White, 0, new Vector2((lane + 1) * 0.5f, along), Vector2.Zero);
            }

            if (before >= 0)
            {
                faces.Quad(before, before + 1, first + 1, first);
                faces.Quad(before + 1, before + 2, first + 2, first + 1);
            }

            before = first;

            if (least < level - 0.1f)
            {
                break;
            }
        }

        return faces;
    }
}
