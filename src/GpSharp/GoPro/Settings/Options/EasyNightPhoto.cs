namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Easy Night Photo (setting 191).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-191">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum EasyNightPhoto
{
    SUPER_PHOTO = 0,
    NIGHT_PHOTO = 1,
    BURST = 2,
}
