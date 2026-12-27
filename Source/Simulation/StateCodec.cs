namespace Markwardt.LingeringSky;

/// <summary>Turns one kind of state into its integers and back, and knows how many there are.</summary>
/// <typeparam name="T">The kind of state.</typeparam>
internal static class StateCodec<T>
    where T : IEntityState, new()
{
    static StateCodec()
    {
        FieldStream stream = new(new int[64], false);
        new T().Pass(stream);
        FieldCount = stream.Count;
        PublicCount = stream.PublicCount ?? stream.Count;
    }

    /// <summary>The number of integers the state takes.</summary>
    public static readonly int FieldCount;

    /// <summary>The number of leading integers everyone is told; the rest only reach the owner.</summary>
    public static readonly int PublicCount;

    /// <summary>Reads a state from its integers.</summary>
    /// <param name="values">The integers.</param>
    /// <returns>The state.</returns>
    public static T Read(int[] values)
    {
        T state = new();
        state.Pass(new FieldStream(values, true));
        return state;
    }

    /// <summary>Writes a state as integers.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The integers.</returns>
    public static int[] Write(T state)
    {
        int[] values = new int[FieldCount];
        state.Pass(new FieldStream(values, false));
        return values;
    }

    /// <summary>Rounds a state to what the network carries, so that both ends go on from the same values.</summary>
    /// <param name="state">The state to round in place.</param>
    public static void Round(T state)
    {
        int[] values = new int[FieldCount];
        state.Pass(new FieldStream(values, false));
        state.Pass(new FieldStream(values, true));
    }
}
