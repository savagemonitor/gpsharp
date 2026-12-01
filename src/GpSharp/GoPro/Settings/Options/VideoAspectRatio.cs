namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Aspect Ratio (setting 108).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-108.</remarks>
public enum VideoAspectRatio
{
    NUM_4_3 = 0,
    NUM_16_9 = 1,
    NUM_8_7 = 3,
    NUM_9_16 = 4,
    NUM_21_9 = 5,
    NUM_1_1 = 6,
}
