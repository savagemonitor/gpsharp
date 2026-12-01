namespace GpSharp.GoPro.Settings;

using System;

/// <summary>
/// Provides HTTP-backed access to supported camera setting identifiers.
/// </summary>
public interface ISettingsContainer
{
    /// <summary>Raw access to video resolution, Open GoPro setting 2.</summary>
    ISetting VideoResolution { get; }
    /// <summary>Raw access to frames per second, Open GoPro setting 3.</summary>
    ISetting VideoFrameRate { get; }

    /// <summary>
    /// Gets a setting by its non-negative Open GoPro protocol identifier.
    /// </summary>
    /// <param name="settingId">Wire identifier, including identifiers not yet in the catalog.</param>
    /// <returns>A raw setting accessor; obtaining it does not contact the camera.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The identifier is negative.</exception>
    ISetting GetSetting(int settingId);

    /// <summary>
    /// Gets the setting corresponding to a published enum type.
    /// Throws <see cref="ArgumentException"/> if the enum is not a registered setting.
    /// </summary>
    /// <typeparam name="TEnum">The published enum specific to the desired setting.</typeparam>
    /// <returns>A typed accessor; obtaining it does not check camera capabilities.</returns>
    /// <exception cref="ArgumentException">The enum is not registered in the catalog.</exception>
    ISetting<TEnum> GetSetting<TEnum>() where TEnum : struct, Enum;

    /// <summary>
    /// Gets a setting with a published enum by ID. Throws <see cref="ArgumentException"/>
    /// when the ID is unknown or does not have a published enum.
    /// </summary>
    /// <param name="settingId">Open GoPro setting identifier to resolve against the catalog.</param>
    /// <returns>A runtime-typed accessor without contacting the camera.</returns>
    /// <exception cref="ArgumentException">The identifier has no cataloged enum.</exception>
    IEnumSetting GetEnumSetting(int settingId);
}