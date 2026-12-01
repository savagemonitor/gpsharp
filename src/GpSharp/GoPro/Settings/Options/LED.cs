namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for LED (setting 91).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-91.</remarks>
public enum LED
{
    OFF = 0,
    ON = 2,
    ALL_ON = 3,
    ALL_OFF = 4,
    FRONT_OFF_ONLY = 5,
    BACK_ONLY = 100,
}
