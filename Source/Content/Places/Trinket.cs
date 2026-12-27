namespace Markwardt.LingeringSky;

/// <summary>Something that hangs on a wall of a house or is set into it.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
/// <param name="X">How far its middle is to the right of the middle of the wall, seen from outside.</param>
/// <param name="Y">How far its middle is above the floor.</param>
/// <param name="Size">A factor on its size, or its width where the kind says so.</param>
/// <param name="Variant">A number that tells one of its kind from another.</param>
internal sealed record Trinket(TrinketKind Kind, int Side, float X, float Y, float Size = 1, int Variant = 0)
{
    /// <summary>Whether it is pinned to something else that is on the wall, such as a shutter, and takes up no room of its own.</summary>
    public bool IsPinned => Kind == TrinketKind.Notes && Variant == 1;

    /// <summary>How much of the wall it takes up.</summary>
    public Rect2 Room
    {
        get
        {
            Vector2 half = Kind switch
            {
                TrinketKind.Brooms or TrinketKind.Tools => new Vector2(0.62f, 0.8f) * Size,
                TrinketKind.KeyHooks or TrinketKind.KeyBoard => new Vector2(0.5f, 0.32f) * Size,
                TrinketKind.Notes => new Vector2(0.42f, 0.4f) * Size,
                TrinketKind.Oars => new Vector2(0.95f, 0.24f) * Size,
                TrinketKind.HandBell or TrinketKind.FieldGlasses or TrinketKind.Horn or TrinketKind.Chime or TrinketKind.StripedPole => new Vector2(0.2f, 0.4f) * Size,
                TrinketKind.LampGlasses => new Vector2(0.6f, 0.2f) * Size,
                TrinketKind.Tally => new Vector2(0.62f, 0.36f) * Size,
                TrinketKind.Ladder => new Vector2(0.24f, 1.25f * Size),
                TrinketKind.Coils => new Vector2(0.62f, 0.3f) * Size,
                TrinketKind.Line or TrinketKind.Pans or TrinketKind.Bunches or TrinketKind.Candles => new Vector2(Size * 0.5f, 0.3f),
                TrinketKind.Pages or TrinketKind.Wool or TrinketKind.Cloths => new Vector2(Size * 0.5f, 0.4f),
                TrinketKind.NestBoxes or TrinketKind.LanternRow or TrinketKind.Shells => new Vector2(Size * 0.5f, 0.28f),
                TrinketKind.ClockFace or TrinketKind.Sundial or TrinketKind.RoundWindow => new Vector2(0.45f, 0.45f) * Size,
                TrinketKind.ChalkMarks => new Vector2(0.16f, 0.5f),
                TrinketKind.Slate or TrinketKind.Mirror or TrinketKind.Drawing => new Vector2(0.34f, 0.42f) * Size,
                TrinketKind.NetDrape => new Vector2(Size * 0.5f, 0.7f),
                TrinketKind.Floats => new Vector2(0.24f, 0.42f) * Size,
                TrinketKind.Hoops => new Vector2(0.7f, 0.42f) * Size,
                TrinketKind.Rods => new Vector2(0.5f, 1.05f) * Size,
                TrinketKind.PrizeShelf or TrinketKind.PotShelf or TrinketKind.EggBox => new Vector2(0.55f, 0.28f) * Size,
                TrinketKind.Canvas => new Vector2(0.4f, 0.32f) * Size,
                TrinketKind.Splashes => new Vector2(Size * 0.5f, 0.5f),
                TrinketKind.Hoist => new Vector2(0.2f, 0.2f),
                TrinketKind.ShopWindow => new Vector2((Size * 0.5f) + 0.16f, 0.72f),
                TrinketKind.Window => new Vector2((0.42f * Size) + 0.14f, (0.52f * Size) + 0.14f),
                TrinketKind.Hatch => new Vector2((Size * 0.5f) + 0.1f, 0.62f),
                TrinketKind.SecondDoor => new Vector2(0.8f, 1.12f),
                TrinketKind.GreatDoors => new Vector2((Size * 0.5f) + 0.16f, 1.15f),
                TrinketKind.Trellis => new Vector2(0.62f, 1.05f) * Size,
                TrinketKind.Vines => new Vector2(Size * 0.5f, 1.2f),
                TrinketKind.Niche => new Vector2(0.28f, 0.34f),
                TrinketKind.Traps or TrinketKind.PigeonHoles or TrinketKind.Buoys => new Vector2(0.5f, 0.38f) * Size,
                TrinketKind.Slats => new Vector2(Size * 0.5f, 0.55f),
                TrinketKind.Lettering => new Vector2(Size * 0.5f, 0.16f),
                TrinketKind.Awning => new Vector2(Size * 0.5f, 0.12f),
                TrinketKind.Sign => new Vector2(0.06f, 0.4f),
                TrinketKind.Date => new Vector2(0.64f, 0.16f),
                TrinketKind.Lamp => new Vector2(0.14f, 0.3f),
                TrinketKind.Timetable => new Vector2(0.78f, 0.5f) * Size,
                TrinketKind.Poster => new Vector2(0.32f, 0.45f) * Size,
                TrinketKind.RouteMap => new Vector2(0.72f, 0.46f) * Size,
                TrinketKind.CoatPegs => new Vector2(0.56f, 0.55f) * Size,
                TrinketKind.Sconce => new Vector2(0.13f, 0.26f) * Size,
                TrinketKind.Barometer => new Vector2(0.14f, 0.42f) * Size,
                TrinketKind.Print => new Vector2(0.4f, 0.32f) * Size,
                TrinketKind.PlateRail => new Vector2(Size * 0.5f, 0.2f),
                TrinketKind.Utensils => new Vector2(Size * 0.5f, 0.26f),
                TrinketKind.MugHooks => new Vector2(Size * 0.5f, 0.16f),
                TrinketKind.Placard => new Vector2(Size * 0.5f, 0.13f),
                TrinketKind.Quilt => new Vector2(0.75f, 0.55f) * Size,
                _ => new Vector2(0.4f, 0.4f) * Size
            };
            return new Rect2(new Vector2(X, Y) - half, half * 2);
        }
    }
}
