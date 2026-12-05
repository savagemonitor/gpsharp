namespace GpSharp.GoPro.Settings;

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;

/// <summary>Adapts a raw setting using the enum type selected by its catalog metadata.</summary>
internal sealed class EnumSetting : IEnumSetting
{
    private readonly ISetting _setting;
    private readonly CameraProtocolValueMetadata _metadata;

    /// <summary>Associates a raw accessor with the catalog entry for the same setting.</summary>
    /// <param name="setting">Raw HTTP setting accessor.</param>
    /// <param name="metadata">Catalog entry containing its concrete enum type.</param>
    internal EnumSetting(ISetting setting, CameraProtocolValueMetadata metadata)
    {
        _setting = setting;
        _metadata = metadata;
    }

    /// <inheritdoc />
    public int Id => _setting.Id;
    /// <inheritdoc />
    public Type EnumType => _metadata.ClrType!;

    /// <inheritdoc />
    public async Task<Result<object>> GetValueAsync(CancellationToken cancellationToken = default)
    {
        var result = await _setting.GetValueAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
        if (!result.IsSuccess)
        {
            return Result<object>.Failure(result.Error!);
        }

        return _metadata.TryGetTypedValue(result.Value, out var value)
            ? Result<object>.Success(value!)
            : Result<object>.Failure(new JsonException($"Setting ID {Id} returned an unknown or invalid option."));
    }

    /// <inheritdoc />
    public Task<Result<Unit>> SetValueAsync(Enum value, CancellationToken cancellationToken = default)
    {
        if (value is null || value.GetType() != EnumType)
        {
            return Task.FromResult(Result<Unit>.Failure(
                new ArgumentException($"Setting ID {Id} requires {EnumType.Name}.", nameof(value))));
        }

        if (!Enum.IsDefined(EnumType, value))
        {
            return Task.FromResult(Result<Unit>.Failure(
                new ArgumentOutOfRangeException(nameof(value), value, $"Unknown option for setting ID {Id}.")));
        }

        return _setting.SetValueAsync(value, cancellationToken);
    }
}
