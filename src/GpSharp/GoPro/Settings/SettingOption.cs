namespace GpSharp.GoPro.Settings;

/// <summary>
/// A setting option reported by the camera when a requested option is rejected.
/// </summary>
/// <param name="Id">The camera-provided numeric option ID.</param>
/// <param name="DisplayName">The camera-provided label for the option.</param>
public sealed record SettingOption(int Id, string DisplayName);
