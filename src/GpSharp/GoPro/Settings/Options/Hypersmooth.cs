namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Hypersmooth (setting 135).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-135.</remarks>
public enum Hypersmooth
{
    OFF = 0,
    LOW = 1,
    HIGH = 2,
    BOOST = 3,
    AUTO_BOOST = 4,
    STANDARD = 100,
}
