namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Lens (setting 122).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-122">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L402-L419">Kotlin SDK</see>.
/// </remarks>
public enum PhotoLens
{
    WIDE_12_MP = 0,
    LINEAR_12_MP = 10,
    NUM_9MP_WIDE = 15,
    NARROW = 19,
    WIDE_23_MP = 27,
    LINEAR_23_MP = 28,
    WIDE_27_MP = 31,
    LINEAR_27_MP = 32,
    NUM_9MP_LINEAR = 37,
    NUM_13MP_LINEAR = 38,
    NUM_13MP_WIDE = 39,
    NUM_13MP_ULTRA_WIDE = 40,
    ULTRA_WIDE_12_MP = 41,
    NUM_13MP_ULTRA_LINEAR = 44,
    MAX_SUPERVIEW = 100,
    WIDE = 101,
    LINEAR = 102,
}
