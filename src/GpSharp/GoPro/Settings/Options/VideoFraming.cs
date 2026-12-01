namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Framing (setting 232).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-232.</remarks>
public enum VideoFraming
{
    NUM_4_3 = 0,
    NUM_16_9 = 1,
    NUM_8_7 = 3,
    NUM_9_16 = 4,
    NUM_21_9 = 5,
    NUM_1_1 = 6,
}
