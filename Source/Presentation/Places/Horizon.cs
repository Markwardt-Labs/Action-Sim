namespace Markwardt.LingeringSky;

/// <summary>What stands behind a place only for the eye: more of the folded town, posts taller than towers, and land that passes outside a train.</summary>
internal sealed class Horizon
{
    private readonly ScenePlan plan;
    private readonly List<Building> buildings = [];
    private readonly List<Deck> decks = [];
    private readonly List<TreePlan> trees = [];
    private readonly List<Fixture> fixtures = [];
    private readonly float loop = 460;
    private readonly Color[] dyes = [new(0.86f, 0.3f, 0.66f), new(0.3f, 0.62f, 0.95f), new(0.62f, 0.36f, 0.98f), new(0.22f, 0.82f, 0.74f), new(0.98f, 0.62f, 0.32f)];

    /// <summary>Thinks up what lies behind a place.</summary>
    /// <param name="plan">The place.</param>
    public Horizon(ScenePlan plan)
    {
        this.plan = plan;

        switch (plan.Id)
        {
            case SceneId.FoldedPlanks:
                FoldPlanks();
                break;

            case SceneId.DryMere:
                RaisePlanks();
                break;

            case SceneId.LongRise:
                WindLane();
                break;
        }
    }

    /// <summary>Houses that nobody ever gets to.</summary>
    public IReadOnlyList<Building> Buildings => buildings;

    /// <summary>Walks and lanes that nobody ever gets to.</summary>
    public IReadOnlyList<Deck> Decks => decks;

    /// <summary>Trees that nobody ever gets to.</summary>
    public IReadOnlyList<TreePlan> Trees => trees;

    /// <summary>Things that drift about out there.</summary>
    public IReadOnlyList<Fixture> Fixtures => fixtures;

    /// <summary>Tells how far along something that passes the train is.</summary>
    /// <param name="number">Its number.</param>
    /// <param name="tick">The tick that is shown.</param>
    /// <returns>Its place along Z.</returns>
    public float Passed(int number, float tick)
        => Mathf.PosMod((number * loop * 0.382f) + (tick * 0.21f), loop) - (loop * 0.62f);

    /// <summary>Lays out the banks of mist.</summary>
    /// <returns>Where they are.</returns>
    public Crowd Mist()
    {
        Crowd crowd = new();
        Random random = new(19);
        Rect2 bounds = plan.Bounds;
        Rect2 end = plan.Haze ?? bounds;

        void Bank(Vector3 place, float wide, float tall, float thick, float rise = 0)
            => crowd.Add(new Transform3D(Basis.FromScale(new Vector3(wide, tall, 1)), place), Colors.White, new Vector4(random.NextSingle(), 0.4f + random.NextSingle(), rise, thick));

        if (plan.Id == SceneId.Train)
        {
            return crowd;
        }

        // Along the edge of the world it stands like a wall.
        float round = (end.Size.X + end.Size.Y) * 2;

        for (float along = 0; along < round; along += 17)
        {
            Vector2 place = Around(end, along);
            float ground = MathF.Max(plan.Terrain?.Height(place.X, place.Y) ?? -3, plan.Water ?? -3);
            Bank(new Vector3(place.X, ground + 3 + (random.NextSingle() * 3), place.Y), 17 + (random.NextSingle() * 9), 5 + (random.NextSingle() * 5), 0.85f);
        }

        int count = plan.Id == SceneId.Town ? 110 : 60;

        for (int index = 0; index < count; index++)
        {
            Vector2 place = bounds.Position + (bounds.Size * new Vector2(random.NextSingle(), random.NextSingle()));
            float land = plan.Terrain?.Height(place.X, place.Y) ?? -3;

            if (plan.Id == SceneId.LongRise)
            {
                Bank(new Vector3(place.X, -14 + (random.NextSingle() * 9), place.Y), 18 + (random.NextSingle() * 14), 5 + (random.NextSingle() * 4), 0.8f);
            }
            else if (plan.Id == SceneId.DryMere)
            {
                Bank(new Vector3(place.X, land + 1.2f + (random.NextSingle() * 3), place.Y), 11 + (random.NextSingle() * 9), 1.6f + (random.NextSingle() * 2), 0.34f);
            }
            else if (plan.Id == SceneId.FoldedPlanks)
            {
                Bank(new Vector3(place.X, random.NextSingle() * random.NextSingle() * 26, place.Y), 12 + (random.NextSingle() * 12), 2.4f + (random.NextSingle() * 4), 0.5f);
            }
            else if (land < 0.2f)
            {
                Bank(new Vector3(place.X, 1.1f + (random.NextSingle() * 1.5f), place.Y), 13 + (random.NextSingle() * 15), 1.7f + (random.NextSingle() * 2.6f), 0.42f);
            }
        }

        // Where a lane folds back on itself nobody sees where it goes.
        foreach (Fold fold in plan.Folds.Where(fold => plan.Id == SceneId.Town && fold.Name != "trestle"))
        {
            for (int index = 0; index < 5; index++)
            {
                Bank(fold.Middle + new Vector3((random.NextSingle() - 0.5f) * 12, 2.5f, (random.NextSingle() - 0.5f) * 12), 9 + (random.NextSingle() * 5), 4.5f, 0.75f);
            }
        }

        // Across the trestle a whole bank of it lies, which nobody sees through until it opens.
        if (plan is { Id: SceneId.Town, Rails.Count: > 0 })
        {
            Vector2 way = (plan.Rails[^1] - plan.Rails[^3]).Normalized();
            Vector2 middle = plan.Rails[^3];

            for (int index = 0; index < 44; index++)
            {
                Vector2 place = middle + (new Vector2(way.Y, -way.X) * (index - 21.5f) * 5.2f) + (way * ((random.NextSingle() - 0.5f) * 26));
                Bank(new Vector3(place.X, 3 + (random.NextSingle() * 3), place.Y), 15 + (random.NextSingle() * 8), 6 + (random.NextSingle() * 5), 0.72f);
            }
        }

        // Under the break in the sky it pours upward.
        for (int index = 0; index < 64 && plan.Id == SceneId.Town; index++)
        {
            float far = MathF.Pow(random.NextSingle(), 0.7f);
            float turn = random.NextSingle() * MathF.Tau;
            Vector3 place = new(80 + (MathF.Sin(turn) * far * 34), 1, -48 + (MathF.Cos(turn) * far * 62));
            Bank(place, 6 + (random.NextSingle() * 6), 11 + (random.NextSingle() * 9), 0.36f, 0.35f + (random.NextSingle() * 0.6f));
        }

        return crowd;
    }

    /// <summary>Gets what passes outside the windows of the train, each piece in a frame of its own.</summary>
    /// <param name="joiner">Makes the land.</param>
    /// <param name="housewright">Builds the houses on it.</param>
    /// <param name="gardener">Grows the trees on it.</param>
    /// <param name="street">Builds what stands about on it.</param>
    /// <returns>The names of the pieces and what builds them.</returns>
    public IEnumerable<(string Name, Action<Site> Build)> Passing(Joiner joiner, Housewright housewright, Gardener gardener, StreetBook street)
    {
        for (int index = 0; index < 22 && plan.Id == SceneId.Train; index++)
        {
            int number = index;
            Random random = new((number * 71) + 5);
            float side = number % 2 == 0 ? 1 : -1;
            float far = number % 4 < 2 ? 7 + (random.NextSingle() * 9) : 22 + (random.NextSingle() * 60);
            float high = ((random.NextSingle() - 0.55f) * far * 0.36f) - 1.2f;
            float length = 7 + (random.NextSingle() * 9);
            float wide = 6 + (random.NextSingle() * 6);
            Vector3 place = new(side * (far + (wide * 0.5f)), high, 0);
            yield return ($"passing{number}", site =>
            {
                joiner.Build(site, new Deck(place - new Vector3(0, 0, length * 0.5f), place + new Vector3(0, 0.4f, length * 0.5f), wide, DeckKind.Torn) { IsDistant = true }, 300 + number);

                if (number % 3 != 1)
                {
                    housewright.Build(site, new Building { Place = place + new Vector3(side, 0.25f, 0), Yaw = -side * MathF.PI * 0.5f + 0.2f, Half = new Vector2(2.9f, 2.2f), Pitch = 2.2f, Roof = number % 7, Walls = (WallKind)(number % 3), Floors = 1 + (number % 2), Seed = 400 + number, IsDistant = true }, _ => 0);
                }

                gardener.Tree(site, new TreePlan(place + new Vector3(-side * wide * 0.24f, 0.2f, length * 0.32f), 1.6f + random.NextSingle(), number % 5, 500 + number) { Lean = new Vector2(0.1f, -0.12f * side) });
                Fixture lamp = new(FixtureKind.Lamp, place + new Vector3(-side * wide * 0.34f, 0.1f, -length * 0.3f)) { Lean = new Vector2(0.05f, 0.1f) };
                street.Build(site.In(street.Stand(lamp)), lamp);
            }
            );
        }
    }

    /// <summary>Lays out a torn wisp of the void that passes outside the windows of the train.</summary>
    /// <param name="number">Its number, which it passes under.</param>
    /// <returns>Its banks of mist.</returns>
    public Crowd Wisp(int number)
    {
        Crowd crowd = new();
        Random random = new((number * 37) + 11);
        float side = number % 2 == 0 ? 1 : -1;
        float far = 16 + (random.NextSingle() * 46);
        Color dye = dyes[number % dyes.Length];
        Vector3 place = new(side * far, (random.NextSingle() - 0.4f) * far * 0.6f, 0);

        for (int index = 0; index < 5; index++)
        {
            float along = (index - 2) * far * 0.34f;
            float wide = far * (0.26f + (random.NextSingle() * 0.2f));
            crowd.Add(new Transform3D(Basis.FromScale(new Vector3(wide, wide * (0.16f + (random.NextSingle() * 0.16f)), 1)), place + new Vector3(random.NextSingle() * 4, MathF.Sin((index * 0.9f) + number) * far * 0.07f, along)), dye.Lerp(dyes[(number + 1) % dyes.Length], index * 0.2f) with { A = 0.12f }, new Vector4(random.NextSingle(), 0.6f, 0, 0.62f));
        }

        return crowd;
    }

    private Vector2 Around(Rect2 bounds, float along)
    {
        if (along < bounds.Size.X)
        {
            return bounds.Position + new Vector2(along, 0);
        }

        along -= bounds.Size.X;

        if (along < bounds.Size.Y)
        {
            return new Vector2(bounds.End.X, bounds.Position.Y + along);
        }

        along -= bounds.Size.Y;
        return along < bounds.Size.X ? new Vector2(bounds.End.X - along, bounds.End.Y) : new Vector2(bounds.Position.X, bounds.End.Y - (along - bounds.Size.X));
    }

    // The walks of the Planks go on, bent up to the left and the right like the sides of a boat, until they hang over the heads of whoever looks up.
    private void FoldPlanks()
    {
        Random random = new(57);
        Vector3 axis = new(0, 27, 0);
        float radius = 46;

        for (int row = 0; row < 7; row++)
        {
            float z = 22 - (row * 24);

            foreach (int side in new[] { -1, 1 })
            {
                for (int step = 0; step < 5; step++)
                {
                    float turn = side * (0.75f + (step * 0.5f) + (random.NextSingle() * 0.14f));
                    Vector3 down = new(MathF.Sin(turn), -MathF.Cos(turn), 0);
                    Vector3 place = axis + (down * (radius + (random.NextSingle() * 5))) + new Vector3(0, 0, z + ((random.NextSingle() - 0.5f) * 9));

                    // Yaw is half a turn at most, so that the lean alone rolls the house about the long axis of the fold.
                    buildings.Add(new Building
                    {
                        Place = place,
                        Yaw = 0,
                        Half = new Vector2(3 + random.NextSingle(), 2.5f + (random.NextSingle() * 0.5f)),
                        Floors = random.Next(1, 3),
                        Pitch = 2.4f,
                        Roof = random.Next(7),
                        Walls = WallKind.Boards,
                        IsOnStilts = true,
                        IsDistant = true,
                        Lean = new Vector2(0, turn),
                        Seed = 600 + (row * 20) + (step * 2) + (side > 0 ? 1 : 0)
                    });
                }
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            for (int step = 0; step < 8; step++)
            {
                float from = side * (0.55f + (step * 0.3f));
                float to = from + (side * 0.3f);

                foreach (float z in new[] { 4f, -44, -92 })
                {
                    Vector3 Rim(float turn)
                        => axis + (new Vector3(MathF.Sin(turn), -MathF.Cos(turn), 0) * (radius - 2)) + new Vector3(0, 0, z);

                    if (MathF.Abs(from) < 1.4f)
                    {
                        decks.Add(new Deck(Rim(from), Rim(to), 2.4f) { IsDistant = true });
                    }
                }
            }
        }
    }

    // On the floor of the mere the posts of the Planks go up and up, and far overhead somebody has a light on.
    private void RaisePlanks()
    {
        Random random = new(83);

        foreach ((float x, float z) in new[] { (-33f, 6f), (-38, -22), (-31, -48), (-40, -78), (35, -6), (31, -36), (39, -62), (33, -96), (-28, -112), (27, -124) })
        {
            float high = 27 + (random.NextSingle() * 9);
            buildings.Add(new Building { Place = new Vector3(x, high, z), Yaw = random.NextSingle() * 6, Half = new Vector2(3.6f, 2.8f), Floors = random.Next(1, 3), Pitch = 2.5f, Roof = random.Next(7), Walls = WallKind.Boards, IsOnStilts = true, IsDistant = true, Seed = 700 + (int)z });
        }
    }

    // The lane goes on without the hill, around and up, with a house here and there that has let go.
    private void WindLane()
    {
        Random random = new(91);
        Vector3 axis = new(0, 0, -74);

        Vector3 Lane(float turn)
            => axis + new Vector3(MathF.Sin(turn) * (44 + (turn * 1.6f)), 2 + (turn * 5.4f), MathF.Cos(turn) * (52 + (turn * 1.2f)));

        for (int step = 0; step < 34; step++)
        {
            float turn = 1.2f + (step * 0.262f);

            // Every piece leaves a gap to the next.
            decks.Add(new Deck(Lane(turn), Lane(turn + 0.185f), 5 + random.NextSingle(), DeckKind.Torn) { IsDistant = true });

            if (step % 2 == 0)
            {
                Vector3 place = Lane(turn + 0.09f);
                Vector3 outward = Heading.Flat(place - axis).Normalized();
                trees.Add(new TreePlan(place + (outward * 1.6f), 1.5f + (random.NextSingle() * 0.9f), random.Next(5), 800 + step) { IsDistant = true, Lean = new Vector2((random.NextSingle() - 0.5f) * 0.4f, (random.NextSingle() - 0.5f) * 0.4f) });
            }

            if (step % 3 == 1)
            {
                Vector3 place = Lane(turn + 0.09f);
                fixtures.Add(new Fixture(FixtureKind.Lamp, place) { IsDistant = true, Lean = new Vector2((random.NextSingle() - 0.5f) * 0.3f, (random.NextSingle() - 0.5f) * 0.3f) });
            }

            if (step % 4 == 2)
            {
                Vector3 place = Lane(turn + 0.09f);
                Vector3 outward = Heading.Flat(place - axis).Normalized();
                buildings.Add(new Building { Place = place + (outward * 5.6f) + new Vector3(0, random.NextSingle() * 2, 0), Yaw = Heading.Of(-outward), Half = new Vector2(3.4f, 2.6f), Floors = random.Next(1, 3), Pitch = 2.5f, Roof = random.Next(7), Walls = (WallKind)random.Next(2), Number = 6, IsDistant = true, Lean = new Vector2((random.NextSingle() - 0.5f) * 0.5f, (random.NextSingle() - 0.5f) * 0.5f), Seed = 820 + step });
            }
        }
    }
}
