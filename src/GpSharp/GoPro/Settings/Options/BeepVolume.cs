namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Beep Volume (setting 216).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-216">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum BeepVolume
{
    LOW = 70,
    MEDIUM = 85,
    HIGH = 100,
}
