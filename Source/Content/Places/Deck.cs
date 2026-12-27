namespace Markwardt.LingeringSky;

/// <summary>A straight piece of something to walk on that is not the ground itself: a walk on stilts, a flight of steps, a bridge.</summary>
/// <param name="From">The middle of its near end, at the height of the upper side.</param>
/// <param name="To">The middle of its far end.</param>
/// <param name="Width">Its width.</param>
/// <param name="Kind">What it is made of.</param>
internal sealed record Deck(Vector3 From, Vector3 To, float Width, DeckKind Kind = DeckKind.Boards)
{
    /// <summary>How thick it is.</summary>
    public float Depth { get; init; } = 0.3f;

    /// <summary>Whether it has a rail on its left side, seen from its near end.</summary>
    public bool HasLeftRail { get; init; }

    /// <summary>Whether it has a rail on its right side, seen from its near end.</summary>
    public bool HasRightRail { get; init; }

    /// <summary>Whether a low kerb of stone runs along both of its sides.</summary>
    public bool HasKerb { get; init; }

    /// <summary>How wide such a kerb is.</summary>
    public float Kerb => 0.26f;

    /// <summary>How high it stands above the deck.</summary>
    public float KerbHeight => 0.13f;

    /// <summary>Whether it breaks off at its far end, over nothing.</summary>
    public bool BreaksOff { get; init; }

    /// <summary>Whether it is only seen.</summary>
    public bool IsDistant { get; init; }

    /// <summary>The yaw of somebody who walks along it.</summary>
    public float Yaw => Heading.Of(To - From);

    /// <summary>Its length over the ground.</summary>
    public float Length => Heading.FlatDistance(From, To);

    /// <summary>Gets a place on it.</summary>
    /// <param name="share">How far along, from zero to one.</param>
    /// <param name="aside">How far to the right of its middle.</param>
    /// <returns>The place.</returns>
    public Vector3 At(float share, float aside = 0)
        => From.Lerp(To, share) + (Heading.Right(Yaw) * aside);

    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
    {
        if (IsDistant)
        {
            yield break;
        }

        bool isRising = To.Y >= From.Y;
        Vector3 low = isRising ? From : To;
        Vector3 high = isRising ? To : From;
        Vector3 middle = (From + To) * 0.5f;
        Vector3 way = Heading.Flat(high - low);

        // A ramp rises along its own X, which points along the yaw less a quarter turn.
        float yaw = MathF.Atan2(-way.Z, way.X);
        float rise = high.Y - low.Y;
        Surface surface = Kind is DeckKind.Boards or DeckKind.Flight or DeckKind.Loose or DeckKind.Trestle ? Surface.Wood : Kind == DeckKind.Torn ? Surface.Grass : Surface.Stone;
        yield return new Solid
        {
            Middle = new Vector2(middle.X, middle.Z),
            Half = new Vector2(Length * 0.5f, Width * 0.5f),
            Yaw = yaw,
            Bottom = low.Y - Depth,
            Top = low.Y,
            Peak = rise,
            Shape = rise > 0.01f ? SolidTop.Ramp : SolidTop.Flat,
            Surface = surface,
            IsRound = Kind == DeckKind.Landing
        };

        foreach (int side in HasKerb ? new[] { -1, 1 } : [])
        {
            Vector3 kerb = middle + (Heading.Right(Yaw) * side * (Width + Kerb) * 0.5f);
            yield return new Solid
            {
                Middle = new Vector2(kerb.X, kerb.Z),
                Half = new Vector2(Length * 0.5f, Kerb * 0.5f),
                Yaw = yaw,
                Bottom = low.Y - Depth,
                Top = low.Y + KerbHeight,
                Peak = rise,
                Shape = rise > 0.01f ? SolidTop.Ramp : SolidTop.Flat,
                Surface = surface
            };
        }

        foreach ((bool has, int side) in new[] { (HasLeftRail, -1), (HasRightRail, 1) })
        {
            if (!has)
            {
                continue;
            }

            Vector3 rail = middle + (Heading.Right(Yaw) * side * ((Width * 0.5f) - 0.06f));
            yield return new Solid
            {
                Middle = new Vector2(rail.X, rail.Z),
                Half = new Vector2(Length * 0.5f, 0.06f),
                Yaw = yaw,
                Bottom = low.Y,
                Top = low.Y + 0.95f,
                Peak = rise,
                Shape = rise > 0.01f ? SolidTop.Ramp : SolidTop.Flat,
                Surface = surface,
                IsLow = true
            };
        }
    }
}
