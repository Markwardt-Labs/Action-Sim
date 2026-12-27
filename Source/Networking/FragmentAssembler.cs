namespace Markwardt.LingeringSky;

/// <summary>Splits packets too long for one datagram and puts them back together.</summary>
internal sealed class FragmentAssembler
{
    private readonly int partSize = NetConfig.MaxDatagram - 40;
    private readonly int maxParts = 64;
    private uint sendGroup;
    private uint receiveGroup;
    private ByteString?[] parts = [];

    /// <summary>Splits a packet.</summary>
    /// <param name="data">The packet.</param>
    /// <returns>Its parts, each of which fits a datagram.</returns>
    public IReadOnlyList<Fragment> Split(ReadOnlyMemory<byte> data)
    {
        sendGroup++;
        int count = (data.Length + partSize - 1) / partSize;
        return
        [
            .. Enumerable.Range(0, count).Select(index => new Fragment
            {
                Group = sendGroup,
                Index = (uint)index,
                Count = (uint)count,
                Data = ByteString.CopyFrom(data.Slice(index * partSize, Math.Min(partSize, data.Length - (index * partSize))).Span)
            })
        ];
    }

    /// <summary>Takes a part that arrived.</summary>
    /// <param name="fragment">The part.</param>
    /// <returns>The whole packet once its last part is there, or null. A packet that loses a part is given up when a newer one starts.</returns>
    public ReadOnlyMemory<byte>? Join(Fragment fragment)
    {
        if (fragment.Count == 0 || fragment.Count > maxParts || fragment.Index >= fragment.Count || fragment.Group < receiveGroup)
        {
            return null;
        }

        if (fragment.Group > receiveGroup || parts.Length != fragment.Count)
        {
            receiveGroup = fragment.Group;
            parts = new ByteString?[fragment.Count];
        }

        parts[fragment.Index] = fragment.Data;

        if (parts.Any(part => part is null))
        {
            return null;
        }

        byte[] whole = [.. parts.SelectMany(part => part!)];
        parts = [];
        receiveGroup++;
        return new ReadOnlyMemory<byte>(whole);
    }
}
