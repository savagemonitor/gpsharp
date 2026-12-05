namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Nightlapse Rate (setting 32).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-32">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L230-L242">Kotlin SDK</see>.
/// </remarks>
public enum NightlapseRate
{
    NUM_4_SECONDS = 4,
    NUM_5_SECONDS = 5,
    NUM_10_SECONDS = 10,
    NUM_15_SECONDS = 15,
    NUM_20_SECONDS = 20,
    NUM_30_SECONDS = 30,
    NUM_60_SECONDS = 100,
    NUM_2_MINUTES = 120,
    NUM_5_MINUTES = 300,
    NUM_30_MINUTES = 1800,
    NUM_60_MINUTES = 3600,
    AUTO = 3601,
}
