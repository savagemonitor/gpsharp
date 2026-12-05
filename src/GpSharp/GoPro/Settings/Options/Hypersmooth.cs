namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Hypersmooth (setting 135).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-135">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum Hypersmooth
{
    OFF = 0,
    LOW = 1,
    HIGH = 2,
    BOOST = 3,
    AUTO_BOOST = 4,
    STANDARD = 100,
}
