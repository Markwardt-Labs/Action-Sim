namespace Markwardt.LingeringSky;

/// <summary>
/// Lullmere as it was drawn on its map, in meters: X runs east and Z south, with the middle of the map's lower half at zero.
/// Outlines and lanes are lists of pairs of X and Z.
/// </summary>
internal sealed class TownMap
{
    /// <summary>The outline of the land the town stands on, as pairs of X and Z.</summary>
    public IReadOnlyList<Vector2> Shore { get; } = Pairs(
    [
        -210, 50, -192.25f, 45.25f, -185, 42, -178.25f, 36.25f, -170.25f, 27, -161.75f, 21.75f, -154, 19, -144.75f, 18, -137, 19.75f, -123.5f, 25.75f, -111, 34.25f, -107, 35.5f,
        -102.75f, 35.25f, -93.75f, 31.5f, -86.25f, 29.5f, -80.25f, 30.25f, -69.75f, 33.25f, -65, 33.5f, -60, 32.5f, -48.25f, 28, -42, 26.5f, -36.5f, 27.25f, -28.25f, 30.5f,
        -24, 30.25f, -19.5f, 26.5f, -14, 19.75f, -4, 12, 1, 10.25f, 9.25f, 10.5f, 17.75f, 12.5f, 29.25f, 18.75f, 31.5f, 19.5f, 34.75f, 19.5f, 39, 18.25f, 44.75f, 14.5f,
        47.75f, 11.25f, 51.25f, 5, 53, -2.5f, 53, -5.25f, 50.5f, -15.25f, 49.75f, -21.25f, 51.25f, -26.25f, 57.75f, -36, 59, -40, 58.25f, -47.75f, 55.5f, -57.75f, 55.5f, -62.5f,
        57.5f, -68.25f, 62.75f, -76.25f, 64.75f, -80.5f, 65.25f, -85, 62.75f, -100, 63, -105, 65.5f, -111.5f, 72.25f, -122.5f, 74, -127.5f, 74.25f, -134.25f, 72.25f, -146.5f,
        72.5f, -152.5f, 74.75f, -162.25f, 82.5f, -185, -215, -190
    ]);

    /// <summary>The outline of the land across the inlet, where the Halt is.</summary>
    public IReadOnlyList<Vector2> FarShore { get; } = Pairs(
    [
        100, -185, 94.25f, -165, 92, -152.5f, 92.5f, -144.25f, 95.5f, -130.5f, 95.5f, -125, 93.75f, -120, 85.75f, -107.5f, 83.75f, -100.75f, 84.75f, -93.5f, 87.75f, -82.5f,
        88, -77.5f, 86.75f, -73, 80.5f, -61.75f, 79.5f, -57.5f, 80.25f, -51.5f, 85, -37.5f, 84.5f, -31.5f, 80.5f, -18, 80.75f, -13.5f, 82.5f, -7.75f, 85.25f, -2.25f, 91, 5.25f,
        94.5f, 8.75f, 98.5f, 12, 106, 16.5f, 113.75f, 18.25f, 119, 18.25f, 129.25f, 16.5f, 135.75f, 14.5f, 142, 11.75f, 149.25f, 7.25f, 154, 2.75f, 156.25f, -1,
        160.25f, -11.25f, 163, -15, 166.75f, -18.5f, 176, -24.5f, 185, -27.5f, 189.25f, -28, 203.75f, -26.75f, 215, -25, 215, -190
    ]);

    /// <summary>The outline of the islet that nobody goes to.</summary>
    public IReadOnlyList<Vector2> Islet { get; } = Pairs(
    [
        33, 68, 35.5f, 65.75f, 42, 64, 45, 64, 49.75f, 65.5f, 52.75f, 67.5f, 53.5f, 69.5f, 53, 72, 51.5f, 74.75f, 48.5f, 76.5f, 44, 77.5f, 40.5f, 77.5f, 37, 75.75f,
        33.25f, 70.5f, 33, 68.5f
    ]);

    /// <summary>The lowest contour of the Rise.</summary>
    public IReadOnlyList<Vector2> FirstContour { get; } = Pairs(
    [
        -0.75f, -86, 1.5f, -76, 1.75f, -67.75f, 0, -57, -3.5f, -50.25f, -12, -43.25f, -23.75f, -37.75f, -36.5f, -33.75f, -48, -32, -59.25f, -32.75f, -81, -36.75f,
        -106.25f, -39.75f, -126.25f, -45, -136.5f, -48.75f, -145.5f, -54, -152.25f, -61, -158.25f, -72, -161.25f, -86, -159.25f, -97.25f, -153.75f, -108.75f, -145, -120.75f,
        -133.5f, -131.5f, -124.5f, -137.25f, -114.5f, -141.25f, -103.5f, -144, -91.75f, -145.25f, -78.5f, -144.5f, -71, -142.25f, -64, -139.25f, -43, -127, -9.25f, -98.25f,
        -1.75f, -88.25f
    ]);

    /// <summary>The second contour of the Rise.</summary>
    public IReadOnlyList<Vector2> SecondContour { get; } = Pairs(
    [
        -16, -86, -14.25f, -73.5f, -15.5f, -64.75f, -19, -57.5f, -26, -52, -35.5f, -47.75f, -55, -43.25f, -101.5f, -48.5f, -125.75f, -56, -132.75f, -60.25f, -137.75f, -66,
        -142.25f, -74.75f, -144.5f, -86, -143, -95, -139, -104.25f, -131, -115.5f, -125, -121.25f, -116, -127.5f, -108.25f, -130.75f, -92, -133.5f, -77, -132.25f,
        -67.5f, -128.25f, -55.5f, -121.25f, -42.75f, -112.5f, -26.25f, -98.75f, -21.5f, -94.25f, -16.75f, -87.75f
    ]);

    /// <summary>The third contour of the Rise.</summary>
    public IReadOnlyList<Vector2> ThirdContour { get; } = Pairs(
    [
        -31, -86, -29.75f, -76.5f, -31.5f, -68.25f, -34, -64.25f, -42.75f, -58.5f, -61.25f, -53.75f, -98.5f, -57.25f, -115, -63, -120.25f, -66.5f, -125.5f, -73.25f,
        -127.75f, -79, -128.75f, -86, -128, -93, -124.5f, -101.25f, -121.25f, -106.25f, -114.75f, -113.25f, -103.5f, -120, -91.25f, -122.25f, -79.5f, -121.5f, -71, -118,
        -49.75f, -104.5f, -36.5f, -93.5f, -31.5f, -87.25f
    ]);

    /// <summary>The fourth contour of the Rise.</summary>
    public IReadOnlyList<Vector2> FourthContour { get; } = Pairs(
    [
        -45.25f, -86, -45, -77, -48, -70.75f, -55.5f, -66.25f, -67.25f, -63.5f, -92.5f, -65.25f, -102, -68.25f, -107.75f, -71.5f, -111.75f, -76.25f, -114.25f, -86,
        -112.25f, -95.75f, -106.75f, -103.75f, -98.25f, -109.75f, -89.75f, -111.5f, -82, -111.25f, -73, -107.75f, -51, -93, -45.75f, -87
    ]);

    /// <summary>The highest contour of the Rise.</summary>
    public IReadOnlyList<Vector2> FifthContour { get; } = Pairs(
    [
        -60, -86, -60, -80.75f, -62.25f, -76.75f, -73.25f, -73, -87.75f, -73.75f, -92, -75, -98, -79.25f, -100.25f, -86, -99.25f, -91.75f, -96, -96.5f, -92.25f, -99.5f,
        -88.25f, -100.75f, -82.25f, -100.75f, -78, -99.5f, -68.5f, -94, -60.25f, -86.5f
    ]);

    /// <summary>The outline of the Crook.</summary>
    public IReadOnlyList<Vector2> Crook { get; } = Pairs(
    [
        -50, -37, -47.25f, -38, -37.75f, -36.25f, -33.75f, -35, -29, -32.25f, -25.5f, -29, -23.25f, -25.5f, -21.75f, -21.25f, -22, -17.5f, -24.25f, -16.25f, -32, -17,
        -36.75f, -18.75f, -43, -22.75f, -47, -27, -48.75f, -30, -50.25f, -34.75f, -50.25f, -36.5f
    ]);

    /// <summary>The Thread, from the mist down to the mere.</summary>
    public IReadOnlyList<Vector2> Stream { get; } = Pairs(
    [
        -2, -182.5f, 2.5f, -165.25f, 3, -157.5f, 1.75f, -152.5f, -5.5f, -138.25f, -6, -135, -5.5f, -130.25f, -0.75f, -117.25f, 0, -112.5f, -1, -108, -7, -97, -8, -92.5f,
        -7.5f, -87.75f, -2.75f, -73, -2.5f, -68.5f, -3.75f, -64, -8.5f, -52.75f, -8.5f, -50, -7.25f, -46, -0.25f, -36, 1.5f, -32, 2.5f, -25.5f, 2.25f, -17.25f, 3, -12.5f,
        5.75f, -2.5f, 11.5f, 14
    ]);

    /// <summary>Long Lane, from the Landing up to the mill.</summary>
    public IReadOnlyList<Vector2> LongLane { get; } = Pairs(
    [
        18, 11, 13.5f, 3.75f, 9.5f, 0, 4, -1.5f, -6, -2.5f, -15.75f, -7.5f, -21.75f, -12.75f, -23, -15.5f, -24.5f, -21.25f, -26.5f, -24.5f, -29, -26.25f, -37.25f, -29, -41, -31,
        -49, -37.5f, -51, -41, -51.25f, -44, -48.75f, -52.5f, -48.75f, -54.5f, -49.25f, -56.5f, -51.75f, -60.25f, -56.25f, -64.5f, -61, -67.5f, -65.5f, -68.5f, -70.5f, -68.75f,
        -74.75f, -70, -78.5f, -73.75f, -80.25f, -77, -81.75f, -80.5f, -82.5f, -86, -82, -88.25f, -80, -92.75f, -76.5f, -98.5f
    ]);

    /// <summary>Low Street, along the shore.</summary>
    public IReadOnlyList<Vector2> LowStreet { get; } = Pairs(
    [
        40.5f, 15, 19.5f, 9.25f, 10.25f, 7.5f, 2.25f, 7.25f, -3.5f, 8.75f, -10.25f, 12, -17.5f, 16.5f, -22.75f, 21.5f, -26.5f, 23.75f, -28.5f, 24.25f, -31.5f, 24, -40, 21.5f,
        -42.5f, 21.5f, -46.5f, 22.25f, -58.75f, 26.25f, -63.5f, 27, -66.5f, 27, -73, 26, -82.25f, 24, -87, 24, -101.25f, 28, -107, 28.5f, -111, 27.5f, -122.25f, 20.75f,
        -135.25f, 14.75f, -141.25f, 12.75f, -145.5f, 12, -148.5f, 12, -157, 13.75f, -166.25f, 18.25f, -173.25f, 24.75f, -179, 31.5f
    ]);

    /// <summary>The path to the reeds.</summary>
    public IReadOnlyList<Vector2> ReedPath { get; } = Pairs(
    [
        -125, 19.5f, -137.5f, 14, -142.5f, 12.5f, -148.5f, 12, -154.25f, 13, -161.25f, 15.5f, -166.25f, 18.25f, -173.25f, 24.75f, -179, 31.5f
    ]);

    /// <summary>Threadside, along the stream.</summary>
    public IReadOnlyList<Vector2> Threadside { get; } = Pairs(
    [
        12.2f, 2, 10.6f, -5, 9, -27, 8, -32, 7, -34.5f, 0, -46, -1, -50, -0.5f, -54.25f, 4.25f, -65.5f, 5, -68.5f, 4.75f, -73, 0, -86.5f, -0.5f, -91, 1, -96.75f, 5.5f, -105.5f, 7, -111.5f,
        6, -117.75f, 2.25f, -127.25f, 1.5f, -130.25f, 1.5f, -133.5f, 2.25f, -136.5f, 4.5f, -141, 8.5f, -147, 10.75f, -151.5f, 11.5f, -155, 11.5f, -158.75f, 10.25f, -167.75f,
        6.5f, -182.5f
    ]);

    /// <summary>Over Lane, over the shoulder of the Rise and into the mist.</summary>
    public IReadOnlyList<Vector2> OverLane { get; } = Pairs(
    [
        -75.5f, -70.5f, -84.75f, -66.5f, -95, -63.5f, -99.25f, -63.75f, -111.25f, -69.5f, -115.5f, -70, -118.5f, -69.5f, -133.75f, -61.5f, -137, -61, -141.75f, -61.5f,
        -151.75f, -65.5f, -160, -67.5f, -164.75f, -67, -175.75f, -63, -180.75f, -62, -188.5f, -62.5f, -210, -67.5f
    ]);

    /// <summary>The lane behind the Backs.</summary>
    public IReadOnlyList<Vector2> BackLane { get; } = Pairs(
    [
        -51, -41, -63.25f, -37.25f, -66.75f, -35.25f, -68.75f, -32.75f, -70.75f, -20.5f, -72.75f, -17.5f, -85.5f, -10.5f, -88, -8, -89, -4.75f, -89, -2.25f, -87.25f, 7,
        -85.5f, 24
    ]);

    /// <summary>The lane from Long Lane to the stream.</summary>
    public IReadOnlyList<Vector2> MillLane { get; } = Pairs(
    [
        -49, -55.5f, -40.5f, -57, -35.25f, -58.5f, -32, -60, -25, -67.25f, -21, -70, -16, -71.6f
    ]);

    /// <summary>The lane from the mill to the orchard.</summary>
    public IReadOnlyList<Vector2> OrchardLane { get; } = Pairs(
    [
        -76.5f, -98.5f, -65.5f, -107, -60, -109.5f, -54.5f, -109.75f, -44.25f, -107.75f, -38.5f, -108.25f, -34.5f, -110.25f, -26.75f, -115.25f, -22.5f, -117.25f,
        -19.5f, -117.75f, -12.25f, -117.75f, 1.5f, -116, 6.4f, -115.4f
    ]);

    /// <summary>The lane from the Crook to the wash house.</summary>
    public IReadOnlyList<Vector2> WashLane { get; } = Pairs(
    [
        -26.5f, -24.5f, -20.5f, -31.5f, -16.25f, -34.25f, -13.75f, -34.75f, -6.75f, -34.5f, 8, -32
    ]);

    /// <summary>The Stair, from Low Street up to the Crook.</summary>
    public IReadOnlyList<Vector2> Stair { get; } = Pairs(
    [
        -42.5f, 21.5f, -39.5f, 10.5f, -45, 1, -40, -9, -40, -21
    ]);

    /// <summary>The edge of the quay at the Landing.</summary>
    public IReadOnlyList<Vector2> Quay { get; } = Pairs(
    [
        0, 11, 8.5f, 11.25f, 16.5f, 12.5f, 21.25f, 14.5f, 28.25f, 18.75f, 32.5f, 20, 36.5f, 19.25f, 44, 14.5f
    ]);

    /// <summary>The Long Walk over the inlet.</summary>
    public IReadOnlyList<Vector2> LongWalk { get; } = Pairs(
    [
        46.25f, 13, 48.75f, 12.5f, 54.5f, 10.5f, 56.75f, 8.5f, 60.5f, 3.5f, 63, 1.5f, 65.25f, 0.75f, 73, 0.5f, 75.25f, -0.25f, 78, -1.5f, 85, -6
    ]);

    /// <summary>The rails, out over the mere and into the mist.</summary>
    public IReadOnlyList<Vector2> Rails { get; } = Pairs(
    [
        85, -15.6f, 93.4f, -13.7f, 132.9f, -4.7f, 140, -2.6f, 147.25f, 0, 153.5f, 3.6f, 159.5f, 8.3f, 167, 15.25f, 173.75f, 23.25f, 178.75f, 30, 186.25f, 42.5f, 191.75f, 53.75f,
        194.75f, 61.25f, 203.25f, 87.25f, 210, 110, 217, 140, 223, 175
    ]);

    /// <summary>The plots of the houses.</summary>
    public IReadOnlyList<HousePlot> Houses { get; } =
    [
        new(new Vector2(18.25f, 0), 2.304f, new Vector2(4.5f, 3.12f), 0, -1, HouseUse.Ferry, null),
        new(new Vector2(-1.25f, -9), 3.107f, new Vector2(4.62f, 2.75f), 1, -1, HouseUse.Home, new Rect2(1.75f, 1.75f, 3.75f, 2.75f)),
        new(new Vector2(-10.75f, 2.25f), 2.793f, new Vector2(3.5f, 2.75f), 2, 1, HouseUse.Home, null),
        new(new Vector2(-11.5f, -11.75f), 2.531f, new Vector2(3.5f, 2.75f), 2, -1, HouseUse.Home, new Rect2(1.25f, 1.75f, 2.75f, 2.75f)),
        new(new Vector2(-18.25f, -1.5f), 2.531f, new Vector2(3.38f, 2.88f), 3, 1, HouseUse.Home, null),
        new(new Vector2(-28.75f, -13.75f), 1.885f, new Vector2(5.12f, 3.25f), 1, 1, HouseUse.Bakery, null),
        new(new Vector2(-18.5f, -22.25f), 1.920f, new Vector2(4.12f, 2.38f), 4, -1, HouseUse.Home, null),
        new(new Vector2(-31.5f, -35.75f), 2.985f, new Vector2(3.38f, 3.12f), 5, -1, HouseUse.Post, null),
        new(new Vector2(-45, -25), 2.548f, new Vector2(4.25f, 2.62f), 4, -1, HouseUse.Lodging, null),
        new(new Vector2(-41.75f, -40.5f), 2.496f, new Vector2(3.88f, 3.25f), 5, -1, HouseUse.TeaRoom, null),
        new(new Vector2(-57, -49.25f), 1.396f, new Vector2(3.25f, 2.5f), 2, 1, HouseUse.Home, new Rect2(1.25f, 1.5f, 2.75f, 2.5f)),
        new(new Vector2(-55.5f, -72.25f), 2.705f, new Vector2(5, 2.75f), 0, 1, HouseUse.Home, null),
        new(new Vector2(-63.25f, -59.5f), 2.618f, new Vector2(5, 3.12f), 1, 1, HouseUse.Home, null),
        new(new Vector2(-22, 13.25f), -2.304f, new Vector2(4.62f, 3.25f), 0, -1, HouseUse.NetLoft, null),
        new(new Vector2(-52, 16), -2.967f, new Vector2(3.62f, 2.5f), 1, -1, HouseUse.Home, new Rect2(1.25f, 1.5f, 3, 2.5f)),
        new(new Vector2(-65.75f, 19.5f), 3.107f, new Vector2(4.25f, 3.25f), 0, -1, HouseUse.Home, null),
        new(new Vector2(-95.75f, 18), -2.880f, new Vector2(5.12f, 2.88f), 2, -1, HouseUse.Home, null),
        new(new Vector2(-108.25f, 21), 2.653f, new Vector2(3.88f, 2.75f), 3, -1, HouseUse.Home, new Rect2(1.5f, 1.75f, 3, 2.75f)),
        new(new Vector2(-145.25f, 5), -3.124f, new Vector2(5, 3), 3, -1, HouseUse.Home, null),
        new(new Vector2(-34.5f, 4.5f), 2.077f, new Vector2(4.88f, 2.88f), 2, -1, HouseUse.Home, null),
        new(new Vector2(-50, 7.5f), 2.059f, new Vector2(3.88f, 2.5f), 3, 1, HouseUse.Home, null),
        new(new Vector2(-47.5f, -14.25f), 1.728f, new Vector2(3.88f, 2.38f), 2, 1, HouseUse.Home, null),
        new(new Vector2(16, -18.25f), 1.396f, new Vector2(4.12f, 2.5f), 5, -1, HouseUse.Home, null),
        new(new Vector2(14.5f, -29), 1.763f, new Vector2(4.88f, 2.62f), 4, -1, HouseUse.Home, new Rect2(1.75f, 1.5f, 4, 2.75f)),
        new(new Vector2(8.25f, -47.25f), 2.025f, new Vector2(4.25f, 2.62f), 6, -1, HouseUse.Home, null),
        new(new Vector2(11.5f, -63.5f), 1.152f, new Vector2(4.12f, 2.75f), 3, -1, HouseUse.Home, new Rect2(1.5f, 1.75f, 3.25f, 2.75f)),
        new(new Vector2(9.5f, -78), 1.885f, new Vector2(4, 3), 5, -1, HouseUse.Home, null),
        new(new Vector2(5.75f, -92), 1.326f, new Vector2(4, 2.5f), 5, -1, HouseUse.Home, null),
        new(new Vector2(13.25f, -104.75f), 1.274f, new Vector2(4.12f, 2.5f), 4, -1, HouseUse.Home, new Rect2(1.5f, 1.5f, 3.25f, 2.5f)),
        new(new Vector2(-12, -41.75f), 0.105f, new Vector2(3.25f, 3), 5, 1, HouseUse.Home, null),
        new(new Vector2(-4, -26.75f), -0.175f, new Vector2(5.25f, 2.5f), 4, -1, HouseUse.WashHouse, new Rect2(1.75f, 1.5f, 4.25f, 2.5f)),
        new(new Vector2(-67.75f, -42.75f), -2.601f, new Vector2(4.5f, 3.12f), 2, -1, HouseUse.Home, null),
        new(new Vector2(-76.25f, -30), -1.710f, new Vector2(4.12f, 2.5f), 6, -1, HouseUse.Home, new Rect2(1.5f, 1.5f, 3.25f, 2.5f)),
        new(new Vector2(-63.75f, -28.5f), -1.780f, new Vector2(3.75f, 3.25f), 1, 1, HouseUse.Home, null),
        new(new Vector2(-66.75f, -13.75f), -2.321f, new Vector2(4.38f, 3.12f), 5, 1, HouseUse.Home, null),
        new(new Vector2(-80.75f, -5), -1.990f, new Vector2(4.62f, 3.25f), 1, 1, HouseUse.Home, null),
        new(new Vector2(-37.25f, -63.75f), 0.297f, new Vector2(5, 2.38f), 3, 1, HouseUse.Home, null),
        new(new Vector2(-17.5f, -64.5f), 0.489f, new Vector2(3.5f, 3), 4, -1, HouseUse.Home, new Rect2(1.25f, 1.75f, 2.75f, 3)),
        new(new Vector2(-101.75f, -74.5f), 2.566f, new Vector2(4.88f, 2.88f), 4, -1, HouseUse.Home, new Rect2(1.75f, 1.75f, 4, 3)),
        new(new Vector2(-64.25f, 35.25f), -1.414f, new Vector2(4.12f, 2.5f), 3, -1, HouseUse.Home, null),
        new(new Vector2(-67, 60), -1.047f, new Vector2(3.5f, 2.38f), 2, -1, HouseUse.Home, null),
        new(new Vector2(-33.5f, 32.75f), -1.518f, new Vector2(4.12f, 2.38f), 5, -1, HouseUse.Home, null),
        new(new Vector2(-21.25f, 31.5f), -1.588f, new Vector2(3.75f, 2.62f), 1, 1, HouseUse.Home, new Rect2(1.25f, 1.5f, 3, 2.75f)),
        new(new Vector2(-20, 41.75f), -1.728f, new Vector2(4, 2.75f), 0, 1, HouseUse.Home, new Rect2(1.5f, 1.75f, 3.25f, 2.75f)),
        new(new Vector2(-33.5f, 64), -1.292f, new Vector2(3.38f, 2.75f), 1, -1, HouseUse.Home, null),
        new(new Vector2(-50.5f, 36.5f), -0.140f, new Vector2(3.62f, 2.5f), 0, 1, HouseUse.Home, new Rect2(1.25f, 1.5f, 3, 2.5f)),
        new(new Vector2(-44.25f, 48.75f), 0.087f, new Vector2(3, 2.75f), 4, -1, HouseUse.Home, new Rect2(1, 1.75f, 2.5f, 2.75f)),
        new(new Vector2(-54.5f, 50.5f), -0.436f, new Vector2(3.25f, 2.88f), 3, 1, HouseUse.Home, null),
        new(new Vector2(-48.75f, 62.75f), 0.035f, new Vector2(3.5f, 2.38f), 4, -1, HouseUse.Home, new Rect2(1.25f, 1.5f, 2.75f, 2.25f)),
        new(new Vector2(-6.5f, 56), 0.942f, new Vector2(3, 2.62f), 4, -1, HouseUse.Home, null),
        new(new Vector2(-3.75f, 34.5f), -1.361f, new Vector2(3.25f, 2.62f), 1, 1, HouseUse.Home, null),
        new(new Vector2(-56.75f, 73.25f), -0.628f, new Vector2(3.25f, 2.5f), 1, -1, HouseUse.Home, null),
        new(new Vector2(-45.75f, 78.25f), 0.105f, new Vector2(3.25f, 2.62f), 6, -1, HouseUse.Chandlery, null)
    ];

    /// <summary>The trees: X, Z, the radius of the crown and which of five tints it has.</summary>
    public IReadOnlyList<Vector4> Trees { get; } = Quads(
    [
        -60.5f, -159, 2.5f, 3, -54.25f, -157.5f, 2, 0, -46.75f, -157, 2.25f, 0, -40.25f, -157.5f, 2.75f, 1, -32, -158.25f, 2.25f, 1, -26, -159.75f, 2, 2,
        -19.25f, -162.5f, 2.75f, 2, -7, -160.75f, 2.5f, 2, -59, -152.75f, 2, 3, -51, -152.75f, 2.5f, 3, -45.5f, -149.75f, 2.75f, 1, -39, -152, 2.75f, 0, -32.5f, -151.75f, 2, 4,
        -25.25f, -153.5f, 2.5f, 1, -18.5f, -154.25f, 2.75f, 2, -5.5f, -154.5f, 2.25f, 0, -58.25f, -146.5f, 2.25f, 3, -51.75f, -146.5f, 2.5f, 3, -38.25f, -143.5f, 2.25f, 4,
        -30.75f, -147, 2.5f, 4, -24.5f, -148.25f, 2.25f, 2, -16.75f, -147.25f, 2.75f, 1, -10.25f, -148.25f, 2, 4, -51, -138.25f, 2.5f, 2, -43, -136.5f, 2.5f, 3,
        -34.75f, -137.75f, 2.25f, 4, -30.75f, -138.75f, 2.25f, 0, -15.25f, -141.75f, 2, 0, -8.75f, -142.75f, 2.25f, 3, -54.5f, -134, 2, 0, -49.25f, -133, 2, 3,
        -35.75f, -130, 2.5f, 3, -27.75f, -132.75f, 2.75f, 2, -21.5f, -133.25f, 2.25f, 2, -13.25f, -135.5f, 2.25f, 3, -46, -124.5f, 2.5f, 3, -41.5f, -123.25f, 2.25f, 2,
        -33.75f, -124.75f, 2.5f, 4, -28, -124.25f, 2.25f, 0, -52.75f, -118.5f, 2.75f, 2, -38.25f, -118.25f, 2, 0, -30.75f, -118.75f, 2.5f, 0, 182, -131, 2.5f, 4,
        46.75f, 5.25f, 3.5f, 1, 178.25f, -43.25f, 2, 1, -183.5f, -119.25f, 2.25f, 4, 40.5f, -85.25f, 2.5f, 0, 146.5f, -97.5f, 2, 4, -158.25f, -43.5f, 2, 0,
        -137.75f, -160.5f, 2.75f, 2, 199, -161.75f, 2.5f, 1, 152.75f, -153.25f, 2.75f, 3, 25.5f, -161.5f, 3, 4, 111, -125.75f, 1.75f, 1, 35.5f, -141, 2, 3,
        123.75f, -74.25f, 2.75f, 1, 185.5f, -92.25f, 2, 3, -181.5f, -91.75f, 2.25f, 3, -166.25f, -16.75f, 3, 0, -175.25f, -69.5f, 2.5f, 1, -158, -37.5f, 2.25f, 4,
        -116, -22.5f, 2, 3, -178.75f, -156.5f, 2.25f, 2, 59, -100.25f, 2.75f, 3, 132.5f, -109.25f, 3.25f, 0, 171, -47.25f, 3.5f, 1, -170, -18.75f, 3, 2,
        -154.5f, -1.5f, 2.25f, 1, -11, -168.75f, 2.5f, 2, -158, -26.5f, 2.75f, 1, -140.75f, -34.25f, 2, 2, 30, -123.5f, 3.25f, 2, -174, -139, 2.75f, 2,
        101.25f, -154.5f, 3.25f, 3, 197.25f, -104.5f, 2.5f, 2, -161, -18.25f, 2, 4, 95, -106.25f, 2, 1, 180.5f, -31.25f, 3.25f, 0, -155.75f, -103.5f, 3.25f, 0,
        -95, -159.75f, 3.25f, 4, 17.75f, -148.75f, 3.25f, 1, -159.25f, -62, 3.5f, 0, 66, -146.75f, 2, 4, -159.25f, -147, 3, 3, 24.5f, -148, 2.25f, 0,
        183.75f, -168.75f, 3.25f, 3, 68.25f, -158.5f, 3.5f, 1, -129.75f, -145, 2.5f, 0, -191, -112.75f, 2.75f, 1, 105.5f, -126, 2.5f, 1, 196.25f, -97.5f, 3.25f, 1,
        -194.5f, -75.25f, 1.75f, 1, -18.5f, -100.5f, 2.25f, 3, 173.75f, -39.5f, 3.5f, 4, -4.5f, -167.25f, 2.5f, 3, -87.25f, -166, 3.25f, 3, 45, -162.25f, 2.25f, 1,
        -78.25f, -166.75f, 2.75f, 0, 97.25f, -141.75f, 2.75f, 4, 152.75f, -142.5f, 3.5f, 0, 53.5f, -174.25f, 2, 4, 27.5f, -163.75f, 2.75f, 3, -88, -86.5f, 3.25f, 1,
        33.25f, -95.25f, 2, 4, -159, -104.5f, 2, 2, 67.25f, -149.5f, 3, 0, -129.5f, -12, 2.25f, 3, 182.5f, -43.5f, 3, 2, 173, -46.25f, 3, 3, -199, -122, 3.25f, 1,
        109.75f, -108.25f, 2.75f, 2, -180, -23.75f, 2.25f, 4, 142.75f, -68.75f, 3.25f, 2, 166.5f, -159.25f, 2.5f, 2, 199, -69.5f, 3, 3, -92.75f, -15.5f, 1.75f, 3,
        -177.5f, -160.75f, 3, 2, 145.25f, -93.25f, 2.75f, 1, -178, -80.25f, 2, 2, 92.25f, -51.25f, 2.25f, 2, 170.5f, -47.5f, 1.75f, 4, -123.25f, -168.25f, 2.25f, 1,
        -121.25f, 7.5f, 2.75f, 1, 98.75f, -59.25f, 3, 4, -37, -143.5f, 3, 4, 15, -170.25f, 3, 1, 44.5f, -133.75f, 3.25f, 3, 194.75f, -130.25f, 2.75f, 1, -8.25f, -163.25f, 3, 3,
        104.75f, -76.5f, 2.5f, 3, 45.75f, -64.25f, 2, 0, -178.5f, -19, 1.75f, 1, -95.5f, -171.75f, 2.75f, 0, -130.75f, -142.5f, 3, 1, -191, -114.75f, 3.25f, 4,
        22.75f, -82.5f, 3.5f, 3, -194.75f, -145.25f, 2.75f, 3, 158.5f, -56.75f, 1.75f, 1, -172.5f, -26, 2.5f, 2, 169.75f, -54.25f, 2.25f, 1, 183, -63.25f, 2.75f, 0,
        -124.75f, -15.75f, 2, 0, -186.25f, -15.5f, 2, 3, 160.5f, -26.5f, 2, 3, 69.75f, -161.75f, 2.25f, 0, 174.25f, -42, 2.75f, 2, 174, -111, 2.5f, 4,
        -46.25f, -68.75f, 1.75f, 4, 166, -139, 2.5f, 4, 50.75f, -85.25f, 1.75f, 4, 146, -168.25f, 2.5f, 2, 130, -145.5f, 1.75f, 3, 121.25f, -56.5f, 2, 2,
        -132.75f, -141.25f, 2.5f, 1, -161.5f, -174, 3.5f, 3, -122.75f, -107.75f, 3.25f, 4, 140.75f, -117, 3, 1, 163.25f, -166.75f, 2.25f, 3, -147.25f, -18.75f, 2.75f, 0,
        -188, -137.5f, 2.75f, 4, -64.25f, -174.75f, 1.75f, 0, 56.5f, -81.25f, 1.75f, 2, -118.75f, -51.75f, 1.75f, 2, 137.75f, -66, 3, 0, 187.25f, -163.25f, 1.75f, 2,
        141, -143, 2, 0, -103.75f, -164.25f, 2.25f, 2, 109.75f, -48.5f, 1.75f, 2, -137.25f, -121.75f, 2.5f, 0, 117, -117, 2.75f, 0, 199.75f, -165.75f, 2, 1,
        -160.75f, -129, 3, 0, 156.25f, -25.25f, 3, 1, 190.25f, -108.5f, 3.25f, 1, 183, -91.25f, 2.5f, 1, -183.75f, -74.25f, 2.75f, 4, 103.75f, -107.75f, 3, 1,
        -14.5f, -151.25f, 2, 2, 189.75f, -54, 3, 4, -150.75f, -125, 2.75f, 0, -99.5f, -112, 3.25f, 0, -4.25f, -156, 3, 1, 21.5f, -126.5f, 2.5f, 0, -186, -90.75f, 3.5f, 0,
        -129.5f, -43.75f, 2, 4, 103.25f, -45.75f, 3, 3, -136.75f, -69, 2.75f, 4, -163, -146, 2, 0, -154.5f, -147, 2.75f, 4, 121.5f, -174.75f, 2, 1, -97, -40, 2, 1,
        26.75f, -67.25f, 3.5f, 1, 134.25f, -99, 3.25f, 2, 175, -133.25f, 2, 1, 164.5f, -156.75f, 3.25f, 0, 67.5f, -130, 2, 1, -47.25f, -139.75f, 1.75f, 1, -120, -99.25f, 2, 0,
        -182.5f, -77.25f, 2, 0, 173.5f, -162.25f, 2.25f, 4, -119.75f, -14, 2.25f, 2, -169.75f, -57.5f, 2, 2, 146.25f, -73, 2.25f, 0, 122.5f, -95.25f, 3.25f, 2,
        -63.75f, -129.5f, 1.75f, 2, -197, -23.25f, 2.25f, 2, 38, -28.25f, 1.75f, 4, -180.25f, -80, 3.5f, 1, 127.75f, -88.75f, 3.25f, 2, 151.5f, -19.5f, 2, 2,
        174, -69.5f, 2.5f, 0, -146.75f, -112.75f, 3, 4, -75, -171, 2, 3, 63.25f, -155, 2, 0, 162.5f, -59, 2.25f, 4, -130.5f, -26.25f, 1.75f, 2, 135, -166.25f, 3, 2,
        -120.25f, -111.5f, 1.75f, 3, 128, -56.75f, 3.25f, 4, -130.5f, -113.75f, 2, 3, 139.75f, -65, 2.5f, 2, 44.75f, -102.25f, 3.25f, 4, -163.25f, -73, 1.75f, 4,
        191, -135.75f, 2.25f, 3, -146.75f, -113, 2.25f, 1, 49.75f, -54, 3.5f, 4, 185.75f, -163, 3.25f, 3, -98.75f, -10.25f, 2.75f, 3, 59.75f, -174.25f, 3.5f, 0,
        108.5f, -59.25f, 2.75f, 0, 145.5f, -37.25f, 2, 2, -53.25f, -137, 3.5f, 4, 162.5f, -33.75f, 2.5f, 0, 42.5f, 69.5f, 3.25f, 3, 47.5f, 72.5f, 2, 0
    ]);

    /// <summary>The beds of the Backs: X, Z and yaw.</summary>
    public IReadOnlyList<Vector3> Gardens { get; } =
    [
        new(-60, -15, 0.209f), new(-61, 0, -0.244f), new(-75, 0, 0.070f), new(-66, 11, -0.087f), new(-96, 0, 0.140f), new(-99, 10.5f, -0.070f), new(20, -92.5f, -0.140f), new(21.5f, -82, 0.105f), new(25, 0, -0.838f)
    ];

    private static IReadOnlyList<Vector2> Pairs(float[] values)
    {
        Vector2[] pairs = new Vector2[values.Length / 2];

        for (int index = 0; index < pairs.Length; index++)
        {
            pairs[index] = new Vector2(values[index * 2], values[(index * 2) + 1]);
        }

        return pairs;
    }

    private static IReadOnlyList<Vector4> Quads(float[] values)
    {
        Vector4[] quads = new Vector4[values.Length / 4];

        for (int index = 0; index < quads.Length; index++)
        {
            quads[index] = new Vector4(values[index * 4], values[(index * 4) + 1], values[(index * 4) + 2], values[(index * 4) + 3]);
        }

        return quads;
    }
}
