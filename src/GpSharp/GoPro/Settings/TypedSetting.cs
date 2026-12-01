namespace GpSharp.GoPro.Settings;

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

/// <summary>Adapts raw HTTP settings to a cataloged enum without accepting unknown wire values.</summary>
/// <typeparam name="TEnum">The setting-specific protocol enum.</typeparam>
internal sealed class TypedSetting<TEnum> : ISetting<TEnum> where TEnum : struct, Enum
{
    private readonly ISetting _setting;

    /// <summary>Wraps a raw accessor whose ID is associated with the enum in the catalog.</summary>
    /// <param name="setting">Raw accessor used for transport and camera rejection handling.</param>
    internal TypedSetting(ISetting setting) => _setting = setting;

    /// <inheritdoc />
    public int Id => _setting.Id;

    /// <inheritdoc />
    public async Task<Result<TEnum>> GetValueAsync(CancellationToken cancellationToken = default)
    {
        var result = await _setting.GetValueAsync<int>(cancellationToken).ConfigureAwait(false);
        if (!result.IsSuccess)
        {
            return Result<TEnum>.Failure(result.Error!);
        }

        if (!Enum.IsDefined(typeof(TEnum), result.Value))
        {
            return Result<TEnum>.Failure(new JsonException($"Setting ID {Id} returned unknown option {result.Value}."));
        }

        return Result<TEnum>.Success((TEnum)Enum.ToObject(typeof(TEnum), result.Value));
    }

    /// <inheritdoc />
    public Task<Result<Unit>> SetValueAsync(TEnum value, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(value))
        {
            return Task.FromResult(Result<Unit>.Failure(
                new ArgumentOutOfRangeException(nameof(value), value, $"Unknown option for setting ID {Id}.")));
        }

        return _setting.SetValueAsync(value, cancellationToken);
    }
}
