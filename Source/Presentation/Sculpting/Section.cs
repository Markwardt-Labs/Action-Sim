namespace Markwardt.LingeringSky;

/// <summary>The outline of something that keeps its shape along its length, such as a beam, a molding or the body of a carriage. Places around it are shares of its whole length, so that paint is not stretched at its corners.</summary>
internal sealed class Section
{
    /// <summary>Makes the outline of a box whose corners are cut off.</summary>
    /// <param name="halfX">Half its width.</param>
    /// <param name="halfY">Half its height.</param>
    /// <param name="bevel">How much is cut off each corner.</param>
    /// <returns>The outline.</returns>
    public static Section Box(float halfX, float halfY, float bevel)
        => new(
            new(halfX - bevel, -halfY), new(halfX, bevel - halfY), new(halfX, halfY - bevel), new(halfX - bevel, halfY),
            new(bevel - halfX, halfY), new(-halfX, halfY - bevel), new(-halfX, bevel - halfY), new(bevel - halfX, -halfY));

    /// <summary>Makes the outline of a molding that lies on a wall: broad where it touches it and narrower in front.</summary>
    /// <param name="halfX">Half its width.</param>
    /// <param name="halfY">Half its height.</param>
    /// <returns>The outline.</returns>
    public static Section Molding(float halfX, float halfY)
        => new(new(halfX, -halfY), new(halfX * 0.72f, halfY), new(halfX * -0.72f, halfY), new(-halfX, -halfY));

    /// <summary>Makes an outline between an ellipse and a box, as a loaf of bread has it.</summary>
    /// <param name="halfX">Half its width.</param>
    /// <param name="halfY">Half its height.</param>
    /// <param name="power">Two for an ellipse, and the more the closer to a box.</param>
    /// <param name="count">How many corners it has.</param>
    /// <returns>The outline, which begins at its lowest point.</returns>
    public static Section Loaf(float halfX, float halfY, float power, int count)
        => new([.. Enumerable.Range(0, count).Select(index =>
        {
            float angle = MathF.Tau * index / count;
            float across = MathF.Sin(angle);
            float up = -MathF.Cos(angle);
            float reach = MathF.Pow(MathF.Pow(MathF.Abs(across), power) + MathF.Pow(MathF.Abs(up), power), -1 / power);
            return new Vector2(across * reach * halfX, up * reach * halfY);
        })]);

    /// <summary>Makes an outline from its corners.</summary>
    /// <param name="corners">The corners in order. The way around begins and ends at the first of them.</param>
    public Section(params Vector2[] corners)
    {
        this.corners = corners;
        shares = new float[corners.Length + 1];
        outward = new Vector2[corners.Length];
        float area = 0;

        for (int index = 0; index < corners.Length; index++)
        {
            Vector2 next = corners[(index + 1) % corners.Length];
            shares[index + 1] = shares[index] + corners[index].DistanceTo(next);
            area += corners[index].Cross(next);
        }

        Length = shares[^1];

        for (int index = 0; index < corners.Length; index++)
        {
            Vector2 arriving = (corners[index] - corners[(index + corners.Length - 1) % corners.Length]).Normalized();
            Vector2 leaving = (corners[(index + 1) % corners.Length] - corners[index]).Normalized();
            Vector2 along = (arriving + leaving).Normalized();
            Vector2 away = new Vector2(along.Y, -along.X) * MathF.Sign(area);
            outward[index] = away / MathF.Max(along.Dot(leaving), 0.4f);
            shares[index] /= Length;
        }

        shares[^1] = 1;
    }

    private readonly Vector2[] corners;
    private readonly Vector2[] outward;
    private readonly float[] shares;

    /// <summary>How many corners it has.</summary>
    public int Count => corners.Length;

    /// <summary>How long it is all the way around.</summary>
    public float Length { get; }

    /// <summary>Gets how far around a corner is, so that the columns of a surface meet the corners.</summary>
    /// <param name="share">The number of the corner, as a share of how many there are.</param>
    /// <returns>The share of the way around.</returns>
    public float Column(float share)
    {
        float place = share * corners.Length;
        int from = Math.Clamp((int)(place + 0.001f), 0, corners.Length - 1);
        return Mathf.Lerp(shares[from], shares[from + 1], Math.Clamp(place - from, 0, 1));
    }

    /// <summary>Gets a place on the outline.</summary>
    /// <param name="turn">Where around it, as a share of its length that begins halfway around.</param>
    /// <param name="ease">How far outward of it.</param>
    /// <returns>The place.</returns>
    public Vector2 At(float turn, float ease = 0)
    {
        float share = Mathf.PosMod(turn + 0.5f, 1);
        int from = 0;

        while (from + 1 < corners.Length && shares[from + 1] <= share)
        {
            from++;
        }

        int next = (from + 1) % corners.Length;
        float within = Math.Clamp((share - shares[from]) / MathF.Max(shares[from + 1] - shares[from], 0.000001f), 0, 1);
        return corners[from].Lerp(corners[next], within) + (outward[from].Lerp(outward[next], within) * ease);
    }
}
