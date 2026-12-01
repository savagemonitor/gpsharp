namespace GpSharp.GoPro.Settings;

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;

internal sealed class EnumSetting : IEnumSetting
{
    private readonly ISetting _setting;
    private readonly CameraProtocolValueMetadata _metadata;

    internal EnumSetting(ISetting setting, CameraProtocolValueMetadata metadata)
    {
        _setting = setting;
        _metadata = metadata;
    }

    public int Id => _setting.Id;
    public Type EnumType => _metadata.ClrType!;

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
