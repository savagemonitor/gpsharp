namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Framing (setting 232).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-232">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L1346-L1352">Kotlin SDK</see>.
/// </remarks>
public enum VideoFraming
{
    NUM_4_3 = 0,
    NUM_16_9 = 1,
    NUM_8_7 = 3,
    NUM_9_16 = 4,
    NUM_21_9 = 5,
    NUM_1_1 = 6,
}
