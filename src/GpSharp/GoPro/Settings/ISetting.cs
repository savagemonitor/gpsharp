namespace GpSharp.GoPro.Settings;

using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>
/// Reads or writes a setting using its Open GoPro protocol identifier.
/// </summary>
public interface ISetting
{
    /// <summary>The non-negative Open GoPro setting identifier used in HTTP requests.</summary>
    int Id { get; }

    /// <summary>
    /// Reads the setting's current option value.
    /// </summary>
    /// <typeparam name="T">JSON target type; use <see cref="System.Text.Json.JsonElement"/> to retain an unknown value.</typeparam>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>The decoded value, or a failure for transport errors or an invalid response.</returns>
    Task<Result<T>> GetValueAsync<T>(CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes a non-negative integer option value. The camera may reject unsupported options.
    /// </summary>
    /// <typeparam name="T">An integer, enum, or numeric JSON value.</typeparam>
    /// <param name="value">Raw protocol option; the camera decides whether it is currently supported.</param>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>Success or a validation, transport, or camera rejection failure.</returns>
    Task<Result<Unit>> SetValueAsync<T>(T value, CancellationToken cancellationToken = default);
}
