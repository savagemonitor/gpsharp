namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Star Trails Length (setting 179).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-179">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum StarTrailsLength
{
    SHORT = 1,
    LONG = 2,
    MAX = 3,
}
