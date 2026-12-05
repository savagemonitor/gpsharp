namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Anti-Flicker (setting 134).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-134">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L505-L509">Kotlin SDK</see>.
/// </remarks>
public enum AntiFlicker
{
    NTSC = 0,
    PAL = 1,
    NUM_60HZ = 2,
    NUM_50HZ = 3,
}
