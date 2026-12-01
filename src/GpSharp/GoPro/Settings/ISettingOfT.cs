namespace GpSharp.GoPro.Settings;

using System;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>Reads and writes a documented setting using its published enum values.</summary>
/// <typeparam name="TEnum">The setting-specific enum whose values are Open GoPro option IDs.</typeparam>
public interface ISetting<TEnum> where TEnum : struct, Enum
{
    /// <summary>The Open GoPro setting identifier associated with <typeparamref name="TEnum"/>.</summary>
    int Id { get; }

    /// <summary>Reads a known option; an unknown wire value produces a failed result.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>The documented enum member, or a failure for an unknown value or request error.</returns>
    Task<Result<TEnum>> GetValueAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes a known option; the camera may reject it for its current state.</summary>
    /// <param name="value">A defined member of this setting's enum, transmitted as its integer value.</param>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>Success or a validation, transport, or camera rejection failure.</returns>
    Task<Result<Unit>> SetValueAsync(TEnum value, CancellationToken cancellationToken = default);
}
