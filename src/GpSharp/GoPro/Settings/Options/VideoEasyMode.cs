namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Easy Mode (setting 186).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-186.</remarks>
public enum VideoEasyMode
{
    HIGHEST_QUALITY = 0,
    STANDARD_QUALITY = 1,
    BASIC_QUALITY = 2,
    STANDARD_VIDEO = 3,
    HDR_VIDEO = 4,
}
