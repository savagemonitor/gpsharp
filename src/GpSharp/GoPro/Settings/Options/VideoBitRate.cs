namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Bit Rate (setting 182).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-182">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum VideoBitRate
{
    STANDARD = 0,
    HIGH = 1,
    MAX = 2,
}
