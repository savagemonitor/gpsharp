namespace GpSharp.GoPro.Settings;

using System;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>Reads and writes a documented setting using its published enum values.</summary>
public interface ISetting<TEnum> where TEnum : struct, Enum
{
    int Id { get; }

    /// <summary>Reads a known option; an unknown wire value produces a failed result.</summary>
    Task<Result<TEnum>> GetValueAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes a known option; the camera may reject it for its current state.</summary>
    Task<Result<Unit>> SetValueAsync(TEnum value, CancellationToken cancellationToken = default);
}
