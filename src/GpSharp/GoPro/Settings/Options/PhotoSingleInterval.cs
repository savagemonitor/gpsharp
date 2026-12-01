namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Single Interval (setting 171).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-171.</remarks>
public enum PhotoSingleInterval
{
    OFF = 0,
    NUM_0_5S = 2,
    NUM_1S = 3,
    NUM_2S = 4,
    NUM_5S = 5,
    NUM_10S = 6,
    NUM_30S = 7,
    NUM_60S = 8,
    NUM_120S = 9,
    NUM_3S = 10,
}
