namespace GpSharp.GoPro.Settings;

using System;

/// <summary>
/// Provides HTTP-backed access to supported camera setting identifiers.
/// </summary>
public interface ISettingsContainer
{
    ISetting VideoResolution { get; }
    ISetting VideoFrameRate { get; }

    /// <summary>
    /// Gets a setting by its non-negative Open GoPro protocol identifier.
    /// </summary>
    ISetting GetSetting(int settingId);

    /// <summary>
    /// Gets the setting corresponding to a published enum type.
    /// Throws <see cref="ArgumentException"/> if the enum is not a registered setting.
    /// </summary>
    ISetting<TEnum> GetSetting<TEnum>() where TEnum : struct, Enum;

    /// <summary>
    /// Gets a setting with a published enum by ID. Throws <see cref="ArgumentException"/>
    /// when the ID is unknown or does not have a published enum.
    /// </summary>
    IEnumSetting GetEnumSetting(int settingId);
}