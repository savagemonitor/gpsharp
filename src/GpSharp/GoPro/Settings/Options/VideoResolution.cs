namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Resolution (setting 2).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-2">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L86-L113">Kotlin SDK</see>.
/// </remarks>
public enum VideoResolution
{
    NUM_4K = 1,
    NUM_2_7K = 4,
    NUM_2_7K_4_3 = 6,
    NUM_1440 = 7,
    NUM_1080 = 9,
    NUM_720 = 12,
    NUM_4K_4_3 = 18,
    NUM_5_6K = 21,
    NUM_5K = 24,
    NUM_5K_4_3 = 25,
    NUM_5_3K_8_7 = 26,
    NUM_5_3K_4_3 = 27,
    NUM_4K_8_7 = 28,
    NUM_8K = 31,
    NUM_5_3K_21_9 = 35,
    NUM_4K_21_9 = 36,
    NUM_4K_1_1 = 37,
    NUM_900 = 38,
    NUM_4K_SPH = 39,
    NUM_5_3K = 100,
    NUM_5_3K_8_7_V2 = 107,
    NUM_4K_8_7_V2 = 108,
    NUM_4K_9_16_V2 = 109,
    NUM_1080_9_16_V2 = 110,
    NUM_2_7K_4_3_V2 = 111,
    NUM_4K_4_3_V2 = 112,
    NUM_5_3K_4_3_V2 = 113,
}
