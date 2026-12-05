namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Time Lapse Digital Lenses (setting 123).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-123">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum TimeLapseDigitalLenses
{
    NARROW = 19,
    WIDE_27_MP = 31,
    LINEAR_27_MP = 32,
    MAX_SUPERVIEW = 100,
    WIDE = 101,
    LINEAR = 102,
}
