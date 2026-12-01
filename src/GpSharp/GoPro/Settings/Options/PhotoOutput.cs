namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Output (setting 125).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-125">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum PhotoOutput
{
    STANDARD = 0,
    RAW = 1,
    HDR = 2,
    SUPERPHOTO = 3,
}
