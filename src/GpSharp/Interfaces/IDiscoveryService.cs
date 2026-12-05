namespace GpSharp.Core;

using System.Collections.Generic;
using System.Threading;
using GpSharp.Data;

/// <summary>Supplies camera endpoints independently of the discovery transport.</summary>
public interface IDiscoveryService
{
    /// <summary>Streams available camera endpoints and subsequent discoveries.</summary>
    /// <param name="cancellationToken">Stops the enumeration and its discovery subscription.</param>
    /// <returns>An asynchronous sequence of discovered devices.</returns>
    IAsyncEnumerable<DiscoveredDevice> DiscoverAsync(CancellationToken cancellationToken = default);
}
