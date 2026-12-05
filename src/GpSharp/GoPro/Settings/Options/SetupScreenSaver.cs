namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Setup Screen Saver (setting 219).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-219">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L1269-L1274">Kotlin SDK</see>.
/// </remarks>
public enum SetupScreenSaver
{
    NEVER = 0,
    NUM_1_MIN = 1,
    NUM_2_MIN = 2,
    NUM_3_MIN = 3,
    NUM_5_MIN = 4,
}
