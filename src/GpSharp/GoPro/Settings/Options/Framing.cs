namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Framing (setting 193).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-193">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum Framing
{
    WIDESCREEN = 0,
    VERTICAL = 1,
    FULL_FRAME = 2,
    TRADITIONAL_4_3_V2 = 100,
    WIDESCREEN_16_9_V2 = 101,
    FULL_FRAME_8_7_V2 = 103,
    VERTICAL_9_16_V2 = 104,
    ULTRA_WIDESCREEN_21_9_V2 = 105,
    FULL_FRAME_1_1_V2 = 106,
}
