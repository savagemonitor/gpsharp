namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for LED (setting 91).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-91">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum LED
{
    OFF = 0,
    ON = 2,
    ALL_ON = 3,
    ALL_OFF = 4,
    FRONT_OFF_ONLY = 5,
    BACK_ONLY = 100,
}
