namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Single Interval (setting 171).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-171">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L689-L699">Kotlin SDK</see>.
/// </remarks>
public enum PhotoSingleInterval
{
    OFF = 0,
    NUM_0_5S = 2,
    NUM_1S = 3,
    NUM_2S = 4,
    NUM_5S = 5,
    NUM_10S = 6,
    NUM_30S = 7,
    NUM_60S = 8,
    NUM_120S = 9,
    NUM_3S = 10,
}
