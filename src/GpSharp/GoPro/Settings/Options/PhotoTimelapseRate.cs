namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Timelapse Rate (setting 30).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-30.</remarks>
public enum PhotoTimelapseRate
{
    NUM_3_SECONDS = 11,
    NUM_60_MINUTES = 100,
    NUM_30_MINUTES = 101,
    NUM_5_MINUTES = 102,
    NUM_2_MINUTES = 103,
    NUM_60_SECONDS = 104,
    NUM_30_SECONDS = 105,
    NUM_10_SECONDS = 106,
    NUM_5_SECONDS = 107,
    NUM_2_SECONDS = 108,
    NUM_1_SECOND = 109,
    NUM_0_5_SECONDS = 110,
}
