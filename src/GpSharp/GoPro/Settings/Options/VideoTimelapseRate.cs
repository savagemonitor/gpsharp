namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Timelapse Rate (setting 5).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-5">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L164-L176">Kotlin SDK</see>.
/// </remarks>
public enum VideoTimelapseRate
{
    NUM_0_5_SECONDS = 0,
    NUM_1_SECOND = 1,
    NUM_2_SECONDS = 2,
    NUM_5_SECONDS = 3,
    NUM_10_SECONDS = 4,
    NUM_30_SECONDS = 5,
    NUM_60_SECONDS = 6,
    NUM_2_MINUTES = 7,
    NUM_5_MINUTES = 8,
    NUM_30_MINUTES = 9,
    NUM_60_MINUTES = 10,
    NUM_3_SECONDS = 11,
}
