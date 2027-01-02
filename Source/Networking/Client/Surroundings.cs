namespace Markwardt.LingeringSky;

/// <summary>
/// The networks this machine belongs to at the moment. The general broadcast address alone only reaches the one that everything else
/// goes out through, which is not the network at home while a VPN is on, so each of them is asked by its own.
/// </summary>
internal sealed class Surroundings
{
    /// <summary>Looks at the networks.</summary>
    public Surroundings()
    {
        UnicastIPAddressInformation[] places = Look();
        Own = [IPAddress.Loopback, .. places.Select(place => place.Address)];
        Asked = [.. places.Select(place => BroadcastOf(place.Address, place.IPv4Mask)).OfType<IPAddress>().Append(IPAddress.Broadcast).Append(IPAddress.Loopback).Distinct()];
    }

    /// <summary>The addresses of this machine.</summary>
    public IReadOnlyList<IPAddress> Own { get; }

    /// <summary>The addresses that together reach everybody near, this machine included.</summary>
    public IReadOnlyList<IPAddress> Asked { get; }

    /// <summary>Gets the address that reaches everybody on a network.</summary>
    /// <param name="address">An address on it.</param>
    /// <param name="mask">The mask that tells which part of the address is that of the network.</param>
    /// <returns>The address, or null for a line with nobody but its two ends.</returns>
    public IPAddress? BroadcastOf(IPAddress address, IPAddress mask)
    {
        uint ends = ~BinaryPrimitives.ReadUInt32BigEndian(mask.GetAddressBytes());

        if (ends is <= 1 or uint.MaxValue)
        {
            return null;
        }

        byte[] bytes = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, BinaryPrimitives.ReadUInt32BigEndian(address.GetAddressBytes()) | ends);
        return new IPAddress(bytes);
    }

    private UnicastIPAddressInformation[] Look()
    {
        try
        {
            return
            [
                .. NetworkInterface.GetAllNetworkInterfaces()
                    .Where(network => network.OperationalStatus is OperationalStatus.Up or OperationalStatus.Unknown && network.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .SelectMany(network => network.GetIPProperties().UnicastAddresses)
                    .Where(place => place.Address.AddressFamily == AddressFamily.InterNetwork)
            ];
        }
        catch (NetworkInformationException)
        {
            return [];
        }
    }
}
