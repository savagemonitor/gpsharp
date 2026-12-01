namespace GpSharp.GoPro.Settings;

using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;

internal sealed class TypedSetting<TEnum> : ISetting<TEnum> where TEnum : struct, Enum
{
    private readonly ISetting _setting;

    internal TypedSetting(ISetting setting) => _setting = setting;

    public int Id => _setting.Id;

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
