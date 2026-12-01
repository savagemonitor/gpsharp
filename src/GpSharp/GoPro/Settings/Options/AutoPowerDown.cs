namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Auto Power Down (setting 59).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-59.</remarks>
public enum AutoPowerDown
{
    NEVER = 0,
    NUM_1_MIN = 1,
    NUM_5_MIN = 4,
    NUM_15_MIN = 6,
    NUM_30_MIN = 7,
    NUM_8_SECONDS = 11,
    NUM_30_SECONDS = 12,
}
