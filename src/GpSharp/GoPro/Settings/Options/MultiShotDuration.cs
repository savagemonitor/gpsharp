namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Multi Shot Duration (setting 157).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-157">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L620-L631">Kotlin SDK</see>.
/// </remarks>
public enum MultiShotDuration
{
    OFF = 0,
    NUM_15_SECONDS = 1,
    NUM_30_SECONDS = 2,
    NUM_1_MINUTE = 3,
    NUM_5_MINUTES = 4,
    NUM_15_MINUTES = 5,
    NUM_30_MINUTES = 6,
    NUM_1_HOUR = 7,
    NUM_2_HOURS = 8,
    NUM_3_HOURS = 9,
    NO_LIMIT = 100,
}
