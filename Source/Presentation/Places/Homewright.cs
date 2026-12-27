namespace Markwardt.LingeringSky;

/// <summary>Builds the houses that somebody lives in, from what is known about whoever that is.</summary>
internal sealed class Homewright
{
    private readonly PlaceColors colors = new();
    private readonly Housewright walls;
    private readonly Gardener gardener;
    private readonly Shellwright shell;
    private readonly Wingwright wings;
    private readonly Glazier glazier = new();
    private readonly TrinketBook trinkets;

    /// <summary>Sets up shop.</summary>
    /// <param name="walls">Knows how walls are made.</param>
    /// <param name="gardener">Lets ivy climb up them.</param>
    public Homewright(Housewright walls, Gardener gardener)
    {
        this.walls = walls;
        this.gardener = gardener;
        shell = new Shellwright(walls);
        wings = new Wingwright(shell);
        trinkets = new TrinketBook(gardener);
    }

    /// <summary>Builds a home.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="house">The house.</param>
    /// <param name="home">Who lives there.</param>
    /// <param name="ground">How high the ground is at a place, as X and Z.</param>
    /// <param name="doors">Where its door is built when it can vanish, or null when it is as solid as every other.</param>
    /// <returns>The mouth of its chimney, in the frame of the scene, or null when it has none.</returns>
    public Vector3? Build(Site site, Building house, Homestead home, Func<Vector2, float> ground, Site? doors)
    {
        Random random = new(house.Seed * 4391);
        HouseStyle style = shell.StyleOf(home, home.Walls, home.Wall, home.Cover);
        HouseStyle upper = shell.StyleOf(home, home.UpperWalls ?? home.Walls, home.UpperWall ?? home.Wall, home.Cover);
        Transform3D stand = new(new Basis(Vector3.Up, house.Yaw + (house.Front < 0 ? MathF.PI : 0)), house.Place);
        Site here = site.In(stand);
        float door = house.Door * house.Front;
        float below = house.IsOnStilts ? 0.02f : Math.Clamp(house.Place.Y - ground(new Vector2(house.Doorstep(0.5f).X, house.Doorstep(0.5f).Z)), 0.05f, 1);
        Raise(here, house, home, style, upper, random, door);

        if (house.IsHollow)
        {
            walls.Rooms.Build(here, house, style, random, door);
            glazier.Steps(here.In(new Vector3(house.IsOpenFronted ? 0 : door, 0, house.Half.Y)), below, random);
        }
        else
        {
            glazier.Door((doors ?? site).In(stand).In(new Vector3(door, 0, house.Half.Y)), 0, below, style, random, home.HasHood);
        }

        if (house.IsOnStilts)
        {
            walls.Stilts(here, house, random);
        }

        foreach (Wing wing in house.Wings)
        {
            wings.Build(here, house, home, wing, random);
        }

        Site front = shell.Stand(here, house, 0);
        glazier.Number(front, new Vector3(house.Plate.X, house.Plate.Y, 0.04f), home.Number);

        if (!house.IsOpenFronted)
        {
            Vector2 board = home.Board ?? new Vector2(house.Aside, 1.56f);
            glazier.NameBoard(shell.Stand(here, house, 0, board.Y).In(new Vector3(board.X, board.Y, 0.05f)), home.Name, home.Board is null ? 2 : 1, home.Shutter);

            if (house.IsHollow)
            {
                glazier.Lamp(front, new Vector3(door - 1.12f, 1.95f, 0.02f));
            }
        }

        foreach (Trinket trinket in home.Trinkets)
        {
            Site wall = shell.Stand(here, house, trinket.Side, trinket.Y).In(new Vector3(trinket.X, trinket.Y, trinket.Y > house.Storey || upper.Wall.Coating != Coating.Plaster || trinket.Y > 1 ? 0.02f : 0.075f));
            trinkets.Build(wall, trinket, trinket.Y > house.Storey ? upper : style, new Random((house.Seed * 131) + (int)(trinket.X * 17) + (int)trinket.Kind));
        }

        Windows(here, house, home, style, upper, random, door);

        if (house.Shape == RoofShape.Hull)
        {
            wings.Keel(here, house, style);
        }

        if (home.HasIvy)
        {
            Site wall = shell.Stand(here, house, 1);
            gardener.Ivy(wall, new Vector3(0, -0.3f, 0), new Vector2(house.Half.Y * 1.9f, house.Eaves + (house.Pitch * 0.4f)), random);
            gardener.Ivy(front, new Vector3(house.Half.X * 0.86f, -0.3f, 0), new Vector2(1.7f, house.Eaves + 0.2f), random);
        }

        return house.Chimney is { Kind: not ChimneyKind.None } chimney ? wings.Smoke(here, house, chimney, style, random) : null;
    }

    // Where the upper floors stand out or are made of something else they are a body of their own on top of the lower one.
    private void Raise(Site here, Building house, Homestead home, HouseStyle style, HouseStyle upper, Random random, float door)
    {
        Building whole = house with { Half = house.Upper, Jetty = Vector2.Zero };

        if (home.UpperWalls is null && house.Jetty == Vector2.Zero)
        {
            shell.Raise(here, whole, style, random, door, true, home.Sides, _ => true);
            shell.Lay(here, whole, style, random, true);
            return;
        }

        shell.Raise(here, house with { Floors = 1, Jetty = Vector2.Zero }, style, random, door, false, home.Sides, _ => true);
        Site above = here.In(new Vector3(0, house.Storey, 0));
        Building top = whole with { Floors = house.Floors - 1, IsRaised = true, Interior = null };
        shell.Raise(above, top, upper, random, null, true, home.Sides, _ => true);
        shell.Lay(above, top, upper, random, true);

        if (house.Jetty == Vector2.Zero)
        {
            return;
        }

        // The ends of the beams that carry it look out below, and braces hold the outermost of them.
        Brush beam = upper.Beam;
        above.Main.Slab(beam.Lit(-0.25f), new Vector3(0, -0.02f, 0), new Vector3(house.Upper.X - 0.02f, 0.05f, house.Upper.Y - 0.02f), 0.02f);

        foreach (int side in new[] { 0, 2 })
        {
            Site wall = shell.Stand(here, house, side);

            for (float x = -house.Half.X + 0.2f; x < house.Half.X && house.Jetty.Y > 0.05f; x += 0.64f)
            {
                wall.Main.Slab(beam.Varied(random, 0.06f), new Vector3(x, house.Storey - 0.13f, (house.Jetty.Y * 0.5f) + 0.02f), new Vector3(0.07f, 0.08f, (house.Jetty.Y * 0.5f) + 0.06f), 0.02f, null, 0.006f, random.Next(999), hidden: Hidden.Back);
            }

            foreach (int end in new[] { -1, 1 })
            {
                wall.Main.Beam(beam, new Vector3(end * (house.Half.X - 0.12f), house.Storey - 0.75f, 0.03f), new Vector3(end * (house.Half.X - 0.12f), house.Storey - 0.16f, house.Jetty.Y + 0.02f), 0.13f, 0.12f, Vector3.Right, random.Next(999), 0.02f);
            }
        }
    }

    // Windows go wherever nothing hangs, stands or is built.
    private void Windows(Site here, Building house, Homestead home, HouseStyle style, HouseStyle upper, Random random, float door)
    {
        bool isShop = house.Use is HouseUse.Bakery or HouseUse.TeaRoom or HouseUse.Post or HouseUse.Chandlery;

        for (int side = 0; side < 4; side++)
        {
            for (int floor = 0; floor < house.Floors; floor++)
            {
                if (house.IsOpenFronted && side == 0)
                {
                    continue;
                }

                HouseStyle look = floor > 0 ? upper : style;

                if (floor == 0 && house.Interior is { } room)
                {
                    foreach (Opening window in room.Windows.Where(window => window.Side == side && !window.IsSet))
                    {
                        glazier.Window(shell.Stand(here, house, side, window.Y), new Vector3(-window.X, window.Y, 0.03f), new Vector2(window.Wide, window.Tall), look, random, false, false, true);
                    }

                    continue;
                }

                Vector2 half = floor > 0 ? house.Upper : house.Half;
                float wide = side % 2 == 0 ? half.X : half.Y;
                float high = (floor * house.Storey) + (house.Storey * 0.57f);
                bool isWide = isShop && side == 0 && floor == 0;
                Vector2 size = isWide ? new Vector2(1.25f, 1.15f) : new Vector2(0.76f + (random.NextSingle() * 0.1f), MathF.Min(0.96f + (random.NextSingle() * 0.12f), house.Storey * 0.4f));
                int count = Math.Clamp((int)((wide * 2) - 1.2f) / 2, 1, 4);

                for (int index = 0; index < count; index++)
                {
                    float at = count == 1 ? 0 : ((index / (float)(count - 1)) - 0.5f) * ((wide * 2) - 2.3f);
                    float? free = new[] { 0, 0.35f, -0.35f, 0.7f, -0.7f }.Select(shift => at + shift).Cast<float?>().FirstOrDefault(x => IsFree(house, home, side, new Vector2(x!.Value, high), size, wide, door, isWide));

                    if (free is not { } x)
                    {
                        continue;
                    }

                    Site wall = shell.Stand(here, house, side, high);
                    glazier.Window(wall, new Vector3(x, high, 0.03f), size, look, random, !isWide && home.HasShutters, home.HasFlowers && side != 2 && !isWide, random.NextSingle() < 0.68f);
                }
            }

            Vector2 small = new(0.54f, 0.6f);
            float loft = house.Eaves + (house.Pitch * 0.34f);
            Vector3 peak = house.Upon(side, 0, house.Eaves + 0.1f);

            if (house.RoofAt(peak.X, peak.Z) > loft + 0.75f && !house.IsHidden(side, Around(new Vector2(0, loft), small)) && !home.Trinkets.Any(trinket => trinket.Side == side && trinket.Room.Intersects(Around(new Vector2(0, loft), small))))
            {
                glazier.Window(shell.Stand(here, house, side, house.Eaves), new Vector3(0, loft, 0.02f), small, upper, random, false, false, random.NextSingle() < 0.5f);
            }
        }
    }

    private Rect2 Around(Vector2 middle, Vector2 size)
        => new(middle - (size * 0.5f) - new Vector2(0.14f, 0.16f), size + new Vector2(0.28f, 0.32f));

    private bool IsFree(Building house, Homestead home, int side, Vector2 middle, Vector2 size, float wide, float door, bool isWide)
    {
        Vector2 reach = size + new Vector2(home.HasShutters && !isWide ? size.X * 0.9f : 0, home.HasFlowers ? 0.3f : 0);
        Rect2 room = Around(middle, reach);
        Vector3 one = house.Upon(side, room.Position.X, middle.Y);
        Vector3 other = house.Upon(side, room.End.X, middle.Y);
        List<Rect2> taken = [.. home.Trinkets.Where(trinket => trinket.Side == side && !trinket.IsPinned).Select(trinket => trinket.Room)];

        if (side == 0)
        {
            taken.Add(new Rect2(door - 1.12f, 0, home.HasRoundDoor ? 1.95f : 1.9f, 2.45f));
            taken.Add(new Rect2(house.Plate - new Vector2(0.2f, 0.14f), 0.4f, 0.28f));
            taken.Add(home.Board is { } board ? new Rect2(board - new Vector2(0.6f, 0.12f), 1.2f, 0.24f) : new Rect2(house.Aside - 0.45f, 1.36f, 0.9f, 0.4f));
        }

        return MathF.Abs(middle.X) + (reach.X * 0.5f) < wide - 0.12f
            && MathF.Min(house.RoofAt(one.X, one.Z), house.RoofAt(other.X, other.Z)) > room.End.Y - 0.1f
            && !house.IsHidden(side, room)
            && !taken.Any(other => room.Intersects(other));
    }
}
