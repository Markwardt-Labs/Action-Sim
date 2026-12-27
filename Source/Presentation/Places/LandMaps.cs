namespace Markwardt.LingeringSky;

/// <summary>The maps the land and the water of a place are painted by, four bytes for each cell.</summary>
/// <param name="Columns">How many cells the first two have along X.</param>
/// <param name="Rows">How many cells they have along Z.</param>
/// <param name="Cover">What is cobbled, trodden and wet, and the shade.</param>
/// <param name="Growth">Fallen leaves, dry grass and rock.</param>
/// <param name="Wide">How many cells the last one has along X.</param>
/// <param name="Tall">How many cells it has along Z.</param>
/// <param name="Shapes">What stands how high, for the water to mirror.</param>
internal sealed record LandMaps(int Columns, int Rows, byte[] Cover, byte[] Growth, int Wide, int Tall, byte[] Shapes);
