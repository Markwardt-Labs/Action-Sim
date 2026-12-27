namespace Markwardt.LingeringSky;

/// <summary>Which bones a corner of a body follows and how much each, four at most.</summary>
/// <param name="First">The bone followed most.</param>
/// <param name="FirstShare">How much it is followed.</param>
/// <param name="Second">The second bone.</param>
/// <param name="SecondShare">How much it is followed.</param>
/// <param name="Third">The third bone.</param>
/// <param name="ThirdShare">How much it is followed.</param>
/// <param name="Fourth">The fourth bone.</param>
/// <param name="FourthShare">How much it is followed.</param>
internal readonly record struct Bind(int First, float FirstShare, int Second = 0, float SecondShare = 0, int Third = 0, float ThirdShare = 0, int Fourth = 0, float FourthShare = 0)
{
    /// <summary>Follows one bone alone.</summary>
    /// <param name="bone">The bone.</param>
    /// <returns>The binding.</returns>
    public static Bind To(int bone)
        => new(bone, 1);

    /// <inheritdoc cref="To(int)" />
    public static Bind To(BodyBone bone)
        => new((int)bone, 1);

    /// <summary>Blends this binding with another one.</summary>
    /// <param name="other">The other binding.</param>
    /// <param name="share">How much of the other one is taken, from zero to one.</param>
    /// <returns>The blend, which keeps the four bones followed most.</returns>
    public Bind Mix(Bind other, float share)
    {
        if (share <= 0.001f)
        {
            return this;
        }

        if (share >= 0.999f)
        {
            return other;
        }

        Span<int> bones = stackalloc int[8];
        Span<float> shares = stackalloc float[8];
        int count = 0;
        Take(bones, shares, ref count, this, 1 - share);
        Take(bones, shares, ref count, other, share);

        for (int index = 1; index < count; index++)
        {
            for (int at = index; at > 0 && shares[at] > shares[at - 1]; at--)
            {
                (shares[at], shares[at - 1]) = (shares[at - 1], shares[at]);
                (bones[at], bones[at - 1]) = (bones[at - 1], bones[at]);
            }
        }

        float sum = shares[0] + shares[1] + shares[2] + shares[3];
        return new Bind(bones[0], shares[0] / sum, bones[1], shares[1] / sum, bones[2], shares[2] / sum, bones[3], shares[3] / sum);
    }

    private static void Take(Span<int> bones, Span<float> shares, ref int count, Bind from, float scale)
    {
        Span<int> its = [from.First, from.Second, from.Third, from.Fourth];
        Span<float> worth = [from.FirstShare, from.SecondShare, from.ThirdShare, from.FourthShare];

        for (int index = 0; index < 4; index++)
        {
            if (worth[index] <= 0)
            {
                continue;
            }

            int found = bones[..count].IndexOf(its[index]);

            if (found < 0)
            {
                found = count++;
                bones[found] = its[index];
            }

            shares[found] += worth[index] * scale;
        }
    }
}
