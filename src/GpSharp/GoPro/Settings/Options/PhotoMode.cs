namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Mode (setting 227).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-227">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum PhotoMode
{
    SUPERPHOTO = 0,
    NIGHT_PHOTO = 1,
    BURST = 2,
}
