namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Max Lens Mod (setting 189).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-189">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum MaxLensMod
{
    NONE = 0,
    MAX_LENS_1_0 = 1,
    MAX_LENS_2_0 = 2,
    MAX_LENS_2_5 = 3,
    MACRO = 4,
    ANAMORPHIC = 5,
    ND_4 = 6,
    ND_8 = 7,
    ND_16 = 8,
    ND_32 = 9,
    STANDARD_LENS = 10,
    AUTO_DETECT = 100,
}
