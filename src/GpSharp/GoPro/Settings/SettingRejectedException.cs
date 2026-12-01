namespace GpSharp.GoPro.Settings;

using System;
using System.Collections.Generic;

/// <summary>
/// The camera rejected a setting option and supplied the currently supported options.
/// </summary>
public sealed class SettingRejectedException : Exception
{
    /// <summary>The camera's numeric rejection code.</summary>
    public int ErrorCode { get; }
    /// <summary>The setting ID associated with the rejected request.</summary>
    public int SettingId { get; }
    /// <summary>The option ID rejected by the camera.</summary>
    public int OptionId { get; }
    /// <summary>Options supplied by the camera in its rejection response for the current state.</summary>
    public IReadOnlyList<SettingOption> SupportedOptions { get; }

    /// <summary>Preserves the structured Open GoPro HTTP 403 response for caller recovery.</summary>
    /// <param name="errorCode">Camera-provided rejection code.</param>
    /// <param name="settingId">Rejected setting ID.</param>
    /// <param name="optionId">Rejected numeric option ID.</param>
    /// <param name="supportedOptions">Options reported in the camera response.</param>
    internal SettingRejectedException(
        int errorCode,
        int settingId,
        int optionId,
        IReadOnlyList<SettingOption> supportedOptions)
        : base($"The camera rejected option {optionId} for setting {settingId} with error {errorCode}.")
    {
        ErrorCode = errorCode;
        SettingId = settingId;
        OptionId = optionId;
        SupportedOptions = supportedOptions;
    }
}
