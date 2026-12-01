namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Anti-Flicker (setting 134).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-134.</remarks>
public enum AntiFlicker
{
    NTSC = 0,
    PAL = 1,
    NUM_60HZ = 2,
    NUM_50HZ = 3,
}
