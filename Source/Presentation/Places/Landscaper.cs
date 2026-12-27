namespace Markwardt.LingeringSky;

/// <summary>Builds the land of a place from the very heights one walks on, and the maps that say what it is covered with.</summary>
internal sealed class Landscaper
{
    private readonly ScenePlan plan;
    private readonly Terrain terrain;
    private readonly PlaceColors colors = new();
    private readonly Weave weave = new(11);
    private readonly float cell = 0.5f;
    private readonly float deepest = -2.6f;
    private readonly float twist = 0.1f;
    private readonly GroundMap cobbled;
    private readonly GroundMap trodden;
    private readonly GroundMap wet;
    private readonly GroundMap shaded;
    private readonly GroundMap littered;
    private readonly GroundMap dry;
    private readonly GroundMap muddy;

    /// <summary>Takes on the land of a place.</summary>
    /// <param name="plan">The place.</param>
    /// <param name="terrain">Its land.</param>
    public Landscaper(ScenePlan plan, Terrain terrain)
    {
        this.plan = plan;
        this.terrain = terrain;
        Size = new Vector2(terrain.Columns - 1, terrain.Rows - 1) * terrain.Cell;
        Columns = (int)(Size.X / cell);
        Rows = (int)(Size.Y / cell);
        GroundMap[] maps = [.. Enumerable.Range(0, 7).Select(_ => new GroundMap(terrain.Corner, cell, Columns, Rows))];
        (cobbled, trodden, wet, shaded, littered, dry, muddy) = (maps[0], maps[1], maps[2], maps[3], maps[4], maps[5], maps[6]);
    }

    /// <summary>How far the land reaches along X and Z.</summary>
    public Vector2 Size { get; }

    /// <summary>How many cells its maps have along X.</summary>
    public int Columns { get; }

    /// <summary>How many cells its maps have along Z.</summary>
    public int Rows { get; }

    /// <summary>Works out what the land is covered with. The maps are empty before.</summary>
    public void Survey()
    {
        Parallel.For(0, Rows, Workshop.Spread, row =>
        {
            for (int column = 0; column < Columns; column++)
            {
                Vector2 place = terrain.Corner + (new Vector2(column + 0.5f, row + 0.5f) * cell);
                float height = terrain.Height(place.X, place.Y);
                float above = height - (plan.Water ?? float.NegativeInfinity);
                float broad = weave.Deep(place.X * 0.03f, place.Y * 0.03f, 64, 64);
                wet[column, row] = plan.Water is null ? 0 : 1 - Eased((above - 0.08f + (broad * 0.3f)) / 1.2f);
                dry[column, row] = Math.Clamp(0.25f + (broad * 0.4f) + (height * 0.012f), 0, 1);
                littered[column, row] = Math.Clamp((weave.Deep(place.X * 0.11f, place.Y * 0.11f, 64, 64) * 0.9f) - 0.24f, 0, 0.55f);
                Vector2 grid = (place - terrain.Corner) / terrain.Cell;
                (int left, int near) = ((int)grid.X, (int)grid.Y);
                (float across, float along) = (grid.X - left, grid.Y - near);
                float stone = 0;
                float soaked = 0;

                for (int corner = 0; corner < 4; corner++)
                {
                    float share = ((corner & 1) == 0 ? 1 - across : across) * ((corner & 2) == 0 ? 1 - along : along);
                    Surface surface = terrain.SurfaceAt(terrain.Corner.X + ((left + (corner & 1)) * terrain.Cell), terrain.Corner.Y + ((near + (corner >> 1)) * terrain.Cell));
                    stone += surface == Surface.Stone ? share : 0;
                    soaked += surface == Surface.Wet ? share : 0;
                }

                cobbled[column, row] = stone;
                wet[column, row] = MathF.Max(wet[column, row], soaked * (above > 0.4f ? 0.95f : 0.7f));

                // What is wet above the reach of the mere lies in the bed of a stream or was never dry.
                muddy[column, row] = plan.Water is null ? soaked : soaked * Eased((above - 0.3f) / 0.3f);
            }
        });
        Wear();
        Shade();
    }

    /// <summary>Gets the map of what is cobbled, trodden and wet and of the shade.</summary>
    /// <returns>Four bytes for each cell, row by row.</returns>
    public byte[] Cover()
        => Packed(cobbled, trodden, wet, shaded);

    /// <summary>Gets the map of fallen leaves, dry grass, rock and mud.</summary>
    /// <returns>Four bytes for each cell, row by row.</returns>
    public byte[] Growth()
        => Packed(littered, dry, null, muddy);

    /// <summary>Tells how much grass can grow at a place.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>From zero for none to one.</returns>
    public float Fertile(Vector2 place)
        => Math.Clamp(1 - (MathF.Max(cobbled.At(place), trodden.At(place) * 1.2f) * 1.5f) - (wet.At(place) * 1.6f) - (MathF.Max(shaded.At(place) - 0.45f, 0) * 6), 0, 1);

    /// <summary>Tells how much of a beach a place is.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>From zero for grass or stone to one for the brink of the water.</returns>
    public float Sandy(Vector2 place)
        => Math.Clamp(wet.At(place) - muddy.At(place) - (MathF.Max(cobbled.At(place), trodden.At(place)) * 1.5f), 0, 1);

    /// <summary>Tells how many leaves have fallen on a place.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>From zero for none to one.</returns>
    public float Littered(Vector2 place)
        => littered.At(place);

    /// <summary>Tells how dry the grass is at a place.</summary>
    /// <param name="place">The place, as X and Z.</param>
    /// <returns>From zero for lush to one.</returns>
    public float Dryness(Vector2 place)
        => dry.At(place);

    /// <summary>Builds the land within a square.</summary>
    /// <param name="corner">The number of its first column and row.</param>
    /// <param name="cells">How many cells wide it is.</param>
    /// <returns>Its faces, or null when all of it lies too deep in the water to be seen.</returns>
    public Facets? Build(Vector2I corner, int cells)
    {
        Facets faces = new();
        int right = Math.Min(corner.X + cells, terrain.Columns - 1);
        int far = Math.Min(corner.Y + cells, terrain.Rows - 1);
        int[,] numbers = new int[cells + 1, cells + 1];
        bool isAnything = false;

        for (int row = corner.Y; row <= far; row++)
        {
            for (int column = corner.X; column <= right; column++)
            {
                Vector3 place = new(terrain.Corner.X + (column * terrain.Cell), terrain.Point(column, row), terrain.Corner.Y + (row * terrain.Cell));
                Vector3 normal = new Vector3(terrain.Point(column - 1, row) - terrain.Point(column + 1, row), 2 * terrain.Cell, terrain.Point(column, row - 1) - terrain.Point(column, row + 1)).Normalized();
                numbers[column - corner.X, row - corner.Y] = faces.Add(place, normal, Colors.White, 0, new Vector2(place.X, place.Z), Vector2.Zero);
            }
        }

        for (int row = corner.Y; row < far; row++)
        {
            for (int column = corner.X; column < right; column++)
            {
                (float a, float b, float c, float d) = (terrain.Point(column, row), terrain.Point(column + 1, row), terrain.Point(column + 1, row + 1), terrain.Point(column, row + 1));

                if (plan.Water is { } water && MathF.Max(MathF.Max(a, b), MathF.Max(c, d)) < water + deepest)
                {
                    continue;
                }

                isAnything = true;
                (int x, int y) = (column - corner.X, row - corner.Y);

                // The ground between four corners is bent, which two flat faces would miss by up to a quarter of a meter where it is steep.
                if (MathF.Abs(a - b + c - d) > twist)
                {
                    Vector3 middle = new(terrain.Corner.X + ((column + 0.5f) * terrain.Cell), (a + b + c + d) * 0.25f, terrain.Corner.Y + ((row + 0.5f) * terrain.Cell));
                    int center = faces.Add(middle, new Vector3(a + d - b - c, 2 * terrain.Cell, a + b - c - d).Normalized(), Colors.White, 0, new Vector2(middle.X, middle.Z), Vector2.Zero);
                    faces.Triangle(numbers[x, y], numbers[x + 1, y], center);
                    faces.Triangle(numbers[x + 1, y], numbers[x + 1, y + 1], center);
                    faces.Triangle(numbers[x + 1, y + 1], numbers[x, y + 1], center);
                    faces.Triangle(numbers[x, y + 1], numbers[x, y], center);
                }
                else if (MathF.Abs(a - c) <= MathF.Abs(b - d))
                {
                    faces.Quad(numbers[x, y], numbers[x + 1, y], numbers[x + 1, y + 1], numbers[x, y + 1]);
                }
                else
                {
                    faces.Quad(numbers[x + 1, y], numbers[x + 1, y + 1], numbers[x, y + 1], numbers[x, y]);
                }
            }
        }

        return isAnything ? faces : null;
    }

    /// <summary>Draws a map of the place from above that says how high everything stands and in which color, for the water to mirror.</summary>
    /// <returns>Four bytes for each square meter, the last of them its height in parts of 36 m.</returns>
    public byte[] Shapes()
    {
        (int columns, int rows) = ((int)Size.X, (int)Size.Y);
        byte[] map = new byte[columns * rows * 4];

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float height = terrain.Point(column, row);
                Put(column, row, height, colors.Meadow.Darkened(0.2f + (0.1f * weave.At(column * 0.1f, row * 0.1f, 64, 64))), true);
            }
        }

        foreach (Building building in plan.Buildings)
        {
            if (building.Solids().FirstOrDefault(solid => solid.Shape is SolidTop.Gable or SolidTop.Slopes) is not { } roof)
            {
                continue;
            }

            Each(roof.Middle, roof.Half.Length(), place =>
            {
                Vector2 local = roof.Local(place.X, place.Y);
                return roof.Covers(local) ? (roof.TopAt(local), building.Home?.Roof ?? colors.Roofs[building.Roof % colors.Roofs.Count].Tint) : null;
            });
        }

        foreach (TreePlan tree in plan.Trees.Where(tree => !tree.IsDistant))
        {
            Vector2 middle = new(tree.Place.X, tree.Place.Z);
            Each(middle, tree.Crown, place =>
            {
                float off = place.DistanceTo(middle) / tree.Crown;
                return off < 1 ? (tree.Place.Y + tree.Height - (off * off * tree.Crown), colors.Leaves[tree.Tint % colors.Leaves.Count].Darkened(0.25f)) : null;
            });
        }

        foreach (Fixture fixture in plan.Fixtures.Where(fixture => !fixture.IsDistant))
        {
            foreach (Solid solid in fixture.Solids().Where(solid => solid.Top > 1.6f))
            {
                Each(solid.Middle, solid.Half.Length() + 0.5f, place => solid.Covers(solid.Local(place.X, place.Y)) ? (MathF.Min(solid.Top, 35), fixture.Kind == FixtureKind.Reeds ? new Color(0.5f, 0.52f, 0.3f) : colors.Pile) : null);
            }
        }

        return map;

        void Each(Vector2 middle, float reach, Func<Vector2, (float Height, Color Tint)?> at)
        {
            Vector2 least = middle - new Vector2(reach, reach) - terrain.Corner;
            Vector2 most = middle + new Vector2(reach, reach) - terrain.Corner;

            for (int row = Math.Max((int)least.Y, 0); row <= Math.Min((int)most.Y + 1, rows - 1); row++)
            {
                for (int column = Math.Max((int)least.X, 0); column <= Math.Min((int)most.X + 1, columns - 1); column++)
                {
                    if (at(terrain.Corner + new Vector2(column + 0.5f, row + 0.5f)) is { } found)
                    {
                        Put(column, row, found.Height, found.Tint, false);
                    }
                }
            }
        }

        void Put(int column, int row, float height, Color tint, bool isGround)
        {
            int at = ((row * columns) + column) * 4;
            byte level = (byte)Math.Clamp((height - (plan.Water ?? 0)) / 36 * 255, 0, 255);

            if (isGround || level > map[at + 3])
            {
                map[at] = (byte)Math.Clamp(tint.R * 255, 0, 255);
                map[at + 1] = (byte)Math.Clamp(tint.G * 255, 0, 255);
                map[at + 2] = (byte)Math.Clamp(tint.B * 255, 0, 255);
                map[at + 3] = level;
            }
        }
    }

    // Lanes are cobbled as far as the plan says. Where they are only trodden, carts have worn two tracks and left grass between them.
    private void Wear()
    {
        foreach (LanePlan lane in plan.Lanes)
        {
            float half = lane.Width * 0.5f;
            trodden.Stroke(lane.Points, half + 1.4f, distance => Eased(1 - ((distance - (half * 0.55f)) / (half * 0.45f + 1.1f))) * (lane.Pavement < 0.3f && distance < 0.45f ? 0.34f + (distance * 1.4f) : 0.95f));

            if (lane.Pavement > 0.3f)
            {
                cobbled.Stroke(lane.Points, half + 0.6f, distance => Eased(1 - ((distance - (half * 0.6f)) / (half * 0.4f + 0.4f))) * (0.35f + (lane.Pavement * 0.65f)));
            }
        }

        foreach (Building building in plan.Buildings.Where(building => building is { IsDistant: false, IsOnStilts: false }))
        {
            Vector3 step = building.Doorstep(0.7f);
            trodden.Disc(new Vector2(step.X, step.Z), 1.9f, distance => 0.8f * Eased(1 - (distance / 1.9f)));
            wet.Box(new Vector2(building.Place.X, building.Place.Z), building.Yaw, building.Half, 0.1f, _ => 0);
        }

        // Straw and clinker lie under the rails that run on land.
        if (plan.Rails.Count > 4)
        {
            trodden.Stroke([.. plan.Rails.Take(4)], 2.4f, distance => Eased((2.4f - distance) / 0.9f));
        }
    }

    // Shade gathers where things stand on the ground, whether the sun shines or not.
    private void Shade()
    {
        foreach (Building building in plan.Buildings.Where(building => !building.IsDistant))
        {
            Vector2 middle = new(building.Place.X, building.Place.Z);

            if (building.IsOnStilts)
            {
                shaded.Box(middle, building.Yaw, building.Half + Vector2.One, 2, distance => 0.7f * Eased(1 - (distance / 2)));
                continue;
            }

            shaded.Box(middle, building.Yaw, building.Half, 1.7f, distance => 0.62f * MathF.Pow(1 - (distance / 1.7f), 2));
            littered.Box(middle, building.Yaw, building.Half, 0.9f, distance => 0.62f * Eased(1 - (distance / 0.9f)));

            foreach (Wing wing in building.Wings.Where(wing => wing.Bottom <= 0))
            {
                Building part = building.Part(wing);
                shaded.Box(new Vector2(part.Place.X, part.Place.Z), part.Yaw, part.Half, 1.3f, distance => 0.6f * MathF.Pow(1 - (distance / 1.3f), 2));
            }

            if (building.Annex is { } annex)
            {
                Vector3 place = building.At(annex.GetCenter().X, 0, annex.GetCenter().Y);
                shaded.Box(new Vector2(place.X, place.Z), building.Yaw, annex.Size * 0.5f, 1.3f, distance => 0.6f * MathF.Pow(1 - (distance / 1.3f), 2));
            }
        }

        foreach (Deck deck in plan.Decks.Where(deck => !deck.IsDistant && deck.Kind is not DeckKind.Loose))
        {
            shaded.Stroke([new Vector2(deck.From.X, deck.From.Z), new Vector2(deck.To.X, deck.To.Z)], (deck.Width * 0.5f) + 0.8f, distance => 0.6f * Eased(((deck.Width * 0.5f) + 0.8f - distance) / 1.1f));
        }

        foreach (Run run in plan.Runs)
        {
            shaded.Stroke([.. run.Points.Select(point => new Vector2(point.X, point.Z))], 0.95f, distance => 0.48f * Eased((0.95f - distance) / 0.8f));
            littered.Stroke([.. run.Points.Select(point => new Vector2(point.X, point.Z))], 1.1f, distance => 0.6f * Eased((1.1f - distance) / 0.8f));
        }

        Overgrow();

        foreach (TreePlan tree in plan.Trees.Where(tree => !tree.IsDistant))
        {
            Vector2 middle = new(tree.Place.X, tree.Place.Z);
            float crown = tree.Crown * 1.1f;
            shaded.Disc(middle, crown, distance => (0.34f * Eased(1 - (distance / crown))) + (0.34f * Eased(1 - (distance / 0.7f))));
            littered.Disc(middle, crown * 1.5f, distance => (tree.Tint == 2 ? 0.5f : 0.82f) * Eased((1 - (distance / (crown * 1.5f))) * 1.4f));
        }

        foreach (Fixture fixture in plan.Fixtures.Where(fixture => !fixture.IsDistant && fixture.Kind is not (FixtureKind.Reeds or FixtureKind.Globe)))
        {
            foreach (Solid solid in fixture.Solids().Where(solid => solid.Bottom < fixture.Place.Y + 0.4f))
            {
                shaded.Box(solid.Middle, solid.Yaw, solid.IsRound ? Vector2.Zero : solid.Half, 0.6f + (solid.IsRound ? solid.Half.X : 0), distance => 0.5f * Eased((0.6f + (solid.IsRound ? solid.Half.X : 0) - distance) / 0.6f));
            }
        }
    }

    // In the woods it is dark, and leaves cover the ground.
    private void Overgrow()
    {
        if (plan.Forest is not { } forest)
        {
            return;
        }

        Parallel.For(0, Rows, Workshop.Spread, row =>
        {
            for (int column = 0; column < Columns; column++)
            {
                float depth = forest.Depth(terrain.Corner + (new Vector2(column + 0.5f, row + 0.5f) * cell));

                if (depth > -2)
                {
                    shaded[column, row] = MathF.Max(shaded[column, row], 0.6f * Eased((depth + 1.5f) / 6));
                    littered[column, row] = MathF.Max(littered[column, row], 0.86f * Eased((depth + 2) / 3));
                }
            }
        });
    }

    private float Eased(float share)
        => Mathf.SmoothStep(0, 1, Math.Clamp(share, 0, 1));

    private byte[] Packed(GroundMap? red, GroundMap? green, GroundMap? blue, GroundMap? alpha)
    {
        byte[] bytes = new byte[Columns * Rows * 4];
        GroundMap?[] maps = [red, green, blue, alpha];
        Parallel.For(0, Rows, Workshop.Spread, row =>
        {
            for (int column = 0; column < Columns; column++)
            {
                for (int channel = 0; channel < 4; channel++)
                {
                    bytes[(((row * Columns) + column) * 4) + channel] = (byte)(Math.Clamp(maps[channel]?[column, row] ?? 0, 0, 1) * 255);
                }
            }
        });
        return bytes;
    }
}
