namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Performance Mode (setting 173).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-173">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum VideoPerformanceMode
{
    MAXIMUM_VIDEO_PERFORMANCE = 0,
    EXTENDED_BATTERY = 1,
    TRIPOD_STATIONARY_VIDEO = 2,
}
