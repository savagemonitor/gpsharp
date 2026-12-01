namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Multi Shot Framing (setting 233).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-233.</remarks>
public enum MultiShotFraming
{
    NUM_4_3 = 0,
    NUM_16_9 = 1,
    NUM_8_7 = 3,
    NUM_9_16 = 4,
}
