namespace Markwardt.LingeringSky;

/// <summary>State the network carries as a fixed list of integers.</summary>
internal interface IEntityState
{
    /// <summary>Passes every field through the stream, which either reads or writes it.</summary>
    /// <param name="stream">The stream.</param>
    void Pass(FieldStream stream);
}
