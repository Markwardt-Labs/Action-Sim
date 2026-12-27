namespace Markwardt.LingeringSky;

/// <summary>What arrived in one piece from one sender.</summary>
/// <param name="From">The sender.</param>
/// <param name="Data">The content.</param>
internal readonly record struct Datagram(IPEndPoint From, ReadOnlyMemory<byte> Data);
