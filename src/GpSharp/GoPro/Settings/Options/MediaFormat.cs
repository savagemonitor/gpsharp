namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Media Format (setting 128).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-128.</remarks>
public enum MediaFormat
{
    TIME_LAPSE_VIDEO = 13,
    TIME_LAPSE_PHOTO = 20,
    NIGHT_LAPSE_PHOTO = 21,
    NIGHT_LAPSE_VIDEO = 26,
}
