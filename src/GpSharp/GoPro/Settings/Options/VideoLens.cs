namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Video Lens (setting 121).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-121">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum VideoLens
{
    WIDE = 0,
    NARROW = 2,
    SUPERVIEW = 3,
    LINEAR = 4,
    MAX_SUPERVIEW = 7,
    LINEAR_HORIZON_LEVELING = 8,
    HYPERVIEW = 9,
    LINEAR_HORIZON_LOCK = 10,
    MAX_HYPERVIEW = 11,
    ULTRA_SUPERVIEW = 12,
    ULTRA_WIDE = 13,
    ULTRA_LINEAR = 14,
    ULTRA_HYPERVIEW = 104,
}
