namespace GpSharp.GoPro.Statuses;

using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;

/// <summary>
/// Provides HTTP-backed reads of camera statuses and a complete state snapshot.
/// </summary>
public interface IStatusesContainer
{
    /// <summary>Access to status 70, the internal battery percentage.</summary>
    IStatus InternalBatteryPercentage { get; }
    /// <summary>Access to status 10, indicating whether the camera is encoding.</summary>
    IStatus IsEncoding { get; }

    /// <summary>
    /// Gets a status by its non-negative Open GoPro protocol identifier.
    /// </summary>
    /// <param name="statusId">Wire ID, including values not yet in the catalog.</param>
    /// <returns>An accessor that performs a fresh camera-state request when read.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">The identifier is negative.</exception>
    IStatus GetStatus(int statusId);

    /// <summary>
    /// Reads all status and setting values returned by the camera-state endpoint.
    /// </summary>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>A snapshot preserving raw JSON values, or a transport or parsing failure.</returns>
    Task<Result<CameraState>> GetCameraStateAsync(CancellationToken cancellationToken = default);
}
