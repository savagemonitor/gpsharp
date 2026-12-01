namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for GPS (setting 83).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-83">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum GPS
{
    OFF = 0,
    ON = 1,
}
