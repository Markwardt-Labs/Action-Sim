namespace Markwardt.LingeringSky;

/// <summary>
/// How a body steps aside without turning away from what it faces, the same in every direction: it sinks and leans into the way,
/// pushes off with the foot that is behind, is off the ground for a moment and catches itself on the other one, low and leaning back.
/// </summary>
internal sealed class SideStep
{
    private readonly Vector3 left = new(0.13f, 0, 0.2f);
    private readonly Vector3 right = new(-0.15f, 0, -0.17f);
    private readonly float thrust = 17;
    private readonly float brake = 13;
    private readonly float square = 16;

    /// <summary>Gets the way of the body.</summary>
    /// <param name="aim">Where the step goes, as an angle to the left of where the body faces.</param>
    /// <param name="ticks">How long it takes.</param>
    /// <returns>The way.</returns>
    public Footwork Toward(float aim, int ticks)
    {
        Vector3 way = Heading.Forward(aim);
        bool isLeftAhead = way.Dot(left - right) > -0.02f;
        (Vector3 lead, Vector3 push) = isLeftAhead ? (left, right) : (right, left);

        return new Footwork(
            Beat(0, 0, -0.1f, 0, 0, 0),
            Beat(0.13f, 0.05f, -0.2f, 0.8f, 0.12f, -0.2f, true),
            Beat(0.34f, 0.04f, -0.07f, 1, 0.5f, -0.44f),
            Beat(0.56f, -0.1f, -0.2f, -0.6f, 0.42f, -0.18f),
            Beat(0.75f, -0.06f, -0.24f, -1, 0.29f, -0.05f, true),
            Beat(1, 0, -0.1f, 0, 0, 0));

        StanceBeat Beat(float share, float ahead, float height, float lean, float reach, float trail, bool isSliding = false)
        {
            Vector3 front = (lead * (1 - (MathF.Abs(reach) * 0.6f))) + (way * reach);
            Vector3 back = push + (way * trail);
            float tilt = lean > 0 ? thrust * lean : brake * lean;
            Vector3 chest = new((way.X * 14 * MathF.Abs(lean)) - square, (way.Z * tilt) + 7, -way.X * tilt);
            return new StanceBeat((int)MathF.Round(share * ticks), new Stance((way * ahead) + (Vector3.Up * height), new Vector3(chest.X * 1.2f, way.Z * tilt * 0.4f, way.X * tilt * -0.4f), chest, isLeftAhead ? front : back, isLeftAhead ? back : front, 6, 34), isSliding);
        }
    }
}
