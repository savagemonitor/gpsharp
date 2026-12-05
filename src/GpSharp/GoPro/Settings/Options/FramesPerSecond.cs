namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Frames Per Second (setting 3).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-3">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L131-L144">Kotlin SDK</see>.
/// </remarks>
public enum FramesPerSecond
{
    NUM_240_0 = 0,
    NUM_120_0 = 1,
    NUM_100_0 = 2,
    NUM_90_0 = 3,
    NUM_60_0 = 5,
    NUM_50_0 = 6,
    NUM_30_0 = 8,
    NUM_25_0 = 9,
    NUM_24_0 = 10,
    NUM_200_0 = 13,
    NUM_400_0 = 15,
    NUM_360_0 = 16,
    NUM_300_0 = 17,
}
