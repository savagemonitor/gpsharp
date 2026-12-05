namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Auto Power Down (setting 59).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-59">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L282-L289">Kotlin SDK</see>.
/// </remarks>
public enum AutoPowerDown
{
    NEVER = 0,
    NUM_1_MIN = 1,
    NUM_5_MIN = 4,
    NUM_15_MIN = 6,
    NUM_30_MIN = 7,
    NUM_8_SECONDS = 11,
    NUM_30_SECONDS = 12,
}
