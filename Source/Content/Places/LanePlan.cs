namespace Markwardt.LingeringSky;

/// <summary>A lane, as it is worn or paved into the ground.</summary>
/// <param name="Name">What it is called.</param>
/// <param name="Points">Its course, as X and Z.</param>
/// <param name="Width">Its width.</param>
/// <param name="Pavement">How much of it is cobbled, from a trodden path at zero to all of it at one.</param>
internal sealed record LanePlan(string Name, IReadOnlyList<Vector2> Points, float Width, float Pavement);
