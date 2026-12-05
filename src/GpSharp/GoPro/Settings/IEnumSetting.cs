namespace GpSharp.GoPro.Settings;

using System;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>A documented enum setting selected by its runtime protocol ID.</summary>
public interface IEnumSetting
{
    /// <summary>The Open GoPro setting identifier used in the camera request.</summary>
    int Id { get; }
    /// <summary>The setting-specific enum type accepted by writes and returned by reads.</summary>
    Type EnumType { get; }

    /// <summary>Reads a boxed enum value; unknown values produce a failed result.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>A boxed member of <see cref="EnumType"/>, or a failure for an unknown value or request error.</returns>
    Task<Result<object>> GetValueAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes an enum of the correct type; the camera may reject the option.</summary>
    /// <param name="value">A defined member of exactly <see cref="EnumType"/>.</param>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>Success or a validation, transport, or camera rejection failure.</returns>
    Task<Result<Unit>> SetValueAsync(Enum value, CancellationToken cancellationToken = default);
}
