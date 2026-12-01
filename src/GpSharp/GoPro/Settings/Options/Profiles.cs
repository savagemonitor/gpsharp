namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Profiles (setting 184).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-184">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum Profiles
{
    STANDARD = 0,
    HDR = 1,
    LOG = 2,
    HLG_HDR = 101,
}
