namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Wireless Band (setting 178).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-178">setting catalog</see>
/// documents these option values.
/// Names beginning with <c>NUM_</c> retain the names used by the
/// <see href="https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt#L912-L914">Kotlin SDK</see>.
/// </remarks>
public enum WirelessBand
{
    NUM_2_4GHZ = 0,
    NUM_5GHZ = 1,
}
