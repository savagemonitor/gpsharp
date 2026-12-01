namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Setup Language (setting 223).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-223">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum SetupLanguage
{
    ENGLISH_US = 0,
    ENGLISH_UK = 1,
    ENGLISH_AUS = 2,
    GERMAN = 3,
    FRENCH = 4,
    ITALIAN = 5,
    SPANISH = 6,
    SPANISH_NA = 7,
    CHINESE = 8,
    JAPANESE = 9,
    KOREAN = 10,
    PORTUGUESE = 11,
    RUSSIAN = 12,
    ENGLISH_IND = 13,
    SWEDISH = 14,
}
