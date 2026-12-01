namespace GpSharp.GoPro.Settings;

using System;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>A documented enum setting selected by its runtime protocol ID.</summary>
public interface IEnumSetting
{
    int Id { get; }
    Type EnumType { get; }

    /// <summary>Reads a boxed enum value; unknown values produce a failed result.</summary>
    Task<Result<object>> GetValueAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes an enum of the correct type; the camera may reject the option.</summary>
    Task<Result<Unit>> SetValueAsync(Enum value, CancellationToken cancellationToken = default);
}
