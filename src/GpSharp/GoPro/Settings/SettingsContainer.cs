namespace GpSharp.GoPro.Settings;

using System;
using GpSharp.Data;
using GpSharp.GoPro.Connectors;

/// <summary>
/// Provides access to camera settings over the Open GoPro HTTP API.
/// </summary>
public class SettingsContainer : ISettingsContainer
{
    public ISetting VideoResolution { get; }
    public ISetting VideoFrameRate { get; }

    private readonly IHttpConnection _connection;

    public SettingsContainer(IHttpConnection connection)
    {
        _connection = connection;
        VideoResolution = new GenericSetting(2, _connection);
        VideoFrameRate = new GenericSetting(3, _connection);
    }

    public ISetting GetSetting(int settingId) =>
        new GenericSetting(ValidateId(settingId, nameof(settingId)), _connection);

    public ISetting<TEnum> GetSetting<TEnum>() where TEnum : struct, Enum
    {
        var metadata = OpenGoProProtocolCatalog.GetSetting<TEnum>() ??
            throw new ArgumentException($"Enum {typeof(TEnum).FullName} is not a registered camera setting.");
        return new TypedSetting<TEnum>(new GenericSetting(metadata.Id, _connection));
    }

    public IEnumSetting GetEnumSetting(int settingId)
    {
        var metadata = OpenGoProProtocolCatalog.GetSetting(settingId);
        if (metadata?.ClrType?.IsEnum != true)
        {
            throw new ArgumentException($"Setting ID {settingId} does not have a published enum.", nameof(settingId));
        }

        return new EnumSetting(new GenericSetting(settingId, _connection), metadata);
    }

    internal static int ValidateId(int id, string parameterName) =>
        id >= 0
            ? id
            : throw new ArgumentOutOfRangeException(parameterName, id, "Open GoPro setting and status IDs must be non-negative.");
}
