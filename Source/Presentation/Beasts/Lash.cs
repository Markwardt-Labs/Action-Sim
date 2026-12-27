namespace Markwardt.LingeringSky;

/// <summary>
/// A row of joints that swings behind the body it hangs on: a tail, a fin, a string of trinkets. It is drawn toward the way it is posed
/// and toward the ground, keeps a part of the swing it had, and is held to its length and to a widest angle.
/// </summary>
/// <param name="figure">The body.</param>
/// <param name="bones">The numbers of the joints, from the one it hangs by on.</param>
/// <param name="tip">Where its end is at rest, seen from the last joint.</param>
/// <param name="stiffness">How strongly it returns to the way it is posed.</param>
/// <param name="drag">How much of its swing it loses with every step, from zero to one.</param>
/// <param name="weight">How strongly it is pulled down.</param>
/// <param name="floor">How high above the feet of the body it lies when it is dragged over the ground, in meters.</param>
internal sealed class Lash(BentFigure figure, IReadOnlyList<int> bones, Vector3 tip, float stiffness = 0.6f, float drag = 0.25f, float weight = 0.2f, float floor = float.NegativeInfinity)
{
    private readonly Vector3[] tips = new Vector3[bones.Count];
    private readonly Vector3[] before = new Vector3[bones.Count];
    private readonly float widest = 1.2f;
    private bool isHanging;

    /// <summary>How high above the feet of the body it lies when it is dragged over the ground, in meters. Less than zero for a body that has left the ground.</summary>
    public float Floor { get; set; } = floor;

    /// <summary>Lets it hang still, for a body that was just put somewhere else.</summary>
    public void Settle()
        => isHanging = false;

    /// <summary>Swings it, after its joints were posed and before the figure is settled.</summary>
    /// <param name="delta">The seconds since the last call.</param>
    public void Sway(float delta)
    {
        if (!figure.IsInsideTree())
        {
            return;
        }

        float step = MathF.Min(delta, 0.034f) * 60;
        Transform3D root = figure.Parent(bones[0]).GlobalTransform;
        float scale = root.Basis.Scale.X;
        Quaternion carried = root.Basis.GetRotationQuaternion();
        Vector3 joint = root * figure[bones[0]].Position;
        float ground = figure.GlobalPosition.Y + Floor;

        for (int index = 0; index < bones.Count; index++)
        {
            Vector3 rest = index + 1 < bones.Count ? figure.Rest(bones[index + 1]) : tip;
            Quaternion posed = (carried * figure[bones[index]].Basis.GetRotationQuaternion()).Normalized();
            float length = rest.Length() * scale;
            Vector3 ideal = (posed * rest).Normalized();

            if (!isHanging)
            {
                tips[index] = before[index] = joint + (ideal * length);
            }

            Vector3 next = tips[index] + ((tips[index] - before[index]) * MathF.Pow(1 - drag, step)) + (ideal * stiffness * 0.02f * scale * step) + (Vector3.Down * weight * 0.008f * scale * step);
            next.Y = MathF.Max(next.Y, ground);
            Vector3 heading = (next - joint).Normalized();
            float swing = ideal.AngleTo(heading);

            if (swing > widest)
            {
                heading = ideal.Slerp(heading, widest / swing).Normalized();
            }

            before[index] = tips[index];
            tips[index] = joint + (heading * length);
            Quaternion bent = (new Quaternion(ideal, heading) * posed).Normalized();
            figure[bones[index]].Basis = new Basis((carried.Inverse() * bent).Normalized());
            carried = bent;
            joint = tips[index];
        }

        isHanging = true;
    }
}
