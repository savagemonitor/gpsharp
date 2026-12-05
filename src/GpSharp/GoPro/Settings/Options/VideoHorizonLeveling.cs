namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Horizon Leveling (setting 150).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-150">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum VideoHorizonLeveling
{
    OFF = 0,
    LOCKED = 2,
}
