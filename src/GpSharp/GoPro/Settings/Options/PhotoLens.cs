namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Photo Lens (setting 122).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-122.</remarks>
public enum PhotoLens
{
    WIDE_12_MP = 0,
    LINEAR_12_MP = 10,
    NUM_9MP_WIDE = 15,
    NARROW = 19,
    WIDE_23_MP = 27,
    LINEAR_23_MP = 28,
    WIDE_27_MP = 31,
    LINEAR_27_MP = 32,
    NUM_9MP_LINEAR = 37,
    NUM_13MP_LINEAR = 38,
    NUM_13MP_WIDE = 39,
    NUM_13MP_ULTRA_WIDE = 40,
    ULTRA_WIDE_12_MP = 41,
    NUM_13MP_ULTRA_LINEAR = 44,
    MAX_SUPERVIEW = 100,
    WIDE = 101,
    LINEAR = 102,
}
