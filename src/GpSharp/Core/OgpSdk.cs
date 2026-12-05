namespace GpSharp.Core;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Data;
using GpSharp.GoPro;
using GpSharp.GoPro.Connectors;

/// <summary>
/// The main entry point for the GpSharp SDK.
/// </summary>
public class OgpSdk
{
    private readonly IDiscoveryService _discoveryService;
    private readonly Dictionary<GoProId, GoPro> _connectedGoPros = new();

    /// <summary>Creates an SDK entry point using the supplied discovery implementation.</summary>
    /// <param name="discoveryService">Source of camera endpoints; no discovery starts in the constructor.</param>
    public OgpSdk(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService;
    }

    /// <summary>
    /// Discovers available GoPros on the network.
    /// </summary>
    /// <param name="cancellationToken">Stops the discovery enumeration.</param>
    /// <returns>The discovery service's asynchronous device sequence.</returns>
    public IAsyncEnumerable<DiscoveredDevice> DiscoverAsync(CancellationToken cancellationToken = default) =>
        _discoveryService.DiscoverAsync(cancellationToken);

    /// <summary>
    /// Creates an HTTP-backed camera handle for a discovered endpoint and caches it by ID.
    /// This does not probe the endpoint or establish a persistent connection.
    /// </summary>
    /// <param name="device">The discovered endpoint, including address, port and camera ID.</param>
    /// <returns>A completed task containing the camera handle.</returns>
    /// <exception cref="ArgumentException">A link-local IPv6 address has no interface scope.</exception>
    public Task<GoPro> ConnectAsync(DiscoveredDevice device)
    {
        if (IPAddress.TryParse(device.IpAddress, out var address) &&
            address.AddressFamily == AddressFamily.InterNetworkV6 && address.IsIPv6LinkLocal && address.ScopeId == 0)
        {
            throw new ArgumentException("A link-local IPv6 camera address requires an interface scope.", nameof(device));
        }

        var baseUrl = new UriBuilder(Uri.UriSchemeHttp, device.IpAddress, device.Port).Uri.OriginalString;
        var connection = new HttpConnection(baseUrl);
        var goPro = new GoPro(connection);

        _connectedGoPros[device.Id] = goPro;
        return Task.FromResult(goPro);
    }

    /// <summary>
    /// Looks up a camera handle previously created by <see cref="ConnectAsync"/>.
    /// </summary>
    /// <param name="id">The four-character discovery identifier.</param>
    /// <returns>The cached handle, or null if this SDK instance has not connected that ID.</returns>
    public GoPro? GetGoPro(GoProId id)
    {
        return _connectedGoPros.TryGetValue(id, out var goPro) ? goPro : null;
    }
}

// IDiscoveryService moved to GpSharp.Interfaces\n}
