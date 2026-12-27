namespace Markwardt.LingeringSky;

/// <summary>
/// A building as it stands: everything that whoever walks around it and whoever draws it have to agree on. The ridge of its roof
/// runs along its own X, and its door is in one of its long sides.
/// </summary>
internal sealed record Building
{
    /// <summary>What it is for.</summary>
    public HouseUse Use { get; init; }

    /// <summary>Its middle, at the height of the floor behind the door.</summary>
    public required Vector3 Place { get; init; }

    /// <summary>Which way it is turned.</summary>
    public float Yaw { get; init; }

    /// <summary>Half its length and half its depth.</summary>
    public required Vector2 Half { get; init; }

    /// <summary>Which of its long sides has the door: one for its own positive Z, minus one for the other.</summary>
    public int Front { get; init; } = 1;

    /// <summary>How far along its own X the door is from the middle.</summary>
    public float Door { get; init; }

    /// <summary>How many floors it has below the roof.</summary>
    public int Floors { get; init; } = 1;

    /// <summary>The height of a floor.</summary>
    public float Storey { get; init; } = 2.8f;

    /// <summary>How far the ridge is above the eaves.</summary>
    public float Pitch { get; init; } = 2.6f;

    /// <summary>Which of the seven tints its roof has.</summary>
    public int Roof { get; init; }

    /// <summary>What its walls are made of.</summary>
    public WallKind Walls { get; init; }

    /// <summary>The shape of its roof.</summary>
    public RoofShape Shape { get; init; }

    /// <summary>How much further its roof comes down behind than in front.</summary>
    public float Drop { get; init; }

    /// <summary>How far everything above the first floor stands out over it, along X and Z.</summary>
    public Vector2 Jetty { get; init; }

    /// <summary>How much further than its walls the platform reaches that it stands on where it is on stilts, along X and Z.</summary>
    public Vector2 Apron { get; init; }

    /// <summary>What is built onto it.</summary>
    public IReadOnlyList<Wing> Wings { get; init; } = [];

    /// <summary>Its chimney, or null when it is left to chance, as it is where nobody is at home.</summary>
    public Chimney? Chimney { get; init; }

    /// <summary>Who lives in it and what shows it, or null when nobody does.</summary>
    public Homestead? Home { get; init; }

    /// <summary>Whether its walls begin at its floor instead of in the ground.</summary>
    public bool IsRaised { get; init; }

    /// <summary>A lean-to built onto it, in its own X and Z, or null.</summary>
    public Rect2? Annex { get; init; }

    /// <summary>Whether it can be gone into: its walls are hollow and its door stands open.</summary>
    public bool IsHollow => Interior is not null;

    /// <summary>The room behind its door, or null when it cannot be gone into.</summary>
    public Interior? Interior { get; init; }

    /// <summary>Whether its whole front is open instead of having a door.</summary>
    public bool IsOpenFronted { get; init; }

    /// <summary>Whether it stands on stilts, so that one can pass below.</summary>
    public bool IsOnStilts { get; init; }

    /// <summary>The number painted beside its door, or zero for none.</summary>
    public int Number { get; init; }

    /// <summary>How far it leans, in radians around its own X and Z. Only what is seen of it leans.</summary>
    public Vector2 Lean { get; init; }

    /// <summary>Whether it is only seen: it hangs or drifts where nobody gets to.</summary>
    public bool IsDistant { get; init; }

    /// <summary>A number that everything left to chance about its looks comes from.</summary>
    public int Seed { get; init; }

    /// <summary>The height of the walls above the floor.</summary>
    public float Eaves => Floors * Storey;

    /// <summary>The height of the ceiling of the room behind the door.</summary>
    public float Room => Storey + 0.2f;

    /// <summary>The height of the boards one sees overhead in there.</summary>
    public float Ceiling => MathF.Min(Room, Eaves - 0.25f);

    /// <summary>How high above the floor the lamps in there hang: over everybody's head, but no nearer to the boards than they need to.</summary>
    public float LampAt => MathF.Min(MathF.Max(2, Ceiling - 1), Ceiling - 0.46f);

    /// <summary>How far the roof reaches beyond the walls.</summary>
    public float Overhang { get; init; } = 0.45f;

    /// <summary>Half its length and half its depth above the first floor.</summary>
    public Vector2 Upper => Half + Jetty;

    /// <summary>Half the length and half the depth of its roof.</summary>
    public Vector2 Reach => Upper + new Vector2(Shape == RoofShape.Hull ? new RoofFramer().Bow : Overhang, Overhang);

    /// <summary>The height of the lowest edge of its roof above the floor.</summary>
    public float Foot => Eaves - 0.15f - Drop;

    /// <summary>Its roof, seen with its front toward positive Z.</summary>
    public RoofForm Form => new RoofFramer().Frame(Shape, Reach, Pitch + 0.25f + Drop, Drop);

    /// <summary>The thickness of the walls of a hollow building.</summary>
    public float Thickness => 0.24f;

    /// <summary>Half the width of the doorway.</summary>
    public float Doorway => 0.75f;

    /// <summary>The height of the doorway.</summary>
    public float Lintel => 2.25f;

    /// <summary>The direction its door looks in.</summary>
    public Vector3 Facing => new(MathF.Sin(Yaw) * Front, 0, MathF.Cos(Yaw) * Front);

    /// <summary>The yaw of somebody who looks out of its door.</summary>
    public float FacingYaw => Heading.Of(Facing);

    /// <summary>The middle of the plate with its number on the front: beside the door, or below the board with its name where that hangs elsewhere.</summary>
    public Vector2 Plate => Home?.Board is { } board && !IsHollow ? board - new Vector2(0, 0.26f) : new Vector2(Aside, 1.94f);

    /// <summary>How far to the right of the middle of the front the board with its name hangs when it hangs beside the door.</summary>
    public float Aside => (Door * Front) + (IsHollow || Walls is WallKind.Stone or WallKind.Brick ? 1.36f : 1.2f);

    /// <summary>Gets the place in the world of a point in its own X, Y and Z.</summary>
    /// <param name="x">Along the ridge.</param>
    /// <param name="y">Above the floor.</param>
    /// <param name="z">Across the ridge.</param>
    /// <returns>The place.</returns>
    public Vector3 At(float x, float y, float z)
        => Place + new Vector3((x * MathF.Cos(Yaw)) + (z * MathF.Sin(Yaw)), y, (z * MathF.Cos(Yaw)) - (x * MathF.Sin(Yaw)));

    /// <summary>Gets the place in the world of a point as somebody sees it who stands before the front.</summary>
    /// <param name="x">To the right.</param>
    /// <param name="y">Above the floor.</param>
    /// <param name="z">Toward them.</param>
    /// <returns>The place.</returns>
    public Vector3 Set(float x, float y, float z)
        => At(x * Front, y, z * Front);

    /// <summary>Gets a place in the room behind its door, measured from one of the walls.</summary>
    /// <param name="side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
    /// <param name="x">How far to the right of its middle, seen by whoever looks at it from inside.</param>
    /// <param name="y">How far above the floor.</param>
    /// <param name="off">How far into the room.</param>
    /// <returns>The place as it is seen from before the front, with X to the right and Z toward whoever comes in.</returns>
    public Vector3 Inner(int side, float x, float y, float off)
    {
        Vector2 half = Half - new Vector2(Thickness, Thickness);
        return side switch
        {
            0 => new Vector3(-x, y, half.Y - off),
            1 => new Vector3(half.X - off, y, x),
            2 => new Vector3(x, y, off - half.Y),
            _ => new Vector3(off - half.X, y, -x)
        };
    }

    /// <summary>Gets a place in the room behind its door, measured from one of the walls.</summary>
    /// <param name="side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
    /// <param name="x">How far to the right of its middle, seen by whoever looks at it from inside.</param>
    /// <param name="y">How far above the floor.</param>
    /// <param name="off">How far into the room.</param>
    /// <returns>The place in the world.</returns>
    public Vector3 Within(int side, float x, float y, float off)
    {
        Vector3 place = Inner(side, x, y, off);
        return Set(place.X, place.Y, place.Z);
    }

    /// <summary>Gets how whatever has one of the walls at its back is turned as seen from before the front.</summary>
    /// <param name="side">Which wall.</param>
    /// <returns>The yaw, where zero looks out of the door.</returns>
    public float Turned(int side)
        => side switch { 0 => MathF.PI, 1 => -MathF.PI * 0.5f, 2 => 0, _ => MathF.PI * 0.5f };

    /// <summary>Gets the yaw of whatever has one of the walls at its back.</summary>
    /// <param name="side">Which wall.</param>
    /// <returns>The yaw in the world.</returns>
    public float Inward(int side)
        => FacingYaw + Turned(side);

    /// <summary>Gets the height of its roof over a point, whatever part of it is highest there.</summary>
    /// <param name="x">To the right, seen from before the front.</param>
    /// <param name="z">Toward whoever stands there.</param>
    /// <returns>The height above the floor.</returns>
    public float RoofAt(float x, float z)
        => Foot + Form.At(new Vector2(x, z));

    /// <summary>Gets a wing as a building of its own.</summary>
    /// <param name="wing">The wing.</param>
    /// <returns>The building, whose front looks where that of the wing does.</returns>
    public Building Part(Wing wing)
        => this with
        {
            Place = Set(wing.Middle.X, wing.Bottom, wing.Middle.Y),
            Yaw = Yaw + (Front < 0 ? MathF.PI : 0) + (wing.Quarter * MathF.PI * 0.5f),
            Half = wing.Half,
            Front = 1,
            Door = 0,
            Floors = 1,
            Storey = wing.Tall,
            Pitch = wing.Pitch,
            Shape = wing.Roof,
            Walls = wing.Walls ?? Walls,
            Overhang = wing.Overhang,
            Drop = 0,
            Jetty = Vector2.Zero,
            Wings = [],
            Annex = null,
            Chimney = null,
            Interior = null,
            IsRaised = wing.Bottom > 0,
            Number = 0,
            Seed = Seed + (int)((wing.Middle.X * 7) + (wing.Middle.Y * 13)) + 60
        };

    /// <summary>Gets a place on one of its walls.</summary>
    /// <param name="side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
    /// <param name="x">How far to the right of its middle, seen from outside.</param>
    /// <param name="y">How far above the floor.</param>
    /// <param name="forth">How far out of the wall.</param>
    /// <returns>The place, seen with the front toward positive Z.</returns>
    public Vector3 Upon(int side, float x, float y, float forth = 0)
    {
        Vector2 half = y > Storey ? Upper : Half;
        return side switch
        {
            0 => new Vector3(x, y, half.Y + forth),
            1 => new Vector3(half.X + forth, y, -x),
            2 => new Vector3(-x, y, -half.Y - forth),
            _ => new Vector3(-half.X - forth, y, x)
        };
    }

    /// <summary>Tells whether something built onto it hides a part of one of its walls.</summary>
    /// <param name="side">Which wall.</param>
    /// <param name="room">The part, as X to the right of its middle and Y above the floor.</param>
    /// <returns>Whether it does.</returns>
    public bool IsHidden(int side, Rect2 room)
    {
        Vector3 one = Upon(side, room.Position.X, room.GetCenter().Y, 0.02f);
        Vector3 other = Upon(side, room.End.X, room.GetCenter().Y, 0.25f);
        (Vector3 least, Vector3 most) = (one.Min(other), one.Max(other));

        if (Chimney is { Kind: ChimneyKind.Stack } stack && IsWithin(new Vector2(stack.X, stack.Z), stack.Half))
        {
            return true;
        }

        return Wings.Any(wing => wing.Kind is not (WingKind.Porch or WingKind.Loft or WingKind.Balcony)
            && (wing.Bottom <= 0 || wing.Bottom < room.End.Y)
            && wing.Bottom + wing.Tall + (wing.Pitch * 0.5f) > room.Position.Y
            && IsWithin(wing.Middle, wing.Quarter % 2 == 0 ? wing.Half : new Vector2(wing.Half.Y, wing.Half.X)));

        bool IsWithin(Vector2 middle, Vector2 half)
            => least.X < middle.X + half.X && most.X > middle.X - half.X && least.Z < middle.Y + half.Y && most.Z > middle.Y - half.Y;
    }

    /// <summary>Tells whether a place lies under the roof of a room one can go into, where nothing grows.</summary>
    /// <param name="place">The place, as X and Z in the world.</param>
    /// <returns>Whether it does.</returns>
    public bool IsInside(Vector2 place)
    {
        Vector2 off = place - new Vector2(Place.X, Place.Z);
        return IsHollow && MathF.Abs((off.X * MathF.Cos(Yaw)) - (off.Y * MathF.Sin(Yaw))) < Half.X && MathF.Abs((off.X * MathF.Sin(Yaw)) + (off.Y * MathF.Cos(Yaw))) < Half.Y;
    }

    /// <summary>Finds the posts that hold the roof or the floor of a wing without walls.</summary>
    /// <param name="wing">The wing.</param>
    /// <returns>Their places in its own X and Z, without those that would stand inside of the house.</returns>
    public IEnumerable<Vector2> Posts(Wing wing)
    {
        int spans = Math.Max((int)MathF.Ceiling((wing.Half.X * 2) / 2.3f), 1);
        Building part = this with { Place = Vector3.Zero, Yaw = 0, Front = 1 };
        Building own = part.Part(wing);

        for (int post = 0; post <= spans; post++)
        {
            foreach (int z in new[] { -1, 1 })
            {
                Vector2 at = new(((post / (float)spans * 2) - 1) * (wing.Half.X - 0.09f), z * (wing.Half.Y - 0.09f));
                Vector3 seen = own.At(at.X, 0, at.Y);

                if (wing.Kind == WingKind.Loft || MathF.Abs(seen.X) > Half.X + 0.02f || MathF.Abs(seen.Z) > Half.Y + 0.02f)
                {
                    yield return at;
                }
            }
        }
    }

    /// <summary>Gets a place in front of the door, or behind it.</summary>
    /// <param name="out">How far outside the wall, negative for inside.</param>
    /// <param name="aside">How far along the wall from the door.</param>
    /// <returns>The place at the height of the floor.</returns>
    public Vector3 Doorstep(float @out, float aside = 0)
        => At(Door + aside, 0, Front * (Half.Y + @out));

    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
    {
        if (IsDistant)
        {
            yield break;
        }

        float foot = IsRaised ? Place.Y : IsOnStilts ? Place.Y - 0.3f : Place.Y - 2.5f;
        float eaves = Place.Y + Eaves;

        if (IsHollow)
        {
            foreach (Solid wall in Hollow(foot, eaves))
            {
                yield return wall;
            }
        }
        else if (Jetty != Vector2.Zero)
        {
            yield return Box(0, 0, Half.X, Half.Y, foot, Place.Y + Storey, Surface.Stone);
            yield return Box(0, 0, Upper.X, Upper.Y, Place.Y + Storey, eaves, Surface.Stone);
        }
        else
        {
            yield return Box(0, 0, Half.X, Half.Y, foot, eaves - Drop, Surface.Stone);
        }

        foreach (Solid roof in Roofs(foot, eaves))
        {
            yield return roof;
        }

        if (Annex is { } annex)
        {
            Vector2 middle = annex.GetCenter();
            yield return Box(middle.X, middle.Y, annex.Size.X * 0.5f, annex.Size.Y * 0.5f, foot, Place.Y + 2.2f, Surface.Tile);
        }

        if (Chimney is { Kind: not ChimneyKind.None } chimney)
        {
            yield return Box(chimney.X * Front, chimney.Z * Front, chimney.Half.X, chimney.Half.Y, chimney.Kind == ChimneyKind.Stack ? foot : eaves - 0.2f, eaves + Pitch + chimney.Tall, Surface.Stone);
        }

        foreach (Solid solid in Wings.SelectMany(Built))
        {
            yield return solid;
        }
    }

    // The front and the back of a roof that comes further down behind are two solids, since one may stand below its higher eaves.
    private IEnumerable<Solid> Roofs(float foot, float eaves)
    {
        if (Shape == RoofShape.Gable)
        {
            yield return Box(0, 0, Reach.X, Reach.Y, eaves - 0.25f, eaves - 0.15f, Surface.Tile) with { Shape = SolidTop.Gable, Peak = Pitch + 0.25f };
            yield break;
        }

        RoofForm form = Form;

        if (Drop == 0)
        {
            yield return Laid(form, new Rect2(-Reach, Reach * 2), Place.Y + Foot - 0.1f);
            yield break;
        }

        // Behind this line the roof lies lower than the eaves in front, and so do the walls below it.
        float line = Enumerable.Range(1, 100).Select(step => -Reach.Y * step / 100).First(z => Foot + form.At(new Vector2(0, z)) < Eaves + 0.1f);
        yield return Seen(0, (Half.Y + line) * 0.5f, Half.X, (Half.Y - line) * 0.5f, foot, eaves, Surface.Stone);
        yield return Laid(form, new Rect2(-Reach.X, line, Reach.X * 2, Reach.Y - line), eaves - 0.25f);
        yield return Laid(form, new Rect2(-Reach.X, -Reach.Y, Reach.X * 2, Reach.Y + line), Place.Y + Foot - 0.1f);
    }

    private Solid Laid(RoofForm form, Rect2 part, float bottom)
    {
        RoofForm own = form.Within(part);
        Vector2 middle = part.GetCenter();
        return Seen(middle.X, middle.Y, part.Size.X * 0.5f, part.Size.Y * 0.5f, bottom, Place.Y + Foot, Surface.Tile) with { Yaw = Yaw + (Front < 0 ? MathF.PI : 0), Shape = SolidTop.Slopes, Slopes = own.Slopes, Peak = own.Rise };
    }

    private IEnumerable<Solid> Built(Wing wing)
    {
        Building part = Part(wing);
        float bottom = part.IsRaised ? part.Place.Y : IsOnStilts ? part.Place.Y - 0.3f : part.Place.Y - 2.5f;
        float top = part.Place.Y + wing.Tall;

        switch (wing.Kind)
        {
            case WingKind.Tower:
                yield return part.Box(0, 0, wing.Half.X, wing.Half.X, bottom, top, Surface.Stone) with { IsRound = true };
                yield return part.Laid(part.Form, new Rect2(-part.Reach, part.Reach * 2), part.Place.Y + part.Foot - 0.1f);
                break;

            case WingKind.Kiln:
                yield return part.Box(0, 0, wing.Half.X, wing.Half.X, bottom, part.Place.Y + (wing.Tall * 0.55f), Surface.Stone) with { IsRound = true };
                yield return part.Box(0, 0, wing.Half.X * 0.62f, wing.Half.X * 0.62f, part.Place.Y + (wing.Tall * 0.55f), top, Surface.Stone) with { IsRound = true };
                break;

            case WingKind.Porch or WingKind.Loft:
                foreach (Vector2 post in Posts(wing))
                {
                    yield return part.Box(post.X, post.Y, 0.08f, 0.08f, part.Place.Y, top, Surface.Wood) with { IsLow = true };
                }

                if (wing.Kind == WingKind.Porch && !IsOnStilts)
                {
                    yield return part.Box(0, 0, wing.Half.X, wing.Half.Y, bottom, part.Place.Y, Surface.Wood);
                }

                foreach (Solid roof in part.Roofs(bottom, top))
                {
                    yield return roof;
                }

                break;

            case WingKind.Balcony:
                yield return part.Box(0, 0, wing.Half.X, wing.Half.Y, part.Place.Y - 0.18f, part.Place.Y, Surface.Wood);
                yield return part.Box(0, wing.Half.Y - 0.05f, wing.Half.X, 0.05f, part.Place.Y, part.Place.Y + 0.9f, Surface.Wood) with { IsLow = true };

                foreach (int side in new[] { -1, 1 })
                {
                    yield return part.Box(side * (wing.Half.X - 0.05f), 0, 0.05f, wing.Half.Y, part.Place.Y, part.Place.Y + 0.9f, Surface.Wood) with { IsLow = true };
                }

                break;

            default:
                foreach (Solid solid in part.Solids())
                {
                    yield return solid;
                }

                break;
        }
    }

    private IEnumerable<Solid> Hollow(float foot, float eaves)
    {
        float inner = Thickness * 0.5f;
        float front = Front * (Half.Y - inner);
        yield return Box(0, 0, Half.X, Half.Y, foot, Place.Y, Surface.Wood);
        yield return Box(0, 0, Half.X, Half.Y, Place.Y + Room, eaves, Surface.Wood);
        yield return Box(0, -front, Half.X, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Half.X - inner, 0, inner, Half.Y, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(inner - Half.X, 0, inner, Half.Y, Place.Y, Place.Y + Room, Surface.Stone);

        if (IsOpenFronted)
        {
            foreach (float share in new[] { -1f, -0.34f, 0.34f, 1f })
            {
                yield return Box(share * (Half.X - inner), front, inner, inner, Place.Y, Place.Y + Room, Surface.Wood);
            }

            yield break;
        }

        float left = (Door - Doorway + Half.X) * 0.5f;
        float right = (Half.X - Door - Doorway) * 0.5f;
        yield return Box(left - Half.X, front, left, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Half.X - right, front, right, inner, Place.Y, Place.Y + Room, Surface.Stone);
        yield return Box(Door, front, Doorway, inner, Place.Y + Lintel, Place.Y + Room, Surface.Stone);
    }

    private Solid Seen(float x, float z, float halfX, float halfZ, float bottom, float top, Surface surface)
        => Box(x * Front, z * Front, halfX, halfZ, bottom, top, surface);

    private Solid Box(float x, float z, float halfX, float halfZ, float bottom, float top, Surface surface)
    {
        Vector3 middle = At(x, 0, z);
        return new Solid { Middle = new Vector2(middle.X, middle.Z), Half = new Vector2(halfX, halfZ), Yaw = Yaw, Bottom = bottom, Top = top, Surface = surface };
    }
}
