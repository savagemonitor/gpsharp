namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Webcam Digital Lenses (setting 43).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-43">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum WebcamDigitalLenses
{
    WIDE = 0,
    NARROW = 2,
    SUPERVIEW = 3,
    LINEAR = 4,
}
