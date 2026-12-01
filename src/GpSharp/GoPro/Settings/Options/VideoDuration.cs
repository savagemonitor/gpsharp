namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Duration (setting 156).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-156.</remarks>
public enum VideoDuration
{
    NUM_15_SECONDS = 1,
    NUM_30_SECONDS = 2,
    NUM_1_MINUTE = 3,
    NUM_5_MINUTES = 4,
    NUM_15_MINUTES = 5,
    NUM_30_MINUTES = 6,
    NUM_1_HOUR = 7,
    NUM_2_HOURS = 8,
    NUM_3_HOURS = 9,
    NUM_5_SECONDS = 10,
    NO_LIMIT = 100,
}
