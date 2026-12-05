namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Timelapse Rate (setting 30).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-30">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L196-L208">Kotlin SDK</see>.
/// </remarks>
public enum PhotoTimelapseRate
{
    NUM_3_SECONDS = 11,
    NUM_60_MINUTES = 100,
    NUM_30_MINUTES = 101,
    NUM_5_MINUTES = 102,
    NUM_2_MINUTES = 103,
    NUM_60_SECONDS = 104,
    NUM_30_SECONDS = 105,
    NUM_10_SECONDS = 106,
    NUM_5_SECONDS = 107,
    NUM_2_SECONDS = 108,
    NUM_1_SECOND = 109,
    NUM_0_5_SECONDS = 110,
}
