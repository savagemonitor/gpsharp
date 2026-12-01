namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Timelapse Rate (setting 5).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-5.</remarks>
public enum VideoTimelapseRate
{
    NUM_0_5_SECONDS = 0,
    NUM_1_SECOND = 1,
    NUM_2_SECONDS = 2,
    NUM_5_SECONDS = 3,
    NUM_10_SECONDS = 4,
    NUM_30_SECONDS = 5,
    NUM_60_SECONDS = 6,
    NUM_2_MINUTES = 7,
    NUM_5_MINUTES = 8,
    NUM_30_MINUTES = 9,
    NUM_60_MINUTES = 10,
    NUM_3_SECONDS = 11,
}
