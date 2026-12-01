namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Multi Shot Duration (setting 157).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-157.</remarks>
public enum MultiShotDuration
{
    OFF = 0,
    NUM_15_SECONDS = 1,
    NUM_30_SECONDS = 2,
    NUM_1_MINUTE = 3,
    NUM_5_MINUTES = 4,
    NUM_15_MINUTES = 5,
    NUM_30_MINUTES = 6,
    NUM_1_HOUR = 7,
    NUM_2_HOURS = 8,
    NUM_3_HOURS = 9,
    NO_LIMIT = 100,
}
