namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for System Video Mode (setting 180).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-180">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum SystemVideoMode
{
    HIGHEST_QUALITY = 0,
    EXTENDED_BATTERY = 101,
    LONGEST_BATTERY = 102,
    STANDARD_QUALITY = 111,
    BASIC_QUALITY = 112,
}
