namespace GpSharp.GoPro.Statuses;

using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>
/// Represents a status metric from the camera.
/// </summary>
public interface IStatus
{
    /// <summary>The Open GoPro status ID used to select a value from the camera-state response.</summary>
    int Id { get; }

    /// <summary>Reads a fresh camera-state snapshot and decodes this status from it.</summary>
    /// <typeparam name="T">The JSON target type; use <see cref="System.Text.Json.JsonElement"/> to retain the raw value.</typeparam>
    /// <param name="cancellationToken">Cancels the camera-state request.</param>
    /// <returns>The decoded status, or a failure if absent, invalid, or unavailable.</returns>
    Task<Result<T>> GetValueAsync<T>(CancellationToken cancellationToken = default);
}
