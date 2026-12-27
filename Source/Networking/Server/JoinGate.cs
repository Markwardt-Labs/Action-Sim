namespace Markwardt.LingeringSky;

/// <summary>Makes the tokens that prove a player can be reached at the address it claims, and the sessions of those let in.</summary>
internal sealed class JoinGate
{
    private readonly byte[] secret = RandomNumberGenerator.GetBytes(32);

    /// <summary>Makes the token of an address. It needs no memory: the same address always gets the same token from this host.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The token, which is never zero.</returns>
    public ulong Issue(IPEndPoint address)
    {
        byte[] hash = HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes(address.ToString()));
        return BitConverter.ToUInt64(hash) | 1;
    }

    /// <summary>Makes the number of a new session.</summary>
    /// <returns>The number, which is never zero.</returns>
    public uint NewSession()
        => BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4)) | 1;
}
