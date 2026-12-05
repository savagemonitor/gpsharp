namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Control Mode (setting 175).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-175">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum ControlMode
{
    EASY = 0,
    PRO = 1,
}
