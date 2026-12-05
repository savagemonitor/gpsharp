namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Media Format (setting 128).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-128">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum MediaFormat
{
    TIME_LAPSE_VIDEO = 13,
    TIME_LAPSE_PHOTO = 20,
    NIGHT_LAPSE_PHOTO = 21,
    NIGHT_LAPSE_VIDEO = 26,
}
