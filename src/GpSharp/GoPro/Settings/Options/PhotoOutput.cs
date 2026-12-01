namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Output (setting 125).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-125.</remarks>
public enum PhotoOutput
{
    STANDARD = 0,
    RAW = 1,
    HDR = 2,
    SUPERPHOTO = 3,
}
